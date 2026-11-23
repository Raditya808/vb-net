<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBiodata
    Inherits System.Windows.Forms.Form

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
        Me.label1 = New System.Windows.Forms.Label()
        Me.txtNIM = New System.Windows.Forms.TextBox()
        Me.txtNama = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtProgramStudi = New System.Windows.Forms.TextBox()
        Me.btn_tampil = New System.Windows.Forms.Button()
        Me.Btn_bersihkan = New System.Windows.Forms.Button()
        Me.btn_keluar = New System.Windows.Forms.Button()
        Me.lblhasil = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label1.Location = New System.Drawing.Point(37, 75)
        Me.label1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(48, 25)
        Me.label1.TabIndex = 0
        Me.label1.Text = "NIM"
        '
        'txtNIM
        '
        Me.txtNIM.Location = New System.Drawing.Point(347, 75)
        Me.txtNIM.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNIM.Name = "txtNIM"
        Me.txtNIM.Size = New System.Drawing.Size(289, 22)
        Me.txtNIM.TabIndex = 1
        Me.txtNIM.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtNama
        '
        Me.txtNama.Location = New System.Drawing.Point(347, 130)
        Me.txtNama.Margin = New System.Windows.Forms.Padding(4)
        Me.txtNama.Name = "txtNama"
        Me.txtNama.Size = New System.Drawing.Size(289, 22)
        Me.txtNama.TabIndex = 2
        Me.txtNama.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(37, 128)
        Me.Label2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(71, 25)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "NAMA"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(37, 196)
        Me.Label3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(178, 25)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "PROGRAM STUDI"
        '
        'txtProgramStudi
        '
        Me.txtProgramStudi.Location = New System.Drawing.Point(347, 198)
        Me.txtProgramStudi.Margin = New System.Windows.Forms.Padding(4)
        Me.txtProgramStudi.Name = "txtProgramStudi"
        Me.txtProgramStudi.Size = New System.Drawing.Size(289, 22)
        Me.txtProgramStudi.TabIndex = 5
        Me.txtProgramStudi.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'btn_tampil
        '
        Me.btn_tampil.Location = New System.Drawing.Point(43, 337)
        Me.btn_tampil.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_tampil.Name = "btn_tampil"
        Me.btn_tampil.Size = New System.Drawing.Size(149, 39)
        Me.btn_tampil.TabIndex = 6
        Me.btn_tampil.Text = "Tampil"
        Me.btn_tampil.UseVisualStyleBackColor = True
        '
        'Btn_bersihkan
        '
        Me.Btn_bersihkan.Location = New System.Drawing.Point(328, 337)
        Me.Btn_bersihkan.Margin = New System.Windows.Forms.Padding(4)
        Me.Btn_bersihkan.Name = "Btn_bersihkan"
        Me.Btn_bersihkan.Size = New System.Drawing.Size(149, 39)
        Me.Btn_bersihkan.TabIndex = 7
        Me.Btn_bersihkan.Text = "Bersihkan"
        Me.Btn_bersihkan.UseVisualStyleBackColor = True
        '
        'btn_keluar
        '
        Me.btn_keluar.ImageAlign = System.Drawing.ContentAlignment.BottomLeft
        Me.btn_keluar.Location = New System.Drawing.Point(585, 337)
        Me.btn_keluar.Margin = New System.Windows.Forms.Padding(4)
        Me.btn_keluar.Name = "btn_keluar"
        Me.btn_keluar.Size = New System.Drawing.Size(149, 39)
        Me.btn_keluar.TabIndex = 8
        Me.btn_keluar.Text = "   Keluar"
        Me.btn_keluar.UseVisualStyleBackColor = True
        '
        'lblhasil
        '
        Me.lblhasil.Location = New System.Drawing.Point(40, 257)
        Me.lblhasil.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblhasil.Name = "lblhasil"
        Me.lblhasil.Size = New System.Drawing.Size(89, 45)
        Me.lblhasil.TabIndex = 9
        Me.lblhasil.Text = "Hasil"
        '
        'frmBiodata
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(872, 690)
        Me.Controls.Add(Me.lblhasil)
        Me.Controls.Add(Me.btn_keluar)
        Me.Controls.Add(Me.Btn_bersihkan)
        Me.Controls.Add(Me.btn_tampil)
        Me.Controls.Add(Me.txtProgramStudi)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtNama)
        Me.Controls.Add(Me.txtNIM)
        Me.Controls.Add(Me.label1)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "frmBiodata"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Biodata Mahasiswa"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents label1 As System.Windows.Forms.Label
    Friend WithEvents txtNIM As System.Windows.Forms.TextBox
    Friend WithEvents txtNama As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtProgramStudi As System.Windows.Forms.TextBox
    Friend WithEvents btn_tampil As System.Windows.Forms.Button
    Friend WithEvents Btn_bersihkan As System.Windows.Forms.Button
    Friend WithEvents btn_keluar As System.Windows.Forms.Button
    Friend WithEvents lblhasil As System.Windows.Forms.Label

End Class
