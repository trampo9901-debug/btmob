<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class SMSmaker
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(SMSmaker))
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.msgtext = New DrakeUI.Framework.DrakeUITextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.numslist = New System.Windows.Forms.ListBox()
        Me.importbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.emptytext = New System.Windows.Forms.Label()
        Me.remnum = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.DrakeWidth_W3 = New DrakeUI.Framework.DrakeWidth_W()
        Me.addnum = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.DrakeWidth_W4 = New DrakeUI.Framework.DrakeWidth_W()
        Me.combosims = New DrakeUI.Framework.DrakeUIComboBox()
        Me.phonetext = New DrakeUI.Framework.DrakeUITextBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.cncelbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.DrakeWidth_W2 = New DrakeUI.Framework.DrakeWidth_W()
        Me.sendbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tobpanelsti.SuspendLayout()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.SuspendLayout()
        '
        'myscr
        '
        Me.myscr.Visible = False
        '
        'pinbtn
        '
        Me.pinbtn.Location = New System.Drawing.Point(607, 5)
        Me.pinbtn.Visible = False
        '
        'minibtn
        '
        Me.minibtn.Location = New System.Drawing.Point(649, 5)
        Me.minibtn.Visible = False
        '
        'closbtn
        '
        Me.closbtn.Location = New System.Drawing.Point(691, 5)
        Me.closbtn.Visible = False
        '
        'mytitle
        '
        Me.mytitle.Size = New System.Drawing.Size(723, 19)
        '
        'tobpanelsti
        '
        Me.tobpanelsti.Size = New System.Drawing.Size(733, 29)
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 401.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.Panel6, 1, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.Panel5, 0, 0)
        Me.TableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(2, 110)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(733, 561)
        Me.TableLayoutPanel1.TabIndex = 40
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel6.Controls.Add(Me.Panel2)
        Me.Panel6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel6.Location = New System.Drawing.Point(335, 3)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Padding = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.Panel6.Size = New System.Drawing.Size(395, 555)
        Me.Panel6.TabIndex = 44
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.msgtext)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(9, 10)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(377, 535)
        Me.Panel2.TabIndex = 2
        '
        'msgtext
        '
        Me.msgtext.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.msgtext.Dock = System.Windows.Forms.DockStyle.Fill
        Me.msgtext.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.msgtext.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.msgtext.ForeColor = System.Drawing.Color.White
        Me.msgtext.Location = New System.Drawing.Point(0, 31)
        Me.msgtext.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.msgtext.Maximum = 2147483647.0R
        Me.msgtext.Minimum = -2147483648.0R
        Me.msgtext.Multiline = True
        Me.msgtext.Name = "msgtext"
        Me.msgtext.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.msgtext.Radius = 15
        Me.msgtext.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.msgtext.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.msgtext.Size = New System.Drawing.Size(377, 504)
        Me.msgtext.Style = DrakeUI.Framework.UIStyle.Custom
        Me.msgtext.StyleCustomMode = True
        Me.msgtext.TabIndex = 19
        Me.msgtext.TextAlignment = System.Drawing.ContentAlignment.TopLeft
        Me.msgtext.Watermark = "ex: 123456789"
        '
        'Label1
        '
        Me.Label1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(0, 0)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(377, 31)
        Me.Label1.TabIndex = 43
        Me.Label1.Text = "Message"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Panel5
        '
        Me.Panel5.Controls.Add(Me.numslist)
        Me.Panel5.Controls.Add(Me.importbtn)
        Me.Panel5.Controls.Add(Me.emptytext)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel5.Location = New System.Drawing.Point(3, 3)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Padding = New System.Windows.Forms.Padding(10)
        Me.Panel5.Size = New System.Drawing.Size(326, 555)
        Me.Panel5.TabIndex = 43
        '
        'numslist
        '
        Me.numslist.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.numslist.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.numslist.Dock = System.Windows.Forms.DockStyle.Fill
        Me.numslist.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.numslist.ForeColor = System.Drawing.Color.White
        Me.numslist.FormattingEnabled = True
        Me.numslist.ItemHeight = 20
        Me.numslist.Location = New System.Drawing.Point(10, 41)
        Me.numslist.Name = "numslist"
        Me.numslist.Size = New System.Drawing.Size(306, 461)
        Me.numslist.TabIndex = 44
        '
        'importbtn
        '
        Me.importbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.importbtn.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.importbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.importbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.importbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.importbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.importbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.importbtn.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.importbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.importbtn.ForeDisableColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.importbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.importbtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.importbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.importbtn.Location = New System.Drawing.Point(10, 502)
        Me.importbtn.Margin = New System.Windows.Forms.Padding(5)
        Me.importbtn.Name = "importbtn"
        Me.importbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.importbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.importbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.importbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.importbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.importbtn.Size = New System.Drawing.Size(306, 43)
        Me.importbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.importbtn.Symbol = 61584
        Me.importbtn.TabIndex = 45
        Me.importbtn.Text = "import"
        '
        'emptytext
        '
        Me.emptytext.Dock = System.Windows.Forms.DockStyle.Top
        Me.emptytext.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.emptytext.ForeColor = System.Drawing.Color.Transparent
        Me.emptytext.Location = New System.Drawing.Point(10, 10)
        Me.emptytext.Name = "emptytext"
        Me.emptytext.Size = New System.Drawing.Size(306, 31)
        Me.emptytext.TabIndex = 42
        Me.emptytext.Text = "Phone numbers"
        Me.emptytext.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'remnum
        '
        Me.remnum.Cursor = System.Windows.Forms.Cursors.Hand
        Me.remnum.Dock = System.Windows.Forms.DockStyle.Left
        Me.remnum.Enabled = False
        Me.remnum.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.remnum.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.remnum.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.remnum.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.remnum.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.remnum.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.remnum.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.remnum.ForeDisableColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.remnum.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.remnum.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.remnum.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.remnum.Location = New System.Drawing.Point(212, 10)
        Me.remnum.Name = "remnum"
        Me.remnum.Radius = 15
        Me.remnum.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.remnum.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.remnum.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.remnum.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.remnum.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.remnum.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom
        Me.remnum.Size = New System.Drawing.Size(40, 24)
        Me.remnum.Style = DrakeUI.Framework.UIStyle.Custom
        Me.remnum.Symbol = 61544
        Me.remnum.SymbolSize = 19
        Me.remnum.TabIndex = 20
        '
        'DrakeWidth_W3
        '
        Me.DrakeWidth_W3.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W3.Dock = System.Windows.Forms.DockStyle.Left
        Me.DrakeWidth_W3.Location = New System.Drawing.Point(252, 10)
        Me.DrakeWidth_W3.Name = "DrakeWidth_W3"
        Me.DrakeWidth_W3.Size = New System.Drawing.Size(16, 24)
        Me.DrakeWidth_W3.TabIndex = 23
        '
        'addnum
        '
        Me.addnum.Cursor = System.Windows.Forms.Cursors.Hand
        Me.addnum.Dock = System.Windows.Forms.DockStyle.Left
        Me.addnum.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.addnum.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.addnum.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.addnum.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.addnum.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.addnum.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.addnum.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.addnum.ForeDisableColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.addnum.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.addnum.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.addnum.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.addnum.Location = New System.Drawing.Point(268, 10)
        Me.addnum.Name = "addnum"
        Me.addnum.Radius = 15
        Me.addnum.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.addnum.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.addnum.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.addnum.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.addnum.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.addnum.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom
        Me.addnum.Size = New System.Drawing.Size(40, 24)
        Me.addnum.Style = DrakeUI.Framework.UIStyle.Custom
        Me.addnum.Symbol = 61543
        Me.addnum.SymbolSize = 19
        Me.addnum.TabIndex = 19
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel3.Controls.Add(Me.addnum)
        Me.Panel3.Controls.Add(Me.DrakeWidth_W3)
        Me.Panel3.Controls.Add(Me.remnum)
        Me.Panel3.Controls.Add(Me.DrakeWidth_W4)
        Me.Panel3.Controls.Add(Me.combosims)
        Me.Panel3.Controls.Add(Me.phonetext)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(2, 66)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Padding = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.Panel3.Size = New System.Drawing.Size(733, 44)
        Me.Panel3.TabIndex = 41
        '
        'DrakeWidth_W4
        '
        Me.DrakeWidth_W4.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W4.Dock = System.Windows.Forms.DockStyle.Left
        Me.DrakeWidth_W4.Location = New System.Drawing.Point(196, 10)
        Me.DrakeWidth_W4.Name = "DrakeWidth_W4"
        Me.DrakeWidth_W4.Size = New System.Drawing.Size(16, 24)
        Me.DrakeWidth_W4.TabIndex = 50
        '
        'combosims
        '
        Me.combosims.Dock = System.Windows.Forms.DockStyle.Right
        Me.combosims.DropDownStyle = DrakeUI.Framework.UIDropDownStyle.DropDownList
        Me.combosims.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.combosims.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.combosims.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.combosims.ForeColor = System.Drawing.Color.White
        Me.combosims.Items.AddRange(New Object() {"All SIM's"})
        Me.combosims.Location = New System.Drawing.Point(581, 10)
        Me.combosims.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.combosims.MinimumSize = New System.Drawing.Size(56, 0)
        Me.combosims.Name = "combosims"
        Me.combosims.Padding = New System.Windows.Forms.Padding(0, 0, 30, 0)
        Me.combosims.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.combosims.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.combosims.Size = New System.Drawing.Size(143, 27)
        Me.combosims.Style = DrakeUI.Framework.UIStyle.Custom
        Me.combosims.TabIndex = 49
        Me.combosims.Text = "All SIM's"
        Me.combosims.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        Me.combosims.Watermark = "install type"
        '
        'phonetext
        '
        Me.phonetext.Cursor = System.Windows.Forms.Cursors.IBeam
        Me.phonetext.Dock = System.Windows.Forms.DockStyle.Left
        Me.phonetext.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.phonetext.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.phonetext.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.phonetext.ForeColor = System.Drawing.Color.White
        Me.phonetext.Location = New System.Drawing.Point(9, 10)
        Me.phonetext.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.phonetext.Maximum = 2147483647.0R
        Me.phonetext.Minimum = -2147483648.0R
        Me.phonetext.Name = "phonetext"
        Me.phonetext.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.phonetext.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.phonetext.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.phonetext.Size = New System.Drawing.Size(187, 27)
        Me.phonetext.Style = DrakeUI.Framework.UIStyle.Custom
        Me.phonetext.TabIndex = 18
        Me.phonetext.TextAlignment = System.Drawing.ContentAlignment.TopCenter
        Me.phonetext.Watermark = "ex: 123456789"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel4.Controls.Add(Me.cncelbtn)
        Me.Panel4.Controls.Add(Me.DrakeWidth_W2)
        Me.Panel4.Controls.Add(Me.sendbtn)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel4.Location = New System.Drawing.Point(2, 671)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Padding = New System.Windows.Forms.Padding(10)
        Me.Panel4.Size = New System.Drawing.Size(733, 63)
        Me.Panel4.TabIndex = 42
        '
        'cncelbtn
        '
        Me.cncelbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.cncelbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.cncelbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.cncelbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.cncelbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.cncelbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.cncelbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.cncelbtn.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cncelbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.cncelbtn.ForeDisableColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.cncelbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.cncelbtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.cncelbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.cncelbtn.Location = New System.Drawing.Point(498, 10)
        Me.cncelbtn.Margin = New System.Windows.Forms.Padding(5)
        Me.cncelbtn.Name = "cncelbtn"
        Me.cncelbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cncelbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.cncelbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.cncelbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cncelbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.cncelbtn.Size = New System.Drawing.Size(100, 43)
        Me.cncelbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.cncelbtn.Symbol = 61453
        Me.cncelbtn.TabIndex = 27
        Me.cncelbtn.Text = "Cancel"
        '
        'DrakeWidth_W2
        '
        Me.DrakeWidth_W2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W2.Dock = System.Windows.Forms.DockStyle.Right
        Me.DrakeWidth_W2.Location = New System.Drawing.Point(598, 10)
        Me.DrakeWidth_W2.Name = "DrakeWidth_W2"
        Me.DrakeWidth_W2.Size = New System.Drawing.Size(25, 43)
        Me.DrakeWidth_W2.TabIndex = 22
        '
        'sendbtn
        '
        Me.sendbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.sendbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.sendbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.sendbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.sendbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.sendbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.sendbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.sendbtn.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sendbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.sendbtn.ForeDisableColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.sendbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.sendbtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.sendbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.sendbtn.Location = New System.Drawing.Point(623, 10)
        Me.sendbtn.Margin = New System.Windows.Forms.Padding(5)
        Me.sendbtn.Name = "sendbtn"
        Me.sendbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.sendbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.sendbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.sendbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.sendbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.sendbtn.Size = New System.Drawing.Size(100, 43)
        Me.sendbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.sendbtn.TabIndex = 26
        Me.sendbtn.Text = "Send"
        '
        'SMSmaker
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(737, 736)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.Panel3)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "SMSmaker"
        Me.ShowIcon = True
        Me.Text = "BT | Message Maker"
        Me.TopMost = True
        Me.Controls.SetChildIndex(Me.tobpanelsti, 0)
        Me.Controls.SetChildIndex(Me.Panel3, 0)
        Me.Controls.SetChildIndex(Me.Panel4, 0)
        Me.Controls.SetChildIndex(Me.TableLayoutPanel1, 0)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tobpanelsti.ResumeLayout(False)
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel6.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents phonetext As DrakeUI.Framework.DrakeUITextBox
    Friend WithEvents remnum As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents emptytext As Label
    Friend WithEvents addnum As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents numslist As ListBox
    Friend WithEvents msgtext As DrakeUI.Framework.DrakeUITextBox
    Friend WithEvents DrakeWidth_W2 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents Panel2 As Panel
    Friend WithEvents DrakeWidth_W3 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents Label1 As Label
    Friend WithEvents combosims As DrakeUI.Framework.DrakeUIComboBox
    Friend WithEvents sendbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents cncelbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents importbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents DrakeWidth_W4 As DrakeUI.Framework.DrakeWidth_W
End Class
