Imports System.Data.Odbc

Public Class Promociones

	Private CHKVERINACTIVOS = False
	Private Sub Promociones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
	    ApplyTheme(Me)
		CenterToParent()
		FillDgvPromociones()
	End Sub

	Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
		Close()
	End Sub

	Public Sub FillDgvPromociones(Optional filtro = "")
		Using mycon As New OdbcConnection(myStringConnection)
			Try
				Dim sqlJoin = " "
				Dim sqlAnd = " "
				Dim sqlOrderBy = " ORDER BY p.nombre ASC"
				Dim sqlWhereActivo = ""
				If CHKVERINACTIVOS = False Then
					sqlWhereActivo = " p.activo = 1 "
				Else
					sqlWhereActivo = " p.activo IN(0,1) "
				End If
				If filtro <> "" Then
					If Char.IsDigit(filtro) Then
						sqlAnd = $"AND (p.id = {filtro} OR a.CodArti = {filtro})"
					Else
						sqlAnd = $"AND (p.nombre LIKE '%{filtro}%')"
					End If
					'la tabla Artículos sólo se utiliza al filtrar la busqueda
					'sqlJoin = "LEFT JOIN productos_promociones pp ON pp.idPromocion = p.id "
					'sqlJoin += "LEFT JOIN Articulos a ON a.CodArti = pp.idProducto "
				End If
				Dim sql = "SELECT TOP 100 * " &
					"FROM promociones p " &
					sqlJoin &
					"WHERE " & sqlWhereActivo & sqlAnd & sqlOrderBy
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				Dim reader = cmd.ExecuteReader()
				DgvPromociones.Rows.Clear()
				Dim activo = ""
				While reader.Read()
					activo = IIf(reader("activo") = 1, "SI", "NO")
					DgvPromociones.Rows.Add(
						reader("id").ToString,
						reader("nombre").ToString,
						Format(Math.Round(reader("precio"), 0), "#,###"),
						reader("fechaInicio").ToString,
						reader("fechaTermino").ToString,
						activo
						)
				End While
				LblCountFilas.Text = "Mostrando " & DgvPromociones.Rows.Count & " promociones"
			Catch ex As Exception
				MsgBox(ex.Message)
			End Try
		End Using
	End Sub

	Private Sub BtnNuevaPromo_Click(sender As Object, e As EventArgs) Handles BtnNuevaPromo.Click
		NuevaPromocion.CONTEXTO = "NUEVAPROMO"
		NuevaPromocion.ShowDialog()
	End Sub

	Private Sub TxtBusqueda_KeyUp(sender As Object, e As KeyEventArgs) Handles TxtBusqueda.KeyUp
		FillDgvPromociones(TxtBusqueda.Text)
	End Sub

	Private Sub DgvPromociones_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPromociones.CellDoubleClick
		If e.RowIndex = -1 Then
			Exit Sub
		End If
		Dim idpromo = DgvPromociones.Rows(e.RowIndex).Cells("id").Value
		Dim dtPromocion As New DataTable
		Dim dtProductos As New DataTable
		dtPromocion = GetPromocion(idpromo)
		dtProductos = GetProductosPorPromo(idpromo)
		NuevaPromocion.IDPROMO = idpromo
		NuevaPromocion.CONTEXTO = "EDITARPROMO"
		NuevaPromocion.PoblarCamposPorPromo(dtPromocion, dtProductos)
		NuevaPromocion.ShowDialog()
	End Sub

	Private Function GetPromocion(idpromo) As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = ""
			Dim sqlWhere = $" WHERE id = {idpromo}"
			sql += "SELECT * FROM promociones" & sqlWhere
			mycon.Open()
			Dim dtPromocion As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dtPromocion)
			Return dtPromocion
		End Using
	End Function

	Private Function GetProductosPorPromo(idpromo) As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = ""
			Dim sqlSelect = " pp.idProducto, a.Costo, a.Descripcion, a.PVenta, pp.cantidad, pp.base "
			Dim sqlJoin = " LEFT JOIN Articulos a ON a.CodArti = pp.idProducto"
			Dim sqlWhere = $" WHERE pp.idPromocion = {idpromo}"
			sql += $"SELECT {sqlSelect} FROM productos_promociones pp" & sqlJoin & sqlWhere
			mycon.Open()
			Dim dtProductos As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dtProductos)
			Return dtProductos
		End Using
	End Function

	Private Sub ChkInactivas_CheckedChanged(sender As Object, e As EventArgs) Handles ChkInactivas.CheckedChanged
		If ChkInactivas.Checked Then
			CHKVERINACTIVOS = True
		Else
			CHKVERINACTIVOS = False
		End If
		FillDgvPromociones()
	End Sub
End Class