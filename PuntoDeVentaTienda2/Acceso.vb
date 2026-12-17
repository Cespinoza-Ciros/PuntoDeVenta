Imports System.Data.Odbc

Public Class Acceso
    Private _lblEstadoBD As Label
    Private _btnConfigBD As Button

    Private Sub Acceso_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ClientSize = New Size(Me.ClientSize.Width, 420)
        ApplyTheme(Me)
        GroupBox1.Visible = False
        Panel1.BackColor = ColorBgMain
        lblFecha.ForeColor = ColorTextSecondary
        lblHora.ForeColor = ColorTextSecondary

        ' Alinear toda la ventana en una grilla centrada uniforme
        Dim colLabelX As Integer = 24
        Dim colInputX As Integer = 116
        Dim inputW As Integer = 150

        Label6.Left = (Me.ClientSize.Width - Label6.Width) \ 2
        Label1.Left = colLabelX
        CmbTurno.SetBounds(colInputX, CmbTurno.Top, inputW, CmbTurno.Height)
        Label5.Left = colLabelX
        TxtFechaTurno.SetBounds(colInputX, TxtFechaTurno.Top, inputW, TxtFechaTurno.Height)
        Label4.Left = (Me.ClientSize.Width - Label4.Width) \ 2

        Label3.Left = colLabelX
        TxtUsuario.SetBounds(colInputX, TxtUsuario.Top, inputW, TxtUsuario.Height)
        Label2.Left = colLabelX
        TxtPassword.SetBounds(colInputX, TxtPassword.Top, inputW, TxtPassword.Height)

        BtnEntrar.SetBounds(colLabelX, BtnEntrar.Top, 116, BtnEntrar.Height)
        BtnCancelar.SetBounds(colLabelX + 126, BtnCancelar.Top, 116, BtnCancelar.Height)

        _lblEstadoBD = New Label() With {
            .Location = New Point(colLabelX, 325),
            .Size = New Size(242, 22),
            .Font = New Font("Segoe UI", 8.0F, FontStyle.Regular),
            .AutoEllipsis = True,
            .TextAlign = ContentAlignment.MiddleLeft
        }
        _btnConfigBD = New Button() With {
            .Location = New Point(colLabelX, 350),
            .Size = New Size(242, 30),
            .Text = "Configurar Conexión BD",
            .Cursor = Cursors.Hand
        }
        AddHandler _btnConfigBD.Click, AddressOf BtnConfigBD_Click
        Me.Controls.Add(_lblEstadoBD)
        Me.Controls.Add(_btnConfigBD)
        ApplyTheme(Me)

        CenterToScreen()
        FormMain.Visible = False
        Timer1.Start()
        RecargarDatosTurnoAcceso()
    End Sub

    Private Sub BtnConfigBD_Click(sender As Object, e As EventArgs)
        If MostrarDialogoConexionBD(Me) Then
            RecargarDatosTurnoAcceso()
        End If
    End Sub

    Private Sub RecargarDatosTurnoAcceso()
        Try
            Dim det As String = ""
            If ProbarConexionBD(myStringConnection, det) Then
                _lblEstadoBD.ForeColor = Color.SeaGreen
                _lblEstadoBD.Text = "BD: " & ResumenConexionActual()
                InicializarVariablesGlobales()
                SetCmbTurnos()
                IdentificarTurno("Acceso")
                Dim fechaTurno As String = GetFechaTurno()
                CmbTurno.SelectedValue = GL_TURNO
                TxtFechaTurno.Text = Gl_FechaTurno
            Else
                _lblEstadoBD.ForeColor = Color.IndianRed
                _lblEstadoBD.Text = "Sin conexión: " & ResumenConexionActual()
            End If
        Catch ex As Exception
            _lblEstadoBD.ForeColor = Color.IndianRed
            _lblEstadoBD.Text = "Error de conexión a BD"
            RegistrarLog(ex.Message, "Acceso", "RecargarDatosTurnoAcceso")
        End Try
    End Sub

    Private Sub InicializarVariablesGlobales()
        GL_APERTURACAJAAUTO = GetConfigBD("APERTURACAJAAUTO")
    End Sub

    Private Sub SetCmbTurnos()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim dt As New DataTable
                mycon.Open()
                Dim sql = "SELECT Turno, CONCAT('TURNO',' ',Turno) AS nombre FROM Turnos group by Turno"
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                adapter.Fill(dt)
                CmbTurno.ValueMember = "Turno"
                CmbTurno.DisplayMember = "nombre"
                CmbTurno.DataSource = dt
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Acceso", "SetCmbTurnos")
        End Try
        
    End Sub

    'Identificar turno
    Public Sub IdentificarTurno(desde As String)

        Dim dtTurnos As New DataTable
        Dim turnoCorrespondiente As New Integer
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim sql = "SELECT DISTINCT Turno FROM Turnos ORDER BY Turno ASC"
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                adapter.Fill(dtTurnos)
            End Using

            For x = 0 To dtTurnos.Rows.Count - 1
                Dim turnoIniciado = False

                Using mycon As New OdbcConnection(myStringConnection)
                    Try
                        mycon.Open()
                        Dim sql = $"SELECT * FROM AperturasCaja WHERE fecha = '{Gl_FechaActual}' and codCaja='{Gl_Caja}' ORDER BY 1 DESC"
                        Dim cmd As New OdbcCommand(sql, mycon)
                        Dim reader = cmd.ExecuteReader
                        If reader.HasRows Then
                            turnoIniciado = True
                        End If
                    Catch ex As Exception
                        turnoIniciado = False
                    End Try
                End Using

                If turnoIniciado = True Then
                    Using mycon As New OdbcConnection(myStringConnection)
                        mycon.Open()
                        Dim sql = $"SELECT * FROM HistCierreTurno WHERE Turno = {dtTurnos.Rows(x).Item("Turno")} AND Fecha = '{Gl_FechaActual}'"
                        Dim cmd As New OdbcCommand(sql, mycon)
                        Dim reader = cmd.ExecuteReader
                        If reader.HasRows = False Then
                            turnoCorrespondiente = dtTurnos.Rows(x).Item("Turno")
                            Exit For
                        End If
                    End Using
                End If
            Next

            Select Case desde
                Case "Acceso"
                    CmbTurno.SelectedValue = IIf(turnoCorrespondiente = 0, 1, turnoCorrespondiente)
                Case "AperturaCaja"
                    AperturaCaja.CmbTurnos.SelectedValue = IIf(turnoCorrespondiente = 0, 1, turnoCorrespondiente)
            End Select
        Catch ex As Exception
            RegistrarLog(ex.Message, "Acceso", "IdentificarTurno")
        End Try
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblHora.Text = DateTime.Now.ToString("HH:mm")
        lblFecha.Text = Date.Now.ToLongDateString()
    End Sub

    Private Sub BtnEntrar_Click(sender As Object, e As EventArgs) Handles BtnEntrar.Click
        If TxtUsuario.Text <> "" And TxtPassword.Text = "" Then
            TxtPassword.Focus
            Exit Sub
        End If
        If TxtUsuario.Text = "" Or TxtPassword.Text = "" Then
            MsgBox("Debe ingresar usuario y contraseña", vbOKOnly, "Acceso")
            Exit Sub
        End If

        Dim detConn As String = ""
        If Not ProbarConexionBD(myStringConnection, detConn) Then
            MsgBox("No hay conexión con la base de datos:" & vbCrLf & detConn & vbCrLf & vbCrLf & "Usa 'Configurar Conexión BD' para ajustarla.", vbExclamation, "Sin conexión a BD")
            Exit Sub
        End If

        Dim accesoValidado = ValidarAcceso()
        If accesoValidado = True Then
            GL_LOGGED = True
        ElseIf accesoValidado = False Then
            MsgBox("Error usuario y/o contraseña", vbOKOnly, "Acceso")
            Exit Sub
        End If
        If GL_ADMIN <> 1 Then
            If FormMain.ValidarCajaAbierta() = False Then
                'Abrir
                AperturaCaja.ShowDialog()
            Else
                GL_IDAPERTURACAJA = AperturaCaja.GetLastIdApertura()
            End If
        End If
        DialogResult = DialogResult.OK
        FormMain.UsuarioEstaLogueado()
    End Sub

    Public Function ValidarAcceso()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim usuario = TxtUsuario.Text
                Dim password = TxtPassword.Text
                Dim sql = $"SELECT * FROM Usuarios WHERE UsrCod = '{usuario}' AND UsrPass = '{password}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    While reader.Read
                        GL_USERNAME = reader("UsrNombre")
                        If reader("UsrAdmin") = True Then
                            GL_ADMIN = 1
                            FormMain.Visible = True
                        Else
                            GL_ADMIN = 0
                            FormMain.Visible = False
                        End If
                    End While
                    Return True
                Else
                    Return False
                End If
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Acceso", "ValidarAcceso")
            Return False
        End Try   
    End Function

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Dim res = MsgBox("¿Desea salir del sistema?", vbYesNo, "Saliendo del sistema.")
        If res = vbYes Then
            Application.Exit()
            Exit Sub
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs)
        'CierreTurno.PrintDocument.Print()
        Depositos.PrintDocument.Print()
        Application.Exit()
    End Sub

    Private Function GetFechaTurno()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"SELECT Fecha,Turno FROM Turnos t WHERE t.CodCaja = {Gl_Caja}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    Gl_FechaTurno = cdate(reader("Fecha")).ToString("dd/MM/yyyy")
                    GL_TURNO = reader("Turno")
                    Return reader("Fecha")
                End While
                Return ""
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Acceso", "GetFechaTurno")
            Return ""
        End Try
    End Function
End Class