Imports System.Data.Odbc

Public Class ListadoClientes

    Public rutCliente As String
    Private Sub ListadoClientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        LoadDgvClientes()
    End Sub

    Private Sub LoadDgvClientes(Optional filter = "")
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = ""
                If filter = "" Then
                    sql = "SELECT CONCAT(Rut,'-',Dv) As Rut, RSocial FROM Clientes ORDER BY RSocial"
                Else
                    sql = $"SELECT CONCAT(Rut,'-',Dv) As Rut, RSocial FROM Clientes WHERE CONCAT(Rut,'-',Dv) LIKE '%{filter}%' OR RSocial LIKE '%{filter}%' ORDER BY RSocial"
                End If
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                DgvClientes.Rows.Clear()
                While reader.Read()
                    DgvClientes.Rows.Add(
                        reader("Rut").ToString,
                        reader("RSocial").ToString
                    )
                End While
                DgvClientes.ClearSelection()
            Catch ex As Exception
            End Try
        End Using
    End Sub

    Private Sub DgvClientes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvClientes.CellClick
        Dim Row = DgvClientes.CurrentRow()
        Dim rut = Row.Cells(0).Value()
        'Clientes.SelectedClient(rut)
        Me.rutCliente = rut
        Close()
    End Sub


    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub TxtBusqueda_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtBusqueda.KeyPress
        If e.KeyChar = Chr(13) Then
            LoadDgvClientes(TxtBusqueda.Text)
        End If
    End Sub

    Private Sub BtnBuscar_Click(sender As Object, e As EventArgs) Handles BtnBuscar.Click
        LoadDgvClientes(TxtBusqueda.Text)
    End Sub
End Class