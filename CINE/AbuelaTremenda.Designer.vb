<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AbuelaTremenda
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
        pbAbuelaTremenda = New PictureBox()
        txtSinopsisAbuelaTremenda = New TextBox()
        lbPrecioAbuelaTremenda = New Label()
        lbDuracionAbuelaTremenda = New Label()
        lbPrecio = New Label()
        lbDuracion = New Label()
        lbSinopsis = New Label()
        lbAnioEstrenoAbuelaTremenda = New Label()
        lbTituloAbuelaTremenda = New Label()
        btVolver = New Button()
        btVenderEntradas = New Button()
        CType(pbAbuelaTremenda, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pbAbuelaTremenda
        ' 
        pbAbuelaTremenda.Location = New Point(35, 48)
        pbAbuelaTremenda.Name = "pbAbuelaTremenda"
        pbAbuelaTremenda.Size = New Size(216, 272)
        pbAbuelaTremenda.SizeMode = PictureBoxSizeMode.StretchImage
        pbAbuelaTremenda.TabIndex = 35
        pbAbuelaTremenda.TabStop = False
        ' 
        ' txtSinopsisAbuelaTremenda
        ' 
        txtSinopsisAbuelaTremenda.Location = New Point(280, 223)
        txtSinopsisAbuelaTremenda.Multiline = True
        txtSinopsisAbuelaTremenda.Name = "txtSinopsisAbuelaTremenda"
        txtSinopsisAbuelaTremenda.ReadOnly = True
        txtSinopsisAbuelaTremenda.ScrollBars = ScrollBars.Vertical
        txtSinopsisAbuelaTremenda.Size = New Size(309, 34)
        txtSinopsisAbuelaTremenda.TabIndex = 34
        ' 
        ' lbPrecioAbuelaTremenda
        ' 
        lbPrecioAbuelaTremenda.AutoSize = True
        lbPrecioAbuelaTremenda.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbPrecioAbuelaTremenda.Location = New Point(141, 381)
        lbPrecioAbuelaTremenda.Name = "lbPrecioAbuelaTremenda"
        lbPrecioAbuelaTremenda.Size = New Size(57, 20)
        lbPrecioAbuelaTremenda.TabIndex = 33
        lbPrecioAbuelaTremenda.Text = "Label7"
        ' 
        ' lbDuracionAbuelaTremenda
        ' 
        lbDuracionAbuelaTremenda.AutoSize = True
        lbDuracionAbuelaTremenda.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbDuracionAbuelaTremenda.Location = New Point(141, 339)
        lbDuracionAbuelaTremenda.Name = "lbDuracionAbuelaTremenda"
        lbDuracionAbuelaTremenda.Size = New Size(57, 20)
        lbDuracionAbuelaTremenda.TabIndex = 32
        lbDuracionAbuelaTremenda.Text = "Label6"
        ' 
        ' lbPrecio
        ' 
        lbPrecio.AutoSize = True
        lbPrecio.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbPrecio.Location = New Point(35, 379)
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
        lbDuracion.Location = New Point(35, 337)
        lbDuracion.Name = "lbDuracion"
        lbDuracion.Size = New Size(87, 23)
        lbDuracion.TabIndex = 30
        lbDuracion.Text = "Duración:"
        ' 
        ' lbSinopsis
        ' 
        lbSinopsis.AutoSize = True
        lbSinopsis.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbSinopsis.Location = New Point(280, 184)
        lbSinopsis.Name = "lbSinopsis"
        lbSinopsis.Size = New Size(80, 23)
        lbSinopsis.TabIndex = 29
        lbSinopsis.Text = "Sinopsis:"
        ' 
        ' lbAnioEstrenoAbuelaTremenda
        ' 
        lbAnioEstrenoAbuelaTremenda.AutoSize = True
        lbAnioEstrenoAbuelaTremenda.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbAnioEstrenoAbuelaTremenda.Location = New Point(392, 109)
        lbAnioEstrenoAbuelaTremenda.Name = "lbAnioEstrenoAbuelaTremenda"
        lbAnioEstrenoAbuelaTremenda.Size = New Size(93, 35)
        lbAnioEstrenoAbuelaTremenda.TabIndex = 28
        lbAnioEstrenoAbuelaTremenda.Text = "Label2"
        ' 
        ' lbTituloAbuelaTremenda
        ' 
        lbTituloAbuelaTremenda.AutoSize = True
        lbTituloAbuelaTremenda.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbTituloAbuelaTremenda.Location = New Point(269, 59)
        lbTituloAbuelaTremenda.Name = "lbTituloAbuelaTremenda"
        lbTituloAbuelaTremenda.Size = New Size(136, 50)
        lbTituloAbuelaTremenda.TabIndex = 27
        lbTituloAbuelaTremenda.Text = "Label1"
        ' 
        ' btVolver
        ' 
        btVolver.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVolver.Location = New Point(498, 391)
        btVolver.Name = "btVolver"
        btVolver.Size = New Size(103, 47)
        btVolver.TabIndex = 36
        btVolver.Text = "V O L V E R"
        btVolver.UseVisualStyleBackColor = True
        ' 
        ' btVenderEntradas
        ' 
        btVenderEntradas.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVenderEntradas.Location = New Point(294, 298)
        btVenderEntradas.Name = "btVenderEntradas"
        btVenderEntradas.Size = New Size(282, 47)
        btVenderEntradas.TabIndex = 37
        btVenderEntradas.Text = "VENDER ENTRADAS"
        btVenderEntradas.UseVisualStyleBackColor = True
        ' 
        ' AbuelaTremenda
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(625, 450)
        Controls.Add(btVenderEntradas)
        Controls.Add(btVolver)
        Controls.Add(pbAbuelaTremenda)
        Controls.Add(txtSinopsisAbuelaTremenda)
        Controls.Add(lbPrecioAbuelaTremenda)
        Controls.Add(lbDuracionAbuelaTremenda)
        Controls.Add(lbPrecio)
        Controls.Add(lbDuracion)
        Controls.Add(lbSinopsis)
        Controls.Add(lbAnioEstrenoAbuelaTremenda)
        Controls.Add(lbTituloAbuelaTremenda)
        Name = "AbuelaTremenda"
        StartPosition = FormStartPosition.CenterScreen
        Text = "AbuelaTremenda"
        CType(pbAbuelaTremenda, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pbAbuelaTremenda As PictureBox
    Friend WithEvents txtSinopsisAbuelaTremenda As TextBox
    Friend WithEvents lbPrecioAbuelaTremenda As Label
    Friend WithEvents lbDuracionAbuelaTremenda As Label
    Friend WithEvents lbPrecio As Label
    Friend WithEvents lbDuracion As Label
    Friend WithEvents lbSinopsis As Label
    Friend WithEvents lbAnioEstrenoAbuelaTremenda As Label
    Friend WithEvents lbTituloAbuelaTremenda As Label
    Friend WithEvents btVolver As Button
    Friend WithEvents btVenderEntradas As Button
End Class
