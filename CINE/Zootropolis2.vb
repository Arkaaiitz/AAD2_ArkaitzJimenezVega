Public Class Zootropolis2

    Public Sub Mostrar()

        Me.Show()

    End Sub


    Private peliculaActual As Peliculas

    ' Método para cargar los datos de la película
    Public Sub CargarDatos(pelicula As Peliculas)
        peliculaActual = pelicula

        ' Labels
        lbTituloZootropolis2.Text = peliculaActual.TitPelicula
        lbAnioEstrenoZootropolis2.Text = peliculaActual.AnioEstreno.ToString()
        lbDuracionZootropolis2.Text = peliculaActual.Duracion.ToString() & " min"
        lbPrecioZootropolis2.Text = peliculaActual.PrecioEntradas.ToString("F2") & "€"

        ' TextBox
        txtSinopsisZootropolis2.Text = peliculaActual.Sinopsis

        ' Imagen en PictureBox
        pbZootropolis2.Load(peliculaActual.URlImagen)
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