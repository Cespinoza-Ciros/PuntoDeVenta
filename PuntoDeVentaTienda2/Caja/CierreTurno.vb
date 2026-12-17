Imports System.Data.Odbc
Imports System.Data.OleDb

Public Class CierreTurno

	Private FECHATURNO = Gl_FechaTurno
	Private TURNO = GL_TURNO

	Private Class ElementoTicket
		Public Property EsLinea As Boolean
		Public Property Texto As String
		Public Property FontSize As Single
		Public Property FontStyle As FontStyle
		Public Property Rect As RectangleF
		Public Property Align As StringAlignment
		Public Property LineAlign As StringAlignment
		Public Property P1 As PointF
		Public Property P2 As PointF
		Public Property PenWidth As Single

		Public ReadOnly Property TopY As Single
			Get
				Return If(EsLinea, Math.Min(P1.Y, P2.Y), Rect.Y)
			End Get
		End Property

		Public ReadOnly Property BottomY As Single
			Get
				Return If(EsLinea, Math.Max(P1.Y, P2.Y) + PenWidth, Rect.Y + Rect.Height)
			End Get
		End Property
	End Class

	Private Class TicketRecorder
		Public ReadOnly Elementos As New List(Of ElementoTicket)()
		Public MaxY As Single = 0.0F

		Public Sub DrawString(s As String, f As Font, b As Brush, layoutRect As Rectangle, sf As StringFormat)
			Dim elem As New ElementoTicket With {
				.EsLinea = False,
				.Texto = If(s, ""),
				.FontSize = f.Size,
				.FontStyle = f.Style,
				.Rect = New RectangleF(layoutRect.X, layoutRect.Y, layoutRect.Width, layoutRect.Height),
				.Align = sf.Alignment,
				.LineAlign = sf.LineAlignment
			}
			Elementos.Add(elem)
			If elem.BottomY > MaxY Then MaxY = elem.BottomY
		End Sub

		Public Sub DrawLine(p As Pen, pt1 As PointF, pt2 As PointF)
			Dim elem As New ElementoTicket With {
				.EsLinea = True,
				.P1 = pt1,
				.P2 = pt2,
				.PenWidth = p.Width
			}
			Elementos.Add(elem)
			If elem.BottomY > MaxY Then MaxY = elem.BottomY
		End Sub
	End Class

	Private _ticketRecorder As TicketRecorder = Nothing
	Private _indiceElementoImpresion As Integer = 0
	Private _offsetYImpresion As Single = 0.0F
	Private _paperSizeImpresion As Printing.PaperSize = Nothing
	Private _paperSizeOriginal As Printing.PaperSize = Nothing

	Private Function SqlFecha(fecha As Object) As String
		Dim txt As String = If(fecha Is Nothing, "", fecha.ToString().Trim())
		Dim dt As DateTime
		Dim formatos As String() = {"dd/MM/yyyy", "dd-MM-yyyy", "yyyy-MM-dd", "d/M/yyyy", "d-M-yyyy"}
		If DateTime.TryParseExact(txt, formatos, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, dt) Then
			Return $"CONVERT(datetime, '{dt:yyyy-MM-dd}', 120)"
		End If
		If DateTime.TryParse(txt, dt) Then
			Return $"CONVERT(datetime, '{dt:yyyy-MM-dd}', 120)"
		End If
		Return $"'{txt}'"
	End Function

	Private Function LimpiarNumeroSql(valor As Object) As String
		Dim txt As String = If(valor Is Nothing OrElse IsDBNull(valor), "", valor.ToString().Trim())
		If String.IsNullOrEmpty(txt) Then Return "0"
		Dim num As Decimal
		If Decimal.TryParse(txt, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.CurrentCulture, num) Then
			Return num.ToString(System.Globalization.CultureInfo.InvariantCulture)
		End If
		If Decimal.TryParse(txt, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, num) Then
			Return num.ToString(System.Globalization.CultureInfo.InvariantCulture)
		End If
		Dim soloDigitos As String = System.Text.RegularExpressions.Regex.Replace(txt, "[^\d\-]", "")
		Return If(String.IsNullOrEmpty(soloDigitos) OrElse soloDigitos = "-", "0", soloDigitos)
	End Function

	Private Function GetConfigCierreTurno() As DataTable
		Dim dt As New DataTable
		Try
			Using mycon As New OdbcConnection(myStringConnection)
				Dim sql = "SELECT parametro, variable FROM configCaja where Caja='" & Gl_Caja & "'"
				mycon.Open()
				Dim adapter As New OdbcDataAdapter(sql, mycon)
				adapter.Fill(dt)
			End Using
		Catch ex As Exception
			RegistrarLog(ex.Message, "CierreTurno", "configCaja")
		End Try
		Return dt
	End Function

	Private Sub CierreTurno_Load(sender As Object, e As EventArgs) Handles MyBase.Load
	    ApplyTheme(Me)
        CenterToParent()
        Txt_Apertura.Text = TraerApertura(Gl_FechaTurno, GL_TURNO)
        'CargarDgvFormaPago()
		CargarCmbCajas()
		SetDgvFormaPago()
		TxtFecha.Text = Gl_FechaTurno
		TxtTurno.Text = GL_TURNO
		LblCajero.Text = GL_USERNAME
		CalcularTotal()
	End Sub

	Private Sub CalcularTotal()
		Dim total = 0
		For x = 0 To DgvFormaPago.Rows.Count - 1
			total += DgvFormaPago.Rows(x).Cells("pago").Value
		Next
		TxtTotal.Text = total
	End Sub

	Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        If FormMain.ValidarCajaAbierta() = False Then
            'Cerrar la aplicacion si no hay caja abierta
            Application.Exit()
        Else
			Close()
		End If
		
	End Sub

	Private Sub CargarDgvFormaPago()
		Using mycon As New OdbcConnection(myStringConnection)
			Try
				Dim sql = "SELECT Codigo, Descripcion FROM FormaPago WHERE seleccionado = 1"
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				Dim reader = cmd.ExecuteReader()
				DgvFormaPago.Rows.Clear()
                While reader.Read()
                    Dim Monto As Long = 0
					If reader("Codigo").ToString <> 1 Then
						Monto = TraerVentas(reader("Codigo").ToString,Gl_FechaTurno,GL_TURNO)
					End If

                    DgvFormaPago.Rows.Add(
						reader("Codigo").ToString,
						reader("Descripcion").ToString,
						Monto
					)
                End While
                'Agregar Depositos
                Dim MontoDepositos As Long = 0
                MontoDepositos = TraerTotalDepositos(Gl_FechaTurno, GL_TURNO)
                DgvFormaPago.Rows.Add(
                    99,
                    "DEPOSITOS",
                    MontoDepositos
                )
            Catch ex As Exception
				RegistrarLog(ex.Message, "CargarDgvFormaPago", "configCaja")
			End Try
		End Using
	End Sub
    Private Function TraerVentas(ByRef Fpago As String, ByRef FechaTurno As String, ByRef idTurno As String)
        Dim Ventas As Long = 0
        Using mycon As New OdbcConnection(myStringConnection)
			Try
				Dim fechaSql As String = SqlFecha(FechaTurno)
				Dim sql = "
				select sum(total) as total from (
				select coalesce(sum(total),0) as total from EncBoleta E  where FechaTurno = " & fechaSql & " and idturno = " & idTurno & " and FPago = " & Fpago & " and CodCajero = " & Gl_Caja & "
				union all
				select coalesce(sum(total),0) as total from EncFactura where FechaTurno = " & fechaSql & " and turno = " & idTurno & " and FPago = " & Fpago & " and CodCajero = " & Gl_Caja & "
				union all
				select coalesce(sum(total),0) as total from EncDespacho where FechaTurno = " & fechaSql & " and turno = " & idTurno & " and FPago = " & Fpago & " and CodCajero = " & Gl_Caja & "
				) b"
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				Dim reader = cmd.ExecuteReader()
				While reader.Read()
					Ventas = reader("total").ToString
                End While
                mycon.Close()
                Return Ventas
            Catch ex As Exception
				RegistrarLog(ex.Message, "CierreTurno", "TraerVentas")
				Return 0
			End Try
		End Using
	End Function
	Private Function TraerApertura(ByRef FechaTurno As String, ByRef idTurno As String)
        Dim Apertura As Long = 0
        Using mycon As New OdbcConnection(myStringConnection)
			Try
				Dim sql = "SELECT * FROM AperturasCaja WHERE FECHA = " & SqlFecha(FechaTurno) & " AND turno = " & idTurno & " AND CodCaja = " & Gl_Caja & ""
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				Dim reader = cmd.ExecuteReader()
				While reader.Read()
					If Not IsDBNull(reader("montoApertura")) Then
						Long.TryParse(reader("montoApertura").ToString(), Apertura)
					End If
                End While
                mycon.Close()
                Return Apertura
            Catch ex As Exception
				RegistrarLog(ex.Message, "CierreTurno", "TraerApertura")
				Return 0
			End Try
		End Using
	End Function

	Private Function TraerTotalDepositos(ByRef FechaTurno As String, ByRef idTurno As String)
        Dim Total As Long = 0
        Using mycon As New OdbcConnection(myStringConnection)
			Try
				Dim sql = "select COALESCE(sum(d.MontoEfectivo), 0) as Total from Depositos d inner join Depositos_ID i on d.Id_Correlativo = i.Id_Deposito where i.FechaTurno = " & SqlFecha(FechaTurno) & " AND turno = " & idTurno & " AND Caja = " & Gl_Caja & ""
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				Dim reader = cmd.ExecuteReader()
				While reader.Read()
					If Not IsDBNull(reader("Total")) Then
						Long.TryParse(reader("Total").ToString(), Total)
					End If
                End While
                mycon.Close()
                Return Total
            Catch ex As Exception
				RegistrarLog(ex.Message, "CierreTurno", "TraerTotalDepositos")
				Return 0
			End Try
		End Using
	End Function

    Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
        FECHATURNO = TxtFecha.Text
        TURNO = TxtTurno.Text
        
		SetCierreTurno()
		'SetHistCierreCajaTurno()
		PrintDocument.Print()
		MsgBox("Turno cerrado exitosamente", vbOKOnly, "Sistema De Caja")
		CambioTurno()
		If GL_APERTURACAJAAUTO = 1 Then
			If AperturaCaja.CmbAtendedorInicial.Items.Count > 0 Then
				AperturaCaja.CmbAtendedorInicial.DataSource.Clear()
			End If
			AperturaCaja.ShowDialog()
		End If
		Close()
	End Sub

	'registrar cierre de turno
	Private Sub SetCierreTurno()
		Try
			Dim Apertura As String = LimpiarNumeroSql(Txt_Apertura.Text)
			Dim Monto As String = LimpiarNumeroSql(TxtTotal.Text)
            Dim MontoReal As String = Val(0)
            Dim BInicial As String = LimpiarNumeroSql(TxtBolDesde.Text)
            Dim BFinal As String = LimpiarNumeroSql(TxtBolHasta.Text)
            Dim Fecha2 As Date = Date.Now
            Dim TurnoMaximo As String = GL_TurnoMaximo
            Dim fechaSql As String = SqlFecha(Gl_FechaTurno)
            Dim fecha2Sql As String = SQL_CONVERT(Fecha2.ToString("yyyy-MM-dd HH:mm:ss"))
            Using mycon As New OdbcConnection(myStringConnection)
				mycon.Open()
				Dim sql = $"INSERT INTO HistCierreTurno([Fecha],[CodCaja],[Turno],[Apertura],[Monto],[MontoReal],[CInicial],[CFinal],[fecha2],[Maxturno]) " &
				$"VALUES({fechaSql}, '{Gl_Caja}', '{GL_TURNO}','{Apertura}','{Monto}','{MontoReal}','{BInicial}','{BFinal}',{fecha2Sql},'{TurnoMaximo}')"
				Dim cmd As New OdbcCommand(sql, mycon)
				cmd.ExecuteNonQuery()
			End Using
			SetHistCierreCajaTurno()
		Catch ex As Exception
			RegistrarLog(ex.Message, "CierreTurno", "SetCierreTurno")
		End Try
		
	End Sub

	Private Sub SetHistCierreCajaTurno()
		Try
			Dim Apertura As String = LimpiarNumeroSql(Txt_Apertura.Text)
			Dim fechaSql As String = SqlFecha(FECHATURNO)
			Dim MontoInicial As String = Val(0)
			Dim MontoFinal As String = Val(0)
			Using mycon As New OdbcConnection(myStringConnection)
				mycon.Open()
				Dim sqlDelete = $"DELETE FROM HistCierreCajaTurno WHERE Fecha = {fechaSql} AND CodCaja = '{Gl_Caja}' AND Turno = '{TURNO}'"
				Using cmdDelete As New OdbcCommand(sqlDelete, mycon)
					cmdDelete.ExecuteNonQuery()
				End Using

				For i = 0 To DgvFormaPago.Rows.Count - 1
					Dim pago As String = LimpiarNumeroSql(DgvFormaPago.Rows(i).Cells("pago").Value)
					Dim id = DgvFormaPago.Rows(i).Cells("id").Value
					Select Case id
						Case 1 'efectivo
							MontoInicial = LimpiarNumeroSql(TxtBolDesde.Text)
							MontoFinal = LimpiarNumeroSql(TxtBolHasta.Text)
						Case 2 'tarjeta
							MontoInicial = LimpiarNumeroSql(TxtFactCredDesde.Text)
							MontoFinal = LimpiarNumeroSql(TxtFactCredHasta.Text)
						Case 4 'credito
							MontoInicial = LimpiarNumeroSql(TxtFactContDesde.Text)
							MontoFinal = LimpiarNumeroSql(TxtFactContHasta.Text)
						Case Else
							MontoInicial = Val(0)
							MontoFinal = Val(0)
					End Select
					Dim sql = $"INSERT INTO HistCierreCajaTurno([Fecha],[Apertura],[CodCaja],[Turno],[Item],[CodFormaPago],[Monto],[BInicial],[BFinal],[Observaciones]) " &
					$"VALUES({fechaSql}, '{Apertura}', '{Gl_Caja}', '{TURNO}',{i + 1},{id},{pago},{MontoInicial},{MontoFinal},'{TxtObservacion.Text}')"
					Using cmd As New OdbcCommand(sql, mycon)
						cmd.ExecuteNonQuery()
					End Using
				Next
			End Using
		Catch ex As Exception
			RegistrarLog(ex.Message, "CierreTurno", "SetHistCierreCajaTurno")
		End Try
	End Sub

	Private sub CambioTurno()
        Try
            Dim Turno As Integer = cint(GL_TURNO)
			Dim FechaTurno As String = Gl_FechaTurno

            Turno = Turno + 1
			'Actualizar para que 3 sea turno maximo
            If Turno > GL_TurnoMaximo Then
                Turno = 1
				'cambiar fecha turno
                Dim dtFecha As Date = Date.Parse(FechaTurno)
                dtFecha = dtFecha.AddDays(1)
                FechaTurno = Format(dtFecha, "yyyy-MM-dd")	
            End If
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim FechaTurnoFormateada As String = " CONVERT(datetime, '" & CDate(FechaTurno).ToString("yyyy-MM-dd") & "', 120) "

                Dim sql = $"update turnos set turno ='{Turno}', fecha ={FechaTurnoFormateada} where CodCaja = '{Gl_Caja}'"
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
				FechaTurno = CDate(FechaTurno).ToString("dd/MM/yyyy")	
            End Using

            Gl_FechaTurno = FechaTurno
            GL_TURNO = Turno
			Caja.ActualizarTurno()

        Catch ex As Exception
			RegistrarLog(ex.Message, "CierreTurno", "CambioTurno")
		End Try
	End sub



	Private Sub PrintDocument_BeginPrint(sender As Object, e As Printing.PrintEventArgs) Handles PrintDocument.BeginPrint
		Try
			_ticketRecorder = New TicketRecorder()
			_indiceElementoImpresion = 0
			_offsetYImpresion = 0.0F
			_paperSizeImpresion = Nothing
			_paperSizeOriginal = PrintDocument.DefaultPageSettings.PaperSize

			ConstruirTicketCierre(_ticketRecorder)

			Dim alturaNecesaria As Integer = CInt(Math.Ceiling(_ticketRecorder.MaxY)) + 40
			If _paperSizeOriginal IsNot Nothing AndAlso alturaNecesaria > _paperSizeOriginal.Height Then
				Dim mejorPapel As Printing.PaperSize = Nothing
				Dim masAlto As Printing.PaperSize = Nothing
				For Each ps As Printing.PaperSize In PrintDocument.PrinterSettings.PaperSizes
					If Math.Abs(ps.Width - _paperSizeOriginal.Width) <= 30 AndAlso ps.Height > _paperSizeOriginal.Height Then
						If masAlto Is Nothing OrElse ps.Height > masAlto.Height Then
							masAlto = ps
						End If
						If ps.Height >= alturaNecesaria Then
							If mejorPapel Is Nothing OrElse ps.Height < mejorPapel.Height Then
								mejorPapel = ps
							End If
						End If
					End If
				Next
				_paperSizeImpresion = If(mejorPapel, masAlto)
				If _paperSizeImpresion IsNot Nothing Then
					PrintDocument.DefaultPageSettings.PaperSize = _paperSizeImpresion
				End If
			End If
		Catch ex As Exception
			RegistrarLog(ex.Message, "CierreTurno", "PrintDocument_BeginPrint")
		End Try
	End Sub

	Private Sub PrintDocument_QueryPageSettings(sender As Object, e As Printing.QueryPageSettingsEventArgs) Handles PrintDocument.QueryPageSettings
		If _paperSizeImpresion IsNot Nothing Then
			e.PageSettings.PaperSize = _paperSizeImpresion
		End If
	End Sub

	Private Sub PrintDocument_EndPrint(sender As Object, e As Printing.PrintEventArgs) Handles PrintDocument.EndPrint
		Try
			If _paperSizeOriginal IsNot Nothing AndAlso _paperSizeImpresion IsNot Nothing Then
				PrintDocument.DefaultPageSettings.PaperSize = _paperSizeOriginal
			End If
		Finally
			_ticketRecorder = Nothing
			_paperSizeImpresion = Nothing
			_indiceElementoImpresion = 0
			_offsetYImpresion = 0.0F
		End Try
	End Sub

	Private Sub PrintDocument_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument.PrintPage
		Try
			e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit
			e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None

			If _ticketRecorder Is Nothing Then
				_ticketRecorder = New TicketRecorder()
				_indiceElementoImpresion = 0
				_offsetYImpresion = 0.0F
				ConstruirTicketCierre(_ticketRecorder)
			End If

			Dim altoPagina As Single = e.PageBounds.Height - 20.0F
			If altoPagina < 200.0F Then
				altoPagina = 1100.0F
			End If

			Dim elementos = _ticketRecorder.Elementos
			Dim totalElementos As Integer = elementos.Count
			Dim filasEnEstaPagina As Integer = 0

			While _indiceElementoImpresion < totalElementos
				Dim rowStart As Integer = _indiceElementoImpresion
				Dim rowTopY As Single = elementos(rowStart).TopY
				Dim rowMaxBottomY As Single = elementos(rowStart).BottomY
				Dim rowEnd As Integer = rowStart

				While (rowEnd + 1) < totalElementos AndAlso Math.Abs(elementos(rowEnd + 1).TopY - rowTopY) < 4.0F
					rowEnd += 1
					If elementos(rowEnd).BottomY > rowMaxBottomY Then
						rowMaxBottomY = elementos(rowEnd).BottomY
					End If
				End While

				If filasEnEstaPagina > 0 AndAlso (rowMaxBottomY - _offsetYImpresion) > altoPagina Then
					_offsetYImpresion = rowTopY - 15.0F
					e.HasMorePages = True
					Return
				End If

				For idx As Integer = rowStart To rowEnd
					Dim elem = elementos(idx)
					If elem.EsLinea Then
						Using pen As New Pen(Color.Black, elem.PenWidth)
							e.Graphics.DrawLine(pen, New PointF(elem.P1.X, elem.P1.Y - _offsetYImpresion), New PointF(elem.P2.X, elem.P2.Y - _offsetYImpresion))
						End Using
					Else
						Using f As New Font("Arial", elem.FontSize, elem.FontStyle), sf As New StringFormat With {.Alignment = elem.Align, .LineAlignment = elem.LineAlign, .FormatFlags = StringFormatFlags.NoWrap, .Trimming = StringTrimming.EllipsisCharacter}
							Dim r As New RectangleF(elem.Rect.X, elem.Rect.Y - _offsetYImpresion, elem.Rect.Width, elem.Rect.Height)
							e.Graphics.DrawString(elem.Texto, f, Brushes.Black, r, sf)
						End Using
					End If
				Next

				_indiceElementoImpresion = rowEnd + 1
				filasEnEstaPagina += 1
			End While

			e.HasMorePages = False
		Catch ex As Exception
			RegistrarLog(ex.Message, "CierreTurno", "PrintDocument_PrintPage")
			e.HasMorePages = False
		End Try
	End Sub

	Private Function ValorDecimal(valor As Object) As Decimal
		If valor Is Nothing OrElse IsDBNull(valor) Then Return 0D
		Dim num As Decimal
		If TypeOf valor Is Decimal OrElse TypeOf valor Is Double OrElse TypeOf valor Is Single OrElse TypeOf valor Is Integer OrElse TypeOf valor Is Long Then
			Return Convert.ToDecimal(valor)
		End If
		If Decimal.TryParse(valor.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.CurrentCulture, num) Then
			Return num
		End If
		If Decimal.TryParse(valor.ToString(), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, num) Then
			Return num
		End If
		Return 0D
	End Function

	Private Function FormatearDinero(valor As Object) As String
		Dim n As Decimal = Math.Round(ValorDecimal(valor), 0, MidpointRounding.AwayFromZero)
		If n < 0D Then
			Return "-$" & FormatNumber(Math.Abs(n), 0)
		End If
		Return "$" & FormatNumber(n, 0)
	End Function

	Private Function FormatearCantidad(valor As Object) As String
		Dim n As Decimal = Math.Round(ValorDecimal(valor), 0, MidpointRounding.AwayFromZero)
		Return FormatNumber(n, 0)
	End Function

	Private Sub DibujarLineaFuerte(g As TicketRecorder, y As Single)
		Using pen As New Pen(Color.Black, 1.6F)
			g.DrawLine(pen, New PointF(0, y), New PointF(280, y))
		End Using
	End Sub

	Private Sub DibujarLineaSuave(g As TicketRecorder, y As Single)
		Using pen As New Pen(Color.Black, 0.75F)
			g.DrawLine(pen, New PointF(0, y), New PointF(280, y))
		End Using
	End Sub

	Private Sub DibujarInicioSeccion(g As TicketRecorder, ByRef salto As Integer, titulo As String, fTitulo As Font, sfCenter As StringFormat)
		salto += 4
		DibujarLineaFuerte(g, salto)
		salto += 5
		g.DrawString(titulo, fTitulo, Brushes.Black, New Rectangle(0, salto, 280, 14), sfCenter)
		salto += 16
	End Sub

	Private Sub DibujarGrupoDocumento(
		g As TicketRecorder,
		ByRef salto As Integer,
		tituloGrupo As String,
		labelSubtotal As String,
		filas As (Nombre As String, Emitidas As Decimal, Cantidad As Decimal, Total As Decimal)(),
		totEmit As Decimal,
		totCant As Decimal,
		totMonto As Decimal,
		omitirSinMovimiento As Boolean,
		fEnc As Font,
		fDet As Font,
		fSub As Font,
		sfLeft As StringFormat,
		sfRight As StringFormat)

		If omitirSinMovimiento AndAlso totEmit = 0D AndAlso totCant = 0D AndAlso totMonto = 0D Then
			Return
		End If

		g.DrawString(tituloGrupo, fEnc, Brushes.Black, New Rectangle(0, salto, 275, 12), sfLeft)
		salto += 13

		For Each fila In filas
			If omitirSinMovimiento AndAlso fila.Emitidas = 0D AndAlso fila.Cantidad = 0D AndAlso fila.Total = 0D Then
				Continue For
			End If
			g.DrawString(fila.Nombre, fDet, Brushes.Black, New Rectangle(0, salto, 120, 12), sfLeft)
			g.DrawString(FormatearCantidad(fila.Emitidas), fDet, Brushes.Black, New Rectangle(122, salto, 32, 12), sfRight)
			g.DrawString(FormatearCantidad(fila.Cantidad), fDet, Brushes.Black, New Rectangle(156, salto, 44, 12), sfRight)
			g.DrawString(FormatearDinero(fila.Total), fDet, Brushes.Black, New Rectangle(202, salto, 73, 12), sfRight)
			salto += 12
		Next

		salto += 1
		DibujarLineaSuave(g, salto)
		salto += 3

		g.DrawString(labelSubtotal, fSub, Brushes.Black, New Rectangle(0, salto, 120, 13), sfLeft)
		g.DrawString(FormatearCantidad(totEmit), fSub, Brushes.Black, New Rectangle(122, salto, 32, 13), sfRight)
		g.DrawString(FormatearCantidad(totCant), fSub, Brushes.Black, New Rectangle(156, salto, 44, 13), sfRight)
		g.DrawString(FormatearDinero(totMonto), fSub, Brushes.Black, New Rectangle(202, salto, 73, 13), sfRight)
		salto += 16
	End Sub

	Private Sub DibujarInformePorAtendedor(
		g As TicketRecorder,
		ByRef salto As Integer,
		tituloSeccion As String,
		tituloColumna As String,
		dtAtendedores As DataTable,
		obtenerDetalle As Func(Of Object, DataTable),
		omitirSinMovimiento As Boolean,
		fTitulo As Font,
		fEnc As Font,
		fDet As Font,
		fSub As Font,
		fTot As Font,
		sfCenter As StringFormat,
		sfLeft As StringFormat,
		sfRight As StringFormat)

		DibujarInicioSeccion(g, salto, tituloSeccion, fTitulo, sfCenter)

		Dim totalGeneralCant As Decimal = 0D
		Dim totalGeneralMonto As Decimal = 0D

		For i = 0 To dtAtendedores.Rows.Count - 1
			Dim dtDetalle = obtenerDetalle(dtAtendedores.Rows(i).Item("vendedores"))
			If omitirSinMovimiento Then
				Dim tieneMov = False
				For Each row As DataRow In dtDetalle.Rows
					If ValorDecimal(row("cantidad")) <> 0D OrElse ValorDecimal(row("total")) <> 0D Then
						tieneMov = True
						Exit For
					End If
				Next
				If Not tieneMov Then Continue For
			End If

			g.DrawString("VENDEDOR: " & dtAtendedores.Rows(i).Item("nombre").ToString(), fEnc, Brushes.Black, New Rectangle(0, salto, 275, 12), sfLeft)
			salto += 13

			g.DrawString(tituloColumna, fEnc, Brushes.Black, New Rectangle(0, salto, 150, 12), sfLeft)
			g.DrawString("CANT.", fEnc, Brushes.Black, New Rectangle(152, salto, 48, 12), sfRight)
			g.DrawString("TOTAL", fEnc, Brushes.Black, New Rectangle(202, salto, 73, 12), sfRight)
			salto += 13
			DibujarLineaSuave(g, salto)
			salto += 3

			Dim vendCant As Decimal = 0D
			Dim vendMonto As Decimal = 0D

			For Each row As DataRow In dtDetalle.Rows
				Dim cant As Decimal = ValorDecimal(row("cantidad"))
				Dim tot As Decimal = ValorDecimal(row("total"))
				If omitirSinMovimiento AndAlso cant = 0D AndAlso tot = 0D Then
					Continue For
				End If
				g.DrawString(row("Descripcion").ToString(), fDet, Brushes.Black, New Rectangle(0, salto, 150, 12), sfLeft)
				g.DrawString(FormatearCantidad(cant), fDet, Brushes.Black, New Rectangle(152, salto, 48, 12), sfRight)
				g.DrawString(FormatearDinero(tot), fDet, Brushes.Black, New Rectangle(202, salto, 73, 12), sfRight)
				vendCant += cant
				vendMonto += tot
				salto += 12
			Next

			salto += 1
			DibujarLineaSuave(g, salto)
			salto += 3

			g.DrawString("SUBTOTAL ATENDEDOR", fSub, Brushes.Black, New Rectangle(0, salto, 150, 13), sfLeft)
			g.DrawString(FormatearCantidad(vendCant), fSub, Brushes.Black, New Rectangle(152, salto, 48, 13), sfRight)
			g.DrawString(FormatearDinero(vendMonto), fSub, Brushes.Black, New Rectangle(202, salto, 73, 13), sfRight)
			salto += 16

			totalGeneralCant += vendCant
			totalGeneralMonto += vendMonto
		Next

		DibujarLineaSuave(g, salto)
		salto += 3
		g.DrawString("TOTAL GENERAL", fTot, Brushes.Black, New Rectangle(0, salto, 150, 14), sfLeft)
		g.DrawString(FormatearCantidad(totalGeneralCant), fTot, Brushes.Black, New Rectangle(152, salto, 48, 14), sfRight)
		g.DrawString(FormatearDinero(totalGeneralMonto), fTot, Brushes.Black, New Rectangle(202, salto, 73, 14), sfRight)
		salto += 16
	End Sub

	Private Sub ConstruirTicketCierre(g As TicketRecorder)
		Dim fTituloPrincipal As Font = Nothing
		Dim fTituloSeccion As Font = Nothing
		Dim fMetaBold As Font = Nothing
		Dim fMetaReg As Font = Nothing
		Dim fEncabezado As Font = Nothing
		Dim fDetalle As Font = Nothing
		Dim fSubtotal As Font = Nothing
		Dim fTotal As Font = Nothing
		Dim fTotalArqueo As Font = Nothing

		Try
			If Not Me.Visible Then
				FECHATURNO = Gl_FechaTurno
				TURNO = GL_TURNO
			End If
			Dim dtConfig = GetConfigCierreTurno()

			Dim INFORME_VENTAS_POR_ATENDEDORES As Boolean = False
			Dim INFORME_VENTAS_DEPTO_POR_ATENDEDOR As Boolean = False
			Dim INFORME_VENTAS_POR_DEPARTAMENTO As Boolean = False
			Dim INFORME_TOTAL_DESCUENTOS As Boolean = False
			Dim INFORME_VENTAS_POR_DOCUMENTOS As Boolean = False
			Dim INFORME_VENTAS_POR_FORMAPAGO As Boolean = False
			Dim INFORME_OMITIR_SIN_MOVIMIENTO As Boolean = True

			For x = 0 To dtConfig.Rows.Count - 1
				Dim param As String = dtConfig.Rows(x).Item("parametro").ToString()
				Dim valActivo As Boolean = (dtConfig.Rows(x).Item("Variable").ToString().Trim() = "1")
				Select Case param
					Case "INFORME_VENTAS_POR_ATENDEDORES"
						INFORME_VENTAS_POR_ATENDEDORES = valActivo
					Case "INFORME_VENTAS_DEPTO_POR_ATENDEDOR"
						INFORME_VENTAS_DEPTO_POR_ATENDEDOR = valActivo
					Case "INFORME_VENTAS_POR_DEPARTAMENTO"
						INFORME_VENTAS_POR_DEPARTAMENTO = valActivo
					Case "INFORME_TOTAL_DESCUENTOS"
						INFORME_TOTAL_DESCUENTOS = False
					Case "INFORME_VENTAS_POR_DOCUMENTOS"
						INFORME_VENTAS_POR_DOCUMENTOS = valActivo
					Case "INFORME_VENTAS_POR_FORMAPAGO"
						INFORME_VENTAS_POR_FORMAPAGO = valActivo
					Case "INFORME_OMITIR_SIN_MOVIMIENTO"
						INFORME_OMITIR_SIN_MOVIMIENTO = valActivo
				End Select
			Next

			' Fuentes aumentadas aproximadamente 1 px y en negrita para mejorar
			' la nitidez en impresión térmica sin cambiar el espaciado compacto.
			fTituloPrincipal = New Font("Arial", 9.75F, FontStyle.Bold)
			fTituloSeccion = New Font("Arial", 8.75F, FontStyle.Bold)
			fMetaBold = New Font("Arial", 8.25F, FontStyle.Bold)
			fMetaReg = New Font("Arial", 8.25F, FontStyle.Bold)
			fEncabezado = New Font("Arial", 7.75F, FontStyle.Bold)
			fDetalle = New Font("Arial", 7.75F, FontStyle.Bold)
			fSubtotal = New Font("Arial", 8.25F, FontStyle.Bold)
			fTotal = New Font("Arial", 8.75F, FontStyle.Bold)
			fTotalArqueo = New Font("Arial", 8.25F, FontStyle.Bold)

			Dim stringFormatCenter As New StringFormat With {
				.Alignment = StringAlignment.Center,
				.LineAlignment = StringAlignment.Center
			}
			Dim stringFormatLeft As New StringFormat With {
				.Alignment = StringAlignment.Near,
				.LineAlignment = StringAlignment.Center
			}
			Dim stringFormatRight As New StringFormat With {
				.Alignment = StringAlignment.Far,
				.LineAlignment = StringAlignment.Center
			}

			' Precalcular totales de documentos siempre (necesario para TOTALES CAJA)
			Dim total_contado_facturas = CP_Totales("facturas", 1)
			Dim total_contado_gdespacho = CP_Totales("gdespacho", 1)
			Dim total_contado_boletas = CP_Totales("boletas", 1)
			Dim cp_total_contado_emitidas As Decimal = ValorDecimal(total_contado_facturas.Rows(0).Item(0)) + ValorDecimal(total_contado_gdespacho.Rows(0).Item(0)) + ValorDecimal(total_contado_boletas.Rows(0).Item(0))
			Dim cp_total_contado_cantidad As Decimal = ValorDecimal(total_contado_facturas.Rows(1).Item(0)) + ValorDecimal(total_contado_gdespacho.Rows(1).Item(0)) + ValorDecimal(total_contado_boletas.Rows(1).Item(0))
			Dim cp_total_contado_total As Decimal = ValorDecimal(total_contado_facturas.Rows(2).Item(0)) + ValorDecimal(total_contado_gdespacho.Rows(2).Item(0)) + ValorDecimal(total_contado_boletas.Rows(2).Item(0))

			Dim total_credito_facturas = CP_Totales("facturas", 2)
			Dim total_credito_gdespacho = CP_Totales("gdespacho", 2)
			Dim total_credito_boletas = CP_Totales("boletas", 2)
			Dim cp_total_credito_emitidas As Decimal = ValorDecimal(total_credito_facturas.Rows(0).Item(0)) + ValorDecimal(total_credito_gdespacho.Rows(0).Item(0)) + ValorDecimal(total_credito_boletas.Rows(0).Item(0))
			Dim cp_total_credito_cantidad As Decimal = ValorDecimal(total_credito_facturas.Rows(1).Item(0)) + ValorDecimal(total_credito_gdespacho.Rows(1).Item(0)) + ValorDecimal(total_credito_boletas.Rows(1).Item(0))
			Dim cp_total_credito_total As Decimal = ValorDecimal(total_credito_facturas.Rows(2).Item(0)) + ValorDecimal(total_credito_gdespacho.Rows(2).Item(0)) + ValorDecimal(total_credito_boletas.Rows(2).Item(0))

			Dim total_storage_facturas = CP_Totales("gdespacho", 3)
			Dim cp_total_storage_emitidas As Decimal = ValorDecimal(total_storage_facturas.Rows(0).Item(0))
			Dim cp_total_storage_cantidad As Decimal = ValorDecimal(total_storage_facturas.Rows(1).Item(0))
			Dim cp_total_storage_total As Decimal = ValorDecimal(total_storage_facturas.Rows(2).Item(0))

			Dim total_turno_emitidas As Decimal = cp_total_contado_emitidas + cp_total_credito_emitidas + cp_total_storage_emitidas
			Dim total_turno_cantidad As Decimal = cp_total_contado_cantidad + cp_total_credito_cantidad + cp_total_storage_cantidad
			Dim total_turno_total As Decimal = cp_total_contado_total + cp_total_credito_total + cp_total_storage_total
			Dim total_dte As Decimal = total_turno_total

			Dim dtAtendedoresPorTurno = GetAtendedoresPorTurno()
			Dim ventasPorDepartamento = TotalPorDepartamento()
			Dim DepositosPorVendedor = GetDepositosTotalPorVendedor()
			Dim TotalDepositosPorVendedor As Decimal = 0D
			For x = 0 To DepositosPorVendedor.Rows.Count - 1
				TotalDepositosPorVendedor += ValorDecimal(DepositosPorVendedor.Rows(x).Item("total"))
			Next
			Dim MinMaxDepositos = GetMinMaxDepositosId()

			' --- Encabezado compacto ---
			Dim Salto As Integer = 12
			Dim NroApertura As String = Aperturacaja.GetLastIdApertura()
			Dim TextoDocumento As String = "CIERRE DE CAJA NRO " & FormatearCantidad(LimpiarNumeroSql(NroApertura))
			g.DrawString(TextoDocumento, fTituloPrincipal, Brushes.Black, New Rectangle(0, Salto, 280, 15), stringFormatCenter)
			Salto += 16
			DibujarLineaFuerte(g, Salto)
			Salto += 5

			g.DrawString("Fecha Turno:", fMetaBold, Brushes.Black, New Rectangle(0, Salto, 72, 13), stringFormatLeft)
			g.DrawString(If(FECHATURNO, "").ToString(), fMetaReg, Brushes.Black, New Rectangle(72, Salto, 96, 13), stringFormatLeft)
			g.DrawString($"Caja: {Gl_Caja}   Turno: {TURNO}", fMetaBold, Brushes.Black, New Rectangle(168, Salto, 107, 13), stringFormatRight)
			Salto += 13

			g.DrawString("Fecha Imp:", fMetaBold, Brushes.Black, New Rectangle(0, Salto, 72, 13), stringFormatLeft)
			g.DrawString(If(Gl_FECHAYHORAACTUAL, "").ToString(), fMetaReg, Brushes.Black, New Rectangle(72, Salto, 203, 13), stringFormatLeft)
			Salto += 13

			Dim minDepStr As String = ""
			Dim maxDepStr As String = ""
			If MinMaxDepositos.Rows.Count > 0 Then
				If Not IsDBNull(MinMaxDepositos.Rows(0).Item("min")) Then minDepStr = MinMaxDepositos.Rows(0).Item("min").ToString().Trim()
				If Not IsDBNull(MinMaxDepositos.Rows(0).Item("max")) Then maxDepStr = MinMaxDepositos.Rows(0).Item("max").ToString().Trim()
			End If
			Dim hayDepositosEncabezado As Boolean = (Not String.IsNullOrEmpty(minDepStr) AndAlso Not String.IsNullOrEmpty(maxDepStr))
			If hayDepositosEncabezado Then
				g.DrawString("Depósitos:", fMetaBold, Brushes.Black, New Rectangle(0, Salto, 72, 13), stringFormatLeft)
				g.DrawString($"{minDepStr} - {maxDepStr}", fMetaReg, Brushes.Black, New Rectangle(72, Salto, 203, 13), stringFormatLeft)
				Salto += 13
			ElseIf Not INFORME_OMITIR_SIN_MOVIMIENTO Then
				g.DrawString("Depósitos:", fMetaBold, Brushes.Black, New Rectangle(0, Salto, 72, 13), stringFormatLeft)
				g.DrawString("Sin depósitos", fMetaReg, Brushes.Black, New Rectangle(72, Salto, 203, 13), stringFormatLeft)
				Salto += 13
			End If

			' --- 1. VENTAS POR DOCUMENTO ---
			If INFORME_VENTAS_POR_DOCUMENTOS Then
				DibujarInicioSeccion(g, Salto, "VENTAS POR DOCUMENTO", fTituloSeccion, stringFormatCenter)

				g.DrawString("DOCUMENTO", fEncabezado, Brushes.Black, New Rectangle(0, Salto, 120, 12), stringFormatLeft)
				g.DrawString("EMIT.", fEncabezado, Brushes.Black, New Rectangle(122, Salto, 32, 12), stringFormatRight)
				g.DrawString("CANT.", fEncabezado, Brushes.Black, New Rectangle(156, Salto, 44, 12), stringFormatRight)
				g.DrawString("TOTAL", fEncabezado, Brushes.Black, New Rectangle(202, Salto, 73, 12), stringFormatRight)
				Salto += 13
				DibujarLineaSuave(g, Salto)
				Salto += 4

				DibujarGrupoDocumento(
					g, Salto, "C. PAGO: CONTADO", "SUBTOTAL CONTADO",
					{
						("FACTURAS", ValorDecimal(total_contado_facturas.Rows(0).Item(0)), ValorDecimal(total_contado_facturas.Rows(1).Item(0)), ValorDecimal(total_contado_facturas.Rows(2).Item(0))),
						("G. DESPACHO", ValorDecimal(total_contado_gdespacho.Rows(0).Item(0)), ValorDecimal(total_contado_gdespacho.Rows(1).Item(0)), ValorDecimal(total_contado_gdespacho.Rows(2).Item(0))),
						("BOLETAS", ValorDecimal(total_contado_boletas.Rows(0).Item(0)), ValorDecimal(total_contado_boletas.Rows(1).Item(0)), ValorDecimal(total_contado_boletas.Rows(2).Item(0)))
					},
					cp_total_contado_emitidas, cp_total_contado_cantidad, cp_total_contado_total,
					INFORME_OMITIR_SIN_MOVIMIENTO, fEncabezado, fDetalle, fSubtotal, stringFormatLeft, stringFormatRight)

				DibujarGrupoDocumento(
					g, Salto, "C. PAGO: CRÉDITO", "SUBTOTAL CRÉDITO",
					{
						("FACTURAS", ValorDecimal(total_credito_facturas.Rows(0).Item(0)), ValorDecimal(total_credito_facturas.Rows(1).Item(0)), ValorDecimal(total_credito_facturas.Rows(2).Item(0))),
						("G. DESPACHO", ValorDecimal(total_credito_gdespacho.Rows(0).Item(0)), ValorDecimal(total_credito_gdespacho.Rows(1).Item(0)), ValorDecimal(total_credito_gdespacho.Rows(2).Item(0))),
						("BOLETAS", ValorDecimal(total_credito_boletas.Rows(0).Item(0)), ValorDecimal(total_credito_boletas.Rows(1).Item(0)), ValorDecimal(total_credito_boletas.Rows(2).Item(0)))
					},
					cp_total_credito_emitidas, cp_total_credito_cantidad, cp_total_credito_total,
					INFORME_OMITIR_SIN_MOVIMIENTO, fEncabezado, fDetalle, fSubtotal, stringFormatLeft, stringFormatRight)

				DibujarGrupoDocumento(
					g, Salto, "C. PAGO: STORAGE", "SUBTOTAL STORAGE",
					{
						("G. DESPACHO", cp_total_storage_emitidas, cp_total_storage_cantidad, cp_total_storage_total)
					},
					cp_total_storage_emitidas, cp_total_storage_cantidad, cp_total_storage_total,
					INFORME_OMITIR_SIN_MOVIMIENTO, fEncabezado, fDetalle, fSubtotal, stringFormatLeft, stringFormatRight)

				DibujarLineaSuave(g, Salto)
				Salto += 3
				g.DrawString("TOTAL TURNO", fTotal, Brushes.Black, New Rectangle(0, Salto, 120, 14), stringFormatLeft)
				g.DrawString(FormatearCantidad(total_turno_emitidas), fTotal, Brushes.Black, New Rectangle(122, Salto, 32, 14), stringFormatRight)
				g.DrawString(FormatearCantidad(total_turno_cantidad), fTotal, Brushes.Black, New Rectangle(156, Salto, 44, 14), stringFormatRight)
				g.DrawString(FormatearDinero(total_turno_total), fTotal, Brushes.Black, New Rectangle(202, Salto, 73, 14), stringFormatRight)
				Salto += 16
			End If

			' --- 2. VENTAS POR PRODUCTO POR ATENDEDOR ---
			If INFORME_VENTAS_POR_ATENDEDORES Then
				DibujarInformePorAtendedor(
					g, Salto, "VENTAS POR PRODUCTO POR ATENDEDOR", "PRODUCTO",
					dtAtendedoresPorTurno, Function(v) ProductosPorVendedor(v),
					INFORME_OMITIR_SIN_MOVIMIENTO,
					fTituloSeccion, fEncabezado, fDetalle, fSubtotal, fTotal,
					stringFormatCenter, stringFormatLeft, stringFormatRight)
			End If

			' --- 3. VENTAS POR DEPTO. POR ATENDEDOR ---
			If INFORME_VENTAS_DEPTO_POR_ATENDEDOR Then
				DibujarInformePorAtendedor(
					g, Salto, "VENTAS POR DEPTO. POR ATENDEDOR", "DEPARTAMENTO",
					dtAtendedoresPorTurno, Function(v) DepartamentosPorVendedor(v),
					INFORME_OMITIR_SIN_MOVIMIENTO,
					fTituloSeccion, fEncabezado, fDetalle, fSubtotal, fTotal,
					stringFormatCenter, stringFormatLeft, stringFormatRight)
			End If

			' --- 4. VENTAS POR FORMA DE PAGO ---
			If INFORME_VENTAS_POR_FORMAPAGO Then
				DibujarInicioSeccion(g, Salto, "VENTAS POR FORMA DE PAGO", fTituloSeccion, stringFormatCenter)

				g.DrawString("FORMA DE PAGO", fEncabezado, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
				g.DrawString("TOTAL", fEncabezado, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
				Salto += 13
				DibujarLineaSuave(g, Salto)
				Salto += 3

				Dim totales_x_forma_pago = TotalesXFormaPago()
				Dim totales_x_forma_pago_total As Decimal = 0D

				For x = 0 To totales_x_forma_pago.Rows.Count - 1
					Dim montoFp As Decimal = ValorDecimal(totales_x_forma_pago.Rows(x).Item("total"))
					totales_x_forma_pago_total += montoFp
					If INFORME_OMITIR_SIN_MOVIMIENTO AndAlso montoFp = 0D Then
						Continue For
					End If
					g.DrawString(totales_x_forma_pago.Rows(x).Item("nombre").ToString(), fDetalle, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
					g.DrawString(FormatearDinero(montoFp), fDetalle, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
					Salto += 12
				Next

				Salto += 1
				DibujarLineaSuave(g, Salto)
				Salto += 3
				g.DrawString("TOTAL FORMAS DE PAGO", fTotal, Brushes.Black, New Rectangle(0, Salto, 190, 14), stringFormatLeft)
				g.DrawString(FormatearDinero(totales_x_forma_pago_total), fTotal, Brushes.Black, New Rectangle(192, Salto, 83, 14), stringFormatRight)
				Salto += 16
			End If

			' --- 5. VENTAS POR DEPARTAMENTO ---
			If INFORME_VENTAS_POR_DEPARTAMENTO Then
				DibujarInicioSeccion(g, Salto, "VENTAS POR DEPARTAMENTO", fTituloSeccion, stringFormatCenter)

				g.DrawString("DEPARTAMENTO", fEncabezado, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
				g.DrawString("TOTAL", fEncabezado, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
				Salto += 13
				DibujarLineaSuave(g, Salto)
				Salto += 3

				Dim totalVentasPorDepartamento As Decimal = 0D
				For x = 0 To ventasPorDepartamento.Rows.Count - 1
					Dim montoDepto As Decimal = ValorDecimal(ventasPorDepartamento.Rows(x).Item("total"))
					totalVentasPorDepartamento += montoDepto
					If INFORME_OMITIR_SIN_MOVIMIENTO AndAlso montoDepto = 0D Then
						Continue For
					End If
					g.DrawString(ventasPorDepartamento.Rows(x).Item("nombre").ToString(), fDetalle, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
					g.DrawString(FormatearDinero(montoDepto), fDetalle, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
					Salto += 12
				Next

				Salto += 1
				DibujarLineaSuave(g, Salto)
				Salto += 3
				g.DrawString("TOTAL DEPARTAMENTOS", fTotal, Brushes.Black, New Rectangle(0, Salto, 190, 14), stringFormatLeft)
				g.DrawString(FormatearDinero(totalVentasPorDepartamento), fTotal, Brushes.Black, New Rectangle(192, Salto, 83, 14), stringFormatRight)
				Salto += 16
			End If

			' --- 6. DEPÓSITOS POR TURNO ---
			If Not INFORME_OMITIR_SIN_MOVIMIENTO OrElse DepositosPorVendedor.Rows.Count > 0 OrElse TotalDepositosPorVendedor <> 0D Then
				DibujarInicioSeccion(g, Salto, "DEPÓSITOS POR TURNO", fTituloSeccion, stringFormatCenter)

				g.DrawString("VENDEDOR", fEncabezado, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
				g.DrawString("TOTAL", fEncabezado, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
				Salto += 13
				DibujarLineaSuave(g, Salto)
				Salto += 3

				If DepositosPorVendedor.Rows.Count = 0 Then
					g.DrawString("Sin depósitos registrados", fDetalle, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
					g.DrawString(FormatearDinero(0), fDetalle, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
					Salto += 12
				Else
					For x = 0 To DepositosPorVendedor.Rows.Count - 1
						Dim vendDep As String = If(IsDBNull(DepositosPorVendedor.Rows(x).Item("vendedor")), "SIN VENDEDOR", DepositosPorVendedor.Rows(x).Item("vendedor").ToString())
						Dim montoDep As Decimal = ValorDecimal(DepositosPorVendedor.Rows(x).Item("total"))
						g.DrawString(vendDep, fDetalle, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
						g.DrawString(FormatearDinero(montoDep), fDetalle, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
						Salto += 12
					Next
				End If

				Salto += 1
				DibujarLineaSuave(g, Salto)
				Salto += 3
				g.DrawString("TOTAL DEPÓSITOS", fTotal, Brushes.Black, New Rectangle(0, Salto, 190, 14), stringFormatLeft)
				g.DrawString(FormatearDinero(TotalDepositosPorVendedor), fTotal, Brushes.Black, New Rectangle(192, Salto, 83, 14), stringFormatRight)
				Salto += 16
			End If

			' --- 7. TOTALES CAJA ---
			DibujarInicioSeccion(g, Salto, "TOTALES CAJA", fTituloSeccion, stringFormatCenter)

			Dim diferenciaCaja As Decimal = total_dte - cp_total_credito_total - TotalDepositosPorVendedor
			g.DrawString("TOTAL DTE", fDetalle, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
			g.DrawString(FormatearDinero(total_dte), fDetalle, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
			Salto += 12

			g.DrawString("TOTAL CRÉDITO", fDetalle, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
			g.DrawString(FormatearDinero(cp_total_credito_total), fDetalle, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
			Salto += 12

			g.DrawString("TOTAL DEPÓSITOS", fDetalle, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
			g.DrawString(FormatearDinero(TotalDepositosPorVendedor), fDetalle, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
			Salto += 13

			DibujarLineaSuave(g, Salto)
			Salto += 3
			g.DrawString("DIFERENCIA", fTotal, Brushes.Black, New Rectangle(0, Salto, 190, 14), stringFormatLeft)
			g.DrawString(FormatearDinero(diferenciaCaja), fTotal, Brushes.Black, New Rectangle(192, Salto, 83, 14), stringFormatRight)
			Salto += 16

			' --- 8. DESCUENTOS INCLUIDOS ---
			If INFORME_TOTAL_DESCUENTOS Then
				DibujarInicioSeccion(g, Salto, "DESCUENTOS INCLUIDOS", fTituloSeccion, stringFormatCenter)

				g.DrawString("DOCUMENTO", fEncabezado, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
				g.DrawString("TOTAL", fEncabezado, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
				Salto += 13
				DibujarLineaSuave(g, Salto)
				Salto += 3

				Dim descuentosPorTD = TotalDescuentosPorTipoDoc()
				Dim descGuia As Decimal = ValorDecimal(descuentosPorTD.Rows(2).Item("total"))
				Dim descBol As Decimal = ValorDecimal(descuentosPorTD.Rows(0).Item("total"))
				Dim descFact As Decimal = ValorDecimal(descuentosPorTD.Rows(1).Item("total"))
				Dim totalDescuentos As Decimal = descBol + descFact + descGuia

				For Each itemDesc In {("GUÍA DE DESPACHO", descGuia), ("BOLETA ELECTRÓNICA", descBol), ("FACTURA ELECTRÓNICA", descFact)}
					If INFORME_OMITIR_SIN_MOVIMIENTO AndAlso itemDesc.Item2 = 0D Then
						Continue For
					End If
					g.DrawString(itemDesc.Item1, fDetalle, Brushes.Black, New Rectangle(0, Salto, 190, 12), stringFormatLeft)
					g.DrawString(FormatearDinero(itemDesc.Item2), fDetalle, Brushes.Black, New Rectangle(192, Salto, 83, 12), stringFormatRight)
					Salto += 12
				Next

				Salto += 1
				DibujarLineaSuave(g, Salto)
				Salto += 3
				g.DrawString("TOTAL DESCUENTOS", fTotal, Brushes.Black, New Rectangle(0, Salto, 190, 14), stringFormatLeft)
				g.DrawString(FormatearDinero(totalDescuentos), fTotal, Brushes.Black, New Rectangle(192, Salto, 83, 14), stringFormatRight)
				Salto += 16
			End If

			' --- 9. ARQUEO DE CAJA ---
			If GL_ARQUEOCAJA = 1 Then
				DibujarInicioSeccion(g, Salto, "ARQUEO DE CAJA", fTituloSeccion, stringFormatCenter)

				g.DrawString("F. PAGO", fEncabezado, Brushes.Black, New Rectangle(0, Salto, 81, 12), stringFormatLeft)
				g.DrawString("CALCULADO", fEncabezado, Brushes.Black, New Rectangle(82, Salto, 65, 12), stringFormatRight)
				g.DrawString("RECAUDADO", fEncabezado, Brushes.Black, New Rectangle(148, Salto, 67, 12), stringFormatRight)
				g.DrawString("DIFERENCIA", fEncabezado, Brushes.Black, New Rectangle(216, Salto, 64, 12), stringFormatRight)
				Salto += 13
				DibujarLineaSuave(g, Salto)
				Salto += 3

				Dim dtArqueo = ArqueoCaja(FECHATURNO, TURNO)
				Dim CierreCajaTurno = HistoricoCierreCajaTurno(FECHATURNO, TURNO)
				Dim totalCalculado As Decimal = 0D
				Dim totalRecaudado As Decimal = 0D
				Dim totalDiferencia As Decimal = 0D

				If dtArqueo.Rows.Count > 0 Then
					For x = 0 To dtArqueo.Rows.Count - 1
						Dim codArqueo As String = dtArqueo.Rows(x).Item("cod").ToString().Trim()
						For i = 0 To CierreCajaTurno.Rows.Count - 1
							If codArqueo = CierreCajaTurno.Rows(i).Item("id").ToString().Trim() Then
								Dim fpago As String = dtArqueo.Rows(x).Item("nombre").ToString()
								Dim recaudado As Decimal = ValorDecimal(dtArqueo.Rows(x).Item("total"))
								Dim calculado As Decimal = ValorDecimal(CierreCajaTurno.Rows(i).Item("pago"))
								Dim difArqueo As Decimal = calculado - recaudado

								totalCalculado += calculado
								totalRecaudado += recaudado
								totalDiferencia += difArqueo

								If Not INFORME_OMITIR_SIN_MOVIMIENTO OrElse calculado <> 0D OrElse recaudado <> 0D Then
									g.DrawString(fpago, fDetalle, Brushes.Black, New Rectangle(0, Salto, 81, 12), stringFormatLeft)
									g.DrawString(FormatearDinero(calculado), fDetalle, Brushes.Black, New Rectangle(82, Salto, 65, 12), stringFormatRight)
									g.DrawString(FormatearDinero(recaudado), fDetalle, Brushes.Black, New Rectangle(148, Salto, 67, 12), stringFormatRight)
									g.DrawString(FormatearDinero(difArqueo), fDetalle, Brushes.Black, New Rectangle(216, Salto, 64, 12), stringFormatRight)
									Salto += 12
								End If
								Exit For
							End If
						Next
					Next
				End If

				Salto += 1
				DibujarLineaSuave(g, Salto)
				Salto += 3
				g.DrawString("TOTAL ARQUEO", fTotalArqueo, Brushes.Black, New Rectangle(0, Salto, 87, 13), stringFormatLeft)
				g.DrawString(FormatearDinero(totalCalculado), fTotalArqueo, Brushes.Black, New Rectangle(88, Salto, 59, 13), stringFormatRight)
				g.DrawString(FormatearDinero(totalRecaudado), fTotalArqueo, Brushes.Black, New Rectangle(148, Salto, 67, 13), stringFormatRight)
				g.DrawString(FormatearDinero(totalDiferencia), fTotalArqueo, Brushes.Black, New Rectangle(216, Salto, 64, 13), stringFormatRight)
				Salto += 16
			End If

			Salto += 2
			DibujarLineaFuerte(g, Salto)

		Catch ex As Exception
			RegistrarLog(ex.Message, "CierreTurno", "ConstruirTicketCierre")
		Finally
			If fTituloPrincipal IsNot Nothing Then fTituloPrincipal.Dispose()
			If fTituloSeccion IsNot Nothing Then fTituloSeccion.Dispose()
			If fMetaBold IsNot Nothing Then fMetaBold.Dispose()
			If fMetaReg IsNot Nothing Then fMetaReg.Dispose()
			If fEncabezado IsNot Nothing Then fEncabezado.Dispose()
			If fDetalle IsNot Nothing Then fDetalle.Dispose()
			If fSubtotal IsNot Nothing Then fSubtotal.Dispose()
			If fTotal IsNot Nothing Then fTotal.Dispose()
			If fTotalArqueo IsNot Nothing Then fTotalArqueo.Dispose()
		End Try
	End Sub

	Private Function GetMinMaxDepositosId() As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = $"SELECT MIN(Id_Deposito) AS min, MAX(Id_Deposito) AS max " &
					"FROM Depositos_ID " &
					$"WHERE FechaTurno = {SqlFecha(FECHATURNO)} and Turno = {TURNO} and Caja = {Gl_Caja}"
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Function GetDepositosTotalPorVendedor() As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = $"SELECT v.Nombre as vendedor, SUM(d.MontoEfectivo) as total " &
					"FROM Depositos_ID di " &
					"LEFT JOIN Vendedor v ON v.Vendedor = di.TAG " &
					"LEFT JOIN Depositos d ON d.Id_Correlativo = di.Id_Deposito " &
					$"WHERE FechaTurno = {SqlFecha(FECHATURNO)} and Turno = {TURNO} and Caja = {Gl_Caja} " &
					"GROUP BY v.Nombre"
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Function TotalDescuentosPorTipoDoc() As DataTable 'total descuentos por tipo documento
		Using mycon As New OdbcConnection(myStringConnection)
			Dim fechaSql As String = SqlFecha(FECHATURNO)
			Dim sql = ""
			sql = "SELECT COALESCE(SUM(db.[Desc]),0) as total " &
				"FROM EncBoleta eb " &
				"LEFT JOIN DetBoleta db ON db.NroFact = eb.NroFact AND db.tpdoc = eb.tpdoc " &
				"WHERE " &
					$"eb.FechaTurno = {fechaSql} " &
					$"AND eb.idturno = {TURNO} " &
				"UNION ALL " &
				"SELECT COALESCE(SUM(df.[Desc]),0) as total " &
				"FROM EncFactura ef " &
				"LEFT JOIN DetFactura df ON df.NroFact = ef.NroFact AND df.tpdoc = ef.TpDoc " &
				"WHERE " &
					$"ef.FechaTurno = {fechaSql} " &
					$"AND ef.Turno = {TURNO} " &
				"UNION ALL " &
				"SELECT COALESCE(SUM(dd.[Desc]),0) as total " &
				"FROM EncDespacho ed " &
				"LEFT JOIN DetDespacho dd ON dd.NroFact = ed.NroFact AND dd.tpdoc = ed.TpDoc " &
				"WHERE " &
					$"ed.FechaTurno = {fechaSql} " &
					$"AND ed.Turno = {TURNO}"
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Function TotalPorDepartamento() As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim fechaSql As String = SqlFecha(FECHATURNO)
			Dim sql = ""
			sql = "SELECT d.CodDepto as cod, COALESCE(d.Descripcion, 'SIN DEPARTAMENTO') as nombre, COALESCE(SUM(db.Unitario * db.Cantidad),0) AS total " &
				"FROM EncBoleta eb " &
				"LEFT JOIN DetBoleta db ON db.NroFact = eb.NroFact AND db.tpdoc = eb.tpdoc " &
				"LEFT JOIN Articulos a ON a.CodArti = db.CodArticulo " &
				"LEFT JOIN Departamentos d ON d.CodDepto = a.CodDepto " &
				$"WHERE eb.FechaTurno = {fechaSql} " &
				$"AND eb.idturno = {TURNO} " &
				"GROUP BY d.CodDepto, COALESCE(d.Descripcion, 'SIN DEPARTAMENTO') " &
				"UNION ALL " &
				"SELECT d.CodDepto as cod, COALESCE(d.Descripcion, 'SIN DEPARTAMENTO') as nombre, COALESCE(SUM(df.Pbruto * df.Cantidad),0) AS total " &
				"FROM EncFactura ef " &
				"LEFT JOIN DetFactura df ON df.NroFact = ef.NroFact AND df.tpdoc = ef.TpDoc " &
				"LEFT JOIN Articulos a ON a.CodArti = df.CodArticulo " &
				"LEFT JOIN Departamentos d ON d.CodDepto = a.CodDepto " &
				$"WHERE ef.FechaTurno = {fechaSql} " &
				$"AND ef.Turno = {TURNO} " &
				"GROUP BY d.CodDepto, COALESCE(d.Descripcion, 'SIN DEPARTAMENTO') " &
				"UNION ALL " &
				"SELECT d.CodDepto as cod, COALESCE(d.Descripcion, 'SIN DEPARTAMENTO') as nombre, COALESCE(SUM(dd.Pbruto * dd.Cantidad),0) AS total " &
				"FROM EncDespacho ed " &
				"LEFT JOIN DetDespacho dd ON dd.NroFact = ed.NroFact AND dd.tpdoc = ed.TpDoc " &
				"LEFT JOIN Articulos a ON a.CodArti = dd.CodArticulo " &
				"LEFT JOIN Departamentos d ON d.CodDepto = a.CodDepto " &
				$"WHERE ed.FechaTurno = {fechaSql} " &
				$"AND ed.Turno = {TURNO} " &
				"GROUP BY d.CodDepto, COALESCE(d.Descripcion, 'SIN DEPARTAMENTO')"
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Function ProductosPorVendedor(vendedor) As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim fechaSql As String = SqlFecha(FECHATURNO)
			Dim filtroVendedorBoleta As String
			Dim filtroVendedorFactura As String
			Dim filtroVendedorDespacho As String
			If IsDBNull(vendedor) OrElse vendedor Is Nothing OrElse String.IsNullOrWhiteSpace(vendedor.ToString()) Then
				filtroVendedorBoleta = "eb.Vendedor IS NULL"
				filtroVendedorFactura = "ef.Vendedor IS NULL"
				filtroVendedorDespacho = "ed.Vendedor IS NULL"
			Else
				filtroVendedorBoleta = $"eb.Vendedor = {vendedor}"
				filtroVendedorFactura = $"ef.Vendedor = {vendedor}"
				filtroVendedorDespacho = $"ed.Vendedor = {vendedor}"
			End If

			Dim sql = "SELECT foo.CodArticulo, foo.Descripcion, COALESCE(SUM(foo.cantidad), 0) AS cantidad, COALESCE(SUM(foo.total), 0) AS total FROM (" &
					"SELECT db.CodArticulo, COALESCE(art.Descripcion, CAST(db.CodArticulo AS VARCHAR(50)), '') AS Descripcion, COALESCE(SUM(db.Cantidad), 0) AS cantidad, COALESCE(SUM(db.Cantidad * db.Unitario), 0) AS total " &
					"FROM EncBoleta eb " &
					"INNER JOIN DetBoleta db ON db.NroFact = eb.NroFact AND db.tpdoc = eb.tpdoc " &
					"LEFT JOIN Articulos art ON db.CodArticulo = art.CodArti " &
					$"WHERE eb.FechaTurno = {fechaSql} AND {filtroVendedorBoleta} AND eb.idturno = {TURNO} AND COALESCE(db.espromo, 0) = 0 " &
					"GROUP BY db.CodArticulo, COALESCE(art.Descripcion, CAST(db.CodArticulo AS VARCHAR(50)), '') " &
					"UNION ALL " &
					"SELECT df.CodArticulo, COALESCE(art.Descripcion, CAST(df.CodArticulo AS VARCHAR(50)), '') AS Descripcion, COALESCE(SUM(df.Cantidad), 0) AS cantidad, COALESCE(SUM(df.Cantidad * df.pbruto), 0) AS total " &
					"FROM EncFactura ef " &
					"INNER JOIN DetFactura df ON df.NroFact = ef.NroFact AND df.tpdoc = ef.TpDoc " &
					"LEFT JOIN Articulos art ON df.CodArticulo = art.CodArti " &
					$"WHERE ef.FechaTurno = {fechaSql} AND {filtroVendedorFactura} AND ef.Turno = {TURNO} AND COALESCE(df.espromo, 0) = 0 " &
					"GROUP BY df.CodArticulo, COALESCE(art.Descripcion, CAST(df.CodArticulo AS VARCHAR(50)), '') " &
					"UNION ALL " &
					"SELECT dd.CodArticulo, COALESCE(art.Descripcion, CAST(dd.CodArticulo AS VARCHAR(50)), '') AS Descripcion, COALESCE(SUM(dd.Cantidad), 0) AS cantidad, COALESCE(SUM(dd.Cantidad * dd.pbruto), 0) AS total " &
					"FROM EncDespacho ed " &
					"INNER JOIN DetDespacho dd ON dd.NroFact = ed.NroFact AND dd.tpdoc = ed.TpDoc " &
					"LEFT JOIN Articulos art ON dd.CodArticulo = art.CodArti " &
					$"WHERE ed.FechaTurno = {fechaSql} AND {filtroVendedorDespacho} AND ed.Turno = {TURNO} AND COALESCE(dd.espromo, 0) = 0 " &
					"GROUP BY dd.CodArticulo, COALESCE(art.Descripcion, CAST(dd.CodArticulo AS VARCHAR(50)), '') " &
					"UNION ALL " &
					"SELECT db.CodArticulo, COALESCE(art.nombre, CAST(db.CodArticulo AS VARCHAR(50)), 'PROMO') AS Descripcion, COALESCE(SUM(db.Cantidad), 0) AS cantidad, COALESCE(SUM(db.Cantidad * db.Unitario), 0) AS total " &
					"FROM EncBoleta eb " &
					"INNER JOIN DetBoleta db ON db.NroFact = eb.NroFact AND db.tpdoc = eb.tpdoc " &
					"LEFT JOIN promociones art ON db.idpromo = art.id " &
					$"WHERE eb.FechaTurno = {fechaSql} AND {filtroVendedorBoleta} AND eb.idturno = {TURNO} AND db.espromo = 1 " &
					"GROUP BY db.CodArticulo, COALESCE(art.nombre, CAST(db.CodArticulo AS VARCHAR(50)), 'PROMO') " &
					"UNION ALL " &
					"SELECT df.CodArticulo, COALESCE(art.nombre, CAST(df.CodArticulo AS VARCHAR(50)), 'PROMO') AS Descripcion, COALESCE(SUM(df.Cantidad), 0) AS cantidad, COALESCE(SUM(df.Cantidad * df.pbruto), 0) AS total " &
					"FROM EncFactura ef " &
					"INNER JOIN DetFactura df ON df.NroFact = ef.NroFact AND df.tpdoc = ef.TpDoc " &
					"LEFT JOIN promociones art ON df.idpromo = art.id " &
					$"WHERE ef.FechaTurno = {fechaSql} AND {filtroVendedorFactura} AND ef.Turno = {TURNO} AND df.espromo = 1 " &
					"GROUP BY df.CodArticulo, COALESCE(art.nombre, CAST(df.CodArticulo AS VARCHAR(50)), 'PROMO') " &
					"UNION ALL " &
					"SELECT dd.CodArticulo, COALESCE(art.nombre, CAST(dd.CodArticulo AS VARCHAR(50)), 'PROMO') AS Descripcion, COALESCE(SUM(dd.Cantidad), 0) AS cantidad, COALESCE(SUM(dd.Cantidad * dd.pbruto), 0) AS total " &
					"FROM EncDespacho ed " &
					"INNER JOIN DetDespacho dd ON dd.NroFact = ed.NroFact AND dd.tpdoc = ed.TpDoc " &
					"LEFT JOIN promociones art ON dd.idpromo = art.id " &
					$"WHERE ed.FechaTurno = {fechaSql} AND {filtroVendedorDespacho} AND ed.Turno = {TURNO} AND dd.espromo = 1 " &
					"GROUP BY dd.CodArticulo, COALESCE(art.nombre, CAST(dd.CodArticulo AS VARCHAR(50)), 'PROMO') " &
					") AS foo " &
					"GROUP BY foo.CodArticulo, foo.Descripcion"
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Function DepartamentosPorVendedor(vendedor) As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim fechaSql As String = SqlFecha(FECHATURNO)
			Dim filtroVendedorBoleta As String
			Dim filtroVendedorFactura As String
			Dim filtroVendedorDespacho As String
			If IsDBNull(vendedor) OrElse vendedor Is Nothing OrElse String.IsNullOrWhiteSpace(vendedor.ToString()) Then
				filtroVendedorBoleta = "eb.Vendedor IS NULL"
				filtroVendedorFactura = "ef.Vendedor IS NULL"
				filtroVendedorDespacho = "ed.Vendedor IS NULL"
			Else
				filtroVendedorBoleta = $"eb.Vendedor = {vendedor}"
				filtroVendedorFactura = $"ef.Vendedor = {vendedor}"
				filtroVendedorDespacho = $"ed.Vendedor = {vendedor}"
			End If

			Dim sql = "SELECT foo.cod, foo.Descripcion, COALESCE(SUM(foo.cantidad), 0) AS cantidad, COALESCE(SUM(foo.total), 0) AS total FROM (" &
					"SELECT COALESCE(d.CodDepto, 0) AS cod, CASE WHEN COALESCE(db.espromo, 0) = 1 AND d.Descripcion IS NULL THEN 'PROMOCIONES' ELSE COALESCE(d.Descripcion, 'SIN DEPARTAMENTO') END AS Descripcion, COALESCE(SUM(db.Cantidad), 0) AS cantidad, COALESCE(SUM(db.Cantidad * db.Unitario), 0) AS total " &
					"FROM EncBoleta eb " &
					"INNER JOIN DetBoleta db ON db.NroFact = eb.NroFact AND db.tpdoc = eb.tpdoc " &
					"LEFT JOIN Articulos a ON a.CodArti = db.CodArticulo " &
					"LEFT JOIN Departamentos d ON d.CodDepto = a.CodDepto " &
					$"WHERE eb.FechaTurno = {fechaSql} AND {filtroVendedorBoleta} AND eb.idturno = {TURNO} " &
					"GROUP BY COALESCE(d.CodDepto, 0), CASE WHEN COALESCE(db.espromo, 0) = 1 AND d.Descripcion IS NULL THEN 'PROMOCIONES' ELSE COALESCE(d.Descripcion, 'SIN DEPARTAMENTO') END " &
					"UNION ALL " &
					"SELECT COALESCE(d.CodDepto, 0) AS cod, CASE WHEN COALESCE(df.espromo, 0) = 1 AND d.Descripcion IS NULL THEN 'PROMOCIONES' ELSE COALESCE(d.Descripcion, 'SIN DEPARTAMENTO') END AS Descripcion, COALESCE(SUM(df.Cantidad), 0) AS cantidad, COALESCE(SUM(df.Cantidad * df.Pbruto), 0) AS total " &
					"FROM EncFactura ef " &
					"INNER JOIN DetFactura df ON df.NroFact = ef.NroFact AND df.tpdoc = ef.TpDoc " &
					"LEFT JOIN Articulos a ON a.CodArti = df.CodArticulo " &
					"LEFT JOIN Departamentos d ON d.CodDepto = a.CodDepto " &
					$"WHERE ef.FechaTurno = {fechaSql} AND {filtroVendedorFactura} AND ef.Turno = {TURNO} " &
					"GROUP BY COALESCE(d.CodDepto, 0), CASE WHEN COALESCE(df.espromo, 0) = 1 AND d.Descripcion IS NULL THEN 'PROMOCIONES' ELSE COALESCE(d.Descripcion, 'SIN DEPARTAMENTO') END " &
					"UNION ALL " &
					"SELECT COALESCE(d.CodDepto, 0) AS cod, CASE WHEN COALESCE(dd.espromo, 0) = 1 AND d.Descripcion IS NULL THEN 'PROMOCIONES' ELSE COALESCE(d.Descripcion, 'SIN DEPARTAMENTO') END AS Descripcion, COALESCE(SUM(dd.Cantidad), 0) AS cantidad, COALESCE(SUM(dd.Cantidad * dd.Pbruto), 0) AS total " &
					"FROM EncDespacho ed " &
					"INNER JOIN DetDespacho dd ON dd.NroFact = ed.NroFact AND dd.tpdoc = ed.TpDoc " &
					"LEFT JOIN Articulos a ON a.CodArti = dd.CodArticulo " &
					"LEFT JOIN Departamentos d ON d.CodDepto = a.CodDepto " &
					$"WHERE ed.FechaTurno = {fechaSql} AND {filtroVendedorDespacho} AND ed.Turno = {TURNO} " &
					"GROUP BY COALESCE(d.CodDepto, 0), CASE WHEN COALESCE(dd.espromo, 0) = 1 AND d.Descripcion IS NULL THEN 'PROMOCIONES' ELSE COALESCE(d.Descripcion, 'SIN DEPARTAMENTO') END " &
					") AS foo " &
					"GROUP BY foo.cod, foo.Descripcion " &
					"ORDER BY foo.Descripcion"
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Function GetAtendedoresPorTurno() As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim fechaSql As String = SqlFecha(FECHATURNO)
			Dim sql = "SELECT foo.Vendedor AS vendedores, COALESCE(foo.Nombre, 'SIN ATENDEDOR') AS nombre " &
					"FROM ( " &
						"SELECT eb.Vendedor, v.Nombre FROM " &
							"EncBoleta eb " &
							"LEFT JOIN Vendedor v ON v.Vendedor = eb.Vendedor " &
						$"WHERE eb.FechaTurno = {fechaSql} " &
							$"AND eb.idturno = {TURNO} " &
						"GROUP BY eb.Vendedor, v.Nombre " &
					"UNION ALL " &
						"SELECT ef.Vendedor, v.Nombre FROM " &
							"EncFactura ef " &
							"LEFT JOIN Vendedor v ON v.Vendedor = ef.Vendedor " &
						$"WHERE ef.FechaTurno = {fechaSql} " &
							$"AND ef.Turno = {TURNO} " &
						"GROUP BY ef.Vendedor, v.Nombre " &
					"UNION ALL " &
						"SELECT ed.Vendedor, v.Nombre FROM " &
							"EncDespacho ed " &
							"LEFT JOIN Vendedor v ON v.Vendedor = ed.Vendedor " &
						$"WHERE ed.FechaTurno = {fechaSql} " &
							$"AND ed.Turno = {TURNO} " &
						"GROUP BY ed.Vendedor, v.Nombre) AS foo " &
					"GROUP BY foo.Vendedor, foo.Nombre"
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Function TotalesXFormaPago() As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim fechaSql As String = SqlFecha(FECHATURNO)
			Dim sql = ""
			sql = "SELECT foo.fpago, COALESCE(foo.nombre, 'SIN FORMA PAGO') AS nombre, COALESCE(SUM(foo.total),0) as total " &
					"FROM ( " &
						"SELECT " &
							"eb.FPago AS fpago, fp.Descripcion AS nombre, COALESCE(SUM(eb.Total),0) AS total " &
						"FROM " &
								"EncBoleta eb " &
							"LEFT JOIN FormaPago fp ON fp.Codigo = eb.FPago " &
						$"WHERE eb.FechaTurno = {fechaSql} " &
						$"AND eb.idturno = {TURNO} " &
						"GROUP BY " &
								"eb.FPAgo, fp.Descripcion " &
					"UNION ALL " &
						"SELECT " &
							"ef.FPago AS fpago, fp.Descripcion AS nombre, COALESCE(SUM(ef.Total),0) AS total " &
						"FROM " &
								"EncFactura ef " &
								"LEFT JOIN FormaPago fp ON fp.Codigo = ef.FPago " &
							$"WHERE ef.FechaTurno = {fechaSql} " &
							$"AND ef.Turno = {TURNO} " &
						"GROUP BY " &
								"ef.FPago, fp.Descripcion " &
					"UNION ALL " &
						"Select " &
							"ed.FPago As fpago, fp.Descripcion As nombre, COALESCE(SUM(ed.Total),0) As total " &
						"FROM " &
								"EncDespacho ed " &
								"LEFT JOIN FormaPago fp On fp.Codigo = ed.FPago " &
							$"WHERE ed.FechaTurno = {fechaSql} " &
							$"AND ed.Turno = {TURNO} " &
						"GROUP BY " &
								"ed.FPago, fp.Descripcion) AS foo " &
					"GROUP BY " &
						"foo.fpago, foo.nombre"
			
			
			
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Function CP_Totales(tipodoc, cpago) As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim fechaSql As String = SqlFecha(FECHATURNO)
			Dim sql = ""
			Select Case (tipodoc)
				Case "boletas"
					sql = "SELECT COUNT(*) AS total " &
						"FROM EncBoleta eb " &
					"LEFT JOIN FormaPago fp ON fp.Codigo = eb.FPago " &
					"LEFT JOIN CondPagos cp ON cp.Codigo = fp.CPago " &
					$"WHERE FechaTurno = {fechaSql} " &
					$"AND cp.Codigo = {cpago} " &
					$"AND eb.idturno = {TURNO} " &
					"UNION ALL " &
					"SELECT COALESCE(SUM(eb2.Cantidad),0) " &
						"FROM DetBoleta eb2 " &
					"LEFT JOIN EncBoleta eb ON eb2.NroFact = eb.NroFact AND eb2.tpdoc = eb.tpdoc " &
					"LEFT JOIN FormaPago fp ON fp.Codigo = eb.FPago " &
					"LEFT JOIN CondPagos cp ON cp.Codigo = fp.CPago " &
					$"WHERE eb.FechaTurno = {fechaSql} " &
					$"AND cp.Codigo = {cpago} " &
					$"AND eb.idturno = {TURNO} " &
					"UNION ALL " &
					"SELECT COALESCE(SUM(Unitario * eb2.Cantidad),0) " &
						"FROM DetBoleta eb2 " &
					"LEFT JOIN EncBoleta eb ON eb2.NroFact = eb.NroFact AND eb2.tpdoc = eb.tpdoc " &
					"LEFT JOIN FormaPago fp ON fp.Codigo = eb.FPago " &
					"LEFT JOIN CondPagos cp ON cp.Codigo = fp.CPago " &
					$"WHERE eb.FechaTurno = {fechaSql} " &
					$"AND cp.Codigo = {cpago} " &
					$"AND eb.idturno = {TURNO}"
				Case "facturas"
					sql = "SELECT COUNT(*) AS total " &
						"FROM EncFactura ef " &
					"LEFT JOIN FormaPago fp ON fp.Codigo = ef.FPago " &
					"LEFT JOIN CondPagos cp ON cp.Codigo = fp.CPago " &
					$"WHERE FechaTurno = {fechaSql} " &
					$"AND cp.Codigo = {cpago} " &
					$"AND ef.Turno = {TURNO} " &
					"UNION ALL " &
					"SELECT COALESCE(SUM(df.Cantidad),0) " &
						"FROM DetFactura df " &
					"LEFT JOIN EncFactura ef ON df.NroFact = ef.NroFact AND df.tpdoc = ef.TpDoc " &
					"LEFT JOIN FormaPago fp ON fp.Codigo = ef.FPago " &
					"LEFT JOIN CondPagos cp ON cp.Codigo = fp.CPago " &
					$"WHERE ef.FechaTurno = {fechaSql} " &
					$"And cp.Codigo = {cpago} " &
					$"AND ef.Turno = {TURNO} " &
					"UNION ALL " &
					"SELECT COALESCE(SUM(pbruto * df.Cantidad),0) " &
						"FROM DetFactura df " &
					"LEFT JOIN EncFactura ef ON df.NroFact = ef.NroFact AND df.tpdoc = ef.TpDoc " &
					"LEFT JOIN FormaPago fp ON fp.Codigo = ef.FPago " &
					"LEFT JOIN CondPagos cp ON cp.Codigo = fp.CPago " &
					$"WHERE ef.FechaTurno = {fechaSql} " &
					$"AND cp.Codigo = {cpago} " &
					$"AND ef.Turno = {TURNO} "
				Case "gdespacho"
					sql = "SELECT COUNT(*) AS total " &
						"FROM EncDespacho ed " &
					"LEFT JOIN FormaPago fp ON fp.Codigo = ed.FPago " &
					"LEFT JOIN CondPagos cp ON cp.Codigo = fp.CPago " &
					$"WHERE FechaTurno = {fechaSql} " &
					$"AND cp.Codigo = {cpago} " &
					$"AND ed.Turno = {TURNO} " &
					"UNION ALL " &
					"SELECT COALESCE(SUM(df.Cantidad),0) " &
						"FROM DetDespacho df " &
					"LEFT JOIN EncDespacho ed ON df.NroFact = ed.NroFact AND df.tpdoc = ed.TpDoc " &
					"LEFT JOIN FormaPago fp ON fp.Codigo = ed.FPago " &
					"LEFT JOIN CondPagos cp ON cp.Codigo = fp.CPago " &
					$"WHERE ed.FechaTurno = {fechaSql} " &
					$"AND cp.Codigo = {cpago} " &
					$"AND ed.Turno = {TURNO} " &
					"UNION ALL " &
					"SELECT COALESCE(SUM(pbruto * dd.Cantidad),0) " &
						"FROM DetDespacho dd " &
					"LEFT JOIN EncDespacho ed ON dd.NroFact = ed.NroFact AND dd.tpdoc = ed.TpDoc " &
					"LEFT JOIN FormaPago fp ON fp.Codigo = ed.FPago " &
					"LEFT JOIN CondPagos cp ON cp.Codigo = fp.CPago " &
					$"WHERE ed.FechaTurno = {fechaSql} " &
					$"AND cp.Codigo = {cpago} " &
					$"AND ed.Turno = {TURNO} "
			End Select
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Function GetFechaTurno() As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = $"SELECT TOP 1 * FROM Turnos t WHERE Turno = {TURNO} ORDER BY Fecha DESC"
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Sub SetTablaFolios() 'se llenan TextBoxes con folios Desde / Hasta
		Dim sql = ""
		Try
			Using mycon As New OdbcConnection(myStringConnection)
				Dim fechaSql As String = SqlFecha(TxtFecha.Text)
				sql += $"SELECT COALESCE(MIN(NroFact),0) AS min, COALESCE(MAX(NroFact),0) AS max, 'boleta_afecta' AS tpdoc FROM EncBoleta eb WHERE FechaTurno = {fechaSql} AND tpdoc = 39 " &
				"UNION ALL " &
				$"SELECT COALESCE(MIN(NroFact),0) AS min, COALESCE(MAX(NroFact),0) AS max, 'boleta_no_afecta' AS tpdoc FROM EncBoleta eb WHERE FechaTurno = {fechaSql} AND tpdoc = 41 " &
				"UNION ALL " &
				$"SELECT COALESCE(MIN(NroFact),0) AS min, COALESCE(MAX(NroFact),0) AS max, 'factura_afecta_cont' AS tpdoc FROM EncFactura ef WHERE FechaTurno = {fechaSql} AND tpdoc = 33 AND ef.CPago = 1 " &
				"UNION ALL " &
				$"SELECT COALESCE(MIN(NroFact),0) AS min, COALESCE(MAX(NroFact),0) AS max, 'factura_no_afecta_cont' AS tpdoc FROM EncFactura ef WHERE FechaTurno = {fechaSql} AND tpdoc = 33 AND ef.CPago = 2 " &
				"UNION ALL " &
				$"SELECT COALESCE(MIN(NroFact),0) AS min, COALESCE(MAX(NroFact),0) AS max, 'factura_afecta_cred' AS tpdoc FROM EncFactura ef WHERE FechaTurno = {fechaSql} AND tpdoc = 34 AND ef.CPago = 1 " &
				"UNION ALL " &
				$"SELECT COALESCE(MIN(NroFact),0) AS min, COALESCE(MAX(NroFact),0) AS max, 'factura_no_afecta_cred' AS tpdoc FROM EncFactura ef WHERE FechaTurno = {fechaSql} AND tpdoc = 34 AND ef.CPago = 2 " &
				"UNION ALL " &
				$"SELECT COALESCE(MIN(NroFact),0) AS min, COALESCE(MAX(NroFact),0) AS max, 'gdespacho_cont' AS tpdoc FROM EncDespacho ed WHERE ed.FechaTurno = {fechaSql} AND CPago = 1 " &
				"UNION ALL " &
				$"SELECT COALESCE(MIN(NroFact),0) AS min, COALESCE(MAX(NroFact),0) AS max, 'gdespacho_cred' AS tpdoc FROM EncDespacho ed WHERE ed.FechaTurno = {fechaSql} AND CPago = 2 " &
				"UNION ALL " &
				$"SELECT COALESCE(MIN(NroDebi),0) AS min, COALESCE(MAX(NroDebi),0) AS max, 'nota_debito' AS tpdoc FROM Enc_Debito ed WHERE ed.FechaEmi = {fechaSql} AND TpDoc = 56 " &
				"UNION ALL " &
				$"SELECT COALESCE(MIN(NroDebi),0) AS min, COALESCE(MAX(NroDebi),0) AS max, 'nota_credito' AS tpdoc FROM Enc_Debito ed WHERE ed.FechaEmi = {fechaSql} AND TpDoc = 61"
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				Dim reader = cmd.ExecuteReader()
				While reader.Read
					Select Case reader("tpdoc")
						Case "boleta_afecta"
							TxtBolDesde.Text = Format(reader("min"), "###,###0")
							TxtBolHasta.Text = Format(reader("max"), "###,###0")
						Case "boleta_no_afecta"
							TxtBolExDesde.Text = Format(reader("min"), "###,###0")
							TxtBolExHasta.Text = Format(reader("max"), "###,###0")
						Case "factura_afecta_cont"
							TxtFactContDesde.Text = Format(reader("min"), "###,###0")
							TxtFactContHasta.Text = Format(reader("max"), "###,###0")
						Case "factura_no_afecta_cont"
							TxtFactExContDesde.Text = Format(reader("min"), "###,###0")
							TxtFactExContHasta.Text = Format(reader("max"), "###,###0")
						Case "factura_afecta_cred"
							TxtFactCredDesde.Text = Format(reader("min"), "###,###0")
							TxtFactCredHasta.Text = Format(reader("max"), "###,###0")
						Case "factura_no_afecta_cred"
							TxtFactExCredDesde.Text = Format(reader("min"), "###,###0")
							TxtFactExCredHasta.Text = Format(reader("max"), "###,###0")
						Case "gdespacho_cont"
							TxtGuiasContDesde.Text = Format(reader("min"), "###,###0")
							TxtGuiasContHasta.Text = Format(reader("max"), "###,###0")
						Case "gdespacho_cred"
							TxtGuiasCredDesde.Text = Format(reader("min"), "###,###0")
							TxtGuiasCredHasta.Text = Format(reader("max"), "###,###0")
						Case "nota_debito"
							TxtNDebitoDesde.Text = Format(reader("min"), "###,###0")
							TxtNDebitoHasta.Text = Format(reader("max"), "###,###0")
						Case "nota_credito"
							TxtNCreditoDesde.Text = Format(reader("min"), "###,###0")
							TxtNCreditoHasta.Text = Format(reader("max"), "###,###0")
					End Select
				End While
			End Using
		Catch ex As Exception
			RegistrarLog("Error al intentar ejecutar query para obtener folios", "CierreTurno", "SetTablaFolios")
		End Try
	End Sub

	Private Sub BtnFecha_Click(sender As Object, e As EventArgs) Handles BtnFecha.Click
		SeleccionarFecha.Fecha = TxtFecha
		SeleccionarFecha.ShowDialog()
	End Sub

	Private Sub CargarCmbCajas()
		Dim sql = ""
		Dim dt As New DataTable
		Try
			Using mycon As New OdbcConnection(myStringConnection)
				sql = "SELECT * FROM Cajas c where idcaja<>99 order by desCaja"
				mycon.Open()
				Dim adapter As New OdbcDataAdapter(sql, mycon)
				adapter.Fill(dt)
				CmbCaja.ValueMember = "idCaja"
				CmbCaja.DisplayMember = "desCaja"
				CmbCaja.DataSource = dt
				CmbCaja.SelectedIndex = 0
			End Using
		Catch ex As Exception
			RegistrarLog("Error al intentar poblar ComboBox de Cajas", "CierreTurno", "CargarCmbCajas")
		End Try
	End Sub

	Private Sub TxtFecha_TextChanged(sender As Object, e As EventArgs) Handles TxtFecha.TextChanged
		SetTablaFolios()
	End Sub

	Private Sub SetDgvFormaPago()
		Try
			Using mycon As New OdbcConnection(myStringConnection)
				Dim sql = "SELECT Codigo, Descripcion FROM FormaPago"
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				Dim reader = cmd.ExecuteReader
				DgvFormaPago.Rows.Clear()
				While reader.Read
					 Dim Monto As Long = 0
					If reader("Codigo").ToString <> 1 Then
						Monto = TraerVentas(reader("Codigo").ToString,Gl_FechaTurno,GL_TURNO)
					End If

                    DgvFormaPago.Rows.Add(
						reader("Codigo").ToString,
						reader("Descripcion").ToString,
						Monto
					)
				End While
				'Agregar Depositos
                Dim MontoDepositos As Long = 0
                MontoDepositos = TraerTotalDepositos(Gl_FechaTurno, GL_TURNO)
                DgvFormaPago.Rows.Add(
                    99,
                    "DEPOSITOS",
                    MontoDepositos
                )
			End Using
		Catch ex As Exception
			RegistrarLog("Error al intentar poblar DataGridView 'DgvFormaPago'", "CierreTurno", "SetDgvFormaPago")
		End Try
	End Sub

	Private Sub DgvFormaPago_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DgvFormaPago.CellValueChanged
		If e.RowIndex = -1 Or e.ColumnIndex <> 2 Then
			Exit Sub
		End If
		If DgvFormaPago.IsCurrentCellDirty Then
			If Not IsNumeric(DgvFormaPago.Rows(e.RowIndex).Cells(e.ColumnIndex).Value) Then
				DgvFormaPago.Rows(e.RowIndex).Cells(e.ColumnIndex).Value = 0
			End If
		End If
		CalcularTotal()
	End Sub

	Private Function ArqueoCaja(Fecha,turno) As DataTable
		Dim dt As New DataTable
		Try
			Using mycon As New OdbcConnection(myStringConnection)
				Dim fechaSql As String = SqlFecha(Fecha)
				Dim sql = ""
				sql = "SELECT fp.Codigo AS cod, fp.Descripcion AS nombre, COALESCE(SUM(total),0) AS total " &
				"FROM FormaPago fp " &
				$"LEFT JOIN EncBoleta eb ON eb.FPago = fp.Codigo AND eb.FechaEmi = {fechaSql} and eb.idturno = '{turno}' " &
				"GROUP BY fp.Codigo, eb.FPago, fp.Descripcion " &
				"ORDER BY fp.Descripcion"
				sql = "select cod,nombre,COALESCE(SUM(Total),0) AS total from (
				SELECT fp.Codigo AS cod, fp.Descripcion AS nombre, COALESCE(SUM(eb.Total),0) AS total 
				FROM FormaPago fp
				LEFT JOIN EncBoleta eb ON eb.FPago = fp.Codigo AND eb.FechaTurno = " & fechaSql & " and eb.idturno = '" & turno & "'
				GROUP BY fp.Codigo, eb.FPago, fp.Descripcion 
				UNION ALL
				SELECT fp.Codigo AS cod, fp.Descripcion AS nombre, COALESCE(SUM(eb.Total),0) AS total 
				FROM FormaPago fp
				LEFT JOIN EncFactura eb ON eb.FPago = fp.Codigo AND eb.FechaTurno = " & fechaSql & " and eb.turno = '" & turno & "'
				GROUP BY fp.Codigo, eb.FPago, fp.Descripcion
				UNION ALL
				select  99 AS cod,'DEPOSITOS' as nombre,COALESCE(SUM(0),0) AS total  from Depositos d inner join Depositos_ID i on d.Id_Correlativo = i.Id_Deposito where
				i.FechaTurno = " & fechaSql & " and i.turno = '" & turno & "' and i.Caja = '" & Gl_Caja & "'
				UNION ALL
				SELECT fp.Codigo AS cod, fp.Descripcion AS nombre, COALESCE(SUM(eb.Total),0) AS total 
				FROM FormaPago fp
				LEFT JOIN EncDespacho eb ON eb.FPago = fp.Codigo AND eb.FechaTurno = " & fechaSql & " and eb.turno = '" & turno & "'
				GROUP BY fp.Codigo, eb.FPago, fp.Descripcion ) as tabla
				GROUP BY cod,nombre ORDER BY cod"
				mycon.Open()
				Dim adapter As New OdbcDataAdapter(sql, mycon)
				adapter.Fill(dt)
			End Using
		Catch ex As Exception
			RegistrarLog("Error al intentar ejecutar consulta SQL", "CierreTurno", "ArqueoCaja")
		End Try
		Return dt
	End Function
	Private Function HistoricoCierreCajaTurno(Fecha,turno) As DataTable
		Dim dt As New DataTable
		Try
			Using mycon As New OdbcConnection(myStringConnection)
				Dim sql = ""
				sql = "select CodFormaPago as id, MAX(monto) as pago from HistCierreCajaTurno where Fecha=" & SqlFecha(Fecha) & " and turno = '" & turno & "' and CodCaja = '" & Gl_Caja & "' GROUP BY CodFormaPago"
				mycon.Open()
				Dim adapter As New OdbcDataAdapter(sql, mycon)
				adapter.Fill(dt)
			End Using
		Catch ex As Exception
			RegistrarLog("Error al intentar ejecutar consulta SQL " & ex.Message, "CierreTurno", "HistoricoCierreCajaTurno")
		End Try
		Return dt
	End Function
End Class
