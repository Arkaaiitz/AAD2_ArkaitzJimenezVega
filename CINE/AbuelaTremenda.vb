Public Class AbuelaTremenda
    Public Sub Mostrar()

        Me.Show()

    End Sub


    Private peliculaActual As Peliculas

    Public Sub CargarDatos(pelicula As Peliculas)
        peliculaActual = pelicula

        lbTituloAbuelaTremenda.Text = peliculaActual.TitPelicula
        lbAnioEstrenoAbuelaTremenda.Text = peliculaActual.AnioEstreno.ToString()
        lbDuracionAbuelaTremenda.Text = peliculaActual.Duracion.ToString() & " min"
        lbPrecioAbuelaTremenda.Text = peliculaActual.PrecioEntradas.ToString("F2") & "€"

        txtSinopsisAbuelaTremenda.Text = peliculaActual.Sinopsis

        pbAbuelaTremenda.Load(peliculaActual.URlImagen)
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