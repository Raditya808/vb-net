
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
    'JANGAN DI UTAK ATIK KONTOL'
    Private Sub underline_chckbox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles underline_chckbox.CheckedChanged
        Dim gaya As FontStyle = FontStyle.Regular

        If underline_chckbox.Checked Then gaya = gaya Or FontStyle.Underline

        lbl_form.Font = New Font("Microsoft Sans Serif,", 8, gaya)
    End Sub


    Private Sub Rgular_btn_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Rgular_btn.CheckedChanged, bold_btn.CheckedChanged, bold_italic_btn.CheckedChanged




        'bagian strikeout dan underline'
        Dim gaya As FontStyle = FontStyle.Regular
        If str_checkbox.Checked Then
            gaya = gaya Or FontStyle.Strikeout
        ElseIf underline_chckbox.Checked Then
            gaya = gaya Or FontStyle.Underline
        End If


        If italic_btn.Checked Then
            gaya = gaya Or FontStyle.Italic
        End If

        If bold_btn.Checked Then
            gaya = gaya Or FontStyle.Bold
        End If

        If bold_italic_btn.Checked Then
            gaya = gaya Or FontStyle.Italic And FontStyle.Bold
        End If
        lbl_form.Font = New Font("Microsoft Sans Serif", 8, gaya)
    End Sub


End Class
