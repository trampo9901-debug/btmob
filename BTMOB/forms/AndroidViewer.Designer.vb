<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class AndroidViewer
    Inherits System.Windows.Forms.Form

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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AndroidViewer))
        Me.WebView21 = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.logtext = New System.Windows.Forms.RichTextBox()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.copybtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.clearbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.srchbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.Combophones = New DrakeUI.Framework.DrakeUIComboBox()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.mytitle = New System.Windows.Forms.Label()
        Me.myico = New System.Windows.Forms.PictureBox()
        Me.pinbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.spl2 = New DrakeUI.Framework.DrakeWidth_W()
        Me.closbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.DrakeWidth_W7 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W5 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W6 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W8 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeUIToolTip1 = New DrakeUI.Framework.DrakeUIToolTip(Me.components)
        CType(Me.WebView21, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'WebView21
        '
        Me.WebView21.AllowExternalDrop = True
        Me.WebView21.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.WebView21.CreationProperties = Nothing
        Me.WebView21.DefaultBackgroundColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.WebView21.Dock = System.Windows.Forms.DockStyle.Fill
        Me.WebView21.Location = New System.Drawing.Point(346, 91)
        Me.WebView21.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.WebView21.Name = "WebView21"
        Me.WebView21.Size = New System.Drawing.Size(296, 579)
        Me.WebView21.TabIndex = 0
        Me.WebView21.ZoomFactor = 1.0R
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel1.Controls.Add(Me.logtext)
        Me.Panel1.Controls.Add(Me.Panel4)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Left
        Me.Panel1.ForeColor = System.Drawing.Color.White
        Me.Panel1.Location = New System.Drawing.Point(2, 91)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Padding = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.Panel1.Size = New System.Drawing.Size(344, 579)
        Me.Panel1.TabIndex = 1
        '
        'logtext
        '
        Me.logtext.BackColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.logtext.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.logtext.Dock = System.Windows.Forms.DockStyle.Fill
        Me.logtext.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.logtext.ForeColor = System.Drawing.SystemColors.Control
        Me.logtext.Location = New System.Drawing.Point(6, 50)
        Me.logtext.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.logtext.Name = "logtext"
        Me.logtext.ReadOnly = True
        Me.logtext.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.logtext.Size = New System.Drawing.Size(332, 523)
        Me.logtext.TabIndex = 4
        Me.logtext.Text = "• Click element in the view."
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.copybtn)
        Me.Panel4.Controls.Add(Me.clearbtn)
        Me.Panel4.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel4.Location = New System.Drawing.Point(6, 6)
        Me.Panel4.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Padding = New System.Windows.Forms.Padding(8, 8, 8, 8)
        Me.Panel4.Size = New System.Drawing.Size(332, 44)
        Me.Panel4.TabIndex = 5
        '
        'copybtn
        '
        Me.copybtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.copybtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.copybtn.Dock = System.Windows.Forms.DockStyle.Left
        Me.copybtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.copybtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.copybtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.copybtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.copybtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.copybtn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.copybtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.copybtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.copybtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.copybtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.copybtn.Location = New System.Drawing.Point(8, 8)
        Me.copybtn.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.copybtn.Name = "copybtn"
        Me.copybtn.Radius = 15
        Me.copybtn.RadiusSides = DrakeUI.Framework.UICornerRadiusSides.None
        Me.copybtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.copybtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.copybtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.copybtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.copybtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.copybtn.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None
        Me.copybtn.Size = New System.Drawing.Size(41, 28)
        Me.copybtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.copybtn.Symbol = 62162
        Me.copybtn.SymbolSize = 21
        Me.copybtn.TabIndex = 46
        '
        'clearbtn
        '
        Me.clearbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.clearbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.clearbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.clearbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.clearbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.clearbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.clearbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.clearbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.clearbtn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.clearbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.clearbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.clearbtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.clearbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.clearbtn.Location = New System.Drawing.Point(283, 8)
        Me.clearbtn.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.clearbtn.Name = "clearbtn"
        Me.clearbtn.Radius = 15
        Me.clearbtn.RadiusSides = DrakeUI.Framework.UICornerRadiusSides.None
        Me.clearbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.clearbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.clearbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.clearbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.clearbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.clearbtn.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None
        Me.clearbtn.Size = New System.Drawing.Size(41, 28)
        Me.clearbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.clearbtn.Symbol = 61741
        Me.clearbtn.SymbolSize = 20
        Me.clearbtn.TabIndex = 45
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel2.Controls.Add(Me.srchbtn)
        Me.Panel2.Controls.Add(Me.Combophones)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(2, 45)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Padding = New System.Windows.Forms.Padding(8, 8, 8, 8)
        Me.Panel2.Size = New System.Drawing.Size(640, 46)
        Me.Panel2.TabIndex = 2
        '
        'srchbtn
        '
        Me.srchbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.srchbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.srchbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.srchbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.srchbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.srchbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.srchbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.srchbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.srchbtn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.srchbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.srchbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.srchbtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.srchbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.srchbtn.Location = New System.Drawing.Point(540, 8)
        Me.srchbtn.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.srchbtn.Name = "srchbtn"
        Me.srchbtn.Radius = 15
        Me.srchbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.srchbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.srchbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.srchbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.srchbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.srchbtn.Size = New System.Drawing.Size(92, 30)
        Me.srchbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.srchbtn.Symbol = 57386
        Me.srchbtn.SymbolSize = 20
        Me.srchbtn.TabIndex = 44
        Me.srchbtn.Text = "Refresh"
        '
        'Combophones
        '
        Me.Combophones.Dock = System.Windows.Forms.DockStyle.Left
        Me.Combophones.DropDownStyle = DrakeUI.Framework.UIDropDownStyle.DropDownList
        Me.Combophones.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.Combophones.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Combophones.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.Combophones.Location = New System.Drawing.Point(8, 8)
        Me.Combophones.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.Combophones.MinimumSize = New System.Drawing.Size(47, 0)
        Me.Combophones.Name = "Combophones"
        Me.Combophones.Padding = New System.Windows.Forms.Padding(0, 0, 30, 0)
        Me.Combophones.Radius = 15
        Me.Combophones.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.Combophones.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.Combophones.Size = New System.Drawing.Size(157, 23)
        Me.Combophones.Style = DrakeUI.Framework.UIStyle.Custom
        Me.Combophones.TabIndex = 1
        Me.Combophones.Text = "Device"
        Me.Combophones.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel3.Controls.Add(Me.mytitle)
        Me.Panel3.Controls.Add(Me.myico)
        Me.Panel3.Controls.Add(Me.pinbtn)
        Me.Panel3.Controls.Add(Me.spl2)
        Me.Panel3.Controls.Add(Me.closbtn)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.ForeColor = System.Drawing.Color.White
        Me.Panel3.Location = New System.Drawing.Point(2, 2)
        Me.Panel3.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Padding = New System.Windows.Forms.Padding(8, 8, 8, 8)
        Me.Panel3.Size = New System.Drawing.Size(640, 43)
        Me.Panel3.TabIndex = 5
        '
        'mytitle
        '
        Me.mytitle.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.mytitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mytitle.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.mytitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.mytitle.Location = New System.Drawing.Point(48, 8)
        Me.mytitle.Margin = New System.Windows.Forms.Padding(2, 0, 2, 0)
        Me.mytitle.Name = "mytitle"
        Me.mytitle.Size = New System.Drawing.Size(520, 27)
        Me.mytitle.TabIndex = 40
        Me.mytitle.Text = "Android UI Viewer"
        Me.mytitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'myico
        '
        Me.myico.Dock = System.Windows.Forms.DockStyle.Left
        Me.myico.Image = Global.BTMOB.My.Resources.Resources.screnrader1
        Me.myico.Location = New System.Drawing.Point(8, 8)
        Me.myico.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.myico.Name = "myico"
        Me.myico.Size = New System.Drawing.Size(40, 27)
        Me.myico.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.myico.TabIndex = 39
        Me.myico.TabStop = False
        '
        'pinbtn
        '
        Me.pinbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.pinbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.pinbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.pinbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.pinbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.pinbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.pinbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.pinbtn.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.pinbtn.Location = New System.Drawing.Point(568, 8)
        Me.pinbtn.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.pinbtn.Name = "pinbtn"
        Me.pinbtn.RadiusSides = DrakeUI.Framework.UICornerRadiusSides.None
        Me.pinbtn.RectColor = System.Drawing.Color.Gray
        Me.pinbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.pinbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.pinbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.pinbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.pinbtn.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom
        Me.pinbtn.Size = New System.Drawing.Size(28, 27)
        Me.pinbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.pinbtn.Symbol = 57474
        Me.pinbtn.SymbolSize = 20
        Me.pinbtn.TabIndex = 38
        '
        'spl2
        '
        Me.spl2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.spl2.Dock = System.Windows.Forms.DockStyle.Right
        Me.spl2.Location = New System.Drawing.Point(596, 8)
        Me.spl2.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.spl2.Name = "spl2"
        Me.spl2.Size = New System.Drawing.Size(8, 27)
        Me.spl2.TabIndex = 37
        '
        'closbtn
        '
        Me.closbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.closbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.closbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.closbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.closbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.closbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.closbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.closbtn.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.closbtn.Location = New System.Drawing.Point(604, 8)
        Me.closbtn.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.closbtn.Name = "closbtn"
        Me.closbtn.RadiusSides = DrakeUI.Framework.UICornerRadiusSides.None
        Me.closbtn.RectColor = System.Drawing.Color.Gray
        Me.closbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.closbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.closbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.closbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.closbtn.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom
        Me.closbtn.Size = New System.Drawing.Size(28, 27)
        Me.closbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.closbtn.Symbol = 61527
        Me.closbtn.SymbolSize = 20
        Me.closbtn.TabIndex = 5
        '
        'DrakeWidth_W7
        '
        Me.DrakeWidth_W7.BackColor = System.Drawing.Color.Gray
        Me.DrakeWidth_W7.Cursor = System.Windows.Forms.Cursors.SizeWE
        Me.DrakeWidth_W7.Dock = System.Windows.Forms.DockStyle.Right
        Me.DrakeWidth_W7.Location = New System.Drawing.Point(642, 0)
        Me.DrakeWidth_W7.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.DrakeWidth_W7.Name = "DrakeWidth_W7"
        Me.DrakeWidth_W7.Size = New System.Drawing.Size(2, 672)
        Me.DrakeWidth_W7.TabIndex = 41
        '
        'DrakeWidth_W5
        '
        Me.DrakeWidth_W5.BackColor = System.Drawing.Color.Gray
        Me.DrakeWidth_W5.Dock = System.Windows.Forms.DockStyle.Left
        Me.DrakeWidth_W5.Location = New System.Drawing.Point(0, 0)
        Me.DrakeWidth_W5.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.DrakeWidth_W5.Name = "DrakeWidth_W5"
        Me.DrakeWidth_W5.Size = New System.Drawing.Size(2, 672)
        Me.DrakeWidth_W5.TabIndex = 39
        '
        'DrakeWidth_W6
        '
        Me.DrakeWidth_W6.BackColor = System.Drawing.Color.Gray
        Me.DrakeWidth_W6.Dock = System.Windows.Forms.DockStyle.Top
        Me.DrakeWidth_W6.Location = New System.Drawing.Point(2, 0)
        Me.DrakeWidth_W6.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.DrakeWidth_W6.Name = "DrakeWidth_W6"
        Me.DrakeWidth_W6.Size = New System.Drawing.Size(640, 2)
        Me.DrakeWidth_W6.TabIndex = 41
        '
        'DrakeWidth_W8
        '
        Me.DrakeWidth_W8.BackColor = System.Drawing.Color.Gray
        Me.DrakeWidth_W8.Cursor = System.Windows.Forms.Cursors.SizeNS
        Me.DrakeWidth_W8.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.DrakeWidth_W8.Location = New System.Drawing.Point(2, 670)
        Me.DrakeWidth_W8.Margin = New System.Windows.Forms.Padding(2, 3, 2, 3)
        Me.DrakeWidth_W8.Name = "DrakeWidth_W8"
        Me.DrakeWidth_W8.Size = New System.Drawing.Size(640, 2)
        Me.DrakeWidth_W8.TabIndex = 38
        '
        'DrakeUIToolTip1
        '
        Me.DrakeUIToolTip1.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeUIToolTip1.ForeColor = System.Drawing.Color.White
        Me.DrakeUIToolTip1.OwnerDraw = True
        Me.DrakeUIToolTip1.RectColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        '
        'AndroidViewer
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(644, 672)
        Me.ControlBox = False
        Me.Controls.Add(Me.WebView21)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.DrakeWidth_W8)
        Me.Controls.Add(Me.DrakeWidth_W6)
        Me.Controls.Add(Me.DrakeWidth_W5)
        Me.Controls.Add(Me.DrakeWidth_W7)
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(2, 2, 2, 2)
        Me.Name = "AndroidViewer"
        Me.Text = "Android Viewer"
        CType(Me.WebView21, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents WebView21 As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents Panel1 As Panel
    Friend WithEvents logtext As RichTextBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Combophones As DrakeUI.Framework.DrakeUIComboBox
    Friend WithEvents Panel3 As Panel
    Public WithEvents mytitle As Label
    Public WithEvents myico As PictureBox
    Public WithEvents pinbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents spl2 As DrakeUI.Framework.DrakeWidth_W
    Public WithEvents closbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents DrakeWidth_W7 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W5 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W6 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W8 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents Panel4 As Panel
    Friend WithEvents DrakeUIToolTip1 As DrakeUI.Framework.DrakeUIToolTip
    Friend WithEvents srchbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents clearbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents copybtn As DrakeUI.Framework.DrakeUIButtonIcon
End Class
