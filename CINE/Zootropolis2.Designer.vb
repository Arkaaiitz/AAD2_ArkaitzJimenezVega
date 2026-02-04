<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Zootropolis2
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
        pbZootropolis2 = New PictureBox()
        txtSinopsisZootropolis2 = New TextBox()
        lbPrecioZootropolis2 = New Label()
        lbDuracionZootropolis2 = New Label()
        lbPrecio = New Label()
        lbDuracion = New Label()
        lbSinopsis = New Label()
        lbAnioEstrenoZootropolis2 = New Label()
        lbTituloZootropolis2 = New Label()
        btVolver = New Button()
        btVenderEntradas = New Button()
        CType(pbZootropolis2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pbZootropolis2
        ' 
        pbZootropolis2.Location = New Point(37, 48)
        pbZootropolis2.Name = "pbZootropolis2"
        pbZootropolis2.Size = New Size(216, 272)
        pbZootropolis2.SizeMode = PictureBoxSizeMode.StretchImage
        pbZootropolis2.TabIndex = 26
        pbZootropolis2.TabStop = False
        ' 
        ' txtSinopsisZootropolis2
        ' 
        txtSinopsisZootropolis2.Location = New Point(282, 223)
        txtSinopsisZootropolis2.Multiline = True
        txtSinopsisZootropolis2.Name = "txtSinopsisZootropolis2"
        txtSinopsisZootropolis2.ReadOnly = True
        txtSinopsisZootropolis2.ScrollBars = ScrollBars.Vertical
        txtSinopsisZootropolis2.Size = New Size(309, 34)
        txtSinopsisZootropolis2.TabIndex = 25
        ' 
        ' lbPrecioZootropolis2
        ' 
        lbPrecioZootropolis2.AutoSize = True
        lbPrecioZootropolis2.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbPrecioZootropolis2.Location = New Point(143, 381)
        lbPrecioZootropolis2.Name = "lbPrecioZootropolis2"
        lbPrecioZootropolis2.Size = New Size(57, 20)
        lbPrecioZootropolis2.TabIndex = 24
        lbPrecioZootropolis2.Text = "Label7"
        ' 
        ' lbDuracionZootropolis2
        ' 
        lbDuracionZootropolis2.AutoSize = True
        lbDuracionZootropolis2.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbDuracionZootropolis2.Location = New Point(143, 339)
        lbDuracionZootropolis2.Name = "lbDuracionZootropolis2"
        lbDuracionZootropolis2.Size = New Size(57, 20)
        lbDuracionZootropolis2.TabIndex = 23
        lbDuracionZootropolis2.Text = "Label6"
        ' 
        ' lbPrecio
        ' 
        lbPrecio.AutoSize = True
        lbPrecio.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbPrecio.Location = New Point(37, 379)
        lbPrecio.Name = "lbPrecio"
        lbPrecio.Size = New Size(64, 23)
        lbPrecio.TabIndex = 22
        lbPrecio.Text = "Precio:"
        ' 
        ' lbDuracion
        ' 
        lbDuracion.AutoSize = True
        lbDuracion.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbDuracion.ForeColor = SystemColors.ControlText
        lbDuracion.Location = New Point(37, 337)
        lbDuracion.Name = "lbDuracion"
        lbDuracion.Size = New Size(87, 23)
        lbDuracion.TabIndex = 21
        lbDuracion.Text = "Duración:"
        ' 
        ' lbSinopsis
        ' 
        lbSinopsis.AutoSize = True
        lbSinopsis.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbSinopsis.Location = New Point(282, 184)
        lbSinopsis.Name = "lbSinopsis"
        lbSinopsis.Size = New Size(80, 23)
        lbSinopsis.TabIndex = 20
        lbSinopsis.Text = "Sinopsis:"
        ' 
        ' lbAnioEstrenoZootropolis2
        ' 
        lbAnioEstrenoZootropolis2.AutoSize = True
        lbAnioEstrenoZootropolis2.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lbAnioEstrenoZootropolis2.Location = New Point(418, 98)
        lbAnioEstrenoZootropolis2.Name = "lbAnioEstrenoZootropolis2"
        lbAnioEstrenoZootropolis2.Size = New Size(93, 35)
        lbAnioEstrenoZootropolis2.TabIndex = 19
        lbAnioEstrenoZootropolis2.Text = "Label2"
        ' 
        ' lbTituloZootropolis2
        ' 
        lbTituloZootropolis2.AutoSize = True
        lbTituloZootropolis2.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbTituloZootropolis2.Location = New Point(332, 48)
        lbTituloZootropolis2.Name = "lbTituloZootropolis2"
        lbTituloZootropolis2.Size = New Size(136, 50)
        lbTituloZootropolis2.TabIndex = 18
        lbTituloZootropolis2.Text = "Label1"
        ' 
        ' btVolver
        ' 
        btVolver.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVolver.Location = New Point(488, 378)
        btVolver.Name = "btVolver"
        btVolver.Size = New Size(103, 47)
        btVolver.TabIndex = 27
        btVolver.Text = "V O L V E R"
        btVolver.UseVisualStyleBackColor = True
        ' 
        ' btVenderEntradas
        ' 
        btVenderEntradas.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVenderEntradas.Location = New Point(291, 293)
        btVenderEntradas.Name = "btVenderEntradas"
        btVenderEntradas.Size = New Size(282, 47)
        btVenderEntradas.TabIndex = 31
        btVenderEntradas.Text = "VENDER ENTRADAS"
        btVenderEntradas.UseVisualStyleBackColor = True
        ' 
        ' Zootropolis2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(628, 450)
        Controls.Add(btVenderEntradas)
        Controls.Add(btVolver)
        Controls.Add(pbZootropolis2)
        Controls.Add(txtSinopsisZootropolis2)
        Controls.Add(lbPrecioZootropolis2)
        Controls.Add(lbDuracionZootropolis2)
        Controls.Add(lbPrecio)
        Controls.Add(lbDuracion)
        Controls.Add(lbSinopsis)
        Controls.Add(lbAnioEstrenoZootropolis2)
        Controls.Add(lbTituloZootropolis2)
        Name = "Zootropolis2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Zootropolis2"
        CType(pbZootropolis2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pbZootropolis2 As PictureBox
    Friend WithEvents txtSinopsisZootropolis2 As TextBox
    Friend WithEvents lbPrecioZootropolis2 As Label
    Friend WithEvents lbDuracionZootropolis2 As Label
    Friend WithEvents lbPrecio As Label
    Friend WithEvents lbDuracion As Label
    Friend WithEvents lbSinopsis As Label
    Friend WithEvents lbAnioEstrenoZootropolis2 As Label
    Friend WithEvents lbTituloZootropolis2 As Label
    Friend WithEvents btVolver As Button
    Friend WithEvents btVenderEntradas As Button
End Class
