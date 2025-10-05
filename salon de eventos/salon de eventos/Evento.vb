Public Class Evento

    Public Const Valor_Hora As Integer = 10000
    Public Const Valor_Mozo As Integer = 2000


    Private _nombre As String
    Private _cantInvitados As Integer
    Private _cantHoras As Integer
    Private _dia As String
    Private _incluyeMozos As Boolean


    Public Property Nombre As String
        Get
            Return _nombre
        End Get
        Set(value As String)
            _nombre = value
        End Set
    End Property

    Public Property CantInvitados As Integer
        Get
            Return _cantInvitados
        End Get
        Set(value As Integer)
            _cantInvitados = value
        End Set
    End Property

    Public Property CantHoras As Integer
        Get
            Return _cantHoras
        End Get
        Set(value As Integer)
            _cantHoras = value
        End Set
    End Property

    Public Property Dia As String
        Get
            Return _dia
        End Get
        Set(value As String)
            _dia = value
        End Set
    End Property

    Public Property IncluyeMozos As Boolean
        Get
            Return _incluyeMozos
        End Get
        Set(value As Boolean)
            _incluyeMozos = value
        End Set
    End Property


    Public Sub New(nombre As String, invitados As Integer, horas As Integer, dia As String, mozos As Boolean)
        Me.Nombre = nombre
        Me.CantInvitados = invitados
        Me.CantHoras = horas
        Me.Dia = dia
        Me.IncluyeMozos = mozos
    End Sub


    Public Overridable Function Valor() As Integer
        Dim costoSalon As Integer = Me.CantHoras * Valor_Hora
        Dim costoMozos As Integer = 0

        If Me.IncluyeMozos Then

            Dim cantMozos As Integer = CInt(Math.Ceiling(Me.CantInvitados / 20.0))
            costoMozos = cantMozos * Valor_Mozo
        End If

        Return costoSalon + costoMozos
    End Function

    Public Function ObtenerDatosReserva() As String
        Dim mozosTxt As String = If(Me.IncluyeMozos, "Sí", "No")
        Return $"Nombre: {Me.Nombre}, Invitados: {Me.CantInvitados}, Horas: {Me.CantHoras}, Día: {Me.Dia}, Mozos: {mozosTxt}"
    End Function

End Class



