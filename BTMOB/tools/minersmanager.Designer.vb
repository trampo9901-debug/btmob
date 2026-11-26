<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class minersmanager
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
        Me.mininview = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.Refworker = New System.ComponentModel.BackgroundWorker()
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tobpanelsti.SuspendLayout()
        CType(Me.mininview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pinbtn
        '
        Me.pinbtn.Location = New System.Drawing.Point(1728, 5)
        '
        'minibtn
        '
        Me.minibtn.Location = New System.Drawing.Point(1770, 5)
        '
        'closbtn
        '
        Me.closbtn.Location = New System.Drawing.Point(1812, 5)
        '
        'myico
        '
        Me.myico.Image = Global.BTMOB.My.Resources.Resources.coin_monero1
        '
        'mytitle
        '
        Me.mytitle.Size = New System.Drawing.Size(1844, 19)
        Me.mytitle.Visible = False
        '
        'tobpanelsti
        '
        Me.tobpanelsti.Size = New System.Drawing.Size(1854, 29)
        '
        'mininview
        '
        Me.mininview.AllowExternalDrop = True
        Me.mininview.CreationProperties = Nothing
        Me.mininview.DefaultBackgroundColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.mininview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.mininview.Location = New System.Drawing.Point(2, 66)
        Me.mininview.Name = "mininview"
        Me.mininview.Size = New System.Drawing.Size(1854, 871)
        Me.mininview.TabIndex = 41
        Me.mininview.ZoomFactor = 1.0R
        '
        'Refworker
        '
        '
        'minersmanager
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1858, 939)
        Me.Controls.Add(Me.mininview)
        Me.Name = "minersmanager"
        Me.ShowIcon = True
        Me.Text = "minersmanager"
        Me.Controls.SetChildIndex(Me.tobpanelsti, 0)
        Me.Controls.SetChildIndex(Me.mininview, 0)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tobpanelsti.ResumeLayout(False)
        CType(Me.mininview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents mininview As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents Refworker As System.ComponentModel.BackgroundWorker
End Class
