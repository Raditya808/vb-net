Public Class frmBiodata

    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles label1.Click

    End Sub

    Private Sub Label2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label2.Click

    End Sub

    Private Sub Label3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Label3.Click

    End Sub

    Private Sub frmBiodata_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Label4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs)

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_tampil.Click

        // mmebuat logic menggunakan operator or
        If txtNIM.Text = "" Or txtNama.Text = "" Or txtProgramStudi.Text = "" Then
            MessageBox.Show("semua data harus di isi")
            Exit Sub
        Else

            // menjadikan lbhasil atau button hasil ke teks dan mengkonversi ke strng 
            lblhasil.Text = "Nim                  :" + txtNIM.Text & vbCrLf &
                            "Nama               :" + txtNama.Text.ToUpper() & vbCrLf &
                            "Program Studi  :" + txtProgramStudi.Text
        End If

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Btn_bersihkan.Click
        txtNama.Text = ""
        txtNIM.Text = ""
        txtProgramStudi.Text = ""


    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_keluar.Click
            Me.Close()
    End Sub

    Private Sub nim_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNIM.TextChanged



    End Sub

    Private Sub Label4_Click_1(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lblhasil.Click

    End Sub
End Class
