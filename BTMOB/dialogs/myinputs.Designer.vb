<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class myinputs
    Inherits System.Windows.Forms.Form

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(myinputs))
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.inputtext2 = New DrakeUI.Framework.DrakeUITextBox()
        Me.inputtext = New DrakeUI.Framework.DrakeUITextBox()
        Me.msgtitle = New DrakeUI.Framework.DrakeUILabel()
        Me.DrakeWidth_W4 = New DrakeUI.Framework.DrakeWidth_W()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.checkfolder = New DrakeUI.Framework.DrakeUICheckBox()
        Me.nobtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.DrakeWidth_W1 = New DrakeUI.Framework.DrakeWidth_W()
        Me.okbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.msgimg = New System.Windows.Forms.PictureBox()
        Me.toppanel = New System.Windows.Forms.Panel()
        Me.DrakeWidth_W5 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W7 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W8 = New DrakeUI.Framework.DrakeWidth_W()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.combostext = New DrakeUI.Framework.DrakeUIComboBox()
        Me.Panel3.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.msgimg, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.combostext)
        Me.Panel3.Controls.Add(Me.inputtext2)
        Me.Panel3.Controls.Add(Me.inputtext)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(2, 44)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(613, 178)
        Me.Panel3.TabIndex = 32
        '
        'inputtext2
        '
        Me.inputtext2.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.inputtext2.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.inputtext2.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.inputtext2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.inputtext2.ForeColor = System.Drawing.Color.White
        Me.inputtext2.Location = New System.Drawing.Point(11, 80)
        Me.inputtext2.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.inputtext2.Maximum = 2147483647.0R
        Me.inputtext2.Minimum = -2147483648.0R
        Me.inputtext2.Name = "inputtext2"
        Me.inputtext2.Padding = New System.Windows.Forms.Padding(5)
        Me.inputtext2.Radius = 15
        Me.inputtext2.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.inputtext2.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.inputtext2.Size = New System.Drawing.Size(591, 27)
        Me.inputtext2.Style = DrakeUI.Framework.UIStyle.Custom
        Me.inputtext2.TabIndex = 18
        Me.inputtext2.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        Me.inputtext2.Visible = False
        Me.inputtext2.Watermark = "..."
        '
        'inputtext
        '
        Me.inputtext.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.inputtext.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.inputtext.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.inputtext.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.inputtext.ForeColor = System.Drawing.Color.White
        Me.inputtext.Location = New System.Drawing.Point(11, 29)
        Me.inputtext.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.inputtext.Maximum = 2147483647.0R
        Me.inputtext.Minimum = -2147483648.0R
        Me.inputtext.Name = "inputtext"
        Me.inputtext.Padding = New System.Windows.Forms.Padding(5)
        Me.inputtext.Radius = 15
        Me.inputtext.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.inputtext.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.inputtext.Size = New System.Drawing.Size(591, 27)
        Me.inputtext.Style = DrakeUI.Framework.UIStyle.Custom
        Me.inputtext.TabIndex = 17
        Me.inputtext.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        Me.inputtext.Watermark = "..."
        '
        'msgtitle
        '
        Me.msgtitle.Dock = System.Windows.Forms.DockStyle.Top
        Me.msgtitle.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.msgtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.msgtitle.Location = New System.Drawing.Point(63, 0)
        Me.msgtitle.Name = "msgtitle"
        Me.msgtitle.Padding = New System.Windows.Forms.Padding(5)
        Me.msgtitle.Size = New System.Drawing.Size(550, 42)
        Me.msgtitle.Style = DrakeUI.Framework.UIStyle.Custom
        Me.msgtitle.TabIndex = 2
        Me.msgtitle.Text = "title message"
        Me.msgtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'DrakeWidth_W4
        '
        Me.DrakeWidth_W4.BackColor = System.Drawing.Color.Gray
        Me.DrakeWidth_W4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.DrakeWidth_W4.Location = New System.Drawing.Point(2, 222)
        Me.DrakeWidth_W4.Name = "DrakeWidth_W4"
        Me.DrakeWidth_W4.Size = New System.Drawing.Size(613, 1)
        Me.DrakeWidth_W4.TabIndex = 33
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel2.Controls.Add(Me.checkfolder)
        Me.Panel2.Controls.Add(Me.nobtn)
        Me.Panel2.Controls.Add(Me.DrakeWidth_W1)
        Me.Panel2.Controls.Add(Me.okbtn)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(2, 223)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Padding = New System.Windows.Forms.Padding(10)
        Me.Panel2.Size = New System.Drawing.Size(613, 58)
        Me.Panel2.TabIndex = 29
        '
        'checkfolder
        '
        Me.checkfolder.CheckBoxColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.checkfolder.Cursor = System.Windows.Forms.Cursors.Hand
        Me.checkfolder.Dock = System.Windows.Forms.DockStyle.Fill
        Me.checkfolder.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.checkfolder.ForeColor = System.Drawing.Color.White
        Me.checkfolder.ImageInterval = 15
        Me.checkfolder.Location = New System.Drawing.Point(10, 10)
        Me.checkfolder.Name = "checkfolder"
        Me.checkfolder.Padding = New System.Windows.Forms.Padding(46, 0, 0, 0)
        Me.checkfolder.Radius = 15
        Me.checkfolder.Size = New System.Drawing.Size(321, 38)
        Me.checkfolder.Style = DrakeUI.Framework.UIStyle.Custom
        Me.checkfolder.TabIndex = 18
        Me.checkfolder.Text = "Folder"
        Me.checkfolder.Visible = False
        '
        'nobtn
        '
        Me.nobtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.nobtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.nobtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.nobtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.nobtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.nobtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.nobtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.nobtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.nobtn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.nobtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.nobtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.nobtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.nobtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.nobtn.Location = New System.Drawing.Point(331, 10)
        Me.nobtn.Name = "nobtn"
        Me.nobtn.Radius = 15
        Me.nobtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nobtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.nobtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.nobtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.nobtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nobtn.Size = New System.Drawing.Size(122, 38)
        Me.nobtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.nobtn.Symbol = 61453
        Me.nobtn.SymbolSize = 20
        Me.nobtn.TabIndex = 44
        Me.nobtn.Text = "NO"
        '
        'DrakeWidth_W1
        '
        Me.DrakeWidth_W1.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W1.Dock = System.Windows.Forms.DockStyle.Right
        Me.DrakeWidth_W1.Location = New System.Drawing.Point(453, 10)
        Me.DrakeWidth_W1.Name = "DrakeWidth_W1"
        Me.DrakeWidth_W1.Size = New System.Drawing.Size(28, 38)
        Me.DrakeWidth_W1.TabIndex = 5
        '
        'okbtn
        '
        Me.okbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.okbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.okbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.okbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.okbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.okbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.okbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.okbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.okbtn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.okbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.okbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.okbtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.okbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.okbtn.Location = New System.Drawing.Point(481, 10)
        Me.okbtn.Name = "okbtn"
        Me.okbtn.Radius = 15
        Me.okbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.okbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.okbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.okbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.okbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.okbtn.Size = New System.Drawing.Size(122, 38)
        Me.okbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.okbtn.SymbolSize = 20
        Me.okbtn.TabIndex = 43
        Me.okbtn.Text = "Add"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(2, 281)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(613, 10)
        Me.Panel1.TabIndex = 30
        '
        'msgimg
        '
        Me.msgimg.Dock = System.Windows.Forms.DockStyle.Left
        Me.msgimg.Image = CType(resources.GetObject("msgimg.Image"), System.Drawing.Image)
        Me.msgimg.Location = New System.Drawing.Point(0, 0)
        Me.msgimg.Name = "msgimg"
        Me.msgimg.Size = New System.Drawing.Size(63, 42)
        Me.msgimg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.msgimg.TabIndex = 31
        Me.msgimg.TabStop = False
        '
        'toppanel
        '
        Me.toppanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.toppanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.toppanel.Location = New System.Drawing.Point(2, 0)
        Me.toppanel.Name = "toppanel"
        Me.toppanel.Size = New System.Drawing.Size(613, 2)
        Me.toppanel.TabIndex = 28
        '
        'DrakeWidth_W5
        '
        Me.DrakeWidth_W5.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W5.Dock = System.Windows.Forms.DockStyle.Right
        Me.DrakeWidth_W5.Location = New System.Drawing.Point(615, 0)
        Me.DrakeWidth_W5.Name = "DrakeWidth_W5"
        Me.DrakeWidth_W5.Size = New System.Drawing.Size(2, 291)
        Me.DrakeWidth_W5.TabIndex = 36
        '
        'DrakeWidth_W7
        '
        Me.DrakeWidth_W7.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W7.Dock = System.Windows.Forms.DockStyle.Left
        Me.DrakeWidth_W7.Location = New System.Drawing.Point(0, 0)
        Me.DrakeWidth_W7.Name = "DrakeWidth_W7"
        Me.DrakeWidth_W7.Size = New System.Drawing.Size(2, 291)
        Me.DrakeWidth_W7.TabIndex = 38
        '
        'DrakeWidth_W8
        '
        Me.DrakeWidth_W8.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W8.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.DrakeWidth_W8.Location = New System.Drawing.Point(0, 291)
        Me.DrakeWidth_W8.Name = "DrakeWidth_W8"
        Me.DrakeWidth_W8.Size = New System.Drawing.Size(617, 2)
        Me.DrakeWidth_W8.TabIndex = 37
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.msgtitle)
        Me.Panel4.Controls.Add(Me.msgimg)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(2, 2)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(613, 42)
        Me.Panel4.TabIndex = 19
        '
        'combostext
        '
        Me.combostext.DropDownStyle = DrakeUI.Framework.UIDropDownStyle.DropDownList
        Me.combostext.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.combostext.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.combostext.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.combostext.Location = New System.Drawing.Point(382, 117)
        Me.combostext.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.combostext.MinimumSize = New System.Drawing.Size(56, 0)
        Me.combostext.Name = "combostext"
        Me.combostext.Padding = New System.Windows.Forms.Padding(0, 0, 30, 0)
        Me.combostext.Radius = 15
        Me.combostext.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.combostext.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.combostext.Size = New System.Drawing.Size(220, 27)
        Me.combostext.Style = DrakeUI.Framework.UIStyle.Custom
        Me.combostext.TabIndex = 65
        Me.combostext.Text = "Tracker"
        Me.combostext.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.combostext.Visible = False
        '
        'myinputs
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(617, 293)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.DrakeWidth_W4)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.toppanel)
        Me.Controls.Add(Me.DrakeWidth_W5)
        Me.Controls.Add(Me.DrakeWidth_W7)
        Me.Controls.Add(Me.DrakeWidth_W8)
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "myinputs"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "BT | input"
        Me.TopMost = True
        Me.Panel3.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.msgimg, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel3 As Panel
    Friend WithEvents msgtitle As DrakeUI.Framework.DrakeUILabel
    Friend WithEvents DrakeWidth_W4 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents Panel2 As Panel
    Friend WithEvents DrakeWidth_W1 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents Panel1 As Panel
    Friend WithEvents msgimg As PictureBox
    Friend WithEvents toppanel As Panel
    Friend WithEvents DrakeWidth_W5 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W7 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W8 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents inputtext As DrakeUI.Framework.DrakeUITextBox
    Friend WithEvents checkfolder As DrakeUI.Framework.DrakeUICheckBox
    Friend WithEvents inputtext2 As DrakeUI.Framework.DrakeUITextBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents okbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents nobtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents combostext As DrakeUI.Framework.DrakeUIComboBox
End Class
