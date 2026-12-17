Imports System.Data.Odbc
Imports System.IO
Imports System.Net
Imports System.Text
Imports Newtonsoft.Json
Imports Newtonsoft.Json.Linq

Public Class frmdevapiBoletas

    Private ruta = "https://gtienda.ciros-dte2.cl/api/boletas"
    Private rutaBoleta = "https://gtienda.ciros-dte2.cl/api/boletas"
    Public GlbToken As String = ""
    Private rutaToken = "https://gtienda.ciros-dte2.cl/api/login"

    Private Sub frmdevapiBoletas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
    End Sub

    Private Sub BtnEnvioAPI_Click(sender As Object, e As EventArgs) Handles BtnEnvioAPI.Click
        EnvioApiBoletas()
    End Sub

    Private Sub EnvioApiBoletas()
        Try
            If (GlbToken = "") Then
                LoginApi()
            End If
            Log("Iniciando EnvioApiBoletas...", "Servicio")
            Log("conexion" & myStringConnection,"Servicio")
            Dim dtConfig = GetParametrosApi()
            Dim listaBoletas = GetListBoletas()
            Dim dtparambasicos = GetParambasicos()
            Dim data As New MBoleta.Root
            For Each row In listaBoletas
                data.Rut = dtConfig.Rows(0).Item("rut")
                Dim boleta As New MBoleta.ListaBoletas()
                Dim dte As New MBoleta.BoletaDte()
                Dim NroFact = row(0)
                Dim tpdoc = row(1)
                Dim rutCliente = GetRutClienteBoleta(NroFact, tpdoc)
                dte.Encabezado = GetDteEncabezadoBoleta(NroFact, tpdoc, dtparambasicos.Rows(0).Item("rut"))
                Dim whereRut = IIf(rutCliente = "" Or IsDBNull(rutCliente), "", rutCliente)
                dte.Cliente = GetDteClienteBoleta(whereRut)
                dte.Facturadas.Add(GetDteFacturadasBoleta(NroFact, tpdoc))
                dte.Solicitante = GetDteSolicitanteBoleta(NroFact, tpdoc)
                Log("cargando " & dtparambasicos.Rows(0).Item("rut"), "Servicio")
                Dim Det = GetDteDetalleBoleta(NroFact, tpdoc, dtparambasicos.Rows(0).Item("rut"))
                dte.Detalle = Det.Detalle
                dte.Articulos.Add(GetDteArticulos(NroFact, tpdoc))
                dte.Departamentos.Add(GetDteDepartamentos(NroFact, tpdoc))
                Log("cargando departamentos", "Servicio")
                boleta.Dte = dte
                data.boletas.Add(boleta)
                Log("boleta agregada", "Servicio")
            Next
            Dim output As String = JsonConvert.SerializeObject(data)
            Log(output, "Servicio")
            Dim rsp = WRequest(rutaBoleta, "POST", output, "")
            Log(rsp, "Servicio")
            Dim Rjson As JObject = JObject.Parse(rsp)
            Dim excepciones = Rjson.SelectToken("data.excepciones")
            Dim exitosos = Rjson.SelectToken("data.exitosos")
            Dim fecha = Rjson.SelectToken("data.fecha")
            SetLog(exitosos, exitosos.Count(), 1, fecha)
            SetLog(excepciones, excepciones.Count(), 0, fecha)
        Catch ex As Exception
             Log(ex.Message,"Error.txt")
            'TxtResponse.Text = ex.Message
        End Try
    End Sub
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
             Log("sql: " & sql, "Servicio")
            Dim list As New Collection()
            While reader.Read
                list.Add({reader("NroFact"), reader("TpDoc")})
            End While
            Return list
        End Using
    End Function
    Function GetParambasicos() As DataTable
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = "SELECT * FROM Parambasicos"
            mycon.Open()
            Dim dt As New DataTable
            Dim adapter As New OdbcDataAdapter(sql, mycon)
            adapter.Fill(dt)
            Return dt
        End Using
    End Function
    Public Function Log(ByRef Texto As String, ByRef nombre As String)
        Try
            Dim Carpeta As String = System.AppDomain.CurrentDomain.BaseDirectory  & "\log"
            CrearCarpeta(Carpeta)
            Carpeta = Carpeta & "\" & Date.Now.Year
            CrearCarpeta(Carpeta)
            Carpeta = Carpeta & "\" & Date.Now.Month
            CrearCarpeta(Carpeta)
            Dim LogFile As New System.IO.StreamWriter(Carpeta & "\" & nombre & ".txt", True)
            LogFile.WriteLine(Texto & " " & Date.Now)
            LogFile.Close()
            Return True
        Catch ex As Exception
            Dim txtFecha As String
            Dim fic As String = My.Application.Info.DirectoryPath & "\error.log"
            txtFecha = Format$(Now)
            Dim sw As New System.IO.StreamWriter(fic, True)
            sw.WriteLine(txtFecha & "  -  " & ex.Message)
            sw.Close()
            Return False
        End Try
        
    End Function
    Private Shared Function CrearCarpeta(ByRef Path As String)
        Try
            If Not Directory.Exists(Path) Then
                Directory.CreateDirectory(Path)
            End If
            Return True
        Catch ex As Exception
            Dim txtFecha As String
            Dim fic As String = My.Application.Info.DirectoryPath & "\error.log"
            txtFecha = Format$(Now)
            Dim sw As New System.IO.StreamWriter(fic, True)
            sw.WriteLine(txtFecha & "  -  " & ex.Message)
            sw.Close()
            Return False
        End Try
    End Function
    Private Sub SetLog(data, countTotal, enviado, fecha)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sqlInsert = "INSERT INTO LogRequestsGTienda(NroDoc, TpDoc, response, fecha, enviado) VALUES "
            Dim sqlValues = ""
            Dim count = 0
            Dim msgerror = ""

            For Each row In data
                count = count + 1
                If ExisteFacturaEnLog(row("NroFact")) = True Then
                    ActualizaFacturaEnLog(row("NroFact"), enviado)
                    Exit For
                End If

                If enviado = 0 Then
                    msgerror = row("SQLMsgError")
                Else
                    msgerror = ""
                End If

                sqlValues += "(" & row("NroFact") & ", " & row("TpDoc") & ", '" & msgerror & "', CONVERT(datetime, N'" & fecha & "', 121), " & enviado & ")"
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

    Private Function GetDteEncabezado(nroFactura As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM  EncFactura WHERE NroFact={nroFactura}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim obj As New mBoleta.DteEncabezado

            While reader.Read
                Dim myByte As Byte() = System.Text.Encoding.UTF8.GetBytes(reader("ted"))
                Dim tedB64 As String = Convert.ToBase64String(myByte)
                obj.NroFact = IIf(IsDBNull(reader("NroFact")), "", reader("NroFact"))
                obj.FechaEmi = IIf(IsDBNull(reader("RutCli")), "", reader("RutCli"))
                obj.HoraEmi = IIf(IsDBNull(reader("Ocompra")), "", reader("Ocompra"))
                obj.NombreCajero = IIf(IsDBNull(reader("GDesp")), "", reader("GDesp"))
                obj.CodCajero = IIf(IsDBNull(reader("CPago")), "", reader("CPago"))
                obj.Total = IIf(IsDBNull(reader("FechaEmi")), "", Format(reader("FechaEmi"), "yyyy-MM-dd"))
                obj.Efectivo = IIf(IsDBNull(reader("FechaVen")), "", Format(reader("FechaVen"), "yyyy-MM-dd"))
                obj.Vuelto = IIf(IsDBNull(reader("CodCajero")), "", reader("CodCajero"))
                obj.Descuento = IIf(IsDBNull(reader("Base")), "", reader("Base"))
                obj.Observ = IIf(IsDBNull(reader("Descto")), "", reader("Descto"))
                obj.Vendedor = IIf(IsDBNull(reader("Flete")), "", reader("Flete"))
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
                obj.FormaPago = IIf(IsDBNull(reader("TpDoc")), "", reader("TpDoc"))
                obj.NroDoc = IIf(IsDBNull(reader("NSucCli")), "", reader("NSucCli"))
                obj.BncCodigo = IIf(IsDBNull(reader("FEP")), "", reader("FEP"))
                obj.fecha_cheque = IIf(IsDBNull(reader("IE")), "", reader("IE"))
                obj.nulo = IIf(IsDBNull(reader("Turno")), "", reader("Turno"))
                obj.fechacierre = IIf(IsDBNull(reader("Patente")), "", reader("Patente"))
                obj.idturno = IIf(IsDBNull(reader("Tipo_V")), "", reader("Tipo_V"))
                obj.rutcli = IIf(IsDBNull(reader("Propia")), "", reader("Propia"))
                obj.Cancelada = IIf(IsDBNull(reader("Inventario")), "", reader("Inventario"))
                obj.Estacion = IIf(IsDBNull(reader("Estacion")), "", reader("Estacion"))
                obj.Emitida = IIf(IsDBNull(reader("Emitida")), "", reader("Emitida"))
                obj.NewReg = IIf(IsDBNull(reader("NewReg")), "", reader("NewReg"))
                obj.FechaTurno = IIf(IsDBNull(reader("FechaTurno")), "", Format(reader("FechaTurno"), "yyyy-MM-dd"))
                obj.CCosto = IIf(IsDBNull(reader("CCosto")), "", reader("CCosto"))
                obj.Bodega = IIf(IsDBNull(reader("Bodega")), "", reader("Bodega"))
                obj.Isla = IIf(IsDBNull(reader("Isla")), "", reader("Isla"))
                obj.accion = IIf(IsDBNull(reader("ted")), "", tedB64)
                obj.EstadoEnvi = IIf(IsDBNull(reader("EstadoEnvi")), "", reader("EstadoEnvi"))
                obj.ted = IIf(IsDBNull(reader("ted")), "", tedB64)
                obj.tpdoc = IIf(IsDBNull(reader("ted")), "", tedB64)
                obj.FPago = IIf(IsDBNull(reader("FPago")), "", reader("FPago"))
                obj.Exento = IIf(IsDBNull(reader("Exento")), "", reader("Exento"))
            End While
            Return obj
        End Using
    End Function

    Private Function ExisteFacturaEnLog(NroFact As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim rut As String = ""
            Dim sql = $"SELECT * FROM LogRequestsGTienda WHERE NroDoc = {NroFact} AND enviado = 0"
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

    Private Sub ActualizaFacturaEnLog(NroFact As Integer, enviado As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim rut As String = ""
            Dim sql = $"UPDATE LogRequestsGTienda SET enviado = {enviado} WHERE NroFact = {NroFact}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteNonQuery
        End Using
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



    Public Function GetDteCliente(rut As String)
        If rut = 0 Then
            Return False
        End If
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

    Private Function GetRutCliente(NroFact As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim rut As String = 0
            Dim sql = $"SELECT TOP 1 RutCli FROM EncFactura WHERE NroFact = {NroFact}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            While reader.Read
                rut = reader("RutCli")
            End While
            Return rut
        End Using
    End Function

    Private Function GetDteSolicitante(nrofact As Integer, tpdoc As Integer)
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

    Private Function GetDteDetalle(nrofact As Integer, tpdoc As Integer)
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
                obj.CodImp = reader("CodImp")
                obj.MontoImp = reader("MontoImp")
                obj.MontoNeto = reader("MontoNeto")
                obj.MontoIva = reader("MontoIva")
                obj.TasaIVA = reader("TasaIVA")
                obj.MontoExento = reader("MontoExento")
            End While
            Return obj
        End Using
    End Function
    Private Function GetDteEncabezadoBoleta(nro As Integer, tpdoc As Integer, rutempresa As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM EncBoleta WHERE NroFact = {nro} AND tpdoc = {tpdoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Log("sql: " & sql, "Servicio")
            Dim obj As New MBoleta.DteEncabezado

            While reader.Read
                Dim myByte As Byte() = System.Text.Encoding.UTF8.GetBytes(reader("ted"))
                Dim tedB64 As String = Convert.ToBase64String(myByte)
                obj.NroFact = IIf(IsDBNull(reader("NroFact")), "", reader("NroFact"))
                obj.FechaEmi = IIf(IsDBNull(reader("FechaEmi")), "", Format(reader("FechaEmi"), "yyyy-MM-dd"))
                obj.HoraEmi = IIf(IsDBNull(reader("HoraEmi")), "", Format(reader("HoraEmi"), "yyyy-MM-dd HH:mm:ss"))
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
                obj.rutempresa = rutempresa
            End While
            Return obj
        End Using
    End Function

    Private Function GetDteDetalleBoleta(nrofact As Integer, tpdoc As Integer, rutempresa As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM DetBoleta WHERE NroFact = {nrofact} AND tpdoc = {tpdoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
             Log("sql: " & sql, "Servicio")
            Dim obj As New MBoleta.BoletaDte
            Dim obj1 As New MBoleta.DteDetalle
            
            While reader.Read
                obj1 = New mBoleta.DteDetalle With {
                    .NroFact = reader("NroFact"),
                    .Item = reader("Item"),
                    .CodArticulo = IIf(IsDBNull(reader("CodArticulo")), 0, reader("CodArticulo")),
                    .Cantidad = reader("Cantidad"),
                    .Unitario = reader("Unitario"),
                    .CodBarra = reader("CodBarra"),
                    .Desc = reader("Desc"),
                    .TotReal = reader("TotReal"),
                    .um = reader("um"),
                    .CodDepto = reader("CodDepto"),
                    .Costo = reader("Costo"),
                    .CodCajero = reader("CodCajero"),
                    .diferencia = reader("diferencia"),
                    .tpdoc = reader("tpdoc"),
                    .CodImp = IIf(IsDBNull(reader("CodImp")), 0, reader("CodImp")),
                    .MontoImp = IIf(IsDBNull(reader("MontoImp")), 0, reader("MontoImp")),
                    .MontoNeto = IIf(IsDBNull(reader("MontoNeto")), 0, reader("MontoNeto")),
                    .MontoIva = IIf(IsDBNull(reader("MontoIva")), 0, reader("MontoIva")),
                    .TasaIVA = IIf(IsDBNull(reader("TasaIVA")), 0, reader("TasaIVA")),
                    .MontoExento = IIf(IsDBNull(reader("MontoExento")), 0, reader("MontoExento")),
                    .rutempresa = rutempresa
                }
                obj.Detalle.Add(obj1)
            End While
            Return obj
        End Using
    End Function

    

    Private Function GetRutClienteBoleta(NroFact, TpDoc)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim rut As String = ""
            Dim sql = $"SELECT TOP 1 RutCli FROM EncBoleta WHERE NroFact = {NroFact} AND tpdoc = {TpDoc}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
             Log("sql: " & sql, "Servicio")
            While reader.Read
                rut = IIf(IsDBNull(reader("RutCli")), "", reader("RutCli"))
            End While
            Return rut
        End Using
    End Function

    Public Function GetDteClienteBoleta(rut As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM Clientes WHERE Rut = '{rut}'"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
             Log("sql: " & sql, "Servicio")
            Dim obj As New MBoleta.DteCliente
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
             Log("sql: " & sql, "Servicio")
            Dim obj As New MBoleta.DteSolicitante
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
             Log("sql: " & sql, "Servicio")
            Dim obj As New MBoleta.DteFacturadas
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

    Private Function GetDteArticulos(nrodoc, tpdoc)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = ""
            Select Case tpdoc
                Case 39, 41
                    sql = "SELECT db.NroFact, db.CodArticulo, art.* FROM DetBoleta db "
                    sql += "LEFT JOIN Articulos art ON art.CodArti = db.CodArticulo "
                    sql += $"WHERE db.NroFact IN({nrodoc}) "
                    sql += $"AND db.tpdoc = {tpdoc}"
                Case 33, 34
                    sql = "SELECT df.NroFact, df.CodArticulo, art.* FROM DetFactura df "
                    sql += "LEFT JOIN Articulos art ON art.CodArti = df.CodArticulo "
                    sql += $"WHERE df.NroFact IN({nrodoc}) "
                    sql += $"AND df.tpdoc = {tpdoc}"
            End Select
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
             Log("sql: " & sql, "Servicio")
            Dim obj As New mArticulo.DteArticulos
            While reader.Read
                obj.C1 = IIf(Not IsDBNull(reader("C1")), reader("C1"), "")
                obj.CodArti = IIf(Not IsDBNull(reader("CodArti")), reader("CodArti"), 0)
                obj.Descripcion = IIf(Not IsDBNull(reader("Descripcion")), reader("Descripcion"), "")
                obj.C4 = IIf(Not IsDBNull(reader("C4")), reader("C4"), 0)
                obj.PVenta = IIf(Not IsDBNull(reader("PVenta")), reader("PVenta"), 0)
                obj.PDist = IIf(Not IsDBNull(reader("PDist")), reader("PDist"), 0)
                obj.PMayo = IIf(Not IsDBNull(reader("PMayo")), reader("PMayo"), 0)
                obj.Costo = IIf(Not IsDBNull(reader("Costo")), reader("Costo"), 0)
                obj.C9 = IIf(Not IsDBNull(reader("C9")), reader("C9"), 0)
                obj.C10 = IIf(Not IsDBNull(reader("C10")), reader("C10"), "")
                obj.C11 = IIf(Not IsDBNull(reader("C11")), reader("C11"), "")
                obj.CodBarra = IIf(Not IsDBNull(reader("CodBarra")), reader("CodBarra"), 0)
                obj.C13 = IIf(Not IsDBNull(reader("C13")), reader("C13"), 0)
                obj.CodDepto = IIf(Not IsDBNull(reader("CodDepto")), reader("CodDepto"), 0)
                obj.Desc = IIf(Not IsDBNull(reader("Desc")), reader("Desc"), 0)
                obj.C16 = IIf(Not IsDBNull(reader("C16")), reader("C16"), "")
                obj.C17 = IIf(Not IsDBNull(reader("C17")), reader("C17"), "")
                obj.CodPorImp1 = IIf(Not IsDBNull(reader("CodPorImp1")), reader("CodPorImp1"), "")
                obj.CodPorImp2 = IIf(Not IsDBNull(reader("CodPorImp2")), reader("CodPorImp2"), "")
                obj.CodPorImp3 = IIf(Not IsDBNull(reader("CodPorImp3")), reader("CodPorImp3"), "")
                obj.Exento = IIf(Not IsDBNull(reader("Exento")), reader("Exento"), "")
                obj.PUVentaP = IIf(Not IsDBNull(reader("PUVentaP")), reader("PUVentaP"), "")
                obj.PUDist = IIf(Not IsDBNull(reader("PUDist")), reader("PUDist"), "")
                obj.PUMayo = IIf(Not IsDBNull(reader("PUMayo")), reader("PUMayo"), "")
                obj.Uni_Medida = IIf(Not IsDBNull(reader("Uni_Medida")), reader("Uni_Medida"), "")
                obj.Grados = IIf(Not IsDBNull(reader("Grados")), reader("Grados"), 0)
                obj.Combustible = IIf(Not IsDBNull(reader("Combustible")), reader("Combustible"), 0)
                obj.ArtComp = IIf(Not IsDBNull(reader("ArtComp")), reader("ArtComp"), "")
                obj.TipoEnvase = IIf(Not IsDBNull(reader("TipoEnvase")), reader("TipoEnvase"), "")
                obj.CantxEnvase = IIf(Not IsDBNull(reader("CantxEnvase")), reader("CantxEnvase"), 0)
                obj.PrecioEnvase = IIf(Not IsDBNull(reader("PrecioEnvase")), reader("PrecioEnvase"), 0)
                obj.DescItem = IIf(Not IsDBNull(reader("DescItem")), reader("DescItem"), 0)
                obj.Desc1Prov = IIf(Not IsDBNull(reader("Desc1Prov")), reader("Desc1Prov"), 0)
                obj.Desc2Prov = IIf(Not IsDBNull(reader("Desc2Prov")), reader("Desc2Prov"), 0)
                obj.flete = IIf(Not IsDBNull(reader("flete")), reader("flete"), 0)
                obj.PrecioSug = IIf(Not IsDBNull(reader("PrecioSug")), reader("PrecioSug"), 0)
                obj.BTS = IIf(Not IsDBNull(reader("BTS")), reader("BTS"), 0)
                obj.Comanda = IIf(Not IsDBNull(reader("Comanda")), reader("Comanda"), 0)
                obj.critico = IIf(Not IsDBNull(reader("critico")), reader("critico"), 0)
                obj.ModificaPrecio = IIf(Not IsDBNull(reader("ModificaPrecio")), reader("ModificaPrecio"), 0)
            End While
            Return obj
        End Using
    End Function

    Private Function GetDteDepartamentos(nrodoc, tpdoc)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = ""
            Select Case tpdoc
                Case 39, 41
                    sql = "SELECT db.NroFact, db.CodArticulo, deptos.* FROM DetBoleta db "
                    sql += "LEFT JOIN Articulos art ON art.CodArti = db.CodArticulo "
                    sql += "LEFT JOIN Departamentos deptos ON deptos.CodDepto = art.CodDepto "
                    sql += $"WHERE db.NroFact IN({nrodoc}) "
                Case 33, 34
                    sql = "SELECT df.NroFact, df.CodArticulo, deptos.* FROM DetFactura df "
                    sql += "LEFT JOIN Articulos art ON art.CodArti = df.CodArticulo "
                    sql += "LEFT JOIN Departamentos deptos ON deptos.CodDepto = art.CodDepto "
                    sql += $"WHERE df.NroFact IN({nrodoc}) "
            End Select
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
             Log("sql: " & sql, "Servicio")
            Dim obj As New mDepartamento.DteDepartamentos
            While reader.Read
                obj.CodDepto = IIf(Not IsDBNull(reader("CodDepto")), reader("CodDepto"), "")
                obj.Descripcion = IIf(Not IsDBNull(reader("Descripcion")), reader("Descripcion"), "")
                obj.Cta_Contable = IIf(Not IsDBNull(reader("Cta_Contable")), reader("Cta_Contable"), "")
                obj.Tipo_Dep = IIf(Not IsDBNull(reader("Tipo_Dep")), reader("Tipo_Dep"), "")
                Log("aca 1", "Servicio")
                obj.Margen = IIf(Not IsDBNull(reader("Margen")), reader("Margen"), "")
                Log("aca 2", "Servicio")
                obj.Imagen = IIf(Not IsDBNull(reader("Imagen")), reader("Imagen"), "")
                Log("aca 3", "Servicio")
                obj.menuRapido = IIf(Not IsDBNull(reader("menuRapido")), reader("menuRapido"), "")
                Log("aca 4", "Servicio")
            End While
            Log("aca GetDteDepartamentos", "Servicio")
            Return obj
        End Using
    End Function
End Class