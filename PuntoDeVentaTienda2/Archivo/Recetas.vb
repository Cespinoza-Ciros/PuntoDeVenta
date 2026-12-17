Imports System.Data.Odbc
Imports System.Globalization
Imports ZXing.QrCode.Internal

Public Class Recetas
    Private TasaIva = GetTasaByCod("IVA")

    Private Sub Recetas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        'Form_Estados(false)
        LoadComboBoxDepartamentos()
        FillDataGrid()
        FillDgvPromos()
        
        DataInsumos.Columns("Cantidad").ValueType = GetType(Decimal)

        ' Mostrar separador de miles y 2 decimales
        DataInsumos.Columns("Cantidad").DefaultCellStyle.Format = "N2"

        ' Opcional: usar cultura invariante si quieres siempre coma como separador
        ' Imports System.Globalization
        DataInsumos.Columns("Cantidad").DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture
        DataInsumos.Columns("Cantidad").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        Form_Estados(False)
        TabControl1.SelectedIndex = 0
    End Sub
    Private Sub LoadComboBoxDepartamentos()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT CodDepto, Descripcion FROM Departamentos ORDER BY Descripcion"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbDepartamentos.ValueMember = "CodDepto"
                CmbDepartamentos.DisplayMember = "Descripcion"
                CmbDepartamentos.DataSource = dt
                CmbDepartamentos.SelectedIndex = -1
            Catch ex As Exception
                RegistrarLog(ex.Message, "Recetas", "LoadComboBoxDepartamentos")
            End Try
        End Using
    End Sub
    Private Sub FillDataGrid(Optional filter = "")
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = ""
                If filter = "" Then
                    sql = $"SELECT Articulos.CodArti, Articulos.Descripcion, Departamentos.Descripcion As departamento, Articulos.CodBarra FROM Articulos
                    LEFT JOIN Departamentos ON Departamentos.CodDepto = Articulos.CodDepto  WHERE  artcomp = 'S' ORDER BY Articulos.CodArti, Articulos.Descripcion"
                Else
                    sql = $"SELECT Articulos.CodArti, Articulos.Descripcion, Departamentos.Descripcion As departamento, Articulos.CodBarra FROM Articulos
                    LEFT JOIN Departamentos ON Departamentos.CodDepto = Articulos.CodDepto WHERE Articulos.Descripcion LIKE '%{filter}%' OR Articulos.CodArti LIKE '%{filter}%' OR  Departamentos.Descripcion LIKE '%{filter}%' and artcomp = 'S'
                    ORDER BY Articulos.CodArti, Articulos.Descripcion"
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
                RegistrarLog(ex.Message, "Recetas", "FillDataGrid")
            End Try
        End Using
    End Sub
    Private Sub TxtBusquedaProducto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtBusquedaProducto.KeyPress
        If TxtBusquedaProducto.TextLength >= 3 Then
            FillDataGrid(TxtBusquedaProducto.Text)
        End If
        If TxtBusquedaProducto.Text = "" Then
            FillDataGrid()
        End If
    End Sub
     Private Sub DgvProductos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvProductos.CellClick
        If e.RowIndex <> -1 Then
            Dim Row = DgvProductos.CurrentRow()
            Dim a = Row.Cells(0).Value() 'valor de la primera columna de la fila seleccionada, en este caso es el código del producto
            FillFieldsByCod(a)
            'Form_Estados(False)
            TabControl1.SelectedTab = TabControl1.TabPages(1)
        End If
    End Sub
    Public Sub FillFieldsByCod(CodProducto As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Articulos LEFT JOIN Departamentos ON Departamentos.CodDepto = Articulos.CodDepto WHERE Articulos.CodArti='{CodProducto}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    While reader.Read()
                        '*1° Pestaña *
                        'TextBox
                        TxtCodigo.Text = reader("CodArti").ToString()
                        TxtDescripcion.Text = reader("Descripcion").ToString()
                        TxtPrecioVenta.Text = reader("PVenta").ToString()
                        ChkActivo.Checked = If(reader("c10").ToString() = "S", True, False)

                        'Combobox
                        If DBNull.Value.Equals(reader("CodDepto")) Then
                            CmbDepartamentos.SelectedIndex = -1
                        Else
                            CmbDepartamentos.SelectedValue = reader("CodDepto")
                        End If

                        'Agregar los insumos que ya tiene el producto
                        DataInsumos.Rows.Clear()
                        Using mycon2 As New OdbcConnection(myStringConnection)
                            Dim sqlInsumos = $"SELECT C.CodArti,A.Descripcion,Cantidad,Uni_Medida,Conversion FROM Compuesto C inner join Articulos A on C.CodArti = A.CodArti inner join UnidadMedida U on A.Uni_Medida = U.TipoMedida   WHERE Codigo = '{reader("CodArti").ToString()}'"
                            mycon2.Open()
                            Dim cmdInsumos As New OdbcCommand(sqlInsumos, mycon2)
                            Dim readerInsumos = cmdInsumos.ExecuteReader()
                            While readerInsumos.Read()
                                DataInsumos.Rows.Add(
                                    readerInsumos("CodArti").ToString,
                                    readerInsumos("Descripcion").ToString,
                                    Convert.ToDecimal(readerInsumos("Cantidad") * readerInsumos("Conversion")).ToString("N0"),
                                    readerInsumos("Uni_Medida").ToString,
                                    "Quitar",
                                    readerInsumos("Conversion").ToString
                                )
                            End While
                            mycon2.Close()
                        End Using
                    End While
                    mycon.Close()
                Else
                End If
            Catch ex As Exception
                 RegistrarLog(ex.Message, "Recetas", "FillFieldsByCod")
            End Try
        End Using
    End Sub
    Private Sub FillDgvPromos(Optional Filtro = "")
		Using mycon As New OdbcConnection(myStringConnection)
			Try
				Dim sqlWhere = ""
				Dim sqlOrderBy = " ORDER BY Descripcion ASC"
				If Filtro <> "" Then
					sqlWhere = $" AND (CodArti LIKE '{Filtro}' OR Descripcion LIKE '%{Filtro}%')"
				End If
				Dim sql = "SELECT CodArti, Descripcion, PVenta, Costo,Uni_Medida,Conversion FROM Articulos A inner join UnidadMedida U on A.Uni_Medida = U.TipoMedida WHERE C10 = 'S' AND Promocion=1  " & sqlWhere & sqlOrderBy
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				Dim reader = cmd.ExecuteReader()
				DataPromos.Rows.Clear()
				While reader.Read()
					DataPromos.Rows.Add(
						reader("CodArti").ToString,
						reader("Descripcion").ToString,
						reader("Uni_Medida").ToString,
						"Agregar",
                        reader("Conversion").ToString
					)
				End While
			Catch ex As Exception
                Dim a As New Mensaje("Recetas", "Error" & ex.Message, 3) With {
                    .TopMost = True,
                    .StartPosition = FormStartPosition.CenterScreen
                }
                If a.ShowDialog(Me) = DialogResult.OK Then
                End If
			End Try
		End Using
	End Sub
    Private Sub TxtBusqueda_KeyUp(sender As Object, e As KeyPressEventArgs) Handles TxtBusqueda.KeyPress
		FillDgvPromos(TxtBusqueda.Text)
	End Sub
    Private Sub DataPromos_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataPromos.CellContentClick
		If e.RowIndex = -1 Then
			Exit Sub
		End If
		If e.ColumnIndex = 3 Then
            If TxtCodigo.Text = "" Then
                Dim a As New Mensaje("Recetas", "No ha seleccionado producto", 3) With {
                    .TopMost = True,
                    .StartPosition = FormStartPosition.CenterScreen
                }
                If a.ShowDialog(Me) = DialogResult.OK Then
                End If
                Exit Sub
            End If
            Select Case DataPromos.Rows(e.RowIndex).Cells("Conver").Value
                Case 1 'unidad
                    AgregarInsumo(e, 1)
                Case 1000
                    AgregarInsumo(e, 100)
                Case Else
                    AgregarInsumo(e, 1)
            End Select
		End If
	End Sub

    Private Sub AgregarInsumo(e As DataGridViewCellEventArgs, ByRef Cantidad As Integer)
        Dim f As New AgregarIngredientes(DataPromos.Rows(e.RowIndex).Cells("cod").Value, DataPromos.Rows(e.RowIndex).Cells("prod").Value, DataPromos.Rows(e.RowIndex).Cells("UniMed").Value,Cantidad) With {
            .MaximizeBox = False,
            .FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog,
            .startPosition = FormStartPosition.CenterScreen
        }
        If (f.ShowDialog(Me) = DialogResult.OK) Then
            DataInsumos.Columns("Cantidad").DefaultCellStyle.Format = "N0"

            For x = 0 To DataInsumos.Rows.Count - 1
                If DataPromos.Rows(e.RowIndex).Cells("cod").Value = DataInsumos.Rows(x).Cells("codigo").Value Then
                    DataInsumos.Rows(x).Cells("Cantidad").Value += cint(f.TxtCantidad.Text)
                    Exit Sub
                End If
            Next
            DataInsumos.Rows.Add(
                DataPromos.Rows(e.RowIndex).Cells("cod").Value,
                DataPromos.Rows(e.RowIndex).Cells("prod").Value,
                CInt(f.TxtCantidad.Text),
                DataPromos.Rows(e.RowIndex).Cells("UniMed").Value,
                "Quitar",
                DataPromos.Rows(e.RowIndex).Cells("Conver").Value)
                
            
        End If
        
	End Sub
    Private Sub DataInsumos_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles DataInsumos.EditingControlShowing
        If DataInsumos.CurrentCell.ColumnIndex = DataInsumos.Columns("Cantidad").Index Then
            Dim tb As TextBox = TryCast(e.Control, TextBox)
            RemoveHandler tb.KeyPress, AddressOf SoloNumerosConDecimales
            AddHandler tb.KeyPress, AddressOf SoloNumerosConDecimales
        End If
    End Sub

    Private Sub SoloNumerosConDecimales(sender As Object, e As KeyPressEventArgs)
        Dim tb As TextBox = DirectCast(sender, TextBox)

        ' Permitir control, dígitos y separador decimal
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If

        ' Evitar más de un separador decimal
        If (e.KeyChar = "."c OrElse e.KeyChar = ","c) AndAlso tb.Text.Contains(".") Then
            e.Handled = True
        End If

        ' Limitar a 3 decimales
        If Char.IsDigit(e.KeyChar) AndAlso tb.Text.Contains(".") Then
            Dim partes() As String = tb.Text.Split("."c)
            If partes.Length > 1 AndAlso partes(1).Length >= 0 AndAlso tb.SelectionStart > tb.Text.IndexOf("."c) Then
                e.Handled = True
            End If
        End If
    End Sub

    Private Sub DataInsumos_CellValidating(sender As Object, e As DataGridViewCellValidatingEventArgs) Handles DataInsumos.CellValidating
        If e.ColumnIndex = DataInsumos.Columns("Cantidad").Index Then
            Dim valor As Decimal
            If Not Decimal.TryParse(e.FormattedValue.ToString(), valor) Then
                Dim a As New Mensaje("Recetas", "Solo se permiten números con hasta 3 decimales en la columna Cantidad.", 2) With {
                    .TopMost = True,
                    .StartPosition = FormStartPosition.CenterScreen
                }
                If a.ShowDialog(Me) = DialogResult.OK Then
                End If
                e.Cancel = True
            End If
        End If
    End Sub
    Private Sub DataInsumos_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataInsumos.CellContentClick
		If e.RowIndex = -1 Then
			Exit Sub
		End If
		If e.ColumnIndex = 4 Then
			QuitarInsumo(e)
		End If
	End Sub
    Private Sub DataInsumos_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataInsumos.CellDoubleClick
		If e.RowIndex = -1 Then
			Exit Sub
		End If
		QuitarInsumo(e)
	End Sub
    Private Sub QuitarInsumo(e As DataGridViewCellEventArgs)
		For x = 0 To DataInsumos.Rows.Count - 1
			If DataInsumos.Rows(e.RowIndex).Cells("codigo").Value = DataInsumos.Rows(x).Cells("codigo").Value Then
                Dim a As New Mensaje("Quitar Ingrediente", "¿Esta seguro de quitar este ingrediente?", 3) With {
                    .TopMost = True,
                    .StartPosition = FormStartPosition.CenterScreen
                }
                If a.ShowDialog(Me) = DialogResult.OK Then
                    DataInsumos.Rows.RemoveAt(e.RowIndex)
				    Exit Sub
                End If
   			End If
		Next  
	End Sub

    Private Sub BtnConfirmarCambios_Click(sender As Object, e As EventArgs) Handles BtnConfirmarCambios.Click
        'guardar insumos en la base de datos
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                mycon.Open()

                'Comprobar si existe el producto
                Dim registroProducto = RegistrarProducto()

                If registroProducto = False Then
                    Dim actualizacionProducto = ActualizarProducto()

                Else
                    
                End If
                

                'eliminar insumos anteriores
                Dim sqlDelete = $"DELETE FROM Compuesto WHERE Codigo = '{TxtCodigo.Text}'"
                Dim cmdDelete As New OdbcCommand(sqlDelete, mycon)
                cmdDelete.ExecuteNonQuery()
                'agregar insumos nuevos
                For x = 0 To DataInsumos.Rows.Count - 1
                    Dim Cant As Double = DataInsumos.Rows(x).Cells("Cantidad").Value
                    Dim Convierte As Integer = DataInsumos.Rows(x).Cells("Conversion").Value
                    Cant = Cant/Convierte
                    Dim sqlInsert = $"INSERT INTO Compuesto (Codigo, CodArti, Cantidad) VALUES ('{TxtCodigo.Text}', '{DataInsumos.Rows(x).Cells("codigo").Value}', {str(Cant)})"
                    Dim cmdInsert As New OdbcCommand(sqlInsert, mycon)
                    cmdInsert.ExecuteNonQuery()
                    Dim CodBodega As Integer = 1 ' Hacer funcion para obtener bodega segun caja
                    RegisterInInventory(DataInsumos.Rows(x).Cells("codigo").Value,CodBodega) 'se registra en bodega 1
                Next
                Dim a As New Mensaje("Recetas", "Receta guardada correctamente", 1) With {
                    .TopMost = True,
                    .StartPosition = FormStartPosition.CenterScreen
                }
                If a.ShowDialog(Me) = DialogResult.OK Then
                End If
            Catch ex As Exception
                Dim a As New Mensaje("Recetas", "Error al guardar la receta: " & ex.Message, 3) With {
                    .TopMost = True,
                    .StartPosition = FormStartPosition.CenterScreen
                }
                If a.ShowDialog(Me) = DialogResult.OK Then
                End If
            End Try
        End Using
    End Sub
    Private Sub TxtCodigo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCodigo.KeyPress
        If e.KeyChar = Chr(13) Then
            FillFieldsByCod(TxtCodigo.Text)
        End If
    End Sub
    Private Sub BtnEditar_Click_1(sender As Object, e As EventArgs) Handles BtnEditar.Click
        If TxtDescripcion.Enabled = False Then
            Form_Estados(True)
        Else
            Form_Estados(False)
        End If
    End Sub
    Private Sub Form_Estados(Enable As Boolean)
        'For Each myTxtBox As Control In Me.TabPage2.Controls.OfType(Of TextBox)()
        '    myTxtBox.Enabled = Enable
        'Next
        TxtDescripcion.Enabled = Enable
        CmbDepartamentos.Enabled = Enable
        TxtPrecioVenta.Enabled = Enable

        ChkActivo.Enabled = Enable

        DataInsumos.Enabled = Enable
        DataPromos.Enabled = Enable

        BtnConfirmarCambios.Enabled = Enable
        BtnLimpiarCampos.Enabled = Enable
    End Sub
    Private Function RegistrarProducto()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim activo = If(ChkActivo.Checked, "S", "N")
                Dim sql = $"INSERT INTO Articulos([C1],[CodArti],[Descripcion],[C4],[PVenta],[PDist],[PMayo],[Costo],[C9],[C10],[C11],[CodBarra],[C13],[CodDepto]
                   ,[Desc],[C16],[C17],[CodPorImp1],[CodPorImp2],[CodPorImp3],[Exento],[PUVentaP],[PUDist],[PUMayo],[Uni_Medida],[Grados],[Combustible],[ArtComp],[TipoEnvase]
                   ,[CantxEnvase],[PrecioEnvase],[DescItem],[Desc1Prov],[Desc2Prov],[flete],[PrecioSug],[BTS],[Comanda],[critico],[ModificaPrecio],[Promocion]) 
                    VALUES('A','{TxtCodigo.Text}', '{TxtDescripcion.Text}',1, '{TxtPrecioVenta.Text}',0,0,0,2, '{activo}','N',0,0, '{If(CmbDepartamentos.SelectedIndex <> -1, CmbDepartamentos.SelectedValue, "NULL")}',0,'','S','IVA',NULL,NULL,'N',{str(Math.Round(cint(TxtPrecioVenta.Text)/((TasaIva / 100) + 1),5))},0,0,'UNI',0,0,'S','UNI',1,0,0,0,0,0,0,0,0,0,0,0)"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function
    Private Function ActualizarProducto()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim descripcion = If(TxtDescripcion.Text <> "", "'" & TxtDescripcion.Text & "'", "NULL")
                Dim precioVenta = If(TxtPrecioVenta.Text <> "", "REPLACE('" & TxtPrecioVenta.Text & "',',','.')", "0")
                Dim Departamento = If(CmbDepartamentos.SelectedIndex <> -1, CmbDepartamentos.SelectedValue, "NULL")
                Dim activo = If(ChkActivo.Checked, "S", "N")

                Dim sql = $"UPDATE Articulos SET 
                    descripcion = {descripcion},
                    CodDepto = {Departamento},
                    PVenta = {precioVenta},
                    c10 = '{activo}'
                    WHERE CodArti = '{TxtCodigo.Text}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                MsgBox(ex.Message)
                Return False
            End Try


        End Using
    End Function
    Private Function RegisterInInventory(codProducto As String, Bodega As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim fecha = BuscaBasicos("MesA","InventarioMes","")
                Dim departamento = If(CmbDepartamentos.SelectedIndex <> -1, CmbDepartamentos.SelectedValue, "NULL")
                Dim codArticulo = TxtCodigo.Text
                Dim sinicial = 0
                Dim sql = $"INSERT INTO Inventario VALUES('{fecha}','{departamento}','{codArticulo}','0','{sinicial}',0,0,0,0,0,0,0,0,0,0,0,{Bodega},0);"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function
End Class