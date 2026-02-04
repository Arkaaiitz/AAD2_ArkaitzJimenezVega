<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class VentaEntradas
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
        pbPelicula = New PictureBox()
        btVolver = New Button()
        lbEntradasDisponibles = New Label()
        lbTituloPelicula = New Label()
        btComprarEntradas = New Button()
        nudEntradas = New NumericUpDown()
        lbCantidadDeEntradas = New Label()
        CType(pbPelicula, ComponentModel.ISupportInitialize).BeginInit()
        CType(nudEntradas, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pbPelicula
        ' 
        pbPelicula.Location = New Point(41, 48)
        pbPelicula.Name = "pbPelicula"
        pbPelicula.Size = New Size(189, 271)
        pbPelicula.TabIndex = 0
        pbPelicula.TabStop = False
        ' 
        ' btVolver
        ' 
        btVolver.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVolver.Location = New Point(450, 325)
        btVolver.Name = "btVolver"
        btVolver.Size = New Size(147, 47)
        btVolver.TabIndex = 30
        btVolver.Text = "V O L V E R"
        btVolver.UseVisualStyleBackColor = True
        ' 
        ' lbEntradasDisponibles
        ' 
        lbEntradasDisponibles.AutoSize = True
        lbEntradasDisponibles.Font = New Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbEntradasDisponibles.Location = New Point(41, 331)
        lbEntradasDisponibles.Name = "lbEntradasDisponibles"
        lbEntradasDisponibles.Size = New Size(76, 28)
        lbEntradasDisponibles.TabIndex = 29
        lbEntradasDisponibles.Text = "Label3"
        ' 
        ' lbTituloPelicula
        ' 
        lbTituloPelicula.AutoSize = True
        lbTituloPelicula.Font = New Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbTituloPelicula.Location = New Point(251, 57)
        lbTituloPelicula.Name = "lbTituloPelicula"
        lbTituloPelicula.Size = New Size(136, 50)
        lbTituloPelicula.TabIndex = 28
        lbTituloPelicula.Text = "Label1"
        ' 
        ' btComprarEntradas
        ' 
        btComprarEntradas.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btComprarEntradas.Location = New Point(268, 272)
        btComprarEntradas.Name = "btComprarEntradas"
        btComprarEntradas.Size = New Size(260, 47)
        btComprarEntradas.TabIndex = 31
        btComprarEntradas.Text = "C O M P R A R"
        btComprarEntradas.UseVisualStyleBackColor = True
        ' 
        ' nudEntradas
        ' 
        nudEntradas.Location = New Point(302, 180)
        nudEntradas.Name = "nudEntradas"
        nudEntradas.Size = New Size(200, 27)
        nudEntradas.TabIndex = 32
        ' 
        ' lbCantidadDeEntradas
        ' 
        lbCantidadDeEntradas.AutoSize = True
        lbCantidadDeEntradas.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbCantidadDeEntradas.Location = New Point(302, 134)
        lbCantidadDeEntradas.Name = "lbCantidadDeEntradas"
        lbCantidadDeEntradas.Size = New Size(63, 23)
        lbCantidadDeEntradas.TabIndex = 33
        lbCantidadDeEntradas.Text = "Label4"
        ' 
        ' VentaEntradas
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(609, 376)
        Controls.Add(lbCantidadDeEntradas)
        Controls.Add(nudEntradas)
        Controls.Add(btComprarEntradas)
        Controls.Add(btVolver)
        Controls.Add(lbEntradasDisponibles)
        Controls.Add(lbTituloPelicula)
        Controls.Add(pbPelicula)
        Name = "VentaEntradas"
        StartPosition = FormStartPosition.CenterScreen
        Text = "VentaEntradas"
        CType(pbPelicula, ComponentModel.ISupportInitialize).EndInit()
        CType(nudEntradas, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pbPelicula As PictureBox
    Friend WithEvents btVolver As Button
    Friend WithEvents lbEntradasDisponibles As Label
    Friend WithEvents lbTituloPelicula As Label
    Friend WithEvents btComprarEntradas As Button
    Friend WithEvents nudEntradas As NumericUpDown
    Friend WithEvents lbCantidadDeEntradas As Label
End Class
