Public Class DialogOK

    Public PREGUNTA As String

    Private Sub BtnConfirmar_Click(sender As Object, e As EventArgs) Handles BtnConfirmar.Click
        Me.DialogResult = System.Windows.Forms.DialogResult.OK
        Me.Close()
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Me.Close()
    End Sub

    Private Sub DialogEliminarProducto_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BackColor = ColorSurface
        Panel1.BackColor = ColorSurface
        ApplyTheme(Me)
        LblPregunta.Font = New Font("Segoe UI", 12.0F, FontStyle.Regular)
        LblPregunta.ForeColor = ColorTextPrimary
        LblPregunta.BackColor = ColorSurface
        CenterToParent()
        LblPregunta.Text = PREGUNTA
    End Sub
End Class