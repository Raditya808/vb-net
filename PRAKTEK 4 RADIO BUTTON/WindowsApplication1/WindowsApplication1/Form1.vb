
Public Class Form1

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lbl_form.Click

    End Sub

    'bagian strikeout button'
    Private Sub str_checkbox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles str_checkbox.CheckedChanged
        Dim gaya As FontStyle = FontStyle.Regular

        If str_checkbox.Checked Then gaya = gaya Or FontStyle.Strikeout


        lbl_form.Font = New Font("Microsoft Sans Serif,", 8, gaya)

    End Sub

    'bagian underline button'
    Private Sub underline_chckbox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles underline_chckbox.CheckedChanged
        Dim gaya As FontStyle = FontStyle.Regular

        If underline_chckbox.Checked Then gaya = gaya Or FontStyle.Underline

        lbl_form.Font = New Font("Microsoft Sans Serif,", 8, gaya)
    End Sub


    Private Sub Rgular_btn_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Rgular_btn.CheckedChanged

        'bagian regular'
        Dim gaya As FontStyle = FontStyle.Regular
        If str_checkbox.Checked Or Rgular_btn.Checked Then
            gaya = FontStyle.Regular
        ElseIf str_checkbox.Checked Or Rgular_btn.Checked Then
            gaya = FontStyle.Regular
        ElseIf underline_chckbox.Checked  Then Then Or italic_btn.Checked Then
            gaya = FontStyle.Bold
        End If

        lbl_form.Font = New Font("Microsoft Sans Serif", 8, gaya)
    End Sub
End Class
