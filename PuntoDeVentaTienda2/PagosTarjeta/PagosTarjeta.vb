Imports System.Data.Odbc
Imports System.Data.SqlClient
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Security
Imports System.Text
Imports System.Threading
Imports System.Threading.Tasks
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports Cl.Ciros.Interpagos.MercadoPago

Public Class PagosTarjeta
    Dim Monto As String
    Dim TipoPago As String
    Dim path As String = Environment.CurrentDirectory()
    Dim _currentExternalRef As String = ""
    Dim _currentOrderId As String = ""
    Dim _mpGateway As MercadoPagoGateway = Nothing
    Dim _canceladoPorUsuario As Boolean = False
    Dim _registroPasarelaGuardado As Boolean = False
    Dim _autoIniciarMP As Boolean = False
    Dim WithEvents _btnSimularSandbox As Button = Nothing
    Dim WithEvents _btnDesbloquearMP As Button = Nothing
    Dim WithEvents _spinnerTimer As New System.Windows.Forms.Timer With {.Interval = 16}
    Dim _spinnerActivo As Boolean = False
    Dim _spinnerAngle As Single = 0.0F
    Private Shared ReadOnly _mpDetailHttp As New HttpClient() With {
        .Timeout = TimeSpan.FromSeconds(4)
    }

    Private Sub IniciarSpinner()
        ImgStatus.Image = Nothing
        _spinnerActivo = True
        _spinnerTimer.Start()
        ImgStatus.Invalidate()
    End Sub

    Private Sub DetenerSpinner()
        _spinnerActivo = False
        _spinnerTimer.Stop()
        ImgStatus.Invalidate()
    End Sub

    Private Sub _spinnerTimer_Tick(sender As Object, e As EventArgs) Handles _spinnerTimer.Tick
        _spinnerAngle = (_spinnerAngle + 6.0F) Mod 360.0F
        ImgStatus.Invalidate()
    End Sub

    Private Sub ImgStatus_Paint(sender As Object, e As PaintEventArgs) Handles ImgStatus.Paint
        If Not _spinnerActivo Then Return

        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality

        Dim size As Single = Math.Min(ImgStatus.Width, ImgStatus.Height) - 16.0F
        If size <= 8.0F Then Return
        Dim x As Single = (ImgStatus.Width - size) / 2.0F
        Dim y As Single = (ImgStatus.Height - size) / 2.0F
        Dim rect As New RectangleF(x, y, size, size)

        Using trackPen As New Pen(Color.FromArgb(220, 228, 238), 4.5F)
            g.DrawEllipse(trackPen, rect)
        End Using

        Using arcPen As New Pen(Color.FromArgb(0, 120, 215), 4.5F)
            arcPen.StartCap = LineCap.Round
            arcPen.EndCap = LineCap.Round
            g.DrawArc(arcPen, rect, _spinnerAngle, 95.0F)
        End Using
    End Sub

    Sub New(ByVal TotalVenta As Int64,ByVal TipoTarjeta As Integer)
        InitializeComponent() 'es necesario que lleve esta linea
        Control.CheckForIllegalCrossThreadCalls = False '<-----Esto es lo importante
        Monto = TotalVenta
        TipoPago = TipoTarjeta
    End Sub
    Private Sub PagosTarjeta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        StyleCardPanel(PanelPOS, 14)
        LblTitulo.Text = "Enviando $ " & Monto
        Application.DoEvents()
        Select Case TipoPago
            Case 1
                Logo.Image = Image.FromFile(path & "\iconos\logo_transbank.png")
            Case 2
                Logo.Image = Image.FromFile(path & "\iconos\logo_bcipagos.png")
            Case 3
                If File.Exists(path & "\iconos\logo_mercadopago.png") Then
                    Logo.Image = Image.FromFile(path & "\iconos\logo_mercadopago.png")
                ElseIf File.Exists(path & "\iconos\logo_bcipagos.png") Then
                    Logo.Image = Image.FromFile(path & "\iconos\logo_bcipagos.png")
                End If
        End Select
        BtnConfirmar.Enabled = False
        CargarPOS()
        Dim CantidadPOS As String = PanelPOS.Controls.Count
        If CantidadPOS = 1 Then
            Dim rb As RadioButton = DirectCast(PanelPOS.Controls(0), RadioButton)
            LblPOS.Text = rb.Name
            BtnConfirmar.Enabled = True
            If TipoPago = 3 Then
                _autoIniciarMP = True
            Else
                BtnConfirmar.PerformClick()
                Application.DoEvents()
                Me.Show()
            End If
        End If
    End Sub

    Private Sub PagosTarjeta_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        If TipoPago = 3 AndAlso _autoIniciarMP Then
            _autoIniciarMP = False
            BtnConfirmar.PerformClick()
        End If
    End Sub
    Public Function PagarBCIPagos(ByRef Monto As String, ByRef URL As String, ByRef POS_ID As String)
        Try
            Dim Pagos As New BCIPAGOS.Pagos With {
            .amount = Monto
            }
            Dim Method As String = "POST"

            Dim Ruta As String = URL & POS_ID & "/sale"
            Dim output As String = JsonConvert.SerializeObject(Pagos)
            Dim Post As Byte() = Encoding.UTF8.GetBytes(output)
            Dim Data As String = ApiSend(Ruta, Post, "application/json", Method, "")
            Dim TransactionId As String = Data
            Console.WriteLine(TransactionId)
            'PanelPagoTarjeta.Visible = True
            LblDescripcion.Text = "Enviando pago a " & LblDescripcion.Text
            'ImgStatus.BackgroundImage = Image.FromFile(path & "\Graficos\Spinner.gif")
            IniciarSpinner()

            Application.DoEvents()
            'Pausa de 6 segundos antes de consultar la respuesta
            Threading.Thread.Sleep(6000)
            If ConsultarBCIPagos(TransactionId, URL, POS_ID) Then
                'PanelMensajePagoTarjeta.Visible = False
                Return True
            Else
                Return False
            End If
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "PagosTarjeta", "PagarBCIPagos")
            Return False
        End Try

    End Function
    Public Function ConsultarBCIPagos(ByRef TransactionId As String, ByRef URL As String, ByRef POS_ID As String)
        Try

            Dim Method As String = "GET"
            Dim respuestaValida As Boolean = False
            Dim intentosMaximos As Integer = 15
            Dim esperaMilisegundos As Integer = 10000 ' 1 segundo entre intentos
            Dim intento As Integer = 0
            Do While intento < intentosMaximos AndAlso Not respuestaValida
                Dim Ruta As String = URL & POS_ID & "/details/" & TransactionId
                Dim output As String = JsonConvert.SerializeObject("")
                Dim Post As Byte() = Encoding.UTF8.GetBytes(output)
                Dim Data As String = ApiSend(Ruta, Post, "application/json", Method, "")
                Console.WriteLine(Data)

                Application.DoEvents()
                'Validar si el pago fue aprobado
                Dim json As JObject = JObject.Parse(Data)
                Dim sale As JObject = json("SaleResponse")

                If sale IsNot Nothing Then
                    If sale("AuthResultCode")?.ToString() = "00" Then
                        respuestaValida = True
                        LblTitulo.ForeColor = Color.Green
                        LblTitulo.Text = "Estado:   " & sale("ResponseMessage").ToString
                        DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Success.png")
                        Application.DoEvents()
                        Dim NroTransaccion As Int64 = New Random().Next(0, 999999).ToString("D6")
                        Dim IDPOS As String = BuscaBasicos("id", "PagosTarjeta_POS", " where POS_ID = '" & POS_ID & "'")
                        GuardarPagoBCI(Data, NroTransaccion, TransactionId, IDPOS, "Sale") ' Tu función de inserción
                        Return True
                    Else
                        LblTitulo.ForeColor = Color.Red
                        LblTitulo.Text = "Error: " & sale("ResponseMessage").ToString
                        DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Error.png")
                        Application.DoEvents()
                        Return False
                    End If
                Else
                    If sale IsNot Nothing Then
                        Select sale("ResponseMessage").ToString
                            Case "Tiempo maximo de respuesta alcanzado"
                                LblTitulo.ForeColor = Color.Red
                                LblTitulo.Text = "Error: " & sale("ResponseMessage").ToString
                                DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Error.png")
                                Application.DoEvents()
                                Return False
                            Case Else
                                LblTitulo.ForeColor = Color.Red
                                LblTitulo.Text = "Error: " & sale("ResponseMessage").ToString
                                DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Error.png")
                                Application.DoEvents()
                                Return False

                        End Select
                    End If
                    intento += 1
                    Thread.Sleep(esperaMilisegundos)
                End If
            Loop
            If Not respuestaValida Then
                Console.WriteLine("No se obtuvo una respuesta válida después de " & intentosMaximos & " intentos.")
                LblTitulo.ForeColor = Color.Red
                LblTitulo.Text = "No se obtuvo una respuesta válida después de " & intentosMaximos & " intentos."
                DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Error.png")
                Application.DoEvents()
                Return False
            End If

            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "PagosTarjeta", "ConsultarBCIPagos")
            Return False
        End Try

    End Function

    Private Async Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnConfirmar.Click
        LblTitulo.Text = "Esperando respuesta"
        If (LblPOS.Text = "") Then
            LblTitulo.Text = "Debe seleccionar un POS"
            MsgBox("Debe seleccionar un POS")
            Exit Sub
        End If
        Select Case TipoPago
            Case 2 ' BCIPagos
                Dim URL As String = BuscaBasicos("variable", "configCaja", " where parametro = 'URL_BCIPAGOS'")
                If PagarBCIPagos(Monto, URL, LblPOS.Text) Then
                    DialogResult = DialogResult.OK
                Else
                    Exit Sub
                End If
            Case 3 ' Mercado Pago Point
                If Await PagarMercadoPagoAsync(Monto, LblPOS.Text) Then
                    DialogResult = DialogResult.OK
                Else
                    Exit Sub
                End If
        End Select
    End Sub
    Private Function CargarPOS()
        Try
            If TipoPago = 3 Then
                PanelPOS.Controls.Clear()
                Dim deviceId As String = BuscaBasicos("variable", "configCaja", " where parametro = 'MP_DEVICE_ID' and (caja = " & Gl_Caja & " or caja is null)")
                If Not String.IsNullOrEmpty(deviceId) Then
                    Dim imgMp As String = If(File.Exists(path & "\iconos\smart2.png"), "\iconos\smart2.png", "\iconos\FormaPOS.png")
                    CrearBotonPOS(deviceId, "Point: " & deviceId, 10, 20, imgMp, True)
                End If
                Return True
            End If

            Dim ESP As Integer = 20 'Espacio entre CheckBoxs
            Dim Inicial As Integer = 10
            Dim I As Integer = 0
            Dim Cantidad As Integer = 3
            Dim Check As Boolean = False

            PanelPOS.Controls.Clear()
            Dim Cadena = "SELECT id, POS_ID, descripcion, Caja FROM PagosTarjeta_POS where Activa=1 ORDER BY CASE WHEN Caja = " & Gl_Caja & " THEN 0 ELSE 1 END, id;"
            ' utilizar el adaptador para llenar el dataset con una tabla
            Using Mycon As New OdbcConnection(myStringConnection)
                Mycon.Open()
                Dim Cmd As New OdbcCommand(Cadena, Mycon)
                Dim registro = Cmd.ExecuteReader()
                While registro.Read()
                    If (I > 2) Then
                        I = 0
                        Inicial = 10
                        ESP = ESP + 100
                    End If
                    If Check = False Then
                        If (registro("Caja").ToString = Gl_Caja) Then
                            Check = True
                        Else
                            Check = False
                        End If
                    Else
                        Check = False
                    End If
                    Dim Imagen As String = "\iconos\FormaPOS.png"

                    CrearBotonPOS(registro("POS_ID").ToString, registro("descripcion").ToString, Inicial, ESP, Imagen, Check)
                    Inicial = Inicial + 195
                    I = I + 1
                End While
                Mycon.Close()
            End Using
            
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "PagosTarjeta", "CargarPOS")
            Return False
        End Try
    End Function
    Public Function CrearBotonPOS(ByRef Nombre As String, ByRef Texto As String, ByRef x As Integer, ByRef y As Integer, ByRef Imagen As String, ByRef Check As Boolean)
        Try
            Dim Boton As New RadioButton
            With Boton
                .Width = 180
                .Height = 80
                .Name = Nombre 'Ésta es la clave de la solución: le damos un nombre distintivo a cada checkbox para luego poder identificar sus propiedades
                .Text = Texto
                .TextAlign = ContentAlignment.TopCenter
                .Font = New Font("Arial", 10, FontStyle.Bold)
                .ForeColor = Color.Black
                .Location = New Point(x, y)
                .Visible = True
                .BackgroundImage = Image.FromFile(path & Imagen)
