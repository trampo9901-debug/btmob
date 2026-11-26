<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class btNotes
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(btNotes))
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.notecount = New System.Windows.Forms.Label()
        Me.removebtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.DrakeWidth_W2 = New DrakeUI.Framework.DrakeWidth_W()
        Me.sndbtn = New DrakeUI.Framework.DrakeUIButtonIcon()
        Me.loadworker = New System.ComponentModel.BackgroundWorker()
        Me.viewpanel = New System.Windows.Forms.Panel()
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tobpanelsti.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.SuspendLayout()
        '
        'myscr
        '
        Me.myscr.Visible = False
        '
        'pinbtn
        '
        Me.pinbtn.Location = New System.Drawing.Point(581, 5)
        '
        'minibtn
        '
        Me.minibtn.Location = New System.Drawing.Point(623, 5)
        '
        'closbtn
        '
        Me.closbtn.Location = New System.Drawing.Point(665, 5)
        '
        'mytitle
        '
        Me.mytitle.Size = New System.Drawing.Size(697, 19)
        Me.mytitle.Visible = False
        '
        'tobpanelsti
        '
        Me.tobpanelsti.Size = New System.Drawing.Size(707, 29)
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel5.Controls.Add(Me.notecount)
        Me.Panel5.Controls.Add(Me.removebtn)
        Me.Panel5.Controls.Add(Me.DrakeWidth_W2)
        Me.Panel5.Controls.Add(Me.sndbtn)
        Me.Panel5.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.Panel5.Location = New System.Drawing.Point(2, 386)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Padding = New System.Windows.Forms.Padding(10)
        Me.Panel5.Size = New System.Drawing.Size(707, 62)
        Me.Panel5.TabIndex = 40
        '
        'notecount
        '
        Me.notecount.Dock = System.Windows.Forms.DockStyle.Fill
        Me.notecount.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.notecount.Location = New System.Drawing.Point(10, 10)
        Me.notecount.Name = "notecount"
        Me.notecount.Size = New System.Drawing.Size(418, 42)
        Me.notecount.TabIndex = 0
        Me.notecount.Text = "..."
        '
        'removebtn
        '
        Me.removebtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.removebtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.removebtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.removebtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.removebtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.removebtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.removebtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.removebtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.removebtn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.removebtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.removebtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.removebtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.removebtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.removebtn.Location = New System.Drawing.Point(428, 10)
        Me.removebtn.Name = "removebtn"
        Me.removebtn.Radius = 15
        Me.removebtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.removebtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.removebtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.removebtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.removebtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.removebtn.Size = New System.Drawing.Size(122, 42)
        Me.removebtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.removebtn.Symbol = 61453
        Me.removebtn.SymbolSize = 20
        Me.removebtn.TabIndex = 43
        Me.removebtn.Text = "Remove"
        '
        'DrakeWidth_W2
        '
        Me.DrakeWidth_W2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.DrakeWidth_W2.Dock = System.Windows.Forms.DockStyle.Right
        Me.DrakeWidth_W2.Location = New System.Drawing.Point(550, 10)
        Me.DrakeWidth_W2.Name = "DrakeWidth_W2"
        Me.DrakeWidth_W2.Size = New System.Drawing.Size(25, 42)
        Me.DrakeWidth_W2.TabIndex = 22
        '
        'sndbtn
        '
        Me.sndbtn.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.sndbtn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.sndbtn.Dock = System.Windows.Forms.DockStyle.Right
        Me.sndbtn.FillColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.sndbtn.FillDisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.sndbtn.FillHoverColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.sndbtn.FillPressColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.sndbtn.FillSelectedColor = System.Drawing.Color.FromArgb(CType(CType(14, Byte), Integer), CType(CType(22, Byte), Integer), CType(CType(33, Byte), Integer))
        Me.sndbtn.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.sndbtn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.sndbtn.ForeHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.sndbtn.ForePressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.sndbtn.ForeSelectedColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.sndbtn.Location = New System.Drawing.Point(575, 10)
        Me.sndbtn.Name = "sndbtn"
        Me.sndbtn.Radius = 15
        Me.sndbtn.RectColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.sndbtn.RectDisableColor = System.Drawing.Color.FromArgb(CType(CType(227, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(253, Byte), Integer))
        Me.sndbtn.RectHoverColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.sndbtn.RectPressColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.sndbtn.RectSelectedColor = System.Drawing.Color.FromArgb(CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.sndbtn.Size = New System.Drawing.Size(122, 42)
        Me.sndbtn.Style = DrakeUI.Framework.UIStyle.Custom
        Me.sndbtn.Symbol = 61543
        Me.sndbtn.SymbolSize = 20
        Me.sndbtn.TabIndex = 42
        Me.sndbtn.Text = "Add"
        '
        'loadworker
        '
        '
        'viewpanel
        '
        Me.viewpanel.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.viewpanel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.viewpanel.Location = New System.Drawing.Point(2, 66)
        Me.viewpanel.Name = "viewpanel"
        Me.viewpanel.Padding = New System.Windows.Forms.Padding(9, 10, 9, 10)
        Me.viewpanel.Size = New System.Drawing.Size(707, 320)
        Me.viewpanel.TabIndex = 41
        '
        'btNotes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(711, 450)
        Me.Controls.Add(Me.viewpanel)
        Me.Controls.Add(Me.Panel5)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "btNotes"
        Me.ShowIcon = True
        Me.Text = "btNotes"
        Me.Controls.SetChildIndex(Me.tobpanelsti, 0)
        Me.Controls.SetChildIndex(Me.Panel5, 0)
        Me.Controls.SetChildIndex(Me.viewpanel, 0)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tobpanelsti.ResumeLayout(False)
        Me.Panel5.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel5 As Panel
    Friend WithEvents notecount As Label
    Friend WithEvents DrakeWidth_W2 As DrakeUI.Framework.DrakeWidth_W
    Friend WithEvents loadworker As System.ComponentModel.BackgroundWorker
    Friend WithEvents viewpanel As Panel
    Friend WithEvents sndbtn As DrakeUI.Framework.DrakeUIButtonIcon
    Friend WithEvents removebtn As DrakeUI.Framework.DrakeUIButtonIcon
End Class
