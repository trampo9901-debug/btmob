Public Class MyRenderer
    Inherits ToolStripProfessionalRenderer

    ' Remove all borders
    Protected Overrides Sub OnRenderToolStripBorder(e As ToolStripRenderEventArgs)
        ' No border
    End Sub

    Protected Overrides Sub OnRenderImageMargin(e As ToolStripRenderEventArgs)
        e.Graphics.FillRectangle(New SolidBrush(Color.FromArgb(14, 22, 33)), e.AffectedBounds)
    End Sub

    Protected Overrides Sub OnRenderSeparator(e As ToolStripSeparatorRenderEventArgs)
        ' No separator
    End Sub

    Protected Overrides Sub OnRenderToolStripBackground(e As ToolStripRenderEventArgs)
        e.Graphics.FillRectangle(New SolidBrush(Color.FromArgb(14, 22, 33)),
                                 e.ToolStrip.ClientRectangle)
    End Sub

    ' Background for items (hover + normal)
    Protected Overrides Sub OnRenderMenuItemBackground(e As ToolStripItemRenderEventArgs)
        Dim r As New Rectangle(Point.Empty, e.Item.Size)

        If e.Item.Selected Then
            e.Graphics.FillRectangle(New SolidBrush(Color.DarkSlateGray), r)
        Else
            e.Graphics.FillRectangle(New SolidBrush(Color.FromArgb(14, 22, 33)), r)
        End If
    End Sub

    ' Custom text color
    Protected Overrides Sub OnRenderItemText(e As ToolStripItemTextRenderEventArgs)
        If e.Item.Selected Then
            e.TextColor = Color.FromArgb(38, 216, 167)   ' <-- hover text color
        Else
            e.TextColor = Color.White                    ' normal text color
        End If

        MyBase.OnRenderItemText(e)
    End Sub

    ' Custom arrow color on hover
    Protected Overrides Sub OnRenderArrow(e As ToolStripArrowRenderEventArgs)
        Dim arrowColor As Color

        If e.Item.Selected Then
            arrowColor = Color.FromArgb(38, 216, 167)  ' hover arrow color
        Else
            arrowColor = Color.White                   ' normal arrow color
        End If

        Using b As New SolidBrush(arrowColor)
            Dim midY As Integer = e.ArrowRectangle.Top + (e.ArrowRectangle.Height \ 2)

            Dim pts As Point() = {
                New Point(e.ArrowRectangle.Left, midY - 4),
                New Point(e.ArrowRectangle.Left, midY + 4),
                New Point(e.ArrowRectangle.Right, midY)
            }

            e.Graphics.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            e.Graphics.FillPolygon(b, pts)
        End Using
    End Sub

End Class
