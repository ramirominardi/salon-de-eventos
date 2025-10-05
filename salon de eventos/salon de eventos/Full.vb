Public Class Full

    Inherits CATERING


    Public Const Valor_Animacion As Integer = 5000



    Private _animaciones As Integer

    Public Property Animaciones As Integer
        Get
            Return _animaciones
        End Get
        Set(value As Integer)
            _animaciones = value
        End Set
    End Property

    Public Sub New(nombre As String, invitados As Integer, horas As Integer, dia As String, mozos As Boolean, menu As Char, animaciones As Integer)
        MyBase.New(nombre, invitados, horas, dia, mozos, menu)
        Me.Animaciones = animaciones
    End Sub

    Public Overrides Function Valor() As Integer

        Dim costoCateringBase As Integer = MyBase.Valor()

        Dim costoAnimaciones As Integer = Me.Animaciones * Valor_Animacion

        Return costoCateringBase + costoAnimaciones
    End Function

End Class

