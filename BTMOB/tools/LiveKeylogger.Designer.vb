<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LiveKeylogger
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
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.logview = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.statetimer = New System.Windows.Forms.Timer(Me.components)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tobpanelsti.SuspendLayout()
        Me.Panel3.SuspendLayout()
        CType(Me.logview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pinbtn
        '
        Me.pinbtn.Location = New System.Drawing.Point(645, 5)
        '
        'minibtn
        '
        Me.minibtn.Location = New System.Drawing.Point(687, 5)
        '
        'closbtn
        '
        Me.closbtn.Location = New System.Drawing.Point(729, 5)
        '
        'mytitle
        '
        Me.mytitle.Size = New System.Drawing.Size(761, 19)
        '
        'tobpanelsti
        '
        Me.tobpanelsti.Size = New System.Drawing.Size(771, 29)
        '
        'Panel3
        '
        Me.Panel3.BackColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.Panel3.Controls.Add(Me.logview)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel3.Location = New System.Drawing.Point(2, 64)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Padding = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Panel3.Size = New System.Drawing.Size(771, 773)
        Me.Panel3.TabIndex = 41
        '
        'logview
        '
        Me.logview.AllowExternalDrop = True
        Me.logview.CreationProperties = Nothing
        Me.logview.DefaultBackgroundColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.logview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.logview.Location = New System.Drawing.Point(4, 5)
        Me.logview.Name = "logview"
        Me.logview.Size = New System.Drawing.Size(763, 763)
        Me.logview.TabIndex = 0
        Me.logview.ZoomFactor = 1.0R
        '
        'statetimer
        '
        '
        'LiveKeylogger
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(775, 839)
        Me.Controls.Add(Me.Panel3)
        Me.Name = "LiveKeylogger"
        Me.Text = "BT | Keylogger"
        Me.Controls.SetChildIndex(Me.tobpanelsti, 0)
        Me.Controls.SetChildIndex(Me.Panel3, 0)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tobpanelsti.ResumeLayout(False)
        Me.Panel3.ResumeLayout(False)
        CType(Me.logview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel3 As Panel
    Friend WithEvents statetimer As Timer
    Friend WithEvents logview As Microsoft.Web.WebView2.WinForms.WebView2
End Class
