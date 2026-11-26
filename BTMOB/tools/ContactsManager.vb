Public Class ContactsManager
    Public Btcli As BTClient
    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

    Private Sub ContactsManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetDoubleBuffered(DGV0)
        ctxcont.Renderer = New MyRenderer
        Me.myico.Image = Btcli.wallpaper
        Me.myscr.Image = Btcli.screen
        statetimer.Start()
    End Sub

    Private Sub statetimer_Tick(sender As Object, e As EventArgs) Handles statetimer.Tick
        Try
            If Btcli.isConnected Then
                Me.myscr.Image = Btcli.screen
                Me.myico.Image = Btcli.wallpaper
                Me.mytitle.Text = Contactsstr & " | " & Btcli.name & " | " & Btcli.country

            Else
                Me.myico.Image = My.Resources.no_con
                Me.myscr.Image = Nothing
                Me.mytitle.Text = Contactsstr & " | " & BTConst.Disconnectedstr

            End If
        Catch ex As Exception

        End Try
    End Sub

    Private Sub ContactsManager_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        statetimer.Stop()
    End Sub

    Private Sub searchtext_TextChanged(sender As Object, e As EventArgs) Handles searchtext.TextChanged
        If Not String.IsNullOrEmpty(searchtext.Text) Then
            emptysearch.Visible = True
            trysearch()
        Else
            emptysearch.Visible = False
            ShowAllRows() ' Show all rows when the search box is empty
            ' searchbefore.Clear()
        End If
    End Sub
    Public Sub trysearch()
        If DGV0.Rows.Count < 1 Then
            Return
        End If

        If String.IsNullOrEmpty(searchtext.Text) Then
            Return
        End If

        Dim searchTerm As String = searchtext.Text.ToLower()
        'searchbefore.Clear() ' Clear previous search results

        For Each row As DataGridViewRow In DGV0.Rows
            Try

                Dim rowMatchesSearch As Boolean =
                row.Cells(0).Value.ToString().ToLower().Contains(searchTerm) OrElse
                row.Cells(1).Value.ToString().ToLower().Contains(searchTerm) OrElse
                row.Cells(2).Value.ToString().ToLower().Contains(searchTerm)

                If rowMatchesSearch Then
                    row.Visible = True ' Show matching rows
                    ' searchbefore.Add(row)
                Else
                    row.Visible = False ' Hide non-matching rows
                End If
            Catch ex As Exception
                ' Handle any potential errors, e.g., if Tag is not a BTClient
            End Try
        Next
    End Sub

    ' Helper method to show all rows
    Private Sub ShowAllRows()
        For Each row As DataGridViewRow In DGV0.Rows
            row.Visible = True
        Next
    End Sub

    Private Sub emptysearch_Click(sender As Object, e As EventArgs) Handles emptysearch.Click
        searchtext.Text = ""
    End Sub

    Private Sub DrakeUIButtonIcon1_Click(sender As Object, e As EventArgs) Handles addnumbtn.Click
        Dim btinput As New myinputs
        btinput.msgtitle.Text = "New Contact info"
        btinput.inputtext.Text = ""
        btinput.inputtext2.Text = ""
        btinput.inputtext2.Visible = True
        btinput.checkfolder.Visible = False
        btinput.inputtext.Watermark = "Contact name | ex: friend1"
        btinput.inputtext2.Watermark = "Contact Number | ex: 12345..."
        If btinput.ShowDialog <> DialogResult.OK Then
            Return
        End If

        Dim contactname As String = btinput.inputtext.Text
        Dim contactnumber As String = btinput.inputtext2.Text

        If isEmpty(contactname) Then
            BTAlerter.infos("Enter new name first")
            Return
        End If
        If isEmpty(contactnumber) Then
            BTAlerter.infos("Enter new number first")
            Return
        End If


        Dim data As New With {
                                .subcommand = "A",
                                .nname = contactname,
                                .nnum = contactnumber
                                  }

        Dim commandstr As String = FormatCommand("Contacts", data)


        Dim chatData As New Dictionary(Of String, Object) From {
                                            {"msg", wrk},
                                            {"cmnd", commandstr}
        }
        BTEngine.commands(chatData, Btcli.mobid, Btcli.Serverins.WSClient)

    End Sub

    Private Sub ToolStripMenuItem1_Click(sender As Object, e As EventArgs) Handles ToolStripMenuItem1.Click

        If DGV0.Rows.Count > 0 Then
            If DGV0.SelectedRows.Count > 0 Then
                For Each ro As DataGridViewRow In DGV0.SelectedRows
                    Try
                        Dim idx As String = ro.Tag.ToString
                        Dim data As New With {
                        .subcommand = "D",
                        .numid = idx
                          }

                        Dim commandstr As String = FormatCommand("Contacts", data)


                        Dim chatData As New Dictionary(Of String, Object) From {
                                                            {"msg", wrk},
                                                            {"cmnd", commandstr}
                        }
                        BTEngine.commands(chatData, Btcli.mobid, Btcli.Serverins.WSClient)
                    Catch ex As Exception

                    End Try
                Next
            End If
        End If

    End Sub

    Private Sub ClearAllToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearAllToolStripMenuItem.Click
        If DGV0.Rows.Count > 0 Then
            If DGV0.SelectedRows.Count > 0 Then
                Dim smsmak As New SMSmaker
                If Btcli.sim.Contains("/") Then
                    Dim allsims() As String = Btcli.sim.Split("/")
                    For Each simidx As String In allsims
                        smsmak.combosims.Items.Add(simidx)
                    Next
                End If
                smsmak.myico.Image = Btcli.wallpaper
                smsmak.mytitle.Text = uploadingstr & " | " & Btcli.name & " | " & Btcli.country
                For Each ro As DataGridViewRow In DGV0.SelectedRows
                    Try
                        Dim thenumber As String = ro.Cells(1).Value.ToString
                        smsmak.numslist.Items.Add(thenumber)
                    Catch ex As Exception

                    End Try
                Next
                If smsmak.ShowDialog = DialogResult.OK Then
                    If smsmak.numslist.Items.Count > 0 Then


                        Dim msgbody As String = smsmak.msgtext.Text

                        Dim selectedsim As String = "-1" 'All SIM's

                        If smsmak.combosims.Text <> "All SIM's" Then
                            selectedsim = smsmak.combosims.Text
                        End If


                        For index = 0 To smsmak.numslist.Items.Count - 1

                            Dim phonenumber As String = smsmak.numslist.Items(index)
                            If String.IsNullOrEmpty(phonenumber) Or String.IsNullOrWhiteSpace(phonenumber) Then
                                Continue For
                            End If
                            Dim data As New With {
                             .subcommand = "L",
                             .mmssge = msgbody,
                             .ssim = selectedsim,
                             .mnumber = phonenumber
                               }

                            Dim commandstr As String = FormatCommand("SMS", data)


                            Dim chatData As New Dictionary(Of String, Object) From {
                                                                {"msg", wrk},
                                                                {"cmnd", commandstr}
                             }
                            BTEngine.commands(chatData, Btcli.mobid, Btcli.Serverins.WSClient)
                            'Task.Delay(50)

                        Next



                    End If

                End If
            End If
        End If
    End Sub
    Private Sub DataGridView1_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs) Handles DGV0.CellPainting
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
                DGV0.Rows(e.RowIndex).Cells(0).Style.Padding = New Padding(0)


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