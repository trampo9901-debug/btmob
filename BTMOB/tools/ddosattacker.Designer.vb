<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ddosattacker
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
        Me.ddosview = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.Refworker = New System.ComponentModel.BackgroundWorker()
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tobpanelsti.SuspendLayout()
        CType(Me.ddosview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'myscr
        '
        Me.myscr.Visible = False
        '
        'pinbtn
        '
        Me.pinbtn.Location = New System.Drawing.Point(1444, 5)
        '
        'minibtn
        '
        Me.minibtn.Location = New System.Drawing.Point(1486, 5)
        '
        'closbtn
        '
        Me.closbtn.Location = New System.Drawing.Point(1528, 5)
        '
        'myico
        '
        Me.myico.Visible = False
        '
        'mytitle
        '
        Me.mytitle.Size = New System.Drawing.Size(1560, 17)
        '
        'tobpanelsti
        '
        Me.tobpanelsti.Size = New System.Drawing.Size(1570, 27)
        Me.tobpanelsti.Visible = False
        '
        'ddosview
        '
        Me.ddosview.AllowExternalDrop = True
        Me.ddosview.CreationProperties = Nothing
        Me.ddosview.DefaultBackgroundColor = System.Drawing.Color.FromArgb(CType(CType(6, Byte), Integer), CType(CType(10, Byte), Integer), CType(CType(15, Byte), Integer))
        Me.ddosview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.ddosview.Location = New System.Drawing.Point(2, 64)
        Me.ddosview.Name = "ddosview"
        Me.ddosview.Size = New System.Drawing.Size(1570, 873)
        Me.ddosview.TabIndex = 40
        Me.ddosview.ZoomFactor = 1.0R
        '
        'Refworker
        '
        '
        'ddosattacker
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1574, 939)
        Me.Controls.Add(Me.ddosview)
        Me.Name = "ddosattacker"
        Me.ShowIcon = True
        Me.Text = "ddosattacker"
        Me.Controls.SetChildIndex(Me.tobpanelsti, 0)
        Me.Controls.SetChildIndex(Me.ddosview, 0)
        CType(Me.myscr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.myico, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tobpanelsti.ResumeLayout(False)
        CType(Me.ddosview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents ddosview As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents Refworker As System.ComponentModel.BackgroundWorker
End Class
