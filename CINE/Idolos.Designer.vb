<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Idolos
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
        txtSinopsisIdolos = New TextBox()
        lbPrecioIdolos = New Label()
        lbDuracionIdolos = New Label()
        lbPrecio = New Label()
        lbDuracion = New Label()
        lbSinopsis = New Label()
        lbAnioEstrenoIdolos = New Label()
        lbTituloIdolos = New Label()
        pbIdolos = New PictureBox()
        btVolver = New Button()
        btVenderEntradas = New Button()
        CType(pbIdolos, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtSinopsisIdolos
        ' 
        txtSinopsisIdolos.Location = New Point(295, 222)
        txtSinopsisIdolos.Multiline = True
        txtSinopsisIdolos.Name = "txtSinopsisIdolos"
        txtSinopsisIdolos.ReadOnly = True
        txtSinopsisIdolos.ScrollBars = ScrollBars.Vertical
        txtSinopsisIdolos.Size = New Size(309, 34)
        txtSinopsisIdolos.TabIndex = 16
        ' 
        ' lbPrecioIdolos
        ' 
        lbPrecioIdolos.AutoSize = True
        lbPrecioIdolos.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbPrecioIdolos.Location = New Point(156, 380)
        lbPrecioIdolos.Name = "lbPrecioIdolos"
        lbPrecioIdolos.Size = New Size(57, 20)
        lbPrecioIdolos.TabIndex = 15
        lbPrecioIdolos.Text = "Label7"
        ' 
        ' lbDuracionIdolos
        ' 
        lbDuracionIdolos.AutoSize = True
        lbDuracionIdolos.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbDuracionIdolos.Location = New Point(156, 338)
        lbDuracionIdolos.Name = "lbDuracionIdolos"
        lbDuracionIdolos.Size = New Size(57, 20)
        lbDuracionIdolos.TabIndex = 14
        lbDuracionIdolos.Text = "Label6"
        ' 
        ' lbPrecio
        ' 
        lbPrecio.AutoSize = True
        lbPrecio.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbPrecio.Location = New Point(50, 378)
        lbPrecio.Name = "lbPrecio"
        lbPrecio.Size = New Size(64, 23)
        lbPrecio.TabIndex = 13
        lbPrecio.Text = "Precio:"
        ' 
        ' lbDuracion
        ' 
        lbDuracion.AutoSize = True
        lbDuracion.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbDuracion.ForeColor = SystemColors.ControlText
        lbDuracion.Location = New Point(50, 336)
        lbDuracion.Name = "lbDuracion"
        lbDuracion.Size = New Size(87, 23)
        lbDuracion.TabIndex = 12
        lbDuracion.Text = "Duración:"
        ' 
        ' lbSinopsis
        ' 
        lbSinopsis.AutoSize = True
        lbSinopsis.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbSinopsis.Location = New Point(295, 183)
        lbSinopsis.Name = "lbSinopsis"
        lbSinopsis.Size = New Size(80, 23)
        lbSinopsis.TabIndex = 11
        lbSinopsis.Text = "Sinopsis:"
        ' 
        ' lbAnioEstrenoIdolos
        ' 
        lbAnioEstrenoIdolos.AutoSize = True
        lbAnioEstrenoIdolos.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbAnioEstrenoIdolos.Location = New Point(380, 97)
        lbAnioEstrenoIdolos.Name = "lbAnioEstrenoIdolos"
        lbAnioEstrenoIdolos.Size = New Size(93, 35)
        lbAnioEstrenoIdolos.TabIndex = 10
        lbAnioEstrenoIdolos.Text = "Label2"
        ' 
        ' lbTituloIdolos
        ' 
        lbTituloIdolos.AutoSize = True
        lbTituloIdolos.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbTituloIdolos.Location = New Point(356, 47)
        lbTituloIdolos.Name = "lbTituloIdolos"
        lbTituloIdolos.Size = New Size(136, 50)
        lbTituloIdolos.TabIndex = 9
        lbTituloIdolos.Text = "Label1"
        ' 
        ' pbIdolos
        ' 
        pbIdolos.Location = New Point(50, 47)
        pbIdolos.Name = "pbIdolos"
        pbIdolos.Size = New Size(216, 272)
        pbIdolos.SizeMode = PictureBoxSizeMode.StretchImage
        pbIdolos.TabIndex = 17
        pbIdolos.TabStop = False
        ' 
        ' btVolver
        ' 
        btVolver.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVolver.Location = New Point(501, 380)
        btVolver.Name = "btVolver"
        btVolver.Size = New Size(103, 47)
        btVolver.TabIndex = 28
        btVolver.Text = "V O L V E R"
        btVolver.UseVisualStyleBackColor = True
        ' 
        ' btVenderEntradas
        ' 
        btVenderEntradas.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVenderEntradas.Location = New Point(308, 293)
        btVenderEntradas.Name = "btVenderEntradas"
        btVenderEntradas.Size = New Size(282, 47)
        btVenderEntradas.TabIndex = 31
        btVenderEntradas.Text = "VENDER ENTRADAS"
        btVenderEntradas.UseVisualStyleBackColor = True
        ' 
        ' Idolos
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(627, 450)
        Controls.Add(btVenderEntradas)
        Controls.Add(btVolver)
        Controls.Add(pbIdolos)
        Controls.Add(txtSinopsisIdolos)
        Controls.Add(lbPrecioIdolos)
        Controls.Add(lbDuracionIdolos)
        Controls.Add(lbPrecio)
        Controls.Add(lbDuracion)
        Controls.Add(lbSinopsis)
        Controls.Add(lbAnioEstrenoIdolos)
        Controls.Add(lbTituloIdolos)
        Name = "Idolos"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Idolos"
        CType(pbIdolos, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtSinopsisIdolos As TextBox
    Friend WithEvents lbPrecioIdolos As Label
    Friend WithEvents lbDuracionIdolos As Label
    Friend WithEvents lbPrecio As Label
    Friend WithEvents lbDuracion As Label
    Friend WithEvents lbSinopsis As Label
    Friend WithEvents lbAnioEstrenoIdolos As Label
    Friend WithEvents lbTituloIdolos As Label
    Friend WithEvents pbIdolos As PictureBox
    Friend WithEvents btVolver As Button
    Friend WithEvents btVenderEntradas As Button
End Class
