Public Class CATERING

    Inherits Evento

    Public Const Valor_MenuBasico As Integer = 1500
    Public Const Valor_MenuPremium As Integer = 3000



    Private _menu As Char

    Public Property Menu As Char
        Get
            Return _menu
        End Get
        Set(value As Char)
            _menu = Char.ToUpper(value)
        End Set
    End Property




    Public Sub New(nombre As String, invitados As Integer, horas As Integer, dia As String, mozos As Boolean, menu As Char)

        MyBase.New(nombre, invitados, horas, dia, mozos)
        Me.Menu = menu
    End Sub


    Public Overrides Function Valor() As Integer

        Dim costoBase As Integer = MyBase.Valor()

        Dim costoCatering As Integer = 0
        If Me.Menu = "B" Then
            costoCatering = Me.CantInvitados * Valor_MenuBasico
        ElseIf Me.Menu = "P" Then
            costoCatering = Me.CantInvitados * Valor_MenuPremium
        End If

        Return costoBase + costoCatering
    End Function

End Class
