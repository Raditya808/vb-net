<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.harga_frm = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.jumlah_brngfrm = New System.Windows.Forms.TextBox()
        Me.btn_hasil = New System.Windows.Forms.Button()
        Me.dskon_lbel = New System.Windows.Forms.Label()
        Me.ppn_lbl = New System.Windows.Forms.Label()
        Me.total_lbl = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(57, 84)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 17)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Harga"
        '
        'harga_frm
        '
        Me.harga_frm.Location = New System.Drawing.Point(60, 131)
        Me.harga_frm.Name = "harga_frm"
        Me.harga_frm.Size = New System.Drawing.Size(131, 22)
        Me.harga_frm.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(57, 188)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(103, 17)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Jumlah Barang"
        '
        'jumlah_brngfrm
        '
        Me.jumlah_brngfrm.Location = New System.Drawing.Point(60, 224)
        Me.jumlah_brngfrm.Name = "jumlah_brngfrm"
        Me.jumlah_brngfrm.Size = New System.Drawing.Size(131, 22)
        Me.jumlah_brngfrm.TabIndex = 3
        '
        'btn_hasil
        '
        Me.btn_hasil.Location = New System.Drawing.Point(60, 285)
        Me.btn_hasil.Name = "btn_hasil"
        Me.btn_hasil.Size = New System.Drawing.Size(75, 23)
        Me.btn_hasil.TabIndex = 4
        Me.btn_hasil.Text = "="
        Me.btn_hasil.UseVisualStyleBackColor = True
        '
        'dskon_lbel
        '
        Me.dskon_lbel.AutoSize = True
        Me.dskon_lbel.Location = New System.Drawing.Point(57, 396)
        Me.dskon_lbel.Name = "dskon_lbel"
        Me.dskon_lbel.Size = New System.Drawing.Size(55, 17)
        Me.dskon_lbel.TabIndex = 5
        Me.dskon_lbel.Text = "Diskon:"
        '
        'ppn_lbl
        '
        Me.ppn_lbl.AutoSize = True
        Me.ppn_lbl.Location = New System.Drawing.Point(57, 449)
        Me.ppn_lbl.Name = "ppn_lbl"
        Me.ppn_lbl.Size = New System.Drawing.Size(40, 17)
        Me.ppn_lbl.TabIndex = 6
        Me.ppn_lbl.Text = "PPN:"
        '
        'total_lbl
        '
        Me.total_lbl.AutoSize = True
        Me.total_lbl.Location = New System.Drawing.Point(57, 507)
        Me.total_lbl.Name = "total_lbl"
        Me.total_lbl.Size = New System.Drawing.Size(44, 17)
        Me.total_lbl.TabIndex = 7
        Me.total_lbl.Text = "Total:"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(518, 572)
        Me.Controls.Add(Me.total_lbl)
        Me.Controls.Add(Me.ppn_lbl)
        Me.Controls.Add(Me.dskon_lbel)
        Me.Controls.Add(Me.btn_hasil)
        Me.Controls.Add(Me.jumlah_brngfrm)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.harga_frm)
        Me.Controls.Add(Me.Label1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents harga_frm As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents jumlah_brngfrm As System.Windows.Forms.TextBox
    Friend WithEvents btn_hasil As System.Windows.Forms.Button
    Friend WithEvents dskon_lbel As System.Windows.Forms.Label
    Friend WithEvents ppn_lbl As System.Windows.Forms.Label
    Friend WithEvents total_lbl As System.Windows.Forms.Label

End Class
