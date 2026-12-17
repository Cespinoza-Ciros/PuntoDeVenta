Imports System.Data.Odbc
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class AperturaCaja
	Public dtAtendedores As New DataTable()
	Private Sub AperturaCaja_Load(sender As Object, e As EventArgs) Handles MyBase.Load
		ApplyTheme(Me)
		CenterToParent()
		LoadDgvAtendedores()
		TxtFecha.Text = (Gl_FechaTurno)
		SetCmbTurnos()
		Acceso.IdentificarTurno("AperturaCaja")
		CmbTurnos.SelectedValue = Convert.ToInt32(GL_TURNO)
		TxtMontoApertura.Text = GetLastApertura()
	End Sub

	Private Sub SetCmbTurnos()
		Using mycon As New OdbcConnection(myStringConnection)
            Dim dt As New DataTable
            mycon.Open()
            Dim sql = "SELECT Turno, CONCAT('TURNO',' ',Turno) AS nombre FROM Turnos group by Turno"
            Dim adapter As New OdbcDataAdapter(sql, mycon)
            adapter.Fill(dt)
            CmbTurnos.ValueMember = "Turno"
            CmbTurnos.DisplayMember = "nombre"
            CmbTurnos.DataSource = dt
        End Using
        

    End Sub

	Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
		If FormMain.ValidarCajaAbierta() = False Then
           'Cerrar el modal primero
			Me.Close()

			'Cerrar toda la aplicación
			Application.Exit()

        Else
			Close()
		End If
	End Sub
	Private Sub CreateChecks(id, name, x, y)
		Dim myCheck As New CheckBox
		With myCheck
			.Name = id
			.Appearance = Appearance.Button
			.Text = name
			.Width = 140
			.Height = 35
			.Cursor = Cursors.Hand
			.Font = New Font("Segoe UI", 10, FontStyle.Regular)
			.Padding = New System.Windows.Forms.Padding(5)
			.TextAlign = ContentAlignment.MiddleCenter
			.Location = New Point(x, y)
		End With
		StyleToggleCheckBox(myCheck, False)
		AddHandler myCheck.Click, AddressOf CheckAtendedor_Clicked
		PnlVendedores.Controls.Add(myCheck)
		myCheck.BringToFront()
	End Sub
	Private Sub LoadDgvAtendedores()
		Using mycon As New OdbcConnection(myStringConnection)
			Try
				Dim sql = "SELECT Vendedor, Nombre FROM Vendedor"
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				Dim reader = cmd.ExecuteReader()
				Dim nro_atendedores = 0
				Dim y = 0
				Dim x = 0
				While reader.Read()
					nro_atendedores += 1
					If nro_atendedores > 3 Then
						x = 145
						y = 0
					End If
					CreateChecks(reader("Vendedor"), reader("Nombre"), x, y)
					y = y + 36
				End While
			Catch ex As Exception
			End Try
		End Using
	End Sub
	Private Sub CheckAtendedor_Clicked(sender As Object, e As EventArgs)
		Dim myCheck As CheckBox = DirectCast(sender, CheckBox)
		If myCheck.Checked Then
			StyleToggleCheckBox(myCheck, True)
			CargarAtendedor(myCheck.Name)
		Else
			StyleToggleCheckBox(myCheck, False)
			For x = 0 To dtAtendedores.Rows.Count - 1
				If dtAtendedores.Rows(x).Item("Vendedor") = myCheck.Name Then
					Dim row = dtAtendedores.Rows(x)
					dtAtendedores.Rows.Remove(row)
					CmbAtendedorInicial.DataSource = dtAtendedores
					If dtAtendedores.Rows.Count > 0 Then
						CmbAtendedorInicial.SelectedIndex = 0
						Exit For
					Else
						CmbAtendedorInicial.SelectedIndex = -1
					End If
				End If
			Next
		End If
	End Sub
	Private Sub CargarAtendedor(id)
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = $"SELECT Vendedor, Nombre FROM Vendedor WHERE Vendedor = {id}"
			mycon.Open()
			Dim adapter As New OdbcDataAdapter(sql, mycon)
			adapter.Fill(dtAtendedores)
			CmbAtendedorInicial.ValueMember = "Vendedor"
			CmbAtendedorInicial.DisplayMember = "Nombre"
			CmbAtendedorInicial.DataSource = dtAtendedores
			CmbAtendedorInicial.SelectedIndex = 0
		End Using
	End Sub

	Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
		GL_TURNO = CmbTurnos.SelectedValue
		Dim registrado = RegistrarAperturaCaja()
		If registrado = True Then
			Dim id = GetLastIdApertura()
			For x = 0 To dtAtendedores.Rows.Count - 1
				Dim row = dtAtendedores.Rows(x)
				RegistrarAtendedoresAperturaCaja(id, row.Item("Vendedor"))
			Next
			'Caja.SetIniCmbAtendedores()
			GL_IDAPERTURACAJA = id
            Caja.ActualizarTurno()
            'Agregar Vendedor al boton de Vendedor en la barra de estado
			Caja.LblVendedor.Text = CmbAtendedorInicial.SelectedValue.ToString()
            Caja.BtnVendedor.Text = CmbAtendedorInicial.Text
            Me.Close()
			CajeroOpciones.Close()
		Else
			MsgBox("Error al intentar abrir la caja", vbOKOnly, "Sistema de Caja")
		End If
	End Sub

	Public Function RegistrarAperturaCaja()
		Using mycon As New OdbcConnection(myStringConnection)
			Try
				Dim turno = CmbTurnos.SelectedIndex + 1
				Dim fecha = TxtFecha.Text
				Dim montoApertura = TxtMontoApertura.Text
				Dim atendedorInicial = CmbAtendedorInicial.SelectedValue
				Dim sql = "INSERT INTO AperturasCaja(fecha, montoApertura, turno, atendedorIni, codCaja)" &
				$"VALUES('{fecha}', {montoApertura}, {GL_TURNO}, {atendedorInicial}, {Gl_Caja})"
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				cmd.ExecuteNonQuery()
				Return True
			Catch ex As Exception
				Dim sql
				If Not ExisteTabla("AperturasCaja") Then
                    Sql = "CREATE TABLE [dbo].[AperturasCaja]([id] [int] IDENTITY(1,1) NOT NULL,[fecha] [datetime] NOT NULL,[montoApertura] [int] NOT NULL,[turno] [tinyint] NOT NULL,[atendedorIni] [tinyint] NOT NULL,[codCaja] [tinyint] NOT NULL,PRIMARY KEY CLUSTERED ([id] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[AperturasCaja] ADD  DEFAULT ((0)) FOR [montoApertura]"
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[AperturasCaja] ADD  DEFAULT ((0)) FOR [turno]"
                    Ejecutar_Sql(Sql)
                End If
				Return False
			End Try
		End Using
	End Function

	Private Function RegistrarAtendedoresAperturaCaja(idApertura, idAtendedor)
		Using mycon As New OdbcConnection(myStringConnection)
			Try
				Dim sql = "INSERT INTO AperturasCajasAtendedores(idApertura, idAtendedores)" &
				$"VALUES({idApertura}, {idAtendedor})"
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				cmd.ExecuteNonQuery()
				Return True
			Catch ex As Exception
				MsgBox(ex.Message)
				Dim sql
				If not ExisteTabla("AperturasCajasAtendedores") Then
                    Sql="CREATE TABLE [dbo].[AperturasCajasAtendedores]([id] [int] IDENTITY(1,1) NOT NULL,[idApertura] [int] NOT NULL,[idAtendedores] [int] NOT NULL,PRIMARY KEY CLUSTERED ([id] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"
                    Ejecutar_Sql(Sql)
                End If
				Return False
			End Try
		End Using
	End Function

	Public Function GetLastIdApertura()
		Using mycon As New OdbcConnection(myStringConnection)
			Dim sql = "SELECT COALESCE(MAX(id), 0) as lastid FROM AperturasCaja  WHERE FECHA = '" & Gl_FechaTurno & "' AND turno = " & GL_TURNO & " AND CodCaja = " & Gl_Caja & " "
			mycon.Open()
			Dim cmd As New OdbcCommand(sql, mycon)
			Dim reader = cmd.ExecuteReader
			While reader.Read
				Return reader("lastid")
			End While
			Return ""
		End Using
	End Function
	Public Function GetLastApertura()
		Try
			Using mycon As New OdbcConnection(myStringConnection)
				Dim sql = "select top 1 montoapertura from AperturasCaja where CodCaja = " & Gl_Caja & " order by id desc"
				mycon.Open()
				Dim cmd As New OdbcCommand(sql, mycon)
				Dim reader = cmd.ExecuteReader
				While reader.Read
					Return reader("montoapertura")
				End While
				Return 0
			End Using
		Catch ex As Exception
			RegistrarLog(ex.Message, "AperturaCaja", "GetLastApertura")
			Return 0
		End Try
		
	End Function


End Class