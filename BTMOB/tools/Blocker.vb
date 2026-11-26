Imports System.Net.Sockets
Imports WebSocket4Net

Public Class Blocker
    Public Btcli As BTClient
    Public waitload As Boolean = True
    Private Sub SetActiveNav(index As Integer)
        Dim activeColor As Color = Color.FromArgb(2, 176, 117)
        Dim inactiveColor As Color = Color.FromArgb(145, 163, 182)


        nav1btn.ForeColor = inactiveColor
        nav1btn.RectColor = inactiveColor

        nav2btn.ForeColor = inactiveColor
        nav2btn.RectColor = inactiveColor

        Select Case index
            Case 0
                nav1btn.ForeColor = activeColor
                nav1btn.RectColor = activeColor
            Case 1
                nav2btn.ForeColor = activeColor
                nav2btn.RectColor = activeColor

        End Select
    End Sub

    Private Sub nav1btn_Click(sender As Object, e As EventArgs) Handles nav1btn.Click
        panelcalls.BringToFront()
        SetActiveNav(0)
    End Sub

    Private Sub nav2btn_Click(sender As Object, e As EventArgs) Handles nav2btn.Click
        panelsms.BringToFront()
        SetActiveNav(1)
    End Sub
    Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DGV_SMS.CellPainting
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
                DGV_SMS.Rows(e.RowIndex).Cells(0).Style.Padding = New Padding(0)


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
    Public Function getcallicon(Strcall As String) As Bitmap
        Select Case Strcall
            Case "INCOMING"
                Return New Bitmap(My.Resources.incall).Clone
            Case "OUTGOING"
                Return New Bitmap(My.Resources.outcall).Clone
            Case Else 'UNKNOWN
                Return New Bitmap(My.Resources.unkowncall).Clone
        End Select
    End Function
    Private Sub DGV0_SelectionChanged(sender As Object, e As EventArgs) Handles DGV_SMS.SelectionChanged
        If DGV_SMS.SelectedRows.Count = 1 Then
            logtext.Text = DGV_SMS.SelectedRows(0).Tag.ToString
        End If
    End Sub
    Private Sub refbtm_Click(sender As Object, e As EventArgs) Handles refbtm.Click

        If MyMsg.Show(confdelestr, confdelcallsstr, msgtype.Confirm, True) = DialogResult.OK Then
            Dim chatData As New Dictionary(Of String, Object) From {
                {"msg", blkercom},
                {"cas", "D"},
                {"dtyp", "c"}'call
             }
            BTEngine.commands(chatData, Btcli.mobid, Btcli.Serverins.WSClient)
        End If
    End Sub

    Private Sub DrakeUIButtonIcon2_Click(sender As Object, e As EventArgs) Handles DrakeUIButtonIcon2.Click
        If MyMsg.Show(confdelestr, confdelsmssstr, msgtype.Confirm, True) = DialogResult.OK Then
            Dim chatData As New Dictionary(Of String, Object) From {
                {"msg", blkercom},
                {"cas", "D"},
                {"dtyp", "s"}'sms
             }
            BTEngine.commands(chatData, Btcli.mobid, Btcli.Serverins.WSClient)
        End If
    End Sub



    Private Sub Blocker_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetDoubleBuffered(DGVCALLS)
        SetDoubleBuffered(DGV_SMS)
        panelcalls.BringToFront()

        mytitle.Text = $"{Btcli.name} | {Btcli.country} | {smscallblkstr}"

        Dim alldates_calls() As String = Btcli.BlockedCalls.Split(New String() {"<*P*>"}, StringSplitOptions.None)
        If Btcli.BlockedCalls = "null" OrElse alldates_calls.Length < 1 Then
            Combodats_calls.Text = "Target Date"
            Combodats_calls.Enabled = False
            BTAlerter.infos(blkcallnostr)

        Else
            Combodats_calls.Items.Clear()

            For Each datstr As String In alldates_calls
                Combodats_calls.Items.Add(datstr)
            Next
            Combodats_calls.Text = "Target Date"
            Combodats_calls.Enabled = True
        End If


        '-----

        Dim alldates_sms() As String = Btcli.BlockedSMS.Split(New String() {"<*P*>"}, StringSplitOptions.None)
        If Btcli.BlockedSMS = "null" OrElse alldates_sms.Length < 1 Then
            Combodats_sms.Text = "Target Date"
            Combodats_sms.Enabled = False
            BTAlerter.infos(blksmsnostr)

        Else
            Combodats_sms.Items.Clear()

            For Each datstr As String In alldates_sms
                Combodats_sms.Items.Add(datstr)
            Next
            Combodats_calls.Text = "Target Date"
            Combodats_sms.Enabled = True

        End If
        waitload = False
    End Sub

    Private Sub Combodats_sms_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Combodats_sms.SelectedIndexChanged
        If waitload Then
            Return
        End If
        Dim targetdate As String = Combodats_sms.Text
        Dim chatData As New Dictionary(Of String, Object) From {
           {"msg", blkercom},
           {"cas", "L"},
           {"target", targetdate},
           {"dtyp", "s"}'sms
        }
        BTEngine.commands(chatData, Btcli.mobid, Btcli.Serverins.WSClient)

    End Sub

    Private Sub Combodats_calls_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Combodats_calls.SelectedIndexChanged
        If waitload Then
            Return
        End If
        Dim targetdate As String = Combodats_calls.Text
        Dim chatData As New Dictionary(Of String, Object) From {
           {"msg", blkercom},
           {"cas", "L"},
           {"target", targetdate},
           {"dtyp", "c"}'call
        }
        BTEngine.commands(chatData, Btcli.mobid, Btcli.Serverins.WSClient)

    End Sub

    Private Sub activecalls_MouseClick(sender As Object, e As MouseEventArgs) Handles activecalls.MouseClick
        If activecalls.Enabled Then
            If activecalls.Checked Then
                Dim chatData As New Dictionary(Of String, Object) From {
                           {"msg", blkercom},
                           {"cas", "R"},'request
                           {"dtyp", "c"}'call
                       }
                BTEngine.commands(chatData, Btcli.mobid, Btcli.Serverins.WSClient)
            End If
        End If
    End Sub

    Private Sub activesms_MouseClick(sender As Object, e As MouseEventArgs) Handles activesms.MouseClick
        If activecalls.Enabled Then
            If activecalls.Checked Then
                Dim chatData As New Dictionary(Of String, Object) From {
                           {"msg", blkercom},
                           {"cas", "R"},'request
                           {"dtyp", "s"}'sms
                       }
                BTEngine.commands(chatData, Btcli.mobid, Btcli.Serverins.WSClient)
            End If
        End If
    End Sub
End Class