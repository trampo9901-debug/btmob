Public Class remotetool
    Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Private Sub startbtn_Click(sender As Object, e As EventArgs) Handles startbtn.Click
        If isEmpty(Htext.Text) Or isEmpty(Utext.Text) Or isEmpty(passtext.Text) Or isEmpty(porttext.Text) Then
            BTAlerter.infos(enter_eml_pass)
            Return
        End If
        Me.DialogResult = DialogResult.OK
        Me.Close()
    End Sub

    Private Sub DrakeUIButtonIcon1_Click(sender As Object, e As EventArgs) Handles DrakeUIButtonIcon1.Click
        Me.DialogResult = DialogResult.No
        Me.Close()
    End Sub
End Class