Imports System.Drawing.Imaging
Imports System.IO
Imports System.Security.Cryptography

Public Class BTBroadcast

    Private iconpath As String = Nothing
    Public listclients As New List(Of BTClient)
    Public Selectedids As New List(Of String)
    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Private Sub translateme()
        Select Case BTRegistry.GetValue(Regz.Language, "null")

            Case "AR"
                titletxt.Text = "العنوان"
                Label1.Text = "الرسالة"
                Label2.Text = "الأمر"
                Label3.Text = "طريقة العرض"
                Label4.Text = "ايقونة"
                sndbtn.Text = "إرسال"


                Exit Select
            Case "CN" ' Chinese
                titletxt.Text = "标题"
                Label1.Text = "消息"
                Label2.Text = "命令"
                Label3.Text = "视图方式"
                Label4.Text = "图标"
                sndbtn.Text = "发送"
                Exit Select

            Case "RU" ' Russian
                titletxt.Text = "Заголовок"
                Label1.Text = "Сообщение"
                Label2.Text = "Команда"
                Label3.Text = "Режим просмотра"
                Label4.Text = "Иконка"
                sndbtn.Text = "Отправить"
                Exit Select

            Case "TR" ' Turkish
                titletxt.Text = "Başlık"
                Label1.Text = "Mesaj"
                Label2.Text = "Komut"
                Label3.Text = "Görünüm Şekli"
                Label4.Text = "Simge"
                sndbtn.Text = "Gönder"
                Exit Select
            Case "SP" ' Spanish
                titletxt.Text = "Título"
                Label1.Text = "Mensaje"
                Label2.Text = "Comando"
                Label3.Text = "Estilo de Apariencia"
                Label4.Text = "Ícono"
                sndbtn.Text = "Enviar"
                Exit Select

            Case "PR" ' Brazilian Portuguese
                titletxt.Text = "Título"
                Label1.Text = "Mensagem"
                Label2.Text = "Comando"
                Label3.Text = "Estilo de Aparência"
                Label4.Text = "Ícone"
                sndbtn.Text = "Enviar"
                Exit Select

            Case Else

        End Select
    End Sub
    Private Sub BTBroadcast_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.mytitle.Text = Broadcaststr
        For Each cli As BTClient In listclients
            Dim rowid As Integer = DGVC.Rows.Add(True, cli.wallpaper, cli.name)
            DGVC.Rows(rowid).Tag = cli.mobid
            DGVC.Rows(rowid).Cells(0).Tag = cli.Serverins
        Next
    End Sub

    Private Sub comboactions_SelectedIndexChanged(sender As Object, e As EventArgs) Handles comboactions.SelectedIndexChanged
        Select Case comboactions.Text
            Case "Nothing"
                actoninput.Visible = False
            Case "Open link"
                actoninput.Watermark = "Website link"
                actoninput.Visible = True
            Case "Open app"
                actoninput.Watermark = "App ID"
                actoninput.Visible = True
            Case Else
                comboactions.Text = "Nothing"
        End Select
    End Sub

    Private Sub combostyles_SelectedIndexChanged(sender As Object, e As EventArgs) Handles combostyles.SelectedIndexChanged
        Select Case combostyles.Text
            Case "Alert dialog"
                panelicon.Visible = True
            Case Else
                combostyles.Text = "Notification"
                panelicon.Visible = False
        End Select
    End Sub

    Private Sub DrakeUIButtonIcon2_Click(sender As Object, e As EventArgs) Handles selectico.Click
        Dim openFD As New OpenFileDialog


        openFD.Title = "Select icon (.png)"
        openFD.Filter = "png Files|*.png"



        Select Case openFD.ShowDialog()

            Case DialogResult.OK
                If Not IsPngImage(openFD.FileName) Then
                    BTAlerter.erroes("only select .PNG file")
                    brodicon.Image = Nothing
                    iconpath = Nothing
                    Return
                End If
                iconpath = openFD.FileName
                brodicon.Image = ResizeImage(Image.FromFile(openFD.FileName), New Size(75, 75))
            Case Else
                brodicon.Image = Nothing
                iconpath = Nothing
        End Select
    End Sub

    Private Sub DrakeUIButtonIcon1_Click(sender As Object, e As EventArgs) Handles sndbtn.Click
        Dim thetitle As String = titlebrod.Text
        If isEmpty(thetitle) Then
            thetitle = "   "
        End If

        Dim msgbody As String = msgtext.Text
        If isEmpty(thetitle) Then
            msgbody = "   "
        End If


        Dim thetype As String = "0"
        Dim tolunch As String = "0"
        Select Case comboactions.Text
            Case "Open link"
                thetype = "2"
                tolunch = actoninput.Text
                If isEmpty(tolunch) Then
                    BTAlerter.infos(entersitestr)
                    Exit Sub
                End If
            Case "Open app"
                thetype = "1"
                tolunch = actoninput.Text
                If isEmpty(tolunch) Then
                    BTAlerter.infos(enterappidstr)
                    Exit Sub
                End If
        End Select

        Dim stylebord As String = "N"
        Dim theico As String = "0"
        If combostyles.Text <> "Notification" Then
            stylebord = "A"
            If iconpath Is Nothing OrElse Not File.Exists(iconpath) Then
                BTAlerter.infos(selcticostr)
                Exit Sub
            End If
            Dim iconbitmap As Bitmap = ResizeImage(Image.FromFile(iconpath), New Size(75, 75))
            Dim imageBytes As Byte() = Nothing

            Using ms As New MemoryStream()
                iconbitmap.Save(ms, ImageFormat.Png)
                imageBytes = ms.ToArray()
            End Using

            theico = Convert.ToBase64String(imageBytes)

        End If

        Dim noselected As Boolean = True
        For Each cli As DataGridViewRow In DGVC.Rows
            Try
                If cli.Cells(0).Value = True Then
                    Dim servinfo As ServersInfo = DirectCast(cli.Cells(0).Tag, ServersInfo)
                    noselected = False
                    Dim mobid As String = cli.Tag.ToString
                    Dim chatData As New Dictionary(Of String, Object) From {
                            {"msg", "bc"},
                            {"subc", stylebord},
                            {"toopen", tolunch},
                            {"theype", thetype},
                            {"thetitle", thetitle},
                            {"themsg", msgbody}
                    }
                    BTEngine.commands(chatData, mobid, servinfo.WSClient)
                End If

            Catch ex As Exception

            End Try
        Next
        If noselected Then
            BTAlerter.infos(selcclistr)
        End If

    End Sub
    Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DGVC.CellPainting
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
                DGVC.Rows(e.RowIndex).Cells(0).Style.Padding = New Padding(0)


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

                If TypeOf e.Value Is Boolean Then
                    Dim isChecked As Boolean = CBool(e.Value)

                    Dim checkBoxSize As Integer = 14
                    Dim checkRect As New Rectangle(
                            rect.X + (rect.Width - checkBoxSize) \ 2,
                            rect.Y + (rect.Height - checkBoxSize) \ 2,
                            checkBoxSize,
                            checkBoxSize
                            )


                    Using p As New Pen(foreColor, 2)
                        e.Graphics.DrawRectangle(p, checkRect)
                    End Using


                    If isChecked Then
                        Dim checkPath As New Drawing2D.GraphicsPath()
                        checkPath.AddLines({
                             New Point(checkRect.Left + 3, checkRect.Top + checkBoxSize \ 2),
                             New Point(checkRect.Left + checkBoxSize \ 2 - 1, checkRect.Bottom - 3),
                             New Point(checkRect.Right - 3, checkRect.Top + 3)
                         })
                        Using p As New Pen(foreColor, 2)
                            e.Graphics.DrawPath(p, checkPath)
                        End Using
                    End If

                Else

                    TextRenderer.DrawText(e.Graphics, e.FormattedValue.ToString(), e.CellStyle.Font, rect, foreColor,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak)
                End If

            End If



        End If
    End Sub
End Class