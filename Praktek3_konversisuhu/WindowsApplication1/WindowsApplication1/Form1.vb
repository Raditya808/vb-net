Public Class Form1
    ' Variabel level form untuk menghitung berapa kali konversi dilakukan
    Private jumlahHitung As Integer = 0

    ' Event Handler utama untuk menangani semua tombol konversi (Fahrenheit, Reamur, Kelvin)
    Private Sub Hitung(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles fahrenheit.Click, reamurbtn.Click, kelvinbtn.Click
        Dim a, hasil As Double

        ' Validasi input apakah berupa angka
        If Not Double.TryParse(Lblhitung.Text, a) Then
            MessageBox.Show("Masukkan angka yang valid!", "Error")
            Exit Sub
        End If

        ' Deteksi tombol mana yang diklik
        Dim tombol As Button = CType(sender, Button)

        ' Contoh pengecekan logika (pembagian nol jika diperlukan)
        If (tombol Is fahrenheit OrElse tombol Is reamurbtn OrElse tombol Is kelvinbtn) AndAlso a = 0 Then
            ' Peringatan alternatif jika diperlukan, tetapi 0 Celcius tetap valid untuk dikonversi
        End If

        ' Rumus Konversi dari Celcius
        If tombol Is fahrenheit Then
            ' Rumus Fahrenheit: (9/5 * C) + 32
            hasil = (9.0 / 5.0 * a) + 32
        ElseIf tombol Is reamurbtn Then
            ' Rumus Reamur: 4/5 * C
            hasil = (4.0 / 5.0 * a)
        ElseIf tombol Is kelvinbtn Then
            ' Rumus Kelvin: C + 273.15
            hasil = a + 273.15
        End If

        ' Menambah jumlah eksekusi hitung
        jumlahHitung += 1

        ' Menampilkan hasil konversi pada Labelhasil dengan format 2 desimal
        Labelhasil.Text = "Hasil: " & hasil.ToString("N2")
    End Sub

    ' Event Handler bawaan dari komponen Form (opsional / kosong)
    Private Sub Label1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Labelhasil.Click

    End Sub

    Private Sub TextBox1_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Lblhitung.TextChanged

    End Sub
End Class