#Disable Warning BC42025 ' Acceso del miembro compartido, el miembro de constante, el miembro de enumeración o el tipo anidado a través de una instancia
                .BackgroundImageLayout = If(Imagen.IndexOf("smart2", StringComparison.OrdinalIgnoreCase) >= 0, ImageLayout.Zoom, BackgroundImageLayout.Stretch)
#Enable Warning BC42025 ' Acceso del miembro compartido, el miembro de constante, el miembro de enumeración o el tipo anidado a través de una instancia
                .Appearance = Appearance.Button
                .FlatStyle = FlatStyle.Flat
                .FlatAppearance.BorderSize = 0
                .Checked = Check
            End With
            AddHandler Boton.Click, AddressOf CheckPOS_Clicked
            PanelPOS.Controls.Add(Boton)
            Boton.BringToFront
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "PagosTarjeta", "CrearBotonPOS")
            Return False
        End Try
    End Function
    Public Sub CheckPOS_Clicked(sender As Object, e As EventArgs)
        Dim rb As RadioButton = DirectCast(sender, RadioButton)
        LblPOS.Text = rb.Name
        LblDescripcion.Text = rb.Text
        If TipoPago <> 3 OrElse Not File.Exists(path & "\iconos\smart2.png") Then
            rb.BackgroundImage = Image.FromFile(path & "\iconos\FormaPOSCheck.png")
        End If
        BtnConfirmar.Enabled = True


    End Sub
    Public Function ApiSend(uri As String, jsonDataBytes As Byte(), contentType As String, method As String, Autoriza As String) As String
        Try
            Application.DoEvents()
            'Dim req As WebRequest = WebRequest.Create(uri)
            Dim req As HttpWebRequest = HttpWebRequest.Create(uri)

            req.ContentType = contentType
            req.Accept = "application/json; charset=utf-8"
            req.Method = method
            
            'req.Headers.Add("Authorization", Autoriza)
            Application.DoEvents()
            If method = "POST" Then
                req.ContentLength = jsonDataBytes.Length
                Dim stream = req.GetRequestStream()
                stream.Write(jsonDataBytes, 0, jsonDataBytes.Length)
                stream.Close()
            End If      
            Dim response = req.GetResponse().GetResponseStream()

            Dim reader As New StreamReader(response)
            Dim res = reader.ReadToEnd()
            reader.Close()
            response.Close()
            Return res
        Catch ex As Exception
            RegistrarLog(ex.Message, "PagosTarjeta", "ApiSend")
            Return "Fallo"
        End Try
    End Function
    Sub GuardarPagoBCI(Data As String,NroTransacciones As Int64,ByRef TransactionId As String,ByRef IdPOS As String,ByRef Tipo As String)
        Try
            Dim json As JObject = JObject.Parse(Data)
            Dim sale As JObject = json("SaleResponse")

            Select Case Tipo
                Case "Sale"
                    sale = json("SaleResponse")
                Case "Void"
                    sale = json("VoidResponse")
                Case "Return"
                    sale = json("ReturnResponse")
            End Select

            If sale("AuthResultCode")?.ToString() = "00" Then
                Dim answerKey As String = sale("AnswerKey")?.ToString()

                Using conn As New OdbcConnection(myStringConnection)
                    conn.Open()
                    ' Verificar si AnswerKey ya existe
                    Dim checkCmd As New OdbcCommand("SELECT COUNT(*) as Total FROM Pagos_BCIPagos WHERE AnswerKey = '" & answerKey & "'", conn)
                    'checkCmd.Parameters.Add(New SqlParameter("", answerKey))
                    Dim existe As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                    If existe > 0 Then
                        Console.WriteLine("Registro con AnswerKey ya existe. No se insertará.")
                        Exit Sub
                    End If

                    Dim cmd As New OdbcCommand("
                    INSERT INTO Pagos_BCIPagos (
                        Amount, AnswerKey, AuthCode, AuthDateTime, AuthHostMsgType, AuthHostProcessCode, AuthRRN,
                        AuthResultCode, AuthTicket, BranchIdentification, CardCategory_ForeignIdentifier, CardCategory_Name,
                        CardDescription, CardHashing, CardNumber, CardReadMode, CardReadModeDescription, CardTypeDescription,
                        CompanyIdentification, CurrencyCode, CurrencyDescription, CurrencySymbol, HostID, HostMsgType,
                        MerchantCategory_Code, MerchantID, POSIdentification, PaymentMethodDescription, PaymentMethodId,
                        Plan_Cashback_IsAllowed, Plan_Category, Plan_Currency, Plan_Deferral_IsAllowed, Plan_Description,
                        Plan_FacilityPayments, Plan_FacilityType, Plan_ForeignIdentifier, Plan_Host_Id, Plan_Id, Plan_IsDynamic,
                        Plan_Rate, PlanDescription, PublicAnswerKey, Reference, ResponseCode, ResponseMessage, Sequence,
                        SettlementBatchNumber, SystemIdentification, TaxFinancialCostPercentage, TerminalID, TerminalTrace,
                        TipAmount, TransactionAuthenticationType, TransactionDescription, TransactionFacilityPayments,
                        TransactionFacilityType, TransactionRequestAmount, TransactionResolutionMode, TransmitionDateTime,
                        ValueFacilityPayments, NroFact, Tpdoc, FechaTurno, Turno, Caja, NroTransaccion, TransactionId, IdPOS
                    ) VALUES (
                        ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?
                    )", conn)


                    ' Asignar parámetros
                    cmd.Parameters.AddWithValue("@Amount", CDbl(sale("Amount")))
                    cmd.Parameters.AddWithValue("@AnswerKey", sale("AnswerKey")?.ToString())
                    cmd.Parameters.AddWithValue("@AuthCode", sale("AuthCode")?.ToString())
                    cmd.Parameters.AddWithValue("@AuthDateTime", DateTime.Parse(sale("AuthDateTime")?.ToString()))
                    cmd.Parameters.AddWithValue("@AuthHostMsgType", sale("AuthHostMsgType")?.ToString())
                    cmd.Parameters.AddWithValue("@AuthHostProcessCode", If(sale("AuthHostProcessCode")?.ToString(), 0))
                    cmd.Parameters.AddWithValue("@AuthRRN", sale("AuthRRN")?.ToString())
                    cmd.Parameters.AddWithValue("@AuthResultCode", sale("AuthResultCode")?.ToString())
                    cmd.Parameters.AddWithValue("@AuthTicket", CInt(sale("AuthTicket")))
                    cmd.Parameters.AddWithValue("@BranchIdentification", sale("BranchIdentification")?.ToString())
                    cmd.Parameters.AddWithValue("@CardCategory_ForeignIdentifier", sale("CardCategory")?("ForeignIdentifier")?.ToString())
                    cmd.Parameters.AddWithValue("@CardCategory_Name", sale("CardCategory")?("Name")?.ToString())
                    cmd.Parameters.AddWithValue("@CardDescription", sale("CardDescription")?.ToString())
                    cmd.Parameters.AddWithValue("@CardHashing", sale("CardHashing")?.ToString())
                    cmd.Parameters.AddWithValue("@CardNumber", sale("CardNumber")?.ToString())
                    cmd.Parameters.AddWithValue("@CardReadMode", sale("CardReadMode")?.ToString())
                    cmd.Parameters.AddWithValue("@CardReadModeDescription", sale("CardReadModeDescription")?.ToString())
                    cmd.Parameters.AddWithValue("@CardTypeDescription", If(sale("CardTypeDescription")?.ToString(), ""))
                    cmd.Parameters.AddWithValue("@CompanyIdentification", sale("CompanyIdentification")?.ToString())
                    cmd.Parameters.AddWithValue("@CurrencyCode", CInt(sale("CurrencyCode")))
                    cmd.Parameters.AddWithValue("@CurrencyDescription", sale("CurrencyDescription")?.ToString())
                    cmd.Parameters.AddWithValue("@CurrencySymbol", sale("CurrencySymbol")?.ToString())
                    cmd.Parameters.AddWithValue("@HostID", CInt(sale("HostID")))
                    cmd.Parameters.AddWithValue("@HostMsgType", If(sale("HostMsgType")?.ToString(), ""))
                    cmd.Parameters.AddWithValue("@MerchantCategory_Code", CInt(sale("MerchantCategory")?("Code")))
                    cmd.Parameters.AddWithValue("@MerchantID", sale("MerchantID")?.ToString())
                    cmd.Parameters.AddWithValue("@POSIdentification", sale("POSIdentification")?.ToString())
                    cmd.Parameters.AddWithValue("@PaymentMethodDescription", sale("PaymentMethodDescription")?.ToString())
                    cmd.Parameters.AddWithValue("@PaymentMethodId", CInt(sale("PaymentMethodId")))
                    cmd.Parameters.AddWithValue("@Plan_Cashback_IsAllowed", CBool(sale("Plan")?("Cashback")?("IsAllowed")))
                    cmd.Parameters.AddWithValue("@Plan_Category", CInt(sale("Plan")?("Category")))
                    cmd.Parameters.AddWithValue("@Plan_Currency", CInt(sale("Plan")?("Currency")))
                    cmd.Parameters.AddWithValue("@Plan_Deferral_IsAllowed", CBool(sale("Plan")?("Deferral")?("IsAllowed")))
                    cmd.Parameters.AddWithValue("@Plan_Description", sale("Plan")?("Description")?.ToString())
                    cmd.Parameters.AddWithValue("@Plan_FacilityPayments", CInt(sale("Plan")?("FacilityPayments")))
                    cmd.Parameters.AddWithValue("@Plan_FacilityType", sale("Plan")?("FacilityType")?.ToString())
                    cmd.Parameters.AddWithValue("@Plan_ForeignIdentifier", sale("Plan")?("ForeignIdentifier")?.ToString())
                    cmd.Parameters.AddWithValue("@Plan_Host_Id", CInt(sale("Plan")?("Host")?("Id")))
                    cmd.Parameters.AddWithValue("@Plan_Id", sale("Plan")?("Id")?.ToString())
                    cmd.Parameters.AddWithValue("@Plan_IsDynamic", CBool(sale("Plan")?("IsDynamic")))
                    cmd.Parameters.AddWithValue("@Plan_Rate", CDec(sale("Plan")?("Rate")))
                    cmd.Parameters.AddWithValue("@PlanDescription", sale("PlanDescription")?.ToString())
                    cmd.Parameters.AddWithValue("@PublicAnswerKey", sale("PublicAnswerKey")?.ToString())
                    cmd.Parameters.AddWithValue("@Reference", sale("Reference")?.ToString())
                    cmd.Parameters.AddWithValue("@ResponseCode", CInt(sale("ResponseCode")))
                    cmd.Parameters.AddWithValue("@ResponseMessage", sale("ResponseMessage")?.ToString())
                    cmd.Parameters.AddWithValue("@Sequence", sale("Sequence")?.ToString())
                    cmd.Parameters.AddWithValue("@SettlementBatchNumber", CInt(sale("SettlementBatchNumber")))
                    cmd.Parameters.AddWithValue("@SystemIdentification", sale("SystemIdentification")?.ToString())
                    cmd.Parameters.AddWithValue("@TaxFinancialCostPercentage", CInt(If(sale("TaxFinancialCostPercentage"), 0)))
                    cmd.Parameters.AddWithValue("@TerminalID", sale("TerminalID")?.ToString())
                    cmd.Parameters.AddWithValue("@TerminalTrace", CInt(sale("TerminalTrace")))
                    cmd.Parameters.AddWithValue("@TipAmount", CDbl(sale("TipAmount")))
                    cmd.Parameters.AddWithValue("@TransactionAuthenticationType", sale("TransactionAuthenticationType")?.ToString())
                    cmd.Parameters.AddWithValue("@TransactionDescription", sale("TransactionDescription")?.ToString())
                    cmd.Parameters.AddWithValue("@TransactionFacilityPayments", CInt(sale("TransactionFacilityPayments")))
                    cmd.Parameters.AddWithValue("@TransactionFacilityType", sale("TransactionFacilityType")?.ToString())
                    cmd.Parameters.AddWithValue("@TransactionRequestAmount", CDbl(sale("TransactionRequestAmount")))
                    cmd.Parameters.AddWithValue("@TransactionResolutionMode", sale("TransactionResolutionMode")?.ToString())
                    cmd.Parameters.AddWithValue("@TransmitionDateTime", DateTime.Parse(sale("TransmitionDateTime")?.ToString()))
                    cmd.Parameters.AddWithValue("@ValueFacilityPayments", CDbl(sale("ValueFacilityPayments")))

                    ' Campos adicionales como NULL
                    Dim Tpdoc As Integer = 0
                    Dim NroFact As Integer = Cint(sale("AuthCode")?.ToString())
                    Select Case Tipo
                        Case "Sale"
                            cmd.Parameters.AddWithValue("@NroFact", DBNull.Value)
                            cmd.Parameters.AddWithValue("@Tpdoc", DBNull.Value)
                        Case "Void"
                            cmd.Parameters.AddWithValue("@NroFact",NroFact)
                            cmd.Parameters.AddWithValue("@Tpdoc", Tpdoc)
                        Case "Return"
                            cmd.Parameters.AddWithValue("@NroFact", NroFact)
                            cmd.Parameters.AddWithValue("@Tpdoc", Tpdoc)
                    End Select
                    
                    cmd.Parameters.AddWithValue("@FechaTurno", Gl_FechaTurno)
                    cmd.Parameters.AddWithValue("@Turno", GL_TURNO)
                    cmd.Parameters.AddWithValue("@Caja", Gl_Caja)
                    'NroTransaccion
                    cmd.Parameters.AddWithValue("@NroTransaccion", NroTransacciones)
                    cmd.Parameters.AddWithValue("@TransactionId", TransactionId)
                    cmd.Parameters.AddWithValue("@IdPOS", CInt(IdPOS))

                    cmd.ExecuteNonQuery()
                    GlbIdTransaccionTarjeta = BuscaBasicos("SaleResponseId", "Pagos_BCIPagos", " WHERE AnswerKey = '" & answerKey & "'")
                End Using
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "PagosTarjeta", "GuardarPagoBCI")
        End Try
        
    End Sub

    Private Function ResolverMetodoPagoMP() As Nullable(Of PaymentMethodType)
        Dim val As String = BuscaBasicos("variable", "configCaja", " WHERE parametro = 'MP_PAYMENT_METHOD' AND (caja = " & Gl_Caja & " OR caja IS NULL)")
        If String.IsNullOrWhiteSpace(val) Then
            val = BuscaBasicos("variable", "configCaja", " WHERE parametro = 'MP_PAYMENT_METHOD'")
        End If
        Select Case If(val, "").Trim().ToUpperInvariant()
            Case "QR"
                Return PaymentMethodType.Qr
            Case "DEBIT_CARD"
                Return PaymentMethodType.DebitCard
            Case "CREDIT_CARD"
                Return PaymentMethodType.CreditCard
            Case Else
                Return Nothing
        End Select
    End Function

    Private Async Function LimpiarOperacionesPendientesAsync(gateway As MercadoPagoGateway) As Task
        If gateway Is Nothing Then Return
        For intento As Integer = 1 To 5
            Dim pendingOp = gateway.GetPendingOperation()
            If pendingOp Is Nothing Then Exit For

            Dim refPend As String = pendingOp.ExternalReference
            If String.IsNullOrWhiteSpace(refPend) Then Exit For

            Try
                Await gateway.SyncOrderAsync(refPend, CancellationToken.None)
            Catch ex As Exception
                RegistrarLog(ex.Message, "PagosTarjeta", "LimpiarOperacionesPendientesAsync - Sync")
            End Try

            Dim afterSync = gateway.GetPendingOperation()
            If afterSync Is Nothing OrElse Not String.Equals(afterSync.ExternalReference, refPend, StringComparison.OrdinalIgnoreCase) Then
                Continue For
            End If

            If Not String.IsNullOrWhiteSpace(afterSync.OrderId) Then
                Try
                    Await gateway.CancelOrderAsync(refPend, CancellationToken.None)
                Catch ex As Exception
                    RegistrarLog(ex.Message, "PagosTarjeta", "LimpiarOperacionesPendientesAsync - Cancel")
                End Try
            End If

            Dim afterCancel = gateway.GetPendingOperation()
            If afterCancel Is Nothing OrElse Not String.Equals(afterCancel.ExternalReference, refPend, StringComparison.OrdinalIgnoreCase) Then
                Continue For
            End If

            Try
                Await gateway.AbandonLocalOperationAsync(refPend, "Recuperación automática en POS", True, CancellationToken.None)
            Catch ex As Exception
                RegistrarLog(ex.Message, "PagosTarjeta", "LimpiarOperacionesPendientesAsync - Abandon")
            End Try

            Dim afterAbandon = gateway.GetPendingOperation()
            If afterAbandon IsNot Nothing AndAlso String.Equals(afterAbandon.ExternalReference, refPend, StringComparison.OrdinalIgnoreCase) Then
                SqlOperationStore.MarcarAbandonadaLocal(refPend, "Abandonada localmente por recuperación automática POS")
            End If
        Next
    End Function

    Private Async Function ObtenerDetallePagoMPAsync(paymentId As String, token As String) As Task(Of (AuthCode As String, LastFour As String, CardBrand As String, PaymentType As String, SharesAmount As String, TipAmount As String, RawJson As String))
        Dim cleanId As String = If(paymentId, "").Trim()
        If String.IsNullOrWhiteSpace(cleanId) OrElse Not IsNumeric(cleanId) OrElse String.IsNullOrWhiteSpace(token) Then
            Return ("", "", "", "", "", "", "")
        End If
        Try
            ServicePointManager.SecurityProtocol = DirectCast(3072, SecurityProtocolType)
            Dim url As String = $"https://api.mercadopago.com/v1/payments/{cleanId}"
            Using req As New HttpRequestMessage(HttpMethod.Get, url)
                req.Headers.Authorization = New AuthenticationHeaderValue("Bearer", token.Trim())
                req.Headers.Accept.Add(New MediaTypeWithQualityHeaderValue("application/json"))
                Using res As HttpResponseMessage = Await _mpDetailHttp.SendAsync(req).ConfigureAwait(False)
                    If res.IsSuccessStatusCode Then
                        Dim body As String = Await res.Content.ReadAsStringAsync().ConfigureAwait(False)
                        Dim json As JObject = JObject.Parse(body)
                        Dim authCode As String = If(json("authorization_code")?.ToString(), "").Trim()
                        Dim lastFour As String = If(json("card")?("last_four_digits")?.ToString(), "").Trim()
                        Dim cardBrand As String = If(json("payment_method_id")?.ToString(), "").Trim()
                        Dim paymentType As String = If(json("payment_type_id")?.ToString(), "").Trim()
                        Dim sharesAmount As String = If(json("transaction_details")?("installment_amount")?.ToString(), "").Trim()
                        Dim tipAmount As String = If(json("tip_amount")?.ToString(), "").Trim()
                        Return (authCode, lastFour, cardBrand, paymentType, sharesAmount, tipAmount, body)
                    End If
                End Using
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "PagosTarjeta", "ObtenerDetallePagoMPAsync")
        End Try
        Return ("", "", "", "", "", "", "")
    End Function

    Public Async Function PagarMercadoPagoAsync(Monto As String, DeviceId As String) As Task(Of Boolean)
        Dim huboExcepcion As Boolean = False
        Try
            _canceladoPorUsuario = False
            _registroPasarelaGuardado = False
            If _btnDesbloquearMP IsNot Nothing Then _btnDesbloquearMP.Visible = False
            Dim accessToken As String = BuscaBasicos("variable", "configCaja", " where parametro = 'MP_ACCESS_TOKEN' and (caja = " & Gl_Caja & " or caja is null)")
            If String.IsNullOrWhiteSpace(accessToken) Then
                accessToken = BuscaBasicos("variable", "configCaja", " where parametro = 'MP_ACCESS_TOKEN'")
            End If
            Dim devId As String = DeviceId.Trim()
            If String.IsNullOrWhiteSpace(devId) Then
                devId = BuscaBasicos("variable", "configCaja", " where parametro = 'MP_DEVICE_ID' and (caja = " & Gl_Caja & " or caja is null)")
            End If

            If String.IsNullOrWhiteSpace(accessToken) OrElse String.IsNullOrWhiteSpace(devId) Then
                Dim syncInit = Await InterpagosPortalSync.SincronizarCredencialesAsync()
                If syncInit.Ok Then
                    If String.IsNullOrWhiteSpace(accessToken) Then accessToken = syncInit.AccessToken
                    If String.IsNullOrWhiteSpace(devId) Then devId = syncInit.TerminalId
                End If
            End If

            If String.IsNullOrWhiteSpace(accessToken) Then
                LblTitulo.ForeColor = Color.Red
                LblTitulo.Text = "Error: Access Token de Mercado Pago no configurado"
                MsgBox("No se encontró el Access Token de Mercado Pago. Configure Mercado Pago en Administración.", vbCritical, "Mercado Pago Point")
                Return False
            End If

            If String.IsNullOrWhiteSpace(devId) Then
                LblTitulo.ForeColor = Color.Red
                LblTitulo.Text = "Error: Device ID no configurado"
                MsgBox("No se encontró el terminal Point configurado para esta caja. Verifique en Configuración Mercado Pago.", vbCritical, "Mercado Pago Point")
                Return False
            End If

            LblDescripcion.Text = "Enviando cobro de $" & Monto & " al terminal " & devId
            LblTitulo.ForeColor = Color.FromArgb(100, 181, 246)
            LblTitulo.Text = "Conectando con terminal Mercado Pago Point..."
            IniciarSpinner()
            BtnConfirmar.Enabled = False
            BtnCerrar.Enabled = True
            Application.DoEvents()

            Dim externalRef As String = "VENTA-" & Gl_Caja & "-" & DateTime.Now.ToString("yyyyMMddHHmmssfff")
            Dim desc As String = "Venta Caja " & Gl_Caja
            Dim montoInt As Integer = Convert.ToInt32(Math.Round(Convert.ToDecimal(Monto), 0))

            _mpGateway = MercadoPagoGatewayFactory.CrearGateway(tokenOverride:=accessToken, terminalOverride:=devId)
            Await LimpiarOperacionesPendientesAsync(_mpGateway)

            Dim metodoPagoMP As Nullable(Of PaymentMethodType) = ResolverMetodoPagoMP()
            Dim req As New StartPaymentRequest(
                amount:=montoInt,
                externalReference:=externalRef,
                paymentMethod:=metodoPagoMP,
                terminalId:=devId,
                description:=desc
            )

            Dim resCrear = Await _mpGateway.StartPaymentAsync(req, CancellationToken.None)
            If Not resCrear.Ok AndAlso resCrear.Error IsNot Nothing AndAlso
               resCrear.Error.Message IsNot Nothing AndAlso
               (resCrear.Error.Message.IndexOf("401", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                resCrear.Error.Message.IndexOf("invalid_token", StringComparison.OrdinalIgnoreCase) >= 0 OrElse
                resCrear.Error.Message.IndexOf("unauthorized", StringComparison.OrdinalIgnoreCase) >= 0) Then

                Dim syncRetry = Await InterpagosPortalSync.SincronizarCredencialesAsync()
                If syncRetry.Ok AndAlso Not String.IsNullOrWhiteSpace(syncRetry.AccessToken) Then
                    accessToken = syncRetry.AccessToken
                    Dim newDevId As String = If(Not String.IsNullOrWhiteSpace(syncRetry.TerminalId), syncRetry.TerminalId, devId)
                    _mpGateway = MercadoPagoGatewayFactory.CrearGateway(tokenOverride:=accessToken, terminalOverride:=newDevId)
                    Await LimpiarOperacionesPendientesAsync(_mpGateway)
                    externalRef = "VENTA-" & Gl_Caja & "-" & DateTime.Now.ToString("yyyyMMddHHmmssfff")
                    req = New StartPaymentRequest(
                        amount:=montoInt,
                        externalReference:=externalRef,
                        paymentMethod:=metodoPagoMP,
                        terminalId:=newDevId,
                        description:=desc
                    )
                    resCrear = Await _mpGateway.StartPaymentAsync(req, CancellationToken.None)
                End If
            End If

            If Not resCrear.Ok OrElse resCrear.Record Is Nothing OrElse String.IsNullOrEmpty(resCrear.Record.OrderId) Then
                Dim errTexto As String = If(resCrear.Error IsNot Nothing, resCrear.Error.Message, "No se pudo crear la orden.")
                Dim jsonErr As String = ConstruirJsonPasarela(resCrear.Record, Nothing, "", New With {.error = errTexto, .externalReference = externalRef})
                GuardarPagoPasarela(
                    success:=False,
                    responseCode:="99",
                    responseMsg:=errTexto,
                    terminalId:=devId,
                    ticket:=externalRef,
                    authCode:="",
                    amount:=montoInt.ToString(),
                    sharesNumber:="0",
                    sharesAmount:="0",
                    lastFour:="",
                    operationNumber:="",
                    cardType:="",
                    cardBrand:="",
                    tipAmount:="0",
                    fechaEvento:=DateTime.Now,
                    rawJson:=jsonErr
                )
                Await LimpiarOperacionesPendientesAsync(_mpGateway)
                LblTitulo.ForeColor = Color.Red
                LblTitulo.Text = "Error: " & errTexto
                If File.Exists(path & "\iconos\Alertas_Error.png") Then
                    DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Error.png")
                End If
                BtnConfirmar.Enabled = True
                MostrarBotonDesbloquearMP()
                Return False
            End If

            _currentExternalRef = externalRef
            _currentOrderId = resCrear.Record.OrderId

            If _mpGateway.Config.EnableSandboxSimulation Then
                MostrarBotonSimularSandbox()
            End If

            LblTitulo.Text = "Esperando que el cliente pase su tarjeta en el terminal..."

            ' Bucle de consulta (Polling) cada 2 segundos, hasta 50 intentos (~100 segundos) sin bloquear el hilo UI
            Dim intentosMaximos As Integer = 50
            Dim intento As Integer = 0
            Dim cobroTerminado As Boolean = False

            Do While intento < intentosMaximos AndAlso Not cobroTerminado AndAlso Not _canceladoPorUsuario
                Await Task.Delay(2000)
                If _canceladoPorUsuario Then Exit Do

                Dim resSync = Await _mpGateway.SyncOrderAsync(_currentExternalRef, CancellationToken.None)
                If resSync.Ok AndAlso resSync.Interpretation IsNot Nothing Then
                    Dim interp = resSync.Interpretation
                    Select Case interp.NormalizedStatus
                        Case AdapterStatus.IN_PROGRESS
                            LblTitulo.Text = If(String.IsNullOrEmpty(interp.HumanMessage), "Procesando en terminal Point... Deslice o inserte tarjeta", interp.HumanMessage)
                            Application.DoEvents()

                        Case AdapterStatus.ACTION_REQUIRED
                            LblTitulo.Text = "Confirme la operación en el terminal Point..."
                            Application.DoEvents()

                        Case AdapterStatus.CANCELED
                            Dim msgCanc As String = If(String.IsNullOrEmpty(interp.HumanMessage), "Cancelado en terminal", interp.HumanMessage)
                            Dim ordIdC As String = If(resSync.Record IsNot Nothing AndAlso Not String.IsNullOrEmpty(resSync.Record.OrderId), resSync.Record.OrderId, _currentOrderId)
                            Dim payIdC As String = If(resSync.Record IsNot Nothing, If(resSync.Record.PaymentId, ""), "")
                            GuardarPagoPasarela(
                                success:=False,
                                responseCode:="2",
                                responseMsg:=msgCanc,
                                terminalId:=devId,
                                ticket:=ordIdC,
                                authCode:="",
                                amount:=montoInt.ToString(),
                                sharesNumber:="0",
                                sharesAmount:="0",
                                lastFour:="",
                                operationNumber:=payIdC,
                                cardType:="",
                                cardBrand:="",
                                tipAmount:="0",
                                fechaEvento:=DateTime.Now,
                                rawJson:=ConstruirJsonPasarela(resSync.Record, interp, "")
                            )
                            LblTitulo.ForeColor = Color.Red
                            LblTitulo.Text = If(String.IsNullOrEmpty(interp.HumanMessage), "Operación cancelada en el terminal", interp.HumanMessage)
                            If File.Exists(path & "\iconos\Alertas_Error.png") Then
                                DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Error.png")
                            End If
                            BtnConfirmar.Enabled = True
                            Return False

                        Case AdapterStatus.EXPIRED
                            Dim ordIdE As String = If(resSync.Record IsNot Nothing AndAlso Not String.IsNullOrEmpty(resSync.Record.OrderId), resSync.Record.OrderId, _currentOrderId)
                            GuardarPagoPasarela(
                                success:=False,
                                responseCode:="3",
                                responseMsg:="Expirado en terminal",
                                terminalId:=devId,
                                ticket:=ordIdE,
                                authCode:="",
                                amount:=montoInt.ToString(),
                                sharesNumber:="0",
                                sharesAmount:="0",
                                lastFour:="",
                                operationNumber:="",
                                cardType:="",
                                cardBrand:="",
                                tipAmount:="0",
                                fechaEvento:=DateTime.Now,
                                rawJson:=ConstruirJsonPasarela(resSync.Record, interp, "")
                            )
                            LblTitulo.ForeColor = Color.Red
                            LblTitulo.Text = "Tiempo de espera agotado en el terminal"
                            If File.Exists(path & "\iconos\Alertas_Error.png") Then
                                DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Error.png")
                            End If
                            BtnConfirmar.Enabled = True
                            Return False

                        Case AdapterStatus.FAILED
                            Dim msgFail As String = If(String.IsNullOrEmpty(interp.HumanMessage), If(interp.RemoteStatusDetail, "Rechazado"), interp.HumanMessage)
                            Dim ordIdF As String = If(resSync.Record IsNot Nothing AndAlso Not String.IsNullOrEmpty(resSync.Record.OrderId), resSync.Record.OrderId, _currentOrderId)
                            Dim psF = interp.PaymentSummary
                            Dim payIdF As String = If(psF IsNot Nothing AndAlso Not String.IsNullOrEmpty(psF.ReferenceId), psF.ReferenceId, If(resSync.Record IsNot Nothing, If(resSync.Record.PaymentId, ""), ""))
                            GuardarPagoPasarela(
                                success:=False,
                                responseCode:="1",
                                responseMsg:=msgFail,
                                terminalId:=devId,
                                ticket:=ordIdF,
                                authCode:="",
                                amount:=montoInt.ToString(),
                                sharesNumber:=If(psF IsNot Nothing AndAlso psF.Installments.HasValue, psF.Installments.Value.ToString(), "0"),
                                sharesAmount:="0",
                                lastFour:=If(psF IsNot Nothing AndAlso psF.CardLastDigits IsNot Nothing, psF.CardLastDigits, ""),
                                operationNumber:=payIdF,
                                cardType:=If(psF IsNot Nothing AndAlso psF.PaymentMethodType IsNot Nothing, psF.PaymentMethodType, ""),
                                cardBrand:=If(psF IsNot Nothing AndAlso psF.PaymentMethodId IsNot Nothing, psF.PaymentMethodId, ""),
                                tipAmount:="0",
                                fechaEvento:=DateTime.Now,
                                rawJson:=ConstruirJsonPasarela(resSync.Record, interp, "")
                            )
                            LblTitulo.ForeColor = Color.Red
                            LblTitulo.Text = "Pago rechazado: " & If(interp.HumanMessage, interp.RemoteStatusDetail)
                            If File.Exists(path & "\iconos\Alertas_Error.png") Then
                                DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Error.png")
                            End If
                            BtnConfirmar.Enabled = True
                            Return False

                        Case AdapterStatus.PROCESSED
                            cobroTerminado = True
                            If interp.IsApproved Then
                                Dim ps = interp.PaymentSummary
                                Dim orderId As String = If(resSync.Record IsNot Nothing, resSync.Record.OrderId, _currentExternalRef)
                                Dim paymentId As String = If(ps IsNot Nothing AndAlso Not String.IsNullOrEmpty(ps.ReferenceId), ps.ReferenceId, If(resSync.Record IsNot Nothing, resSync.Record.PaymentId, ""))
                                Dim cardBrand As String = If(ps IsNot Nothing AndAlso ps.PaymentMethodId IsNot Nothing, ps.PaymentMethodId, "")
                                Dim paymentType As String = If(ps IsNot Nothing AndAlso ps.PaymentMethodType IsNot Nothing, ps.PaymentMethodType, "")
                                Dim lastFour As String = If(ps IsNot Nothing AndAlso ps.CardLastDigits IsNot Nothing, ps.CardLastDigits, "")
                                Dim installments As Integer = If(ps IsNot Nothing AndAlso ps.Installments.HasValue, ps.Installments.Value, 1)

                                Dim detPago = Await ObtenerDetallePagoMPAsync(paymentId, accessToken)
                                Dim authCode As String = detPago.AuthCode
                                If String.IsNullOrWhiteSpace(lastFour) Then lastFour = detPago.LastFour
                                If String.IsNullOrWhiteSpace(cardBrand) Then cardBrand = detPago.CardBrand
                                If String.IsNullOrWhiteSpace(paymentType) Then paymentType = detPago.PaymentType
                                Dim sharesAmt As String = If(Not String.IsNullOrWhiteSpace(detPago.SharesAmount), detPago.SharesAmount, If(installments > 1, Math.Round(montoInt / Math.Max(1, installments), 0).ToString(), "0"))
                                Dim tipAmt As String = If(Not String.IsNullOrWhiteSpace(detPago.TipAmount), detPago.TipAmount, If(resSync.Record IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(resSync.Record.TipAmount), resSync.Record.TipAmount, "0"))
                                Dim fullJson As String = ConstruirJsonPasarela(resSync.Record, interp, detPago.RawJson)

                                GuardarPagoPasarela(
                                    success:=True,
                                    responseCode:="0",
                                    responseMsg:="Aprobado",
                                    terminalId:=devId,
                                    ticket:=orderId,
                                    authCode:=authCode,
                                    amount:=montoInt.ToString(),
                                    sharesNumber:=If(installments > 1, installments.ToString(), "0"),
                                    sharesAmount:=sharesAmt,
                                    lastFour:=lastFour,
                                    operationNumber:=If(Not String.IsNullOrWhiteSpace(paymentId), paymentId, orderId),
                                    cardType:=paymentType,
                                    cardBrand:=cardBrand,
                                    tipAmount:=tipAmt,
                                    fechaEvento:=DateTime.Now,
                                    rawJson:=fullJson
                                )

                                LblTitulo.ForeColor = Color.Green
                                LblTitulo.Text = "¡Pago Aprobado!"
                                If File.Exists(path & "\iconos\Alertas_Success.png") Then
                                    DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Success.png")
                                End If
                                Await Task.Delay(1200)
                                Return True
                            Else
                                Dim msgNoAprob As String = If(String.IsNullOrEmpty(interp.HumanMessage), If(interp.RemoteStatusDetail, "No aprobado"), interp.HumanMessage)
                                Dim ordIdNA As String = If(resSync.Record IsNot Nothing AndAlso Not String.IsNullOrEmpty(resSync.Record.OrderId), resSync.Record.OrderId, _currentOrderId)
                                Dim psNA = interp.PaymentSummary
                                Dim payIdNA As String = If(psNA IsNot Nothing AndAlso Not String.IsNullOrEmpty(psNA.ReferenceId), psNA.ReferenceId, If(resSync.Record IsNot Nothing, If(resSync.Record.PaymentId, ""), ""))
                                GuardarPagoPasarela(
                                    success:=False,
                                    responseCode:="1",
                                    responseMsg:=msgNoAprob,
                                    terminalId:=devId,
                                    ticket:=ordIdNA,
                                    authCode:="",
                                    amount:=montoInt.ToString(),
                                    sharesNumber:=If(psNA IsNot Nothing AndAlso psNA.Installments.HasValue, psNA.Installments.Value.ToString(), "0"),
                                    sharesAmount:="0",
                                    lastFour:=If(psNA IsNot Nothing AndAlso psNA.CardLastDigits IsNot Nothing, psNA.CardLastDigits, ""),
                                    operationNumber:=payIdNA,
                                    cardType:=If(psNA IsNot Nothing AndAlso psNA.PaymentMethodType IsNot Nothing, psNA.PaymentMethodType, ""),
                                    cardBrand:=If(psNA IsNot Nothing AndAlso psNA.PaymentMethodId IsNot Nothing, psNA.PaymentMethodId, ""),
                                    tipAmount:="0",
                                    fechaEvento:=DateTime.Now,
                                    rawJson:=ConstruirJsonPasarela(resSync.Record, interp, "")
                                )
                                LblTitulo.ForeColor = Color.Red
                                LblTitulo.Text = "Pago no aprobado: " & If(interp.HumanMessage, interp.RemoteStatusDetail)
                                If File.Exists(path & "\iconos\Alertas_Error.png") Then
                                    DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Error.png")
                                End If
                                BtnConfirmar.Enabled = True
                                Return False
                            End If
                    End Select
                End If
                intento += 1
            Loop

            If _canceladoPorUsuario Then
                LblTitulo.ForeColor = Color.Red
                LblTitulo.Text = "Operación cancelada"
                Return False
            End If

            LblTitulo.ForeColor = Color.Red
            LblTitulo.Text = "Tiempo de espera superado sin respuesta del terminal"
            If _mpGateway IsNot Nothing AndAlso Not String.IsNullOrEmpty(_currentExternalRef) Then
                Dim lastRec As OperationRecord = Nothing
                Try
                    Dim sr = Await _mpGateway.SyncOrderAsync(_currentExternalRef, CancellationToken.None)
                    lastRec = sr.Record
                Catch
                End Try
                GuardarPagoPasarela(
                    success:=False,
                    responseCode:="3",
                    responseMsg:="Timeout sin respuesta",
                    terminalId:=devId,
                    ticket:=If(Not String.IsNullOrEmpty(_currentOrderId), _currentOrderId, _currentExternalRef),
                    authCode:="",
                    amount:=montoInt.ToString(),
                    sharesNumber:="0",
                    sharesAmount:="0",
                    lastFour:="",
                    operationNumber:="",
                    cardType:="",
                    cardBrand:="",
                    tipAmount:="0",
                    fechaEvento:=DateTime.Now,
                    rawJson:=ConstruirJsonPasarela(lastRec, Nothing, "", New With {.timeout = True, .externalReference = _currentExternalRef})
                )
                Try
                    Await _mpGateway.CancelOrderAsync(_currentExternalRef, CancellationToken.None)
                Catch
                End Try
                Await LimpiarOperacionesPendientesAsync(_mpGateway)
            End If
            If File.Exists(path & "\iconos\Alertas_Error.png") Then
                DetenerSpinner()
                        ImgStatus.Image = Image.FromFile(path & "\iconos\Alertas_Error.png")
            End If
            BtnConfirmar.Enabled = True
            MostrarBotonDesbloquearMP()
            Return False
        Catch ex As Exception
            huboExcepcion = True
            RegistrarLog(ex.Message, "PagosTarjeta", "PagarMercadoPago")
            DetenerSpinner()
            LblTitulo.ForeColor = Color.Red
            LblTitulo.Text = "Error: " & ex.Message
            BtnConfirmar.Enabled = True
            MostrarBotonDesbloquearMP()
        End Try
        If huboExcepcion AndAlso _mpGateway IsNot Nothing Then
            Await LimpiarOperacionesPendientesAsync(_mpGateway)
        End If
        Return False
    End Function

    Private Shared Function Trunc50(val As String) As String
        Dim s As String = If(val, "").Trim()
        If s.Length > 50 Then Return s.Substring(0, 50)
        Return s
    End Function

    Private Shared Function MapearTipoTarjetaMP(paymentType As String) As String
        Dim t As String = If(paymentType, "").Trim().ToLowerInvariant()
        Select Case t
            Case "debit_card" : Return "DB"
            Case "credit_card" : Return "CR"
            Case "account_money", "qr" : Return "QR"
            Case Else : Return Trunc50(paymentType)
        End Select
    End Function

    Private Shared Function ConstruirJsonPasarela(orderRecord As Object, interp As Object, rawPaymentJson As String, Optional extraInfo As Object = Nothing) As String
        Try
            Dim root As New JObject()
            If orderRecord IsNot Nothing Then root("order") = JToken.FromObject(orderRecord)
            If interp IsNot Nothing Then root("interpretation") = JToken.FromObject(interp)
            If Not String.IsNullOrWhiteSpace(rawPaymentJson) Then
                Try
                    root("payment") = JToken.Parse(rawPaymentJson)
                Catch
                    root("paymentRaw") = rawPaymentJson
                End Try
            End If
            If extraInfo IsNot Nothing Then root("extra") = JToken.FromObject(extraInfo)
            Return root.ToString(Formatting.None)
        Catch ex As Exception
            Return "{""error"":""" & ex.Message.Replace("""", "'") & """}"
        End Try
    End Function

    Public Sub GuardarPagoPasarela(success As Boolean, responseCode As String, responseMsg As String, terminalId As String, ticket As String, authCode As String, amount As String, sharesNumber As String, sharesAmount As String, lastFour As String, operationNumber As String, cardType As String, cardBrand As String, tipAmount As String, fechaEvento As DateTime, rawJson As String)
        Try
            AsegurarTablaPagosPasarela()
            _registroPasarelaGuardado = True

            Dim rutEmisor As String = BuscaBasicos("Rut", "ParamBasicos", "")
            Dim dvEmisor As String = BuscaBasicos("Dv", "ParamBasicos", "")
            Dim commerceCode As String = If(Not String.IsNullOrWhiteSpace(rutEmisor) AndAlso Not String.IsNullOrWhiteSpace(dvEmisor), $"{rutEmisor.Trim()}-{dvEmisor.Trim()}", rutEmisor)
            Dim fechaStr As String = fechaEvento.ToString("yyyy-MM-dd HH:mm:ss")
            Dim empId As String = If(IsNumeric(Caja.LblVendedor.Text), Caja.LblVendedor.Text.Trim(), "0")
            Dim nroTrans As Integer = 0
            Integer.TryParse(If(operationNumber, "").Trim(), nroTrans)

            Dim fechaTurnoObj As Object = DBNull.Value
            Dim dtFT As DateTime
            If DateTime.TryParse(Gl_FechaTurno, dtFT) Then
                fechaTurnoObj = dtFT.ToString("yyyy-MM-dd")
            End If

            Dim turnoInt As Integer = CInt(If(IsNumeric(GL_TURNO), GL_TURNO, 1))
            Dim cajaInt As Integer = CInt(If(IsNumeric(Gl_Caja), Gl_Caja, 1))

            Using conn As New OdbcConnection(myStringConnection)
                conn.Open()
                Dim sql As String =
                    "INSERT INTO Pagos_Pasarela (" &
                    "CodFunction, Responsecode, Responsemessage, Success, CommerceCode, TerminalId, Ticket, AuthorizationCode, " &
                    "Amount, SharesNumber, SharesAmount, Last4Digits, OperationNumber, CardType, AccountingDate, AccountNumber, " &
                    "CardBrand, RealDate, EmployeeId, Tip, NroFact, Tpdoc, NroTransaccion, FechaTurno, Turno, Caja, Origen, JSON" &
                    ") VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"

                Using cmd As New OdbcCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@CodFunction", "210")
                    cmd.Parameters.AddWithValue("@Responsecode", Trunc50(responseCode))
                    cmd.Parameters.AddWithValue("@Responsemessage", Trunc50(responseMsg))
                    cmd.Parameters.AddWithValue("@Success", If(success, "True", "False"))
                    cmd.Parameters.AddWithValue("@CommerceCode", Trunc50(commerceCode))
                    cmd.Parameters.AddWithValue("@TerminalId", Trunc50(terminalId))
                    cmd.Parameters.AddWithValue("@Ticket", Trunc50(ticket))
                    cmd.Parameters.AddWithValue("@AuthorizationCode", Trunc50(authCode))
                    cmd.Parameters.AddWithValue("@Amount", Trunc50(amount))
                    cmd.Parameters.AddWithValue("@SharesNumber", Trunc50(sharesNumber))
                    cmd.Parameters.AddWithValue("@SharesAmount", Trunc50(sharesAmount))
                    cmd.Parameters.AddWithValue("@Last4Digits", Trunc50(lastFour))
                    cmd.Parameters.AddWithValue("@OperationNumber", Trunc50(operationNumber))
                    cmd.Parameters.AddWithValue("@CardType", MapearTipoTarjetaMP(cardType))
                    cmd.Parameters.AddWithValue("@AccountingDate", fechaStr)
                    cmd.Parameters.AddWithValue("@AccountNumber", "")
                    cmd.Parameters.AddWithValue("@CardBrand", Trunc50(cardBrand))
                    cmd.Parameters.AddWithValue("@RealDate", fechaStr)
                    cmd.Parameters.AddWithValue("@EmployeeId", Trunc50(empId))
                    cmd.Parameters.AddWithValue("@Tip", Trunc50(tipAmount))
                    cmd.Parameters.AddWithValue("@NroFact", DBNull.Value)
                    cmd.Parameters.AddWithValue("@Tpdoc", DBNull.Value)
                    cmd.Parameters.AddWithValue("@NroTransaccion", nroTrans)
                    cmd.Parameters.AddWithValue("@FechaTurno", fechaTurnoObj)
                    cmd.Parameters.AddWithValue("@Turno", turnoInt)
                    cmd.Parameters.AddWithValue("@Caja", cajaInt)
                    cmd.Parameters.AddWithValue("@Origen", "MERCADOPAGO")
                    cmd.Parameters.AddWithValue("@JSON", If(String.IsNullOrEmpty(rawJson), "{}", rawJson))
                    cmd.ExecuteNonQuery()
                End Using

                If success Then
                    Using idCmd As New OdbcCommand("SELECT CAST(@@IDENTITY AS INT)", conn)
                        Dim objId = idCmd.ExecuteScalar()
                        If objId IsNot Nothing AndAlso objId IsNot DBNull.Value Then
                            GlbIdTransaccionTarjeta = Convert.ToInt32(objId).ToString()
                        End If
                    End Using
                End If
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "PagosTarjeta", "GuardarPagoPasarela")
        End Try
    End Sub

    Private Sub MostrarBotonSimularSandbox()
        Try
            If _btnSimularSandbox Is Nothing Then
                _btnSimularSandbox = New Button() With {
                    .Text = "Simular Aprobado (Sandbox)",
                    .BackColor = Color.SeaGreen,
                    .ForeColor = Color.White,
                    .FlatStyle = FlatStyle.Flat,
                    .Font = New Font("Arial", 9, FontStyle.Bold),
                    .Size = New Size(190, 32),
                    .Location = New Point(Math.Max(10, BtnCerrar.Left), Math.Max(10, BtnCerrar.Top - 40))
                }
                Me.Controls.Add(_btnSimularSandbox)
                _btnSimularSandbox.BringToFront()
            End If
            _btnSimularSandbox.Visible = True
            _btnSimularSandbox.Enabled = True
        Catch ex As Exception
        End Try
    End Sub

    Private Async Sub _btnSimularSandbox_Click(sender As Object, e As EventArgs) Handles _btnSimularSandbox.Click
        If _mpGateway Is Nothing OrElse String.IsNullOrEmpty(_currentOrderId) Then Exit Sub
        _btnSimularSandbox.Enabled = False
        LblTitulo.Text = "Simulando pago aprobado en Sandbox..."
        Dim simReq As New SimulateSandboxEventRequest(
            orderId:=_currentOrderId,
            status:=SandboxSimulationStatus.PROCESSED,
            statusDetail:="accredited",
            paymentMethodId:="visa",
            paymentMethodType:=PaymentMethodType.CreditCard,
            installments:=1
        )
        Dim simRes = Await _mpGateway.SimulateSandboxEventAsync(simReq, CancellationToken.None)
        If Not simRes.Ok AndAlso simRes.Error IsNot Nothing Then
            LblTitulo.Text = "Error simulación: " & simRes.Error.Message
            _btnSimularSandbox.Enabled = True
        End If
    End Sub

    Private Sub MostrarBotonDesbloquearMP()
        Try
            If _btnDesbloquearMP Is Nothing Then
                _btnDesbloquearMP = New Button() With {
                    .Text = "Desbloquear Terminal",
                    .BackColor = Color.DarkOrange,
                    .ForeColor = Color.White,
                    .FlatStyle = FlatStyle.Flat,
                    .Font = New Font("Arial", 9, FontStyle.Bold),
                    .Size = New Size(193, 37),
                    .Location = New Point(410, 497)
                }
                Me.Controls.Add(_btnDesbloquearMP)
                _btnDesbloquearMP.BringToFront()
            End If
            _btnDesbloquearMP.Visible = True
            _btnDesbloquearMP.Enabled = True
        Catch
        End Try
    End Sub

    Private Async Sub _btnDesbloquearMP_Click(sender As Object, e As EventArgs) Handles _btnDesbloquearMP.Click
        If _btnDesbloquearMP IsNot Nothing Then _btnDesbloquearMP.Enabled = False
        LblTitulo.ForeColor = Color.FromArgb(100, 181, 246)
        LblTitulo.Text = "Limpiando operaciones pendientes..."
        Try
            If _mpGateway Is Nothing Then
                _mpGateway = MercadoPagoGatewayFactory.CrearGateway()
            End If
            Await LimpiarOperacionesPendientesAsync(_mpGateway)
            If _mpGateway.GetPendingOperation() IsNot Nothing Then
                SqlOperationStore.LimpiarTodasPendientesLocal("Desbloqueo manual desde caja")
            End If
            LblTitulo.ForeColor = Color.Green
            LblTitulo.Text = "Terminal desbloqueado. Puede reintentar el cobro."
            BtnConfirmar.Enabled = True
        Catch ex As Exception
            SqlOperationStore.LimpiarTodasPendientesLocal("Desbloqueo manual tras excepción: " & ex.Message)
            LblTitulo.ForeColor = Color.DarkOrange
            LblTitulo.Text = "Bloqueo local limpiado. Puede reintentar el cobro."
            BtnConfirmar.Enabled = True
        End Try
    End Sub

    Private Async Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        _canceladoPorUsuario = True
        If TipoPago = 3 Then
            Try
                LblTitulo.Text = "Cancelando cobro en terminal..."
                If _mpGateway IsNot Nothing AndAlso Not String.IsNullOrEmpty(_currentExternalRef) Then
                    Dim cancelRes = Await _mpGateway.CancelOrderAsync(_currentExternalRef, CancellationToken.None)
                    If Not _registroPasarelaGuardado Then
                        GuardarPagoPasarela(
                            success:=False,
                            responseCode:="2",
                            responseMsg:="Cancelado por cajero",
                            terminalId:=LblPOS.Text,
                            ticket:=If(Not String.IsNullOrEmpty(_currentOrderId), _currentOrderId, _currentExternalRef),
                            authCode:="",
                            amount:=Monto,
                            sharesNumber:="0",
                            sharesAmount:="0",
                            lastFour:="",
                            operationNumber:="",
                            cardType:="",
                            cardBrand:="",
                            tipAmount:="0",
                            fechaEvento:=DateTime.Now,
                            rawJson:=ConstruirJsonPasarela(cancelRes.Record, Nothing, "", New With {.canceledByCashier = True, .externalReference = _currentExternalRef})
                        )
                    End If
                End If
            Catch ex As Exception
                RegistrarLog(ex.Message, "PagosTarjeta", "BtnCerrar_Click - Cancelar MP")
            End Try
            If _mpGateway IsNot Nothing Then
                Try
                    Await LimpiarOperacionesPendientesAsync(_mpGateway)
                Catch
                End Try
            End If
        End If
        DialogResult = DialogResult.Cancel
    End Sub
End Class