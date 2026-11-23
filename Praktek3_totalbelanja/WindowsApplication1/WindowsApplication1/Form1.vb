Public Class Form1
    ' Variabel level form untuk mencatat jumlah eksekusi
    Private jumlahHitung As Decimal = 0

    ' Event handler untuk tombol hitung total belanja
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btn_hasil.Click
        Dim harga, jumlah, subtotal, diskon, ppn, total As Decimal

        ' Validasi input angka dari TextBox harga dan jumlah barang
        If Not Decimal.TryParse(harga_frm.Text, harga) OrElse Not Decimal.TryParse(jumlah_brngfrm.Text, jumlah) Then
            MessageBox.Show("Masukkan angka yang valid!", "Error")
            Exit Sub
        End If

        ' Menghitung subtotal dasar
        subtotal = harga * jumlah

        ' Kalkulasi diskon 10%, PPN 11%, dan total belanja
        diskon = subtotal * 0.1D
        ppn = subtotal * 0.11D
        total = subtotal - diskon + ppn

        ' Menambah hitungan eksekusi
        jumlahHitung += 1

        ' Menampilkan hasil ke label masing-masing
        dskon_lbel.Text = "Diskon 10%"
        ppn_lbl.Text = "PPN 11%"
        total_lbl.Text = "Total Rp" & total.ToString("N0")
    End Sub

    ' Event handler bawaan komponen form
    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    End Sub

    Private Sub harga_frm_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles harga_frm.TextChanged
    End Sub

    Private Sub jumlah_brngfrm_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles jumlah_brngfrm.TextChanged
    End Sub

    Private Sub dskon_lbel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles dskon_lbel.Click
    End Sub

    Private Sub ppn_lbl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ppn_lbl.Click
    End Sub

    Private Sub total_lbl_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles total_lbl.Click
    End Sub
End Class