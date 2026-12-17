Public Class SeleccionarFecha
    Private FECHASELECT As String
    Public Fecha As TextBox

    Private Sub SeleccionarFecha_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToParent()
        MnthFecha.ShowToday = True
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Close()
    End Sub

    Private Sub MnthFecha_DateSelected(sender As Object, e As DateRangeEventArgs) Handles MnthFecha.DateSelected
        FECHASELECT = e.Start.ToShortDateString
    End Sub

    Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
        Fecha.Text = FECHASELECT
        Close()
    End Sub
End Class