<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MyMsgBox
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(MyMsgBox))
        Me.toppanel = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.nobtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.DrakeWidth_W1 = New DrakeUI.Framework.DrakeWidth_W()
        Me.okbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.msgtitle = New DrakeUI.Framework.DrakeUILabel()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.msgbody = New DrakeUI.Framework.DrakeUILabel()
        Me.msgimg = New System.Windows.Forms.PictureBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.botompanel = New System.Windows.Forms.Panel()
        Me.leftpanel = New System.Windows.Forms.Panel()
        Me.rightpanel = New System.Windows.Forms.Panel()
        Me.DrakeWidth_W2 = New DrakeUI.Framework.DrakeWidth_W()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.msgimg, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        Me.SuspendLayout()
        '
        'toppanel
        '
        Me.toppanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.toppanel.Dock = System.Windows.Forms.DockStyle.Top
        Me.toppanel.Location = New System.Drawing.Point(0, 0)
        Me.toppanel.Name = "toppanel"
        Me.toppanel.Size = New System.Drawing.Size(806, 1)
        Me.toppanel.TabIndex = 0
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel2.Controls.Add(Me.nobtn)
        Me.Panel2.Controls.Add(Me.DrakeWidth_W1)
        Me.Panel2.Controls.Add(Me.okbtn)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel2.Location = New System.Drawing.Point(1, 163)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Padding = New System.Windows.Forms.Padding(10)
        Me.Panel2.Size = New System.Drawing.Size(804, 59)
        Me.Panel2.TabIndex = 1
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
        Me.nobtn.Location = New System.Drawing.Point(548, 10)
        Me.nobtn.Name = "nobtn"
        Me.nobtn.Radius = 15
        Me.nobtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nobtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.nobtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.nobtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.nobtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.nobtn.Size = New System.Drawing.Size(109, 39)
        Me.nobtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.nobtn.Symbol = 61453
        Me.nobtn.SymbolSize = 20
        Me.nobtn.TabIndex = 45
        Me.nobtn.Text = "NO"
        '
        'DrakeWidth_W1
        '
        Me.DrakeWidth_W1.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W1.Dock = System.Windows.Forms.DockStyle.Right
        Me.DrakeWidth_W1.Location = New System.Drawing.Point(657, 10)
        Me.DrakeWidth_W1.Name = "DrakeWidth_W1"
        Me.DrakeWidth_W1.Size = New System.Drawing.Size(28, 39)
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
        Me.okbtn.Location = New System.Drawing.Point(685, 10)
        Me.okbtn.Name = "okbtn"
        Me.okbtn.Radius = 15
        Me.okbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.okbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.okbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.okbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.okbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.okbtn.Size = New System.Drawing.Size(109, 39)
        Me.okbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.okbtn.SymbolSize = 20
        Me.okbtn.TabIndex = 44
        Me.okbtn.Text = "OK"
        '
        'msgtitle
        '
        Me.msgtitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.msgtitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.msgtitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.msgtitle.Location = New System.Drawing.Point(5, 5)
        Me.msgtitle.Name = "msgtitle"
        Me.msgtitle.Padding = New System.Windows.Forms.Padding(5)
        Me.msgtitle.Size = New System.Drawing.Size(794, 36)
        Me.msgtitle.TabIndex = 2
        Me.msgtitle.Text = "title message"
        Me.msgtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.msgbody)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(88, 47)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Padding = New System.Windows.Forms.Padding(10)
        Me.Panel3.Size = New System.Drawing.Size(717, 116)
        Me.Panel3.TabIndex = 4
        '
        'msgbody
        '
        Me.msgbody.Dock = System.Windows.Forms.DockStyle.Fill
        Me.msgbody.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.msgbody.ForeColor = System.Drawing.Color.White
        Me.msgbody.Location = New System.Drawing.Point(10, 10)
        Me.msgbody.Name = "msgbody"
        Me.msgbody.Padding = New System.Windows.Forms.Padding(10)
        Me.msgbody.Size = New System.Drawing.Size(697, 96)
        Me.msgbody.TabIndex = 3
        Me.msgbody.Text = "message body"
        Me.msgbody.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'msgimg
        '
        Me.msgimg.Dock = System.Windows.Forms.DockStyle.Left
        Me.msgimg.Image = CType(resources.GetObject("msgimg.Image"), System.Drawing.Image)
        Me.msgimg.Location = New System.Drawing.Point(39, 47)
        Me.msgimg.Name = "msgimg"
        Me.msgimg.Size = New System.Drawing.Size(49, 116)
        Me.msgimg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.msgimg.TabIndex = 3
        Me.msgimg.TabStop = False
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.msgtitle)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(1, 1)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Padding = New System.Windows.Forms.Padding(5)
        Me.Panel4.Size = New System.Drawing.Size(804, 46)
        Me.Panel4.TabIndex = 4
        '
        'botompanel
        '
        Me.botompanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.botompanel.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.botompanel.Location = New System.Drawing.Point(0, 222)
        Me.botompanel.Name = "botompanel"
        Me.botompanel.Size = New System.Drawing.Size(806, 1)
        Me.botompanel.TabIndex = 1
        '
        'leftpanel
        '
        Me.leftpanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.leftpanel.Dock = System.Windows.Forms.DockStyle.Left
        Me.leftpanel.Location = New System.Drawing.Point(0, 1)
        Me.leftpanel.Name = "leftpanel"
        Me.leftpanel.Size = New System.Drawing.Size(1, 221)
        Me.leftpanel.TabIndex = 1
        '
        'rightpanel
        '
        Me.rightpanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.rightpanel.Dock = System.Windows.Forms.DockStyle.Right
        Me.rightpanel.Location = New System.Drawing.Point(805, 1)
        Me.rightpanel.Name = "rightpanel"
        Me.rightpanel.Size = New System.Drawing.Size(1, 221)
        Me.rightpanel.TabIndex = 2
        '
        'DrakeWidth_W2
        '
        Me.DrakeWidth_W2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W2.Dock = System.Windows.Forms.DockStyle.Left
        Me.DrakeWidth_W2.Location = New System.Drawing.Point(1, 47)
        Me.DrakeWidth_W2.Name = "DrakeWidth_W2"
        Me.DrakeWidth_W2.Size = New System.Drawing.Size(38, 116)
        Me.DrakeWidth_W2.TabIndex = 6
        '
        'MyMsgBox
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(806, 223)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.msgimg)
        Me.Controls.Add(Me.DrakeWidth_W2)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.rightpanel)
        Me.Controls.Add(Me.leftpanel)
        Me.Controls.Add(Me.botompanel)
        Me.Controls.Add(Me.toppanel)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Name = "MyMsgBox"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "BT | MessageBox"
        Me.TopMost = True
        Me.Panel2.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.msgimg, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents toppanel As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents msgtitle As DrakeUI.Framework.DrakeUILabel
    Friend WithEvents DrakeWidth_W1 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents msgimg As PictureBox
    Friend WithEvents Panel3 As Panel
    Friend WithEvents msgbody As DrakeUI.Framework.DrakeUILabel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents botompanel As Panel
    Friend WithEvents leftpanel As Panel
    Friend WithEvents rightpanel As Panel
    Friend WithEvents okbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents nobtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents DrakeWidth_W2 As DrakeUI.Framework.DrakeWidth_W
End Class
