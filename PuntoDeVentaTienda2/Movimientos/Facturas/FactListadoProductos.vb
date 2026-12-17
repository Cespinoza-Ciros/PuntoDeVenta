Imports System.Data.Odbc

Public Class FactListadoProductos
    Private Sub FactListadoProductos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        FillDataGrid()
        LblCodArti.Text = ""
    End Sub

    Private Sub FillDataGrid(Optional filter = "")
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = ""
                If filter = "" Then
                    sql = $"SELECT Articulos.CodArti, Articulos.Descripcion, Departamentos.Descripcion As departamento, Articulos.CodBarra FROM Articulos
                    LEFT JOIN Departamentos ON Departamentos.CodDepto = Articulos.CodDepto AND Articulos.C10 = 'S'"
                Else
                    sql = $"SELECT Articulos.CodArti, Articulos.Descripcion, Departamentos.Descripcion As departamento, Articulos.CodBarra FROM Articulos
                    LEFT JOIN Departamentos ON Departamentos.CodDepto = Articulos.CodDepto WHERE Articulos.Descripcion LIKE '%{filter}%' OR Articulos.CodArti LIKE '%{filter}%' OR  Departamentos.Descripcion LIKE '%{filter}%' AND Articulos.C10 = 'S'"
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
        Dim cod = Row.Cells(0).Value() 'valor de la primera columna de la fila seleccionada, en este caso es el código del producto
        LblCodArti.Text = cod
        Close()
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub TxtBusquedaProducto_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtBusquedaProducto.KeyDown
        If e.KeyCode = Keys.Enter Then
            FillDataGrid(TxtBusquedaProducto.Text)
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        FillDataGrid(TxtBusquedaProducto.Text)
    End Sub
End Class