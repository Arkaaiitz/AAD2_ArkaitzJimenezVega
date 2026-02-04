Public Class Idolos

    Public Sub Mostrar()

        Me.Show()

    End Sub


    Private peliculaActual As Peliculas

    Public Sub CargarDatos(pelicula As Peliculas)
        peliculaActual = pelicula

        lbTituloIdolos.Text = peliculaActual.TitPelicula
        lbAnioEstrenoIdolos.Text = peliculaActual.AnioEstreno.ToString()
        lbDuracionIdolos.Text = peliculaActual.Duracion.ToString() & " min"
        lbPrecioIdolos.Text = peliculaActual.PrecioEntradas.ToString("F2") & "€"

        txtSinopsisIdolos.Text = peliculaActual.Sinopsis

        pbIdolos.Load(peliculaActual.URlImagen)
    End Sub

    Private Sub btVolver_Click(sender As Object, e As EventArgs) Handles btVolver.Click
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub btVenderEntradas_Click(sender As Object, e As EventArgs) Handles btVenderEntradas.Click
        Dim ventaEntradas As New VentaEntradas()

        ventaEntradas.CargarPelicula(peliculaActual)

        ventaEntradas.Show()

        Me.Hide()
    End Sub
End Class