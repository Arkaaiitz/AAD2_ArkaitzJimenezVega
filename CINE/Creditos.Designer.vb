<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Creditos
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
        pbAvatar = New PictureBox()
        lbNombre = New Label()
        lbRepositorios = New Label()
        btVolver = New Button()
        CType(pbAvatar, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' pbAvatar
        ' 
        pbAvatar.Location = New Point(30, 38)
        pbAvatar.Name = "pbAvatar"
        pbAvatar.Size = New Size(212, 244)
        pbAvatar.SizeMode = PictureBoxSizeMode.StretchImage
        pbAvatar.TabIndex = 0
        pbAvatar.TabStop = False
        ' 
        ' lbNombre
        ' 
        lbNombre.AutoSize = True
        lbNombre.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbNombre.Location = New Point(272, 70)
        lbNombre.Name = "lbNombre"
        lbNombre.Size = New Size(63, 23)
        lbNombre.TabIndex = 1
        lbNombre.Text = "Label1"
        ' 
        ' lbRepositorios
        ' 
        lbRepositorios.AutoSize = True
        lbRepositorios.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbRepositorios.Location = New Point(272, 141)
        lbRepositorios.Name = "lbRepositorios"
        lbRepositorios.Size = New Size(63, 23)
        lbRepositorios.TabIndex = 2
        lbRepositorios.Text = "Label2"
        ' 
        ' btVolver
        ' 
        btVolver.Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btVolver.Location = New Point(311, 263)
        btVolver.Name = "btVolver"
        btVolver.Size = New Size(223, 47)
        btVolver.TabIndex = 31
        btVolver.Text = "V O L V E R"
        btVolver.UseVisualStyleBackColor = True
        ' 
        ' Creditos
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(629, 331)
        Controls.Add(btVolver)
        Controls.Add(lbRepositorios)
        Controls.Add(lbNombre)
        Controls.Add(pbAvatar)
        Name = "Creditos"
        Text = "Creditos"
        CType(pbAvatar, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents pbAvatar As PictureBox
    Friend WithEvents lbNombre As Label
    Friend WithEvents lbRepositorios As Label
    Friend WithEvents btVolver As Button
End Class
