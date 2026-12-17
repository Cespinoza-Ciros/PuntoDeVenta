Imports System.Data.Odbc

Public Class Compuestos
    Private Sub Compuestos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        LoadDgvProductos()
        LoadDgvProductosAgregados()
    End Sub

    Private Sub LoadDgvProductos(Optional filter = "")
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = ""
            If filter = "" Then
                sql = "SELECT CodArti, Descripcion FROM Articulos"
            Else
                sql = $"SELECT CodArti, Descripcion FROM Articulos WHERE CodArti LIKE '%{filter}%' OR Descripcion LIKE '%{filter}%'"
            End If
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            DgvProductos.Rows.Clear()
            While reader.Read()
                DgvProductos.Rows.Add(
                        reader("CodArti").ToString,
                        reader("Descripcion").ToString
                    )
            End While
            DgvProductos.ClearSelection()
        End Using
    End Sub

    Private Sub LoadDgvProductosAgregados()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim codigo = Productos.TxtCodigo.Text
            Dim sql = $"SELECT Articulos.CodArti, Articulos.Descripcion, Compuesto.Cantidad FROM Compuesto 
                        LEFT JOIN Articulos ON Articulos.CodArti = Compuesto.Codigo
                        WHERE Compuesto.CodArti = {codigo}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            DgvProductosRegistrados.Rows.Clear()
            While reader.Read()
                DgvProductosRegistrados.Rows.Add(
                        reader("CodArti").ToString,
                        reader("Descripcion").ToString,
                        reader("Cantidad").ToString
                )
            End While
            DgvProductosRegistrados.ClearSelection()
        End Using
    End Sub

    Private Sub TxtCompuestoBusqueda_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCompuestoBusqueda.KeyPress
        If e.KeyChar = Chr(13) Then
            If TxtCompuestoBusqueda.Text <> "" Then
                LoadDgvProductos(TxtCompuestoBusqueda.Text)
            Else
                LoadDgvProductos()
            End If
        End If
    End Sub

    Private Sub BtnCompuestosCerrar_Click(sender As Object, e As EventArgs) Handles BtnCompuestosCerrar.Click
        Close()
    End Sub

    Private Sub DgvProductos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvProductos.CellClick
        Dim Row = DgvProductos.CurrentRow()
        TxtCodigo.Text = Row.Cells(0).Value()
        TxtDescripcion.Text = Row.Cells(1).Value()
    End Sub

    Private Sub RegistrarProducto()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim codigoArticulo = Productos.TxtCodigo.Text
            Dim codigo = TxtCodigo.Text
            Dim cantidad = TxtCantidad.Text
            Dim sql = $"INSERT INTO Compuesto(CodArti, Tipo, Codigo, Cantidad, Ponderado) VALUES('{codigoArticulo}', 'A', '{codigo}', '{cantidad}', '1')"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub BtnAgregar_DoubleClick(sender As Object, e As EventArgs) Handles BtnAgregar.DoubleClick
        RegistrarProducto()
        LoadDgvProductosAgregados()
    End Sub

    Private Sub DgvProductosRegistrados_DoubleClick(sender As Object, e As EventArgs) Handles DgvProductosRegistrados.DoubleClick
        Dim response = MsgBox("¿Seguro que desea quitar este producto?", vbYesNo, "Atención")
        If response = vbYes Then
            Using mycon As New OdbcConnection(myStringConnection)
                Dim Row = DgvProductos.CurrentRow()
                Dim codigo = Productos.TxtCodigo.Text
                Dim codigoAgregado = Row.Cells(0).Value()
                Dim sql = $"DELETE FROM Compuesto WHERE CodArti = {codigo} AND Codigo = {codigoAgregado}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                LoadDgvProductosAgregados()
            End Using
        End If
    End Sub

    Private Sub BtnCompuestosBuscar_Click(sender As Object, e As EventArgs) Handles BtnCompuestosBuscar.Click
        If TxtCompuestoBusqueda.Text <> "" Then
            LoadDgvProductos(TxtCompuestoBusqueda.Text)
        Else
            LoadDgvProductos()
        End If
    End Sub
End Class