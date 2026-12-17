Public Class Mensaje
    Public PREGUNTA As String
    Public Titulo As String
    Public Tipomen As Integer
    Sub New(ByVal Tmensaje As String,ByRef Texto As String,ByRef TipoMensaje As Integer)

        InitializeComponent() 'es necesario que lleve esta linea

        Titulo = Tmensaje 'Titulo Alerta
        PREGUNTA = Texto 'Mensaje
        Tipomen = TipoMensaje ' 1 Solo Mensaje - 2 Error - 3 Alerta 
    End Sub
     Private Sub BtnConfirmar_Click(sender As Object, e As EventArgs) Handles BtnConfirmar.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Me.Close()
    End Sub

    Private Sub DialogEliminarProducto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToParent()
        Me.Text = Titulo
        Select Case Tipomen
            Case 1
                Icono.Image = My.Resources.Alertas_Success
                BtnCancelar.Visible = False
                BtnConfirmar.Text = "Aceptar"
            Case 2
                Icono.Image = My.Resources.Alertas_Error
                BtnCancelar.Visible = False
                BtnConfirmar.Text = "Aceptar"
            Case 3
                Icono.Image = My.Resources.Alertas_Alerta
        End Select
        LblPregunta.Text = PREGUNTA
    End Sub
End Class