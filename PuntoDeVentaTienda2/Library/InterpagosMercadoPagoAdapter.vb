Imports System.Data.Odbc
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Threading.Tasks
Imports Cl.Ciros.Interpagos.MercadoPago
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

''' <summary>
''' Proveedor de Access Token para Interpagos.MercadoPago leyendo MP_ACCESS_TOKEN desde configCaja.
''' </summary>
Public Class SqlTokenProvider
    Implements ITokenProvider

    Private ReadOnly _tokenOverride As String

    Public Sub New(Optional tokenOverride As String = Nothing)
        _tokenOverride = If(tokenOverride, "").Trim()
    End Sub

    Public Function GetAccessToken(Optional forceRefresh As Boolean = False) As String Implements ITokenProvider.GetAccessToken
        If Not String.IsNullOrWhiteSpace(_tokenOverride) Then
            Return _tokenOverride
        End If

        Dim token As String = BuscaBasicos("variable", "configCaja", " WHERE parametro = 'MP_ACCESS_TOKEN' AND (caja = " & Gl_Caja & " OR caja IS NULL)")
        If String.IsNullOrWhiteSpace(token) Then
            token = BuscaBasicos("variable", "configCaja", " WHERE parametro = 'MP_ACCESS_TOKEN'")
        End If
        Return If(token, "").Trim()
    End Function
End Class

''' <summary>
''' Persistencia SQL Server (ODBC) de OperationRecord para el ciclo de vida de órdenes Point.
''' </summary>
Public Class SqlOperationStore
    Implements IOperationStore

    Private Const SelectCols As String = "ExternalReference, IdempotencyKey, Amount, TerminalId, PaymentMethod, ExpirationTime, PrintOnTerminal, TaxCondition, ScreenTime, Description, CancelIdempotencyKey, OrderId, PaymentId, TipAmount, RefundedAmount, RefundIdempotencyKey, RefundRequestedAmount, LocalState, RemoteStatus, RemoteStatusDetail, LastError, CreatedAt, UpdatedAt"

    Public Function CreatePending(record As OperationRecord) As OperationRecord Implements IOperationStore.CreatePending
        If record Is Nothing OrElse String.IsNullOrWhiteSpace(record.ExternalReference) Then
            Throw New ArgumentException("ExternalReference es obligatorio.")
        End If

        Using conn As New OdbcConnection(myStringConnection)
            conn.Open()
            Using chk As New OdbcCommand("SELECT COUNT(*) FROM MercadoPago_Operations WHERE ExternalReference = ?", conn)
                chk.Parameters.AddWithValue("@ExternalReference", record.ExternalReference)
                If Convert.ToInt32(chk.ExecuteScalar()) > 0 Then
                    Throw New InvalidOperationException($"La operación con ExternalReference '{record.ExternalReference}' ya existe.")
                End If
            End Using

            Dim sql As String = $"INSERT INTO MercadoPago_Operations ({SelectCols}) VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
            Using cmd As New OdbcCommand(sql, conn)
                cmd.Parameters.AddWithValue("@ExternalReference", record.ExternalReference)
                AddCommonParams(cmd, record)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        Return record
    End Function

    Public Function Update(record As OperationRecord) As OperationRecord Implements IOperationStore.Update
        If record Is Nothing OrElse String.IsNullOrWhiteSpace(record.ExternalReference) Then
            Throw New ArgumentException("ExternalReference es obligatorio.")
        End If

        Using conn As New OdbcConnection(myStringConnection)
            conn.Open()
            Dim sql As String = "UPDATE MercadoPago_Operations SET " &
                "IdempotencyKey = ?, Amount = ?, TerminalId = ?, PaymentMethod = ?, ExpirationTime = ?, " &
                "PrintOnTerminal = ?, TaxCondition = ?, ScreenTime = ?, Description = ?, CancelIdempotencyKey = ?, " &
                "OrderId = ?, PaymentId = ?, TipAmount = ?, RefundedAmount = ?, RefundIdempotencyKey = ?, " &
                "RefundRequestedAmount = ?, LocalState = ?, RemoteStatus = ?, RemoteStatusDetail = ?, LastError = ?, " &
                "CreatedAt = ?, UpdatedAt = ? " &
                "WHERE ExternalReference = ?"
            Using cmd As New OdbcCommand(sql, conn)
                AddCommonParams(cmd, record)
                cmd.Parameters.AddWithValue("@ExternalReference", record.ExternalReference)
                cmd.ExecuteNonQuery()
            End Using
        End Using

        Return record
    End Function

    Public Function GetByExternalReference(externalReference As String) As OperationRecord Implements IOperationStore.GetByExternalReference
        If String.IsNullOrWhiteSpace(externalReference) Then Return Nothing
        Return QuerySingle($"SELECT TOP 1 {SelectCols} FROM MercadoPago_Operations WHERE ExternalReference = ?", externalReference)
    End Function

    Public Function GetByOrderId(orderId As String) As OperationRecord Implements IOperationStore.GetByOrderId
        If String.IsNullOrWhiteSpace(orderId) Then Return Nothing
        Return QuerySingle($"SELECT TOP 1 {SelectCols} FROM MercadoPago_Operations WHERE OrderId = ?", orderId)
    End Function

    Public Function GetLatestUnfinished() As OperationRecord Implements IOperationStore.GetLatestUnfinished
        Dim sql As String = $"SELECT TOP 1 {SelectCols} FROM MercadoPago_Operations WHERE LocalState IN ('PENDING_SEND','UNKNOWN','IN_PROGRESS','ACTION_REQUIRED') ORDER BY CreatedAt DESC"
        Using conn As New OdbcConnection(myStringConnection)
            conn.Open()
            Using cmd As New OdbcCommand(sql, conn)
                Using reader = cmd.ExecuteReader()
                    If reader.Read() Then Return MapReader(reader)
                End Using
            End Using
        End Using
        Return Nothing
    End Function

    Public Function ListRecent(Optional limit As Integer = 20) As IReadOnlyList(Of OperationRecord) Implements IOperationStore.ListRecent
        Dim list As New List(Of OperationRecord)()
        Dim safeLimit As Integer = Math.Max(1, Math.Min(limit, 200))
        Dim sql As String = $"SELECT TOP {safeLimit} {SelectCols} FROM MercadoPago_Operations ORDER BY CreatedAt DESC"
        Using conn As New OdbcConnection(myStringConnection)
            conn.Open()
            Using cmd As New OdbcCommand(sql, conn)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        list.Add(MapReader(reader))
                    End While
                End Using
            End Using
        End Using
        Return list
    End Function

    Public Shared Sub MarcarAbandonadaLocal(externalReference As String, motivo As String)
        If String.IsNullOrWhiteSpace(externalReference) Then Return
        Try
            Using conn As New OdbcConnection(myStringConnection)
                conn.Open()
                Dim sql As String = "UPDATE MercadoPago_Operations SET LocalState = 'ABANDONED_LOCAL', LastError = ?, UpdatedAt = ? " &
                                    "WHERE ExternalReference = ? AND LocalState IN ('PENDING_SEND','UNKNOWN','IN_PROGRESS','ACTION_REQUIRED')"
                Using cmd As New OdbcCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@LastError", DbStr(motivo))
                    cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow.ToString("o"))
                    cmd.Parameters.AddWithValue("@ExternalReference", externalReference.Trim())
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "SqlOperationStore", "MarcarAbandonadaLocal")
        End Try
    End Sub

    Public Shared Function LimpiarTodasPendientesLocal(motivo As String) As Integer
        Try
            Using conn As New OdbcConnection(myStringConnection)
                conn.Open()
                Dim sql As String = "UPDATE MercadoPago_Operations SET LocalState = 'ABANDONED_LOCAL', LastError = ?, UpdatedAt = ? " &
                                    "WHERE LocalState IN ('PENDING_SEND','UNKNOWN','IN_PROGRESS','ACTION_REQUIRED')"
                Using cmd As New OdbcCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@LastError", DbStr(motivo))
                    cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow.ToString("o"))
                    Return cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "SqlOperationStore", "LimpiarTodasPendientesLocal")
            Return 0
        End Try
    End Function

    Private Shared Sub AddCommonParams(cmd As OdbcCommand, r As OperationRecord)
        cmd.Parameters.AddWithValue("@IdempotencyKey", DbStr(r.IdempotencyKey))
        cmd.Parameters.AddWithValue("@Amount", r.Amount)
        cmd.Parameters.AddWithValue("@TerminalId", DbStr(r.TerminalId))
        cmd.Parameters.AddWithValue("@PaymentMethod", If(r.PaymentMethod.HasValue, CObj(r.PaymentMethod.Value.ToString()), DBNull.Value))
        cmd.Parameters.AddWithValue("@ExpirationTime", DbStr(r.ExpirationTime))
        cmd.Parameters.AddWithValue("@PrintOnTerminal", r.PrintOnTerminal.ToString())
        cmd.Parameters.AddWithValue("@TaxCondition", r.TaxCondition.ToString())
        cmd.Parameters.AddWithValue("@ScreenTime", DbStr(r.ScreenTime))
        cmd.Parameters.AddWithValue("@Description", DbStr(r.Description))
        cmd.Parameters.AddWithValue("@CancelIdempotencyKey", DbStr(r.CancelIdempotencyKey))
        cmd.Parameters.AddWithValue("@OrderId", DbStr(r.OrderId))
        cmd.Parameters.AddWithValue("@PaymentId", DbStr(r.PaymentId))
        cmd.Parameters.AddWithValue("@TipAmount", DbStr(r.TipAmount))
        cmd.Parameters.AddWithValue("@RefundedAmount", DbStr(r.RefundedAmount))
        cmd.Parameters.AddWithValue("@RefundIdempotencyKey", DbStr(r.RefundIdempotencyKey))
        cmd.Parameters.AddWithValue("@RefundRequestedAmount", If(r.RefundRequestedAmount.HasValue, CObj(r.RefundRequestedAmount.Value), DBNull.Value))
        cmd.Parameters.AddWithValue("@LocalState", r.LocalState.ToString())
        cmd.Parameters.AddWithValue("@RemoteStatus", DbStr(r.RemoteStatus))
        cmd.Parameters.AddWithValue("@RemoteStatusDetail", DbStr(r.RemoteStatusDetail))
        cmd.Parameters.AddWithValue("@LastError", DbStr(r.LastError))
        cmd.Parameters.AddWithValue("@CreatedAt", DbStr(r.CreatedAt))
        cmd.Parameters.AddWithValue("@UpdatedAt", DbStr(r.UpdatedAt))
    End Sub

    Private Shared Function DbStr(val As String) As Object
        Return If(String.IsNullOrEmpty(val), DBNull.Value, CObj(val))
    End Function

    Private Shared Function QuerySingle(sql As String, param As String) As OperationRecord
        Using conn As New OdbcConnection(myStringConnection)
            conn.Open()
            Using cmd As New OdbcCommand(sql, conn)
                cmd.Parameters.AddWithValue("@p1", param)
                Using reader = cmd.ExecuteReader()
                    If reader.Read() Then Return MapReader(reader)
                End Using
            End Using
        End Using
        Return Nothing
    End Function

    Private Shared Function MapReader(reader As OdbcDataReader) As OperationRecord
        Dim r As New OperationRecord()
        r.ExternalReference = SafeStr(reader("ExternalReference"))
        r.IdempotencyKey = SafeStr(reader("IdempotencyKey"))
        r.Amount = If(reader("Amount") Is DBNull.Value, 0, Convert.ToInt32(reader("Amount")))
        r.TerminalId = SafeStr(reader("TerminalId"))

        Dim pmStr = SafeStr(reader("PaymentMethod"))
        Dim pmVal As PaymentMethodType
        If Not String.IsNullOrEmpty(pmStr) AndAlso [Enum].TryParse(pmStr, True, pmVal) Then
            r.PaymentMethod = pmVal
        End If

        r.ExpirationTime = SafeStr(reader("ExpirationTime"))

        Dim printStr = SafeStr(reader("PrintOnTerminal"))
        Dim printVal As PrintMode
        If Not String.IsNullOrEmpty(printStr) AndAlso [Enum].TryParse(printStr, True, printVal) Then
            r.PrintOnTerminal = printVal
        End If

        Dim taxStr = SafeStr(reader("TaxCondition"))
        Dim taxVal As TaxCondition
        If Not String.IsNullOrEmpty(taxStr) AndAlso [Enum].TryParse(taxStr, True, taxVal) Then
            r.TaxCondition = taxVal
        End If

        r.ScreenTime = SafeStr(reader("ScreenTime"))
        r.Description = SafeStr(reader("Description"))
        r.CancelIdempotencyKey = SafeStr(reader("CancelIdempotencyKey"))
        r.OrderId = SafeStr(reader("OrderId"))
        r.PaymentId = SafeStr(reader("PaymentId"))
        r.TipAmount = SafeStr(reader("TipAmount"))
        r.RefundedAmount = SafeStr(reader("RefundedAmount"))
        r.RefundIdempotencyKey = SafeStr(reader("RefundIdempotencyKey"))
        If reader("RefundRequestedAmount") IsNot DBNull.Value Then
            r.RefundRequestedAmount = Convert.ToInt32(reader("RefundRequestedAmount"))
        End If

        Dim stateStr = SafeStr(reader("LocalState"))
        Dim stateVal As LocalOperationState
        If Not String.IsNullOrEmpty(stateStr) AndAlso [Enum].TryParse(stateStr, True, stateVal) Then
            r.LocalState = stateVal
        End If

        r.RemoteStatus = SafeStr(reader("RemoteStatus"))
        r.RemoteStatusDetail = SafeStr(reader("RemoteStatusDetail"))
        r.LastError = SafeStr(reader("LastError"))
        r.CreatedAt = SafeStr(reader("CreatedAt"))
        r.UpdatedAt = SafeStr(reader("UpdatedAt"))
        Return r
    End Function

    Private Shared Function SafeStr(val As Object) As String
        Return If(val Is Nothing OrElse val Is DBNull.Value, Nothing, val.ToString())
    End Function
