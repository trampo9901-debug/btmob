<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class downloader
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(downloader))
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.downprogress = New DrakeUI.Framework.DrakeUITrackBar()
        Me.WorkerCustomapp = New System.ComponentModel.BackgroundWorker()
        Me.WorkerStoreapp = New System.ComponentModel.BackgroundWorker()
        Me.countlabel = New System.Windows.Forms.Label()
        Me.sizelabel = New System.Windows.Forms.Label()
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tobpanelsti.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'myscr
        '
        Me.myscr.Visible = False
        '
        'pinbtn
        '
        Me.pinbtn.Location = New System.Drawing.Point(497, 5)
        '
        'minibtn
        '
        Me.minibtn.Location = New System.Drawing.Point(539, 5)
        '
        'closbtn
        '
        Me.closbtn.Location = New System.Drawing.Point(581, 5)
        '
        'myico
        '
        Me.myico.Visible = False
        '
        'mytitle
        '
        Me.mytitle.Size = New System.Drawing.Size(613, 19)
        '
        'tobpanelsti
        '
        Me.tobpanelsti.Size = New System.Drawing.Size(623, 29)
        '
        'PictureBox1
        '
        Me.PictureBox1.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Right
        Me.PictureBox1.Image = Global.BTMOB.My.Resources.Resources.uploading
        Me.PictureBox1.Location = New System.Drawing.Point(536, 66)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Padding = New System.Windows.Forms.Padding(5)
        Me.PictureBox1.Size = New System.Drawing.Size(89, 62)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 41
        Me.PictureBox1.TabStop = False
        '
        'downprogress
        '
        Me.downprogress.DisableColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.downprogress.Dock = System.Windows.Forms.DockStyle.Fill
        Me.downprogress.Enabled = False
        Me.downprogress.FillColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.downprogress.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.downprogress.ForeColor = System.Drawing.Color.FromArgb(CType(CType(2, Byte), Integer), CType(CType(176, Byte), Integer), CType(CType(117, Byte), Integer))
        Me.downprogress.Location = New System.Drawing.Point(162, 66)
        Me.downprogress.Name = "downprogress"
        Me.downprogress.RectColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.downprogress.Size = New System.Drawing.Size(304, 62)
        Me.downprogress.Style = DrakeUI.Framework.UIStyle.Custom
        Me.downprogress.TabIndex = 44
        Me.downprogress.Value = 12
        '
        'WorkerCustomapp
        '
        '
        'WorkerStoreapp
        '
        '
        'countlabel
        '
        Me.countlabel.Dock = System.Windows.Forms.DockStyle.Right
        Me.countlabel.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.countlabel.Location = New System.Drawing.Point(466, 66)
        Me.countlabel.Name = "countlabel"
        Me.countlabel.Size = New System.Drawing.Size(70, 62)
        Me.countlabel.TabIndex = 45
        Me.countlabel.Text = "..."
        Me.countlabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'sizelabel
        '
        Me.sizelabel.Dock = System.Windows.Forms.DockStyle.Left
        Me.sizelabel.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.sizelabel.Location = New System.Drawing.Point(2, 66)
        Me.sizelabel.Name = "sizelabel"
        Me.sizelabel.Size = New System.Drawing.Size(160, 62)
        Me.sizelabel.TabIndex = 46
        Me.sizelabel.Text = "..."
        Me.sizelabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'downloader
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(627, 130)
        Me.Controls.Add(Me.downprogress)
        Me.Controls.Add(Me.sizelabel)
        Me.Controls.Add(Me.countlabel)
        Me.Controls.Add(Me.PictureBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(595, 128)
        Me.Name = "downloader"
        Me.ShowIcon = True
        Me.Text = "downloader"
        Me.Controls.SetChildIndex(Me.tobpanelsti, 0)
        Me.Controls.SetChildIndex(Me.PictureBox1, 0)
        Me.Controls.SetChildIndex(Me.countlabel, 0)
        Me.Controls.SetChildIndex(Me.sizelabel, 0)
        Me.Controls.SetChildIndex(Me.downprogress, 0)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tobpanelsti.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents downprogress As DrakeUI.Framework.DrakeUITrackBar
    Friend WithEvents WorkerCustomapp As System.ComponentModel.BackgroundWorker
    Friend WithEvents WorkerStoreapp As System.ComponentModel.BackgroundWorker
    Friend WithEvents countlabel As Label
    Friend WithEvents sizelabel As Label
End Class
