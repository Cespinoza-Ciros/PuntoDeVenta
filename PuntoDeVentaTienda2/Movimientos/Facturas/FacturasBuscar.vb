Imports System.Data.Odbc

Public Class FacturasBuscar
    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub BuscarFactura_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        TxtCodigoFactura.Select()
    End Sub

    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        BuscaFactura()
    End Sub

    Private Sub TxtCodigoFactura_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtCodigoFactura.KeyDown
        If e.KeyCode = Keys.Enter Then
            BuscaFactura()
        End If
    End Sub

    Private Sub BuscaFactura()
        Close()
    End Sub
End Class