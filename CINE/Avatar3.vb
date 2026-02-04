Public Class Avatar3


    Public Sub Mostrar()

        Me.Show()

    End Sub


    Private peliculaActual As Peliculas

    Public Sub CargarDatos(pelicula As Peliculas)
        peliculaActual = pelicula

        lbTituloAvatar3.Text = peliculaActual.TitPelicula
        lbAnioEstrenoAvatar3.Text = peliculaActual.AnioEstreno.ToString()
        lbDuracionAvatar3.Text = peliculaActual.Duracion.ToString() & " min"
        lbPrecioAvatar3.Text = peliculaActual.PrecioEntradas.ToString("F2") & "€"

        txtSinopsisAvatar3.Text = peliculaActual.Sinopsis

        pbAvatar3.Load(peliculaActual.URlImagen)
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