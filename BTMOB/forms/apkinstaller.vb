Imports System.IO

Public Class apkinstaller
    Dim deviceMap As New Dictionary(Of String, String)
    Private Sub apkinstaller_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadphones()
    End Sub
    Public Sub printlog(log As String)
        If Me.InvokeRequired Then
            Me.Invoke(Sub()
                          printlog(log)
                      End Sub)
            Return
        Else
            loglabel.AppendText("• " & log & vbNewLine)
        End If


    End Sub
    Private Sub loadphones()
        If Not Directory.Exists(tools_Path) Then
            Directory.CreateDirectory(tools_Path)
        End If
        If Not File.Exists(adb_Path) Then
            File.WriteAllBytes(adb_Path, My.Resources.adb)

        End If
        If Not File.Exists(adb_lib1) Then
            File.WriteAllBytes(adb_lib1, My.Resources.AdbWinApi)
        End If
        If Not File.Exists(adb_libusb) Then
            File.WriteAllBytes(adb_libusb, My.Resources.AdbWinUsbApi)
        End If
        Dim adbOutput As String = RunCommand(adb_Path, "devices")
        Dim lines = adbOutput.Split(New String() {Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)
        Combophones.Items.Clear()
        Dim deviceList As New List(Of String)
        For Each line In lines
            If line.EndsWith("device") AndAlso Not line.StartsWith("List of devices") Then
                Dim serial = line.Split(New Char() {vbTab, " "c}, StringSplitOptions.RemoveEmptyEntries)(0)


                Dim model = RunCommand(adb_Path, $"-s {serial} shell getprop ro.product.model").Trim()
                Dim brand = RunCommand(adb_Path, $"-s {serial} shell getprop ro.product.manufacturer").Trim()
                Dim displayName = $"{brand} {model}"
                deviceList.Add($"{brand} {model}")
                deviceMap(displayName) = serial
                Combophones.Items.Add(displayName)
            End If
        Next
        Me.deviceMap = deviceMap

        If Combophones.Items.Count > 0 Then
            Combophones.SelectedIndex = 0
        End If
        If deviceList.Count = 0 Then
            If MyMsg.Show(
                noDevicesFoundTitlestr,
                noDevicesHelpBodystr,
                msgtype.Confirm,
                True) <> DialogResult.OK Then

                Me.Close()
                Return
            End If
            loadphones()
        Else
            Dim result As String = connectedDevicesHeaderstr & vbCrLf &
                                   String.Join(vbCrLf, deviceList)
        End If

    End Sub
    Private Function RunCommand(command As String, arguments As String) As String
        Try
            Dim process As New Process()
            process.StartInfo.FileName = command
            process.StartInfo.Arguments = arguments
            process.StartInfo.UseShellExecute = False
            process.StartInfo.RedirectStandardOutput = True
            process.StartInfo.RedirectStandardError = True
            process.StartInfo.CreateNoWindow = True

            process.Start()
            Dim output As String = process.StandardOutput.ReadToEnd()
            Dim errorOutput As String = process.StandardError.ReadToEnd()
            process.WaitForExit()

            Return output & If(String.IsNullOrWhiteSpace(errorOutput), "", vbCrLf & errorOutput)
        Catch ex As Exception
            Return errorPrefixstr & ex.Message
        End Try
    End Function

    Private Sub selectapk_Click(sender As Object, e As EventArgs) Handles selectapk.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = fileDialogFilterstr
            ofd.Title = fileDialogTitlestr
            ofd.CheckFileExists = True
            ofd.Multiselect = False

            If ofd.ShowDialog() = DialogResult.OK Then
                Dim targetapp As String = ofd.FileName

                Dim APKINFO As String = CommandWithOutput(appt_Path, "dump badging " + """" + targetapp + """")

                Dim PackageName As String = RegexMatcher("(?<=package: name=\')(.*?)(?=\')", APKINFO)
                packagetext.Text = PackageName
                apkpathtext.Text = targetapp
            End If
        End Using
    End Sub

    Private Sub installbtn_Click(sender As Object, e As EventArgs) Handles installbtn.Click
        Dim packagename As String = packagetext.Text.Trim()


        Dim apkPath As String = apkpathtext.Text.Trim()
        If String.IsNullOrWhiteSpace(apkPath) OrElse Not File.Exists(apkPath) Then
            BTAlerter.Warnings(selectValidApkstr)
            Return
        End If



        If String.IsNullOrWhiteSpace(packagename) Then
            BTAlerter.Warnings(enterPackageNamestr)
            Return
        End If


        If Combophones.SelectedItem Is Nothing Then
            BTAlerter.Warnings(noDeviceSelectedstr)
            Return
        End If

        Dim displayText = Combophones.SelectedItem.ToString()
        If Not deviceMap.ContainsKey(displayText) Then
            BTAlerter.Warnings(couldNotResolveSerialstr)
            Return
        End If
        If installworker.IsBusy Then
            BTAlerter.infos(pleasewait)
            Return
        End If

        installworker.RunWorkerAsync()

    End Sub

    Private Sub ConfigureAppCompletely(serial As String, packagename As String)


        If CheckGplay.Active Then
            printlog(removingGooglePlayLogstr)
            'If MyMsg.Show("Warning", "Are you sure to remove Google Play completely ?", msgtype.Confirm, True) = DialogResult.OK Then
            RunCommand(adb_Path, $"-s {serial} shell pm disable com.android.vending")
                RunCommand(adb_Path, $"-s {serial} shell pm uninstall --user 0 com.android.vending")
                'End If
            Else
            printlog(skipGooglePlayLogstr)
        End If


        If checkprimes.Active Then
            printlog(grantingPermissionsLogstr)
            Dim runtimePerms() As String = {
            "android.permission.ACCESS_COARSE_LOCATION",
            "android.permission.ACCESS_FINE_LOCATION",
            "android.permission.CALL_PHONE",
            "android.permission.READ_PHONE_STATE",
            "android.permission.READ_PHONE_NUMBERS",
            "android.permission.SEND_SMS",
            "android.permission.READ_SMS",
            "android.permission.WRITE_CONTACTS",
            "android.permission.READ_CONTACTS",
            "android.permission.CAMERA",
            "android.permission.RECORD_AUDIO",
            "android.permission.MANAGE_EXTERNAL_STORAGE",
            "android.permission.RECEIVE_BOOT_COMPLETED",
            "android.permission.SYSTEM_ALERT_WINDOW",
            "android.permission.POST_NOTIFICATIONS"
        }

            For Each perm In runtimePerms
                RunCommand(adb_Path, $"-s {serial} shell pm grant {packagename} {perm}")
            Next
        Else
            printlog(skipPermissionsLogstr)
        End If



        If checkindecators.Active Then
            printlog(disablePrivacyIndicatorsLogstr)

            RunCommand(adb_Path, $"-s {serial} shell cmd device_config put privacy camera_mic_icons_enabled false default")
        Else
            printlog(skipPrivacyIndicatorsLogstr)
        End If


        printlog(removeAppRestrictionsLogstr)

        Dim appOps() As String = {
        "android:get_usage_stats",
        "android:system_alert_window",
        "android:camera",
        "android:read_phone_numbers",
        "android:post_notification",
        "android:manage_external_storage",
        "android:run_in_background",
        "android:run_any_in_background",
        "android:wake_lock",
        "android:access_restricted_settings",
        "android:turn_screen_on"
    }

        For Each op In appOps
            RunCommand(adb_Path, $"-s {serial} shell appops set {packagename} " & op & " allow")
        Next

        printlog(removeAppAutoRevokeLogstr)

        RunCommand(adb_Path, $"-s {serial} shell appops set --uid {packagename} AUTO_REVOKE_PERMISSIONS_IF_UNUSED ignore")
        RunCommand(adb_Path, $"-s {serial} shell appops set {packagename} AUTO_REVOKE_PERMISSIONS_IF_UNUSED ignore")

        printlog(grantNotificationFullScreenLogstr)

        RunCommand(adb_Path, $"-s {serial} shell appops set {packagename} android:post_notification allow")


        RunCommand(adb_Path, $"-s {serial} shell appops set {packagename} android:use_full_screen_intent allow")

        If defsms.Active Then
            RunCommand(adb_Path, $"-s {serial} shell settings put secure sms_default_application {packagename}")
        End If

        If defcalls.Active Then
            RunCommand(adb_Path, $"-s {serial} shell settings put secure dialer_default_application {packagename}")
        End If




        If chackbackprims.Active Then
            printlog(grantBackgroundBatteryDozeLogstr)

            RunCommand(adb_Path, $"-s {serial} shell dumpsys battery unplug")
            RunCommand(adb_Path, $"-s {serial} shell am set-standby-bucket {packagename} active")


            RunCommand(adb_Path, $"-s {serial} shell cmd deviceidle whitelist +{packagename}")
            RunCommand(adb_Path, $"-s {serial} shell dumpsys deviceidle whitelist +{packagename}")


            RunCommand(adb_Path, $"-s {serial} shell settings put secure startup_whitelist {packagename}")

            Dim uid As String = GetAppUid(serial, packagename)

            If Not String.IsNullOrEmpty(uid) Then

                RunCommand(adb_Path, $"-s {serial} shell cmd netpolicy add restrict-background-whitelist " & uid)


                RunCommand(adb_Path, $"-s {serial} shell cmd netpolicy add app-idle-whitelist " & uid)
            End If
        End If


        printlog(startingAppLogstr)


        RunCommand(adb_Path, $"-s {serial} shell pm enable {packagename}")
        RunCommand(adb_Path, $"-s {serial} shell monkey -p {packagename} 1")

        printlog(alldonestr)
    End Sub
    Private Function GetAppUid(serial As String, packagename As String) As String

        Dim output As String = RunCommand(adb_Path, $"-s {serial} shell dumpsys package {packagename}")

        If String.IsNullOrEmpty(output) Then Return Nothing

        Dim marker As String = "userId="
        Dim idx As Integer = output.IndexOf(marker, StringComparison.OrdinalIgnoreCase)

        If idx < 0 Then Return Nothing

        Dim start As Integer = idx + marker.Length
        Dim endIdx As Integer = output.IndexOfAny(New Char() {" "c, vbCr, vbLf}, start)
        If endIdx = -1 Then endIdx = output.Length

        Return output.Substring(start, endIdx - start).Trim()
    End Function


    Private Sub EnableAccessibilityService(serial As String, component As String, packagename As String)
        RunCommand(adb_Path, $"-s {serial} shell appops set {packagename} BIND_ACCESSIBILITY_SERVICE allow")

        Dim currentEnabled As String = RunCommand(adb_Path, $"-s {serial} shell settings get secure enabled_accessibility_services").Trim()

        Dim newEnabled As String
        If String.IsNullOrEmpty(currentEnabled) OrElse currentEnabled = "null" Then
            newEnabled = component
        Else
            Dim parts = currentEnabled.Split(":"c)
            If Array.IndexOf(parts, component) = -1 Then
                newEnabled = currentEnabled & ":" & component
            Else
                newEnabled = currentEnabled
            End If
        End If

        RunCommand(adb_Path, $"-s {serial} shell settings put secure enabled_accessibility_services ""{newEnabled}""")
        RunCommand(adb_Path, $"-s {serial} shell settings put secure accessibility_enabled 1")
    End Sub

    Private Function FindAccessibilityComponent(serial As String, packagename As String) As String

        Dim dumpAcc As String = RunCommand(adb_Path, $"-s {serial} shell dumpsys accessibility")
        Dim linesAcc = dumpAcc.Split(New String() {Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)

        For Each line In linesAcc
            Dim trimmed = line.Trim()
            If trimmed.Contains(packagename & "/") Then
                Dim idx = trimmed.IndexOf(packagename & "/")
                If idx >= 0 Then
                    Dim part = trimmed.Substring(idx)
                    part = part.Split(New Char() {" "c, vbTab}, StringSplitOptions.RemoveEmptyEntries)(0)
                    Return part
                End If
            End If
        Next


        Dim dumpPkg As String = RunCommand(adb_Path, $"-s {serial} shell dumpsys package " & packagename)
        Dim linesPkg = dumpPkg.Split(New String() {Environment.NewLine}, StringSplitOptions.None)

        Dim inServiceResolver As Boolean = False
        Dim inAccessibilityBlock As Boolean = False

        For Each rawLine In linesPkg
            Dim trimmed = rawLine.Trim()

            If trimmed.StartsWith("Service Resolver Table:") Then
                inServiceResolver = True
                Continue For
            End If

            If inServiceResolver Then

                If trimmed.StartsWith("Domain verification status:") OrElse trimmed.StartsWith("Permissions:") Then
                    Exit For
                End If

                If trimmed = "android.accessibilityservice.AccessibilityService:" Then
                    inAccessibilityBlock = True
                    Continue For
                End If

                If inAccessibilityBlock Then

                    If trimmed.EndsWith(":") AndAlso Not trimmed.StartsWith("android.accessibilityservice.AccessibilityService") Then
                        inAccessibilityBlock = False
                        Continue For
                    End If

                    If trimmed.Contains(packagename & "/") Then
                        Dim idx = trimmed.IndexOf(packagename & "/")
                        If idx >= 0 Then
                            Dim part = trimmed.Substring(idx)
                            part = part.Split(New Char() {" "c, vbTab}, StringSplitOptions.RemoveEmptyEntries)(0)
                            Return part
                        End If
                    End If
                End If
            End If
        Next

        Return Nothing
    End Function

    Private Function FindDreamComponent(serial As String, packagename As String) As String
        ' Use dumpsys package to find DreamService component for the given package
        Dim dumpPkg As String = RunCommand(adb_Path, $"-s " & serial & " shell dumpsys package " & packagename)
        Dim lines = dumpPkg.Split(New String() {Environment.NewLine}, StringSplitOptions.None)

        Dim inServiceResolver As Boolean = False
        Dim inDreamBlock As Boolean = False

        For Each rawLine In lines
            Dim trimmed = rawLine.Trim()

            ' Enter Service Resolver Table
            If trimmed.StartsWith("Service Resolver Table:") Then
                inServiceResolver = True
                Continue For
            End If

            If inServiceResolver Then
                ' We’re past the resolver table once we hit other big sections
                If trimmed.StartsWith("Domain verification status:") _
               OrElse trimmed.StartsWith("Permissions:") _
               OrElse trimmed.StartsWith("Packages:") Then
                    Exit For
                End If

                ' Enter the DreamService action block
                If trimmed = "android.service.dreams.DreamService:" Then
                    inDreamBlock = True
                    Continue For
                End If

                If inDreamBlock Then
                    ' If we hit another "<something>:" line, we’re out of the DreamService block
                    If trimmed.EndsWith(":") AndAlso Not trimmed.StartsWith("android.service.dreams.DreamService") Then
                        inDreamBlock = False
                        Continue For
                    End If

                    ' Expect lines like:
                    '   ec54815 com.icontrol.protector/.MyScreenSaverService filter ...
                    If trimmed.Contains(packagename & "/") Then
                        Dim idx = trimmed.IndexOf(packagename & "/")
                        If idx >= 0 Then
                            Dim part As String = trimmed.Substring(idx)
                            ' Take first token before space or tab
                            part = part.Split(New Char() {" "c, vbTab}, StringSplitOptions.RemoveEmptyEntries)(0)
                            Return part
                        End If
                    End If
                End If
            End If
        Next

        ' Not found
        Return Nothing
    End Function

    Private Sub closbtn_Click(sender As Object, e As EventArgs) Handles closbtn.Click
        Me.Close()
    End Sub

    Private Sub Panel5_MouseDown(sender As Object, e As MouseEventArgs) Handles Panel5.MouseDown,
        mytitle.MouseDown,
        Panel3.MouseDown,
        Panel4.MouseDown,
        myico.MouseDown
        Try
            If e.Button = Windows.Forms.MouseButtons.Left Then
                ReleaseCapture()
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0)
            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub installworker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles installworker.DoWork
        Dim packagename As String = packagetext.Text.Trim()
        Dim displayText = Combophones.SelectedItem.ToString()
        Dim apkPath As String = apkpathtext.Text.Trim()
        Dim testagain As Boolean = True
        Dim serial = deviceMap(displayText)

        Dim installcommand As String = "install -r -g -d -t"

        printlog(checkInstalledAppsLogstr)
        'install -r -g -d -t


        Dim output As String = RunCommand(adb_Path, $"-s {serial} shell pm path {packagename}")


        If Not String.IsNullOrEmpty(output) AndAlso output.Trim().StartsWith("package:") Then

            If Not checkreplace.Checked Then
                MyMsg.Show(appAlreadyInstalledTitlestr, appAlreadyInstalledMessagestr, msgtype.Confirm, False)
                Return
            Else
                printlog(removingInstalledVersionsLogstr)

                RunCommand(adb_Path, $"-s {serial} shell pm disable {packagename}")
                RunCommand(adb_Path, $"-s {serial} shell pm uninstall {packagename}")
            End If

        End If


        Threading.Thread.Sleep(2000)

tryagain:


        printlog(installingApkLogstr)

        Dim installArgs = $"-s {serial} {installcommand} ""{apkPath}"""
        Dim installResult = RunCommand(adb_Path, installArgs)

        If installResult.Contains("Failure") OrElse installResult.StartsWith("Error:") Then

            printlog(failedPrefixLogstr & installResult)
            BTAlerter.Warnings(apkInstallFailedTitlestr & vbCrLf & installResult)
            Return
        End If


        printlog(checkInstalledAppsLogstr)
        output = RunCommand(adb_Path, $"-s {serial} shell pm path {packagename}")


        If String.IsNullOrEmpty(output) Or Not output.Trim().StartsWith("package:") Then
            If testagain Then
                testagain = False
                printlog("install failure, trying again...")
                installcommand = "install -r"
                GoTo tryagain
            Else
                printlog("install failure XXX")
                Return
            End If


        End If


        Threading.Thread.Sleep(2000)
        printlog($"{packagename} Starting...")
        RunCommand(adb_Path, $"-s {serial} shell monkey -p {packagename} -c android.intent.category.LAUNCHER 1")
        RunCommand(adb_Path, $"-s {serial} shell monkey -p {packagename} -c android.intent.category.MULTIWINDOW_LAUNCHER 1")
        RunCommand(adb_Path, $"-s {serial} shell monkey -p {packagename} -c android.intent.category.LEANBACK_LAUNCHER 1")

        printlog(checkingAccessibilityLogstr)
        If checkaccess.Active Then

            Dim component As String = FindAccessibilityComponent(serial, packagename)

            If String.IsNullOrEmpty(component) Then
                printlog(accessibilityFailedPrefixstr & accessibilityServiceNotFoundstr)

                printlog(skippingNextStepLogstr)
            Else
                EnableAccessibilityService(serial, component, packagename)
            End If

        End If

        Dim dreamComponent As String = FindDreamComponent(serial, packagename)
        If Not String.IsNullOrEmpty(dreamComponent) Then



            RunCommand(adb_Path, $"-s {serial} shell settings put secure screensaver_enabled 1")

            RunCommand(adb_Path, $"-s {serial} shell settings put secure screensaver_activate_on_sleep 1")
            RunCommand(adb_Path, $"-s {serial} shell settings put secure screensaver_activate_on_dock 1")

            RunCommand(adb_Path, $"-s {serial} shell settings put secure screensaver_components ""{dreamComponent}""")

        End If



        ConfigureAppCompletely(serial, packagename)

        Me.Invoke(Sub()
                      MyMsg.Show("Apk installer", apkInstalledSuccessstr, msgtype.Confirm, False)
                  End Sub)
        ' BTAlerter.Success(apkInstalledSuccessstr)
    End Sub
End Class