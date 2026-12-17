Imports System.Data.Odbc

Public Class ListadoProductosFacturas
    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub Listado_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        FillDataGrid()
    End Sub

    Private Sub FillDataGrid(Optional filter = "")
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = ""
                If filter = "" Then
                    sql = $"SELECT Articulos.CodArti, Articulos.Descripcion, Departamentos.Descripcion As departamento, Articulos.CodBarra FROM Articulos
                    LEFT JOIN Departamentos ON Departamentos.CodDepto = Articulos.CodDepto"
                Else
                    sql = $"SELECT Articulos.CodArti, Articulos.Descripcion, Departamentos.Descripcion As departamento, Articulos.CodBarra FROM Articulos
                    LEFT JOIN Departamentos ON Departamentos.CodDepto = Articulos.CodDepto WHERE Articulos.Descripcion LIKE '%{filter}%' OR Articulos.CodArti LIKE '%{filter}%' OR  Departamentos.Descripcion LIKE '%{filter}%'"
                End If
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                DgvProductos.Rows.Clear()
                While reader.Read()
                    DgvProductos.Rows.Add(
                        reader("CodArti").ToString,
                        reader("Descripcion").ToString,
                        reader("departamento").ToString,
                        reader("Codbarra").ToString
                    )
                End While
                DgvProductos.ClearSelection()
            Catch ex As Exception
            End Try
        End Using
    End Sub

    Private Sub DgvProductos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvProductos.CellClick
        Dim Row = DgvProductos.CurrentRow()
        Dim a = Row.Cells(0).Value() 'valor de la primera columna de la fila seleccionada, en este caso es el código del producto
        Productos.FillFieldsByCod(a)
        Productos.FillDatagridCodigosBarra(a)
        Close()
    End Sub

    Private Sub TxtBusquedaProducto_KeyUp(sender As Object, e As KeyEventArgs) Handles TxtBusquedaProducto.KeyUp
        If TxtBusquedaProducto.Text <> "" Then
            FillDataGrid(TxtBusquedaProducto.Text)
        Else
            FillDataGrid()
        End If
    End Sub
End Class