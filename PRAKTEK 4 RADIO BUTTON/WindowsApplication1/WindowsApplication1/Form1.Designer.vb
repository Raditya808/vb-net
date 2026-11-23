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
        Me.lbl_form = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.str_checkbox = New System.Windows.Forms.CheckBox()
        Me.underline_chckbox = New System.Windows.Forms.CheckBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Rgular_btn = New System.Windows.Forms.RadioButton()
        Me.italic_btn = New System.Windows.Forms.RadioButton()
        Me.bold_btn = New System.Windows.Forms.RadioButton()
        Me.bold_italic_btn = New System.Windows.Forms.RadioButton()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'lbl_form
        '
        Me.lbl_form.AutoSize = True
        Me.lbl_form.Location = New System.Drawing.Point(146, 63)
        Me.lbl_form.Name = "lbl_form"
        Me.lbl_form.Size = New System.Drawing.Size(222, 17)
        Me.lbl_form.TabIndex = 0
        Me.lbl_form.Text = "Universitas Muhammadiyah Jambi"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.underline_chckbox)
        Me.GroupBox1.Controls.Add(Me.str_checkbox)
        Me.GroupBox1.Location = New System.Drawing.Point(31, 125)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(145, 216)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Font Style"
        '
        'str_checkbox
        '
        Me.str_checkbox.AutoSize = True
        Me.str_checkbox.Location = New System.Drawing.Point(25, 38)
        Me.str_checkbox.Name = "str_checkbox"
        Me.str_checkbox.Size = New System.Drawing.Size(84, 21)
        Me.str_checkbox.TabIndex = 0
        Me.str_checkbox.Text = "strikeout"
        Me.str_checkbox.UseVisualStyleBackColor = True
        '
        'underline_chckbox
        '
        Me.underline_chckbox.AutoSize = True
        Me.underline_chckbox.Location = New System.Drawing.Point(25, 65)
        Me.underline_chckbox.Name = "underline_chckbox"
        Me.underline_chckbox.Size = New System.Drawing.Size(89, 21)
        Me.underline_chckbox.TabIndex = 1
        Me.underline_chckbox.Text = "underline"
        Me.underline_chckbox.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.bold_italic_btn)
        Me.GroupBox2.Controls.Add(Me.bold_btn)
        Me.GroupBox2.Controls.Add(Me.italic_btn)
        Me.GroupBox2.Controls.Add(Me.Rgular_btn)
        Me.GroupBox2.Location = New System.Drawing.Point(290, 125)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(155, 216)
        Me.GroupBox2.TabIndex = 2
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Gaya teks"
        '
        'Rgular_btn
        '
        Me.Rgular_btn.AutoSize = True
        Me.Rgular_btn.Location = New System.Drawing.Point(17, 38)
        Me.Rgular_btn.Name = "Rgular_btn"
        Me.Rgular_btn.Size = New System.Drawing.Size(79, 21)
        Me.Rgular_btn.TabIndex = 0
        Me.Rgular_btn.TabStop = True
        Me.Rgular_btn.Text = "Regular"
        Me.Rgular_btn.UseVisualStyleBackColor = True
        '
        'italic_btn
        '
        Me.italic_btn.AutoSize = True
        Me.italic_btn.Location = New System.Drawing.Point(17, 83)
        Me.italic_btn.Name = "italic_btn"
        Me.italic_btn.Size = New System.Drawing.Size(57, 21)
        Me.italic_btn.TabIndex = 1
        Me.italic_btn.TabStop = True
        Me.italic_btn.Text = "Italic"
        Me.italic_btn.UseVisualStyleBackColor = True
        '
        'bold_btn
        '
        Me.bold_btn.AutoSize = True
        Me.bold_btn.Location = New System.Drawing.Point(17, 121)
        Me.bold_btn.Name = "bold_btn"
        Me.bold_btn.Size = New System.Drawing.Size(57, 21)
        Me.bold_btn.TabIndex = 2
        Me.bold_btn.TabStop = True
        Me.bold_btn.Text = "Bold"
        Me.bold_btn.UseVisualStyleBackColor = True
        '
        'bold_italic_btn
        '
        Me.bold_italic_btn.AutoSize = True
        Me.bold_italic_btn.Location = New System.Drawing.Point(17, 159)
        Me.bold_italic_btn.Name = "bold_italic_btn"
        Me.bold_italic_btn.Size = New System.Drawing.Size(89, 21)
        Me.bold_italic_btn.TabIndex = 3
        Me.bold_italic_btn.TabStop = True
        Me.bold_italic_btn.Text = "Bold Italic"
        Me.bold_italic_btn.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(544, 459)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.lbl_form)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lbl_form As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents underline_chckbox As System.Windows.Forms.CheckBox
    Friend WithEvents str_checkbox As System.Windows.Forms.CheckBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents bold_italic_btn As System.Windows.Forms.RadioButton
    Friend WithEvents bold_btn As System.Windows.Forms.RadioButton
    Friend WithEvents italic_btn As System.Windows.Forms.RadioButton
    Friend WithEvents Rgular_btn As System.Windows.Forms.RadioButton

End Class
