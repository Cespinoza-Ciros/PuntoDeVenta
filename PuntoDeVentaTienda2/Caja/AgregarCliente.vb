Imports System.Data.Odbc
Imports System.Windows.Forms.TextBox
Public Class AgregarCliente
    Private Sub AgregarCliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        LoadClientesEnDgv()
    End Sub

    Public FROM_FORMAPAGO = False
    Public dtCliente As New DataTable
    


    Private Sub LoadClientesEnDgv(Optional filtro As String = "")
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = "SELECT Rut AS idrut, CONCAT(Rut,'-', Dv) AS RUT, RSocial FROM Clientes"
                If filtro <> "" Then
                    sql = sql + $" WHERE Rut LIKE '%{filtro}%' OR RSocial LIKE '%{filtro}%'"
                End If
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                DgvClientes.Rows.Clear()
                While reader.Read
                    DgvClientes.Rows.Add(
                        reader("idrut").ToString,
                        reader("RUT").ToString,
                        reader("RSocial").ToString
                    )
                End While
            Catch ex As Exception
                RegistrarLog(ex.Message, "AgregarCliente", "LoadClientesEnDgv")
            End Try
        End Using
    End Sub

    Private Sub SetDtCliente(Optional filtro As String = "")
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = "SELECT TOP 1 Rut AS idrut, Rut, RSocial FROM Clientes "
                If filtro <> "" Then
                    sql = sql + $"WHERE Rut LIKE '%{filtro}%' OR CONCAT(Rut,'-', Dv) = '{filtro}' OR RSocial LIKE '%{filtro}%'"
                End If
                mycon.Open()
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                adapter.Fill(Me.dtCliente)
            Catch ex As Exception
            End Try
        End Using
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Close()
    End Sub

    Private Sub DgvClientes_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvClientes.CellClick
        Dim Row = DgvClientes.CurrentRow()
        LblClienteRut.Text = Row.Cells(1).Value()
        LblClienteRSocial.Text = Row.Cells(2).Value()
    End Sub

    Private Sub TxtBusqueda_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtBusqueda.KeyDown
        LoadClientesEnDgv(TxtBusqueda.Text)
    End Sub

    Private Sub BtnRegistrar_Click(sender As Object, e As EventArgs) Handles BtnSeleccionar.Click
        If FROM_FORMAPAGO = True Then
            SetDtCliente(LblClienteRut.Text)
            Close()
        End If
        Caja.LblRutClienteSeleccionado.Text = LblClienteRut.Text
        Caja.LblRSClienteSeleccionado.Text = LblClienteRSocial.Text
        MsgBox("Cliente seleccionado correctamente", vbOKOnly, "Sistema Cajero")
        CajeroOpciones.Close()
        Close()
    End Sub

    Private Sub DgvClientes_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvClientes.CellDoubleClick
        
        If e.RowIndex = -1 Then
            Exit Sub
        End If
        Dim row As DataGridViewRow = DgvClientes.Rows(e.RowIndex)
        Dim rsp = MsgBox("¿Quiere seleccinar el cliente '" & row.Cells("rsocial").Value & "'?", vbYesNo, "Sistema Cajero")
        If rsp = vbYes Then
            MsgBox("Cliente seleccionado")
            If FROM_FORMAPAGO = True Then
                SetDtCliente(row.Cells("rut").Value)
                Close()
            End If
            Caja.LblRutClienteSeleccionado.Text = row.Cells("rut").Value
            Caja.LblRSClienteSeleccionado.Text = row.Cells("rsocial").Value
            CajeroOpciones.Close()
            Caja.BtnCambiarClienteSeleccionado.Visible = True
            Caja.BtnQuitarClienteSeleccionado.Visible = True
            Close()
        End If
    End Sub

    Private Sub BtnCambiarClienteSeleccionado_Click(sender As Object, e As EventArgs) Handles BtnCambiarClienteSeleccionado.Click
        LoadClientesEnDgv(TxtBusqueda.Text)
    End Sub

End Class