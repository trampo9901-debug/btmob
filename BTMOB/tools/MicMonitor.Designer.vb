<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MicMonitor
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
        Me.progressbaradio = New DrakeUI.Framework.DrakeUITrackBar()
        Me.comboqultz = New DrakeUI.Framework.DrakeUIComboBox()
        Me.combosrces = New DrakeUI.Framework.DrakeUIComboBox()
        Me.statetimer = New System.Windows.Forms.Timer(Me.components)
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.stopbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.DrakeWidth_W3 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W2 = New DrakeUI.Framework.DrakeWidth_W()
        Me.startbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.mictoolbox = New System.Windows.Forms.TableLayoutPanel()
        Me.continuebtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.pausebtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.recordbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tobpanelsti.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.mictoolbox.SuspendLayout()
        Me.SuspendLayout()
        '
        'pinbtn
        '
        Me.pinbtn.Location = New System.Drawing.Point(452, 5)
        '
        'minibtn
        '
        Me.minibtn.Location = New System.Drawing.Point(494, 5)
        '
        'closbtn
        '
        Me.closbtn.Location = New System.Drawing.Point(536, 5)
        '
        'mytitle
        '
        Me.mytitle.Size = New System.Drawing.Size(568, 19)
        '
        'tobpanelsti
        '
        Me.tobpanelsti.Size = New System.Drawing.Size(578, 29)
        '
        'progressbaradio
        '
        Me.progressbaradio.BackColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.progressbaradio.DisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.progressbaradio.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.progressbaradio.Enabled = False
        Me.progressbaradio.FillColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.progressbaradio.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.progressbaradio.ForeColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.progressbaradio.Location = New System.Drawing.Point(9, 58)
        Me.progressbaradio.Name = "progressbaradio"
        Me.progressbaradio.RectColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.progressbaradio.Size = New System.Drawing.Size(560, 15)
        Me.progressbaradio.Style = DrakeUI.Framework.UIStyle.Custom
        Me.progressbaradio.TabIndex = 42
        Me.progressbaradio.Text = "DrakeUITrackBar4"
        '
        'comboqultz
        '
        Me.comboqultz.Dock = System.Windows.Forms.DockStyle.Left
        Me.comboqultz.DropDownStyle = DrakeUI.Framework.UIDropDownStyle.DropDownList
        Me.comboqultz.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.comboqultz.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.comboqultz.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.comboqultz.Items.AddRange(New Object() {"8000 (Hz)", "11025 (Hz)", "16000 (Hz)", "22050 (Hz)", "32000 (Hz)", "44100 (Hz)"})
        Me.comboqultz.Location = New System.Drawing.Point(187, 10)
        Me.comboqultz.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.comboqultz.MinimumSize = New System.Drawing.Size(56, 0)
        Me.comboqultz.Name = "comboqultz"
        Me.comboqultz.Padding = New System.Windows.Forms.Padding(0, 0, 30, 0)
        Me.comboqultz.Radius = 15
        Me.comboqultz.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.comboqultz.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.comboqultz.Size = New System.Drawing.Size(148, 27)
        Me.comboqultz.Style = DrakeUI.Framework.UIStyle.Custom
        Me.comboqultz.TabIndex = 43
        Me.comboqultz.Text = "Audio Quality"
        Me.comboqultz.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        '
        'combosrces
        '
        Me.combosrces.Dock = System.Windows.Forms.DockStyle.Left
        Me.combosrces.DropDownStyle = DrakeUI.Framework.UIDropDownStyle.DropDownList
        Me.combosrces.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.combosrces.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.combosrces.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.combosrces.Items.AddRange(New Object() {"DEFAULT", "MIC", "RECOGNITION", "COMMUNICATION", "CAMCORDER"})
        Me.combosrces.Location = New System.Drawing.Point(9, 10)
        Me.combosrces.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.combosrces.MinimumSize = New System.Drawing.Size(56, 0)
        Me.combosrces.Name = "combosrces"
        Me.combosrces.Padding = New System.Windows.Forms.Padding(0, 0, 30, 0)
        Me.combosrces.Radius = 15
        Me.combosrces.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.combosrces.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.combosrces.Size = New System.Drawing.Size(148, 27)
        Me.combosrces.Style = DrakeUI.Framework.UIStyle.Custom
        Me.combosrces.TabIndex = 50
        Me.combosrces.Text = "DEFAULT"
        Me.combosrces.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        '
        'statetimer
        '
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel3.Controls.Add(Me.stopbtn)
        Me.Panel3.Controls.Add(Me.DrakeWidth_W3)
        Me.Panel3.Controls.Add(Me.comboqultz)
        Me.Panel3.Controls.Add(Me.DrakeWidth_W2)
        Me.Panel3.Controls.Add(Me.combosrces)
        Me.Panel3.Controls.Add(Me.startbtn)
        Me.Panel3.Controls.Add(Me.progressbaradio)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(2, 66)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Padding = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.Panel3.Size = New System.Drawing.Size(578, 83)
        Me.Panel3.TabIndex = 51
        '
        'stopbtn
        '
        Me.stopbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.stopbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.stopbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.stopbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.stopbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.stopbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.stopbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.stopbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.stopbtn.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.stopbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.stopbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.stopbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.stopbtn.Location = New System.Drawing.Point(452, 10)
        Me.stopbtn.Name = "stopbtn"
        Me.stopbtn.Radius = 15
        Me.stopbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.stopbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.stopbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.stopbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.stopbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.stopbtn.Size = New System.Drawing.Size(54, 48)
        Me.stopbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.stopbtn.Symbol = 61516
        Me.stopbtn.SymbolSize = 18
        Me.stopbtn.TabIndex = 54
        '
        'DrakeWidth_W3
        '
        Me.DrakeWidth_W3.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W3.Dock = System.Windows.Forms.DockStyle.Right
        Me.DrakeWidth_W3.Location = New System.Drawing.Point(506, 10)
        Me.DrakeWidth_W3.Name = "DrakeWidth_W3"
        Me.DrakeWidth_W3.Size = New System.Drawing.Size(9, 48)
        Me.DrakeWidth_W3.TabIndex = 52
        '
        'DrakeWidth_W2
        '
        Me.DrakeWidth_W2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W2.Dock = System.Windows.Forms.DockStyle.Left
        Me.DrakeWidth_W2.Location = New System.Drawing.Point(157, 10)
        Me.DrakeWidth_W2.Name = "DrakeWidth_W2"
        Me.DrakeWidth_W2.Size = New System.Drawing.Size(30, 48)
        Me.DrakeWidth_W2.TabIndex = 51
        '
        'startbtn
        '
        Me.startbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.startbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.startbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.startbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.startbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.startbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.startbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.startbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.startbtn.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.startbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.startbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.startbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.startbtn.Location = New System.Drawing.Point(515, 10)
        Me.startbtn.Name = "startbtn"
        Me.startbtn.Radius = 15
        Me.startbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.startbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.startbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.startbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.startbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.startbtn.Size = New System.Drawing.Size(54, 48)
        Me.startbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.startbtn.Symbol = 61515
        Me.startbtn.SymbolSize = 18
        Me.startbtn.TabIndex = 53
        '
        'mictoolbox
        '
        Me.mictoolbox.ColumnCount = 3
        Me.mictoolbox.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.mictoolbox.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.mictoolbox.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.mictoolbox.Controls.Add(Me.continuebtn, 0, 0)
        Me.mictoolbox.Controls.Add(Me.pausebtn, 0, 0)
        Me.mictoolbox.Controls.Add(Me.recordbtn, 0, 0)
        Me.mictoolbox.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.mictoolbox.Location = New System.Drawing.Point(2, 149)
        Me.mictoolbox.Name = "mictoolbox"
        Me.mictoolbox.Padding = New System.Windows.Forms.Padding(8)
        Me.mictoolbox.RowCount = 1
        Me.mictoolbox.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.mictoolbox.Size = New System.Drawing.Size(578, 65)
        Me.mictoolbox.TabIndex = 55
        '
        'continuebtn
        '
        Me.continuebtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.continuebtn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.continuebtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.continuebtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.continuebtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.continuebtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.continuebtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.continuebtn.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.continuebtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.continuebtn.ForeDisableColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.continuebtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.continuebtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.continuebtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.continuebtn.Location = New System.Drawing.Point(387, 13)
        Me.continuebtn.Margin = New System.Windows.Forms.Padding(5)
        Me.continuebtn.Name = "continuebtn"
        Me.continuebtn.Radius = 15
        Me.continuebtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.continuebtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.continuebtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.continuebtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.continuebtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.continuebtn.Size = New System.Drawing.Size(178, 39)
        Me.continuebtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.continuebtn.Symbol = 57422
        Me.continuebtn.TabIndex = 24
        Me.continuebtn.Text = "Continue"
        '
        'pausebtn
        '
        Me.pausebtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pausebtn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pausebtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.pausebtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.pausebtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.pausebtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.pausebtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.pausebtn.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.pausebtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pausebtn.ForeDisableColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pausebtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.pausebtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.pausebtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.pausebtn.Location = New System.Drawing.Point(200, 13)
        Me.pausebtn.Margin = New System.Windows.Forms.Padding(5)
        Me.pausebtn.Name = "pausebtn"
        Me.pausebtn.Padding = New System.Windows.Forms.Padding(5)
        Me.pausebtn.Radius = 15
        Me.pausebtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pausebtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.pausebtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.pausebtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pausebtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.pausebtn.Size = New System.Drawing.Size(177, 39)
        Me.pausebtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.pausebtn.Symbol = 62091
        Me.pausebtn.TabIndex = 25
        Me.pausebtn.Text = "Pause"
        '
        'recordbtn
        '
        Me.recordbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.recordbtn.Dock = System.Windows.Forms.DockStyle.Fill
        Me.recordbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.recordbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.recordbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.recordbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.recordbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.recordbtn.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.recordbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.recordbtn.ForeDisableColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.recordbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.recordbtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.recordbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.recordbtn.Location = New System.Drawing.Point(13, 13)
        Me.recordbtn.Margin = New System.Windows.Forms.Padding(5)
        Me.recordbtn.Name = "recordbtn"
        Me.recordbtn.Radius = 15
        Me.recordbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.recordbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.recordbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.recordbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.recordbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.recordbtn.Size = New System.Drawing.Size(177, 39)
        Me.recordbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.recordbtn.Symbol = 61744
        Me.recordbtn.TabIndex = 23
        Me.recordbtn.Text = "Record"
        '
        'MicMonitor
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(582, 216)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.mictoolbox)
        Me.Name = "MicMonitor"
        Me.Text = "BT | Microphone"
        Me.Controls.SetChildIndex(Me.tobpanelsti, 0)
        Me.Controls.SetChildIndex(Me.mictoolbox, 0)
        Me.Controls.SetChildIndex(Me.Panel3, 0)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tobpanelsti.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.mictoolbox.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents progressbaradio As DrakeUI.Framework.DrakeUITrackBar
    Friend WithEvents comboqultz As DrakeUI.Framework.DrakeUIComboBox
    Friend WithEvents combosrces As DrakeUI.Framework.DrakeUIComboBox
    Friend WithEvents statetimer As Timer
    Friend WithEvents Panel3 As Panel
    Friend WithEvents DrakeWidth_W3 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W2 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents startbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents stopbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents mictoolbox As TableLayoutPanel
    Friend WithEvents continuebtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents pausebtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents recordbtn As DrakeUI.Framework.DrakeUIButtonIcon
End Class
