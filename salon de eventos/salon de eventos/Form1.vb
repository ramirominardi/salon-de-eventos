Public Class Form1

    Private reservaActual As Evento

    Private Sub btnConfirmarReserva_Click(sender As Object, e As EventArgs) Handles btnConfirmarReserva.Click
        Dim nombre As String = txtNombre.Text
        Dim invitados As Integer = CInt(txtInvitados.Text)
        Dim horas As Integer = CInt(txtHoras.Text)
        Dim incluyeMozos As Boolean = chkMozos.Checked
        Dim dia As String = "Sábado"


        If rbEvento.Checked Then
            reservaActual = New Evento(nombre, invitados, horas, dia, incluyeMozos)

        ElseIf rbCatering.Checked Then
            Dim menu As Char = If(rbBasico.Checked, "B"c, "P"c)
            reservaActual = New CATERING(nombre, invitados, horas, dia, incluyeMozos, menu)

        ElseIf rbFull.Checked Then
            Dim menu As Char = If(rbBasico.Checked, "B"c, "P"c)
            Dim animaciones As Integer = CInt(txtAnimaciones.Text)
            reservaActual = New Full(nombre, invitados, horas, dia, incluyeMozos, menu, animaciones)

        Else
            MsgBox("Debe seleccionar un Tipo de Reserva.")
            Return
        End If

        Dim valorTotal As Integer = reservaActual.Valor()

        Dim datosReserva As String = reservaActual.ObtenerDatosReserva()
        Dim itemFinal As String = $"{datosReserva}, PRECIO ${valorTotal.ToString("N0")}"

        lstReservas.Items.Add(itemFinal)

        LimpiarCampos()

    End Sub

    Private Sub LimpiarCampos()
        txtNombre.Clear()
        txtInvitados.Clear()
        txtHoras.Clear()
        chkMozos.Checked = False
        rbEvento.Checked = True
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    End Sub

    Private Sub rbPremium_CheckedChanged(sender As Object, e As EventArgs) Handles rbPremium.CheckedChanged

    End Sub
End Class
