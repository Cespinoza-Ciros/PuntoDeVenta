Imports System.Data.Odbc
Imports System.IO
Imports System.Net
Imports System.Security.Cryptography
Imports DocumentoDTE.SiiDte
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq
Imports Newtonsoft.Json.Schema
Imports System.Text
Imports System.Security.Policy
Imports ZXing.OneD

Public Class frmdevapi

    Private rutaToken = "https://gtienda.ciros-dte2.cl/api/login"
    Private rutaFacturas = "https://gtienda.ciros-dte2.cl/api/facturas"
    Private rutaBoleta = "https://gtienda.ciros-dte2.cl/api/boletas"
    Public GlbToken As String = ""

    Private Sub frmdevapi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToParent()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Close()
    End Sub

    Public Function WRequest(URL As String, method As String, POSTdata As String, Autoriza As String) As String
        Try
            Dim responseData As String = ""
            Dim cookieJar As New Net.CookieContainer()
            Dim hwrequest As Net.HttpWebRequest = Net.WebRequest.Create(URL)
            Dim hwresponse As Net.HttpWebResponse = Nothing ' Initialize to Nothing
            ServicePointManager.SecurityProtocol = DirectCast(3072, SecurityProtocolType)
            Select Case method
                Case "POST"
                    hwrequest.CookieContainer = cookieJar
                    hwrequest.Accept = "*/*"
                    hwrequest.AllowAutoRedirect = True
                    hwrequest.UserAgent = "http_requester/0.1"
                    hwrequest.Timeout = 60000
                    hwrequest.Method = method

                    hwrequest.ContentType = "application/json; charset=utf-8"
                    If GlbToken <> "" Then
                        hwrequest.Headers.Add("Authorization", "Bearer " & GlbToken)
                    End If
                    Dim encoding As New Text.ASCIIEncoding() 'Use UTF8Encoding for XML requests
                    Dim postByteArray() As Byte = encoding.GetBytes(POSTdata)
                    hwrequest.ContentLength = postByteArray.Length
                    Dim postStream As IO.Stream = hwrequest.GetRequestStream()
                    postStream.Write(postByteArray, 0, postByteArray.Length)
                    postStream.Close()
                    Dim statusNumber
                    Dim MensajeError = ""
                    Try
                        hwresponse = CType(hwrequest.GetResponse(), HttpWebResponse)
                        ' This will have statii from 200 to 30x
                        statusNumber = CInt(hwresponse.StatusCode)
                    Catch we As WebException
                        ' Statii 400 to 50x will be here
                        statusNumber = CInt(CType(we.Response, HttpWebResponse).StatusCode)
                        MensajeError = New StreamReader(we.Response.GetResponseStream()).ReadToEnd()
                    End Try

                    If statusNumber = Net.HttpStatusCode.Created Or statusNumber = Net.HttpStatusCode.OK Then
                        Dim responseStream As IO.StreamReader =
                          New IO.StreamReader(hwresponse.GetResponseStream())
                        responseData = responseStream.ReadToEnd()
                    ElseIf statusNumber = Net.HttpStatusCode.Unauthorized Then
                        'Revisar Si no esta autorizado
                        Return MensajeError
                    End If
                    hwresponse.Close()
                    Return responseData
            End Select
            Return "Fallo"
        Catch ex As Exception
            Return "Fallo"
        End Try
    End Function

    Private Sub BtnEnvioAPI_Click(sender As Object, e As EventArgs) Handles BtnEnvioAPI.Click
        If (GlbToken = "") Then
            LoginApi()
        End If
        'EnvioApiFacturas()
        EnvioApiBoletas()
    End Sub

    Private Sub EnvioApiFacturas()
        Try
            Dim listaFacturas = GetListFacturas()
            Dim data As New mFactura.Root
            For Each row In listaFacturas
                Dim factura As New mFactura.FacturaMain()
                Dim dte As New mFactura.FacturaDte()
                Dim NroFact = row(0)
                Dim tpdoc = row(1)
                dte.Encabezado = GetDteEncabezado(NroFact, tpdoc)
                dte.Cliente = GetDteCliente(GetRutCliente(NroFact, tpdoc))
                dte.Facturadas.Add(GetDteFacturadas(NroFact, tpdoc))
                dte.Solicitante = GetDteSolicitante(NroFact, tpdoc)
                dte.Detalle.Add(GetDteDetalle(NroFact, tpdoc))
                factura.Rut = GetRut()
                factura.Dte = dte
                data.facturas.Add(factura)
            Next

            Dim output As String = JsonConvert.SerializeObject(data)
            Dim rsp = WRequest(rutaFacturas, "POST", output, "")
            txtRequest.Text = ""
            txtRequest.Text = output
            TxtResponse.Text = ""
            TxtResponse.Text = rsp
            Dim Rjson As JObject = JObject.Parse(rsp)
            Dim excepciones = Rjson.SelectToken("data.excepciones")
            Dim exitosos = Rjson.SelectToken("data.exitosos")
            Dim fecha = Rjson.SelectToken("data.fecha")
            SetLog(exitosos, exitosos.Count(), 1, fecha)
            SetLog(excepciones, excepciones.Count(), 0, fecha)
        Catch ex As Exception
            TxtResponse.Text = ex.Message
        End Try
    End Sub

    Private Sub SetLog(data, countTotal, enviado, fecha)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sqlInsert = "INSERT INTO LogRequestsGTienda(NroDoc, TpDoc, response, fecha, enviado) VALUES "
            Dim sqlValues = ""
            Dim count = 0
            Dim msgerror = ""

            For Each row In data

                If ExisteFacturaEnLog(row("NroFact"), row("TpDoc")) = True Then
                    If row("SQLCodeError") = 1062 Then
                        ActualizaFacturaEnLog(row("NroFact"), row("TpDoc"), 1)
                    Else
                        ActualizaFacturaEnLog(row("NroFact"), row("TpDoc"), enviado)
                    End If
                    Continue For
                End If

                If enviado = 0 Then
                    msgerror = row("SQLMsgError")
                Else
                    msgerror = ""
                End If

                sqlValues += "(" & row("NroFact") & ", " & row("TpDoc") & ", '" & msgerror & "', CONVERT(datetime, N'" & fecha & "', 121), " & enviado & ")"
                count = count + 1
                If count < countTotal Then
                    sqlValues += ","
                End If
            Next
            If count > 0 Then
                mycon.Open()
                Dim sql = sqlInsert + sqlValues
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
            End If
        End Using
    End Sub

    Private Function GetDteEncabezado(nroFactura As Integer, tpdoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM  EncFactura WHERE NroFact={nroFactura} AND TpDoc={tpdoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim obj As New mFactura.DteEncabezado

            While reader.Read
                Dim myByte As Byte() = System.Text.Encoding.UTF8.GetBytes(reader("ted"))
                Dim tedB64 As String = Convert.ToBase64String(myByte)
                obj.NroFact = IIf(IsDBNull(reader("NroFact")), "", reader("NroFact"))
                obj.RutCli = IIf(IsDBNull(reader("RutCli")), "", reader("RutCli"))
                obj.Ocompra = IIf(IsDBNull(reader("Ocompra")), "", reader("Ocompra"))
                obj.GDesp = IIf(IsDBNull(reader("GDesp")), "", reader("GDesp"))
                obj.CPago = IIf(IsDBNull(reader("CPago")), "", reader("CPago"))
                obj.FechaEmi = IIf(IsDBNull(reader("FechaEmi")), "", Format(reader("FechaEmi"), "yyyy-MM-dd"))
                obj.FechaVen = IIf(IsDBNull(reader("FechaVen")), "", Format(reader("FechaVen"), "yyyy-MM-dd"))
                obj.CodCajero = IIf(IsDBNull(reader("CodCajero")), "", reader("CodCajero"))
                obj.Base = IIf(IsDBNull(reader("Base")), "", reader("Base"))
                obj.Descto = IIf(IsDBNull(reader("Descto")), "", reader("Descto"))
                obj.Flete = IIf(IsDBNull(reader("Flete")), "", reader("Flete"))
                obj.Recargo = IIf(IsDBNull(reader("Recargo")), "", reader("Recargo"))
                obj.Neto = IIf(IsDBNull(reader("Neto")), "", reader("Neto"))
                obj.Total = IIf(IsDBNull(reader("Total")), "", reader("Total"))
                obj.Observ = IIf(IsDBNull(reader("Observ")), "", reader("Observ"))
                obj.MEscrito = IIf(IsDBNull(reader("MEscrito")), "", reader("MEscrito"))
                obj.Nula = IIf(IsDBNull(reader("Nula")), "", reader("Nula"))
                obj.FechaPag = IIf(IsDBNull(reader("FechaPag")), "", reader("FechaPag"))
                obj.Pagada = IIf(IsDBNull(reader("Pagada")), "", reader("Pagada"))
                obj.NroDoc = IIf(IsDBNull(reader("NroDoc")), "", reader("NroDoc"))
                obj.bncCodigo = IIf(IsDBNull(reader("bncCodigo")), "", reader("bncCodigo"))
                obj.Vendedor = IIf(IsDBNull(reader("Vendedor")), "", reader("Vendedor"))
                obj.CodImp1 = IIf(IsDBNull(reader("CodImp1")), "", reader("CodImp1"))
                obj.MontoImp1 = IIf(IsDBNull(reader("MontoImp1")), "", reader("MontoImp1"))
                obj.CodImp2 = IIf(IsDBNull(reader("CodImp2")), "", reader("CodImp2"))
                obj.MontoImp2 = IIf(IsDBNull(reader("MontoImp2")), "", reader("MontoImp2"))
                obj.CodImp3 = IIf(IsDBNull(reader("CodImp3")), "", reader("CodImp3"))
                obj.MontoImp3 = IIf(IsDBNull(reader("MontoImp3")), "", reader("MontoImp3"))
                obj.CodImp4 = IIf(IsDBNull(reader("CodImp4")), "", reader("CodImp4"))
                obj.MontoImp4 = IIf(IsDBNull(reader("MontoImp4")), "", reader("MontoImp4"))
                obj.CodImp5 = IIf(IsDBNull(reader("CodImp5")), "", reader("CodImp5"))
                obj.MontoImp5 = IIf(IsDBNull(reader("MontoImp5")), "", reader("MontoImp5"))
                obj.CodImp6 = IIf(IsDBNull(reader("CodImp6")), "", reader("CodImp6"))
                obj.MontoImp6 = IIf(IsDBNull(reader("MontoImp6")), "", reader("MontoImp6"))
                obj.TpDoc = IIf(IsDBNull(reader("TpDoc")), "", reader("TpDoc"))
                obj.NSucCli = IIf(IsDBNull(reader("NSucCli")), "", reader("NSucCli"))
                obj.FEP = IIf(IsDBNull(reader("FEP")), "", reader("FEP"))
                obj.IE = IIf(IsDBNull(reader("IE")), "", reader("IE"))
                obj.Turno = IIf(IsDBNull(reader("Turno")), "", reader("Turno"))
                obj.Patente = IIf(IsDBNull(reader("Patente")), "", reader("Patente"))
                obj.Tipo_V = IIf(IsDBNull(reader("Tipo_V")), "", reader("Tipo_V"))
                obj.Propia = IIf(IsDBNull(reader("Propia")), "", reader("Propia"))
                obj.Inventario = IIf(IsDBNull(reader("Inventario")), "", reader("Inventario"))
                obj.Estacion = IIf(IsDBNull(reader("Estacion")), "", reader("Estacion"))
                obj.Emitida = IIf(IsDBNull(reader("Emitida")), "", reader("Emitida"))
                obj.NewReg = IIf(IsDBNull(reader("NewReg")), "", reader("NewReg"))
                obj.FechaTurno = IIf(IsDBNull(reader("FechaTurno")), "", Format(reader("FechaTurno"), "yyyy-MM-dd"))
                obj.CCosto = IIf(IsDBNull(reader("CCosto")), "", reader("CCosto"))
                obj.Bodega = IIf(IsDBNull(reader("Bodega")), "", reader("Bodega"))
                obj.Isla = IIf(IsDBNull(reader("Isla")), "", reader("Isla"))
                obj.ted = IIf(IsDBNull(reader("ted")), "", tedB64)
                obj.accion = IIf(IsDBNull(reader("accion")), "", reader("accion"))
                obj.EstadoEnvi = IIf(IsDBNull(reader("EstadoEnvi")), "", reader("EstadoEnvi"))
                obj.FPago = IIf(IsDBNull(reader("FPago")), "", reader("FPago"))
                obj.Exento = IIf(IsDBNull(reader("Exento")), "", reader("Exento"))
            End While
            Return obj
        End Using
    End Function

    Public Function GetDteCliente(rut As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM Clientes WHERE Rut = {rut}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim obj As New mFactura.DteCliente
            While reader.Read
                obj.Rut = IIf(IsDBNull(reader("Rut")), "", reader("Rut"))
                obj.Dv = IIf(IsDBNull(reader("Dv")), "", reader("Dv"))
                obj.Tipo = IIf(IsDBNull(reader("Tipo")), "", reader("Tipo"))
                obj.RSocial = IIf(IsDBNull(reader("RSocial")), "", reader("RSocial"))
                obj.Direccion = IIf(IsDBNull(reader("Direccion")), "", reader("Direccion"))
                obj.id_comuna = IIf(IsDBNull(reader("id_comuna")), "", reader("id_comuna"))
                obj.id_provincia = IIf(IsDBNull(reader("id_provincia")), "", reader("id_provincia"))
                obj.CPostal = IIf(IsDBNull(reader("CPostal")), "", reader("CPostal"))
                obj.Giro = IIf(IsDBNull(reader("Giro")), "", reader("Giro"))
                obj.Telefono = IIf(IsDBNull(reader("Telefono")), "", reader("Telefono"))
                obj.Fax = IIf(IsDBNull(reader("Fax")), "", reader("Fax"))
                obj.CPago = IIf(IsDBNull(reader("CPago")), "", reader("CPago"))
                obj.Estado = IIf(IsDBNull(reader("Estado")), "", reader("Estado"))
                obj.Desc = IIf(IsDBNull(reader("Desc")), "", reader("Desc"))
                obj.Moroso = IIf(IsDBNull(reader("Moroso")), "", reader("Moroso"))
                obj.Tipo_Precio = IIf(IsDBNull(reader("Tipo_Precio")), "", reader("Tipo_Precio"))
                obj.MtoApro = IIf(IsDBNull(reader("MtoApro")), "", reader("MtoApro"))
                obj.Vendedor = IIf(IsDBNull(reader("Vendedor")), "", reader("Vendedor"))
                obj.Desc_Comb = IIf(IsDBNull(reader("Desc_Comb")), "", reader("Desc_Comb"))
                obj.Tipo_V = IIf(IsDBNull(reader("Tipo_V")), "", reader("Tipo_V"))
                obj.Mail = IIf(IsDBNull(reader("Mail")), "", reader("Mail"))
                obj.Calificacion = IIf(IsDBNull(reader("Calificacion")), "", reader("Calificacion"))
                obj.fechaUcompra = IIf(IsDBNull(reader("fechaUcompra")), "", reader("fechaUcompra"))
                obj.DiaPago = IIf(IsDBNull(reader("DiaPago")), "", reader("DiaPago"))
                obj.InteresMes = IIf(IsDBNull(reader("InteresMes")), "", reader("InteresMes"))
                obj.InteresMora = IIf(IsDBNull(reader("InteresMora")), "", reader("InteresMora"))
                obj.Alias = IIf(IsDBNull(reader("Alias")), "", reader("Alias"))
            End While
            Return obj
        End Using
    End Function

    Private Function GetDteFacturadas(nrofact As Integer, tpdoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM Facturadas WHERE NroFact = {nrofact} AND tpDocFact = {tpdoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim obj As New mFactura.DteFacturadas
            While reader.Read
                obj.NroFact = reader("NroFact")
                obj.NroGuia = reader("NroGuia")
                obj.TpDocGuia = reader("TpDocGuia")
                obj.TpDocFact = reader("TpDocFact")
                obj.fecha = reader("fecha")
            End While
            Return obj
        End Using
    End Function

    Private Function GetDteSolicitante(nrofact As Integer, tpdoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM Solicitante WHERE nroFact = {nrofact} AND tipodoc = {tpdoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim obj As New mFactura.DteSolicitante
            While reader.Read
                obj.NroFact = reader("NroFact")
                obj.Solicitante = reader("Solicitante")
                obj.rut = reader("rut")
                obj.div = reader("div")
                obj.Envase = reader("Envase")
                obj.tipodoc = reader("tipodoc")
                obj.rutP = reader("rutP")
            End While
            Return obj
        End Using
    End Function

    Private Function GetDteDetalle(nrofact As Integer, tpdoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM DetFactura WHERE NroFact = {nrofact} AND tpdoc = {tpdoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim obj As New mFactura.DteDetalle
            While reader.Read
                obj.NroFact = reader("NroFact")
                obj.Item = reader("Item")
                obj.CodArticulo = reader("CodArticulo")
                obj.CodBarra = reader("CodBarra")
                obj.Cantidad = reader("Cantidad")
                obj.Unitario = reader("Unitario")
                obj.TotCDesc = reader("TotCDesc")
                obj.Desc = reader("Desc")
                obj.TotImp = reader("TotImp")
                obj.tp = reader("tp")
                obj.TotBruto = reader("TotBruto")
                obj.Pbruto = reader("Pbruto")
                obj.FEP = reader("FEP")
                obj.IE = reader("IE")
                obj.tpdoc = reader("tpdoc")
                obj.CodImp = reader("CodImp")
                obj.MontoImp = reader("MontoImp")
                obj.MontoNeto = reader("MontoNeto")
                obj.MontoExento = reader("MontoExento")
                obj.TasaIva = reader("TasaIva")
                obj.MontoIva = reader("MontoIva")
            End While
            Return obj
        End Using
    End Function

    Private Function GetListFacturas()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sqlWhereNroDoc = ""
            Dim sqlWhereFecha = ""

            If GL_FACFILTRONRODOC = "s" Then
                sqlWhereNroDoc = $"AND (EncFactura.NroFact >= '{GL_FACNRODOCDESDE}' AND EncFactura.NroFact <= '{GL_FACNRODOCHASTA}') "
            End If

            If GL_FILTROFECHA = "s" Then
                sqlWhereFecha = $"AND (EncFactura.FechaEmi >= '{GL_FECHADESDE}' AND EncFactura.FechaEmi <= '{GL_FECHAHASTA}') "
            End If
            Dim sql = $"SELECT TOP {GL_ENVIOSPORLOTEFACTURAS} EncFactura.NroFact, EncFactura.TpDoc FROM EncFactura " &
                        "LEFT JOIN LogRequestsGTienda ON LogRequestsGTienda.NroDoc = EncFactura.NroFact AND LogRequestsGTienda.TpDoc = EncFactura.TpDoc " &
                        "WHERE (LogRequestsGTienda.enviado IS NULL OR LogRequestsGTienda.enviado = 0) " & sqlWhereNroDoc & sqlWhereFecha
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim list As New Collection()
            While reader.Read
                list.Add({reader("NroFact"), reader("TpDoc")})
            End While
            Return list
        End Using
    End Function

    Private Function GetRut()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim rut As String = ""
            Dim sql = "SELECT TOP 1 Rut FROM ParamBasicos"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            While reader.Read
                rut = reader("Rut")
            End While
            Return rut
        End Using
    End Function

    Private Function GetRutCliente(NroFact As Integer, TpDoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim rut As String = ""
            Dim sql = $"SELECT TOP 1 RutCli FROM EncFactura WHERE NroFact = {NroFact} AND TpDoc = {TpDoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            While reader.Read
                rut = reader("RutCli")
            End While
            Return rut
        End Using
    End Function

    Private Function ExisteFacturaEnLog(NroFact As Integer, TpDoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim rut As String = ""
            Dim sql = $"SELECT * FROM LogRequestsGTienda WHERE NroDoc = {NroFact} AND TpDoc = {TpDoc} AND enviado = 0"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            If reader.HasRows Then
                Return True
            Else
                Return False
            End If
        End Using
    End Function

    Private Sub ActualizaFacturaEnLog(NroDoc As Integer, tpdoc As Integer, enviado As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim rut As String = ""
            Dim sql = $"UPDATE LogRequestsGTienda SET enviado = {enviado} WHERE NroDoc = {NroDoc} AND TpDoc= {tpdoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Function LoginApi()
        Try
            Dim dtParametros = GetParametrosApi()

            Dim LoginConexAPI As New LoginGFlotaAPI With {
                .rut = dtParametros.Rows(0).Item("rut"),
                .email = dtParametros.Rows(0).Item("email"),
                .password = dtParametros.Rows(0).Item("password")
            }
            Dim output As String = JsonConvert.SerializeObject(LoginConexAPI)
            Dim Post As Byte() = Encoding.UTF8.GetBytes(output)

            Dim Data As String = WRequest(rutaToken, "POST", output, "")

            'Token no es json
            If Data = "Fallo" Then
                GlbToken = ""
            End If
            Dim Rjson As JObject = JObject.Parse(Data)
            If Rjson.SelectToken("message") = "Success" Then
                GlbToken = Rjson.SelectToken("token")
            Else
                Return False
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Function GetParametrosApi() As DataTable
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = "SELECT TOP 1 rut, email, password FROM ParametrosApiGTienda"
            mycon.Open()
            Dim dt As New DataTable
            Dim adapter As New OdbcDataAdapter(sql, mycon)
            adapter.Fill(dt)
            Return dt
        End Using
    End Function
    ' ############ BOLETAS ############

    Private Sub EnvioApiBoletas()
        Try
            Dim listaBoletas = GetListBoletas()
            Dim data As New mBoleta.Root
            For Each row In listaBoletas
                data.Rut = GetRut()
                Dim boleta As New mBoleta.ListaBoletas()
                Dim dte As New mBoleta.BoletaDte()
                Dim NroFact = row(0)
                Dim tpdoc = row(1)
                Dim rutCliente = GetRutClienteBoleta(NroFact, tpdoc)
                dte.Encabezado = GetDteEncabezadoBoleta(NroFact, tpdoc)
                dte.Cliente = GetDteClienteBoleta(rutCliente)
                dte.Facturadas.Add(GetDteFacturadasBoleta(NroFact, tpdoc))
                dte.Solicitante = GetDteSolicitanteBoleta(NroFact, tpdoc)
                dte.Detalle.Add(GetDteDetalleBoleta(NroFact, tpdoc))
                boleta.Dte = dte
                data.boletas.Add(boleta)
            Next
            Dim rutaBoleta = "https://gtienda.ciros-dte2.cl/api/boletas"
            Dim output As String = JsonConvert.SerializeObject(data)
            Dim rsp = WRequest(rutaBoleta, "POST", output, "")
            txtRequest.Text = ""
            txtRequest.Text = output
            TxtResponse.Text = ""
            TxtResponse.Text = rsp
            Dim Rjson As JObject = JObject.Parse(rsp)
            Dim excepciones = Rjson.SelectToken("data.excepciones")
            Dim exitosos = Rjson.SelectToken("data.exitosos")
            Dim fecha = Rjson.SelectToken("data.fecha")
            SetLog(exitosos, exitosos.Count(), 1, fecha)
            SetLog(excepciones, excepciones.Count(), 0, fecha)
            'ActualizarLog(excepciones)
        Catch ex As Exception
            'TxtResponse.Text = ex.Message
        End Try
    End Sub

    Private Function GetDteEncabezadoBoleta(nro As Integer, tpdoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM EncBoleta WHERE NroFact={nro} AND tpdoc = {tpdoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim obj As New mBoleta.DteEncabezado

            While reader.Read
                Dim myByte As Byte() = System.Text.Encoding.UTF8.GetBytes(reader("ted"))
                Dim tedB64 As String = Convert.ToBase64String(myByte)
                obj.NroFact = IIf(IsDBNull(reader("NroFact")), "", reader("NroFact"))
                obj.FechaEmi = IIf(IsDBNull(reader("FechaEmi")), "", Format(reader("FechaEmi"), "yyyy-MM-dd"))
                obj.HoraEmi = IIf(IsDBNull(reader("HoraEmi")), "", Format(reader("HoraEmi"), "HH:mm"))
                obj.NombreCajero = IIf(IsDBNull(reader("NombreCajero")), "", reader("NombreCajero"))
                obj.CodCajero = IIf(IsDBNull(reader("CodCajero")), "", reader("CodCajero"))
                obj.Total = IIf(IsDBNull(reader("Total")), "", reader("Total"))
                obj.Efectivo = IIf(IsDBNull(reader("Efectivo")), "", reader("Efectivo"))
                obj.Vuelto = IIf(IsDBNull(reader("Vuelto")), "", reader("Vuelto"))
                obj.Descuento = IIf(IsDBNull(reader("Descuento")), "", reader("Descuento"))
                obj.Observ = IIf(IsDBNull(reader("Observ")), "", reader("Observ"))
                obj.Vendedor = IIf(IsDBNull(reader("Vendedor")), "", reader("Vendedor"))
                obj.CodImp1 = IIf(IsDBNull(reader("CodImp1")), "", reader("CodImp1"))
                obj.MontoImp1 = IIf(IsDBNull(reader("MontoImp1")), 0, reader("MontoImp1"))
                obj.CodImp2 = IIf(IsDBNull(reader("CodImp2")), "", reader("CodImp2"))
                obj.MontoImp2 = IIf(IsDBNull(reader("MontoImp2")), 0, reader("MontoImp2"))
                obj.CodImp3 = IIf(IsDBNull(reader("CodImp3")), "", reader("CodImp3"))
                obj.MontoImp3 = IIf(IsDBNull(reader("MontoImp3")), 0, reader("MontoImp3"))
                obj.CodImp4 = IIf(IsDBNull(reader("CodImp4")), "", reader("CodImp4"))
                obj.MontoImp4 = IIf(IsDBNull(reader("MontoImp4")), 0, reader("MontoImp4"))
                obj.CodImp5 = IIf(IsDBNull(reader("CodImp5")), "", reader("CodImp5"))
                obj.MontoImp5 = IIf(IsDBNull(reader("MontoImp5")), 0, reader("MontoImp5"))
                obj.CodImp6 = IIf(IsDBNull(reader("CodImp6")), "", reader("CodImp6"))
                obj.MontoImp6 = IIf(IsDBNull(reader("MontoImp6")), 0, reader("MontoImp6"))
                obj.FormaPago = IIf(IsDBNull(reader("FormaPago")), "", reader("FormaPago"))
                obj.NroDoc = IIf(IsDBNull(reader("NroDoc")), "", reader("NroDoc"))
                obj.BncCodigo = IIf(IsDBNull(reader("BncCodigo")), "", reader("BncCodigo"))
                obj.fecha_cheque = IIf(IsDBNull(reader("fecha_cheque")), "", reader("fecha_cheque"))
                obj.nulo = IIf(IsDBNull(reader("nulo")), "", reader("nulo"))
                obj.fechacierre = IIf(IsDBNull(reader("fechacierre")), "", Format(reader("fechacierre"), "yyyy-MM-dd"))
                obj.idturno = IIf(IsDBNull(reader("idturno")), "", reader("idturno"))
                obj.rutcli = IIf(IsDBNull(reader("rutcli")), "", reader("rutcli"))
                obj.Cancelada = IIf(IsDBNull(reader("Cancelada")), "", reader("Cancelada"))
                obj.Estacion = IIf(IsDBNull(reader("Estacion")), "", reader("Estacion"))
                obj.Emitida = IIf(IsDBNull(reader("Emitida")), "", reader("Emitida"))
                obj.NewReg = IIf(IsDBNull(reader("NewReg")), "", reader("NewReg"))
                obj.FechaTurno = IIf(IsDBNull(reader("FechaTurno")), "", Format(reader("FechaTurno"), "yyyy-MM-dd"))
                obj.CCosto = IIf(IsDBNull(reader("CCosto")), "", reader("CCosto"))
                obj.Bodega = IIf(IsDBNull(reader("Bodega")), "", reader("Bodega"))
                obj.Isla = IIf(IsDBNull(reader("Isla")), "", reader("Isla"))
                obj.accion = IIf(IsDBNull(reader("accion")), "", reader("accion"))
                obj.EstadoEnvi = IIf(IsDBNull(reader("EstadoEnvi")), "", reader("EstadoEnvi"))
                obj.ted = IIf(IsDBNull(reader("ted")), "", tedB64)
                obj.tpdoc = IIf(IsDBNull(reader("tpdoc")), "", reader("tpdoc"))
                obj.FPago = IIf(IsDBNull(reader("FPago")), 0, reader("FPago"))
                obj.Exento = IIf(IsDBNull(reader("Exento")), 0, reader("Exento"))
            End While
            Return obj
        End Using
    End Function

    Private Function GetDteDetalleBoleta(nrofact As Integer, tpdoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM DetBoleta WHERE NroFact = {nrofact} AND tpdoc = {tpdoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim obj As New mBoleta.DteDetalle
            While reader.Read
                obj.NroFact = reader("NroFact")
                obj.Item = reader("Item")
                obj.CodArticulo = reader("CodArticulo")
                obj.Cantidad = reader("Cantidad")
                obj.Unitario = reader("Unitario")
                obj.CodBarra = reader("CodBarra")
                obj.Desc = reader("Desc")
                obj.TotReal = reader("TotReal")
                obj.um = reader("um")
                obj.CodDepto = reader("CodDepto")
                obj.Costo = reader("Costo")
                obj.CodCajero = reader("CodCajero")
                obj.diferencia = reader("diferencia")
                obj.tpdoc = reader("tpdoc")
                obj.CodImp = IIf(IsDBNull(reader("CodImp")), 0, reader("CodImp"))
                obj.MontoImp = IIf(IsDBNull(reader("MontoImp")), 0, reader("MontoImp"))
                obj.MontoNeto = IIf(IsDBNull(reader("MontoNeto")), 0, reader("MontoNeto"))
                obj.MontoIva = IIf(IsDBNull(reader("MontoIva")), 0, reader("MontoIva"))
                obj.TasaIVA = IIf(IsDBNull(reader("TasaIVA")), 0, reader("TasaIVA"))
                obj.MontoExento = IIf(IsDBNull(reader("MontoExento")), 0, reader("MontoExento"))
            End While
            Return obj
        End Using
    End Function

    Private Function GetListBoletas()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sqlWhereNroDoc = ""
            Dim sqlWhereFecha = ""

            If GL_BOLFILTRONRODOC = "s" Then
                sqlWhereNroDoc = $"AND (eb.NroFact >= '{GL_BOLNRODOCDESDE}' AND eb.NroFact <= '{GL_BOLNRODOCHASTA}') "
            End If

            If GL_FILTROFECHA = "s" Then
                sqlWhereFecha = $"AND (eb.FechaEmi >= '{GL_FECHADESDE}' AND eb.FechaEmi <= '{GL_FECHAHASTA}') "
            End If

            Dim sql = $"SELECT TOP {GL_ENVIOSPORLOTEBOLETAS} eb.NroFact, eb.TpDoc, LogRequestsGTienda.enviado, LogRequestsGTienda.enviado " &
                    "FROM EncBoleta eb " &
                    "LEFT JOIN LogRequestsGTienda ON LogRequestsGTienda.NroDoc = eb.NroFact AND LogRequestsGTienda.TpDoc = eb.tpdoc " &
                    "WHERE (LogRequestsGTienda.enviado IS NULL OR LogRequestsGTienda.enviado = 0) " & sqlWhereNroDoc & sqlWhereFecha
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim list As New Collection()
            While reader.Read
                list.Add({reader("NroFact"), reader("TpDoc")})
            End While
            Return list
        End Using
    End Function

    Private Function GetRutClienteBoleta(NroFact As Integer, TpDoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim rut As String = ""
            Dim sql = $"SELECT TOP 1 RutCli FROM EncBoleta WHERE NroFact = {NroFact} AND tpdoc = {TpDoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            While reader.Read
                rut = reader("RutCli")
            End While
            Return rut
        End Using
    End Function

    Public Function GetDteClienteBoleta(rut As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM Clientes WHERE Rut = {rut}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim obj As New mBoleta.DteCliente
            While reader.Read
                obj.Rut = IIf(IsDBNull(reader("Rut")), "", reader("Rut"))
                obj.Dv = IIf(IsDBNull(reader("Dv")), "", reader("Dv"))
                obj.Tipo = IIf(IsDBNull(reader("Tipo")), "", reader("Tipo"))
                obj.RSocial = IIf(IsDBNull(reader("RSocial")), "", reader("RSocial"))
                obj.Direccion = IIf(IsDBNull(reader("Direccion")), "", reader("Direccion"))
                obj.id_comuna = IIf(IsDBNull(reader("id_comuna")), "", reader("id_comuna"))
                obj.id_provincia = IIf(IsDBNull(reader("id_provincia")), "", reader("id_provincia"))
                obj.CPostal = IIf(IsDBNull(reader("CPostal")), "", reader("CPostal"))
                obj.Giro = IIf(IsDBNull(reader("Giro")), "", reader("Giro"))
                obj.Telefono = IIf(IsDBNull(reader("Telefono")), "", reader("Telefono"))
                obj.Fax = IIf(IsDBNull(reader("Fax")), "", reader("Fax"))
                obj.CPago = IIf(IsDBNull(reader("CPago")), "", reader("CPago"))
                obj.Estado = IIf(IsDBNull(reader("Estado")), "", reader("Estado"))
                obj.Desc = IIf(IsDBNull(reader("Desc")), "", reader("Desc"))
                obj.Moroso = IIf(IsDBNull(reader("Moroso")), "", reader("Moroso"))
                obj.Tipo_Precio = IIf(IsDBNull(reader("Tipo_Precio")), "", reader("Tipo_Precio"))
                obj.MtoApro = IIf(IsDBNull(reader("MtoApro")), "", reader("MtoApro"))
                obj.Vendedor = IIf(IsDBNull(reader("Vendedor")), "", reader("Vendedor"))
                obj.Desc_Comb = IIf(IsDBNull(reader("Desc_Comb")), "", reader("Desc_Comb"))
                obj.Tipo_V = IIf(IsDBNull(reader("Tipo_V")), "", reader("Tipo_V"))
                obj.Mail = IIf(IsDBNull(reader("Mail")), "", reader("Mail"))
                obj.Calificacion = IIf(IsDBNull(reader("Calificacion")), "", reader("Calificacion"))
                obj.fechaUcompra = IIf(IsDBNull(reader("fechaUcompra")), "", reader("fechaUcompra"))
                obj.DiaPago = IIf(IsDBNull(reader("DiaPago")), "", reader("DiaPago"))
                obj.InteresMes = IIf(IsDBNull(reader("InteresMes")), "", reader("InteresMes"))
                obj.InteresMora = IIf(IsDBNull(reader("InteresMora")), "", reader("InteresMora"))
                obj.Alias = IIf(IsDBNull(reader("Alias")), "", reader("Alias"))
            End While
            Return obj
        End Using
    End Function

    Private Function GetDteSolicitanteBoleta(nrofact As Integer, tpdoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM Solicitante WHERE nroFact = {nrofact} AND tipodoc = {tpdoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim obj As New mBoleta.DteSolicitante
            While reader.Read
                obj.NroFact = reader("NroFact")
                obj.Solicitante = reader("Solicitante")
                obj.rut = reader("rut")
                obj.div = reader("div")
                obj.Envase = reader("Envase")
                obj.tipodoc = reader("tipodoc")
                obj.rutP = reader("rutP")
            End While
            Return obj
        End Using
    End Function

    Private Function GetDteFacturadasBoleta(nrofact As Integer, tpdoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM Facturadas WHERE NroFact = {nrofact} AND tpDocFact = {tpdoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim obj As New mBoleta.DteFacturadas
            While reader.Read
                obj.NroFact = reader("NroFact")
                obj.NroGuia = reader("NroGuia")
                obj.TpDocGuia = reader("TpDocGuia")
                obj.TpDocFact = reader("TpDocFact")
                obj.fecha = reader("fecha")
            End While
            Return obj
        End Using
    End Function
End Class