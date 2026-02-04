Imports System.Net
Imports System.IO
Imports Newtonsoft.Json.Linq

Public Class Creditos
    Private Sub Creditos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarDatosGitHub()
    End Sub

    Public Sub CargarDatosGitHub()

        Dim urlGitHub As String = My.Settings.UrlGitHub

        Try
            Dim request As HttpWebRequest = CType(WebRequest.Create(urlGitHub), HttpWebRequest)
            request.UserAgent = "Cine"

            Dim response As HttpWebResponse = CType(request.GetResponse(), HttpWebResponse)
            Dim reader As New IO.StreamReader(response.GetResponseStream())
            Dim json As String = reader.ReadToEnd()

            Dim datos As JObject = JObject.Parse(json)


            lbNombre.Text = "Nombre del usuario: " & datos("login").ToString()
            lbRepositorios.Text = "Repositorios públicos: " & datos("public_repos").ToString()

            pbAvatar.Load(datos("avatar_url").ToString())

        Catch ex As Exception
            MessageBox.Show("Error al cargar los datos de GitHub", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub btVolver_Click(sender As Object, e As EventArgs) Handles btVolver.Click
        Form1.Show()
        Me.Hide()
    End Sub
End Class