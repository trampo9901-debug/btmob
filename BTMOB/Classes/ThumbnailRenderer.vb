Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports BrightIdeasSoftware
Imports BTMOB.filesmanager


Public Class ThumbnailRenderer
    Inherits BaseRenderer

    Public Property ThumbSize As Size = New Size(65, 65)
    Public Property CornerRadius As Integer = 8

    Public Property TileBackColor As Color = Color.FromArgb(14, 22, 33)
    Public Property TileSelectedBorderColor As Color = Color.FromArgb(2, 176, 117)

    Public Overrides Function OptionalRender(g As Graphics, bounds As Rectangle) As Boolean
        ' Only handle LargeIcon view – for Details we fall back to normal rendering
        If Me.ListView Is Nothing OrElse Me.ListView.View <> View.LargeIcon Then
            Return False
        End If

        Dim fileRow = TryCast(Me.RowObject, FileRow)
        If fileRow Is Nothing Then
            Return False
        End If

        g.SmoothingMode = SmoothingMode.AntiAlias
        g.InterpolationMode = InterpolationMode.HighQualityBicubic

        ' --- Tile rect (slightly inset from bounds so we see the container bg around it) ---
        Dim tileRect As Rectangle = Rectangle.Inflate(bounds, -4, -4)

        Using path As GraphicsPath = CreateRoundedRect(tileRect, CornerRadius)
            ' Item background (14,22,33)
            Using backBrush As New SolidBrush(TileBackColor)
                g.FillPath(backBrush, path)
            End Using

            ' Selected border (rounded)
            If Me.IsItemSelected Then
                Using pen As New Pen(TileSelectedBorderColor, 1.5F)
                    g.DrawPath(pen, path)
                End Using
            End If
        End Using

        Dim padding As Integer = 6

        ' --- Layout inside the tile ---
        Dim iconWidth As Integer = Math.Min(ThumbSize.Width, tileRect.Width - padding * 2)
        Dim iconHeight As Integer = Math.Min(ThumbSize.Height, tileRect.Height - padding * 2 - 20)

        Dim iconRect As New Rectangle(
            tileRect.X + (tileRect.Width - iconWidth) \ 2,
            tileRect.Y + padding,
            iconWidth,
            iconHeight
        )

        Dim textRect As New Rectangle(
            tileRect.X + padding,
            iconRect.Bottom + 2,
            tileRect.Width - padding * 2,
            tileRect.Bottom - (iconRect.Bottom + 2 + padding)
        )

        ' --- Draw the thumbnail (from your FileRow.Icon) ---
        Dim img As Image = fileRow.Icon
        If img IsNot Nothing Then
            DrawScaledImage(g, img, iconRect)
        End If

        ' --- Draw file name under the image ---
        Using sf As New StringFormat(StringFormatFlags.NoWrap)
            sf.Alignment = StringAlignment.Center
            sf.LineAlignment = StringAlignment.Near
            sf.Trimming = StringTrimming.EllipsisCharacter

            Dim labelText As String = If(String.IsNullOrEmpty(fileRow.Name), Me.GetText(), fileRow.Name)

            Using textBrush As Brush = Me.TextBrush
                g.DrawString(labelText, Me.Font, textBrush, textRect, sf)
            End Using
        End Using

        ' We drew everything ourselves, no default rendering
        Return True
    End Function

    Private Sub DrawScaledImage(g As Graphics, img As Image, target As Rectangle)
        If img Is Nothing OrElse target.Width <= 0 OrElse target.Height <= 0 Then Exit Sub

        Dim scale As Single = Math.Min(
            target.Width / CSng(img.Width),
            target.Height / CSng(img.Height)
        )

        Dim w As Integer = CInt(img.Width * scale)
        Dim h As Integer = CInt(img.Height * scale)

        Dim dest As New Rectangle(
            target.X + (target.Width - w) \ 2,
            target.Y + (target.Height - h) \ 2,
            w,
            h
        )

        g.DrawImage(img, dest)
    End Sub

    Private Function CreateRoundedRect(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()

        Dim diameter As Integer = radius * 2
        Dim arc As New Rectangle(rect.Location, New Size(diameter, diameter))

        ' top-left
        path.AddArc(arc, 180, 90)

        ' top-right
        arc.X = rect.Right - diameter
        path.AddArc(arc, 270, 90)

        ' bottom-right
        arc.Y = rect.Bottom - diameter
        path.AddArc(arc, 0, 90)

        ' bottom-left
        arc.X = rect.Left
        path.AddArc(arc, 90, 90)

        path.CloseFigure()
        Return path
    End Function
End Class
