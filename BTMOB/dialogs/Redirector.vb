Imports System.Security.AccessControl
Imports System.Windows.Input

Public Class Redirector
    Public listclients As New List(Of BTClient)
    Private Sub translateme()
        Select Case BTRegistry.GetValue(Regz.Language, "null")


            Case "AR"
                    mytitle.Text = "إرسال العملاء إلى حساب جديد"
                    titmsg1.Text = "رابط إعادة التوجيه (حساب جديد)"
                titmsg2.Text = "عنوان الخادم"
                titlemsg3.Text = "مفتاح الاتصال" 'connection key
                whtbtn.Text = "ما هذا؟"
                confbtn.Text = "موافق"

                Exit Select

                Case "CN" ' Chinese
                    mytitle.Text = "将客户发送到新帐户"
                    titmsg1.Text = "重定向链接（新帐户）"
                    titmsg2.Text = "服务器地址"
                    whtbtn.Text = "这是什么？"
                confbtn.Text = "确认"
                titlemsg3.Text = "连接密钥"

                Exit Select

                Case "RU" ' Russian
                    mytitle.Text = "Отправить клиентов на новый аккаунт"
                    titmsg1.Text = "Ссылка перенаправления (новый аккаунт)"
                    titmsg2.Text = "Адрес сервера"
                    whtbtn.Text = "Что это?"
                confbtn.Text = "Подтвердить"
                titlemsg3.Text = "Ключ подключения"

                Exit Select

                Case "TR" ' Turkish
                    mytitle.Text = "Müşterileri yeni hesaba gönder"
                    titmsg1.Text = "Yönlendirme bağlantısı (yeni hesap)"
                    titmsg2.Text = "Sunucu adresi"
                    whtbtn.Text = "Bu nedir?"
                confbtn.Text = "Onayla"
                titlemsg3.Text = "Bağlantı anahtarı"

                Exit Select

                Case "SP" ' Spanish
                    mytitle.Text = "Enviar clientes a una nueva cuenta"
                    titmsg1.Text = "Enlace de redirección (nueva cuenta)"
                    titmsg2.Text = "Dirección del servidor"
                    whtbtn.Text = "¿Qué es esto?"
                confbtn.Text = "Confirmar"
                titlemsg3.Text = "Clave de conexión"

                Exit Select

                Case "PR" ' Brazilian Portuguese
                    mytitle.Text = "Enviar clientes para nova conta"
                    titmsg1.Text = "Link de redirecionamento (nova conta)"
                    titmsg2.Text = "Endereço do servidor"
                    whtbtn.Text = "O que é isso?"
                confbtn.Text = "Confirmar"
                titlemsg3.Text = "Chave de conexão"

                Exit Select



            End Select
    End Sub
    Private Sub Redirector_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.mytitle.Text = redirctstr
        SetDoubleBuffered(DGVC)
        For Each cli As BTClient In listclients
            Dim rowid As Integer = DGVC.Rows.Add(True, cli.wallpaper, cli.name)
            DGVC.Rows(rowid).Tag = cli.mobid
            DGVC.Rows(rowid).Cells(0).Tag = cli.Serverins
        Next
        Me.naddresstext.Text = DefServer
        'conkey.Text = BTRegistry.GetValue(Regz.cokey, "")
    End Sub

    Private Sub DrakeUIButtonIcon5_Click(sender As Object, e As EventArgs) Handles whtbtn.Click
        MyMsg.Show(redirctstr, explnrestr, msgtype.Confirm, False)

    End Sub

    Private Sub sndbtn_Click(sender As Object, e As EventArgs) Handles confbtn.Click
        Dim sendto As String = nlinktext.Text
        Dim nip As String = naddresstext.Text
        Dim Nconkey As String = conkey.Text

        If isEmpty(sendto) Then
            MyMsg.Show(redrcterrstr, recplsstr, msgtype.warning, False)
            Return
        End If
        If isEmpty(Nconkey) Then
            MyMsg.Show(redrcterrstr, rednokstr, msgtype.warning, False)
            Return
        End If
        If isEmpty(nip) Then
            MyMsg.Show(redrcterrstr, recplsadstr, msgtype.warning, False)
            Return
        End If
        If sendto = BTEngine.share_link AndAlso naddresstext.Text = DefServer Then
            MyMsg.Show(redrcterrstr, redwarnstr, msgtype.warning, False)
            Return
        End If

        If MyMsg.Show(redirctstr, confredstr, msgtype.Confirm, True) <> DialogResult.OK Then
            Return
        End If

        For Each cli As DataGridViewRow In DGVC.Rows
            Try
                If cli.Cells(0).Value = True Then

                    Dim mobid As String = cli.Tag.ToString
                    Dim servinfo As ServersInfo = DirectCast(cli.Cells(0).Tag, ServersInfo)
                    Dim chatData As New Dictionary(Of String, Object) From {
                                {"msg", redirct},
                                {"relink", sendto},
                                {"rckey", Nconkey},
                                {"reip", nip}
                            }
                    BTEngine.commands(chatData, mobid, servinfo.WSClient)
                    Dim clasclient = BTEngine.GetClientById(mobid)

                    clasclient.startTime = DateTime.Now.AddSeconds(5)
                End If

            Catch ex As Exception

            End Try
        Next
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