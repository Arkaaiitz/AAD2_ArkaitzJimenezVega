Public Class Peliculas
    Public Property TitPelicula As String
    Public Property AnioEstreno As Integer
    Public Property Duracion As Integer
    Public Property Sinopsis As String
    Public Property URlImagen As String
    Public Property CantEntradasDisponibles As Integer
    Public Property PrecioEntradas As Decimal




    ' ===============================
    ' MÉTODOS DE VENTA DE ENTRADAS
    ' ===============================

    Public Function CalcularEntradas(cantEntradas As Integer) As String

        If cantEntradas > 10 Then
            Return "No se pueden comprar más de 10 entradas."
        End If

        If cantEntradas <= 0 Then
            Return "Debes seleccionar al menos una entrada."
        End If

        If cantEntradas <= Me.CantEntradasDisponibles Then
            Return "Se pueden comprar las entradas."
        Else
            Return $"No hay suficientes entradas. Solo quedan: {Me.CantEntradasDisponibles}" + " entradas disponibles."

        End If

    End Function

    Public Function VenderEntradas(cantEntradas As Integer) As String

        Dim resultado As String = CalcularEntradas(cantEntradas)

        If resultado = "Se pueden comprar las entradas." Then
            Me.CantEntradasDisponibles = Me.CantEntradasDisponibles - cantEntradas
        End If

        Return resultado

    End Function

End Class
