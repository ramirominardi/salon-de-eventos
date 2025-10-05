<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        rbEvento = New RadioButton()
        rbFull = New RadioButton()
        rbCatering = New RadioButton()
        txtNombre = New TextBox()
        txtInvitados = New TextBox()
        txtHoras = New TextBox()
        chkMozos = New CheckBox()
        rbBasico = New RadioButton()
        rbPremium = New RadioButton()
        txtAnimaciones = New GroupBox()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        GroupBox1 = New GroupBox()
        GroupBox2 = New GroupBox()
        lstReservas = New ListView()
        btnConfirmarReserva = New Button()
        txtAnimaciones.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' rbEvento
        ' 
        rbEvento.AutoSize = True
        rbEvento.Location = New Point(16, 22)
        rbEvento.Name = "rbEvento"
        rbEvento.Size = New Size(61, 19)
        rbEvento.TabIndex = 0
        rbEvento.TabStop = True
        rbEvento.Text = "evento"
        rbEvento.UseVisualStyleBackColor = True
        ' 
        ' rbFull
        ' 
        rbFull.AutoSize = True
        rbFull.Location = New Point(16, 110)
        rbFull.Name = "rbFull"
        rbFull.Size = New Size(42, 19)
        rbFull.TabIndex = 1
        rbFull.TabStop = True
        rbFull.Text = "full"
        rbFull.UseVisualStyleBackColor = True
        ' 
        ' rbCatering
        ' 
        rbCatering.AutoSize = True
        rbCatering.Location = New Point(16, 62)
        rbCatering.Name = "rbCatering"
        rbCatering.Size = New Size(68, 19)
        rbCatering.TabIndex = 2
        rbCatering.TabStop = True
        rbCatering.Text = "catering"
        rbCatering.UseVisualStyleBackColor = True
        ' 
        ' txtNombre
        ' 
        txtNombre.Location = New Point(80, 22)
        txtNombre.Name = "txtNombre"
        txtNombre.Size = New Size(100, 23)
        txtNombre.TabIndex = 3
        ' 
        ' txtInvitados
        ' 
        txtInvitados.Location = New Point(80, 123)
        txtInvitados.Name = "txtInvitados"
        txtInvitados.Size = New Size(40, 23)
        txtInvitados.TabIndex = 4
        ' 
        ' txtHoras
        ' 
        txtHoras.Location = New Point(80, 71)
        txtHoras.Name = "txtHoras"
        txtHoras.Size = New Size(48, 23)
        txtHoras.TabIndex = 5
        ' 
        ' chkMozos
        ' 
        chkMozos.AutoSize = True
        chkMozos.Location = New Point(306, 53)
        chkMozos.Name = "chkMozos"
        chkMozos.Size = New Size(61, 19)
        chkMozos.TabIndex = 6
        chkMozos.Text = "mozos"
        chkMozos.UseVisualStyleBackColor = True
        ' 
        ' rbBasico
        ' 
        rbBasico.AutoSize = True
        rbBasico.Location = New Point(6, 22)
        rbBasico.Name = "rbBasico"
        rbBasico.Size = New Size(59, 19)
        rbBasico.TabIndex = 7
        rbBasico.TabStop = True
        rbBasico.Text = "basico"
        rbBasico.UseVisualStyleBackColor = True
        ' 
        ' rbPremium
        ' 
        rbPremium.AutoSize = True
        rbPremium.Location = New Point(6, 65)
        rbPremium.Name = "rbPremium"
        rbPremium.Size = New Size(74, 19)
        rbPremium.TabIndex = 8
        rbPremium.TabStop = True
        rbPremium.Text = "premium"
        rbPremium.UseVisualStyleBackColor = True
        ' 
        ' txtAnimaciones
        ' 
        txtAnimaciones.Controls.Add(Label3)
        txtAnimaciones.Controls.Add(Label2)
        txtAnimaciones.Controls.Add(Label1)
        txtAnimaciones.Controls.Add(txtNombre)
        txtAnimaciones.Controls.Add(chkMozos)
        txtAnimaciones.Controls.Add(txtInvitados)
        txtAnimaciones.Controls.Add(txtHoras)
        txtAnimaciones.Location = New Point(12, 12)
        txtAnimaciones.Name = "txtAnimaciones"
        txtAnimaciones.Size = New Size(419, 229)
        txtAnimaciones.TabIndex = 9
        txtAnimaciones.TabStop = False
        txtAnimaciones.Text = "full"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(9, 131)
        Label3.Name = "Label3"
        Label3.Size = New Size(58, 15)
        Label3.TabIndex = 9
        Label3.Text = "invitados:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(9, 75)
        Label2.Name = "Label2"
        Label2.Size = New Size(39, 15)
        Label2.TabIndex = 8
        Label2.Text = "horas:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(9, 30)
        Label1.Name = "Label1"
        Label1.Size = New Size(52, 15)
        Label1.TabIndex = 7
        Label1.Text = "nombre:"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(rbFull)
        GroupBox1.Controls.Add(rbCatering)
        GroupBox1.Controls.Add(rbEvento)
        GroupBox1.Location = New Point(437, 21)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(351, 137)
        GroupBox1.TabIndex = 10
        GroupBox1.TabStop = False
        GroupBox1.Text = "tipo de reserva"
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(rbBasico)
        GroupBox2.Controls.Add(rbPremium)
        GroupBox2.Location = New Point(437, 164)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(200, 100)
        GroupBox2.TabIndex = 11
        GroupBox2.TabStop = False
        GroupBox2.Text = "catering"
        ' 
        ' lstReservas
        ' 
        lstReservas.Location = New Point(12, 270)
        lstReservas.Name = "lstReservas"
        lstReservas.Size = New Size(566, 97)
        lstReservas.TabIndex = 13
        lstReservas.UseCompatibleStateImageBehavior = False
        ' 
        ' btnConfirmarReserva
        ' 
        btnConfirmarReserva.Location = New Point(629, 285)
        btnConfirmarReserva.Name = "btnConfirmarReserva"
        btnConfirmarReserva.Size = New Size(159, 82)
        btnConfirmarReserva.TabIndex = 14
        btnConfirmarReserva.Text = "Confirmar reserva"
        btnConfirmarReserva.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnConfirmarReserva)
        Controls.Add(lstReservas)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(txtAnimaciones)
        Name = "Form1"
        Text = "Form1"
        txtAnimaciones.ResumeLayout(False)
        txtAnimaciones.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Private WithEvents rbEvento As RadioButton
    Friend WithEvents rbFull As RadioButton
    Friend WithEvents rbCatering As RadioButton
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents txtInvitados As TextBox
    Friend WithEvents txtHoras As TextBox
    Friend WithEvents chkMozos As CheckBox
    Friend WithEvents rbBasico As RadioButton
    Friend WithEvents rbPremium As RadioButton
    Friend WithEvents txtAnimaciones As GroupBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents lstReservas As ListView
    Friend WithEvents btnConfirmarReserva As Button

End Class
