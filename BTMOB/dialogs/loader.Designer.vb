<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class loader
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(loader))
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.infopanel = New System.Windows.Forms.Panel()
        Me.mywebview = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.loadpanel = New System.Windows.Forms.Panel()
        Me.loadwbv = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.loadingtime = New System.Windows.Forms.Timer(Me.components)
        Me.DrakeWidth_W3 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W4 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W5 = New DrakeUI.Framework.DrakeWidth_W()
        Me.DrakeWidth_W6 = New DrakeUI.Framework.DrakeWidth_W()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.closbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.Panel3.SuspendLayout()
        Me.infopanel.SuspendLayout()
        CType(Me.mywebview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.loadpanel.SuspendLayout()
        CType(Me.loadwbv, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.infopanel)
        Me.Panel3.Controls.Add(Me.loadpanel)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(2, 25)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(602, 676)
        Me.Panel3.TabIndex = 5
        '
        'infopanel
        '
        Me.infopanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.infopanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.infopanel.Controls.Add(Me.mywebview)
        Me.infopanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.infopanel.Enabled = False
        Me.infopanel.Location = New System.Drawing.Point(0, 0)
        Me.infopanel.Name = "infopanel"
        Me.infopanel.Size = New System.Drawing.Size(602, 676)
        Me.infopanel.TabIndex = 4
        '
        'mywebview
        '
        Me.mywebview.AllowExternalDrop = True
        Me.mywebview.CreationProperties = Nothing
        Me.mywebview.DefaultBackgroundColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.mywebview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mywebview.Location = New System.Drawing.Point(0, 0)
        Me.mywebview.Name = "mywebview"
        Me.mywebview.Size = New System.Drawing.Size(602, 676)
        Me.mywebview.TabIndex = 26
        Me.mywebview.ZoomFactor = 1.0R
        '
        'loadpanel
        '
        Me.loadpanel.Controls.Add(Me.loadwbv)
        Me.loadpanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.loadpanel.Location = New System.Drawing.Point(0, 0)
        Me.loadpanel.Name = "loadpanel"
        Me.loadpanel.Size = New System.Drawing.Size(602, 676)
        Me.loadpanel.TabIndex = 29
        '
        'loadwbv
        '
        Me.loadwbv.AllowExternalDrop = True
        Me.loadwbv.CreationProperties = Nothing
        Me.loadwbv.DefaultBackgroundColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.loadwbv.Dock = System.Windows.Forms.DockStyle.Fill
        Me.loadwbv.Location = New System.Drawing.Point(0, 0)
        Me.loadwbv.Name = "loadwbv"
        Me.loadwbv.Size = New System.Drawing.Size(602, 676)
        Me.loadwbv.TabIndex = 28
        Me.loadwbv.ZoomFactor = 1.0R
        '
        'loadingtime
        '
        Me.loadingtime.Interval = 1
        '
        'DrakeWidth_W3
        '
        Me.DrakeWidth_W3.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W3.Dock = System.Windows.Forms.DockStyle.Top
        Me.DrakeWidth_W3.ForeColor = System.Drawing.Color.Silver
        Me.DrakeWidth_W3.Location = New System.Drawing.Point(2, 0)
        Me.DrakeWidth_W3.Name = "DrakeWidth_W3"
        Me.DrakeWidth_W3.Size = New System.Drawing.Size(604, 2)
        Me.DrakeWidth_W3.TabIndex = 23
        '
        'DrakeWidth_W4
        '
        Me.DrakeWidth_W4.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W4.Dock = System.Windows.Forms.DockStyle.Left
        Me.DrakeWidth_W4.Location = New System.Drawing.Point(0, 0)
        Me.DrakeWidth_W4.Name = "DrakeWidth_W4"
        Me.DrakeWidth_W4.Size = New System.Drawing.Size(2, 701)
        Me.DrakeWidth_W4.TabIndex = 24
        '
        'DrakeWidth_W5
        '
        Me.DrakeWidth_W5.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W5.Dock = System.Windows.Forms.DockStyle.Right
        Me.DrakeWidth_W5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W5.Location = New System.Drawing.Point(604, 2)
        Me.DrakeWidth_W5.Name = "DrakeWidth_W5"
        Me.DrakeWidth_W5.Size = New System.Drawing.Size(2, 699)
        Me.DrakeWidth_W5.TabIndex = 25
        '
        'DrakeWidth_W6
        '
        Me.DrakeWidth_W6.BackColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.DrakeWidth_W6.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.DrakeWidth_W6.Location = New System.Drawing.Point(0, 701)
        Me.DrakeWidth_W6.Name = "DrakeWidth_W6"
        Me.DrakeWidth_W6.Size = New System.Drawing.Size(606, 2)
        Me.DrakeWidth_W6.TabIndex = 25
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.closbtn)
        Me.Panel1.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel1.Location = New System.Drawing.Point(2, 2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(602, 23)
        Me.Panel1.TabIndex = 27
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
        Me.closbtn.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.closbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.closbtn.ForeDisableColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.closbtn.ForeHoverColor = System.Drawing.Color.Red
        Me.closbtn.Location = New System.Drawing.Point(565, 0)
        Me.closbtn.Margin = New System.Windows.Forms.Padding(3, 4, 3, 4)
        Me.closbtn.Name = "closbtn"
        Me.closbtn.Radius = 15
        Me.closbtn.RadiusSides = DrakeUI.Framework.UICornerRadiusSides.None
        Me.closbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.closbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.closbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.closbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.closbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.closbtn.RectSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.None
        Me.closbtn.Size = New System.Drawing.Size(37, 23)
        Me.closbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.closbtn.Symbol = 61453
        Me.closbtn.SymbolSize = 19
        Me.closbtn.TabIndex = 5
        '
        'loader
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(606, 703)
        Me.ControlBox = False
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.DrakeWidth_W5)
        Me.Controls.Add(Me.DrakeWidth_W3)
        Me.Controls.Add(Me.DrakeWidth_W4)
        Me.Controls.Add(Me.DrakeWidth_W6)
        Me.DoubleBuffered = True
        Me.ForeColor = System.Drawing.Color.White
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "loader"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "BT-Login"
        Me.Panel3.ResumeLayout(False)
        Me.infopanel.ResumeLayout(False)
        CType(Me.mywebview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.loadpanel.ResumeLayout(False)
        CType(Me.loadwbv, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel3 As Panel
    Friend WithEvents loadingtime As Timer
    Friend WithEvents infopanel As Panel
    Friend WithEvents DrakeWidth_W3 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W4 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W5 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents DrakeWidth_W6 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents mywebview As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents loadwbv As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents loadpanel As Panel
    Friend WithEvents Panel1 As Panel
    Public WithEvents closbtn As DrakeUI.Framework.DrakeUIButtonIcon
End Class