End Class

''' <summary>
''' Fábrica de MercadoPagoGateway configurada desde configCaja.
''' </summary>
Public Class MercadoPagoGatewayFactory
    Public Shared Function CrearGateway(Optional tokenOverride As String = Nothing, Optional terminalOverride As String = Nothing) As MercadoPagoGateway
        Dim devId As String = If(terminalOverride, "").Trim()
        If String.IsNullOrWhiteSpace(devId) Then
            devId = BuscaBasicos("variable", "configCaja", " WHERE parametro = 'MP_DEVICE_ID' AND (caja = " & Gl_Caja & " OR caja IS NULL)")
        End If
        If String.IsNullOrWhiteSpace(devId) Then
            devId = "NEWLAND_N950__SBX0000001"
        End If

        Dim modo As String = BuscaBasicos("variable", "configCaja", " WHERE parametro = 'MP_MODO' AND (caja = " & Gl_Caja & " OR caja IS NULL)")
        Dim isSandbox As Boolean = String.Equals(If(modo, "").Trim(), "TEST", StringComparison.OrdinalIgnoreCase) OrElse devId.IndexOf("__SBX", StringComparison.OrdinalIgnoreCase) >= 0

        Dim cfg As New GatewayConfig(
            defaultTerminalId:=devId,
            requestTimeoutSeconds:=20,
            enableSandboxSimulation:=isSandbox,
            restrictToSandboxTerminal:=(isSandbox AndAlso devId.IndexOf("__SBX", StringComparison.OrdinalIgnoreCase) >= 0)
        )

        Return New MercadoPagoGateway(cfg, New SqlTokenProvider(tokenOverride), New SqlOperationStore())
    End Function
End Class

''' <summary>
''' Sincroniza automáticamente access_token y terminal_id desde el portal Interpagos hacia configCaja.
''' </summary>
Public Class InterpagosPortalSync

    Private Shared ReadOnly _httpClient As New HttpClient() With {
        .Timeout = TimeSpan.FromSeconds(8)
    }

    Public Shared Function ObtenerParametroCaja(parametro As String) As String
        Try
            Dim valor As String = BuscaBasicos("variable", "configCaja", $" WHERE parametro = '{parametro}' AND (caja = '{Gl_Caja}' OR caja IS NULL)")
            If String.IsNullOrWhiteSpace(valor) Then
                valor = BuscaBasicos("variable", "configCaja", $" WHERE parametro = '{parametro}'")
            End If
            Return If(valor, "").Trim()
        Catch
            Return ""
        End Try
    End Function

    Public Shared Function ResolverMerchantId() As String
        Dim overrideId As String = ObtenerParametroCaja("INTERPAGOS_MERCHANT_ID")
        If Not String.IsNullOrWhiteSpace(overrideId) Then
            Return overrideId
        End If

        Try
            Dim rutObj As Object = BuscarEnParamBasicos("Rut")
            Dim dvObj As Object = BuscarEnParamBasicos("Dv")
            Dim rut As String = If(rutObj Is Nothing OrElse rutObj Is DBNull.Value, "", Convert.ToString(rutObj).Trim())
            Dim dv As String = If(dvObj Is Nothing OrElse dvObj Is DBNull.Value, "", Convert.ToString(dvObj).Trim())
            If Not String.IsNullOrWhiteSpace(rut) AndAlso Not String.IsNullOrWhiteSpace(dv) AndAlso rut <> "no_data" AndAlso rut <> "error" Then
                Return $"{rut}-{dv}"
            End If
            Return If(rut <> "no_data" AndAlso rut <> "error", rut, "")
        Catch ex As Exception
            RegistrarLog($"Error resolviendo merchantId: {ex.Message}", "InterpagosPortalSync", "ResolverMerchantId")
            Return ""
        End Try
    End Function

    Public Shared Function ResolverPosId() As String
        Dim overridePos As String = ObtenerParametroCaja("INTERPAGOS_POS_ID")
        If Not String.IsNullOrWhiteSpace(overridePos) Then
            Return overridePos
        End If
        Return If(Gl_Caja, "").Trim()
    End Function

    Public Shared Sub GuardarParametroConfigCaja(parametro As String, valor As String, caja As String)
        Using conn As New OdbcConnection(myStringConnection)
            conn.Open()
            Dim countSql As String = "SELECT COUNT(*) FROM configCaja WHERE parametro = ? AND caja = ?"
            Dim existe As Integer = 0
            Using cmdCheck As New OdbcCommand(countSql, conn)
                cmdCheck.Parameters.AddWithValue("@p1", parametro)
                cmdCheck.Parameters.AddWithValue("@p2", caja)
                existe = Convert.ToInt32(cmdCheck.ExecuteScalar())
            End Using

            If existe > 0 Then
                Using cmdUpd As New OdbcCommand("UPDATE configCaja SET variable = ? WHERE parametro = ? AND caja = ?", conn)
                    cmdUpd.Parameters.AddWithValue("@p1", valor)
                    cmdUpd.Parameters.AddWithValue("@p2", parametro)
                    cmdUpd.Parameters.AddWithValue("@p3", caja)
                    cmdUpd.ExecuteNonQuery()
                End Using
            Else
                Using cmdIns As New OdbcCommand("INSERT INTO configCaja (parametro, variable, caja) VALUES (?, ?, ?)", conn)
                    cmdIns.Parameters.AddWithValue("@p1", parametro)
                    cmdIns.Parameters.AddWithValue("@p2", valor)
                    cmdIns.Parameters.AddWithValue("@p3", caja)
                    cmdIns.ExecuteNonQuery()
                End Using
            End If
        End Using
    End Sub

    Public Shared Async Function SincronizarCredencialesAsync() As Task(Of (Ok As Boolean, AccessToken As String, TerminalId As String, Status As String, Message As String))
        System.Net.ServicePointManager.SecurityProtocol = DirectCast(3072, System.Net.SecurityProtocolType)

        Dim portalUrl As String = ObtenerParametroCaja("INTERPAGOS_PORTAL_URL")
        If String.IsNullOrWhiteSpace(portalUrl) Then
            RegistrarLog("INTERPAGOS_PORTAL_URL no está configurado en configCaja.", "InterpagosPortalSync", "SincronizarCredencialesAsync")
            Return (False, "", "", "NOT_CONFIGURED", "INTERPAGOS_PORTAL_URL no está configurado en configCaja.")
        End If

        Dim merchantId As String = ResolverMerchantId()
        Dim posId As String = ResolverPosId()
        If String.IsNullOrWhiteSpace(merchantId) OrElse String.IsNullOrWhiteSpace(posId) Then
            RegistrarLog($"Identidad incompleta: merchantId='{merchantId}', posId='{posId}'", "InterpagosPortalSync", "SincronizarCredencialesAsync")
            Return (False, "", "", "MISSING_IDENTITY", "No se pudo determinar merchant_id (RUT) o pos_id (caja).")
        End If

        Dim apiKey As String = ObtenerParametroCaja("INTERPAGOS_POS_API_KEY")
        Dim endpoint As String = portalUrl.TrimEnd("/"c) & "/api/v1/pos/token"

        Try
            Dim payloadJson As String = JsonConvert.SerializeObject(New With {
                .merchant_id = merchantId,
                .pos_id = posId
            })

            Using req As New HttpRequestMessage(HttpMethod.Post, endpoint)
                req.Content = New StringContent(payloadJson, Encoding.UTF8, "application/json")
                req.Headers.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))
                If Not String.IsNullOrWhiteSpace(apiKey) Then
                    req.Headers.Add("X-Api-Key", apiKey)
                End If

                Using res As HttpResponseMessage = Await _httpClient.SendAsync(req).ConfigureAwait(False)
                    Dim body As String = Await res.Content.ReadAsStringAsync().ConfigureAwait(False)
                    Dim json As JObject = Nothing
                    Try
                        json = JObject.Parse(body)
                    Catch
                    End Try

                    Dim statusStr As String = If(json?("status")?.ToString(), If(res.IsSuccessStatusCode, "OK", $"HTTP_{CInt(res.StatusCode)}"))
                    Dim msgStr As String = If(json?("message")?.ToString(), "")

                    If res.IsSuccessStatusCode AndAlso String.Equals(statusStr, "READY", StringComparison.OrdinalIgnoreCase) Then
                        Dim token As String = If(json("access_token")?.ToString(), "").Trim()
                        Dim terminalId As String = If(json("terminal_id")?.ToString(), "").Trim()
                        Dim liveMode As Boolean = If(json("live_mode") IsNot Nothing, json("live_mode").Value(Of Boolean)(), True)

                        If String.IsNullOrWhiteSpace(token) Then
                            Return (False, "", "", "EMPTY_TOKEN", "El portal respondió READY pero sin access_token.")
                        End If

                        Dim cajaDestino As String = If(Gl_Caja, "1").Trim()
                        GuardarParametroConfigCaja("MP_ACCESS_TOKEN", token, cajaDestino)
                        If Not String.IsNullOrWhiteSpace(terminalId) Then
                            GuardarParametroConfigCaja("MP_DEVICE_ID", terminalId, cajaDestino)
                        End If
                        Dim modo As String = If(Not liveMode OrElse token.StartsWith("TEST-", StringComparison.OrdinalIgnoreCase), "TEST", "PROD")
                        GuardarParametroConfigCaja("MP_MODO", modo, cajaDestino)

                        Return (True, token, terminalId, "READY", "Credenciales sincronizadas desde el portal Interpagos.")
                    End If

                    RegistrarLog($"Portal Interpagos respondió {statusStr}: {msgStr}", "InterpagosPortalSync", "SincronizarCredencialesAsync")
                    Return (False, "", "", statusStr, If(String.IsNullOrWhiteSpace(msgStr), $"Error HTTP {CInt(res.StatusCode)}", msgStr))
                End Using
            End Using
        Catch ex As Exception
            RegistrarLog($"Error conectando a portal Interpagos ({endpoint}): {ex.Message}", "InterpagosPortalSync", "SincronizarCredencialesAsync")
            Return (False, "", "", "NETWORK_ERROR", ex.Message)
        End Try
    End Function

    Public Shared Async Function ObtenerUrlVinculacionAsync() As Task(Of (Ok As Boolean, AuthUrl As String, Message As String))
        System.Net.ServicePointManager.SecurityProtocol = DirectCast(3072, System.Net.SecurityProtocolType)

        Dim portalUrl As String = ObtenerParametroCaja("INTERPAGOS_PORTAL_URL")
        If String.IsNullOrWhiteSpace(portalUrl) Then
            Return (False, "", "INTERPAGOS_PORTAL_URL no está configurado en configCaja.")
        End If

        Dim merchantId As String = ResolverMerchantId()
        If String.IsNullOrWhiteSpace(merchantId) Then
            Return (False, "", "No se pudo determinar el RUT de la empresa.")
        End If

        Dim apiKey As String = ObtenerParametroCaja("INTERPAGOS_POS_API_KEY")
        Dim endpoint As String = portalUrl.TrimEnd("/"c) & "/api/v1/mercadopago/pos/connect-url"

        Try
            Dim payloadJson As String = JsonConvert.SerializeObject(New With {
                .merchant_id = merchantId
            })

            Using req As New HttpRequestMessage(HttpMethod.Post, endpoint)
                req.Content = New StringContent(payloadJson, Encoding.UTF8, "application/json")
                req.Headers.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))
                If Not String.IsNullOrWhiteSpace(apiKey) Then
                    req.Headers.Add("X-Api-Key", apiKey)
                End If

                Using res As HttpResponseMessage = Await _httpClient.SendAsync(req).ConfigureAwait(False)
                    Dim body As String = Await res.Content.ReadAsStringAsync().ConfigureAwait(False)
                    Dim json As JObject = Nothing
                    Try
                        json = JObject.Parse(body)
                    Catch
                    End Try

                    If res.IsSuccessStatusCode AndAlso Not String.IsNullOrWhiteSpace(json?("auth_url")?.ToString()) Then
                        Return (True, json("auth_url").ToString(), "URL generada.")
                    End If

                    Dim msg As String = If(json?("message")?.ToString(), $"Error HTTP {CInt(res.StatusCode)}")
                    Return (False, "", msg)
                End Using
            End Using
        Catch ex As Exception
            RegistrarLog($"Error obteniendo auth_url ({endpoint}): {ex.Message}", "InterpagosPortalSync", "ObtenerUrlVinculacionAsync")
            Return (False, "", ex.Message)
        End Try
    End Function
End Class
