Imports Microsoft.Data.SqlClient
Imports System.Collections.Generic

Public Class Form1

    Private peliculas As New List(Of Peliculas)()
    Private peliculasArray() As PictureBox

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        peliculasArray = New PictureBox() {pbAvatar3, pbIdolos, pbZootropolis2, pbReturnToSilentHill, pbAbuelaTremenda}

        For pelicula As Integer = 0 To peliculasArray.Length - 1
            peliculasArray(pelicula).Image = Nothing
        Next

        Dim cadenaConexion As String = My.Settings.URLConexion
        Dim queryFotos As String = My.Settings.URLFotos

        Try
            Using conexion As New SqlConnection(cadenaConexion)
                conexion.Open()

                Dim consulta As New SqlCommand(queryFotos, conexion)
                Dim reader As SqlDataReader = consulta.ExecuteReader()

                peliculas.Clear()

                While reader.Read()
                    Dim pelicula As New Peliculas() With {
                        .TitPelicula = reader("TitPelicula").ToString(),
                        .AnioEstreno = Convert.ToInt32(reader("AnioEstreno")),
                        .Duracion = Convert.ToInt32(reader("Duracion")),
                        .Sinopsis = reader("Sinopsis").ToString(),
                        .URlImagen = reader("UrlImagen").ToString(),
                        .CantEntradasDisponibles = Convert.ToInt32(reader("CantEntradasDisponibles")),
                        .precioEntradas = Convert.ToDecimal(reader("PrecioEntrada"))
                    }
                    peliculas.Add(pelicula)
                End While
            End Using

            For pelicula As Integer = 0 To peliculasArray.Length - 1
                peliculasArray(pelicula).Load(peliculas(pelicula).URlImagen)
            Next

            MessageBox.Show($"Se cargaron las {peliculas.Count} películas correctamente.", "Cargado correctamente", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error al conectar con la base de datos: " & ex.Message)
        End Try
    End Sub

    Private Sub pbAvatar3_Click(sender As Object, e As EventArgs) Handles pbAvatar3.Click

        Dim cargarDatosAvatar3 As New Avatar3()

        cargarDatosAvatar3.CargarDatos(peliculas(0))

        cargarDatosAvatar3.Mostrar()



        Me.Hide()

    End Sub

    Private Sub pbIdolos_Click(sender As Object, e As EventArgs) Handles pbIdolos.Click

        Dim cargarDatosIdolos As New Idolos()

        cargarDatosIdolos.CargarDatos(peliculas(1))

        cargarDatosIdolos.Mostrar()

        Me.Hide()
    End Sub

    Private Sub pbZootropolis2_Click(sender As Object, e As EventArgs) Handles pbZootropolis2.Click

        Dim cargarDatosZootropolis2 As New Zootropolis2()

        cargarDatosZootropolis2.CargarDatos(peliculas(2))

        cargarDatosZootropolis2.Mostrar()

        Me.Hide()
    End Sub

    Private Sub pbReturnToSilentHill_Click(sender As Object, e As EventArgs) Handles pbReturnToSilentHill.Click

        Dim cargarDatosReturnToSilentHill As New ReturnToSilentHill()

        cargarDatosReturnToSilentHill.CargarDatos(peliculas(3))

        cargarDatosReturnToSilentHill.Mostrar()

        Me.Hide()

    End Sub

    Private Sub pbAbuelaTremenda_Click(sender As Object, e As EventArgs) Handles pbAbuelaTremenda.Click

        Dim cargarDatosAbuelaTremenda As New AbuelaTremenda()

        cargarDatosAbuelaTremenda.CargarDatos(peliculas(4))

        cargarDatosAbuelaTremenda.Mostrar()

        Me.Hide()

    End Sub

    Private Sub btSalir_Click(sender As Object, e As EventArgs) Handles btSalir.Click
        Me.Close()
    End Sub

    Private Sub btCreditos_Click(sender As Object, e As EventArgs) Handles btCreditos.Click
        Dim CargarCreditos As New Creditos()

        CargarCreditos.CargarDatosGitHub()

        CargarCreditos.Show()

        Me.Hide()

    End Sub
End Class
