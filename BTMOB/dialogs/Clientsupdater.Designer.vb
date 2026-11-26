<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Clientsupdater
    Inherits basestyle

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Clientsupdater))
        Me.WebView21 = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.linktext = New DrakeUI.Framework.DrakeUITextBox()
        Me.DrakeWidth_W2 = New DrakeUI.Framework.DrakeWidth_W()
        Me.refbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.DrakeWidth_W13 = New DrakeUI.Framework.DrakeWidth_W()
        Me.combotags = New DrakeUI.Framework.DrakeUIComboBox()
        Me.randver = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.DrakeWidth_W3 = New DrakeUI.Framework.DrakeWidth_W()
        Me.upbtnall = New DrakeUI.Framework.DrakeUIButtonIcon()
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tobpanelsti.SuspendLayout()
        CType(Me.WebView21, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'myscr
        '
        Me.myscr.Location = New System.Drawing.Point(63, 5)
        '
        'pinbtn
        '
        Me.pinbtn.Location = New System.Drawing.Point(1145, 5)
        '
        'minibtn
        '
        Me.minibtn.Location = New System.Drawing.Point(1187, 5)
        '
        'closbtn
        '
        Me.closbtn.Location = New System.Drawing.Point(1229, 5)
        '
        'myico
        '
        Me.myico.Image = Global.BTMOB.My.Resources.Resources.sync_1x_1_0s_417px_417px_removebg_preview
        Me.myico.Size = New System.Drawing.Size(48, 25)
        '
        'mytitle
        '
        Me.mytitle.Size = New System.Drawing.Size(1261, 19)
        '
        'tobpanelsti
        '
        Me.tobpanelsti.Size = New System.Drawing.Size(1271, 29)
        '
        'WebView21
        '
        Me.WebView21.AllowExternalDrop = True
        Me.WebView21.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.WebView21.CreationProperties = Nothing
        Me.WebView21.DefaultBackgroundColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.WebView21.Dock = System.Windows.Forms.DockStyle.Fill
        Me.WebView21.Location = New System.Drawing.Point(2, 116)
        Me.WebView21.Name = "WebView21"
        Me.WebView21.Size = New System.Drawing.Size(1271, 570)
        Me.WebView21.TabIndex = 40
        Me.WebView21.ZoomFactor = 1.0R
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel2.Controls.Add(Me.linktext)
        Me.Panel2.Controls.Add(Me.DrakeWidth_W2)
        Me.Panel2.Controls.Add(Me.refbtn)
        Me.Panel2.Controls.Add(Me.DrakeWidth_W13)
        Me.Panel2.Controls.Add(Me.combotags)
        Me.Panel2.Controls.Add(Me.randver)
        Me.Panel2.Controls.Add(Me.DrakeWidth_W3)
        Me.Panel2.Controls.Add(Me.upbtnall)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(2, 66)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Padding = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.Panel2.Size = New System.Drawing.Size(1271, 50)
        Me.Panel2.TabIndex = 41
        '
        'linktext
        '
        Me.linktext.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.linktext.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.linktext.Dock = System.Windows.Forms.DockStyle.Fill
        Me.linktext.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.linktext.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.linktext.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.linktext.ForeColor = System.Drawing.Color.White
        Me.linktext.Location = New System.Drawing.Point(349, 10)
        Me.linktext.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.linktext.Maximum = 2147483647.0R
        Me.linktext.Minimum = -2147483648.0R
        Me.linktext.Name = "linktext"
        Me.linktext.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.linktext.Radius = 15
        Me.linktext.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.linktext.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.linktext.Size = New System.Drawing.Size(677, 27)
        Me.linktext.Style = DrakeUI.Framework.UIStyle.Custom
        Me.linktext.TabIndex = 50
        Me.linktext.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        Me.linktext.Watermark = "Update link, ex: mysite.com/app1"
        '
        'DrakeWidth_W2
        '
        Me.DrakeWidth_W2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W2.Dock = System.Windows.Forms.DockStyle.Left
        Me.DrakeWidth_W2.Location = New System.Drawing.Point(327, 10)
        Me.DrakeWidth_W2.Name = "DrakeWidth_W2"
        Me.DrakeWidth_W2.Size = New System.Drawing.Size(22, 30)
        Me.DrakeWidth_W2.TabIndex = 60
        '
        'refbtn
        '
        Me.refbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.refbtn.Dock = System.Windows.Forms.DockStyle.Left
        Me.refbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.refbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.refbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.refbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.refbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.refbtn.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.refbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.refbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.refbtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.refbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.refbtn.Location = New System.Drawing.Point(179, 10)
        Me.refbtn.Name = "refbtn"
        Me.refbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.refbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.refbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.refbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.refbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.refbtn.Size = New System.Drawing.Size(148, 30)
        Me.refbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.refbtn.Symbol = 61473
        Me.refbtn.TabIndex = 63
        Me.refbtn.Text = "Refresh"
        '
        'DrakeWidth_W13
        '
        Me.DrakeWidth_W13.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W13.Dock = System.Windows.Forms.DockStyle.Right
        Me.DrakeWidth_W13.Location = New System.Drawing.Point(1026, 10)
        Me.DrakeWidth_W13.Name = "DrakeWidth_W13"
        Me.DrakeWidth_W13.Size = New System.Drawing.Size(22, 30)
        Me.DrakeWidth_W13.TabIndex = 58
        '
        'combotags
        '
        Me.combotags.Dock = System.Windows.Forms.DockStyle.Right
        Me.combotags.DropDownStyle = DrakeUI.Framework.UIDropDownStyle.DropDownList
        Me.combotags.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.combotags.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.combotags.ForeColor = System.Drawing.Color.White
        Me.combotags.Location = New System.Drawing.Point(1048, 10)
        Me.combotags.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.combotags.MinimumSize = New System.Drawing.Size(56, 0)
        Me.combotags.Name = "combotags"
        Me.combotags.Padding = New System.Windows.Forms.Padding(0, 0, 30, 0)
        Me.combotags.Radius = 15
        Me.combotags.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.combotags.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.combotags.Size = New System.Drawing.Size(174, 27)
        Me.combotags.Style = DrakeUI.Framework.UIStyle.Custom
        Me.combotags.StyleCustomMode = True
        Me.combotags.TabIndex = 51
        Me.combotags.Text = "Select Tag"
        Me.combotags.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.combotags.Watermark = "install type"
        '
        'randver
        '
        Me.randver.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.randver.Cursor = System.Windows.Forms.Cursors.Hand
        Me.randver.Dock = System.Windows.Forms.DockStyle.Right
        Me.randver.FillColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.randver.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.randver.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.randver.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.randver.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.randver.ForeHoverColor = System.Drawing.Color.Gray
        Me.randver.Location = New System.Drawing.Point(1222, 10)
        Me.randver.Name = "randver"
        Me.randver.RadiusSides = DrakeUI.Framework.UICornerRadiusSides.None
        Me.randver.RectColor = System.Drawing.Color.Gray
        Me.randver.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.randver.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.randver.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.randver.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.randver.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None
        Me.randver.Size = New System.Drawing.Size(40, 30)
        Me.randver.Style = DrakeUI.Framework.UIStyle.Custom
        Me.randver.Symbol = 61529
        Me.randver.SymbolSize = 25
        Me.randver.TabIndex = 33
        '
        'DrakeWidth_W3
        '
        Me.DrakeWidth_W3.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W3.Dock = System.Windows.Forms.DockStyle.Left
        Me.DrakeWidth_W3.Location = New System.Drawing.Point(157, 10)
        Me.DrakeWidth_W3.Name = "DrakeWidth_W3"
        Me.DrakeWidth_W3.Size = New System.Drawing.Size(22, 30)
        Me.DrakeWidth_W3.TabIndex = 61
        '
        'upbtnall
        '
        Me.upbtnall.Cursor = System.Windows.Forms.Cursors.Hand
        Me.upbtnall.Dock = System.Windows.Forms.DockStyle.Left
        Me.upbtnall.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.upbtnall.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.upbtnall.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.upbtnall.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.upbtnall.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.upbtnall.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.upbtnall.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.upbtnall.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.upbtnall.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.upbtnall.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.upbtnall.Location = New System.Drawing.Point(9, 10)
        Me.upbtnall.Name = "upbtnall"
        Me.upbtnall.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.upbtnall.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.upbtnall.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.upbtnall.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.upbtnall.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.upbtnall.Size = New System.Drawing.Size(148, 30)
        Me.upbtnall.Style = DrakeUI.Framework.UIStyle.Custom
        Me.upbtnall.Symbol = 61473
        Me.upbtnall.TabIndex = 64
        Me.upbtnall.Text = "update all"
        '
        'Clientsupdater
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1275, 688)
        Me.Controls.Add(Me.WebView21)
        Me.Controls.Add(Me.Panel2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Clientsupdater"
        Me.ShowIcon = True
        Me.Text = "Clientsupdater"
        Me.Controls.SetChildIndex(Me.tobpanelsti, 0)
        Me.Controls.SetChildIndex(Me.Panel2, 0)
        Me.Controls.SetChildIndex(Me.WebView21, 0)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tobpanelsti.ResumeLayout(False)
        CType(Me.WebView21, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents WebView21 As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents Panel2 As Panel
    Friend WithEvents linktext As DrakeUI.Framework.DrakeUITextBox
    Friend WithEvents combotags As DrakeUI.Framework.DrakeUIComboBox
    Friend WithEvents randver As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents DrakeWidth_W13 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W2 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W3 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents refbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents upbtnall As DrakeUI.Framework.DrakeUIButtonIcon
End Class
