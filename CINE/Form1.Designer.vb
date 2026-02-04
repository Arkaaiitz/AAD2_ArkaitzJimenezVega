<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        pbAvatar3 = New PictureBox()
        pbIdolos = New PictureBox()
        pbZootropolis2 = New PictureBox()
        pbReturnToSilentHill = New PictureBox()
        pbAbuelaTremenda = New PictureBox()
        btSalir = New Button()
        btCreditos = New Button()
        CType(pbAvatar3, ComponentModel.ISupportInitialize).BeginInit()
        CType(pbIdolos, ComponentModel.ISupportInitialize).BeginInit()
        CType(pbZootropolis2, ComponentModel.ISupportInitialize).BeginInit()
        CType(pbReturnToSilentHill, ComponentModel.ISupportInitialize).BeginInit()
        CType(pbAbuelaTremenda, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pbAvatar3
        ' 
        pbAvatar3.Location = New Point(32, 55)
        pbAvatar3.Name = "pbAvatar3"
        pbAvatar3.Size = New Size(168, 381)
        pbAvatar3.SizeMode = PictureBoxSizeMode.StretchImage
        pbAvatar3.TabIndex = 0
        pbAvatar3.TabStop = False
        ' 
        ' pbIdolos
        ' 
        pbIdolos.Location = New Point(225, 55)
        pbIdolos.Name = "pbIdolos"
        pbIdolos.Size = New Size(168, 381)
        pbIdolos.SizeMode = PictureBoxSizeMode.StretchImage
        pbIdolos.TabIndex = 1
        pbIdolos.TabStop = False
        ' 
        ' pbZootropolis2
        ' 
        pbZootropolis2.Location = New Point(419, 55)
        pbZootropolis2.Name = "pbZootropolis2"
        pbZootropolis2.Size = New Size(168, 381)
        pbZootropolis2.SizeMode = PictureBoxSizeMode.StretchImage
        pbZootropolis2.TabIndex = 2
        pbZootropolis2.TabStop = False
        ' 
        ' pbReturnToSilentHill
        ' 
        pbReturnToSilentHill.Location = New Point(618, 55)
        pbReturnToSilentHill.Name = "pbReturnToSilentHill"
        pbReturnToSilentHill.Size = New Size(168, 381)
        pbReturnToSilentHill.SizeMode = PictureBoxSizeMode.StretchImage
        pbReturnToSilentHill.TabIndex = 3
        pbReturnToSilentHill.TabStop = False
        ' 
        ' pbAbuelaTremenda
        ' 
        pbAbuelaTremenda.Location = New Point(813, 55)
        pbAbuelaTremenda.Name = "pbAbuelaTremenda"
        pbAbuelaTremenda.Size = New Size(168, 381)
        pbAbuelaTremenda.SizeMode = PictureBoxSizeMode.StretchImage
        pbAbuelaTremenda.TabIndex = 4
        pbAbuelaTremenda.TabStop = False
        ' 
        ' btSalir
        ' 
        btSalir.Font = New Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btSalir.Location = New Point(383, 453)
        btSalir.Name = "btSalir"
        btSalir.Size = New Size(302, 51)
        btSalir.TabIndex = 5
        btSalir.Text = "S A L I R"
        btSalir.UseVisualStyleBackColor = True
        ' 
        ' btCreditos
        ' 
        btCreditos.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btCreditos.Location = New Point(837, 461)
        btCreditos.Name = "btCreditos"
        btCreditos.Size = New Size(144, 42)
        btCreditos.TabIndex = 6
        btCreditos.Text = "Creditos"
        btCreditos.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1031, 516)
        Controls.Add(btCreditos)
        Controls.Add(btSalir)
        Controls.Add(pbAbuelaTremenda)
        Controls.Add(pbReturnToSilentHill)
        Controls.Add(pbZootropolis2)
        Controls.Add(pbIdolos)
        Controls.Add(pbAvatar3)
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form1"
        CType(pbAvatar3, ComponentModel.ISupportInitialize).EndInit()
        CType(pbIdolos, ComponentModel.ISupportInitialize).EndInit()
        CType(pbZootropolis2, ComponentModel.ISupportInitialize).EndInit()
        CType(pbReturnToSilentHill, ComponentModel.ISupportInitialize).EndInit()
        CType(pbAbuelaTremenda, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pbAvatar3 As PictureBox
    Friend WithEvents pbIdolos As PictureBox
    Friend WithEvents pbZootropolis2 As PictureBox
    Friend WithEvents pbReturnToSilentHill As PictureBox
    Friend WithEvents pbAbuelaTremenda As PictureBox
    Friend WithEvents btSalir As Button
    Friend WithEvents btCreditos As Button

End Class
