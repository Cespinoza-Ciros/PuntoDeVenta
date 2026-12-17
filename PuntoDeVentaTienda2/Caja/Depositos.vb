Imports System.Data.Odbc

Public Class Depositos

	Private ID_DEPOSITO = ""

	Private Sub Depositos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
	    ApplyTheme(Me)
		CenterToParent()
		LoadComboBoxVendedor()
	End Sub

	Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
		If CmbVendedor.SelectedIndex = -1 Then
			MsgBox("Debe seleccionar un atendedor", vbOKOnly, "Sistema Caja")
			Exit Sub
		End If
		Try
			Dim dtCorrelativo = GetIdCorrelativo()
			Dim id_correlativo = dtCorrelativo.Rows(0).Item("id_correlativo") + 1
			InsertDepositosID()
			Dim a As New Mensaje("Déposito","Deposito registrado exitosamente",1)
            If a.ShowDialog(Me) = DialogResult.OK Then
				PrintDocument.Print()
				Limpiar()
            End If
			
		Catch ex As Exception
			MsgBox(ex.Message)
		End Try
	End Sub

	Private Function Limpiar()
        CmbVendedor.SelectedIndex = 0
        TxtMnt20000.Text = 0
        TxtMnt10000.Text = 0
        TxtMnt5000.Text = 0
        TxtMnt2000.Text = 0
        TxtMnt1000.Text = 0
        TxtMnt500.Text = 0
        TxtMnt100.Text = 0
        TxtMnt50.Text = 0
        TxtMnt10.Text = 0
        TxtCheque.Text = 0
        TxtTransferencia.Text = 0
        TxtCredito.Text = 0
        TxtDebito.Text = 0
        TxtCnt20000.Text = 0
        TxtCnt10000.Text = 0
        TxtCnt5000.Text = 0
        TxtCnt2000.Text = 0
        TxtCnt1000.Text = 0
        TxtCnt500.Text = 0
        TxtCnt100.Text = 0
        TxtCnt50.Text = 0
        TxtCnt10.Text = 0
        TxtTotalDepositos.Text = 0
        Return True
    End Function

	Private Function GetIdCorrelativo() As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = "SELECT COALESCE(MAX(di.Id_Deposito), 0) AS id_correlativo FROM Depositos_ID di"
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Sub InsertDepositosID()
		Using mycon As New OdbcConnection(myStringConnection)
			Dim fecha = Date.Now.ToString("dd/MM/yyyy")
			Dim hora = DateTime.Now.ToString("HH:mm")
			Dim sql = "INSERT INTO Depositos_ID (Fecha, Estado, TAG, Turno, FechaTurno, Caja)"
			sql = sql & $"VALUES('{fecha & " " & hora}', 0, {CmbVendedor.SelectedValue}, {GL_TURNO}, '{Gl_FechaTurno}', {Gl_Caja})"
			mycon.Open()
			Dim cmd As New OdbcCommand(sql, mycon)
			cmd.ExecuteNonQuery()
			InsertDepositos(1, TxtMnt20000.Text)
			InsertDepositos(2, TxtMnt10000.Text)
			InsertDepositos(3, TxtMnt5000.Text)
			InsertDepositos(4, TxtMnt2000.Text)
			InsertDepositos(5, TxtMnt1000.Text)
			InsertDepositos(6, TxtMnt500.Text)
			InsertDepositos(7, TxtMnt100.Text)
			InsertDepositos(8, TxtMnt50.Text)
			InsertDepositos(9, TxtMnt10.Text)
			InsertDepositos(10, TxtCheque.Text)
			InsertDepositos(11, TxtTransferencia.Text)
			InsertDepositos(12, TxtCredito.Text)
			InsertDepositos(13, TxtDebito.Text)
		End Using
	End Sub

	Private Sub InsertDepositos(idEfectivo, montoEfectivo)
		Using mycon As New OdbcConnection(myStringConnection)
			Dim dtCorrelativo = GetIdCorrelativo()
			Dim id_correlativo = dtCorrelativo.Rows(0).Item("id_correlativo")
			ID_DEPOSITO = dtCorrelativo.Rows(0).Item("id_correlativo")
			Dim sql = "insert into Depositos(Id_Caja, Id_Turno, idEfectivo, MontoEfectivo, Id_Correlativo, TAG) values "
			sql += $"({Gl_Caja}, {GL_TURNO}, {idEfectivo}, {montoEfectivo}, {id_correlativo}, '{CmbVendedor.SelectedValue}')"
			mycon.Open()
			Dim cmd As New OdbcCommand(sql, mycon)
			cmd.ExecuteNonQuery()
		End Using
	End Sub

	Private Sub LoadComboBoxVendedor()
		Using Mycon As New OdbcConnection(myStringConnection)
			Try
				Dim Sql = $"SELECT v.Vendedor As id, v.Nombre as nombre FROM Vendedor v " &
					"LEFT JOIN AperturasCajasAtendedores aca on aca.idAtendedores = v.Vendedor " &
					$"WHERE idApertura = {GL_IDAPERTURACAJA}"
				Mycon.Open()
				Dim dt As New DataTable()
				Dim adapter As New OdbcDataAdapter(Sql, Mycon)
				adapter.Fill(dt)
				CmbVendedor.ValueMember = "id"
				CmbVendedor.DisplayMember = "nombre"
				CmbVendedor.DataSource = dt
				CmbVendedor.SelectedIndex = 0
			Catch ex As Exception

			End Try
		End Using
	End Sub

	Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
		Me.Close()
	End Sub

	Private Function GetDataTurnoActual() As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = "SELECT * FROM Turnos t WHERE t.CodCaja = " & Gl_Caja
			mycon.Open()
			Dim dt As New DataTable()
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Sub Btn20000_Click(sender As Object, e As EventArgs) Handles Btn20000.Click
		TxtMnt20000.Text = TxtMnt20000.Text + 20000
		TxtCnt20000.Text = TxtMnt20000.Text / 20000
		CalcularTotalDepositos()
	End Sub
	Private Sub Btn10000_Click(sender As Object, e As EventArgs) Handles Btn10000.Click
		TxtMnt10000.Text = TxtMnt10000.Text + 10000
		TxtCnt10000.Text = TxtMnt10000.Text / 10000
		CalcularTotalDepositos()
	End Sub
	Private Sub Btn5000_Click(sender As Object, e As EventArgs) Handles Btn5000.Click
		TxtMnt5000.Text = TxtMnt5000.Text + 5000
		TxtCnt5000.Text = TxtMnt5000.Text / 5000
		CalcularTotalDepositos()
	End Sub
	Private Sub Btn2000_Click(sender As Object, e As EventArgs) Handles Btn2000.Click
		TxtMnt2000.Text = TxtMnt2000.Text + 2000
		TxtCnt2000.Text = TxtMnt2000.Text / 2000
		CalcularTotalDepositos()
	End Sub
	Private Sub Btn1000_Click(sender As Object, e As EventArgs) Handles Btn1000.Click
		TxtMnt1000.Text = TxtMnt1000.Text + 1000
		TxtCnt1000.Text = TxtMnt1000.Text / 1000
		CalcularTotalDepositos()
	End Sub
	Private Sub Btn500_Click(sender As Object, e As EventArgs) Handles Btn500.Click
		TxtMnt500.Text = TxtMnt500.Text + 500
		TxtCnt500.Text = TxtMnt500.Text / 500
		CalcularTotalDepositos()
	End Sub
	Private Sub Btn100_Click(sender As Object, e As EventArgs) Handles Btn100.Click
		TxtMnt100.Text = TxtMnt100.Text + 100
		TxtCnt100.Text = TxtMnt100.Text / 100
		CalcularTotalDepositos()
	End Sub
	Private Sub Btn50_Click(sender As Object, e As EventArgs) Handles Btn50.Click
		TxtMnt50.Text = TxtMnt50.Text + 50
		TxtCnt50.Text = TxtMnt50.Text / 50
		CalcularTotalDepositos()
	End Sub
	Private Sub Btn10_Click(sender As Object, e As EventArgs) Handles Btn10.Click
		TxtMnt10.Text = TxtMnt10.Text + 10
		TxtCnt10.Text = TxtMnt10.Text / 10
		CalcularTotalDepositos()
	End Sub

	Private Sub TxtMnt20000_LostFocus(sender As Object, e As EventArgs) Handles TxtMnt20000.LostFocus
		If TxtMnt20000.Text = "" Then
			TxtMnt20000.Text = 0
		End If
		TxtCnt20000.Text = TxtMnt20000.Text / 20000
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtMnt10000_LostFocus(sender As Object, e As EventArgs) Handles TxtMnt10000.LostFocus
		If TxtMnt10000.Text = "" Then
			TxtMnt10000.Text = 0
		End If
		TxtCnt10000.Text = TxtMnt10000.Text / 10000
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtMnt5000_LostFocus(sender As Object, e As EventArgs) Handles TxtMnt5000.LostFocus
		If TxtMnt5000.Text = "" Then
			TxtMnt5000.Text = 0
		End If
		TxtCnt5000.Text = TxtMnt5000.Text / 5000
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtMnt2000_LostFocus(sender As Object, e As EventArgs) Handles TxtMnt2000.LostFocus
		If TxtMnt2000.Text = "" Then
			TxtMnt2000.Text = 0
		End If
		TxtCnt2000.Text = TxtMnt2000.Text / 2000
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtMnt1000_LostFocus(sender As Object, e As EventArgs) Handles TxtMnt1000.LostFocus
		If TxtMnt1000.Text = "" Then
			TxtMnt1000.Text = 0
		End If
		TxtCnt1000.Text = TxtMnt1000.Text / 1000
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtMnt500_LostFocus(sender As Object, e As EventArgs) Handles TxtMnt500.LostFocus
		If TxtMnt500.Text = "" Then
			TxtMnt500.Text = 0
		End If
		TxtCnt500.Text = TxtMnt500.Text / 500
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtMnt100_LostFocus(sender As Object, e As EventArgs) Handles TxtMnt100.LostFocus
		If TxtMnt100.Text = "" Then
			TxtMnt100.Text = 0
		End If
		TxtCnt100.Text = TxtMnt100.Text / 100
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtMnt50_LostFocus(sender As Object, e As EventArgs) Handles TxtMnt50.LostFocus
		If TxtMnt50.Text = "" Then
			TxtMnt50.Text = 0
		End If
		TxtCnt50.Text = TxtMnt50.Text / 50
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtMnt10_LostFocus(sender As Object, e As EventArgs) Handles TxtMnt10.LostFocus
		If TxtMnt10.Text = "" Then
			TxtMnt10.Text = 0
		End If
		TxtCnt10.Text = TxtMnt10.Text / 10
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtCheque_LostFocus(sender As Object, e As EventArgs) Handles TxtCheque.LostFocus
		If TxtCheque.Text = "" Then
			TxtCheque.Text = 0
		End If
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtTransferencia_LostFocus(sender As Object, e As EventArgs) Handles TxtTransferencia.LostFocus
		If TxtTransferencia.Text = "" Then
			TxtTransferencia.Text = 0
		End If
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtDebito_LostFocus(sender As Object, e As EventArgs) Handles TxtDebito.LostFocus
		If TxtDebito.Text = "" Then
			TxtDebito.Text = 0
		End If
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtCredito_LostFocus(sender As Object, e As EventArgs) Handles TxtCredito.LostFocus
		If TxtCredito.Text = "" Then
			TxtCredito.Text = 0
		End If
		CalcularTotalDepositos()
	End Sub
	Private Sub CalcularTotalDepositos()
		TxtTotalDepositos.Text = 0
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtMnt20000.Text, Integer)
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtMnt10000.Text, Integer)
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtMnt5000.Text, Integer)
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtMnt2000.Text, Integer)
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtMnt1000.Text, Integer)
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtMnt500.Text, Integer)
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtMnt100.Text, Integer)
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtMnt50.Text, Integer)
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtMnt10.Text, Integer)

		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtCheque.Text, Integer)
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtTransferencia.Text, Integer)
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtDebito.Text, Integer)
		TxtTotalDepositos.Text = CType(TxtTotalDepositos.Text, Integer) + CType(TxtCredito.Text, Integer)
	End Sub

	Private Sub TxtMnt20000_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMnt20000.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtMnt10000_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMnt10000.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtMnt5000_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMnt5000.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtMnt2000_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMnt2000.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtMnt1000_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMnt1000.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtMnt500_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMnt500.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtMnt100_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMnt100.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtMnt50_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMnt50.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtMnt10_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMnt10.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtCnt20000_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCnt20000.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtCnt10000_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCnt10000.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtCnt5000_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCnt5000.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtCnt2000_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCnt2000.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtCnt1000_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCnt1000.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtCnt500_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCnt500.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtCnt100_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCnt100.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtCnt50_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCnt50.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtCnt10_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCnt10.KeyPress
		SoloNumerico(e)
	End Sub
	Private Sub TxtCnt20000_LostFocus(sender As Object, e As EventArgs) Handles TxtCnt20000.LostFocus
		If TxtCnt20000.Text = "" Then
			TxtCnt20000.Text = 0
		End If
		TxtMnt20000.Text = TxtCnt20000.Text * 20000
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtCnt10000_LostFocus(sender As Object, e As EventArgs) Handles TxtCnt10000.LostFocus
		If TxtCnt10000.Text = "" Then
			TxtCnt10000.Text = 0
		End If
		TxtMnt10000.Text = TxtCnt10000.Text * 10000
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtCnt5000_LostFocus(sender As Object, e As EventArgs) Handles TxtCnt5000.LostFocus
		If TxtCnt5000.Text = "" Then
			TxtCnt5000.Text = 0
		End If
		TxtMnt5000.Text = TxtCnt5000.Text * 5000
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtCnt2000_LostFocus(sender As Object, e As EventArgs) Handles TxtCnt2000.LostFocus
		If TxtCnt2000.Text = "" Then
			TxtCnt2000.Text = 0
		End If
		TxtMnt2000.Text = TxtCnt2000.Text * 2000
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtCnt1000_LostFocus(sender As Object, e As EventArgs) Handles TxtCnt1000.LostFocus
		If TxtCnt1000.Text = "" Then
			TxtCnt1000.Text = 0
		End If
		TxtMnt1000.Text = TxtCnt1000.Text * 1000
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtCnt500_LostFocus(sender As Object, e As EventArgs) Handles TxtCnt500.LostFocus
		If TxtCnt500.Text = "" Then
			TxtCnt500.Text = 0
		End If
		TxtMnt500.Text = TxtCnt500.Text * 500
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtCnt100_LostFocus(sender As Object, e As EventArgs) Handles TxtCnt100.LostFocus
		If TxtCnt100.Text = "" Then
			TxtCnt100.Text = 0
		End If
		TxtMnt100.Text = TxtCnt100.Text * 100
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtCnt50_LostFocus(sender As Object, e As EventArgs) Handles TxtCnt50.LostFocus
		If TxtCnt50.Text = "" Then
			TxtCnt50.Text = 0
		End If
		TxtMnt50.Text = TxtCnt50.Text * 50
		CalcularTotalDepositos()
	End Sub
	Private Sub TxtCnt10_LostFocus(sender As Object, e As EventArgs) Handles TxtCnt10.LostFocus
		If TxtCnt10.Text = "" Then
			TxtCnt10.Text = 0
		End If
		TxtMnt10.Text = TxtCnt10.Text * 10
		CalcularTotalDepositos()
	End Sub

	Private Sub BtnPrint_Click(sender As Object, e As EventArgs)
		PrintDocument.Print()
	End Sub

	Private Function GetDtDepositos() As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = "SELECT d.idEfectivo, e.vEfectivo, d.MontoEfectivo FROM Depositos d " &
				"LEFT JOIN Efectivo e on e.idEfectivo = d.idEfectivo " &
				$"WHERE Id_Correlativo = {ID_DEPOSITO}"
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Function GetVendedorPorId(id) As DataTable
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = "SELECT * FROM Vendedor WHERE Vendedor = " & id
			mycon.Open()
			Dim dt As New DataTable
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dt)
			Return dt
		End Using
	End Function

	Private Sub PrintDocument_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDocument.PrintPage
		Try
			Dim font = "Arial"
			Dim Salto As Integer = 0
			Dim SaltoLetraChica As Integer = 15
			' La fuente a usar
			Dim prFont As New Font(font, 15, FontStyle.Regular)
			' la posición superior
			Dim MuestraTotales As Boolean = False
			'imprimimos la fecha y hora
			prFont = New Font(font, 9, FontStyle.Regular)

			Dim stringFormat As New StringFormat With {
				.Alignment = StringAlignment.Center,
				.LineAlignment = StringAlignment.Center
			}

			Dim stringFormatCenter As New StringFormat With {
				.Alignment = StringAlignment.Center,
				.LineAlignment = StringAlignment.Center
			}

			Dim stringFormatLeft As New StringFormat With {
				.Alignment = StringAlignment.Near,
				.LineAlignment = StringAlignment.Near
			}
			Dim stringFormatRight As New StringFormat With {
				.Alignment = StringAlignment.Far,
				.LineAlignment = StringAlignment.Far
			}

			Salto = Salto + (25)

			e.Graphics.DrawString("REPORTE INGRESO DEPOSITOS", prFont, Brushes.Black, New Rectangle(20, Salto, 210, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("Cierre Nro. " & ID_DEPOSITO, prFont, Brushes.Black, New Rectangle(20, Salto, 210, 11), stringFormatLeft)

			Salto = Salto + (15)

			Dim blackPen As New Pen(Color.Black, 1)
			Dim point1 As New PointF(0, Salto + 2)
			Dim point2 As New PointF(280, Salto + 2)
			e.Graphics.DrawLine(blackPen, point1, point2)

			Salto = Salto + (15)

			e.Graphics.DrawString("Turno", prFont, Brushes.Black, New Rectangle(20, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString(":", prFont, Brushes.Black, New Rectangle(100, Salto, 10, 11), stringFormatLeft)
			e.Graphics.DrawString(GL_TURNO, prFont, Brushes.Black, New Rectangle(105, Salto, 10, 11), stringFormatLeft)

			Salto = Salto + (15)
			Dim turno = GetDataTurnoActual()
			e.Graphics.DrawString("Fecha Turno", prFont, Brushes.Black, New Rectangle(20, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString(":", prFont, Brushes.Black, New Rectangle(100, Salto, 10, 11), stringFormatLeft)
			e.Graphics.DrawString(turno.Rows(0).Item("Fecha"), prFont, Brushes.Black, New Rectangle(105, Salto, 80, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("Fecha Imp.", prFont, Brushes.Black, New Rectangle(20, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString(":", prFont, Brushes.Black, New Rectangle(100, Salto, 10, 11), stringFormatLeft)
			e.Graphics.DrawString(Gl_FECHAYHORAACTUAL, prFont, Brushes.Black, New Rectangle(105, Salto, 130, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("Caja", prFont, Brushes.Black, New Rectangle(20, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString(":", prFont, Brushes.Black, New Rectangle(100, Salto, 10, 11), stringFormatLeft)
			e.Graphics.DrawString(Gl_Caja, prFont, Brushes.Black, New Rectangle(105, Salto, 10, 11), stringFormatLeft)

			Salto = Salto + (15)

			Dim dtAtendedor = GetVendedorPorId(CmbVendedor.SelectedValue)
			e.Graphics.DrawString("Atendedor", prFont, Brushes.Black, New Rectangle(20, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString(":", prFont, Brushes.Black, New Rectangle(100, Salto, 10, 11), stringFormatLeft)
			e.Graphics.DrawString(dtAtendedor.Rows(0).Item("Nombre"), prFont, Brushes.Black, New Rectangle(105, Salto, 170, 11), stringFormatLeft)

			Salto = Salto + (15)

			blackPen = New Pen(Color.Black, 1)
			point1 = New PointF(0, Salto + 2)
			point2 = New PointF(280, Salto + 2)
			e.Graphics.DrawLine(blackPen, point1, point2)

			Salto = Salto + (15)

			Dim total = 0
			Dim dtMontos = GetDtDepositos()
			total += dtMontos.Rows(0).Item("MontoEfectivo")
			total += dtMontos.Rows(1).Item("MontoEfectivo")
			total += dtMontos.Rows(2).Item("MontoEfectivo")
			total += dtMontos.Rows(3).Item("MontoEfectivo")
			total += dtMontos.Rows(4).Item("MontoEfectivo")
			total += dtMontos.Rows(5).Item("MontoEfectivo")
			total += dtMontos.Rows(6).Item("MontoEfectivo")
			total += dtMontos.Rows(7).Item("MontoEfectivo")
			total += dtMontos.Rows(8).Item("MontoEfectivo")
			total += dtMontos.Rows(9).Item("MontoEfectivo")
			total += dtMontos.Rows(10).Item("MontoEfectivo")
			total += dtMontos.Rows(11).Item("MontoEfectivo")
			e.Graphics.DrawString("Efectivo (20.000) :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(0).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("Efectivo (10.000) :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(1).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("Efectivo (5.000) :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(2).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("Efectivo (2.000) :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(3).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("Efectivo (1000) :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(4).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("Efectivo (500) :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(5).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("Efectivo (100) :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(6).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("Efectivo (50) :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(7).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("Efectivo (10) :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(8).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("T. CREDITO :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(9).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("T. DEBITO :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(10).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			e.Graphics.DrawString("P. ELECTRONICO :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(dtMontos.Rows(11).Item("MontoEfectivo"), 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			blackPen = New Pen(Color.Black, 1)
			point1 = New PointF(0, Salto + 2)
			point2 = New PointF(280, Salto + 2)
			e.Graphics.DrawLine(blackPen, point1, point2)

			Salto = Salto + (15)

			e.Graphics.DrawString("Total Efectivo :", prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormatLeft)
			e.Graphics.DrawString("$" & FormatNumber(Math.Round(total, 0), 0), prFont, Brushes.Black, New Rectangle(210, Salto, 70, 11), stringFormatLeft)

			Salto = Salto + (15)

			blackPen = New Pen(Color.Black, 1)
			point1 = New PointF(0, Salto + 2)
			point2 = New PointF(280, Salto + 2)
			e.Graphics.DrawLine(blackPen, point1, point2)
		Catch ex As Exception

		End Try
	End Sub
End Class