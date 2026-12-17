Imports System.Data.Odbc
Imports System.Threading
Imports Cl.Ciros.Interpagos.MercadoPago

Public Class ConfigMercadoPago

    Private Sub ConfigMercadoPago_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        CargarMetodosPago()
        CargarCajas()
        CargarConfiguracionActual()
    End Sub

    Private Sub CargarMetodosPago()
        CmbMetodoPago.Items.Clear()
        CmbMetodoPago.Items.Add("Ambos (Elegir en terminal)")
        CmbMetodoPago.Items.Add("Solo QR")
        CmbMetodoPago.Items.Add("Tarjeta Débito")
        CmbMetodoPago.Items.Add("Tarjeta Crédito")
        CmbMetodoPago.SelectedIndex = 0
    End Sub

    Private Shared Function IndiceToMetodoCodigo(idx As Integer) As String
        Select Case idx
            Case 1 : Return "QR"
            Case 2 : Return "DEBIT_CARD"
            Case 3 : Return "CREDIT_CARD"
            Case Else : Return ""
        End Select
    End Function

    Private Shared Function MetodoCodigoToIndice(codigo As String) As Integer
        Select Case If(codigo, "").Trim().ToUpperInvariant()
            Case "QR" : Return 1
            Case "DEBIT_CARD" : Return 2
            Case "CREDIT_CARD" : Return 3
            Case Else : Return 0
        End Select
    End Function

    Private Sub CargarCajas()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT caja, CONCAT('Caja ', caja) AS nombre FROM configCaja WHERE caja IS NOT NULL GROUP BY caja"
                mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                adapter.Fill(dt)
                CmbCajas.DisplayMember = "nombre"
                CmbCajas.ValueMember = "caja"
                CmbCajas.DataSource = dt
                If dt.Rows.Count > 0 Then
                    CmbCajas.SelectedValue = Gl_Caja
                End If
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "ConfigMercadoPago", "CargarCajas")
        End Try
    End Sub

    Private Sub CargarConfiguracionActual()
        Try
            Dim cajaActual As String = If(CmbCajas.SelectedValue IsNot Nothing, CmbCajas.SelectedValue.ToString(), Gl_Caja.ToString())
            Dim token As String = BuscaBasicos("variable", "configCaja", $" WHERE parametro = 'MP_ACCESS_TOKEN' AND caja = '{cajaActual}'")
            Dim deviceId As String = BuscaBasicos("variable", "configCaja", $" WHERE parametro = 'MP_DEVICE_ID' AND caja = '{cajaActual}'")
            Dim metodoPago As String = BuscaBasicos("variable", "configCaja", $" WHERE parametro = 'MP_PAYMENT_METHOD' AND caja = '{cajaActual}'")

            TxtAccessToken.Text = token
            TxtDeviceId.Text = deviceId
            If CmbMetodoPago.Items.Count > 0 Then
                CmbMetodoPago.SelectedIndex = MetodoCodigoToIndice(metodoPago)
            End If

            If Not String.IsNullOrWhiteSpace(token) Then
                LblEstado.Text = "Credenciales cargadas de la BD."
                LblEstado.ForeColor = Color.Green
            Else
                LblEstado.Text = "Sin token configurado."
                LblEstado.ForeColor = Color.Gray
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "ConfigMercadoPago", "CargarConfiguracionActual")
        End Try
    End Sub

    Private Sub CmbCajas_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbCajas.SelectedIndexChanged
        If CmbCajas.SelectedIndex >= 0 Then
            CargarConfiguracionActual()
        End If
    End Sub

    Private Sub ChkMostrarToken_CheckedChanged(sender As Object, e As EventArgs) Handles ChkMostrarToken.CheckedChanged
        TxtAccessToken.UseSystemPasswordChar = Not ChkMostrarToken.Checked
    End Sub

    Private Async Sub BtnBuscarDispositivos_Click(sender As Object, e As EventArgs) Handles BtnBuscarDispositivos.Click
        Dim token As String = TxtAccessToken.Text.Trim()
        If String.IsNullOrWhiteSpace(token) Then
            MsgBox("Por favor ingrese el Access Token antes de buscar dispositivos.", vbExclamation, "Mercado Pago Point")
            TxtAccessToken.Focus()
            Return
        End If

        BtnBuscarDispositivos.Enabled = False
        LblEstado.Text = "Consultando terminales en Mercado Pago..."
        LblEstado.ForeColor = Color.Blue
        Application.DoEvents()

        Dim gateway = MercadoPagoGatewayFactory.CrearGateway(tokenOverride:=token)
        Dim resultado = Await gateway.ListTerminalsAsync(New ListTerminalsRequest(), CancellationToken.None)
        BtnBuscarDispositivos.Enabled = True

        If resultado.Ok Then
            CmbDispositivos.Items.Clear()
            If resultado.Terminals IsNot Nothing AndAlso resultado.Terminals.Count > 0 Then
                For Each dev In resultado.Terminals
                    CmbDispositivos.Items.Add(dev.Id)
                Next
                CmbDispositivos.SelectedIndex = 0
                TxtDeviceId.Text = CmbDispositivos.Text
                LblEstado.Text = $"Se encontraron {resultado.Terminals.Count} terminal(es) Point."
                LblEstado.ForeColor = Color.Green
                MsgBox($"Conexión exitosa. Se encontraron {resultado.Terminals.Count} terminal(es) Point vinculados.", vbInformation, "Mercado Pago Point")
            Else
                If String.IsNullOrWhiteSpace(TxtDeviceId.Text) Then
                    TxtDeviceId.Text = "NEWLAND_N950__SBX0000001"
                End If
                LblEstado.Text = "Token válido, sin terminales físicos vinculados (se sugirió terminal virtual)."
                LblEstado.ForeColor = Color.DarkOrange
                MsgBox("El Access Token es válido pero esta cuenta no tiene terminales físicos Point vinculados aún." & vbCrLf & "Para pruebas en Sandbox se sugirió el terminal virtual estándar: NEWLAND_N950__SBX0000001", vbInformation, "Mercado Pago Point")
            End If
        Else
            Dim errMsg As String = If(resultado.Error IsNot Nothing, resultado.Error.Message & If(String.IsNullOrEmpty(resultado.Error.UserActionHint), "", vbCrLf & resultado.Error.UserActionHint), "Error desconocido")
            LblEstado.Text = "Error al conectar con la API de Mercado Pago."
            LblEstado.ForeColor = Color.Red
            MsgBox($"No se pudo conectar a Mercado Pago:" & vbCrLf & errMsg, vbCritical, "Error de Conexión")
        End If
    End Sub

    Private Sub CmbDispositivos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbDispositivos.SelectedIndexChanged
        If CmbDispositivos.SelectedIndex >= 0 Then
            TxtDeviceId.Text = CmbDispositivos.Text
        End If
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        Dim token As String = TxtAccessToken.Text.Trim()
        Dim deviceId As String = TxtDeviceId.Text.Trim()
        Dim caja As String = If(CmbCajas.SelectedValue IsNot Nothing, CmbCajas.SelectedValue.ToString(), Gl_Caja.ToString())

        If String.IsNullOrWhiteSpace(token) Then
            MsgBox("El campo Access Token no puede estar vacío.", vbExclamation, "Datos requeridos")
            TxtAccessToken.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(deviceId) Then
            MsgBox("Debe ingresar o seleccionar un Device ID (Terminal Point).", vbExclamation, "Datos requeridos")
            TxtDeviceId.Focus()
            Return
        End If

        Dim modo As String = If(token.StartsWith("TEST-"), "TEST", "PROD")
        Dim metodoPago As String = IndiceToMetodoCodigo(CmbMetodoPago.SelectedIndex)

        GuardarParametro("MP_ACCESS_TOKEN", token, caja)
        GuardarParametro("MP_DEVICE_ID", deviceId, caja)
        GuardarParametro("MP_MODO", modo, caja)
        GuardarParametro("MP_PAYMENT_METHOD", metodoPago, caja)

        MsgBox("Configuración de Mercado Pago guardada correctamente.", vbInformation, "Configuración Exitosa")
        Close()
    End Sub

    Private Sub GuardarParametro(parametro As String, variable As String, caja As String)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim checkSql As String = $"SELECT COUNT(*) FROM configCaja WHERE parametro = '{parametro}' AND caja = '{caja}'"
                Dim cmdCheck As New OdbcCommand(checkSql, mycon)
                Dim count As Integer = Convert.ToInt32(cmdCheck.ExecuteScalar())

                Dim sql As String = ""
                If count > 0 Then
                    sql = $"UPDATE configCaja SET variable = '{variable}' WHERE parametro = '{parametro}' AND caja = '{caja}'"
                Else
                    sql = $"INSERT INTO configCaja (parametro, variable, caja) VALUES ('{parametro}', '{variable}', '{caja}')"
                End If
                Dim cmdExec As New OdbcCommand(sql, mycon)
                cmdExec.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "ConfigMercadoPago", "GuardarParametro")
            MsgBox($"Error al guardar {parametro}: {ex.Message}", vbCritical, "Error")
        End Try
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Async Sub BtnVincularMp_Click(sender As Object, e As EventArgs) Handles BtnVincularMp.Click
        BtnVincularMp.Enabled = False
        LblEstado.Text = "Generando enlace de Mercado Pago..."
        LblEstado.ForeColor = Color.Blue

        Dim tokenAnterior As String = TxtAccessToken.Text.Trim()
        Dim resUrl = Await InterpagosPortalSync.ObtenerUrlVinculacionAsync()
        If Not resUrl.Ok OrElse String.IsNullOrWhiteSpace(resUrl.AuthUrl) Then
            BtnVincularMp.Enabled = True
            LblEstado.Text = "No se pudo iniciar vinculación."
            LblEstado.ForeColor = Color.Red
            MsgBox("Error al generar enlace de vinculación:" & vbCrLf & resUrl.Message, vbCritical, "Mercado Pago")
            Return
        End If

        Try
            System.Diagnostics.Process.Start(resUrl.AuthUrl)
        Catch ex As Exception
            BtnVincularMp.Enabled = True
            MsgBox("No se pudo abrir el navegador:" & vbCrLf & ex.Message, vbCritical, "Mercado Pago")
            Return
        End Try

        LblEstado.Text = "Esperando autorización en el navegador..."
        LblEstado.ForeColor = Color.DarkOrange

        Dim vinculado As Boolean = False
        For intento As Integer = 1 To 90
            If Me.IsDisposed OrElse Not Me.Visible Then Exit For
            Await System.Threading.Tasks.Task.Delay(2000)
            If Me.IsDisposed OrElse Not Me.Visible Then Exit For

            Dim syncRes = Await InterpagosPortalSync.SincronizarCredencialesAsync()
            If syncRes.Ok AndAlso Not String.IsNullOrWhiteSpace(syncRes.AccessToken) AndAlso
               (String.IsNullOrWhiteSpace(tokenAnterior) OrElse syncRes.AccessToken <> tokenAnterior) Then
                TxtAccessToken.Text = syncRes.AccessToken
                If Not String.IsNullOrWhiteSpace(syncRes.TerminalId) Then
                    TxtDeviceId.Text = syncRes.TerminalId
                End If
                LblEstado.Text = "¡Cuenta vinculada y token actualizado!"
                LblEstado.ForeColor = Color.Green
                vinculado = True
                MsgBox("Cuenta de Mercado Pago vinculada exitosamente. Ahora puedes presionar 'Buscar Terminales'.", vbInformation, "Mercado Pago")
                Exit For
            End If
        Next

        If Not Me.IsDisposed Then
            BtnVincularMp.Enabled = True
            If Not vinculado Then
                LblEstado.Text = "Tiempo de espera agotado."
                LblEstado.ForeColor = Color.Gray
            End If
        End If
    End Sub

End Class
