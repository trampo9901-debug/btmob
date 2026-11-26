<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Tracker
    Inherits basestyle

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Tracker))
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.comboTargts = New DrakeUI.Framework.DrakeUIComboBox()
        Me.DrakeWidth_W4 = New DrakeUI.Framework.DrakeWidth_W()
        Me.addnum = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.idmonitor = New DrakeUI.Framework.DrakeUITextBox()
        Me.DrakeWidth_W3 = New DrakeUI.Framework.DrakeWidth_W()
        Me.linkmonitor = New DrakeUI.Framework.DrakeUITextBox()
        Me.DrakeWidth_W2 = New DrakeUI.Framework.DrakeWidth_W()
        Me.namemonitor = New DrakeUI.Framework.DrakeUITextBox()
        Me.DrakeWidth_W12 = New DrakeUI.Framework.DrakeWidth_W()
        Me.rembtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.listsites = New System.Windows.Forms.ListBox()
        Me.passtextlog = New System.Windows.Forms.RichTextBox()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.refpasses = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.clrbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.statetimer = New System.Windows.Forms.Timer(Me.components)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tobpanelsti.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.SuspendLayout()
        '
        'pinbtn
        '
        Me.pinbtn.Location = New System.Drawing.Point(612, 5)
        '
        'minibtn
        '
        Me.minibtn.Location = New System.Drawing.Point(654, 5)
        '
        'closbtn
        '
        Me.closbtn.Location = New System.Drawing.Point(696, 5)
        '
        'mytitle
        '
        Me.mytitle.Size = New System.Drawing.Size(482, 19)
        '
        'tobpanelsti
        '
        Me.tobpanelsti.Location = New System.Drawing.Point(248, 83)
        Me.tobpanelsti.Size = New System.Drawing.Size(492, 29)
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Panel4)
        Me.Panel3.Controls.Add(Me.rembtn)
        Me.Panel3.Controls.Add(Me.listsites)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel3.Location = New System.Drawing.Point(2, 83)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel3.Size = New System.Drawing.Size(246, 651)
        Me.Panel3.TabIndex = 40
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel4.Controls.Add(Me.comboTargts)
        Me.Panel4.Controls.Add(Me.DrakeWidth_W4)
        Me.Panel4.Controls.Add(Me.addnum)
        Me.Panel4.Controls.Add(Me.idmonitor)
        Me.Panel4.Controls.Add(Me.DrakeWidth_W3)
        Me.Panel4.Controls.Add(Me.linkmonitor)
        Me.Panel4.Controls.Add(Me.DrakeWidth_W2)
        Me.Panel4.Controls.Add(Me.namemonitor)
        Me.Panel4.Controls.Add(Me.DrakeWidth_W12)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel4.Location = New System.Drawing.Point(4, 295)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Padding = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.Panel4.Size = New System.Drawing.Size(238, 351)
        Me.Panel4.TabIndex = 46
        '
        'comboTargts
        '
        Me.comboTargts.Dock = System.Windows.Forms.DockStyle.Top
        Me.comboTargts.DropDownStyle = DrakeUI.Framework.UIDropDownStyle.DropDownList
        Me.comboTargts.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.comboTargts.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.comboTargts.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.comboTargts.Items.AddRange(New Object() {"Tracker", "Pin Grabber"})
        Me.comboTargts.Location = New System.Drawing.Point(9, 222)
        Me.comboTargts.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.comboTargts.MinimumSize = New System.Drawing.Size(56, 0)
        Me.comboTargts.Name = "comboTargts"
        Me.comboTargts.Padding = New System.Windows.Forms.Padding(0, 0, 30, 0)
        Me.comboTargts.Radius = 15
        Me.comboTargts.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.comboTargts.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.comboTargts.Size = New System.Drawing.Size(220, 27)
        Me.comboTargts.Style = DrakeUI.Framework.UIStyle.Custom
        Me.comboTargts.TabIndex = 64
        Me.comboTargts.Text = "Tracker"
        Me.comboTargts.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        '
        'DrakeWidth_W4
        '
        Me.DrakeWidth_W4.BackColor = System.Drawing.Color.Transparent
        Me.DrakeWidth_W4.Dock = System.Windows.Forms.DockStyle.Top
        Me.DrakeWidth_W4.Location = New System.Drawing.Point(9, 212)
        Me.DrakeWidth_W4.Name = "DrakeWidth_W4"
        Me.DrakeWidth_W4.Size = New System.Drawing.Size(220, 10)
        Me.DrakeWidth_W4.TabIndex = 63
        '
        'addnum
        '
        Me.addnum.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.addnum.Cursor = System.Windows.Forms.Cursors.Hand
        Me.addnum.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.addnum.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.addnum.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.addnum.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.addnum.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.addnum.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.addnum.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.addnum.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.addnum.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.addnum.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.addnum.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.addnum.Location = New System.Drawing.Point(9, 311)
        Me.addnum.Name = "addnum"
        Me.addnum.Radius = 15
        Me.addnum.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.addnum.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.addnum.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.addnum.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.addnum.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.addnum.Size = New System.Drawing.Size(220, 30)
        Me.addnum.Style = DrakeUI.Framework.UIStyle.Custom
        Me.addnum.Symbol = 61543
        Me.addnum.SymbolSize = 20
        Me.addnum.TabIndex = 62
        Me.addnum.Text = "Add new"
        '
        'idmonitor
        '
        Me.idmonitor.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.idmonitor.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.idmonitor.Dock = System.Windows.Forms.DockStyle.Top
        Me.idmonitor.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.idmonitor.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.idmonitor.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.idmonitor.ForeColor = System.Drawing.Color.White
        Me.idmonitor.Location = New System.Drawing.Point(9, 185)
        Me.idmonitor.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.idmonitor.Maximum = 2147483647.0R
        Me.idmonitor.Minimum = -2147483648.0R
        Me.idmonitor.Name = "idmonitor"
        Me.idmonitor.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.idmonitor.Radius = 15
        Me.idmonitor.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.idmonitor.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.idmonitor.Size = New System.Drawing.Size(220, 27)
        Me.idmonitor.Style = DrakeUI.Framework.UIStyle.Custom
        Me.idmonitor.TabIndex = 58
        Me.idmonitor.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        Me.idmonitor.Watermark = "Package name"
        '
        'DrakeWidth_W3
        '
        Me.DrakeWidth_W3.BackColor = System.Drawing.Color.Transparent
        Me.DrakeWidth_W3.Dock = System.Windows.Forms.DockStyle.Top
        Me.DrakeWidth_W3.Location = New System.Drawing.Point(9, 175)
        Me.DrakeWidth_W3.Name = "DrakeWidth_W3"
        Me.DrakeWidth_W3.Size = New System.Drawing.Size(220, 10)
        Me.DrakeWidth_W3.TabIndex = 61
        '
        'linkmonitor
        '
        Me.linkmonitor.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.linkmonitor.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.linkmonitor.Dock = System.Windows.Forms.DockStyle.Top
        Me.linkmonitor.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.linkmonitor.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.linkmonitor.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.linkmonitor.ForeColor = System.Drawing.Color.White
        Me.linkmonitor.Location = New System.Drawing.Point(9, 148)
        Me.linkmonitor.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.linkmonitor.Maximum = 2147483647.0R
        Me.linkmonitor.Minimum = -2147483648.0R
        Me.linkmonitor.Name = "linkmonitor"
        Me.linkmonitor.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.linkmonitor.Radius = 15
        Me.linkmonitor.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.linkmonitor.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.linkmonitor.Size = New System.Drawing.Size(220, 27)
        Me.linkmonitor.Style = DrakeUI.Framework.UIStyle.Custom
        Me.linkmonitor.TabIndex = 57
        Me.linkmonitor.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        Me.linkmonitor.Watermark = "link"
        '
        'DrakeWidth_W2
        '
        Me.DrakeWidth_W2.BackColor = System.Drawing.Color.Transparent
        Me.DrakeWidth_W2.Dock = System.Windows.Forms.DockStyle.Top
        Me.DrakeWidth_W2.Location = New System.Drawing.Point(9, 138)
        Me.DrakeWidth_W2.Name = "DrakeWidth_W2"
        Me.DrakeWidth_W2.Size = New System.Drawing.Size(220, 10)
        Me.DrakeWidth_W2.TabIndex = 60
        '
        'namemonitor
        '
        Me.namemonitor.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.namemonitor.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.namemonitor.Dock = System.Windows.Forms.DockStyle.Top
        Me.namemonitor.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.namemonitor.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer), CType(CType(20, Byte), Integer))
        Me.namemonitor.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.namemonitor.ForeColor = System.Drawing.Color.White
        Me.namemonitor.Location = New System.Drawing.Point(9, 111)
        Me.namemonitor.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.namemonitor.Maximum = 2147483647.0R
        Me.namemonitor.Minimum = -2147483648.0R
        Me.namemonitor.Name = "namemonitor"
        Me.namemonitor.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.namemonitor.Radius = 15
        Me.namemonitor.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.namemonitor.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.namemonitor.Size = New System.Drawing.Size(220, 27)
        Me.namemonitor.Style = DrakeUI.Framework.UIStyle.Custom
        Me.namemonitor.TabIndex = 56
        Me.namemonitor.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        Me.namemonitor.Watermark = "Name"
        '
        'DrakeWidth_W12
        '
        Me.DrakeWidth_W12.BackColor = System.Drawing.Color.Transparent
        Me.DrakeWidth_W12.Dock = System.Windows.Forms.DockStyle.Top
        Me.DrakeWidth_W12.Location = New System.Drawing.Point(9, 10)
        Me.DrakeWidth_W12.Name = "DrakeWidth_W12"
        Me.DrakeWidth_W12.Size = New System.Drawing.Size(220, 101)
        Me.DrakeWidth_W12.TabIndex = 59
        '
        'rembtn
        '
        Me.rembtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.rembtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.rembtn.Dock = System.Windows.Forms.DockStyle.Top
        Me.rembtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.rembtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.rembtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.rembtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.rembtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.rembtn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.rembtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.rembtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.rembtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.rembtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.rembtn.Location = New System.Drawing.Point(4, 265)
        Me.rembtn.Name = "rembtn"
        Me.rembtn.Radius = 15
        Me.rembtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.rembtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.rembtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.rembtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.rembtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.rembtn.Size = New System.Drawing.Size(238, 30)
        Me.rembtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.rembtn.Symbol = 61741
        Me.rembtn.SymbolSize = 20
        Me.rembtn.TabIndex = 63
        Me.rembtn.Text = "Remove"
        '
        'listsites
        '
        Me.listsites.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.listsites.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.listsites.Dock = System.Windows.Forms.DockStyle.Top
        Me.listsites.Enabled = False
        Me.listsites.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.listsites.ForeColor = System.Drawing.Color.White
        Me.listsites.FormattingEnabled = True
        Me.listsites.ItemHeight = 20
        Me.listsites.Location = New System.Drawing.Point(4, 5)
        Me.listsites.Name = "listsites"
        Me.listsites.Size = New System.Drawing.Size(238, 260)
        Me.listsites.TabIndex = 45
        '
        'passtextlog
        '
        Me.passtextlog.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.passtextlog.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.passtextlog.Dock = System.Windows.Forms.DockStyle.Fill
        Me.passtextlog.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.passtextlog.ForeColor = System.Drawing.SystemColors.Control
        Me.passtextlog.Location = New System.Drawing.Point(9, 10)
        Me.passtextlog.Name = "passtextlog"
        Me.passtextlog.ReadOnly = True
        Me.passtextlog.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.passtextlog.Size = New System.Drawing.Size(474, 631)
        Me.passtextlog.TabIndex = 41
        Me.passtextlog.Text = "• Select website from list"
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel5.Controls.Add(Me.passtextlog)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(248, 83)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Padding = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.Panel5.Size = New System.Drawing.Size(492, 651)
        Me.Panel5.TabIndex = 42
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel6.Controls.Add(Me.refpasses)
        Me.Panel6.Controls.Add(Me.clrbtn)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(2, 37)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Padding = New System.Windows.Forms.Padding(7, 8, 7, 8)
        Me.Panel6.Size = New System.Drawing.Size(738, 46)
        Me.Panel6.TabIndex = 48
        '
        'refpasses
        '
        Me.refpasses.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.refpasses.Cursor = System.Windows.Forms.Cursors.Hand
        Me.refpasses.Dock = System.Windows.Forms.DockStyle.Left
        Me.refpasses.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.refpasses.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.refpasses.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.refpasses.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.refpasses.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.refpasses.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.refpasses.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.refpasses.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.refpasses.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.refpasses.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.refpasses.Location = New System.Drawing.Point(7, 8)
        Me.refpasses.Name = "refpasses"
        Me.refpasses.Radius = 15
        Me.refpasses.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.refpasses.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.refpasses.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.refpasses.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.refpasses.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.refpasses.Size = New System.Drawing.Size(122, 30)
        Me.refpasses.Style = DrakeUI.Framework.UIStyle.Custom
        Me.refpasses.Symbol = 61470
        Me.refpasses.SymbolSize = 20
        Me.refpasses.TabIndex = 52
        Me.refpasses.Text = "Refresh"
        '
        'clrbtn
        '
        Me.clrbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.clrbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.clrbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.clrbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.clrbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.clrbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.clrbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.clrbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.clrbtn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.clrbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.clrbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.clrbtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.clrbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.clrbtn.Location = New System.Drawing.Point(609, 8)
        Me.clrbtn.Name = "clrbtn"
        Me.clrbtn.Radius = 15
        Me.clrbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.clrbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.clrbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.clrbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.clrbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.clrbtn.Size = New System.Drawing.Size(122, 30)
        Me.clrbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.clrbtn.Symbol = 61741
        Me.clrbtn.SymbolSize = 20
        Me.clrbtn.TabIndex = 51
        Me.clrbtn.Text = "Clear"
        '
        'statetimer
        '
        '
        'Tracker
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(742, 736)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel6)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Tracker"
        Me.Text = "Tracker"
        Me.Controls.SetChildIndex(Me.Panel6, 0)
        Me.Controls.SetChildIndex(Me.Panel3, 0)
        Me.Controls.SetChildIndex(Me.Panel5, 0)
        Me.Controls.SetChildIndex(Me.tobpanelsti, 0)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tobpanelsti.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents listsites As ListBox
    Friend WithEvents idmonitor As DrakeUI.Framework.DrakeUITextBox
    Friend WithEvents linkmonitor As DrakeUI.Framework.DrakeUITextBox
    Friend WithEvents namemonitor As DrakeUI.Framework.DrakeUITextBox
    Friend WithEvents DrakeWidth_W3 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W2 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W12 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents passtextlog As RichTextBox
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents statetimer As Timer
    Friend WithEvents clrbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents refpasses As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents addnum As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents rembtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents DrakeWidth_W4 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents comboTargts As DrakeUI.Framework.DrakeUIComboBox
End Class
