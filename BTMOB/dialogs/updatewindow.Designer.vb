<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class updatewindow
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(updatewindow))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.downprogress = New DrakeUI.Framework.DrakeUITrackBar()
        Me.sizelabel = New System.Windows.Forms.Label()
        Me.countlabel = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.loglabel = New System.Windows.Forms.RichTextBox()
        Me.updateworker = New System.ComponentModel.BackgroundWorker()
        Me.Panel3 = New System.Windows.Forms.Panel()
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tobpanelsti.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'myscr
        '
        Me.myscr.Location = New System.Drawing.Point(63, 5)
        '
        'pinbtn
        '
        Me.pinbtn.Location = New System.Drawing.Point(563, 5)
        '
        'minibtn
        '
        Me.minibtn.Location = New System.Drawing.Point(605, 5)
        '
        'closbtn
        '
        Me.closbtn.Location = New System.Drawing.Point(647, 5)
        '
        'myico
        '
        Me.myico.Image = CType(resources.GetObject("myico.Image"), System.Drawing.Image)
        Me.myico.Size = New System.Drawing.Size(48, 25)
        '
        'mytitle
        '
        Me.mytitle.Size = New System.Drawing.Size(679, 19)
        Me.mytitle.Text = "BTMOB RAT Updating..."
        Me.mytitle.Visible = False
        '
        'tobpanelsti
        '
        Me.tobpanelsti.Size = New System.Drawing.Size(689, 29)
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel2.Controls.Add(Me.downprogress)
        Me.Panel2.Controls.Add(Me.sizelabel)
        Me.Panel2.Controls.Add(Me.countlabel)
        Me.Panel2.Controls.Add(Me.PictureBox1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(2, 66)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel2.Size = New System.Drawing.Size(689, 77)
        Me.Panel2.TabIndex = 40
        '
        'downprogress
        '
        Me.downprogress.DisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.downprogress.Dock = System.Windows.Forms.DockStyle.Fill
        Me.downprogress.Enabled = False
        Me.downprogress.FillColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.downprogress.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.downprogress.ForeColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.downprogress.Location = New System.Drawing.Point(173, 5)
        Me.downprogress.Name = "downprogress"
        Me.downprogress.RectColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.downprogress.Size = New System.Drawing.Size(380, 67)
        Me.downprogress.Style = DrakeUI.Framework.UIStyle.Custom
        Me.downprogress.TabIndex = 47
        '
        'sizelabel
        '
        Me.sizelabel.Dock = System.Windows.Forms.DockStyle.Left
        Me.sizelabel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sizelabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.sizelabel.Location = New System.Drawing.Point(4, 5)
        Me.sizelabel.Name = "sizelabel"
        Me.sizelabel.Size = New System.Drawing.Size(169, 67)
        Me.sizelabel.TabIndex = 49
        Me.sizelabel.Text = "..."
        Me.sizelabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'countlabel
        '
        Me.countlabel.Dock = System.Windows.Forms.DockStyle.Right
        Me.countlabel.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.countlabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(145, Byte), Integer), CType(CType(163, Byte), Integer), CType(CType(182, Byte), Integer))
        Me.countlabel.Location = New System.Drawing.Point(553, 5)
        Me.countlabel.Name = "countlabel"
        Me.countlabel.Size = New System.Drawing.Size(70, 67)
        Me.countlabel.TabIndex = 48
        Me.countlabel.Text = "..."
        Me.countlabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Right
        Me.PictureBox1.Image = Global.BTMOB.My.Resources.Resources.logoup
        Me.PictureBox1.Location = New System.Drawing.Point(623, 5)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(62, 67)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 46
        Me.PictureBox1.TabStop = False
        '
        'loglabel
        '
        Me.loglabel.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.loglabel.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.loglabel.Dock = System.Windows.Forms.DockStyle.Fill
        Me.loglabel.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.loglabel.ForeColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.loglabel.Location = New System.Drawing.Point(8, 8)
        Me.loglabel.Name = "loglabel"
        Me.loglabel.ReadOnly = True
        Me.loglabel.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical
        Me.loglabel.Size = New System.Drawing.Size(673, 272)
        Me.loglabel.TabIndex = 41
        Me.loglabel.Text = ""
        '
        'updateworker
        '
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel3.Controls.Add(Me.loglabel)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(2, 143)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Padding = New System.Windows.Forms.Padding(8)
        Me.Panel3.Size = New System.Drawing.Size(689, 288)
        Me.Panel3.TabIndex = 42
        '
        'updatewindow
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(693, 433)
        Me.Controls.Add(Me.Panel3)
        Me.Controls.Add(Me.Panel2)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "updatewindow"
        Me.ShowIcon = True
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "BTMOB UPDATE"
        Me.TopMost = True
        Me.Controls.SetChildIndex(Me.tobpanelsti, 0)
        Me.Controls.SetChildIndex(Me.Panel2, 0)
        Me.Controls.SetChildIndex(Me.Panel3, 0)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tobpanelsti.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel3.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Panel2 As Panel
    Friend WithEvents downprogress As DrakeUI.Framework.DrakeUITrackBar
    Friend WithEvents countlabel As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents loglabel As RichTextBox
    Friend WithEvents updateworker As System.ComponentModel.BackgroundWorker
    Friend WithEvents sizelabel As Label
    Friend WithEvents Panel3 As Panel
End Class
