Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Net
Imports System.Runtime.InteropServices
Imports System.Threading
Imports BTMOB.My
Imports DrakeUI.Framework
Imports Microsoft.Web.WebView2.Core
Imports Newtonsoft.Json.Linq

<ComVisible(True)>
Public Class loader
    ' Dim retrylogin As Boolean = False
    ' Dim isSavedlogin As Boolean = False
    Public EmptKey As String = "XXXX-XXXX-XXXX-XXXX"
    Public TargetServer As String
    Private Targetemail As String
    Private TargetPass As String
    'Private TargetCkey As String
    Private Serverinf As ServersInfo
    Sub New(Trgt_Server As String, Trgt_email As String, Trgt_pass As String, Srvinf As ServersInfo)

        ' This call is required by the designer.
        InitializeComponent()
        TargetServer = Trgt_Server
        Targetemail = Trgt_email
        TargetPass = Trgt_pass
        'TargetCkey = T_ConneKey
        Serverinf = Srvinf
        ' Add any initialization after the InitializeComponent() call.

    End Sub


    'Public holdlogin As Boolean = True
    'Public holdjoin As Boolean = True
    'Public locklogin As Boolean = False
    'Public WaitLogin As Boolean = True
    'Public Waitjoin As Boolean = True

    Private Async Sub translateme()
        Try


            Select Case BTRegistry.GetValue(Regz.Language, "EN")
                Case "English"
                    ' langtext.Text = "English"
                    BTRegistry.AddOrUpdateValue(Regz.Language, "EN")
                    Await mywebview.ExecuteScriptAsync("setLanguage('EN');")
                    Exit Select
                Case "العربية"
                    BTRegistry.AddOrUpdateValue(Regz.Language, "AR")

                    UpdateLanguage("AR")
                    Await mywebview.ExecuteScriptAsync("setLanguage('AR');")
                    Exit Select
                Case "中国人"
                    BTRegistry.AddOrUpdateValue(Regz.Language, "CN")


                    UpdateLanguage("CN")
                    Await mywebview.ExecuteScriptAsync("setLanguage('CN');")
                    Exit Select
                Case "Русский" ' Russian
                    BTRegistry.AddOrUpdateValue(Regz.Language, "RU")


                    UpdateLanguage("RU")
                    Await mywebview.ExecuteScriptAsync("setLanguage('RU');")
                    Exit Select
                Case "Türkçe" ' Turkish
                    BTRegistry.AddOrUpdateValue(Regz.Language, "TR")

                    UpdateLanguage("TR")
                    Await mywebview.ExecuteScriptAsync("setLanguage('TR');")
                    Exit Select

                Case "Español"
                    BTRegistry.AddOrUpdateValue(Regz.Language, "SP")

                    UpdateLanguage("SP")
                    Exit Select
                Case "Português"
                    BTRegistry.AddOrUpdateValue(Regz.Language, "PR")

                    UpdateLanguage("PR")
                    Exit Select
                Case Else

            End Select

            'Español
            ' Português
        Catch ex As Exception

        End Try
    End Sub
    ' Dim currentstate As String = "Loading configration...."
    Private Async Sub loader_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        loadpanel.BringToFront()




        Dim assistid As String = BTRegistry.GetValue(Regz.hwidassist, "")

        If isEmpty(assistid) Then
            BTRegistry.AddOrUpdateValue(Regz.hwidassist, RandomString(16))
        End If

        '
        Dim notificaionsounds As String = BTRegistry.GetValue(Regz.notify_sund, "")

        If isEmpty(notificaionsounds) Then
            BTRegistry.AddOrUpdateValue(Regz.notify_sund, "1")
        End If


        'Me.Label1.Text = $"{mysloginstr}"

        Await loadwbv.EnsureCoreWebView2Async()
        loadwbv.NavigateToString(My.Resources.load.Replace("[BASE-ICO]", BitmapToBase64(My.Resources.logo)).Replace("BTMOB", BTConst.myname))



        loadwbv.CoreWebView2.Settings.UserAgent = myagent


        Try
            If Not IsUrlAvailable(getApiUrl(page_login_4, TargetServer)) Then
                BTAlerter.erroes("Can't reach server")
                Me.DialogResult = DialogResult.No
                Me.Close()
                Return
            End If
            Await mywebview.EnsureCoreWebView2Async()
            mywebview.CoreWebView2.Settings.UserAgent = myagent
            mywebview.Source = New Uri(getApiUrl(page_login_4, TargetServer))
        Catch ex As Exception
            'BTRegistry.AddOrUpdateValue(Regz.serv_adres, DefServer)
            Me.DialogResult = DialogResult.Retry
            Me.Close()
        End Try

        mywebview.CoreWebView2.AddHostObjectToScript("bridge", Me)
        translateme()


        Dim disableContextMenuScript As String = "document.addEventListener('contextmenu', event => event.preventDefault());"

        Await mywebview.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(disableContextMenuScript)
        Await loadwbv.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(disableContextMenuScript)

        Dim tagname = mysloginstr

        Await mywebview.ExecuteScriptAsync($"document.getElementById('smalltag').value = '{tagname}';")
        mywebview.CoreWebView2.Settings.AreDefaultContextMenusEnabled = False
        mywebview.CoreWebView2.Settings.AreDevToolsEnabled = False


        Await loadwbv.ExecuteScriptAsync($"document.getElementById('smalltag').value = '{tagname}';")
        loadwbv.CoreWebView2.Settings.AreDefaultContextMenusEnabled = False
        loadwbv.CoreWebView2.Settings.AreDevToolsEnabled = False

        ' mywebview.Refresh()

        currentstate = BTConst.loadingstr
        loadingtime.Start()



        If Not Directory.Exists(MyRes.injections_Path) Then
            Dim debloyer As New Thread(Sub()
                                           Directory.CreateDirectory(MyRes.injections_Path)
                                           ' File.WriteAllBytes(MyRes.injections_Path & "\jects.zip", My.Resources.jects)
                                           File.Copy(injections_Zip, MyRes.injections_Path & "\jects.zip")
                                           System.IO.Compression.ZipFile.ExtractToDirectory(MyRes.injections_Path & "\jects.zip", MyRes.injections_Path)
                                           File.Delete(MyRes.injections_Path & "\jects.zip")
                                       End Sub)
            debloyer.IsBackground = True
            debloyer.Start()
        End If

        ' FadeIn(Me)
        ' Panel4.Visible = True

        ' If My.Settings.lastkey IsNot Nothing AndAlso My.Settings.lastkey.Length > 0 Then

        ' Else
        'loadpanel.Visible = False
        'loadpanel.SendToBack()
        'isSavedlogin = False
        'loadimage.Visible = True

        'End If
        infopanel.Enabled = True
        'loadworker.RunWorkerAsync()

    End Sub



    'Private Async Sub FadeIn(ByVal o As Form, ByVal Optional interval As Integer = 20)
    '    Try
    '        While o.Opacity < 1.0
    '            Await Task.Delay(interval)
    '            o.Opacity += 0.05
    '        End While

    '    Catch ex As Exception

    '    End Try
    '    o.Opacity = 1

    'End Sub
    Private Async Sub loadingtime_Tick(sender As Object, e As EventArgs) Handles loadingtime.Tick
        'msgbody.Text = currentstate
        Await loadwbv.ExecuteScriptAsync($"updateStatus('{currentstate}');")
    End Sub
    'Public Sub ShowMessage(ByVal message As String)
    '    ExecuteAction()
    'End Sub

    Public Sub Success(ByVal message As String)
        BTAlerter.Success(message)
    End Sub
    Public Sub infos(ByVal message As String)
        BTAlerter.infos(message)
    End Sub
    Public Sub errors(ByVal message As String)
        BTAlerter.erroes(message)
    End Sub
    Public Sub Errorlogin()
        Me.DialogResult = DialogResult.Abort
        Me.Close()
    End Sub
    Public Sub hideloader()
        loadpanel.Visible = False

        loadpanel.SendToBack()
        loadwbv.SendToBack()
        loadwbv.Visible = False
    End Sub
    Public Sub showloader()
        loadpanel.Visible = True

        loadpanel.BringToFront()
        loadwbv.BringToFront()
        loadwbv.Visible = True
    End Sub
    Public Sub pinerady()
        Autologin()
    End Sub
    Private connectattempt = 0
    'Private Sub loadworker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles loadworker.DoWork
    '    Try



    '        'Me.Invoke(Sub()
    '        '              loadimage.Image = My.Resources.btloader
    '        '          End Sub)




    '        'attempt:
    '        '            If Not IsInternetAvailable() Then
    '        '                If connectattempt < 3 Then
    '        '                    connectattempt += 1
    '        '                    currentstate = $"{retryconstr} {connectattempt}...."
    '        '                    GoTo attempt
    '        '                End If
    '        '                Me.Invoke(Sub()

    '        '                              MyMsg.Show(nonetstr, pleaseconstr, msgtype.warning, False)
    '        '                              Environment.Exit(0)
    '        '                          End Sub)

    '        '            End If

    '        ' Threading.Thread.Sleep(1000)
    '        'If Not isSavedlogin Then
    '        '    currentstate = logntoacont
    '        '    Me.Invoke(Sub()

    '        '                  infopanel.Enabled = True

    '        '              End Sub)
    '        'End If






    '        'Do
    '        '    If retrylogin Then
    '        '        retrylogin = False
    '        '        currentstate = logntoacont

    '        '        ' If isSavedlogin Then
    '        '        'My.Settings.lastkey = ""
    '        '        'My.Settings.Save()

    '        '        ' isSavedlogin = False
    '        '        Me.Invoke(Async Sub()
    '        '                      Await mywebview.ExecuteScriptAsync($"document.getElementById('login-button').click();")

    '        '                      'loadpanel.Visible = False
    '        '                      '

    '        '                      'loadpanel.SendToBack()

    '        '                  End Sub)

    '        '            '  End If
    '        '        End If
    '        '    Threading.Thread.Sleep(1000)
    '        'Loop While WaitLogin


    '        'My.Settings.lastkey = pintext.Text
    '        'My.Settings.Save()

    '        ' Threading.Thread.Sleep(1000)



    '        'Waitjoin
    '        Me.Invoke(Sub()
    '                      'loadimage.Visible = True
    '                      'Waitjoin = False

    '                  End Sub)


    '        'holdjoin
    '        'Do
    '        '    Threading.Thread.Sleep(1000)
    '        'Loop While holdjoin



    '        'Threading.Thread.Sleep(1000)
    '        'currentstate = "Loading configration...."




    '        Threading.Thread.Sleep(1000)

    '        Me.Invoke(Sub()
    '                      Me.DialogResult = DialogResult.OK
    '                      Me.Close()
    '                  End Sub)


    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub checkremember_MouseClick(sender As Object, e As MouseEventArgs)

    End Sub


    'if there is old key (pinkey) we try login
    'if not we try fetch new key
    Private Sub StartLogin()

        'If locklogin Then
        '    BTAlerter.infos(pleasewait)
        '    Return
        'End If

        'loadimage.Image = My.Resources.btloader
        'Dim usermail = emailtext.Text
        'Dim userpass = passtext.Text
        'Dim pinkey = pintext.Text
        Dim pinkey = ServersMgr.GetServerPin(TargetServer)
        If pinkey Is Nothing Or isEmpty(pinkey) Then
            pinkey = EmptKey
        End If
        'Dim connectionkey = conkeytext.Text

        'If isEmpty(TargetCkey) Then
        '    TargetCkey = myname
        'End If

        If isEmpty(Targetemail) Or isEmpty(TargetPass) Or isEmpty(pinkey) Then
            BTAlerter.Warnings(enter_eml_pass)
            Return
        End If

        'BTRegistry.AddOrUpdateValue(Regz.uemail, Targetemail)
        'BTRegistry.AddOrUpdateValue(Regz.upass, TargetPass)
        'BTRegistry.AddOrUpdateValue(Regz.pkey, pinkey)
        ' BTRegistry.AddOrUpdateValue(Regz.cokey, connectionkey)
        'retrylogin = True
        'locklogin = True
        'holdlogin = False
        If pinkey <> EmptKey Then

            Dim loginthread As New Thread(Sub()
                                              Setp1_Trylogin(pinkey)
                                          End Sub)
            loginthread.IsBackground = True
            loginthread.Start()
        Else
            Me.Invoke(Async Sub()
                          Await mywebview.ExecuteScriptAsync($"document.getElementById('login-button').click();")
                          'If Not keychecker.IsBusy Then
                          '    keychecker.RunWorkerAsync()
                          'End If
                          Autologin()
                          'loadpanel.Visible = False
                          '

                          'loadpanel.SendToBack()
                      End Sub)
        End If



    End Sub

    Private Sub Panel2_MouseDown(sender As Object, e As MouseEventArgs) Handles infopanel.MouseDown
        Try
            If e.Button = Windows.Forms.MouseButtons.Left Then
                ReleaseCapture()
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0)
            End If
        Catch ex As Exception

        End Try
    End Sub

    'Private Sub DrakeUIButtonIcon6_Click(sender As Object, e As EventArgs)
    '    Try
    '        Process.Start(page_login)
    '    Catch ex As Exception

    '    End Try
    'End Sub

    Private Sub DrakeUIButtonIcon2_Click(sender As Object, e As EventArgs)
        Me.DialogResult = DialogResult.Abort
        Me.Close()
    End Sub

    'Private Sub DrakeUIButtonIcon7_Click(sender As Object, e As EventArgs)
    '    Try
    '        ExecuteAction()
    '    Catch ex As Exception
    '        ' Handle any exceptions silently
    '    End Try
    'End Sub
    'Private Sub ExecuteAction()
    '    Dim url As String = GetTeleUrl()
    '    CallDynamicProcess(url)
    'End Sub

    'Private Sub CallDynamicProcess(input As String)
    '    Dim action As Action(Of String) = Sub(link) Process.Start(link)
    '    action.Invoke(input)
    'End Sub


    Public Function IsValidIPv4(address As String) As Boolean
        Dim ip As IPAddress = Nothing
        If IPAddress.TryParse(address, ip) Then
            ' Ensure it's IPv4
            Return ip.AddressFamily = Sockets.AddressFamily.InterNetwork
        End If
        Return False
    End Function
    Private Sub DrakeUIButtonIcon6_Click_1(sender As Object, e As EventArgs)
        If Not MyMsg.Show(chngsrvstr, chkchangsrvstr, msgtype.warning, True) = DialogResult.OK Then
            Return
        End If

        Dim btinput As New myinputs
        btinput.msgtitle.Text = servipaddstr
        btinput.inputtext.Text = ""
        btinput.inputtext.Watermark = DefServer
        If btinput.ShowDialog <> DialogResult.OK Then
            Return
        End If
        Dim newserver As String = btinput.inputtext.Text
        If isEmpty(newserver) Then
            Return
        End If

        If Not IsValidIPv4(newserver) Then
            If newserver <> "localhost" Then
                BTAlerter.Warnings($"Please enter Valid IP{vbNewLine}Ex: 0.0.0.0")
                Return
            End If

        End If


        If MyMsg.Show(chngsrvstr, $"{confchngstr}: {newserver}", msgtype.warning, True) = DialogResult.OK Then
            'BTRegistry.AddOrUpdateValue(Regz.serv_adres, newserver)
            Me.DialogResult = DialogResult.Retry
            Me.Close()
        End If

    End Sub
    Function IsValidKey(key As String) As Boolean

        Dim pattern As String = "^[A-Za-z0-9]{4}-[A-Za-z0-9]{4}-[A-Za-z0-9]{4}-[A-Za-z0-9]{4}$"


        Dim regex As New System.Text.RegularExpressions.Regex(pattern)


        Return regex.IsMatch(key)
    End Function

    'Public lasttestkey As String = ""
    Private Sub keychecker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs)
        Dim keeptry As Boolean = True
        While keeptry AndAlso Not Me.IsDisposed
            Try
                Threading.Thread.Sleep(3000)
                If Me Is Nothing Then
                    Exit While
                End If


            Catch ex As Exception

            End Try
        End While
    End Sub
    Public Sub Autologin()
        Dim loginthread As New Thread(Sub()
                                          Thread.Sleep(1500)
                                          If Me Is Nothing Or Me.IsDisposed Then
                                              Return
                                          End If
                                          Me.Invoke(New Action(Async Sub()
                                                                   Dim keyValue As String = Await mywebview.ExecuteScriptAsync("document.getElementById('bt-key-input').value;")

                                                                   keyValue = keyValue.Trim(""""c)


                                                                   If IsValidKey(keyValue) AndAlso keyValue <> EmptKey Then

                                                                       Dim trythread As New Thread(Sub()
                                                                                                       Setp1_Trylogin(keyValue)
                                                                                                   End Sub)
                                                                       trythread.IsBackground = True
                                                                       trythread.Start()

                                                                   End If
                                                               End Sub))
                                      End Sub)
        loginthread.IsBackground = True
        loginthread.Start()
    End Sub
    Private Async Sub mywebview_NavigationCompleted(sender As Object, e As CoreWebView2NavigationCompletedEventArgs) Handles mywebview.NavigationCompleted

        If Not e.IsSuccess Then
            mywebview.Visible = False
            BTAlerter.erroes("NAVComplete: " + vbNewLine + pleaseconstr)
            Me.DialogResult = DialogResult.Ignore
            Me.Close()
            'MyMsg.Show(nonetstr, pleaseconstr, msgtype.warning, False)
            ' Environment.Exit(0)
        Else

            ' If checkremember.Active Then
            ' Ensure the values are properly passed as JavaScript strings by wrapping them in quotes.
            'Dim email = BTRegistry.GetValue(Regz.uemail, "")
            'Dim password = BTRegistry.GetValue(Regz.upass, "")
            currentstate = connect_tosrv
            Dim pinkey = ServersMgr.GetServerPin(TargetServer)
            If pinkey Is Nothing Or isEmpty(pinkey) Then
                pinkey = "XXXX-XXXX-XXXX-XXXX"
            End If
            Await mywebview.ExecuteScriptAsync($"document.getElementById('email').value = '{Targetemail}';")
            Await mywebview.ExecuteScriptAsync($"document.getElementById('password').value = '{TargetPass}';")
            Await mywebview.ExecuteScriptAsync($"document.getElementById('bt-key-input').value = '{pinkey}';")

            loadwbv.Visible = True

            'pintext.Text = ServersPins.GetServerPin(TargetServer)
            'pintext.Text = My.Settings.lastkey
            'locklogin = False
            StartLogin()


            ' End If
        End If


    End Sub

    Private Sub DrakeUIButtonIcon7_Click_1(sender As Object, e As EventArgs)
        MyMsg.Show(conkeystr, conkeytipstr, msgtype.Confirm, False)
    End Sub

    Public Async Sub Setp1_Trylogin(pinkey As String)

        Try
            'repet:
            'Do
            '    Thread.Sleep(1000)
            'Loop While holdlogin

            currentstate = Authenticatistr

            Dim usermail As String = Targetemail
            Dim userpass As String = TargetPass
            'Dim pinkey = BTRegistry.GetValue(Regz.pkey, "")
            'Dim pinkey = ServersMgr.GetServerPin(TargetServer)

            If isEmpty(usermail) Or isEmpty(userpass) Or isEmpty(pinkey) Then
                'holdlogin = True
                'locklogin = False
                'GoTo repet

                Me.Invoke(Sub()
                              BTAlerter.Warnings("Login:" + vbNewLine + enter_eml_pass)
                          End Sub)

                Return
            End If



            Dim Randomkey As String = RandomString(32)
            Dim result = Await MyServer.startlogin(usermail, userpass, pinkey, Randomkey, Serverinf.MainhttpClient, TargetServer)
            If result.Item1 Then
                Try
                    ServersMgr.SaveServerPin(TargetServer, pinkey)
                    Dim response As String = result.Item2.Replace("\", "")
                    Dim datajson As String = DecryptReply(Randomkey, "BT-MOB" & "!B6twG9+&U", response)

                    Dim resjson As JObject = JObject.Parse(datajson)

                    If resjson("nxtkey") IsNot Nothing Then

                        'Mainnextkey = resjson("nxtkey")

                        ServersMgr.SaveServerNextKey(TargetServer, resjson("nxtkey"))

                        BTEngine.u_email = resjson("emil")
                        BTEngine.share_link = resjson("elink")
                        BTEngine.u_uid = resjson("uid")
                        BTEngine.u_subtype = resjson("stype")
                        BTEngine.u_exp = resjson("exp")


                    End If



                    Me.Invoke(Sub()
                                  'MyAlerter.Success("all good")

                                  ' joinworker.RunWorkerAsync()
                                  Dim jointhread As New Thread(Sub()
                                                                   Step2_join()
                                                               End Sub)
                                  jointhread.IsBackground = True
                                  jointhread.Start()

                                  ' WaitLogin = False
                              End Sub)
                Catch ex As Exception
                    ServersMgr.SaveServerPin(TargetServer, EmptKey)
                    Me.Invoke(Sub()
                                  mywebview.ExecuteScriptAsync($"document.getElementById('login-button').click();")
                                  BTAlerter.erroes(BTConst.smthngwrongstr)

                                  hideloader()
                              End Sub)

                    'Dim loginthread As New Thread(Sub()
                    '                                  StartLogin()
                    '                              End Sub)
                    'loginthread.IsBackground = True
                    'loginthread.Start()
                    Log_e("Bad Response", result.Item2)
                    'holdlogin = True
                    ' locklogin = False
                    'GoTo repet
                    Return
                End Try

            Else
                ServersMgr.SaveServerPin(TargetServer, EmptKey)
                Me.Invoke(Sub()
                              mywebview.ExecuteScriptAsync($"document.getElementById('login-button').click();")
                              BTAlerter.erroes(result.Item2)

                              hideloader()
                          End Sub)

                'Dim loginthread As New Thread(Sub()
                '                                  StartLogin()
                '                              End Sub)
                'loginthread.IsBackground = True
                'loginthread.Start()
                'holdlogin = True
                'locklogin = False
                'GoTo repet
                Return

            End If
        Catch ex As Exception
            ServersMgr.SaveServerPin(TargetServer, EmptKey)
            Me.DialogResult = DialogResult.Abort
            Me.Close()
        End Try
    End Sub
    Public Async Sub Step2_join()
        Try

            'Do
            '    Thread.Sleep(1000)
            'Loop While Waitjoin
            currentstate = joiningserver
            Dim nxtkey As String = ServersMgr.GetServerNextKey(TargetServer)

            Dim datajoin As String = Await JoinServer(New With {
                  .case = "join",
                  .ping = "0",
                  .ismain = "1",
                  .chk = nxtkey
             }, Serverinf.MainhttpClient, TargetServer)



            Dim result As JObject = JObject.Parse(datajoin) ' datajoin = Dim errorResponse As String = "{""Fail"":""unknown error""}"

            ' Check the result for success or failure
            If result("Success") IsNot Nothing Then
                Dim datastr As String = result("Success").ToString.Trim("""")
                Log_d("Main IDF websock", datastr)
                'Main_IDF = datastr
                ServersMgr.SaveServerIDF(TargetServer, datastr)
                Serverinf.connectionThread = New Thread(Sub() Serverinf.WSClient.Connect(datastr))
                Serverinf.connectionThread.IsBackground = True
                Serverinf.connectionThread.Start()
                Me.Invoke(Sub()
                              Me.DialogResult = DialogResult.OK
                              Me.Close()
                          End Sub)
                Exit Sub
            ElseIf result("Fail") IsNot Nothing Then
                MyMsg.Show("failed: ", result("Fail").ToString(), msgtype.errors, False)
            End If


        Catch ex As Exception

        End Try
        Me.Invoke(Sub()
                      Errorlogin()
                  End Sub)

    End Sub

    Private Sub closbtn_Click(sender As Object, e As EventArgs) Handles closbtn.Click
        Errorlogin()
    End Sub
End Class