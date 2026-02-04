<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Avatar3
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
        pbAvatar3 = New PictureBox()
        lbTituloAvatar3 = New Label()
        lbAnioEstrenoAvatar3 = New Label()
        lbSinopsis = New Label()
        lbDuracion = New Label()
        lbPrecio = New Label()
        lbDuracionAvatar3 = New Label()
        lbPrecioAvatar3 = New Label()
        txtSinopsisAvatar3 = New TextBox()
        btVolver = New Button()
        btVenderEntradas = New Button()
        CType(pbAvatar3, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pbAvatar3
        ' 
        pbAvatar3.Location = New Point(50, 51)
        pbAvatar3.Name = "pbAvatar3"
        pbAvatar3.Size = New Size(216, 272)
        pbAvatar3.SizeMode = PictureBoxSizeMode.StretchImage
        pbAvatar3.TabIndex = 0
        pbAvatar3.TabStop = False
        ' 
        ' lbTituloAvatar3
        ' 
        lbTituloAvatar3.AutoSize = True
        lbTituloAvatar3.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbTituloAvatar3.Location = New Point(362, 51)
        lbTituloAvatar3.Name = "lbTituloAvatar3"
        lbTituloAvatar3.Size = New Size(136, 50)
        lbTituloAvatar3.TabIndex = 1
        lbTituloAvatar3.Text = "Label1"
        ' 
        ' lbAnioEstrenoAvatar3
        ' 
        lbAnioEstrenoAvatar3.AutoSize = True
        lbAnioEstrenoAvatar3.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbAnioEstrenoAvatar3.Location = New Point(417, 101)
        lbAnioEstrenoAvatar3.Name = "lbAnioEstrenoAvatar3"
        lbAnioEstrenoAvatar3.Size = New Size(93, 35)
        lbAnioEstrenoAvatar3.TabIndex = 2
        lbAnioEstrenoAvatar3.Text = "Label2"
        ' 
        ' lbSinopsis
        ' 
        lbSinopsis.AutoSize = True
        lbSinopsis.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbSinopsis.Location = New Point(293, 185)
        lbSinopsis.Name = "lbSinopsis"
        lbSinopsis.Size = New Size(80, 23)
        lbSinopsis.TabIndex = 3
        lbSinopsis.Text = "Sinopsis:"
        ' 
        ' lbDuracion
        ' 
        lbDuracion.AutoSize = True
        lbDuracion.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbDuracion.ForeColor = SystemColors.ControlText
        lbDuracion.Location = New Point(53, 342)
        lbDuracion.Name = "lbDuracion"
        lbDuracion.Size = New Size(87, 23)
        lbDuracion.TabIndex = 4
        lbDuracion.Text = "Duración:"
        ' 
        ' lbPrecio
        ' 
        lbPrecio.AutoSize = True
        lbPrecio.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbPrecio.Location = New Point(53, 385)
        lbPrecio.Name = "lbPrecio"
        lbPrecio.Size = New Size(64, 23)
        lbPrecio.TabIndex = 5
        lbPrecio.Text = "Precio:"
        ' 
        ' lbDuracionAvatar3
        ' 
        lbDuracionAvatar3.AutoSize = True
        lbDuracionAvatar3.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbDuracionAvatar3.Location = New Point(157, 344)
        lbDuracionAvatar3.Name = "lbDuracionAvatar3"
        lbDuracionAvatar3.Size = New Size(57, 20)
        lbDuracionAvatar3.TabIndex = 6
        lbDuracionAvatar3.Text = "Label6"
        ' 
        ' lbPrecioAvatar3
        ' 
        lbPrecioAvatar3.AutoSize = True
        lbPrecioAvatar3.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbPrecioAvatar3.Location = New Point(157, 387)
        lbPrecioAvatar3.Name = "lbPrecioAvatar3"
        lbPrecioAvatar3.Size = New Size(57, 20)
        lbPrecioAvatar3.TabIndex = 7
        lbPrecioAvatar3.Text = "Label7"
        ' 
        ' txtSinopsisAvatar3
        ' 
        txtSinopsisAvatar3.Location = New Point(293, 227)
        txtSinopsisAvatar3.Multiline = True
        txtSinopsisAvatar3.Name = "txtSinopsisAvatar3"
        txtSinopsisAvatar3.ReadOnly = True
        txtSinopsisAvatar3.ScrollBars = ScrollBars.Vertical
        txtSinopsisAvatar3.Size = New Size(309, 34)
        txtSinopsisAvatar3.TabIndex = 8
        ' 
        ' btVolver
        ' 
        btVolver.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVolver.Location = New Point(499, 387)
        btVolver.Name = "btVolver"
        btVolver.Size = New Size(103, 47)
        btVolver.TabIndex = 29
        btVolver.Text = "V O L V E R"
        btVolver.UseVisualStyleBackColor = True
        ' 
        ' btVenderEntradas
        ' 
        btVenderEntradas.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVenderEntradas.Location = New Point(306, 304)
        btVenderEntradas.Name = "btVenderEntradas"
        btVenderEntradas.Size = New Size(282, 47)
        btVenderEntradas.TabIndex = 30
        btVenderEntradas.Text = "VENDER ENTRADAS"
        btVenderEntradas.UseVisualStyleBackColor = True
        ' 
        ' Avatar3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(631, 452)
        Controls.Add(btVenderEntradas)
        Controls.Add(btVolver)
        Controls.Add(txtSinopsisAvatar3)
        Controls.Add(lbPrecioAvatar3)
        Controls.Add(lbDuracionAvatar3)
        Controls.Add(lbPrecio)
        Controls.Add(lbDuracion)
        Controls.Add(lbSinopsis)
        Controls.Add(lbAnioEstrenoAvatar3)
        Controls.Add(lbTituloAvatar3)
        Controls.Add(pbAvatar3)
        Name = "Avatar3"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Avatar3"
        CType(pbAvatar3, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pbAvatar3 As PictureBox
    Friend WithEvents lbTituloAvatar3 As Label
    Friend WithEvents lbAnioEstrenoAvatar3 As Label
    Friend WithEvents lbSinopsis As Label
    Friend WithEvents lbDuracion As Label
    Friend WithEvents lbPrecio As Label
    Friend WithEvents lbDuracionAvatar3 As Label
    Friend WithEvents lbPrecioAvatar3 As Label
    Friend WithEvents txtSinopsisAvatar3 As TextBox
    Friend WithEvents btVolver As Button
    Friend WithEvents btVenderEntradas As Button
End Class
