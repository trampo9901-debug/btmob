<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class apkinstaller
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(apkinstaller))
        Me.Combophones = New DrakeUI.Framework.DrakeUIComboBox()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.checkreplace = New DrakeUI.Framework.DrakeUICheckBox()
        Me.packagetext = New DrakeUI.Framework.DrakeUITextBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.selectapk = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.apkpathtext = New DrakeUI.Framework.DrakeUITextBox()
        Me.installbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.DrakeWidth_W6 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W8 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W7 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W5 = New DrakeUI.Framework.DrakeWidth_W()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.mytitle = New System.Windows.Forms.Label()
        Me.myico = New System.Windows.Forms.PictureBox()
        Me.spl2 = New DrakeUI.Framework.DrakeWidth_W()
        Me.closbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Panel14 = New System.Windows.Forms.Panel()
        Me.DrakeUISymbolLabel6 = New DrakeUI.Framework.DrakeUISymbolLabel()
        Me.defcalls = New DrakeUI.Framework.DrakeUIOSSwitch()
        Me.Panel13 = New System.Windows.Forms.Panel()
        Me.DrakeUISymbolLabel5 = New DrakeUI.Framework.DrakeUISymbolLabel()
        Me.defsms = New DrakeUI.Framework.DrakeUIOSSwitch()
        Me.Panel12 = New System.Windows.Forms.Panel()
        Me.DrakeUISymbolLabel4 = New DrakeUI.Framework.DrakeUISymbolLabel()
        Me.chackbackprims = New DrakeUI.Framework.DrakeUIOSSwitch()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.DrakeUISymbolLabel3 = New DrakeUI.Framework.DrakeUISymbolLabel()
        Me.checkindecators = New DrakeUI.Framework.DrakeUIOSSwitch()
        Me.Panel10 = New System.Windows.Forms.Panel()
        Me.DrakeUISymbolLabel2 = New DrakeUI.Framework.DrakeUISymbolLabel()
        Me.checkprimes = New DrakeUI.Framework.DrakeUIOSSwitch()
        Me.Panel9 = New System.Windows.Forms.Panel()
        Me.DrakeUISymbolLabel1 = New DrakeUI.Framework.DrakeUISymbolLabel()
        Me.CheckGplay = New DrakeUI.Framework.DrakeUIOSSwitch()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.prim1 = New DrakeUI.Framework.DrakeUISymbolLabel()
        Me.checkaccess = New DrakeUI.Framework.DrakeUIOSSwitch()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.loglabel = New System.Windows.Forms.RichTextBox()
        Me.installworker = New System.ComponentModel.BackgroundWorker()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel5.SuspendLayout()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel7.SuspendLayout()
        Me.Panel14.SuspendLayout()
        Me.Panel13.SuspendLayout()
        Me.Panel12.SuspendLayout()
        Me.Panel11.SuspendLayout()
        Me.Panel10.SuspendLayout()
        Me.Panel9.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel8.SuspendLayout()
        Me.SuspendLayout()
        '
        'Combophones
        '
        Me.Combophones.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Combophones.DropDownStyle = DrakeUI.Framework.UIDropDownStyle.DropDownList
        Me.Combophones.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.Combophones.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Combophones.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Combophones.Location = New System.Drawing.Point(264, 11)
        Me.Combophones.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Combophones.MinimumSize = New System.Drawing.Size(47, 0)
        Me.Combophones.Name = "Combophones"
        Me.Combophones.Padding = New System.Windows.Forms.Padding(0, 0, 30, 0)
        Me.Combophones.Radius = 15
        Me.Combophones.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.Combophones.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Combophones.Size = New System.Drawing.Size(157, 31)
        Me.Combophones.Style = DrakeUI.Framework.UIStyle.Custom
        Me.Combophones.TabIndex = 2
        Me.Combophones.Text = "Device"
        Me.Combophones.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.checkreplace)
        Me.Panel2.Controls.Add(Me.packagetext)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(2, 131)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Padding = New System.Windows.Forms.Padding(8, 8, 8, 8)
        Me.Panel2.Size = New System.Drawing.Size(537, 37)
        Me.Panel2.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(196, 8)
        Me.Label1.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(163, 21)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "PackageName( (ID)"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'checkreplace
        '
        Me.checkreplace.CheckBoxColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.checkreplace.Cursor = System.Windows.Forms.Cursors.Hand
        Me.checkreplace.Dock = System.Windows.Forms.DockStyle.Left
        Me.checkreplace.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.checkreplace.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.checkreplace.Location = New System.Drawing.Point(8, 8)
        Me.checkreplace.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.checkreplace.Name = "checkreplace"
        Me.checkreplace.Padding = New System.Windows.Forms.Padding(22, 0, 0, 0)
        Me.checkreplace.Size = New System.Drawing.Size(188, 21)
        Me.checkreplace.Style = DrakeUI.Framework.UIStyle.Custom
        Me.checkreplace.TabIndex = 70
        Me.checkreplace.Text = "Replace existing app"
        '
        'packagetext
        '
        Me.packagetext.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.packagetext.Dock = System.Windows.Forms.DockStyle.Right
        Me.packagetext.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.packagetext.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.packagetext.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.packagetext.ForeColor = System.Drawing.Color.White
        Me.packagetext.Location = New System.Drawing.Point(359, 8)
        Me.packagetext.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.packagetext.Maximum = 2147483647.0R
        Me.packagetext.Minimum = -2147483648.0R
        Me.packagetext.Name = "packagetext"
        Me.packagetext.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.packagetext.Radius = 15
        Me.packagetext.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.packagetext.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.packagetext.Size = New System.Drawing.Size(170, 31)
        Me.packagetext.Style = DrakeUI.Framework.UIStyle.Custom
        Me.packagetext.TabIndex = 69
        Me.packagetext.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        Me.packagetext.Watermark = "..."
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.selectapk)
        Me.Panel3.Controls.Add(Me.Panel1)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(2, 48)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Panel3.Size = New System.Drawing.Size(537, 83)
        Me.Panel3.TabIndex = 9
        '
        'selectapk
        '
        Me.selectapk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.selectapk.Dock = System.Windows.Forms.DockStyle.Right
        Me.selectapk.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.selectapk.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.selectapk.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.selectapk.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.selectapk.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.selectapk.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.selectapk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.selectapk.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.selectapk.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.selectapk.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.selectapk.Location = New System.Drawing.Point(420, 6)
        Me.selectapk.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.selectapk.Name = "selectapk"
        Me.selectapk.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.selectapk.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.selectapk.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.selectapk.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.selectapk.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.selectapk.Size = New System.Drawing.Size(111, 29)
        Me.selectapk.Style = DrakeUI.Framework.UIStyle.Custom
        Me.selectapk.Symbol = 61543
        Me.selectapk.TabIndex = 67
        Me.selectapk.Text = "Select App"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.apkpathtext)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel1.Location = New System.Drawing.Point(6, 35)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Padding = New System.Windows.Forms.Padding(8, 8, 8, 8)
        Me.Panel1.Size = New System.Drawing.Size(525, 42)
        Me.Panel1.TabIndex = 69
        '
        'apkpathtext
        '
        Me.apkpathtext.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.apkpathtext.Dock = System.Windows.Forms.DockStyle.Fill
        Me.apkpathtext.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.apkpathtext.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.apkpathtext.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.apkpathtext.ForeColor = System.Drawing.Color.White
        Me.apkpathtext.Location = New System.Drawing.Point(8, 8)
        Me.apkpathtext.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.apkpathtext.Maximum = 2147483647.0R
        Me.apkpathtext.Minimum = -2147483648.0R
        Me.apkpathtext.Name = "apkpathtext"
        Me.apkpathtext.Padding = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.apkpathtext.Radius = 15
        Me.apkpathtext.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.apkpathtext.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.apkpathtext.Size = New System.Drawing.Size(509, 31)
        Me.apkpathtext.Style = DrakeUI.Framework.UIStyle.Custom
        Me.apkpathtext.TabIndex = 68
        Me.apkpathtext.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        Me.apkpathtext.Watermark = "..."
        '
        'installbtn
        '
        Me.installbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.installbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.installbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.installbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.installbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.installbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.installbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.installbtn.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.installbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.installbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.installbtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.installbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.installbtn.Location = New System.Drawing.Point(426, 6)
        Me.installbtn.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.installbtn.Name = "installbtn"
        Me.installbtn.Radius = 15
        Me.installbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.installbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.installbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.installbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.installbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.installbtn.Size = New System.Drawing.Size(105, 33)
        Me.installbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.installbtn.TabIndex = 66
        Me.installbtn.Text = "Start"
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.Combophones)
        Me.Panel4.Controls.Add(Me.installbtn)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel4.Location = New System.Drawing.Point(2, 623)
        Me.Panel4.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Panel4.Size = New System.Drawing.Size(537, 45)
        Me.Panel4.TabIndex = 67
        '
        'DrakeWidth_W6
        '
        Me.DrakeWidth_W6.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W6.Dock = System.Windows.Forms.DockStyle.Top
        Me.DrakeWidth_W6.Location = New System.Drawing.Point(2, 0)
        Me.DrakeWidth_W6.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.DrakeWidth_W6.Name = "DrakeWidth_W6"
        Me.DrakeWidth_W6.Size = New System.Drawing.Size(537, 2)
        Me.DrakeWidth_W6.TabIndex = 68
        '
        'DrakeWidth_W8
        '
        Me.DrakeWidth_W8.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W8.Cursor = System.Windows.Forms.Cursors.SizeNS
        Me.DrakeWidth_W8.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.DrakeWidth_W8.Location = New System.Drawing.Point(2, 668)
        Me.DrakeWidth_W8.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.DrakeWidth_W8.Name = "DrakeWidth_W8"
        Me.DrakeWidth_W8.Size = New System.Drawing.Size(537, 2)
        Me.DrakeWidth_W8.TabIndex = 69
        '
        'DrakeWidth_W7
        '
        Me.DrakeWidth_W7.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W7.Cursor = System.Windows.Forms.Cursors.SizeWE
        Me.DrakeWidth_W7.Dock = System.Windows.Forms.DockStyle.Right
        Me.DrakeWidth_W7.Location = New System.Drawing.Point(539, 0)
        Me.DrakeWidth_W7.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.DrakeWidth_W7.Name = "DrakeWidth_W7"
        Me.DrakeWidth_W7.Size = New System.Drawing.Size(2, 670)
        Me.DrakeWidth_W7.TabIndex = 70
        '
        'DrakeWidth_W5
        '
        Me.DrakeWidth_W5.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W5.Dock = System.Windows.Forms.DockStyle.Left
        Me.DrakeWidth_W5.Location = New System.Drawing.Point(0, 0)
        Me.DrakeWidth_W5.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.DrakeWidth_W5.Name = "DrakeWidth_W5"
        Me.DrakeWidth_W5.Size = New System.Drawing.Size(2, 670)
        Me.DrakeWidth_W5.TabIndex = 71
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel5.Controls.Add(Me.mytitle)
        Me.Panel5.Controls.Add(Me.myico)
        Me.Panel5.Controls.Add(Me.spl2)
        Me.Panel5.Controls.Add(Me.closbtn)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel5.ForeColor = System.Drawing.Color.White
        Me.Panel5.Location = New System.Drawing.Point(2, 2)
        Me.Panel5.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Padding = New System.Windows.Forms.Padding(8, 8, 8, 8)
        Me.Panel5.Size = New System.Drawing.Size(537, 46)
        Me.Panel5.TabIndex = 2
        '
        'mytitle
        '
        Me.mytitle.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.mytitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mytitle.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.mytitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.mytitle.Location = New System.Drawing.Point(48, 8)
        Me.mytitle.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.mytitle.Name = "mytitle"
        Me.mytitle.Size = New System.Drawing.Size(445, 30)
        Me.mytitle.TabIndex = 40
        Me.mytitle.Text = "Fast APK installer"
        Me.mytitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'myico
        '
        Me.myico.Dock = System.Windows.Forms.DockStyle.Left
        Me.myico.Image = Global.BTMOB.My.Resources.Resources.installapp1
        Me.myico.Location = New System.Drawing.Point(8, 8)
        Me.myico.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.myico.Name = "myico"
        Me.myico.Size = New System.Drawing.Size(40, 30)
        Me.myico.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.myico.TabIndex = 39
        Me.myico.TabStop = False
        '
        'spl2
        '
        Me.spl2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.spl2.Dock = System.Windows.Forms.DockStyle.Right
        Me.spl2.Location = New System.Drawing.Point(493, 8)
        Me.spl2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.spl2.Name = "spl2"
        Me.spl2.Size = New System.Drawing.Size(8, 30)
        Me.spl2.TabIndex = 37
        '
        'closbtn
        '
        Me.closbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.closbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.closbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.closbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.closbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.closbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.closbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.closbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.closbtn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.closbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.closbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.closbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.closbtn.Location = New System.Drawing.Point(501, 8)
        Me.closbtn.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.closbtn.Name = "closbtn"
        Me.closbtn.Radius = 15
        Me.closbtn.RadiusSides = DrakeUI.Framework.UICornerRadiusSides.None
        Me.closbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.closbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.closbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.closbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.closbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.closbtn.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None
        Me.closbtn.Size = New System.Drawing.Size(28, 30)
        Me.closbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.closbtn.Symbol = 61527
        Me.closbtn.SymbolSize = 20
        Me.closbtn.TabIndex = 44
        '
        'Panel7
        '
        Me.Panel7.Controls.Add(Me.Panel14)
        Me.Panel7.Controls.Add(Me.Panel13)
        Me.Panel7.Controls.Add(Me.Panel12)
        Me.Panel7.Controls.Add(Me.Panel11)
        Me.Panel7.Controls.Add(Me.Panel10)
        Me.Panel7.Controls.Add(Me.Panel9)
        Me.Panel7.Controls.Add(Me.Panel6)
        Me.Panel7.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel7.Location = New System.Drawing.Point(6, 6)
        Me.Panel7.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(525, 206)
        Me.Panel7.TabIndex = 6
        '
        'Panel14
        '
        Me.Panel14.Controls.Add(Me.DrakeUISymbolLabel6)
        Me.Panel14.Controls.Add(Me.defcalls)
        Me.Panel14.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel14.Location = New System.Drawing.Point(0, 168)
        Me.Panel14.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel14.Name = "Panel14"
        Me.Panel14.Padding = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Panel14.Size = New System.Drawing.Size(525, 28)
        Me.Panel14.TabIndex = 11
        '
        'DrakeUISymbolLabel6
        '
        Me.DrakeUISymbolLabel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DrakeUISymbolLabel6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.DrakeUISymbolLabel6.ForeColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel6.Location = New System.Drawing.Point(46, 6)
        Me.DrakeUISymbolLabel6.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.DrakeUISymbolLabel6.Name = "DrakeUISymbolLabel6"
        Me.DrakeUISymbolLabel6.Padding = New System.Windows.Forms.Padding(24, 0, 0, 0)
        Me.DrakeUISymbolLabel6.Size = New System.Drawing.Size(474, 16)
        Me.DrakeUISymbolLabel6.Style = DrakeUI.Framework.UIStyle.Custom
        Me.DrakeUISymbolLabel6.Symbol = 61457
        Me.DrakeUISymbolLabel6.SymbolColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel6.SymbolSize = 20
        Me.DrakeUISymbolLabel6.TabIndex = 17
        Me.DrakeUISymbolLabel6.Text = "Set Default CALLS app"
        Me.DrakeUISymbolLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'defcalls
        '
        Me.defcalls.ActiveColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.defcalls.ActiveText = ""
        Me.defcalls.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.defcalls.Dock = System.Windows.Forms.DockStyle.Left
        Me.defcalls.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.defcalls.InActiveText = ""
        Me.defcalls.Location = New System.Drawing.Point(5, 6)
        Me.defcalls.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.defcalls.Name = "defcalls"
        Me.defcalls.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.defcalls.Size = New System.Drawing.Size(41, 16)
        Me.defcalls.Style = DrakeUI.Framework.UIStyle.Custom
        Me.defcalls.TabIndex = 16
        Me.defcalls.Text = "DrakeUIOSSwitch2"
        '
        'Panel13
        '
        Me.Panel13.Controls.Add(Me.DrakeUISymbolLabel5)
        Me.Panel13.Controls.Add(Me.defsms)
        Me.Panel13.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel13.Location = New System.Drawing.Point(0, 140)
        Me.Panel13.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel13.Name = "Panel13"
        Me.Panel13.Padding = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Panel13.Size = New System.Drawing.Size(525, 28)
        Me.Panel13.TabIndex = 10
        '
        'DrakeUISymbolLabel5
        '
        Me.DrakeUISymbolLabel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DrakeUISymbolLabel5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.DrakeUISymbolLabel5.ForeColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel5.Location = New System.Drawing.Point(46, 6)
        Me.DrakeUISymbolLabel5.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.DrakeUISymbolLabel5.Name = "DrakeUISymbolLabel5"
        Me.DrakeUISymbolLabel5.Padding = New System.Windows.Forms.Padding(24, 0, 0, 0)
        Me.DrakeUISymbolLabel5.Size = New System.Drawing.Size(474, 16)
        Me.DrakeUISymbolLabel5.Style = DrakeUI.Framework.UIStyle.Custom
        Me.DrakeUISymbolLabel5.Symbol = 61457
        Me.DrakeUISymbolLabel5.SymbolColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel5.SymbolSize = 20
        Me.DrakeUISymbolLabel5.TabIndex = 17
        Me.DrakeUISymbolLabel5.Text = "Set Default SMS app"
        Me.DrakeUISymbolLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'defsms
        '
        Me.defsms.ActiveColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.defsms.ActiveText = ""
        Me.defsms.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.defsms.Dock = System.Windows.Forms.DockStyle.Left
        Me.defsms.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.defsms.InActiveText = ""
        Me.defsms.Location = New System.Drawing.Point(5, 6)
        Me.defsms.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.defsms.Name = "defsms"
        Me.defsms.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.defsms.Size = New System.Drawing.Size(41, 16)
        Me.defsms.Style = DrakeUI.Framework.UIStyle.Custom
        Me.defsms.TabIndex = 16
        Me.defsms.Text = "DrakeUIOSSwitch1"
        '
        'Panel12
        '
        Me.Panel12.Controls.Add(Me.DrakeUISymbolLabel4)
        Me.Panel12.Controls.Add(Me.chackbackprims)
        Me.Panel12.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel12.Location = New System.Drawing.Point(0, 112)
        Me.Panel12.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel12.Name = "Panel12"
        Me.Panel12.Padding = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Panel12.Size = New System.Drawing.Size(525, 28)
        Me.Panel12.TabIndex = 9
        '
        'DrakeUISymbolLabel4
        '
        Me.DrakeUISymbolLabel4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DrakeUISymbolLabel4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.DrakeUISymbolLabel4.ForeColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel4.Location = New System.Drawing.Point(46, 6)
        Me.DrakeUISymbolLabel4.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.DrakeUISymbolLabel4.Name = "DrakeUISymbolLabel4"
        Me.DrakeUISymbolLabel4.Padding = New System.Windows.Forms.Padding(24, 0, 0, 0)
        Me.DrakeUISymbolLabel4.Size = New System.Drawing.Size(474, 16)
        Me.DrakeUISymbolLabel4.Style = DrakeUI.Framework.UIStyle.Custom
        Me.DrakeUISymbolLabel4.Symbol = 61457
        Me.DrakeUISymbolLabel4.SymbolColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel4.SymbolSize = 20
        Me.DrakeUISymbolLabel4.TabIndex = 17
        Me.DrakeUISymbolLabel4.Text = "Enable Background Permissions"
        Me.DrakeUISymbolLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'chackbackprims
        '
        Me.chackbackprims.ActiveColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.chackbackprims.ActiveText = ""
        Me.chackbackprims.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.chackbackprims.Dock = System.Windows.Forms.DockStyle.Left
        Me.chackbackprims.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.chackbackprims.InActiveText = ""
        Me.chackbackprims.Location = New System.Drawing.Point(5, 6)
        Me.chackbackprims.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.chackbackprims.Name = "chackbackprims"
        Me.chackbackprims.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.chackbackprims.Size = New System.Drawing.Size(41, 16)
        Me.chackbackprims.Style = DrakeUI.Framework.UIStyle.Custom
        Me.chackbackprims.TabIndex = 16
        Me.chackbackprims.Text = "DrakeUIOSSwitch1"
        '
        'Panel11
        '
        Me.Panel11.Controls.Add(Me.DrakeUISymbolLabel3)
        Me.Panel11.Controls.Add(Me.checkindecators)
        Me.Panel11.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel11.Location = New System.Drawing.Point(0, 84)
        Me.Panel11.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel11.Name = "Panel11"
        Me.Panel11.Padding = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Panel11.Size = New System.Drawing.Size(525, 28)
        Me.Panel11.TabIndex = 8
        '
        'DrakeUISymbolLabel3
        '
        Me.DrakeUISymbolLabel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DrakeUISymbolLabel3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.DrakeUISymbolLabel3.ForeColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel3.Location = New System.Drawing.Point(46, 6)
        Me.DrakeUISymbolLabel3.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.DrakeUISymbolLabel3.Name = "DrakeUISymbolLabel3"
        Me.DrakeUISymbolLabel3.Padding = New System.Windows.Forms.Padding(24, 0, 0, 0)
        Me.DrakeUISymbolLabel3.Size = New System.Drawing.Size(474, 16)
        Me.DrakeUISymbolLabel3.Style = DrakeUI.Framework.UIStyle.Custom
        Me.DrakeUISymbolLabel3.Symbol = 61735
        Me.DrakeUISymbolLabel3.SymbolColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel3.SymbolSize = 20
        Me.DrakeUISymbolLabel3.TabIndex = 17
        Me.DrakeUISymbolLabel3.Text = "Disable Camera/Mic indicator (green dot)"
        Me.DrakeUISymbolLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'checkindecators
        '
        Me.checkindecators.ActiveColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.checkindecators.ActiveText = ""
        Me.checkindecators.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.checkindecators.Dock = System.Windows.Forms.DockStyle.Left
        Me.checkindecators.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.checkindecators.InActiveText = ""
        Me.checkindecators.Location = New System.Drawing.Point(5, 6)
        Me.checkindecators.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.checkindecators.Name = "checkindecators"
        Me.checkindecators.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.checkindecators.Size = New System.Drawing.Size(41, 16)
        Me.checkindecators.Style = DrakeUI.Framework.UIStyle.Custom
        Me.checkindecators.TabIndex = 16
        Me.checkindecators.Text = "DrakeUIOSSwitch1"
        '
        'Panel10
        '
        Me.Panel10.Controls.Add(Me.DrakeUISymbolLabel2)
        Me.Panel10.Controls.Add(Me.checkprimes)
        Me.Panel10.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel10.Location = New System.Drawing.Point(0, 56)
        Me.Panel10.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel10.Name = "Panel10"
        Me.Panel10.Padding = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Panel10.Size = New System.Drawing.Size(525, 28)
        Me.Panel10.TabIndex = 7
        '
        'DrakeUISymbolLabel2
        '
        Me.DrakeUISymbolLabel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DrakeUISymbolLabel2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.DrakeUISymbolLabel2.ForeColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel2.Location = New System.Drawing.Point(46, 6)
        Me.DrakeUISymbolLabel2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.DrakeUISymbolLabel2.Name = "DrakeUISymbolLabel2"
        Me.DrakeUISymbolLabel2.Padding = New System.Windows.Forms.Padding(24, 0, 0, 0)
        Me.DrakeUISymbolLabel2.Size = New System.Drawing.Size(474, 16)
        Me.DrakeUISymbolLabel2.Style = DrakeUI.Framework.UIStyle.Custom
        Me.DrakeUISymbolLabel2.Symbol = 61848
        Me.DrakeUISymbolLabel2.SymbolColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel2.SymbolSize = 20
        Me.DrakeUISymbolLabel2.TabIndex = 17
        Me.DrakeUISymbolLabel2.Text = "Grant Permissions"
        Me.DrakeUISymbolLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'checkprimes
        '
        Me.checkprimes.ActiveColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.checkprimes.ActiveText = ""
        Me.checkprimes.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.checkprimes.Dock = System.Windows.Forms.DockStyle.Left
        Me.checkprimes.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.checkprimes.InActiveText = ""
        Me.checkprimes.Location = New System.Drawing.Point(5, 6)
        Me.checkprimes.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.checkprimes.Name = "checkprimes"
        Me.checkprimes.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.checkprimes.Size = New System.Drawing.Size(41, 16)
        Me.checkprimes.Style = DrakeUI.Framework.UIStyle.Custom
        Me.checkprimes.TabIndex = 16
        Me.checkprimes.Text = "DrakeUIOSSwitch1"
        '
        'Panel9
        '
        Me.Panel9.Controls.Add(Me.DrakeUISymbolLabel1)
        Me.Panel9.Controls.Add(Me.CheckGplay)
        Me.Panel9.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel9.Location = New System.Drawing.Point(0, 28)
        Me.Panel9.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel9.Name = "Panel9"
        Me.Panel9.Padding = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Panel9.Size = New System.Drawing.Size(525, 28)
        Me.Panel9.TabIndex = 6
        '
        'DrakeUISymbolLabel1
        '
        Me.DrakeUISymbolLabel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DrakeUISymbolLabel1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.DrakeUISymbolLabel1.ForeColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel1.Location = New System.Drawing.Point(46, 6)
        Me.DrakeUISymbolLabel1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.DrakeUISymbolLabel1.Name = "DrakeUISymbolLabel1"
        Me.DrakeUISymbolLabel1.Padding = New System.Windows.Forms.Padding(24, 0, 0, 0)
        Me.DrakeUISymbolLabel1.Size = New System.Drawing.Size(474, 16)
        Me.DrakeUISymbolLabel1.Style = DrakeUI.Framework.UIStyle.Custom
        Me.DrakeUISymbolLabel1.Symbol = 61735
        Me.DrakeUISymbolLabel1.SymbolColor = System.Drawing.Color.White
        Me.DrakeUISymbolLabel1.SymbolSize = 20
        Me.DrakeUISymbolLabel1.TabIndex = 17
        Me.DrakeUISymbolLabel1.Text = "Remove Google play"
        Me.DrakeUISymbolLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'CheckGplay
        '
        Me.CheckGplay.ActiveColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.CheckGplay.ActiveText = ""
        Me.CheckGplay.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.CheckGplay.Dock = System.Windows.Forms.DockStyle.Left
        Me.CheckGplay.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.CheckGplay.InActiveText = ""
        Me.CheckGplay.Location = New System.Drawing.Point(5, 6)
        Me.CheckGplay.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.CheckGplay.Name = "CheckGplay"
        Me.CheckGplay.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.CheckGplay.Size = New System.Drawing.Size(41, 16)
        Me.CheckGplay.Style = DrakeUI.Framework.UIStyle.Custom
        Me.CheckGplay.TabIndex = 16
        Me.CheckGplay.Text = "DrakeUIOSSwitch1"
        '
        'Panel6
        '
        Me.Panel6.Controls.Add(Me.prim1)
        Me.Panel6.Controls.Add(Me.checkaccess)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel6.Location = New System.Drawing.Point(0, 0)
        Me.Panel6.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Padding = New System.Windows.Forms.Padding(5, 6, 5, 6)
        Me.Panel6.Size = New System.Drawing.Size(525, 28)
        Me.Panel6.TabIndex = 5
        '
        'prim1
        '
        Me.prim1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.prim1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.prim1.ForeColor = System.Drawing.Color.White
        Me.prim1.Location = New System.Drawing.Point(46, 6)
        Me.prim1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.prim1.Name = "prim1"
        Me.prim1.Padding = New System.Windows.Forms.Padding(24, 0, 0, 0)
        Me.prim1.Size = New System.Drawing.Size(474, 16)
        Me.prim1.Style = DrakeUI.Framework.UIStyle.Custom
        Me.prim1.Symbol = 61870
        Me.prim1.SymbolColor = System.Drawing.Color.White
        Me.prim1.SymbolSize = 20
        Me.prim1.TabIndex = 17
        Me.prim1.Text = "Enable Accessibility"
        Me.prim1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'checkaccess
        '
        Me.checkaccess.ActiveColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.checkaccess.ActiveText = ""
        Me.checkaccess.ButtonColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.checkaccess.Dock = System.Windows.Forms.DockStyle.Left
        Me.checkaccess.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.checkaccess.InActiveText = ""
        Me.checkaccess.Location = New System.Drawing.Point(5, 6)
        Me.checkaccess.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.checkaccess.Name = "checkaccess"
        Me.checkaccess.Padding = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.checkaccess.Size = New System.Drawing.Size(41, 16)
        Me.checkaccess.Style = DrakeUI.Framework.UIStyle.Custom
        Me.checkaccess.TabIndex = 16
        Me.checkaccess.Text = "DrakeUIOSSwitch1"
        '
        'Panel8
        '
        Me.Panel8.Controls.Add(Me.loglabel)
        Me.Panel8.Controls.Add(Me.Panel7)
        Me.Panel8.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel8.Location = New System.Drawing.Point(2, 168)
        Me.Panel8.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Panel8.Size = New System.Drawing.Size(537, 455)
        Me.Panel8.TabIndex = 7
        '
        'loglabel
        '
        Me.loglabel.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.loglabel.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.loglabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.loglabel.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.loglabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.loglabel.Location = New System.Drawing.Point(6, 212)
        Me.loglabel.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.loglabel.Name = "loglabel"
        Me.loglabel.ReadOnly = True
        Me.loglabel.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.loglabel.Size = New System.Drawing.Size(525, 237)
        Me.loglabel.TabIndex = 42
        Me.loglabel.Text = ""
        '
        'installworker
        '
        '
        'apkinstaller
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(541, 670)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel8)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel5)
        Me.Controls.Add(Me.DrakeWidth_W6)
        Me.Controls.Add(Me.DrakeWidth_W8)
        Me.Controls.Add(Me.DrakeWidth_W7)
        Me.Controls.Add(Me.DrakeWidth_W5)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "apkinstaller"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "apkinstaller"
        Me.Panel2.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel7.ResumeLayout(False)
        Me.Panel14.ResumeLayout(False)
        Me.Panel13.ResumeLayout(False)
        Me.Panel12.ResumeLayout(False)
        Me.Panel11.ResumeLayout(False)
        Me.Panel10.ResumeLayout(False)
        Me.Panel9.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel8.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Combophones As DrakeUI.Framework.DrakeUIComboBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents installbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents Panel4 As Panel
    Friend WithEvents DrakeWidth_W6 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W8 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W7 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W5 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents Panel5 As Panel
    Public WithEvents mytitle As Label
    Public WithEvents myico As PictureBox
    Friend WithEvents spl2 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents closbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents selectapk As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents packagetext As DrakeUI.Framework.DrakeUITextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents apkpathtext As DrakeUI.Framework.DrakeUITextBox
    Friend WithEvents Panel7 As Panel
    Friend WithEvents Panel9 As Panel
    Friend WithEvents DrakeUISymbolLabel1 As DrakeUI.Framework.DrakeUISymbolLabel
    Friend WithEvents CheckGplay As DrakeUI.Framework.DrakeUIOSSwitch
    Friend WithEvents Panel6 As Panel
    Friend WithEvents prim1 As DrakeUI.Framework.DrakeUISymbolLabel
    Friend WithEvents checkaccess As DrakeUI.Framework.DrakeUIOSSwitch
    Friend WithEvents Panel8 As Panel
    Friend WithEvents Panel10 As Panel
    Friend WithEvents DrakeUISymbolLabel2 As DrakeUI.Framework.DrakeUISymbolLabel
    Friend WithEvents checkprimes As DrakeUI.Framework.DrakeUIOSSwitch
    Friend WithEvents Panel11 As Panel
    Friend WithEvents DrakeUISymbolLabel3 As DrakeUI.Framework.DrakeUISymbolLabel
    Friend WithEvents checkindecators As DrakeUI.Framework.DrakeUIOSSwitch
    Friend WithEvents Panel12 As Panel
    Friend WithEvents DrakeUISymbolLabel4 As DrakeUI.Framework.DrakeUISymbolLabel
    Friend WithEvents chackbackprims As DrakeUI.Framework.DrakeUIOSSwitch
    Friend WithEvents checkreplace As DrakeUI.Framework.DrakeUICheckBox
    Friend WithEvents loglabel As RichTextBox
    Friend WithEvents installworker As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel14 As Panel
    Friend WithEvents DrakeUISymbolLabel6 As DrakeUI.Framework.DrakeUISymbolLabel
    Friend WithEvents defcalls As DrakeUI.Framework.DrakeUIOSSwitch
    Friend WithEvents Panel13 As Panel
    Friend WithEvents DrakeUISymbolLabel5 As DrakeUI.Framework.DrakeUISymbolLabel
    Friend WithEvents defsms As DrakeUI.Framework.DrakeUIOSSwitch
End Class
