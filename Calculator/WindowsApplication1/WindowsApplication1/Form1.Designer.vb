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
        Me.label_a1 = New System.Windows.Forms.Label()
        Me.angka1 = New System.Windows.Forms.TextBox()
        Me.label_a2 = New System.Windows.Forms.Label()
        Me.angka2 = New System.Windows.Forms.TextBox()
        Me.tambah_btn = New System.Windows.Forms.Button()
        Me.kurang_btn = New System.Windows.Forms.Button()
        Me.bagi_btn = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'label_a1
        '
        Me.label_a1.AutoSize = True
        Me.label_a1.Location = New System.Drawing.Point(34, 61)
        Me.label_a1.Name = "label_a1"
        Me.label_a1.Size = New System.Drawing.Size(24, 17)
        Me.label_a1.TabIndex = 0
        Me.label_a1.Text = "a1"
        '
        'angka1
        '
        Me.angka1.Location = New System.Drawing.Point(79, 61)
        Me.angka1.Name = "angka1"
        Me.angka1.Size = New System.Drawing.Size(146, 22)
        Me.angka1.TabIndex = 1
        '
        'label_a2
        '
        Me.label_a2.AutoSize = True
        Me.label_a2.Location = New System.Drawing.Point(34, 112)
        Me.label_a2.Name = "label_a2"
        Me.label_a2.Size = New System.Drawing.Size(24, 17)
        Me.label_a2.TabIndex = 2
        Me.label_a2.Text = "a2"
        '
        'angka2
        '
        Me.angka2.Location = New System.Drawing.Point(79, 112)
        Me.angka2.Name = "angka2"
        Me.angka2.Size = New System.Drawing.Size(146, 22)
        Me.angka2.TabIndex = 3
        '
        'tambah_btn
        '
        Me.tambah_btn.Location = New System.Drawing.Point(31, 192)
        Me.tambah_btn.Name = "tambah_btn"
        Me.tambah_btn.Size = New System.Drawing.Size(36, 22)
        Me.tambah_btn.TabIndex = 4
        Me.tambah_btn.Text = "+"
        Me.tambah_btn.UseVisualStyleBackColor = True
        '
        'kurang_btn
        '
        Me.kurang_btn.Location = New System.Drawing.Point(79, 192)
        Me.kurang_btn.Name = "kurang_btn"
        Me.kurang_btn.Size = New System.Drawing.Size(36, 22)
        Me.kurang_btn.TabIndex = 5
        Me.kurang_btn.Text = "-"
        Me.kurang_btn.UseVisualStyleBackColor = True
        '
        'bagi_btn
        '
        Me.bagi_btn.Location = New System.Drawing.Point(134, 192)
        Me.bagi_btn.Name = "bagi_btn"
        Me.bagi_btn.Size = New System.Drawing.Size(36, 22)
        Me.bagi_btn.TabIndex = 6
        Me.bagi_btn.Text = "/"
        Me.bagi_btn.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(38, 153)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(39, 17)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Hasil"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(337, 296)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.bagi_btn)
        Me.Controls.Add(Me.kurang_btn)
        Me.Controls.Add(Me.tambah_btn)
        Me.Controls.Add(Me.angka2)
        Me.Controls.Add(Me.label_a2)
        Me.Controls.Add(Me.angka1)
        Me.Controls.Add(Me.label_a1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents label_a1 As System.Windows.Forms.Label
    Friend WithEvents angka1 As System.Windows.Forms.TextBox
    Friend WithEvents label_a2 As System.Windows.Forms.Label
    Friend WithEvents angka2 As System.Windows.Forms.TextBox
    Friend WithEvents tambah_btn As System.Windows.Forms.Button
    Friend WithEvents kurang_btn As System.Windows.Forms.Button
    Friend WithEvents bagi_btn As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label

End Class
