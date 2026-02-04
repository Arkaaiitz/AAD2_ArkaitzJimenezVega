<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReturnToSilentHill
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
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

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        pbReturnToSilentHill = New PictureBox()
        txtSinopsisReturnToSilentHill = New TextBox()
        lbPrecioReturnToSilentHill = New Label()
        lbDuracionReturnToSilentHill = New Label()
        lbPrecio = New Label()
        lbDuracion = New Label()
        lbSinopsis = New Label()
        lbAnioEstrenoReturnToSilentHill = New Label()
        lbTituloReturnToSilentHill = New Label()
        btVolver = New Button()
        btVenderEntradas = New Button()
        CType(pbReturnToSilentHill, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pbReturnToSilentHill
        ' 
        pbReturnToSilentHill.Location = New Point(36, 48)
        pbReturnToSilentHill.Name = "pbReturnToSilentHill"
        pbReturnToSilentHill.Size = New Size(216, 272)
        pbReturnToSilentHill.SizeMode = PictureBoxSizeMode.StretchImage
        pbReturnToSilentHill.TabIndex = 35
        pbReturnToSilentHill.TabStop = False
        ' 
        ' txtSinopsisReturnToSilentHill
        ' 
        txtSinopsisReturnToSilentHill.Location = New Point(281, 223)
        txtSinopsisReturnToSilentHill.Multiline = True
        txtSinopsisReturnToSilentHill.Name = "txtSinopsisReturnToSilentHill"
        txtSinopsisReturnToSilentHill.ReadOnly = True
        txtSinopsisReturnToSilentHill.ScrollBars = ScrollBars.Vertical
        txtSinopsisReturnToSilentHill.Size = New Size(309, 34)
        txtSinopsisReturnToSilentHill.TabIndex = 34
        ' 
        ' lbPrecioReturnToSilentHill
        ' 
        lbPrecioReturnToSilentHill.AutoSize = True
        lbPrecioReturnToSilentHill.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbPrecioReturnToSilentHill.Location = New Point(142, 381)
        lbPrecioReturnToSilentHill.Name = "lbPrecioReturnToSilentHill"
        lbPrecioReturnToSilentHill.Size = New Size(57, 20)
        lbPrecioReturnToSilentHill.TabIndex = 33
        lbPrecioReturnToSilentHill.Text = "Label7"
        ' 
        ' lbDuracionReturnToSilentHill
        ' 
        lbDuracionReturnToSilentHill.AutoSize = True
        lbDuracionReturnToSilentHill.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbDuracionReturnToSilentHill.Location = New Point(142, 339)
        lbDuracionReturnToSilentHill.Name = "lbDuracionReturnToSilentHill"
        lbDuracionReturnToSilentHill.Size = New Size(57, 20)
        lbDuracionReturnToSilentHill.TabIndex = 32
        lbDuracionReturnToSilentHill.Text = "Label6"
        ' 
        ' lbPrecio
        ' 
        lbPrecio.AutoSize = True
        lbPrecio.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbPrecio.Location = New Point(36, 379)
        lbPrecio.Name = "lbPrecio"
        lbPrecio.Size = New Size(64, 23)
        lbPrecio.TabIndex = 31
        lbPrecio.Text = "Precio:"
        ' 
        ' lbDuracion
        ' 
        lbDuracion.AutoSize = True
        lbDuracion.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbDuracion.ForeColor = SystemColors.ControlText
        lbDuracion.Location = New Point(36, 337)
        lbDuracion.Name = "lbDuracion"
        lbDuracion.Size = New Size(87, 23)
        lbDuracion.TabIndex = 30
        lbDuracion.Text = "Duración:"
        ' 
        ' lbSinopsis
        ' 
        lbSinopsis.AutoSize = True
        lbSinopsis.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbSinopsis.Location = New Point(281, 184)
        lbSinopsis.Name = "lbSinopsis"
        lbSinopsis.Size = New Size(80, 23)
        lbSinopsis.TabIndex = 29
        lbSinopsis.Text = "Sinopsis:"
        ' 
        ' lbAnioEstrenoReturnToSilentHill
        ' 
        lbAnioEstrenoReturnToSilentHill.AutoSize = True
        lbAnioEstrenoReturnToSilentHill.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbAnioEstrenoReturnToSilentHill.Location = New Point(409, 98)
        lbAnioEstrenoReturnToSilentHill.Name = "lbAnioEstrenoReturnToSilentHill"
        lbAnioEstrenoReturnToSilentHill.Size = New Size(93, 35)
        lbAnioEstrenoReturnToSilentHill.TabIndex = 28
        lbAnioEstrenoReturnToSilentHill.Text = "Label2"
        ' 
        ' lbTituloReturnToSilentHill
        ' 
        lbTituloReturnToSilentHill.AutoSize = True
        lbTituloReturnToSilentHill.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbTituloReturnToSilentHill.Location = New Point(258, 48)
        lbTituloReturnToSilentHill.Name = "lbTituloReturnToSilentHill"
        lbTituloReturnToSilentHill.Size = New Size(136, 50)
        lbTituloReturnToSilentHill.TabIndex = 27
        lbTituloReturnToSilentHill.Text = "Label1"
        ' 
        ' btVolver
        ' 
        btVolver.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVolver.Location = New Point(501, 391)
        btVolver.Name = "btVolver"
        btVolver.Size = New Size(103, 47)
        btVolver.TabIndex = 36
        btVolver.Text = "V O L V E R"
        btVolver.UseVisualStyleBackColor = True
        ' 
        ' btVenderEntradas
        ' 
        btVenderEntradas.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVenderEntradas.Location = New Point(293, 303)
        btVenderEntradas.Name = "btVenderEntradas"
        btVenderEntradas.Size = New Size(282, 47)
        btVenderEntradas.TabIndex = 37
        btVenderEntradas.Text = "VENDER ENTRADAS"
        btVenderEntradas.UseVisualStyleBackColor = True
        ' 
        ' ReturnToSilentHill
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(626, 450)
        Controls.Add(btVenderEntradas)
        Controls.Add(btVolver)
        Controls.Add(pbReturnToSilentHill)
        Controls.Add(txtSinopsisReturnToSilentHill)
        Controls.Add(lbPrecioReturnToSilentHill)
        Controls.Add(lbDuracionReturnToSilentHill)
        Controls.Add(lbPrecio)
        Controls.Add(lbDuracion)
        Controls.Add(lbSinopsis)
        Controls.Add(lbAnioEstrenoReturnToSilentHill)
        Controls.Add(lbTituloReturnToSilentHill)
        Name = "ReturnToSilentHill"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ReturnToSilentHill"
        CType(pbReturnToSilentHill, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pbReturnToSilentHill As PictureBox
    Friend WithEvents txtSinopsisReturnToSilentHill As TextBox
    Friend WithEvents lbPrecioReturnToSilentHill As Label
    Friend WithEvents lbDuracionReturnToSilentHill As Label
    Friend WithEvents lbPrecio As Label
    Friend WithEvents lbDuracion As Label
    Friend WithEvents lbSinopsis As Label
    Friend WithEvents lbAnioEstrenoReturnToSilentHill As Label
    Friend WithEvents lbTituloReturnToSilentHill As Label
    Friend WithEvents btVolver As Button
    Friend WithEvents btVenderEntradas As Button
End Class
