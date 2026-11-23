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
        Me.Lblhitung = New System.Windows.Forms.TextBox()
        Me.fahrenheit = New System.Windows.Forms.Button()
        Me.reamurbtn = New System.Windows.Forms.Button()
        Me.kelvinbtn = New System.Windows.Forms.Button()
        Me.Labelhasil = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Lblhitung
        '
        Me.Lblhitung.Location = New System.Drawing.Point(114, 195)
        Me.Lblhitung.Name = "Lblhitung"
        Me.Lblhitung.Size = New System.Drawing.Size(207, 22)
        Me.Lblhitung.TabIndex = 0
        '
        'fahrenheit
        '
        Me.fahrenheit.Location = New System.Drawing.Point(80, 268)
        Me.fahrenheit.Name = "fahrenheit"
        Me.fahrenheit.Size = New System.Drawing.Size(75, 23)
        Me.fahrenheit.TabIndex = 1
        Me.fahrenheit.Text = "F"
        Me.fahrenheit.UseVisualStyleBackColor = True
        '
        'reamurbtn
        '
        Me.reamurbtn.Location = New System.Drawing.Point(181, 268)
        Me.reamurbtn.Name = "reamurbtn"
        Me.reamurbtn.Size = New System.Drawing.Size(75, 23)
        Me.reamurbtn.TabIndex = 2
        Me.reamurbtn.Text = "R"
        Me.reamurbtn.UseVisualStyleBackColor = True
        '
        'kelvinbtn
        '
        Me.kelvinbtn.Location = New System.Drawing.Point(291, 268)
        Me.kelvinbtn.Name = "kelvinbtn"
        Me.kelvinbtn.Size = New System.Drawing.Size(75, 23)
        Me.kelvinbtn.TabIndex = 3
        Me.kelvinbtn.Text = "K"
        Me.kelvinbtn.UseVisualStyleBackColor = True
        '
        'Labelhasil
        '
        Me.Labelhasil.AutoSize = True
        Me.Labelhasil.Location = New System.Drawing.Point(78, 349)
        Me.Labelhasil.Name = "Labelhasil"
        Me.Labelhasil.Size = New System.Drawing.Size(39, 17)
        Me.Labelhasil.TabIndex = 4
        Me.Labelhasil.Text = "Hasil"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(469, 520)
        Me.Controls.Add(Me.Labelhasil)
        Me.Controls.Add(Me.kelvinbtn)
        Me.Controls.Add(Me.reamurbtn)
        Me.Controls.Add(Me.fahrenheit)
        Me.Controls.Add(Me.Lblhitung)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Lblhitung As System.Windows.Forms.TextBox
    Friend WithEvents fahrenheit As System.Windows.Forms.Button
    Friend WithEvents reamurbtn As System.Windows.Forms.Button
    Friend WithEvents kelvinbtn As System.Windows.Forms.Button
    Friend WithEvents Labelhasil As System.Windows.Forms.Label

End Class
