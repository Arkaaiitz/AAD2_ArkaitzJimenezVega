Public Class ReturnToSilentHill
    Public Sub Mostrar()

        Me.Show()

    End Sub


    Private peliculaActual As Peliculas

    ' Método para cargar los datos de la película
    Public Sub CargarDatos(pelicula As Peliculas)
        peliculaActual = pelicula

        ' Labels
        lbTituloReturnToSilentHill.Text = peliculaActual.TitPelicula
        lbAnioEstrenoReturnToSilentHill.Text = peliculaActual.AnioEstreno.ToString()
        lbDuracionReturnToSilentHill.Text = peliculaActual.Duracion.ToString() & " min"
        lbPrecioReturnToSilentHill.Text = peliculaActual.PrecioEntradas.ToString("F2") & "€"

        ' TextBox
        txtSinopsisReturnToSilentHill.Text = peliculaActual.Sinopsis

        ' Imagen en PictureBox
        pbReturnToSilentHill.Load(peliculaActual.URlImagen)
    End Sub

    Private Sub btVolver_Click(sender As Object, e As EventArgs) Handles btVolver.Click
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub btVenderEntradas_Click(sender As Object, e As EventArgs) Handles btVenderEntradas.Click

        ' Crear el formulario de venta de entradas
        Dim ventaEntradas As New VentaEntradas()

        ' Pasar la película que se está mostrando en Avatar3
        ventaEntradas.CargarPelicula(peliculaActual)

        ' Mostrar el formulario de venta
        ventaEntradas.Show()

        Me.Hide()

    End Sub
End Class