Public Class Form1

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles kurang_btn.Click

    End Sub

    Private Sub tambah_btn_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles tambah_btn.Click
        If angka1.Text = "" Or angka2.Text = "" Then
            MessageBox.Show("Silahkan isi")
            Exit Sub
        Else
            Dim hasil_angka As Double = 0
            Dim hasil_op_tmbah As Double = angka1 + angka2
            MessageBox.Show(hasil_op_tmbah)
            Exit Sub

        End If
    End Sub

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label1.Click

    End Sub


    Private Sub angka1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles angka1.TextChanged

    End Sub

    Private Sub angka2_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles angka2.TextChanged

    End Sub

 
End Class
