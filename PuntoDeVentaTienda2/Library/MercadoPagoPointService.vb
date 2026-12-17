Imports System.Globalization
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Text
Imports System.Threading.Tasks
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class MercadoPagoPointService

    Private Shared ReadOnly client As New HttpClient()
    Private Const BaseUrl As String = "https://api.mercadopago.com"

    Public Class PointDevice
        Public Property Id As String
        Public Property OperatingMode As String
        Public Property PosId As String
        Public Property StoreId As String

        Public Overrides Function ToString() As String
            Return Id
        End Function
    End Class

    Public Class PointPaymentIntent
        Public Property Id As String
        Public Property Status As String ' created, at_terminal, action_required, processed, failed, canceled, expired
        Public Property Amount As Decimal
        Public Property PaymentId As Nullable(Of Long)
        Public Property OrderPaymentId As String
        Public Property PaymentStatus As String
        Public Property PaymentStatusDetail As String
        Public Property CardBrand As String
        Public Property PaymentTypeId As String
        Public Property Installments As Integer = 1
        Public Property ErrorMessage As String
    End Class

    Public Class PointPaymentDetail
        Public Property Id As Long
        Public Property Status As String
        Public Property StatusDetail As String
        Public Property AuthorizationCode As String
        Public Property CardLastFourDigits As String
        Public Property CardBrand As String
        Public Property PaymentTypeId As String
        Public Property Amount As Decimal
        Public Property Installments As Integer
        Public Property DateApproved As Nullable(Of DateTime)
    End Class

    ''' <summary>
    ''' Obtiene la lista de terminales Point asociados a la cuenta mediante Point Orders API (/terminals/v1/list).
    ''' </summary>
    Public Shared Async Function ObtenerDispositivosAsync(accessToken As String) As Task(Of (Exito As Boolean, Dispositivos As List(Of PointDevice), Mensaje As String))
        Dim lista As New List(Of PointDevice)()
        Try
            Dim request As New HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}/terminals/v1/list?limit=50&offset=0")
            request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", accessToken.Trim())
            request.Headers.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))

            Dim response = Await client.SendAsync(request).ConfigureAwait(False)
            Dim jsonStr = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)

            If response.IsSuccessStatusCode Then
                Dim json = JObject.Parse(jsonStr)
                Dim terminalsArray = If(json("data")?("terminals"), json("terminals"))
                If terminalsArray IsNot Nothing Then
                    For Each dev In terminalsArray
                        Dim d As New PointDevice With {
                            .Id = dev("id")?.ToString(),
                            .OperatingMode = dev("operating_mode")?.ToString(),
                            .PosId = dev("pos_id")?.ToString(),
                            .StoreId = dev("store_id")?.ToString()
                        }
                        lista.Add(d)
                    Next
                End If
                Return (True, lista, "Dispositivos obtenidos correctamente.")
            Else
                Return (False, lista, $"Error de API ({response.StatusCode}): {jsonStr}")
            End If
        Catch ex As Exception
            Return (False, lista, $"Excepción de conexión: {ex.Message}")
        End Try
    End Function

    ''' <summary>
    ''' Envía una orden de cobro al terminal Point mediante Point Orders API (POST /v1/orders).
    ''' </summary>
    Public Shared Async Function CrearIntentoCobroAsync(accessToken As String, deviceId As String, amount As Decimal, description As String, externalReference As String) As Task(Of (Exito As Boolean, Intent As PointPaymentIntent, Mensaje As String))
        Dim intent As New PointPaymentIntent()
        Try
            Dim url = $"{BaseUrl}/v1/orders"
            Dim amountStr As String = Math.Round(amount, 0, MidpointRounding.AwayFromZero).ToString("0", CultureInfo.InvariantCulture)
            Dim extRef As String = If(String.IsNullOrEmpty(externalReference), "POS-" & DateTime.Now.ToString("yyyyMMddHHmmss"), externalReference)
            If extRef.Length > 64 Then extRef = extRef.Substring(0, 64)

            Dim payload = New With {
                .type = "point",
                .external_reference = extRef,
                .description = description,
                .transactions = New With {
                    .payments = New Object() {
                        New With {
                            .amount = amountStr
                        }
                    }
                },
                .config = New With {
                    .point = New With {
                        .terminal_id = deviceId.Trim(),
                        .print_on_terminal = "no_ticket"
                    }
                }
            }

            Dim jsonBody = JsonConvert.SerializeObject(payload)
            Dim request As New HttpRequestMessage(HttpMethod.Post, url) With {
                .Content = New StringContent(jsonBody, Encoding.UTF8, "application/json")
            }
            request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", accessToken.Trim())
            request.Headers.Add("X-Idempotency-Key", Guid.NewGuid().ToString())

            Dim response = Await client.SendAsync(request).ConfigureAwait(False)
            Dim jsonStr = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)

            If response.IsSuccessStatusCode Then
                Dim json = JObject.Parse(jsonStr)
                intent.Id = json("id")?.ToString()
                intent.Status = json("status")?.ToString()
                intent.Amount = amount
                Return (True, intent, "Orden enviada al terminal Point.")
            Else
                Return (False, intent, $"Error al enviar orden ({response.StatusCode}): {jsonStr}")
            End If
        Catch ex As Exception
            Return (False, intent, $"Excepción al crear cobro: {ex.Message}")
        End Try
    End Function

    ''' <summary>
    ''' Consulta el estado actual de una orden Point (GET /v1/orders/{id}).
    ''' </summary>
    Public Shared Async Function ConsultarIntentoCobroAsync(accessToken As String, orderId As String) As Task(Of (Exito As Boolean, Intent As PointPaymentIntent, Mensaje As String))
        Dim intent As New PointPaymentIntent()
        Try
            Dim url = $"{BaseUrl}/v1/orders/{orderId.Trim()}"
            Dim request As New HttpRequestMessage(HttpMethod.Get, url)
            request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", accessToken.Trim())

            Dim response = Await client.SendAsync(request).ConfigureAwait(False)
            Dim jsonStr = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)

            If response.IsSuccessStatusCode Then
                Dim json = JObject.Parse(jsonStr)
                intent.Id = json("id")?.ToString()
                intent.Status = json("status")?.ToString()
                intent.PaymentStatusDetail = json("status_detail")?.ToString()

                If json("total_paid_amount") IsNot Nothing AndAlso Decimal.TryParse(json("total_paid_amount").ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, Nothing) Then
                    intent.Amount = Decimal.Parse(json("total_paid_amount").ToString(), NumberStyles.Any, CultureInfo.InvariantCulture)
                End If

                Dim paymentsArr = json("transactions")?("payments")
                If paymentsArr IsNot Nothing AndAlso paymentsArr.HasValues Then
                    Dim p0 = paymentsArr(0)
                    intent.OrderPaymentId = p0("id")?.ToString()
                    intent.PaymentStatus = p0("status")?.ToString()
                    If p0("status_detail") IsNot Nothing Then
                        intent.PaymentStatusDetail = p0("status_detail")?.ToString()
                    End If

                    Dim refId = p0("reference")?("id")?.ToString()
                    If Not String.IsNullOrEmpty(refId) AndAlso IsNumeric(refId) Then
                        intent.PaymentId = Convert.ToInt64(refId)
                    End If

                    Dim pm = p0("payment_method")
                    If pm IsNot Nothing Then
                        intent.CardBrand = pm("id")?.ToString()
                        intent.PaymentTypeId = pm("type")?.ToString()
                        If pm("installments") IsNot Nothing AndAlso IsNumeric(pm("installments").ToString()) Then
                            intent.Installments = Convert.ToInt32(pm("installments").ToString())
                        End If
                    End If
                End If

                Return (True, intent, $"Estado: {intent.Status}")
            Else
                Return (False, intent, $"Error al consultar estado ({response.StatusCode}): {jsonStr}")
            End If
        Catch ex As Exception
            Return (False, intent, $"Excepción al consultar: {ex.Message}")
        End Try
    End Function

    ''' <summary>
    ''' Obtiene los detalles bancarios y de tarjeta del pago aprobado desde /v1/payments/{id}.
    ''' </summary>
    Public Shared Async Function ObtenerDetallePagoAsync(accessToken As String, paymentId As Long) As Task(Of (Exito As Boolean, Detalle As PointPaymentDetail, Mensaje As String))
        Dim det As New PointPaymentDetail()
        Try
            Dim url = $"{BaseUrl}/v1/payments/{paymentId}"
            Dim request As New HttpRequestMessage(HttpMethod.Get, url)
            request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", accessToken.Trim())

            Dim response = Await client.SendAsync(request).ConfigureAwait(False)
            Dim jsonStr = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)

            If response.IsSuccessStatusCode Then
                Dim json = JObject.Parse(jsonStr)
                det.Id = Convert.ToInt64(json("id").ToString())
                det.Status = json("status")?.ToString()
                det.StatusDetail = json("status_detail")?.ToString()
                det.AuthorizationCode = json("authorization_code")?.ToString()
                det.PaymentTypeId = json("payment_type_id")?.ToString()
                det.CardBrand = json("payment_method_id")?.ToString()

                If json("transaction_amount") IsNot Nothing Then
                    det.Amount = Convert.ToDecimal(json("transaction_amount"), CultureInfo.InvariantCulture)
                End If
                If json("installments") IsNot Nothing Then
                    det.Installments = Convert.ToInt32(json("installments"))
                End If

                Dim cardToken = json("card")
                If cardToken IsNot Nothing Then
                    det.CardLastFourDigits = cardToken("last_four_digits")?.ToString()
                End If

                If json("date_approved") IsNot Nothing AndAlso DateTime.TryParse(json("date_approved").ToString(), Nothing) Then
                    det.DateApproved = DateTime.Parse(json("date_approved").ToString())
                End If

                Return (True, det, "Detalle obtenido correctamente.")
            Else
                Return (False, det, $"Error al obtener detalle ({response.StatusCode}): {jsonStr}")
            End If
        Catch ex As Exception
            Return (False, det, $"Excepción al obtener detalle: {ex.Message}")
        End Try
    End Function

    ''' <summary>
    ''' Cancela la orden en el terminal Point mediante Point Orders API (POST /v1/orders/{id}/cancel).
    ''' </summary>
    Public Shared Async Function CancelarIntentoCobroAsync(accessToken As String, deviceId As String, orderId As String) As Task(Of (Exito As Boolean, Mensaje As String))
        Try
            Dim url = $"{BaseUrl}/v1/orders/{orderId.Trim()}/cancel"
            Dim request As New HttpRequestMessage(HttpMethod.Post, url) With {
                .Content = New StringContent("{}", Encoding.UTF8, "application/json")
            }
            request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", accessToken.Trim())
            request.Headers.Add("X-Idempotency-Key", Guid.NewGuid().ToString())

            Dim response = Await client.SendAsync(request).ConfigureAwait(False)
            Dim jsonStr = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)

            If response.IsSuccessStatusCode Then
                Return (True, "Orden cancelada exitosamente en el terminal Point.")
            Else
                Return (False, $"Error al cancelar ({response.StatusCode}): {jsonStr}")
            End If
        Catch ex As Exception
            Return (False, $"Excepción al cancelar orden: {ex.Message}")
        End Try
    End Function

    ''' <summary>
    ''' Mapea los datos del pago de Mercado Pago a la clase común RespuestaPagosTarjeta que usa el sistema POS.
    ''' </summary>
    Friend Shared Function MapearARespuestaPagosTarjeta(intent As PointPaymentIntent, detalle As PointPaymentDetail, deviceId As String) As RespuestaPagosTarjeta
        Dim resp As New RespuestaPagosTarjeta()
        If detalle IsNot Nothing AndAlso detalle.Id > 0 Then
            resp.Responsecode = If(detalle.Status = "approved", "00", "01")
            resp.Responsemessage = If(detalle.Status = "approved", "Aprobada", detalle.StatusDetail)
            resp.Success = (detalle.Status = "approved").ToString()
            resp.CommerceCode = "MERCADOPAGO"
            resp.TerminalId = deviceId
            resp.AuthorizationCode = detalle.AuthorizationCode
            resp.Amount = detalle.Amount.ToString("0")
            resp.SharesNumber = detalle.Installments.ToString()
            resp.Last4Digits = detalle.CardLastFourDigits
            resp.OperationNumber = detalle.Id.ToString()
            resp.CardType = If(detalle.PaymentTypeId = "credit_card", "CREDITO", "DEBITO")
            resp.CardBrand = detalle.CardBrand?.ToUpper()
            resp.RealDate = If(detalle.DateApproved.HasValue, detalle.DateApproved.Value.ToString("yyyy-MM-dd HH:mm:ss"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
        ElseIf intent IsNot Nothing AndAlso If(intent.Status, "").ToLower() = "processed" Then
            resp.Responsecode = "00"
            resp.Responsemessage = "Aprobada"
            resp.Success = "True"
            resp.CommerceCode = "MERCADOPAGO"
            resp.TerminalId = deviceId
            resp.Amount = intent.Amount.ToString("0")
            resp.SharesNumber = intent.Installments.ToString()
            resp.OperationNumber = intent.Id
            resp.CardType = If(intent.PaymentTypeId = "credit_card", "CREDITO", "DEBITO")
            resp.CardBrand = intent.CardBrand?.ToUpper()
            resp.RealDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        Else
            resp.Responsecode = "01"
            resp.Responsemessage = If(intent IsNot Nothing, intent.PaymentStatusDetail, "Error desconocido")
            resp.Success = "False"
        End If
        Return resp
    End Function

End Class
