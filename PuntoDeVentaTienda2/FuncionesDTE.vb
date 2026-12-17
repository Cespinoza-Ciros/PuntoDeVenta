Imports System.Data.Odbc
Imports DTEBoxCliente
Imports GenerarTed
Imports Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel

Module FuncionesDTE
    ' Funcion para obtener estado de DTE en SII
    Public Function ObtenerEstadoDTE( ByRef Nrofact As String,ByRef Tpdoc As String) As String
        Try
            ' Llamar a la funcion del SII para obtener el estado del DTE
            Dim Sql As String = "select * from siiestadodoc where tpdoc='" & Tpdoc & "' and folio='" & Nrofact & "'"
            Dim estadoDTE As String = ""
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    
                    While reader.Read()
                        estadoDTE = reader("estado").ToString
                    End While
                End If
            End Using
            Return estadoDTE
        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "ObtenerEstadoDTE")
            Return "Error"
        End Try
    End Function
    Public Function EstadoconNC(ByRef Nrofact As String,ByRef Tpdoc As String) As String
        Try
            ' Llamar a la funcion del SII para obtener el estado del DTE
            Dim Sql As String = "select * from enc_credito where Factura = '" & Nrofact & "' and TipoDocReferen = '" & Tpdoc & "' and TipoReferencia = 1"
            Dim estadoDTE As String = ""
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    
                    While reader.Read()
                        estadoDTE = "Anulada Nota Credito Nro. " & reader("nrocred").ToString 
                    End While
                End If
            End Using
            Return estadoDTE
        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "EstadoconNC")
            Return ""
        End Try
    End Function
    Public Function EstadoGuia(ByRef Nrofact As String,ByRef Tpdoc As String) As String
        Try
            ' Llamar a la funcion del SII para obtener el estado del DTE
            Dim Sql As String = "select * from encdespacho where nrofact = '" & Nrofact & "' and tpdoc = '" & Tpdoc & "' "
            Dim estadoDTE As String = ""
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then

                    While reader.Read()
                        If reader("Nula") Then
                            estadoDTE = "Guía Anulada"
                        Else
                            estadoDTE = ""
                        End If
                    End While
                End If
            End Using
            Return estadoDTE
        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "EstadoconNC")
            Return ""
        End Try
    End Function
    Public Function ObtenerNroDTE(ByVal Tpdoc As String)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim Col As String = ""
                Dim Nro As Long
                Select Tpdoc
                    Case 39
                        Col = "BoletaAfecta"
                    Case 41
                        Col = "BoletaExenta"
                    Case 33
                        Col = "NroFac"
                    Case 34
                        Col = "NroFacExenta"
                    Case 52
                        Col = "NroGuia"
                    Case 61
                        Col = "NroNc"
                End Select
                Dim sql = "SELECT TOP 1 " & Col & " AS DTE FROM CONFIGUR order by " & Col & " DESC"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    While reader.Read
                        Nro = reader("DTE") + 1

                        Return Format(CType(reader("DTE") + 1, Integer), "0000000000")
                    End While
                End If
            End Using
            Return ""
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "ObtenerNroDTE")
            Return ""
        End Try  
    End Function
    
    Public Function BuscarEnParamBasicos(column As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT {column} FROM ParamBasicos"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            If reader.HasRows Then
                While reader.Read
                    Return reader(column)
                End While
            Else
                Return "no_data"
            End If
            Return "error"
        End Using
    End Function
    Public Function GetCafXml(ByRef Tpdoc As String,ByRef NroDoc As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM caf WHERE tpdoc='{Tpdoc}' AND fdesde <= '{NroDoc}' AND fhasta >= '{NroDoc}'"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            If reader.HasRows Then
                Return reader("CafXml")
            Else
                Return "no_data"
            End If
        End Using
    End Function

    Public Function ValidarCaf(ByRef Tpdoc As String,ByRef NroDoc As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM caf WHERE tpdoc='{Tpdoc}' AND fdesde <= '{NroDoc}' AND fhasta >= '{NroDoc}'"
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
    Public Function GeneraTED(ByRef NroDoc As String,ByRef TipoDoc As String,ByRef RutCli As String,ByRef Rsocial As String, ByRef Item As String, ByRef Total As String)
        If ValidarCaf(TipoDoc,NroDoc) Then
            Dim rutEmisor As String = BuscarEnParamBasicos("Rut") & "-" & BuscarEnParamBasicos("Dv")
            Dim folio As String = NroDoc
            Dim rutReceptor As String = RutCli
            Dim rSocialReceptor As String = Rsocial
            Dim monto As String = Format(Total, "0")
            Dim caf As String = GetCafXml(TipoDoc,NroDoc)

            Dim obj As New CrearTed
            Dim TED = obj.Generar(rutEmisor, TipoDoc, folio, rutReceptor, rSocialReceptor, monto, item, caf)
            Return TED
        Else
            Return ""
        End If
    End Function

    Public Function EjecutarSQL(ByRef Sql As String)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                mycon.Close()
            End Using
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "FunctionesDTE", "EjecutarSQL")
            Return False
        End Try
    End Function
    Public Function GuardarInsumos(codigo,NroFact,TpDoc,PrecioPromo,Cantidad)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"SELECT * from compuesto WHERE codigo = {codigo}"
                Dim CodArti As Integer
                Dim InsumoCantidad As Double
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    CodArti = reader("CodArti")
                    InsumoCantidad = Cantidad * cdbl(reader("Cantidad"))
                    Dim arrArticulo = ObtenerInfoDeArticulo(CodArti) 'se obtiene los sgtes. campos arr(0 = esExento, 1 = codImp1, 2 = codImp2, 3 = codImp3)
                    Dim CodBodega As Integer = 1 ' Hacer funcion para obtener bodega segun caja
                    If Not ActualizarInventario(CodArti,InsumoCantidad,True,CodBodega,"V",STR(arrArticulo(5)),arrArticulo(4)) Then
                        RegistrarLog("Hay problemas para guardar Inventario", "FuncionesDTE", "GuardarInsumos")
                    End If
                End While
            End Using
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "GuardarInsumos")
            Return False
        End Try
        
    End Function
    Public Function ObtenerInfoDeArticulo(codigo)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT Exento,CodPorImp1,CodPorImp2,CodPorImp3,PVenta,Costo,ArtComp FROM Articulos WHERE CodArti = {codigo}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            Dim arr(7)
            Dim codImp1 As String
            Dim codImp2 As String
            Dim codImp3 As String
            Dim esExento = False
            Dim valor As String
            While reader.Read
                If reader("Exento") = "S" Then
                    esExento = True
                    codImp1 = ""
                    codImp2 = ""
                    codImp3 = ""
                Else
                    esExento = False
                    codImp1 = reader("CodPorImp1")
                    valor = If(IsDBNull(reader("CodPorImp2")), "", reader("CodPorImp2").ToString())
                    If valor.Trim() = "" Then
                        codImp2 = 0
                    Else
                        codImp2 = reader("CodPorImp2")
                    End If
                    valor = If(IsDBNull(reader("CodPorImp3")), "", reader("CodPorImp3").ToString())
                    If valor.Trim() = "" Then
                        codImp3 = 0
                    Else
                        codImp3 = reader("CodPorImp3")
                    End If
                End If
                arr(0) = esExento
                arr(1) = codImp1
                arr(2) = codImp2
                arr(3) = codImp3
                arr(4) = reader("PVenta")
                arr(5) = reader("Costo")
                arr(6) = reader("ArtComp")
            End While
            Return arr
        End Using
    End Function
    Public Function GuardarPromos(CodArti,NroFact,TpDoc,PrecioPromo,Cantidad,CodPromo)
        Try
            Dim Sql2 As String = ""
            Dim arrArticulo = ObtenerInfoDeArticulo(CodArti) 'se obtiene los sgtes. campos arr(0 = esExento, 1 = codImp1, 2 = codImp2, 3 = codImp3)

            Sql2 = "INSERT INTO [dbo].[DetPromociones]([NroFact],[Tpdoc],[CodPromo],[CodArti],[PrecioPromo],[PrecioArt],[CostoArt],[Cantidad],[Fecha],[Caja]) VALUES (" & NroFact & " ," & TpDoc & " ," & CodPromo & " ," & CodArti & "," & PrecioPromo & "," & arrArticulo(4) & "," & STR(arrArticulo(5)) & " ," & Cantidad & " ," & SQL_CONVERT(Date.Now.ToString("yyyy-MM-dd")) & "," & Gl_Caja & ")"
            Ejecutar_Sql(Sql2)

            If arrArticulo(6) = "S" Then
                'Es compuesto, guardar insumos
                GuardarInsumos(CodArti, NroFact, TpDoc, PrecioPromo, Cantidad)
            End If
            Dim CodBodega As Integer = 1 ' Hacer funcion para obtener bodega segun caja
            If Not ActualizarInventario(CodArti,Cantidad,True,CodBodega,"V",STR(arrArticulo(5)),arrArticulo(4)) Then
                RegistrarLog("Hay problemas para guardar Inventario", "FuncionesDTE", "GuardarPromos")
            End If
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "GuardarPromos")
            Return False
        End Try
        
    End Function

    Public Function RegistrarDTE(NroDoc, ted,Tpdoc,Cpago,Fpago,RutCli,PAGOEFECTIVO,TOTALNETO,TOTALIVAMONTO,TOTALAPAGAR,VENDEDOR,FechaEmi,FechaVen,Hora,Exento)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim monto_iva = TOTALIVAMONTO
                Dim rut_cliente = "0"
                If Tpdoc = 33 Or Tpdoc = 34 Or Tpdoc = 52 Then
                    rut_cliente = If(RutCli <> "", RutCli, "0")
                    rut_cliente = QuitarGuionYDV(rut_cliente)
                End If
                Dim efectivo = 0
                Dim vuelto = 0
                If Fpago = 1 Then 'Pago en efectivo
                    vuelto = PAGOEFECTIVO - TOTALAPAGAR
                End If
                Dim Cancelado As Integer = 0
                Dim CondPago As String = ""
                Dim sql = ""

                Dim NSucCli As String = 999
                Dim Propia As Integer = 1
                Dim MontoEnPalabras As String = UCase(NumeroEnPalabras(TOTALAPAGAR)) & " PESOS"

                Dim Neto As Integer = 0
                'pasar a integer el valor de LblTotalBase.Text
                Neto = CInt(TOTALNETO)

                If Tpdoc = 33 Or Tpdoc = 34 then
                    sql = "INSERT INTO [dbo].[EncFactura]([NroFact],[RutCli],[ocompra],[GDesp],[CPago],[FechaEmi],[FechaVen],[CodCajero],[Base],"
                    sql = sql + "[Descto],[Flete],[Recargo],[Neto],[Total],[Observ],[MEscrito],[Nula],[FechaPag],[Pagada],[NroDoc],[bncCodigo],"
                    sql = sql + "[Vendedor],[CodImp1],[MontoImp1],[CodImp2],[MontoImp2],[CodImp3],[MontoImp3],[CodImp4],[MontoImp4],[CodImp5],"
                    sql = sql + "[MontoImp5],[CodImp6],[MontoImp6],[TpDoc],[NSucCli],[FEP],[IE],[Turno],[Patente],[Tipo_V],[Propia],"
                    sql = sql + "[Inventario],[Estacion],[Emitida],[NewReg],[FechaTurno],[CCosto],[Bodega],[Isla],[ted],[accion],[EstadoEnvi],"
                    sql = sql + "[FPago],[Exento]) VALUES ("
                    sql = sql + $"{NroDoc}," 'NroFact
                    sql = sql + $"{rut_cliente}," 'RutCli
                    sql = sql + $"'  /  /    '," 'ocompra
                    sql = sql + $"''," 'GDesp
                    sql = sql + $"{Cpago}," 'RutCli
                    sql = sql + $"{SQL_CONVERT(FechaEmi)}," 'FechaEmi
                    sql = sql + $"{SQL_CONVERT(FechaVen)}," 'FechaVen
                    sql = sql + $"'{Gl_Caja}'," 'CodCajero
                    sql = sql + $"'{Neto}'," 'Base
                    sql = sql + $"0," 'Descto
                    sql = sql + $"0," 'Flete
                    sql = sql + $"0," 'Recargo
                    sql = sql + $"'{Neto}'," 'Neto
                    sql = sql + $"{TOTALAPAGAR}," 'Total
                    sql = sql + $"''," 'Observ
                    sql = sql + $"'{MontoEnPalabras}'," 'MEscrito
                    sql = sql + $"0," 'Nula
                    sql = sql + $"NULL," 'FechaPag
                    sql = sql + $"NULL," 'Pagada
                    sql = sql + $"NULL," 'NroDoc
                    sql = sql + $"NULL," 'bncCodigo
                    sql = sql + $"{VENDEDOR}," 'Vendedor
                    sql = sql + $"'IVA'," 'CodImp1
                    sql = sql + $"'{monto_iva}'," 'MontoImp1
                    sql = sql + $"''," 'CodImp2
                    sql = sql + $"0," 'MontoImp2
                    sql = sql + $"''," 'CodImp3
                    sql = sql + $"0," 'MontoImp3
                    sql = sql + $"''," 'CodImp4
                    sql = sql + $"0," 'MontoImp4
                    sql = sql + $"''," 'CodImp5
                    sql = sql + $"0," 'MontoImp5
                    sql = sql + $"''," 'CodImp6
                    sql = sql + $"0," 'MontoImp6
                    sql = sql + $"{Tpdoc}," 'tpdoc
                    sql = sql + $"'{NSucCli}'," 'NSucCli
                    sql = sql + $"0," 'FEP
                    sql = sql + $"'0'," 'IE
                    sql = sql + $"'{GL_TURNO}'," 'Turno
                    sql = sql + $"''," 'Patente
                    sql = sql + $"'S/V'," 'Tipo_V
                    sql = sql + $"'{Propia}'," 'Propia
                    sql = sql + $"1," 'Inventario
                    sql = sql + $"'{Gl_Sucursal}'," 'Estacion
                    sql = sql + $"1," 'Emitida
                    sql = sql + $"1," 'NewReg
                    Dim fechaTurnoDate As String = " CONVERT(datetime, '" & cdate(Gl_FechaTurno).ToString("yyyy-MM-dd") & "', 120) "

                    sql = sql + $"{fechaTurnoDate}," 'FechaTurno
                    sql = sql + $"NULL," 'CCosto
                    sql = sql + $"1," 'Bodega
                    sql = sql + $"0," 'Isla
                    sql = sql + $"'{ted}'," 'ted
                    sql = sql + $"1," 'accion
                    sql = sql + $"1," 'EstadoEnvi
                    sql = sql + $"{Fpago}," 'FPago
                    sql = sql + $"{Exento})" 'Exento
                End If
                If Tpdoc = 52 then
                    Dim Pagado As Integer = 0
                    If Cpago = 1 Then
                        Pagado = 1
                    End If
                    sql = "INSERT INTO [dbo].[EncDespacho]([NroFact],[RutCli],[ocompra],[GDesp],[CPago],[FechaEmi],[FechaVen],[CodCajero],[Base]"
                    sql = sql + ",[Descto],[Flete],[Recargo],[Neto],[Total],[Observ],[MEscrito],[Nula],[FechaPag],[Pagada],[NroDoc],[bncCodigo],"
                    sql = sql + "[Vendedor],[CodImp1],[MontoImp1],[CodImp2],[MontoImp2],[CodImp3],[MontoImp3],[CodImp4],[MontoImp4],[CodImp5],[MontoImp5]"
                    sql = sql + ",[CodImp6],[MontoImp6],[TpDoc],[Facturada],[NSucCli],[FEP],[IE],[Turno],[Patente],[Tipo_V],[Propia],[selecion],[Estacion]"
                    sql = sql + ",[Emitida],[NewReg],[FechaTurno],[CCosto],[Bodega],[Isla],[vuelta],[ted],[accion],[EstadoEnvi],[FPago],[Exento]) VALUES("
                    sql = sql + $"{NroDoc}," 'NroFact
                    sql = sql + $"{rut_cliente}," 'RutCli
                    sql = sql + $"'  /  /    '," 'ocompra
                    sql = sql + $"''," 'GDesp
                    sql = sql + $"{Cpago}," 'RutCli
                    sql = sql + $"{SQL_CONVERT(FechaEmi)}," 'FechaEmi
                    sql = sql + $"{SQL_CONVERT(FechaVen)}," 'FechaVen
                    sql = sql + $"'{Gl_Caja}'," 'CodCajero
                    sql = sql + $"'{Neto}'," 'Base
                    sql = sql + $"0," 'Descto
                    sql = sql + $"0," 'Flete
                    sql = sql + $"0," 'Recargo
                    sql = sql + $"'{Neto}'," 'Neto
                    sql = sql + $"{TOTALAPAGAR}," 'Total
                    sql = sql + $"''," 'Observ
                    sql = sql + $"'{MontoEnPalabras}'," 'MEscrito
                    sql = sql + $"0," 'Nula
                    sql = sql + $"NULL," 'FechaPag
                    sql = sql + $"{Pagado}," 'Pagada
                    sql = sql + $"NULL," 'NroDoc
                    sql = sql + $"NULL," 'bncCodigo
                    sql = sql + $"{VENDEDOR}," 'Vendedor
                    sql = sql + $"'IVA'," 'CodImp1
                    sql = sql + $"'{monto_iva}'," 'MontoImp1
                    sql = sql + $"''," 'CodImp2
                    sql = sql + $"0," 'MontoImp2
                    sql = sql + $"''," 'CodImp3
                    sql = sql + $"0," 'MontoImp3
                    sql = sql + $"''," 'CodImp4
                    sql = sql + $"0," 'MontoImp4
                    sql = sql + $"''," 'CodImp5
                    sql = sql + $"0," 'MontoImp5
                    sql = sql + $"''," 'CodImp6
                    sql = sql + $"0," 'MontoImp6
                    sql = sql + $"{Tpdoc}," 'tpdoc
                    sql = sql + $"0," 'Facturada
                    sql = sql + $"'{NSucCli}'," 'NSucCli
                    sql = sql + $"0," 'FEP
                    sql = sql + $"0," 'IE
                    sql = sql + $"'{GL_TURNO}'," 'Turno
                    sql = sql + $"''," 'Patente
                    sql = sql + $"'S/V'," 'Tipo_V
                    sql = sql + $"'{Propia}'," 'Propia
                    sql = sql + $"1," 'selecion
                    sql = sql + $"'{Gl_Sucursal}'," 'Estacion
                    sql = sql + $"1," 'Emitida
                    sql = sql + $"1," 'NewReg
                    Dim fechaTurnoDate As String = " CONVERT(datetime, '" & cdate(Gl_FechaTurno).ToString("yyyy-MM-dd") & "', 120) "

                    sql = sql + $"{fechaTurnoDate}," 'FechaTurno
                    sql = sql + $"NULL," 'CCosto
                    sql = sql + $"1," 'Bodega
                    sql = sql + $"0," 'Isla
                    sql = sql + $"0," 'vuelta
                    sql = sql + $"'{ted}'," 'ted
                    sql = sql + $"1," 'accion
                    sql = sql + $"1," 'EstadoEnvi
                    sql = sql + $"{Fpago}," 'FPago
                    sql = sql + $"{Exento})" 'Exento
                End If
                'RegistrarLog(sql, "Caja", "RegistrarBoleta")
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "RegistrarDTE")
            Return False
        End Try
    End Function
    Public Function RegistrarDetalleDTE(NroDoc, Tpdoc, index,DataGrid,IVA)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim CodPromocion = ""
            Dim CodArticulo = "NULL"
            Dim Unitario = DataGrid.Rows(index).Cells("preciounidad").Value
            Dim Cantidad = DataGrid.Rows(index).Cells("cantidad").Value
            Dim TotReal = DataGrid.Rows(index).Cells("total").Value
            Dim MontoIva = DataGrid.Rows(index).Cells("totaliva").Value
            Dim espromo = DataGrid.Rows(index).Cells("espromo").Value
            Dim ProdPromos = DataGrid.Rows(index).Cells("ProdPromos").Value

            Dim um = DataGrid.Rows(index).Cells("um").Value
            Dim CodDepto = DataGrid.Rows(index).Cells("coddepto").Value
            Dim Costo = 0
            Dim valor As Object = DataGrid.Rows(index).Cells("costo").Value
            If Not IsDBNull(valor) AndAlso valor IsNot Nothing Then
                 costo = Convert.ToDecimal(valor)

                If (DataGrid.Rows(index).Cells("costo").Value > 0) Then
                    Costo = DataGrid.Rows(index).Cells("costo").Value
                Else
                    Costo = 0
                End If
            Else
                Costo = 0
            End If
            Dim CodImp1 = DataGrid.Rows(index).Cells("codImp1").Value
            Dim CodImp2 = DataGrid.Rows(index).Cells("codImp2").Value
            Dim CodImp3 = DataGrid.Rows(index).Cells("codImp3").Value
            Dim Exento = DataGrid.Rows(index).Cells("exento").Value


            If espromo Then
                CodPromocion = DataGrid.Rows(index).Cells("idproducto").Value
                CodArticulo = CodPromocion
            Else
                CodArticulo = DataGrid.Rows(index).Cells("idproducto").Value
            End If

            Dim MontoNeto = TotReal - MontoIva
            Dim TasaIva = IVA
            Dim MontoExento = 0
            Dim PrecioUnitario As Double = Math.Round(Unitario / (1 + (TasaIva/100)),5)

            If Exento = "S" Then
                MontoNeto = 0
                TasaIva = 0
                MontoIva = 0
                MontoExento = TotReal
                PrecioUnitario = Math.Round(Unitario,5)
            End If

            Dim sql As String = ""
            Try
                If Tpdoc = 33 Or Tpdoc = 34 Then
                    sql = "INSERT INTO [dbo].[DetFactura]([NroFact],[Item],[CodArticulo],[CodBarra],[Cantidad],[Unitario],[TotCDesc],[Desc],
                            [TotImp],[tp],[TotBruto],[Pbruto],[FEP],[IE],[tpdoc],[CodImp],[MontoImp],[MontoNeto],[MontoExento],[TasaIva],
                            [MontoIva],[espromo],[idpromo])
                            VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)"
                ElseIf Tpdoc = 52 Then
                    sql = "INSERT INTO [dbo].[DetDespacho]([NroFact],[Item],[CodArticulo],[CodBarra],[Cantidad],[Unitario],[TotCDesc],[Desc],
                            [TotImp],[tp],[TotBruto],[Pbruto],[FEP],[IE],[tpdoc],[CodImp],[MontoImp],[MontoNeto],[MontoExento],[TasaIva],
                            [MontoIva],[espromo],[idpromo])
                            VALUES (?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)"
                End If

                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.AddWithValue("@NroFact", NroDoc)
                    cmd.Parameters.AddWithValue("@Item", index + 1)
                    cmd.Parameters.AddWithValue("@CodArticulo", CodArticulo)
                    cmd.Parameters.AddWithValue("@CodBarra", 0)
                    cmd.Parameters.AddWithValue("@Cantidad", Cantidad)
                    cmd.Parameters.AddWithValue("@Unitario", PrecioUnitario)
                    cmd.Parameters.AddWithValue("@TotCDesc", Math.Round(MontoNeto, 0))
                    cmd.Parameters.AddWithValue("@Desc", 0)
                    cmd.Parameters.AddWithValue("@TotImp", Math.Round(MontoIva, 0))
                    cmd.Parameters.AddWithValue("@tp", 1)
                    cmd.Parameters.AddWithValue("@TotBruto", TotReal)
                    cmd.Parameters.AddWithValue("@Pbruto", Unitario)
                    cmd.Parameters.AddWithValue("@FEP", 0)
                    cmd.Parameters.AddWithValue("@IE", 0)
                    cmd.Parameters.AddWithValue("@tpdoc", Tpdoc)
                    cmd.Parameters.AddWithValue("@CodImp", 0)
                    cmd.Parameters.AddWithValue("@MontoImp", 0)
                    cmd.Parameters.AddWithValue("@MontoNeto", MontoNeto)
                    cmd.Parameters.AddWithValue("@MontoExento", MontoExento)
                    cmd.Parameters.AddWithValue("@TasaIva", TasaIva)
                    cmd.Parameters.AddWithValue("@MontoIva", MontoIva)
                    cmd.Parameters.AddWithValue("@espromo", espromo)

                    If espromo Then
                        CodPromocion = CodPromocion.Replace("999000", "")
                    End If
                    'cmd.Parameters.AddWithValue("@idpromo", )
                    'cmd.Parameters.Add("@idpromo", OdbcType.Int).Value = If(String.IsNullOrEmpty(CodPromocion), DBNull.Value, CodPromocion)
                    Dim promoId As Object
                    If String.IsNullOrEmpty(CodPromocion) Then
                        promoId = DBNull.Value
                    Else
                        promoId = Convert.ToInt32(CodPromocion)
                    End If

                    cmd.Parameters.Add("@idpromo", OdbcType.Int).Value = promoId

                    mycon.Open()
                    cmd.ExecuteNonQuery()
                End Using
                'If Tpdoc = 33 Or Tpdoc = 34 Then
                '    sql = "INSERT INTO [dbo].[DetFactura]([NroFact],[Item],[CodArticulo],[CodBarra],[Cantidad],[Unitario],[TotCDesc],[Desc],"
                '    sql = sql + "[TotImp],[tp],[TotBruto],[Pbruto],[FEP],[IE],[tpdoc],[CodImp],[MontoImp],[MontoNeto],[MontoExento],[TasaIva]"
                '    sql = sql + ",[MontoIva], [espromo], [idpromo])VALUES("
                '    sql = sql + $"'{NroDoc}'," 'NroFact
                '    sql = sql + $"'{index + 1}'," 'Item
                '    sql = sql + $"{CodArticulo}," 'CodArticulo
                '    sql = sql + $"0," 'CodBarra
                '    sql = sql + $"'{Cantidad}'," 'Cantidad
                '    sql = sql + $"'{Str(PrecioUnitario)}'," 'Unitario
                '    sql = sql + $"{Math.Round(MontoNeto,0)}," 'TotCDesc
                '    sql = sql + $"0," 'Desc
                '    sql = sql + $"{Math.Round(MontoIva,0)}," 'TotImp
                '    sql = sql + $"1," 'tp
                '    sql = sql + $"'{TotReal}'," 'TotBruto
                '    sql = sql + $"'{Unitario}'," 'Pbruto
                '    sql = sql + $"0," 'FEP
                '    sql = sql + $"0," 'IE
                '    sql = sql + $"{Tpdoc}," 'tpdoc
                '    sql = sql + $"0," 'CodImp
                '    sql = sql + $"0," 'MontoImp
                '    sql = sql + $"'{Str(MontoNeto)}'," 'MontoNeto
                '    sql = sql + $"'{Str(MontoExento)}'," 'MontoExento
                '    sql = sql + $"'{Str(TasaIva)}'," 'TasaIVA
                '    sql = sql + $"'{Str(MontoIva)}'," 'MontoIVA
                '    sql = sql + $"{espromo}," 'espromo
                '     If (espromo) Then
                '        'Quitar "999000" de el codigo de promocion
                '        CodPromocion = CodPromocion.Replace("999000", "")
                '    End If
                '    sql = sql + $"{CodPromocion}" 'CodPromocion
                '    sql = sql + $")"
                'End If

                'If Tpdoc = 52 Then
                '    sql = "INSERT INTO [dbo].[DetDespacho]([NroFact],[Item],[CodArticulo],[CodBarra],[Cantidad],[Unitario],[TotCDesc],[Desc]"
                '    sql = sql + ",[TotImp],[Tp],[TotBruto],[Pbruto],[FEP],[IE],[tpdoc],[CodImp],[MontoImp],[MontoNeto],[MontoExento],[TasaIva]"
                '    sql = sql + ",[MontoIva], [espromo], [idpromo]) VALUES ("
                '    sql = sql + $"'{NroDoc}'," 'NroFact
                '    sql = sql + $"'{index + 1}'," 'Item
                '    sql = sql + $"{CodArticulo}," 'CodArticulo
                '    sql = sql + $"0," 'CodBarra
                '    sql = sql + $"'{Cantidad}'," 'Cantidad
                '    sql = sql + $"'{Str(PrecioUnitario)}'," 'Unitario
                '    sql = sql + $"{MontoNeto}," 'TotCDesc
                '    sql = sql + $"0," 'Desc
                '    sql = sql + $"{MontoIva}," 'TotImp
                '    sql = sql + $"1," 'tp
                '    sql = sql + $"'{TotReal}'," 'TotBruto
                '    sql = sql + $"'{Unitario}'," 'Pbruto
                '    sql = sql + $"0," 'FEP
                '    sql = sql + $"0," 'IE
                '    sql = sql + $"{Tpdoc}," 'tpdoc
                '    sql = sql + $"0," 'CodImp
                '    sql = sql + $"0," 'MontoImp
                '    sql = sql + $"{MontoNeto}," 'MontoNeto
                '    sql = sql + $"{MontoExento}," 'MontoExento
                '    sql = sql + $"{TasaIva}," 'TasaIVA
                '    sql = sql + $"{MontoIva}," 'MontoIVA
                '    sql = sql + $"{espromo}," 'espromo
                '    If (espromo) Then
                '        'Quitar "999000" de el codigo de promocion
                '        CodPromocion = CodPromocion.Replace("999000", "")
                '    End If
                '    sql = sql + $"{CodPromocion}" 'CodPromocion
                '    sql = sql + $")"
                'End If

                'mycon.Open()
                'Dim cmd As New OdbcCommand(sql, mycon)
                'cmd.ExecuteNonQuery()

                'Guardar Registro si es promo
                If espromo Then
                    'Dividir promos
                    'Quitar ultimo ; de ProdPromos
                    Dim Promos As String = ProdPromos.ToString 
                    Promos = Promos.ToString.remove(Promos.ToString.Length - 1)
                    Dim ListadoPromos As String() = Promos.Split(";"c)

                    'Diccionario para acumular cantidades
                    Dim acumulador As New Dictionary(Of String, Integer)

                    For Each promo As String In ListadoPromos
                        If promo.Trim() <> "" Then
                            Dim partes As String() = promo.Split(","c)

                            For Each part As String In partes
                                Dim codigo As String = part.Trim()

                                If codigo <> "" Then
                                    'Si ya existe, sumamos 1; si no, lo agregamos
                                    If acumulador.ContainsKey(codigo) Then
                                        acumulador(codigo) += 1
                                    Else
                                        acumulador(codigo) = 1
                                    End If
                                End If
                            Next
                        End If
                    Next

                    'Ahora guardamos con la cantidad acumulada
                    For Each kvp As KeyValuePair(Of String, Integer) In acumulador
                        GuardarPromos(kvp.Key, NroDoc, Tpdoc, Unitario, kvp.Value,CodPromocion)
                    Next
                    'GuardarPromos(CodPromocion,NroDoc,TpDoc,Unitario,Cantidad)
                Else
                    'Guardar Inventario
                    Dim CodBodega As Integer = 1 ' Hacer funcion para obtener bodega segun caja
                    If Not ActualizarInventario(CodArticulo,Cantidad,True,CodBodega,"V",Costo,Math.Round(MontoNeto, 0)) Then
                        RegistrarLog("Hay problemas para guardar Inventario", "FuncionesDTE", "RegistrarDetalleDTE")
                    End If
                    'Guardar Insumos
                    GuardarInsumos(CodArticulo,NroDoc,TpDoc,Unitario,Cantidad)
                    
                End If
                
                

                Return True
            Catch ex As Exception
                RegistrarLog(ex.Message, "FuncionesDTE", "RegistrarDetalleDTE")
                Return False
            End Try
        End Using
    End Function
    Public Sub AgregarProductosCarrito(idProducto As Object, Cant As Integer,DgvPdctosAgregados As DataGridView, Optional promo As Boolean = False, Optional artiPromo As String = "", Optional owner As Form = Nothing)
        Try
            ' --- VALIDACIÓN INICIAL ---
            Dim idProdInt As Integer
            If Not Integer.TryParse(idProducto.ToString(), idProdInt) Then Return

            ' --- DETECCIÓN DE PROMOCIONES ---
            'If DgvPdctosAgregados.RowCount > 0 Then
            '    If ProcesarPromociones(idProdInt, Cant, promo,DgvPdctosAgregados,owner) Then Return
            'End If

            ' --- ACTUALIZAR SI YA EXISTE EN EL CARRITO ---
            Dim ActualizaProducto = ActualizarProductoExistente(idProdInt, Cant, promo, artiPromo,DgvPdctosAgregados,owner)
            If ActualizaProducto Then Exit Sub

            ' --- AGREGAR NUEVO PRODUCTO ---
            If promo Then
                If artiPromo= "" then
                    Dim dtProductosOpcionales = ObtenerProductosNoBaseDePromo(idProdInt)
                    If dtProductosOpcionales.count > 1 Then
                        Dim a As New SeleccionarArtiPromo(dtProductosOpcionales)
                        a.StartPosition = FormStartPosition.CenterParent

                        If a.ShowDialog(owner) = DialogResult.OK Then
                            artiPromo = BuscaBasicos("idproducto", "productos_promociones", "where base = 1 and idPromocion=" & idProdInt) & "," & a.LblSeleccionado.Text & ";"
                        Else
                            Exit Sub
                        End If
                    Else
                        artiPromo = BuscaBasicos("idproducto", "productos_promociones", "where base = 1 and idPromocion=" & idProdInt) & "," & dtProductosOpcionales(0).ToString() & ";"

                    End If
                End If
                AgregarNuevaPromo(idProdInt, Cant, artiPromo,DgvPdctosAgregados)
            Else
                AgregarNuevoArticulo(idProdInt, Cant,DgvPdctosAgregados,owner)
            End If

            

        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "AgregarProductosCarrito")
        End Try
    End Sub
    Public Function ProcesarPromociones(idProdInt As Integer, Cant As Integer, promo As Boolean,DgvPdctosAgregados As DataGridView, Optional owner As Form = Nothing) As Boolean
        Try
            Dim productoPromociones As String = ""
            Dim indexPromoAgregar As Integer = 0
            Dim numeroPromos As Integer = 0
            Dim promosEncontradas As New List(Of Integer)
            Dim dtPromos As DataTable
            Dim ProductosOpcionales As String = ""
            If promo Then
                dtPromos = ObtenerProductosDePromo(idProdInt, True)
            else
                ' Obtener promociones asociadas al producto
                dtPromos = ObtenerPromosDelProducto(idProdInt)
                If dtPromos.Rows.Count = 0 Then Return False
            End If
            For Each promoRow As DataRow In dtPromos.Rows
                Dim idPromocion As Integer = CInt(promoRow("idPromocion"))
                Dim productoEsBase As Boolean = (CInt(promoRow("base")) = 1)

                If productoEsBase Then
                    ' Buscar productos opcionales de la promo
                    Dim dtOpcionales As DataTable = ObtenerProductosDePromo(idPromocion, False)
                    Dim hayOpcionalesEnCarrito As Boolean = False
                    
                    If dtOpcionales IsNot Nothing AndAlso dtOpcionales.Rows.Count > 0 Then
                        ' Solo agregar los opcionales que ya están en el carrito
                        For Each opcionalRow As DataRow In dtOpcionales.Rows
                            Dim idOpcional As String = opcionalRow("idProducto").ToString()
                            For Each row As DataGridViewRow In DgvPdctosAgregados.Rows
                                If row.Cells("idproducto").Value.ToString() = idOpcional Then
                                    ProductosOpcionales &= idOpcional & ","
                                    hayOpcionalesEnCarrito = True
                                End If
                            Next
                        Next
                    End If

                    ' 🚨 Validación: si no hay opcionales en el carrito, salir
                    If Not hayOpcionalesEnCarrito Then Continue For

                    ' Armar cadena final con base + opcionales
                    ProductosOpcionales = ProductosOpcionales.TrimEnd(","c)
                    productoPromociones = productoPromociones & idProdInt & "," & ProductosOpcionales & ";"
                    ProductosOpcionales = ""
                    ' Registrar la promo encontrada
                    indexPromoAgregar = idPromocion
                    If Not promosEncontradas.Contains(indexPromoAgregar) Then
                        numeroPromos += 1
                        promosEncontradas.Add(indexPromoAgregar)
                    End If

                Else
                    ' Si NO es base, revisar si en el carrito ya existe el base de esta promo
                    Dim dtBase As DataTable = ObtenerProductosDePromo(idPromocion, True)
                    If dtBase IsNot Nothing AndAlso dtBase.Rows.Count > 0 Then
                        Dim idBase As String = dtBase.Rows(0)("idProducto").ToString()

                        For Each row As DataGridViewRow In DgvPdctosAgregados.Rows
                            If row.Cells("idproducto").Value.ToString() = idBase Then
                                productoPromociones &= idProdInt & ","
                                indexPromoAgregar = idPromocion
                                If Not promosEncontradas.Contains(indexPromoAgregar) Then
                                    numeroPromos += 1
                                    promosEncontradas.Add(indexPromoAgregar)
                                End If
                                Exit For
                            End If
                        Next

                        If numeroPromos > 0 Then
                            productoPromociones = productoPromociones.TrimEnd(","c)
                            productoPromociones = idBase & "," & productoPromociones & ";"
                        End If
                    End If
                End If
            Next
            
            ' Si encontramos promos
            If indexPromoAgregar <> 0 Then
                If numeroPromos > 1 Then
                    ' Mostrar selección de promo
                    Dim arr As New ArrayList(promosEncontradas)
                    SeleccionarPromo.AlPromos = arr
                    SeleccionarPromo.ProdPromos = productoPromociones
                    SeleccionarPromo.ShowDialog()
                    Return True
                Else
                    Dim productoFinal As String = ProcesarUnicaPromo(productoPromociones, indexPromoAgregar, Cant,DgvPdctosAgregados,owner)

                    If String.IsNullOrEmpty(productoFinal) Then
                        Return False
                    End If

                    ' Reingresar con la promo seleccionada

                    AgregarProductosCarrito(indexPromoAgregar, Cant,DgvPdctosAgregados, True, productoFinal,owner)
                    Return True
                End If
            End If

            Return False
        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "ProcesarPromociones")
            Return False
        End Try
    End Function
    Public Function ActualizarProductoExistente(idProdInt As Integer, Cant As Integer, promo As Boolean, artiPromo As String,DgvPdctosAgregados As DataGridView, Optional owner As Form = Nothing) As Boolean
        For Each row As DataGridViewRow In DgvPdctosAgregados.Rows
            Dim existe As Boolean = If(promo,
                                       row.Cells("idproducto").Value.ToString() = "999000" & idProdInt.ToString(),
                                       row.Cells("idproducto").Value.ToString() = idProdInt.ToString())

            If existe Then
                Dim cantidad = CInt(row.Cells("cantidad").Value)
                Dim precioxunidad = CDec(row.Cells("preciounidad").Value)
                Dim exento = (row.Cells("exento").Value.ToString() = "S")
                Dim totales = CalcularTotales(precioxunidad, cantidad + Cant, exento)

                


                If promo Then
                    If Cant >= 1 Then
                        If artiPromo = "" Then
                            Dim dtProductosOpcionales = ObtenerProductosNoBaseDePromo(idProdInt)
                            Dim a As New SeleccionarArtiPromo(dtProductosOpcionales)
                            a.StartPosition = FormStartPosition.CenterParent

                            If a.ShowDialog(owner) = DialogResult.OK Then
                                artiPromo = BuscaBasicos("idproducto", "productos_promociones", "where base = 1 and idPromocion=" & idProdInt) & "," & a.LblSeleccionado.Text & ";"
                            Else
                                Return True
                            End If
                        End If
                    Else
                        If artiPromo = "" Then
                            artiPromo = BuscaBasicos("idproducto", "productos_promociones", "where base = 1 and idPromocion=" & idProdInt) & "," & ObtenerProductosNoBaseDePromo(idProdInt)(0).ToString() & ";"
                        End If
                    End If

                End If
                ' Actualizar fila
                row.Cells("cantidad").Value = cantidad + Cant
                row.Cells("total").Value = totales.Total
                row.Cells("totaliva").Value = totales.IVA
                row.Cells("Neto").Value = totales.Neto
                If Cant > 0 Then
                    row.Cells("ProdPromos").Value = row.Cells("ProdPromos").Value & If(promo, artiPromo, "")
                Else
                    'quitar el ultimo ;
                    row.Cells("ProdPromos").Value = row.Cells("ProdPromos").Value.Remove(row.Cells("ProdPromos").Value.Length - 1) ' Quitar el último ';'
                    Dim promos() As String = row.Cells("ProdPromos").Value.Split(";"c)
                    Dim Data As String
                    ' Quitar el último elemento si existe
                    If promos.Length > 0 Then
                        ' Tomar todos menos el último
                        Dim newPromos As String = String.Join(";", promos.Take(promos.Length - 1))
                        newPromos = newPromos & ";"
                        Data = newPromos
                    Else
                        Data = ""
                    End If
                    row.Cells("ProdPromos").Value = Data
                End if
                Return True
            End If
        Next
        Return False
    End Function
    Public function ObtenerProductosNoBaseDePromo(idProducto)
        Try
            Dim Listado As List(Of String) = New List(Of String)
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT idProducto FROM productos_promociones WHERE base=0 and idPromocion=?"
                mycon.Open()
                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.AddWithValue("@id", idProducto)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Listado.Add(reader("idProducto"))
                        End While
                    End Using
                End Using
            End Using
            Return Listado
        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "ObtenerProductosNoBaseDePromo")
            Return ""
        End Try
    End function
    Public Sub AgregarNuevaPromo(idProdInt As Integer, Cant As Integer, artiPromo As String,DgvPdctosAgregados As DataGridView)
        Dim productoPromos As String = artiPromo
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = "SELECT TOP 1 * FROM promociones WHERE id=?"
            mycon.Open()
            Using cmd As New OdbcCommand(sql, mycon)
                cmd.Parameters.AddWithValue("@id", idProdInt)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        AgregarFilaPromo(reader, Cant, productoPromos,DgvPdctosAgregados)
                    End While
                End Using
            End Using
        End Using
    End Sub

    Public Sub AgregarNuevoArticulo(idProdInt As Integer, Cant As Integer,DgvPdctosAgregados As DataGridView,owner As Form)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = "SELECT TOP 1 CodArti,Uni_Medida,Descripcion,Pventa as PRECIO,0 as Descuento," & Str(Cant) & " * Pventa as TOTAL,(" & Str(Cant) & " * PUVentaP) AS NETO,(" & Str(Cant) & " * PUVentaP) * 0.19 AS IVA,CodDepto,Costo,Exento,CodPorImp1,CodPorImp2,CodPorImp3,Pventa FROM Articulos WHERE CodArti=? AND C10='S'"
            mycon.Open()
            Using cmd As New OdbcCommand(sql, mycon)
                cmd.Parameters.AddWithValue("@CodArti", idProdInt)
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        AgregarFilaArticulo(reader, Cant,DgvPdctosAgregados,owner)
                    End While
                End Using
            End Using
        End Using
    End Sub
    Public Sub AgregarFilaPromo(reader As OdbcDataReader, Cant As Integer, productoPromos As String,DgvPdctosAgregados As DataGridView)
        Dim total = CDec(reader("precio")) * Cant
        Dim IVA As String = GetTasaByCod("IVA")
        Dim neto = Math.Round(total / (1 + (IVA / 100)), 0)
        Dim montoIva = total - neto

        DgvPdctosAgregados.Rows.Add(
            "999000" & reader("id"),
            False,
            "X",
            "",
            Cant,
            "",
            reader("nombre").ToString(),
            reader("precio"),
            total,
            montoIva,
            1,
            "UN",
            "888",
            "0",
            "N",
            "IVA",
            "",
            "",
            neto,
            productoPromos
        )
    End Sub
    Public Sub AgregarFilaArticulo(reader As OdbcDataReader, Cant As Integer,DgvPdctosAgregados As DataGridView,owner As Form)
        Try
            Dim precio = CDec(reader("PVenta"))
            Dim exento = (reader("Exento").ToString() = "S")
            Dim totales = CalcularTotales(precio, Cant, exento)
            If owner.Name = "Caja" then
                DgvPdctosAgregados.Rows.Add(
                    reader("CodArti"),
                    CheckState.Unchecked,
                    "X",
                    "",
                    Cant,
                    "",
                    reader("Descripcion").ToString(),
                    precio,
                    precio * Cant,
                    totales.IVA,
                    0,
                    reader("Uni_Medida"),
                    reader("CodDepto"),
                    reader("Costo"),
                    reader("Exento"),
                    reader("CodPorImp1"),
                    reader("CodPorImp2"),
                    reader("CodPorImp3"),
                    totales.Neto,
                    ""
                )
            Else
                DgvPdctosAgregados.Rows.Add(
                    reader("CodArti"),
                    "",
                    "",
                    "",
                    Cant,
                    reader("Uni_Medida"),
                    reader("Descripcion").ToString(),
                    reader("PRECIO"),
                    reader("Descuento").ToString(),
                    reader("TOTAL"),
                    reader("IVA"),
                    0,
                    reader("CodDepto"),
                    reader("Costo"),
                    reader("Exento"),
                    reader("CodPorImp1"),
                    reader("CodPorImp2"),
                    reader("CodPorImp3"),
                    reader("NETO"),
                    ""
                )

            End if
        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "AgregarFilaArticulo")
        End Try
        
    End Sub
     Public Function CalcularTotales(precioUnit As Decimal, cantidad As Integer, exento As Boolean) As (Total As Decimal, Neto As Decimal, IVA As Decimal)
        Dim total = precioUnit * cantidad
        Dim IVA As String = GetTasaByCod("IVA")
        If exento Then
            Return (total, 0, 0)
        Else
            Dim neto = Math.Round(total / (1 + (IVA / 100)), 0)
            Dim ivaMonto = total - neto
            Return (total, neto, ivaMonto)
        End If
    End Function
    Public Function ObtenerPromosDelProducto(idProducto) As DataTable
        If IsNumeric(idProducto) =False Then
            Return New DataTable
        End If
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"SELECT idPromocion,idProducto,base,cantidad FROM productos_promociones pp inner join promociones p on p.id = pp.idPromocion  WHERE idProducto = {idProducto} and activo=1 GROUP BY idPromocion,idProducto,base,cantidad"
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                mycon.Open()
                Dim dt As DataTable = New DataTable
                adapter.Fill(dt)
                Return dt
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "ObtenerPromosDelProducto")
            Return New DataTable
        End Try
    End Function
    Public Function ObtenerProductosDePromo(idPromocion, Optional buscarOpcionales = False) As DataTable
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim base = 0
                base = If(buscarOpcionales = True, 1, 0)

                Dim sql = $"SELECT idProducto, base FROM productos_promociones pp inner join promociones p on p.id = pp.idPromocion "
                sql = sql & $"WHERE idPromocion = {idPromocion} AND base = {base} and activo=1"
                'MsgBox(sql)
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                mycon.Open()
                Dim dt As DataTable = New DataTable
                adapter.Fill(dt)
                Return dt
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "ObtenerProductosDePromo")
            Return New DataTable
        End Try
        
    End Function
    Public Function ProcesarUnicaPromo(productoPromociones As String, indexPromoAgregar As Integer, Cant As Integer,DgvPdctosAgregados As DataGridView, Optional owner As Form = Nothing) As String
        Dim resultado As String = ""

        Dim promos() As String = productoPromociones.Split(";"c)
        If promos.Length = 0 Then Return ""

        ' Tomar todos menos el último (porque suele quedar vacío por el último ;)
        Dim newPromos As String = String.Join(";", promos.Take(promos.Length - 1))
        newPromos = newPromos.Replace(";", ",")

        ' Separar artículos
        Dim arr() As String = newPromos.Split(","c)
        Dim arrLimpio = arr.Where(Function(x) Not String.IsNullOrWhiteSpace(x)).ToList()

        ' --- Obtener artículo base de la promo ---
        Dim artiBaseDt As DataTable = ObtenerProductosDePromo(indexPromoAgregar, True)
        Dim artiBase As String = If(artiBaseDt.Rows.Count > 0, artiBaseDt.Rows(0)("idProducto").ToString(), "")

        ' --- Quitar todos los artículos que sean iguales al base ---
        Dim arrSinBase = arrLimpio.Where(Function(x) x <> artiBase).ToList()

        ' Detectar repetidos
        Dim repetidosList = arrSinBase.GroupBy(Function(x) x).
                                       Where(Function(g) g.Count() > 1).
                                       Select(Function(g) g.Key).ToList()

        ' Únicos = todos menos los repetidos
        Dim unicos = arrSinBase.Except(repetidosList).Distinct().ToArray()
        Dim listaUnicos As New List(Of String)(unicos)

        If unicos.Length > 1 Then
            ' Mostrar selección de opcional
            Dim a As New SeleccionarArtiPromo(listaUnicos)
            a.StartPosition = FormStartPosition.CenterParent
            a.TopMost = True

            If a.ShowDialog(owner) = DialogResult.OK Then
                resultado = artiBase & "," & a.LblSeleccionado.Text & ";"
                ' Quitar producto base y el opcional seleccionado del carrito
                QuitarProductodelCarro(a.LblSeleccionado.Text, Cant,DgvPdctosAgregados)
                QuitarProductodelCarro(artiBase, Cant,DgvPdctosAgregados)
            Else
                Return ""
            End If

        ElseIf unicos.Length = 1 Then
            resultado = artiBase & "," & unicos(0) & ";"
            ' Quitar producto base y el único opcional del carrito
            QuitarProductodelCarro(artiBase, Cant,DgvPdctosAgregados)
            QuitarProductodelCarro(unicos(0), Cant,DgvPdctosAgregados)
        End If

        Return resultado
    End Function
    Public Function QuitarProductodelCarro(CodArti As String, cantidadAEliminar As Integer,DgvPdctosAgregados As DataGridView) As Boolean
        Try
            For Each row As DataGridViewRow In DgvPdctosAgregados.Rows
                If row.Cells("idproducto").Value.ToString() = CodArti Then
                    Dim cantidadActual As Integer = CInt(row.Cells("cantidad").Value)
                    Dim nuevaCantidad As Integer = cantidadActual - cantidadAEliminar

                    If nuevaCantidad > 0 Then
                        ' Actualizar cantidad
                        row.Cells("cantidad").Value = nuevaCantidad

                        ' Recalcular totales
                        Dim precioxunidad As Decimal = CDec(row.Cells("preciounidad").Value)
                        Dim exento As Boolean = (row.Cells("exento").Value.ToString() = "S")
                        Dim totales = CalcularTotales(precioxunidad, nuevaCantidad, exento)

                        row.Cells("total").Value = totales.Total
                        row.Cells("totaliva").Value = totales.IVA
                        row.Cells("Neto").Value = totales.Neto
                    Else
                        ' Si la cantidad llega a 0 o menos, eliminar la fila
                        DgvPdctosAgregados.Rows.Remove(row)
                    End If

                    Exit For
                End If
            Next
            Return True

        Catch ex As Exception
            RegistrarLog(ex.Message, "FuncionesDTE", "QuitarProductodelCarro")
            Return False
        End Try
    End Function
    Public Function QuitarGuionYDV(rut As String) As String
        If String.IsNullOrWhiteSpace(rut) Then Return String.Empty

        ' Eliminar puntos y espacios
        rut = rut.Replace(".", "").Trim()

        ' Buscar posición del guion
        Dim guionIndex As Integer = rut.LastIndexOf("-"c)
        If guionIndex > 0 Then
            Return rut.Substring(0, guionIndex)
        End If

        ' Si no hay guion, asumir que los últimos caracteres son el DV
        If rut.Length > 1 Then
            Return rut.Substring(0, rut.Length - 1)
        End If

        Return rut ' Caso extremo: devolver tal cual
    End Function
    Public Function NumeroEnPalabras(ByVal numero As Long) As String
        Dim unidades() As String = {"", "uno", "dos", "tres", "cuatro", "cinco", "seis", "siete", "ocho", "nueve"}
        Dim especiales() As String = {"diez", "once", "doce", "trece", "catorce", "quince", "dieciséis", "diecisiete", "dieciocho", "diecinueve"}
        Dim decenas() As String = {"", "", "veinte", "treinta", "cuarenta", "cincuenta", "sesenta", "setenta", "ochenta", "noventa"}
        Dim centenas() As String = {"", "ciento", "doscientos", "trescientos", "cuatrocientos", "quinientos", "seiscientos", "setecientos", "ochocientos", "novecientos"}

        If numero = 0 Then Return "cero"
        If numero = 100 Then Return "cien"

        Dim resultado As String = ""

        ' Billones
        If numero >= 1000000000 Then
            resultado &= NumeroEnPalabras(numero \ 1000000000) & " mil millones "
            numero = numero Mod 1000000000
        End If

        ' Millones
        If numero >= 1000000 Then
            Dim millones = numero \ 1000000
            resultado &= If(millones = 1, "un millón ", NumeroEnPalabras(millones) & " millones ")
            numero = numero Mod 1000000
        End If

        ' Miles
        If numero >= 1000 Then
            Dim miles = numero \ 1000
            resultado &= If(miles = 1, "mil ", NumeroEnPalabras(miles) & " mil ")
            numero = numero Mod 1000
        End If

        ' Centenas
        If numero >= 100 Then
            resultado &= centenas(numero \ 100) & " "
            numero = numero Mod 100
        End If

        ' Decenas y unidades
        If numero >= 10 And numero <= 19 Then
            resultado &= especiales(numero - 10)
        ElseIf numero >= 20 Then
            resultado &= decenas(numero \ 10)
            If numero Mod 10 > 0 Then
                resultado &= " y " & unidades(numero Mod 10)
            End If
        ElseIf numero > 0 Then
            resultado &= unidades(numero)
        End If

        Return resultado.Trim()
    End Function
    Public Function DTEExiste(NroFact As String, Tpdoc As String)
        Dim Col As String = ""
        Dim Tabla As String = ""
        Select Case Tpdoc
            Case 39
                Tabla = "EncBoleta"
                Col = "NroFact"
            Case 41
                Tabla = "EncBoleta"
                Col = "NroFact"
            Case 33
                Tabla = "EncFactura"
                Col = "NroFact"
            Case 34
                Tabla = "EncFactura"
                Col = "NroFact"
            Case 52
                Tabla = "EncDespacho"
                Col = "NroFact"
            Case 61
                Tabla = "Enc_Credito"
                Col = "NroCred"
            Case 56
                Tabla = "Enc_Debito"
                Col = "NroDebi"
        End Select
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM {Tabla} WHERE {Col} = {NroFact} and Tpdoc ={Tpdoc}"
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
    Public Function DescontarInventario(ByRef NroFact As String,ByRef Tpdoc As String,ByRef NroCred As String, ByRef TpdocCred As String)
        Try
            Dim CodArticulo As String = ""
            Dim CodPromocion As String = "NULL"
            Dim espromo As Boolean = False
            Dim Cantidad As Integer = 0
            Dim coddepto As String = ""
            Dim pventa As String = ""
            Dim puventap As String = ""
            Dim ArtComp As String = ""
            Dim ProdPromos As String = ""
            Dim Unitario As String = ""
            Dim Costo As Integer = 0
            Dim MontoNeto As Double = 0
            Dim sql = ""
            Select Case Tpdoc
                Case 33
                    sql = "SELECT CASE
                        WHEN d.espromo = 1 THEN promociones.id 
                        ELSE Articulos.CodArti
                    END AS CodArti, d.Cantidad, 
                    CASE
                        WHEN d.espromo = 1 THEN 'UNI'
                        ELSE Articulos.Uni_Medida
                    END AS Uni_Medida, 
                    CASE
                        WHEN d.espromo = 1 THEN promociones.nombre 
                        ELSE Articulos.Descripcion
                        END AS Descripcion, d.Pbruto AS PRECIO, d.[Desc] AS DESCUENTO, d.TotBruto AS TOTAL,d.espromo as ESPROMO,d.idpromo as IDPROMO " &
            ",
					CASE
                        WHEN d.espromo = 1 THEN promociones.precio 
                        ELSE Articulos.PVenta
                        END AS PVenta,	
					CASE
                        WHEN d.espromo = 1 THEN 'N' 
                        ELSE Articulos.Exento
                        END AS Exento,	
					CASE
                        WHEN d.espromo = 1 THEN 888 
                        ELSE Articulos.CodDepto
                        END AS CodDepto,
					CASE
                        WHEN d.espromo = 1 THEN 0 
                        ELSE Articulos.Costo
                        END AS Costo,
					CASE
                        WHEN d.espromo = 1 THEN '' 
                        ELSE Articulos.CodPorImp1
                        END AS CodPorImp1,
					CASE
                        WHEN d.espromo = 1 THEN '' 
                        ELSE Articulos.CodPorImp2
                        END AS CodPorImp2,	 	 	 	 
					CASE
                        WHEN d.espromo = 1 THEN '' 
                        ELSE Articulos.CodPorImp3
                        END AS CodPorImp3, d.TotCDesc as NETO,d.TotImp as IVA " &
                        "FROM DetFactura d " &
                        "LEFT JOIN Articulos ON Articulos.CodArti = d.CodArticulo " &
                        "left join promociones on promociones.id = d.idpromo " &
                        "WHERE d.NroFact = ? and d.Tpdoc=?"
                Case 34
                    sql = "SELECT CASE
                        WHEN d.espromo = 1 THEN promociones.id 
                        ELSE Articulos.CodArti
                    END AS CodArti, d.Cantidad, 
                    CASE
                        WHEN d.espromo = 1 THEN 'UNI'
                        ELSE Articulos.Uni_Medida
                    END AS Uni_Medida, 
                    CASE
                        WHEN d.espromo = 1 THEN promociones.nombre 
                        ELSE Articulos.Descripcion
                        END AS Descripcion, d.Pbruto AS PRECIO, d.[Desc] AS DESCUENTO, d.TotBruto AS TOTAL,d.espromo as ESPROMO,d.idpromo as IDPROMO " &
            ",
					CASE
                        WHEN d.espromo = 1 THEN promociones.precio 
                        ELSE Articulos.PVenta
                        END AS PVenta,	
					CASE
                        WHEN d.espromo = 1 THEN 'N' 
                        ELSE Articulos.Exento
                        END AS Exento,	
					CASE
                        WHEN d.espromo = 1 THEN 888 
                        ELSE Articulos.CodDepto
                        END AS CodDepto,
					CASE
                        WHEN d.espromo = 1 THEN 0 
                        ELSE Articulos.Costo
                        END AS Costo,
					CASE
                        WHEN d.espromo = 1 THEN '' 
                        ELSE Articulos.CodPorImp1
                        END AS CodPorImp1,
					CASE
                        WHEN d.espromo = 1 THEN '' 
                        ELSE Articulos.CodPorImp2
                        END AS CodPorImp2,	 	 	 	 
					CASE
                        WHEN d.espromo = 1 THEN '' 
                        ELSE Articulos.CodPorImp3
                        END AS CodPorImp3, d.TotCDesc as NETO,d.TotImp as IVA " &
                        "FROM DetFactura d " &
                        "LEFT JOIN Articulos ON Articulos.CodArti = d.CodArticulo " &
                        "left join promociones on promociones.id = d.idpromo " &
                        "WHERE d.NroFact = ? and d.Tpdoc=?"
                Case 52
                    sql = "SELECT CASE
                        WHEN d.espromo = 1 THEN promociones.id 
                        ELSE Articulos.CodArti
                    END AS CodArti, d.Cantidad, 
                    CASE
                        WHEN d.espromo = 1 THEN 'UNI'
                        ELSE Articulos.Uni_Medida
                    END AS Uni_Medida, 
                    CASE
                        WHEN d.espromo = 1 THEN promociones.nombre 
                        ELSE Articulos.Descripcion
                        END AS Descripcion, d.Pbruto AS PRECIO, d.[Desc] AS DESCUENTO, d.TotBruto AS TOTAL,d.espromo as ESPROMO,d.idpromo as IDPROMO " &
            ",
					CASE
                        WHEN d.espromo = 1 THEN promociones.precio 
                        ELSE Articulos.PVenta
                        END AS PVenta,	
					CASE
                        WHEN d.espromo = 1 THEN 'N' 
                        ELSE Articulos.Exento
                        END AS Exento,	
					CASE
                        WHEN d.espromo = 1 THEN 888 
                        ELSE Articulos.CodDepto
                        END AS CodDepto,
					CASE
                        WHEN d.espromo = 1 THEN 0 
                        ELSE Articulos.Costo
                        END AS Costo,
					CASE
                        WHEN d.espromo = 1 THEN '' 
                        ELSE Articulos.CodPorImp1
                        END AS CodPorImp1,
					CASE
                        WHEN d.espromo = 1 THEN '' 
                        ELSE Articulos.CodPorImp2
                        END AS CodPorImp2,	 	 	 	 
					CASE
                        WHEN d.espromo = 1 THEN '' 
                        ELSE Articulos.CodPorImp3
                        END AS CodPorImp3, d.TotCDesc as NETO,d.TotImp as IVA " &
                        "FROM DetDespacho d " &
                        "LEFT JOIN Articulos ON Articulos.CodArti = d.CodArticulo " &
                        "left join promociones on promociones.id = d.idpromo " &
                        "WHERE d.NroFact = ? and d.Tpdoc=?"
            End Select
            Using mycon As New OdbcConnection(myStringConnection)
                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.AddWithValue("@NroFact", cint(NroFact))
                    cmd.Parameters.AddWithValue("@Tpdoc", Tpdoc)
                    mycon.Open()
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            CodArticulo = reader("CodArti")
                            Cantidad = reader("Cantidad")
                            coddepto = reader("CodDepto")
                            pventa = reader("PVenta")
                            espromo = reader("Espromo")
                            Unitario = reader("Precio")
                            
                            Costo = IIf(IsDBNull(reader("Costo")), 0, CInt(reader("Costo")))
                            MontoNeto = CDbl(reader("Neto"))
                            'Guardar Registro si es promo
                            If espromo Then
                                CodPromocion = reader("IDPROMO")
                                'Obtener articulos de la promo
                                ProdPromos = ObtenerArtPromos(CodPromocion,NroFact,Tpdoc)

                                'Dividir promos
                                'Quitar ultimo ; de ProdPromos
                                Dim Promos As String = ProdPromos.ToString
                                Promos = ProdPromos.ToString.remove(Promos.ToString.Length - 1)
                                Dim ListadoPromos As String() = Promos.Split(";"c)

                                'Diccionario para acumular cantidades
                                Dim acumulador As New Dictionary(Of String, Integer)

                                For Each promo As String In ListadoPromos
                                    If promo.Trim() <> "" Then
                                        Dim partes As String() = promo.Split(","c)

                                        For Each part As String In partes
                                            Dim codigo As String = part.Trim()

                                            If codigo <> "" Then
                                                'Si ya existe, sumamos 1; si no, lo agregamos
                                                If acumulador.ContainsKey(codigo) Then
                                                    acumulador(codigo) += 1
                                                Else
                                                    acumulador(codigo) = 1
                                                End If
                                            End If
                                        Next
                                    End If
                                Next

                                'Ahora guardamos con la cantidad acumulada
                                For Each kvp As KeyValuePair(Of String, Integer) In acumulador
                                    GuardarPromos(kvp.Key, NroCred, TpdocCred, Unitario, kvp.Value *- 1,CodPromocion)
                                Next

                            Else
                                'Guardar Inventario
                                Dim CodBodega As Integer = 1 ' Hacer funcion para obtener bodega segun caja
                                If Not ActualizarInventario(CodArticulo,Cantidad *- 1,True,CodBodega,"V",Costo,MontoNeto) Then
                                    RegistrarLog("Hay problemas para guardar Inventario", "Caja", "RegistrarDetalleDTE")
                                End If
                                'Guardar Insumos
                                GuardarInsumos(CodArticulo, NroCred, TpdocCred,Unitario,Cantidad *- 1)
                    
                            End If
                            If ArtComp = "S" Then
                                'Es compuesto, guardar insumos
                                GuardarInsumos(CodArticulo, NroCred, TpdocCred, pventa, Cantidad * - 1)

                            End If
                            
                        End While
                    End Using
                End Using
            End Using
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "AnulaDTE", "DescontarInventario")
            Return False
        End Try
    End Function
    Public Function ObtenerArtPromos(ByRef CodPromo As String,ByRef NroFact As String,ByRef TpDoc As String)
        Try
            Dim sql As String = "select * from DetPromociones where CodPromo = ? and NroFact = ? and  tpdoc = ?" 
            Dim resultado As New List(Of String)

            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.AddWithValue("@CodArti", CodPromo)
                    cmd.Parameters.AddWithValue("@NroFact", NroFact)
                    cmd.Parameters.AddWithValue("@tpdoc", TpDoc)

                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim codArti As String = reader("CodArti").ToString()
                            Dim cantidad As Integer = Convert.ToInt32(reader("Cantidad"))

                            ' Repetir el código tantas veces como indique cantidad
                            For i As Integer = 1 To cantidad
                                resultado.Add(codArti)
                            Next

                        End While
                    End Using
                End Using
            End Using
            Return String.Join(",", resultado) & ";"
        Catch ex As Exception
            RegistrarLog(ex.Message, "AnulaDTE", "ObtenerArtPromos")
            Return String.Empty
        End Try
    End Function
    Public Function ProductoExisteEnBD(idProducto)
        If IsNumeric(idProducto) = False Then
            Return False
        End If
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"SELECT * FROM Articulos WHERE CodArti = '{idProducto}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    Return True
                End If
                Return False
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "AnulaDTE", "ProductoExisteEnBD")
            Return False
        End Try
    End Function
    Public Sub ActualizarTablaConfigur(NroDoc,Tpdoc)
        Dim Col As String = ""
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Select Tpdoc
                    Case 39
                        Col = "BoletaAfecta"
                    Case 41
                        Col = "BoletaExenta"
                    Case 33
                        Col = "NroFac"
                    Case 34
                        Col = "NroFacExenta"
                    Case 52
                        Col = "NroGuia"
                End Select
                Dim sql = $"UPDATE CONFIGUR Set " & Col & " = " & NroDoc
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "AnulaDTE", "ProductoExisteEnBD")
        End Try
    End Sub
End Module
