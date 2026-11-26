Imports System.IO
Imports System.Net.Http
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel
Imports DrakeUI.Framework
Imports Microsoft.SqlServer
Imports Newtonsoft.Json.Linq

Public Class BTApps
    'Private nextkey As String = "null"
    'Private httpClients As List(Of HttpClient)
    Private allservers As List(Of ServersInfo)

    Private IamAlive As Boolean = True


    Private Sub translateme()
        Select Case BTRegistry.GetValue(Regz.Language, "null")

            Case "AR"
                downbtn.Text = "تحميل"
                dellall.Text = "حذف"
                tabsapps.TabPages(0).Text = "المتجر"
                tabsapps.TabPages(1).Text = "مخصص"
                'DrakeUIButtonIcon1.Text = "إنشاء تطبيق"
                Exit Select
            Case "CN" ' Chinese
                downbtn.Text = "下载"
                dellall.Text = "删除"
                tabsapps.TabPages(0).Text = "商店"
                tabsapps.TabPages(1).Text = "自定义"
                ' DrakeUIButtonIcon1.Text = "创建应用"
                Exit Select
            Case "RU" ' Russian
                downbtn.Text = "Скачать"
                dellall.Text = "Удалить"
                tabsapps.TabPages(0).Text = "Магазин"
                tabsapps.TabPages(1).Text = "Пользовательский"
                ' DrakeUIButtonIcon1.Text = "Создать приложение"
                Exit Select
            Case "TR" ' Turkish
                downbtn.Text = "İndir"
                dellall.Text = "Sil"
                tabsapps.TabPages(0).Text = "Mağaza"
                tabsapps.TabPages(1).Text = "Özel"
                '  DrakeUIButtonIcon1.Text = "Uygulama Oluştur"
                Exit Select
            Case "SP" ' Spanish
                downbtn.Text = "Descargar"
                dellall.Text = "Eliminar"
                tabsapps.TabPages(0).Text = "Tienda"
                tabsapps.TabPages(1).Text = "Privado"
                ' DrakeUIButtonIcon1.Text = "Crear Aplicación"
                Exit Select

            Case "PR" ' Brazilian Portuguese
                downbtn.Text = "Baixar"
                dellall.Text = "Excluir"
                tabsapps.TabPages(0).Text = "Loja"
                tabsapps.TabPages(1).Text = "Privado"
                ' DrakeUIButtonIcon1.Text = "Criar Aplicativo"
                Exit Select

            Case Else
                ' Handle any other cases or defaults here
        End Select
    End Sub

    Sub New(allser As List(Of ServersInfo))

        ' This call is required by the designer.
        InitializeComponent()
        'nextkey = nk
        'httpClients = htpcli
        ' Add any initialization after the InitializeComponent() call.
        allservers = allser
    End Sub
    Private Sub DataGridView2_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DGVSTORE.CellPainting
        Dim dgv As DataGridView = CType(sender, DataGridView)

        ' Only paint if it's a valid row and the column is visible
        If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
            e.Handled = True
            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

            ' Dim Tclient As BTClient = DirectCast(dgv.Rows(e.RowIndex).Cells(0).Tag, BTClient)

            Dim rect As Rectangle = e.CellBounds
            rect.Inflate(0, -2)

            ' Paint the DGV background first (avoid black gaps)
            Using bg As New SolidBrush(Color.FromArgb(6, 10, 15))
                e.Graphics.FillRectangle(bg, e.CellBounds)
            End Using


            Dim radius As Integer = 15

            Dim path As Drawing2D.GraphicsPath = Nothing

            Dim colIndex As Integer = e.ColumnIndex
            Dim lastColIndex As Integer = dgv.ColumnCount - 1

            ' Determine which corners to round
            If colIndex = 0 Then
                ' Round left side only (top-left and bottom-left)
                DGVSTORE.Rows(e.RowIndex).Cells(0).Style.Padding = New Padding(0)


                path = GetRoundedRectanglePath(rect, radius, roundTopLeft:=True, roundTopRight:=False, roundBottomRight:=False, roundBottomLeft:=True)
            ElseIf colIndex = lastColIndex Then
                ' Round right side only (top-right and bottom-right)
                path = GetRoundedRectanglePath(rect, radius, roundTopLeft:=False, roundTopRight:=True, roundBottomRight:=True, roundBottomLeft:=False)
            Else
                ' No rounding on middle cells, just draw normal rectangle
                path = New Drawing2D.GraphicsPath()
                path.AddRectangle(rect)
            End If

            Dim backColor As Color
            Dim foreColor As Color

            If dgv.Rows(e.RowIndex).Selected Then
                backColor = Color.FromArgb(14, 22, 33)
                foreColor = Color.FromArgb(2, 176, 117)
            Else
                Dim customColor As Color = dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.ForeColor

                ' If no custom color was set, fallback to your default Gray
                If customColor.IsEmpty Then
                    foreColor = Color.FromArgb(145, 163, 182)
                Else
                    foreColor = customColor
                End If
            End If

            Using b As New SolidBrush(backColor), pen As New Pen(backColor)
                e.Graphics.FillPath(b, path)
                e.Graphics.DrawPath(pen, path)
            End Using

            If e.Value IsNot Nothing AndAlso TypeOf e.Value Is Image Then
                Dim img As Image = CType(e.Value, Image)

                ' Center the image inside the rectangle
                Dim imgRect As New Rectangle(
                rect.X + (rect.Width - img.Width) \ 2,
                rect.Y + (rect.Height - img.Height) \ 2,
                img.Width,
                img.Height
            )
                e.Graphics.DrawImage(img, imgRect)
            ElseIf e.Value IsNot Nothing Then
                ' Draw text value centered vertically and with padding
                TextRenderer.DrawText(e.Graphics, e.FormattedValue.ToString(), e.CellStyle.Font, rect, foreColor, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak)
            End If



        End If
    End Sub
    'Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DGVCUSTOM.CellPainting, DGVSTORE.CellPainting
    '    Dim dgv As DataGridView = CType(sender, DataGridView)

    '    ' Only paint if it's a valid row and the column is visible
    '    If e.RowIndex >= 0 AndAlso e.ColumnIndex >= 0 Then
    '        e.Handled = True
    '        e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias

    '        ' Dim Tclient As BTClient = DirectCast(dgv.Rows(e.RowIndex).Cells(0).Tag, BTClient)

    '        Dim rect As Rectangle = e.CellBounds
    '        rect.Inflate(0, -2)

    '        ' Paint the DGV background first (avoid black gaps)
    '        Using bg As New SolidBrush(Color.FromArgb(6, 10, 15))
    '            e.Graphics.FillRectangle(bg, e.CellBounds)
    '        End Using


    '        Dim radius As Integer = 15

    '        Dim path As Drawing2D.GraphicsPath = Nothing

    '        Dim colIndex As Integer = e.ColumnIndex
    '        Dim lastColIndex As Integer = dgv.ColumnCount - 1

    '        ' Determine which corners to round
    '        If colIndex = 0 Then
    '            ' Round left side only (top-left and bottom-left)
    '            DGVCUSTOM.Rows(e.RowIndex).Cells(0).Style.Padding = New Padding(0)


    '            path = GetRoundedRectanglePath(rect, radius, roundTopLeft:=True, roundTopRight:=False, roundBottomRight:=False, roundBottomLeft:=True)
    '        ElseIf colIndex = lastColIndex Then
    '            ' Round right side only (top-right and bottom-right)
    '            path = GetRoundedRectanglePath(rect, radius, roundTopLeft:=False, roundTopRight:=True, roundBottomRight:=True, roundBottomLeft:=False)
    '        Else
    '            ' No rounding on middle cells, just draw normal rectangle
    '            path = New Drawing2D.GraphicsPath()
    '            path.AddRectangle(rect)
    '        End If

    '        Dim backColor As Color
    '        Dim foreColor As Color

    '        If dgv.Rows(e.RowIndex).Selected Then
    '            backColor = Color.FromArgb(14, 22, 33)
    '            foreColor = Color.FromArgb(2, 176, 117)
    '        Else
    '            Dim customColor As Color = dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Style.ForeColor

    '            ' If no custom color was set, fallback to your default Gray
    '            If customColor.IsEmpty Then
    '                foreColor = Color.FromArgb(145, 163, 182)
    '            Else
    '                foreColor = customColor
    '            End If
    '        End If

    '        Using b As New SolidBrush(backColor), pen As New Pen(backColor)
    '            e.Graphics.FillPath(b, path)
    '            e.Graphics.DrawPath(pen, path)
    '        End Using

    '        If e.Value IsNot Nothing AndAlso TypeOf e.Value Is Image Then
    '            Dim img As Image = CType(e.Value, Image)

    '            ' Center the image inside the rectangle
    '            Dim imgRect As New Rectangle(
    '            rect.X + (rect.Width - img.Width) \ 2,
    '            rect.Y + (rect.Height - img.Height) \ 2,
    '            img.Width,
    '            img.Height
    '        )
    '            e.Graphics.DrawImage(img, imgRect)
    '        ElseIf e.Value IsNot Nothing Then
    '            ' Draw text value centered vertically and with padding
    '            TextRenderer.DrawText(e.Graphics, e.FormattedValue.ToString(), e.CellStyle.Font, rect, foreColor, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak)
    '        End If



    '    End If
    'End Sub
    Private Sub BTApps_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetDoubleBuffered(DGVCUSTOM)
        SetDoubleBuffered(DGVSTORE)
        With DGVCUSTOM
            .EnableHeadersVisualStyles = False
            .CellBorderStyle = DataGridViewCellBorderStyle.None
            .RowHeadersVisible = False
            .GridColor = Color.FromArgb(6, 10, 15)
            .BackgroundColor = Color.FromArgb(6, 10, 15)
            .DefaultCellStyle.BackColor = Color.FromArgb(6, 10, 15)
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(14, 22, 33)
        End With
        With DGVSTORE
            .EnableHeadersVisualStyles = False
            .CellBorderStyle = DataGridViewCellBorderStyle.None
            .RowHeadersVisible = False
            .GridColor = Color.FromArgb(6, 10, 15)
            .BackgroundColor = Color.FromArgb(6, 10, 15)
            .DefaultCellStyle.BackColor = Color.FromArgb(6, 10, 15)
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(14, 22, 33)
        End With


        If Not Directory.Exists(StoreCash_Path) Then
            Directory.CreateDirectory(StoreCash_Path)
        End If
        Me.mytitle.Text = AppsManagerstr
        IamAlive = True
        translateme()
        FetchStoreWrkr.RunWorkerAsync()
        FetchCustomwrkr.RunWorkerAsync()
    End Sub

    Private Sub refpasses_Click(sender As Object, e As EventArgs) Handles downbtn.Click

        Dim downform As downloader = Nothing
        Dim appico As Bitmap = Nothing
        Dim apppkg As String = Nothing
        Dim appstate As String = Nothing
        Dim tserver As ServersInfo = Nothing
        Select Case tabsapps.SelectedTab.TabIndex
            Case 0
                If Not DGVSTORE.Rows.Count > 0 Then
                    BTAlerter.infos("No Apps found , try create new")
                    Return
                End If

                If Not DGVSTORE.SelectedRows.Count > 0 Then
                    BTAlerter.infos("Select app to download")
                    Return
                End If
                downform = New downloader
                downform.istore = True
                appico = DGVSTORE.SelectedRows(0).Cells(0).Value
                apppkg = DGVSTORE.SelectedRows(0).Cells(2).Value
                downform.mytitle.Text = Downloadingstr & " | " & storeappstr & " | " & apppkg

                appstate = DGVSTORE.SelectedRows(0).Cells(5).Value



            Case 1
                If Not DGVCUSTOM.Rows.Count > 0 Then
                    BTAlerter.infos("No Apps found , try create new")
                    Return
                End If

                If Not DGVCUSTOM.SelectedRows.Count > 0 Then
                    BTAlerter.infos("Select app to download")
                    Return
                End If
                downform = New downloader
                downform.istore = False
                appico = DGVCUSTOM.SelectedRows(0).Cells(0).Value
                apppkg = DGVCUSTOM.SelectedRows(0).Cells(2).Value
                downform.mytitle.Text = Downloadingstr & " | " & customappstr & " | " & apppkg
                tserver = DirectCast(DGVCUSTOM.SelectedRows(0).Tag, ServersInfo)
                appstate = DGVCUSTOM.SelectedRows(0).Cells(4).Value

            Case Else
                Exit Sub
        End Select

        If downform IsNot Nothing Then

            If appstate = "onbuild" Then
                BTAlerter.infos(buildnowstr)
                Return
            End If

            If appstate = "failed" Then
                BTAlerter.infos(buildfailstr)
                deleteapp()
                Return
            End If

            If appstate = "finished" AndAlso tserver IsNot Nothing Then
                Dim nxtkey As String = ServersMgr.GetServerNextKey(tserver.Address)
                downform.apppkg = apppkg
                downform.serverip = tserver.Address
                downform.httpClient = tserver.MainhttpClient
                downform.nextkey = nxtkey
                downform.PictureBox1.Image = appico

                downform.Show()
            End If


        End If



    End Sub

    Private Sub dellall_Click(sender As Object, e As EventArgs) Handles dellall.Click
        If MyMsg.Show(confirmstr, deleappstr, msgtype.Confirm, True) = DialogResult.OK Then
            deleteapp()
        End If

    End Sub
    Private Async Sub deleteapp()
        Dim apppkg As String = Nothing
        Dim tserver As ServersInfo = Nothing
        Dim istore As Boolean = Nothing

        Select Case tabsapps.SelectedTab.TabIndex
            Case 0
                If Not DGVSTORE.Rows.Count > 0 Then
                    BTAlerter.infos("No Apps found , try create new")
                    Return
                End If

                If Not DGVSTORE.SelectedRows.Count > 0 Then
                    BTAlerter.infos("Select app to download")
                    Return
                End If

                apppkg = DGVSTORE.SelectedRows(0).Cells(2).Value
                tserver = DirectCast(DGVSTORE.SelectedRows(0).Tag, ServersInfo)
                istore = True
            Case 1
                If Not DGVCUSTOM.Rows.Count > 0 Then
                    BTAlerter.infos("No Apps found , try create new")
                    Return
                End If

                If Not DGVCUSTOM.SelectedRows.Count > 0 Then
                    BTAlerter.infos("Select app to download")
                    Return
                End If
                apppkg = DGVCUSTOM.SelectedRows(0).Cells(2).Value
                tserver = DirectCast(DGVCUSTOM.SelectedRows(0).Tag, ServersInfo)
                istore = False
            Case Else
                Exit Sub
        End Select

        If apppkg IsNot Nothing AndAlso tserver IsNot Nothing Then
            Dim Randomkey As String = RandomString(32)
            Dim nxtkey As String = ServersMgr.GetServerNextKey(tserver.Address)
            Dim params = New With {
                 Key .subcom = "delete",
                 Key .ran_key = Randomkey,
                 Key .appid = apppkg,
                 Key .chk = nxtkey
            }

            Dim result As (Boolean, Object)
            If istore Then
                result = Await FetchAppsAPI(params, tserver.MainhttpClient, tserver.Address)
            Else
                result = Await FetchCustomAPI(params, tserver.MainhttpClient, tserver.Address)
            End If
            If result.Item1 Then
                BTAlerter.Success(result.Item2)
                If istore Then
                    DGVSTORE.Rows.Remove(DGVSTORE.SelectedRows(0))
                Else
                    DGVCUSTOM.Rows.Remove(DGVCUSTOM.SelectedRows(0))
                End If
            Else
                BTAlerter.erroes(result.Item2)
            End If
        End If
    End Sub

    Dim chachedstore As ImageList
    Private AddedAppIds As New HashSet(Of String)

    Private Async Sub fetchworker_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles FetchStoreWrkr.DoWork
        Dim Randomkey As String = RandomString(32)
        Dim curntTabname As String = tabsapps.TabPages(0).Text
        chachedstore = New ImageList
        chachedstore.ImageSize = New Size(32, 32)
        chachedstore.ColorDepth = ColorDepth.Depth32Bit
        While IamAlive
            Try
                For Each srv As ServersInfo In allservers

                    Dim nxtkey As String = ServersMgr.GetServerNextKey(srv.Address)
                    Dim params = New With {
                Key .subcom = "load",
                Key .ran_key = Randomkey,
                Key .chk = nxtkey
            }

                    Dim result = Await FetchAppsAPI(params, srv.MainhttpClient, srv.Address)

                    If result.Item1 Then
                        Dim response As String = result.Item2.Replace("\", "").Trim("""")
                        Dim datajson As String = Nothing

                        Try
                            datajson = DecryptReply(Randomkey, "BT-MOB" & "!B6twG9+&U", response)
                        Catch
                            datajson = Nothing
                        End Try

                        If Not isEmpty(datajson) AndAlso datajson.StartsWith("[") AndAlso datajson.EndsWith("]") Then

                            Dim jsonArray As JArray = JArray.Parse(datajson)

                            For Each row As JObject In jsonArray

                                Dim app_id As String = row("app_id").ToString()
                                If AddedAppIds.Contains($"{srv.Address}:{app_id}") Then
                                    Continue For ' skip duplicates
                                End If

                                Dim app_name As String = If(row("app_name")?.ToString(), "")
                                Dim app_size As String = If(row("app_size")?.ToString(), "")
                                Dim app_date As String = If(row("app_date")?.ToString(), "")
                                Dim app_folder As String = If(row("app_folder")?.ToString(), "")
                                Dim app_ico_path As String = If(row("app_ico")?.ToString(), "")
                                Dim build_state As String = If(row("build_state")?.ToString(), "")
                                Dim app_ver As String = If(row("app_ver")?.ToString(), "")

                                Try
                                    Dim appicon As Bitmap = Nothing

                                    If chachedstore.Images.ContainsKey(app_ico_path) Then
                                        appicon = chachedstore.Images(app_ico_path)
                                    Else
                                        appicon = ResizeImage(GetImageFromUrl(srv.Address & "/yaarsa/" & app_ico_path), New Size(32, 32))
                                        chachedstore.Images.Add(app_ico_path, appicon)
                                    End If

                                    'Insert row directly in UI
                                    Me.Invoke(Sub()
                                                  Dim rowIndex As Integer =
                                              DGVSTORE.Rows.Add(appicon, app_name, app_id, app_date, app_size, build_state, app_ver, srv.Address)

                                                  DGVSTORE.Rows(rowIndex).Tag = srv
                                                  AddedAppIds.Add($"{srv.Address}:{app_id}")  ' Mark as added
                                                  dellall.Enabled = True
                                                  storestate.Text = "Store Apps: " & DGVSTORE.Rows.Count.ToString()
                                                  tabsapps.TabPages(0).Text = $"{DGVSTORE.Rows.Count} {curntTabname}"
                                              End Sub)

                                Catch ex As Exception
                                    'ignore item-level failure
                                End Try

                            Next

                        Else
                            Me.Invoke(Sub()
                                          storestate.Text = BTConst.smthngwrongstr
                                          tabsapps.TabPages(0).Text = $"{DGVSTORE.Rows.Count} {curntTabname}"
                                      End Sub)
                        End If

                    Else
                        Me.Invoke(Sub()
                                      BTAlerter.erroes(result.Item2)
                                      tabsapps.TabPages(0).Text = $"{DGVSTORE.Rows.Count} {curntTabname}"
                                  End Sub)
                    End If

                Next

            Catch ex As Exception
                Log_e("fetchworker", EXtoString(ex))
            End Try

            Threading.Thread.Sleep(10000)

        End While
    End Sub


    Private Sub BTApps_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        IamAlive = False
    End Sub

    Private Async Sub FetchCustomwrkr_DoWork(sender As Object, e As System.ComponentModel.DoWorkEventArgs) Handles FetchCustomwrkr.DoWork
        Dim Randomkey As String = RandomString(32)
        Dim curntTabname As String = tabsapps.TabPages(1).Text
        While IamAlive
            Try
                For Each srv As ServersInfo In allservers

                    Dim nxtkey As String = ServersMgr.GetServerNextKey(srv.Address)

                    Dim params = New With {
                        Key .subcom = "load",
                        Key .ran_key = Randomkey,
                        Key .chk = nxtkey
                    }

                    Dim result = Await FetchCustomAPI(params, srv.MainhttpClient, srv.Address)

                    If result.Item1 Then

                        Dim response As String = result.Item2.Replace("\", "").Trim("""")
                        Dim datajson As String = Nothing

                        Try
                            datajson = DecryptReply(Randomkey, "BT-MOB" & "!B6twG9+&U", response)
                        Catch
                            datajson = Nothing
                        End Try

                        If Not isEmpty(datajson) AndAlso datajson.StartsWith("[") AndAlso datajson.EndsWith("]") Then

                            Dim jsonArray As JArray = JArray.Parse(datajson)

                            For Each row As JObject In jsonArray

                                'app_package, appname, app_ico, build_date, build_state

                                Dim app_id As String = row("app_package").ToString()

                                ' Avoid adding duplicates
                                If AddedAppIds.Contains($"{srv.Address}:{app_id}") Then
                                    Continue For ' skip duplicates
                                End If


                                Dim app_name As String = If(row("appname")?.ToString(), "")
                                Dim app_ico_path As String = If(row("app_ico")?.ToString(), "")
                                Dim app_date As String = If(row("build_date")?.ToString(), "")
                                Dim build_state As String = If(row("build_state")?.ToString(), "")
                                Dim app_ver As String = If(row("app_ver")?.ToString(), "")

                                Try
                                    Dim appicon As Bitmap = Nothing
                                    Dim cachedFilePath As String = Path.Combine(StoreCash_Path, app_id & ".png")

                                    If File.Exists(cachedFilePath) Then
                                        appicon = ResizeImage(Image.FromFile(cachedFilePath), New Size(32, 32))
                                    Else
                                        Dim fullUrl As String = BTConst.getApiUrl(rootdir_storage & app_ico_path, srv.Address)
                                        appicon = ResizeImage(GetImageFromUrl(fullUrl), New Size(32, 32))
                                        appicon.Save(cachedFilePath)
                                    End If

                                    ' Add directly to DataGridView
                                    Me.Invoke(Sub()

                                                  Dim idx As Integer =
                                                      DGVCUSTOM.Rows.Add(appicon, app_name, app_id, app_date, build_state, app_ver, srv.Address)

                                                  DGVCUSTOM.Rows(idx).Tag = srv

                                                  AddedAppIds.Add($"{srv.Address}:{app_id}")

                                                  dellall.Enabled = True
                                                  customstate.Text = "Custom Apps: " & DGVCUSTOM.Rows.Count.ToString()
                                                  tabsapps.TabPages(1).Text = $"{DGVCUSTOM.Rows.Count} {curntTabname}"

                                              End Sub)

                                Catch ex As Exception
                                    ' item-level ignore
                                End Try

                            Next

                        Else
                            Me.Invoke(Sub()
                                          customstate.Text = BTConst.smthngwrongstr
                                          tabsapps.TabPages(1).Text = $"{DGVCUSTOM.Rows.Count} {curntTabname}"
                                      End Sub)
                        End If

                    Else
                        Me.Invoke(Sub()
                                      BTAlerter.erroes(result.Item2)
                                      tabsapps.TabPages(1).Text = $"{DGVCUSTOM.Rows.Count} {curntTabname}"
                                  End Sub)
                    End If

                Next

            Catch ex As Exception
                Log_e("FetchCustomwrkr", EXtoString(ex))
            End Try

            Threading.Thread.Sleep(10000)

        End While

    End Sub

    'Private Sub DrakeUIButtonIcon1_Click(sender As Object, e As EventArgs)
    '    Dim appmaker As New ApkMaker(nextkey, httpClients)
    '    appmaker.Show()

    '    Me.Close()
    'End Sub
End Class