Imports System.Data.Odbc

Public Class NuevaPromocion

	Private TotalSD = 0
	Private dtProdsSeleccionados As New DataTable()
	Public CONTEXTO = ""
	Public IDPROMO = ""

	Private Sub NuevaPromocion_Load(sender As Object, e As EventArgs) Handles MyBase.Load
	    ApplyTheme(Me)
		CenterToParent()
		FillDgvProductos()
		Select Case CONTEXTO
			Case "EDITARPROMO"
				ChkHabBase.Enabled = False
				Text = "Editar Promoción"
				BtnLimpiar.Visible = False
			Case "NUEVAPROMO"
				ChkHabBase.Enabled = True
				Text = "Nueva Promoción"
				TxtNuevoPrecioVenta.Text = 0
				TxtPorcentaje.Text = 0
				BtnLimpiar.Visible = True
		End Select
	End Sub

	Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
		Me.LimpiarCampos()
		Promociones.FillDgvPromociones(Promociones.TxtBusqueda.Text)
		Close()
	End Sub

	Private Sub TxtBusqueda_KeyUp(sender As Object, e As KeyPressEventArgs) Handles TxtBusqueda.KeyPress
		FillDgvProductos(TxtBusqueda.Text)
	End Sub

	Private Sub TxtPorcentaje_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtPorcentaje.KeyPress
		SoloNumerico(e)
	End Sub

	Private Sub TxtNuevoPrecioVenta_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtNuevoPrecioVenta.KeyPress
		SoloNumerico(e)
	End Sub

	Private Sub ChkHabBase_CheckedChanged(sender As Object, e As EventArgs) Handles ChkHabBase.CheckedChanged
		If ChkHabBase.Checked Then
			CmbProductoBase.Enabled = True
		Else
			CmbProductoBase.Enabled = False
		End If
	End Sub

	Private Sub BtnFInicio_Click(sender As Object, e As EventArgs) Handles BtnFInicio.Click
		SeleccionFecha.Fecha = TxtFInicio
		SeleccionFecha.ShowDialog(Me)
	End Sub

	Private Sub BtnFTermino_Click(sender As Object, e As EventArgs) Handles BtnFTermino.Click
		SeleccionFecha.Fecha = TxtFTermino
		SeleccionFecha.ShowDialog(Me)
	End Sub

	Private Sub TxtNuevoPrecioVenta_TextChanged(sender As Object, e As EventArgs) Handles TxtNuevoPrecioVenta.TextChanged
		If TxtNuevoPrecioVenta.Text = "" Then
			TxtNuevoPrecioVenta.Text = 0
		End If
		TxtPorcentaje.Text = 100 - Math.Round((TxtNuevoPrecioVenta.Text * 100) / TotalSD, 0)
	End Sub

	Private Sub TxtPorcentaje_TextChanged(sender As Object, e As EventArgs) Handles TxtPorcentaje.TextChanged
		If TxtPorcentaje.Text = "" Then
			TxtPorcentaje.Text = 0
		End If
	End Sub

	Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click

		Dim dtErrores As New DataTable
		Dim countErrores = 0
		Dim msgError As String = ""
		If TxtNombrePromo.Text = "" Then
			msgError += "- Debe ingresar un nombre a la promoción" & vbCrLf
			countErrores += 1
		End If
		If TxtNuevoPrecioVenta.Text < LblCostoTotal.Text Then
			MsgBox("Advertencia: El precio de venta de la promoción es menor al precio de costo")
			Exit Sub
		End If
		If DgvSeleccionados.Rows.Count < 2 Then
			If DgvSeleccionados.Rows.Count = 1 Then
				DgvSeleccionados.Rows(0).Cells("slcCantidad").Value -= 1
				CalcularTotal()
				Exit Sub
			End If
			msgError += "- Debe seleccionar al menos dos productos" & vbCrLf
			countErrores += 1
		End If

		If countErrores > 0 Then
			MsgBox("Se encontraron los siguientes errores: " & vbCrLf & msgError, vbOKOnly, "Sistema Punto de Venta")
			Exit Sub
		End If

		If TxtNuevoPrecioVenta.Text = TotalSD Then
			Dim respuesta = MsgBox("El precio de venta de la promoción es igual a su precio normal. ¿Desea continuar?", vbYesNo, "Sistema Punto de Venta")
			If respuesta = vbNo Then
				Exit Sub
			End If
		End If

			Select Case CONTEXTO
			Case "NUEVAPROMO"
				Dim PromoRegistrada = RegistrarPromo()
				Dim idpromo
				Dim idproducto
				Dim cantidad

				If PromoRegistrada = True Then
					idpromo = GetLastId("promociones") 'id última promo registrada
					For x = 0 To DgvSeleccionados.Rows.Count - 1
						idproducto = DgvSeleccionados.Rows(x).Cells("slccod").Value
						cantidad = DgvSeleccionados.Rows(x).Cells("slcCantidad").Value
						RegistrarProductosEnPromo(idpromo, idproducto, cantidad)
						If DgvSeleccionados.Rows(x).Cells("slccod").Value = CmbProductoBase.SelectedValue Then
							UpdateBase(idpromo, idproducto)
						End If
					Next
					MsgBox("Promoción registrada", vbOKOnly, "Sistema Punto de Venta")
				Else
					MsgBox("Promoción no registrada", vbOKOnly, "Sistema Punto de Venta")
				End If
			Case "EDITARPROMO"
				Try
					Dim idproducto
					Dim cantidad
					UpdatePromo()
					EliminarProductosPorPromo()
					For x = 0 To DgvSeleccionados.Rows.Count - 1
						idproducto = DgvSeleccionados.Rows(x).Cells("slccod").Value
						cantidad = DgvSeleccionados.Rows(x).Cells("slcCantidad").Value
						RegistrarProductosEnPromo(IDPROMO, idproducto, cantidad)
						If DgvSeleccionados.Rows(x).Cells("slccod").Value = CmbProductoBase.SelectedValue Then
							UpdateBase(IDPROMO, idproducto)
						End If
					Next
					MsgBox("Promoción actualizada correctamente", vbOKOnly, "Sistema Punto de Venta")
				Catch ex As Exception
					MsgBox(ex.Message, vbOKOnly, "Sistema Punto de Venta")
				End Try
			Case ""
				MsgBox("Formulario sin contexto para poder funcionar", vbOKOnly, "Sistema Punto de Venta")
		End Select
	End Sub

	Public Function UpdateBase(idPromo, idProducto)
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = $"UPDATE productos_promociones SET base = 1 WHERE idPromocion = {idPromo} AND idProducto = {idProducto}"
			mycon.Open()
			Dim cmd As New OdbcCommand(sql, mycon)
			cmd.ExecuteNonQuery()
			Return True
		End Using
	End Function

	Private Sub FillDgvProductos(Optional Filtro = "")
        Using mycon As New OdbcConnection(myStringConnection)
            Dim Costo As Double
            Dim PVenta As Double
            Try
				Dim sqlWhere = ""
				Dim sqlOrderBy = " ORDER BY Descripcion ASC"
				If Filtro <> "" Then
					sqlWhere = $" AND (CodArti LIKE '{Filtro}' OR Descripcion LIKE '%{Filtro}%')"
				End If
				Dim sql = "SELECT TOP 50 CodArti, Descripcion, COALESCE(PVenta,0) AS PVenta, COALESCE(Costo,0) AS Costo FROM Articulos WHERE C10 = 's' " & sqlWhere & sqlOrderBy
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				Dim reader = cmd.ExecuteReader()
				DgvProductos.Rows.Clear()
				While reader.Read()
                    Costo = reader("Costo")
                    PVenta = reader("PVenta")
                    DgvProductos.Rows.Add(
						reader("CodArti").ToString,
						reader("Descripcion").ToString,
						Format(Math.Round(Costo, 0), "#,###"),
						Format(Math.Round(PVenta, 0), "#,###"),
						"Agregar"
					)
				End While
			Catch ex As Exception
				MsgBox(ex.Message, vbOKOnly, "Sistema Punto de Venta")
			End Try
		End Using
	End Sub

	Private Sub DgvProductos_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvProductos.CellDoubleClick
		If e.RowIndex = -1 Then
			Exit Sub
		End If
		AgregarProductoAPromo(e)
	End Sub

	Private Sub AgregarProductoAPromo(e As DataGridViewCellEventArgs)
		For x = 0 To DgvSeleccionados.Rows.Count - 1
			If DgvProductos.Rows(e.RowIndex).Cells("cod").Value = DgvSeleccionados.Rows(x).Cells("slccod").Value Then
				DgvSeleccionados.Rows(x).Cells("slcCantidad").Value += 1
				CalcularTotal()
				Exit Sub
			End If
		Next

		DgvSeleccionados.Rows.Add(
			DgvProductos.Rows(e.RowIndex).Cells("cod").Value,
			DgvProductos.Rows(e.RowIndex).Cells("costo").Value,
			DgvProductos.Rows(e.RowIndex).Cells("producto").Value,
			DgvProductos.Rows(e.RowIndex).Cells("precioventa").Value,
			1, "Quitar")
		FillCmbProductos(DgvProductos.Rows(e.RowIndex).Cells("cod").Value)
		CalcularTotal()
	End Sub

	Private Sub FillCmbProductos(Cod)
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = $"SELECT CodArti, Descripcion FROM Articulos WHERE CodArti = '{Cod}'"
			mycon.Open()
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dtProdsSeleccionados)
			CmbProductoBase.ValueMember = "CodArti"
			CmbProductoBase.DisplayMember = "Descripcion"
			CmbProductoBase.DataSource = dtProdsSeleccionados
			CmbProductoBase.SelectedIndex = 0
		End Using
	End Sub

	Private Sub DgvSeleccionados_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvSeleccionados.CellDoubleClick
		If e.RowIndex = -1 Then
			Exit Sub
		End If
		QuitarProductoDePromo(e)
	End Sub

	Private Sub QuitarProductoDePromo(e As DataGridViewCellEventArgs)
		Dim prodSeleccionadoBase = False
		'si el producto seleccionado tiene una cantidad mayor a 1, entonces resta una unidad
		If DgvSeleccionados.Rows(e.RowIndex).Cells("slcCantidad").Value > 1 Then
			DgvSeleccionados.Rows(e.RowIndex).Cells("slcCantidad").Value -= 1
			CalcularTotal()
			Exit Sub
		End If

		'se quita el producto seleccionado
		For x = 0 To dtProdsSeleccionados.Rows.Count - 1
			If dtProdsSeleccionados.Rows(x).Item("CodArti") = DgvSeleccionados.Rows(e.RowIndex).Cells("slccod").Value Then
				Dim row = dtProdsSeleccionados.Rows(x)
				'En Contexto de Edición no se puede quitar el producto base
				If CONTEXTO = "EDITARPROMO" Then
					If CmbProductoBase.SelectedValue = dtProdsSeleccionados.Rows(x).Item("CodArti") Then
						prodSeleccionadoBase = True
						MsgBox("No puede quitar un producto seleccionado como Base", vbOKOnly, "Sistema Punto de Venta")
						Exit For
					Else
						dtProdsSeleccionados.Rows.Remove(row)
					End If
				Else
					dtProdsSeleccionados.Rows.Remove(row)
				End If
				CmbProductoBase.DataSource = dtProdsSeleccionados
				If dtProdsSeleccionados.Rows.Count > 0 Then
					CmbProductoBase.SelectedIndex = 0
					Exit For
				Else
					CmbProductoBase.SelectedIndex = -1
				End If
			End If
		Next
		If prodSeleccionadoBase = False Then
			DgvSeleccionados.Rows.RemoveAt(e.RowIndex)
		End If
		CalcularTotal()
	End Sub

	Private Sub CalcularTotal()
		If DgvSeleccionados.Rows.Count < 1 Then
			LblCostoTotal.Text = "$0"
			LblTotalSinDescuento.Text = "$0"
			Exit Sub
		End If
		Dim filasTotal = DgvSeleccionados.Rows.Count
		Dim totalPVenta = 0
		Dim totalCosto = 0
		Dim costo = 0
		Dim pventa = 0

        For Each row As DataGridViewRow In DgvSeleccionados.Rows
            pventa = IIf(row.Cells("slcPrecio").Value.ToString = "", 0, row.Cells("slcPrecio").Value)
            costo = IIf(row.Cells("slcCosto").Value.ToString = "", 0, row.Cells("slcCosto").Value)
            totalPVenta += pventa * row.Cells("slcCantidad").Value
            totalCosto += costo * row.Cells("slcCantidad").Value
        Next

        
		LblCostoTotal.Text = "$" & Format(Math.Round(totalCosto, 0), "###,##0")
		LblTotalSinDescuento.Text = "$" & Format(Math.Round(totalPVenta, 0), "###,##0")

		TotalSD = totalPVenta
		If TxtNuevoPrecioVenta.Equals("0") Then
			TxtNuevoPrecioVenta.Text = totalPVenta
		End if
		CalcularPorcentaje()
	End Sub

	Private Sub TxtPorcentaje_KeyUp(sender As Object, e As KeyEventArgs) Handles TxtPorcentaje.KeyUp
		If TxtPorcentaje.Text = "" Then
			TxtPorcentaje.Text = 0
		End If
		TxtNuevoPrecioVenta.Text = Math.Round(TotalSD - ((TxtPorcentaje.Text * TotalSD) / 100), 0)
	End Sub

	Public function CalcularPorcentaje()
        Try
            TxtPorcentaje.Text = 100 - Math.Round((TxtNuevoPrecioVenta.Text * 100) / TotalSD, 0)
			Return True
        Catch ex As Exception
			MsgBox(ex.Message)
			Return False
		End Try
	End function



	Private Function RegistrarPromo()
		Try
			Dim sql = ""
			Using mycon As New OdbcConnection(myStringConnection)
				sql += "INSERT INTO promociones(nombre, precio, fechaInicio, fechaTermino, activo) "
				sql += $"VALUES('{TxtNombrePromo.Text}', '{TxtNuevoPrecioVenta.Text}', '{TxtFInicio.Text} {NudHInicio.Value}:00:00', '{TxtFTermino.Text} {NudHTermino.Value}:00:00', 1)"
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				cmd.ExecuteNonQuery()
				Return True
			End Using
		Catch ex As Exception
			MsgBox(ex.Message)
			Return False
		End Try
	End Function

	Private Function RegistrarProductosEnPromo(idpromo, idproducto, cantidad)
		Try
			Dim sql = ""
			Using mycon As New OdbcConnection(myStringConnection)
				sql += "INSERT INTO productos_promociones(idPromocion, idProducto, cantidad) "
				sql += $"VALUES({idpromo}, {idproducto}, {cantidad})"
				mycon.Open()
				Dim cmd As New OdbcCommand(Sql, mycon)
				cmd.ExecuteNonQuery()
				Return True
			End Using
		Catch ex As Exception
			MsgBox(ex.Message)
			Return False
		End Try
	End Function

	Public Sub PoblarCamposPorPromo(dtPromo As DataTable, dtProductos As DataTable)

		For x = 0 To dtPromo.Rows.Count - 1
			ChkActiva.Checked = IIf(dtPromo.Rows(x).Item("activo") = 1, True, False)
			TxtNombrePromo.Text = dtPromo.Rows(x).Item("nombre")
			TxtNuevoPrecioVenta.Text = dtPromo.Rows(x).Item("precio")
			TxtFInicio.Text = Format(dtPromo.Rows(x).Item("fechaInicio"), "dd/MM/yyyy")
			TxtFTermino.Text = Format(dtPromo.Rows(x).Item("fechaInicio"), "dd/MM/yyyy")
			NudHInicio.Value = Format(dtPromo.Rows(x).Item("fechaInicio"), "hh")
			NudHTermino.Value = Format(dtPromo.Rows(x).Item("fechaTermino"), "hh")
		Next

		DgvSeleccionados.Rows.Clear()
		dtProdsSeleccionados.Rows.Clear() 'se debe limpiar este datatable por si tiene data guardada anteriormente
		For x = 0 To dtProductos.Rows.Count - 1
			FillCmbProductos(dtProductos.Rows(x).Item("idProducto"))
			If dtProductos.Rows(x).Item("base") = 1 Then
				CmbProductoBase.SelectedValue = dtProductos.Rows(x).Item("idProducto")
			End If
			DgvSeleccionados.Rows.Add(
				dtProductos.Rows(x).Item("idProducto"),
				dtProductos.Rows(x).Item("Costo"),
				dtProductos.Rows(x).Item("Descripcion"),
				dtProductos.Rows(x).Item("PVenta"),
				dtProductos.Rows(x).Item("cantidad"),
				"Quitar")
		Next
		DgvSeleccionados_ActualizarFilaBase()
		CalcularTotal()
	End Sub

	Private Sub LimpiarCampos()
		dtProdsSeleccionados.Rows.Clear()
		IDPROMO = ""
		TxtBusqueda.Text = ""
		'campos promos
		TxtNombrePromo.Text = ""
		TxtFInicio.Text = ""
		TxtFTermino.Text = ""
		TxtPorcentaje.Text = ""
		TxtNuevoPrecioVenta.Text = ""
		NudHInicio.Value = 12
		NudHTermino.Value = 12
		CmbProductoBase.DataSource = dtProdsSeleccionados
		'productos
		DgvSeleccionados.Rows.Clear()
		CalcularTotal()
	End Sub

	Private Function UpdatePromo()
		Using mycon As New OdbcConnection(myStringConnection)
			Dim activo = If(ChkActiva.Checked, 1, 0)
			Dim sql = ""
			Dim sqlCampos = $"nombre = '{TxtNombrePromo.Text}',"
			sqlCampos += $"precio = '{TxtNuevoPrecioVenta.Text}',"
			sqlCampos += $"fechaInicio = '{TxtFInicio.Text} {NudHInicio.Value}:00:00',"
			sqlCampos += $"fechaTermino= '{TxtFTermino.Text} {NudHTermino.Value}:00:00',"
			sqlCampos += $"activo = {activo}"
			Dim sqlwhere = $" WHERE id = {IDPROMO} "
			sql = "UPDATE promociones SET " & sqlCampos & sqlwhere
			mycon.Open()
			Dim cmd As New OdbcCommand(sql, mycon)
			cmd.ExecuteNonQuery()
			Return True
		End Using
	End Function

	Private Sub EliminarProductosPorPromo()
		Try
			Dim sql = ""
			Using mycon As New OdbcConnection(myStringConnection)
				sql = $"DELETE FROM productos_promociones WHERE idPromocion = {IDPROMO}"
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				cmd.ExecuteNonQuery()
			End Using
		Catch ex As Exception
			MsgBox(ex.Message, vbOKOnly, "Sistema Punto de Venta")
		End Try
	End Sub

	Private Sub BtnLimpiar_Click(sender As Object, e As EventArgs) Handles BtnLimpiar.Click
		LimpiarCampos()
		CONTEXTO = "NUEVAPROMO"
	End Sub

	Private Sub DgvProductos_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvProductos.CellContentClick
		If e.RowIndex = -1 Then
			Exit Sub
		End If
		If e.ColumnIndex = 4 Then
			AgregarProductoAPromo(e)
		End If
	End Sub

	Private Sub DgvSeleccionados_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvSeleccionados.CellContentClick
		If e.RowIndex = -1 Then
			Exit Sub
		End If
		If e.ColumnIndex = 5 Then
			QuitarProductoDePromo(e)
		End If
	End Sub

	Private Sub DgvSeleccionados_RowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs) Handles DgvSeleccionados.RowsAdded
		DgvSeleccionados_ActualizarFilaBase()
	End Sub

	Private Sub DgvSeleccionados_RowsRemoved(sender As Object, e As DataGridViewRowsRemovedEventArgs) Handles DgvSeleccionados.RowsRemoved
		DgvSeleccionados_ActualizarFilaBase()
	End Sub

	Private Sub CmbProductoBase_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbProductoBase.SelectedValueChanged
		DgvSeleccionados_ActualizarFilaBase()
	End Sub

	Private Sub DgvSeleccionados_ActualizarFilaBase()
		For x = 0 To DgvSeleccionados.Rows.Count - 1
			If DgvSeleccionados.Rows(x).Cells("slccod").Value = CmbProductoBase.SelectedValue Then
				DgvSeleccionados.Rows(x).DefaultCellStyle.BackColor = Color.LightGray
				DgvSeleccionados.Rows(x).DefaultCellStyle.Font = New Font(DgvSeleccionados.DefaultCellStyle.Font, FontStyle.Bold)


			Else
				DgvSeleccionados.Rows(x).DefaultCellStyle.BackColor = Color.White
				DgvSeleccionados.Rows(x).DefaultCellStyle.Font = New Font(DgvSeleccionados.DefaultCellStyle.Font, FontStyle.Regular)

			End If
		Next
	End Sub
End Class