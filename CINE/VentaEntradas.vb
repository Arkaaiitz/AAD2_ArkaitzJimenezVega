Imports System.IO

Public Class VentaEntradas

    Private peliculaActual As Peliculas

    Public Sub CargarPelicula(pelicula As Peliculas)
        peliculaActual = pelicula

        pbPelicula.Load(peliculaActual.URlImagen)
        lbTituloPelicula.Text = peliculaActual.TitPelicula
        lbCantidadDeEntradas.Text = $"Cantidad de entradas: "
        lbEntradasDisponibles.Text = $"Entradas disponibles: {peliculaActual.CantEntradasDisponibles}"
    End Sub

    Private Sub btVolver_Click(sender As Object, e As EventArgs) Handles btVolver.Click
        Form1.Show()
        Me.Close()
    End Sub

    Private Sub btComprarEntradas_Click(sender As Object, e As EventArgs) Handles btComprarEntradas.Click
        Dim cantidadEntradas As Integer = Convert.ToInt32(nudEntradas.Value)

        Dim resultado As String = peliculaActual.VenderEntradas(cantidadEntradas)

        If resultado = "Se pueden comprar las entradas." Then

            MessageBox.Show($"Has comprado {cantidadEntradas} entradas de '{peliculaActual.TitPelicula}'.", "Compra realizada", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Actualizar label
            lbEntradasDisponibles.Text = $"Entradas disponibles: {peliculaActual.CantEntradasDisponibles}"

            ' Guardar en fichero
            GuardarVentaEnFichero(peliculaActual, cantidadEntradas)

            ' Volver a la pantalla principal
            Form1.Show()
            Me.Hide()

        Else
            MessageBox.Show(resultado, "Error en la compra", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub


    Private Sub GuardarVentaEnFichero(pelicula As Peliculas, cantidadEntradas As Integer)
        Dim rutaFichero As String = My.Settings.rutaFichero

        Try
            Using sw As New StreamWriter(rutaFichero, True)
                sw.WriteLine("Película: " & pelicula.TitPelicula)
                sw.WriteLine("Año de estreno: " & pelicula.AnioEstreno)
                sw.WriteLine("Duración de la película: " & pelicula.Duracion & " min")
                sw.WriteLine("Precio por entrada: " & pelicula.PrecioEntradas.ToString("F2") & "€")
                sw.WriteLine("Entradas vendidas: " & cantidadEntradas)
                sw.WriteLine("Entradas disponibles: " & pelicula.CantEntradasDisponibles)
                sw.WriteLine("-------------------------------")
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al guardar el fichero: " & ex.Message, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class