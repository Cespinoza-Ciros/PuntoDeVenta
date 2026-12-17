Imports System.ComponentModel.Design
Imports System.Data.Odbc
Imports System.Data.OleDb
Imports System.Drawing.Printing
Imports System.IO
Imports System.Security.Cryptography
Imports Microsoft.Reporting.WinForms
Imports ZXing
Imports ZXing.BarcodeReader
Imports ZXing.PDF417

Public Class ReportFacturacion

    Private attrNumeroFactura
    Private TDocumento As String = 33
    Private Cedible As Boolean = False
    Private MaxDetalleItems As Integer = 25
    Private MaxReferenciasItems As Integer = 12
    Sub New(ByVal Nrodoc As String,ByVal Tpdoc As String)

        InitializeComponent() 'es necesario que lleve esta linea
        TDocumento = Tpdoc 
        attrNumeroFactura = Nrodoc
    End Sub
    Private Sub devPrint_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        Try
            CenterToScreen()
            ' Limpia cualquier reporte embebido por defecto
            ReportViewer1.LocalReport.ReportEmbeddedResource = Nothing

            ' Ruta del archivo RDLC (ajústala según tu proyecto)
            Dim reportPath As String = System.IO.Path.Combine(Application.StartupPath, "Reportes\RptDTE.rdlc")
            ReportViewer1.LocalReport.ReportPath = reportPath

            ' Configurar tamaño de página A4
            Dim pageSettings As New PageSettings With {
                .PaperSize = New PaperSize("A4", 827, 1169), ' medidas en centésimas de pulgada (8.27 x 11.69 pulgadas)
                .Margins = New Margins(40, 10, 10, 10) ' márgenes en centésimas de pulgada
                }

            ReportViewer1.SetPageSettings(pageSettings)



            ReportViewer1.LocalReport.EnableExternalImages = True
            ReportViewer1.SetDisplayMode(DisplayMode.PrintLayout)
            SetLogo()
            ShowDataParamBasicos()
            SetParamFactura()
            ShowDataFactura()
            ShowDataDetalleFactura()
            ShowReferencias()
            SetParamSolicitante()
            SetBarcode()
            If TDocumento = 39 Or TDocumento = 41 Then
                BtnCedible.Visible = False
            Else
                BtnCedible.Visible = True
            End If
            'Cedible = False
            ReportViewer1.RefreshReport()
        Catch ex As Exception
            RegistrarLog(ex.Message, "ReportFacturacion", "devPrint_Load")
        End Try
        
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub SetLogo()
        Try
            Dim path = System.AppDomain.CurrentDomain.BaseDirectory
            Dim uri As New Uri(path & "Logo.jpg")
            Dim param As New ReportParameter("paramUriImagenLogo", uri.AbsoluteUri)
            ReportViewer1.LocalReport.SetParameters(param)
        Catch ex As Exception
            RegistrarLog(ex.Message, "ReportFacturacion", "SetLogo")
        End Try
    End Sub

    Private Sub SetBarcode()
        Try
            Dim ted = GetTedFromEncFactura()

            Dim options As New PDF417EncodingOptions With {
                .Width = 450,
                .Height = 190,
                .NoPadding = True,
                .ErrorCorrection = 5,
                .Margin = 0
            }

            'create a barcode reader instance
            Dim dev As New BarcodeWriter With {
                .Format = BarcodeFormat.PDF_417,
                .Options = options
            }
            Dim img As Bitmap = dev.Write(ted)
            img.Save("barcode.png")
            Dim path = System.AppDomain.CurrentDomain.BaseDirectory
            Dim uri As New Uri(path & "barcode.png")
            Dim param As New ReportParameter("paramUriImagen", uri.AbsoluteUri)
            ReportViewer1.LocalReport.SetParameters(param)
        Catch ex As Exception
            RegistrarLog(ex.Message, "ReportFacturacion", "SetBarcode")
        End Try
    End Sub

    Private Sub ShowDataFactura()
        Try
            Dim Tpdoc As String = ""
            Dim Campo As String = ""
            Dim NSucCli As String = ""
            Dim Patente As String = ""
            Dim Cpago As String = ""
            Dim Neto As String = ""
            Select Case TDocumento
                Case 33
                    Tpdoc = "EncFactura"
                    Campo = "NroFact"
                    NSucCli = "e.NSucCli"
                    Patente = "e.Patente"
                    Cpago = "e.CPago"
                    Neto = "e.Neto"
                Case 34
                    Tpdoc = "EncFactura"
                    Campo = "NroFact"
                    NSucCli = "e.NSucCli"
                    Patente = "e.Patente"
                    Cpago = "e.CPago"
                    Neto = "e.Neto"
                Case 52
                    Tpdoc = "EncDespacho"
                    Campo = "NroFact"
                    NSucCli = "e.NSucCli"
                    Patente = "e.Patente"
                    Cpago = "e.CPago"
                    Neto = "e.Neto"
                Case 61
                    Tpdoc = "Enc_Credito"
                    Campo = "NroCred"
                    NSucCli = "e.NSucCli"
                    Patente = "e.Patente"
                    Cpago = "e.CPago"
                    Neto = "e.Neto"
                Case 56
                    Tpdoc = "Enc_Debito"
                    Campo = "NroDebi"
                    NSucCli = "e.NSucCli"
                    Patente = "e.Patente"
                    Cpago = "e.CPago"
                    Neto = "e.Neto"
                Case 39
                    Tpdoc = "EncBoleta"
                    Campo = "NroFact"
                    NSucCli = "999"
                    Patente = "''"
                    Cpago = " CASE WHEN e.FormaPago = 'CO' THEN 1 WHEN e.FormaPago = 'CR' THEN 2  ELSE 1 END "
                    Neto = "e.Total - e.MontoImp1"
                Case 41
                    Tpdoc = "EncBoleta"
                    Campo = "NroFact"
                    NSucCli = "999"
                    Patente = "''"
                    Cpago = " CASE WHEN e.FormaPago = 'CO' THEN 1 WHEN e.FormaPago = 'CR' THEN 2  ELSE 1 END "
                    Neto = "e.Total - e.MontoImp1"
            End Select
            Using mycon As New OdbcConnection(myStringConnection)
                Dim objDataset As DataSet = New dsCliente
                ' Crear un DataSet
                Dim ds As New DataSet("DataSetEncabezado")

                ' Crear una tabla dentro del DataSet
                Dim dt As New DataTable("dsFactura")
                dt.Columns.Add("cteRut", GetType(String))
                dt.Columns.Add("cteGiro", GetType(String))
                dt.Columns.Add("cteDireccion", GetType(String))
                dt.Columns.Add("cteRSocial", GetType(String))
                dt.Columns.Add("cteTelefono", GetType(String))
                dt.Columns.Add("cteCPago", GetType(String))
                dt.Columns.Add("cteComuna", GetType(String))
                dt.Columns.Add("cteProvincia", GetType(String))
                dt.Columns.Add("Sucursal", GetType(String))
                dt.Columns.Add("facNumero", GetType(String))
                dt.Columns.Add("facPatente", GetType(String))
                dt.Columns.Add("facFechaEmi", GetType(String))
                dt.Columns.Add("facCondPagos", GetType(String))
                dt.Columns.Add("facVendedor", GetType(String))
                dt.Columns.Add("facTotalNeto", GetType(String))
                dt.Columns.Add("facTotal", GetType(String))
                dt.Columns.Add("facTotalIVA", GetType(String))
                dt.Columns.Add("facObservacion", GetType(String))

                ' Agregar la tabla al DataSet
                ds.Tables.Add(dt)
                Dim sql = "" &
                "SELECT TOP 1 " &
                    "COALESCE(Clientes.Rut,'66666666-6') AS cteRut, " &
                    "Clientes.Giro AS cteGiro, " &
                    "Clientes.Direccion AS cteDireccion, " &
                    "COALESCE(Clientes.RSocial,'CLIENTE BOLETA') As cteRSocial, " &
                    "Clientes.Telefono AS cteTelefono, " &
                    "Clientes.CPago As cteCPago, " &
                    "Comunas.nombre AS cteComuna, " &
                    "Provincias.Nombre As cteProvincia, " &
                    "CONCAT(SucursalCli.RSocialSuc, ' - ', SucursalCli.DireccionSuc, ' - ', SucursalCli.CiudadSuc) AS Sucursal, " &
                    $"e.{Campo} As facNumero, " &
                    $"{Patente} As facPatente, " &
                    "e.FechaEmi AS facFechaEmi, " &
                    "CondPagos.Descripcion As facCondPagos, " &
                    "Vendedor.Nombre AS facVendedor, " &
                    $"{Neto} AS facTotalNeto, " &
                    "e.Total As facTotal, " &
                    "e.MontoImp1 AS facTotalIVA, " &
                    "e.Observ AS facObservacion " &
                $"FROM {Tpdoc} e " &
                "LEFT JOIN Clientes ON Clientes.Rut = e.RutCli " &
                $"LEFT JOIN SucursalCli ON SucursalCli.RutCli = Clientes.Rut And SucursalCli.NSucCli = {NSucCli} " &
                "LEFT JOIN Comunas ON Comunas.idComuna = Clientes.id_comuna " &
                "LEFT JOIN Provincias ON Provincias.IdProvincia = Clientes.id_provincia " &
                $"LEFT JOIN CondPagos ON CondPagos.Codigo = {Cpago} " &
                "LEFT JOIN Vendedor ON Vendedor.Vendedor = e.Vendedor " &
                $"WHERE e.{Campo} = {Me.attrNumeroFactura} and  e.Tpdoc = {Me.TDocumento}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    ds.Tables("dsFactura").Rows.Add(
                        reader("cteRut").ToString,
                        reader("cteGiro").ToString,
                        reader("cteDireccion").ToString,
                        reader("cteRSocial").ToString,
                        reader("cteTelefono").ToString,
                        reader("cteCPago").ToString,
                        reader("cteComuna").ToString,
                        reader("cteProvincia").ToString,
                        reader("Sucursal").ToString,
                        reader("facNumero").ToString,
                        reader("facPatente").ToString,
                        reader("facFechaEmi").ToString,
                        reader("facCondPagos").ToString,
                        reader("facVendedor").ToString,
                        reader("facTotalNeto").ToString,
                        reader("facTotal").ToString,
                        reader("facTotalIVA").ToString,
                        reader("facObservacion").ToString
                        )
                End While
                mycon.Close()
                'objDataset.Tables(0).Clear()
                'objDataset.Tables(0).Load(reader)
                Dim rds As New ReportDataSource With {
                    .Name = "dsFactura",
                    .Value = dt
                }
                ReportViewer1.LocalReport.DataSources.Add(rds)
                ReportViewer1.RefreshReport()
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "ReportFacturacion", "ShowDataFactura")
        End Try
        
    End Sub

    Private Sub SetParamFactura()
        Try
            Dim OficinaSII = BuscaBasicos("OficinaSII", "ParamBasicos")
            Dim Resolucion = BuscaBasicos("Resolucion", "ParamBasicos")
            Dim AnoResolucion = BuscaBasicos("AnoResolucion", "ParamBasicos")
            Using mycon As New OdbcConnection(myStringConnection)
                Dim tipoPago As String = ""
                Dim Tpdoc As String = ""
                Dim Campo As String = ""
                Select Case TDocumento
                    Case 33
                        Tpdoc = "FACTURA ELECTRÓNICA"
                        Campo = "NroFact"
                    Case 34
                        Tpdoc = "FACTURA EXENTA ELECTRÓNICA"
                        Campo = "NroFact"
                    Case 52
                        Tpdoc = "GUÍA DE DESPACHO ELECTRÓNICA"
                        Campo = "NroFact"
                    Case 61
                        Tpdoc = "NOTA DE CRÉDITO ELECTRÓNICA"
                        Campo = "NroCred"
                    Case 56
                        Tpdoc = "NOTA DE DÉBITO ELECTRÓNICA"
                        Campo = "NroDebi"
                    Case 39
                        Tpdoc = "BOLETA ELECTRÓNICA"
                        Campo = "NroFact"
                    Case 41
                        Tpdoc = "BOLETA EXENTA ELECTRÓNICA"
                        Campo = "NroFact"
                End Select
                Dim sql = $"Select e.{Campo} as NroFact, e.Observ As facObservacion, e.Neto As facTotalNeto, e.Total As facTotal, e.MontoImp1 As facTotalIVA, " &
                    "e.FechaEmi As facFechaEmision, e.CPago, e.Exento As facTotalExento " &
                    $"FROM EncFactura e WHERE e.NroFact = {Me.attrNumeroFactura} And e.Tpdoc = {TDocumento}"
                select Case TDocumento
                    Case 33
                        sql = $"Select e.{Campo} as NroFact, e.Observ As facObservacion, e.Neto As facTotalNeto, e.Total As facTotal, e.MontoImp1 As facTotalIVA, " &
                        "e.FechaEmi As facFechaEmision, e.CPago, e.Exento As facTotalExento " &
                        $"FROM EncFactura e WHERE e.{Campo} = {Me.attrNumeroFactura} And e.Tpdoc = {TDocumento}"
                    Case 34
                        sql = $"Select e.{Campo} as NroFact, e.Observ As facObservacion, e.Neto As facTotalNeto, e.Total As facTotal, e.MontoImp1 As facTotalIVA, " &
                        "e.FechaEmi As facFechaEmision, e.CPago, e.Exento As facTotalExento " &
                        $"FROM EncFactura e WHERE e.{Campo} = {Me.attrNumeroFactura} And e.Tpdoc = {TDocumento}"
                    Case 52
                        sql = $"Select e.{Campo} as NroFact, e.Observ As facObservacion, e.Neto As facTotalNeto, e.Total As facTotal, e.MontoImp1 As facTotalIVA, " &
                        "e.FechaEmi As facFechaEmision, e.CPago, e.Exento As facTotalExento " &
                        $"FROM EncDespacho e WHERE e.{Campo} = {Me.attrNumeroFactura} And e.Tpdoc = {TDocumento}"
                    Case 61
                        sql = $"Select e.{Campo} as NroFact, e.Observ As facObservacion, e.Neto As facTotalNeto, e.Total As facTotal, e.MontoImp1 As facTotalIVA, " &
                        "e.FechaEmi As facFechaEmision, e.CPago, e.Exento As facTotalExento " &
                        $"FROM Enc_Credito e WHERE e.{Campo} = {Me.attrNumeroFactura} And e.Tpdoc = {TDocumento}"
                    Case 56
                        sql = $"Select e.{Campo} as NroFact, e.Observ As facObservacion, e.Neto As facTotalNeto, e.Total As facTotal, e.MontoImp1 As facTotalIVA, " &
                        "e.FechaEmi As facFechaEmision, e.CPago, e.Exento As facTotalExento " &
                        $"FROM Enc_Debito e WHERE e.{Campo} = {Me.attrNumeroFactura} And e.Tpdoc = {TDocumento}"
                    Case 39
                        sql = $"Select e.{Campo} as NroFact, e.Observ As facObservacion, e.Total - (e.MontoImp1 + e.Exento) As facTotalNeto, e.Total As facTotal, e.MontoImp1 As facTotalIVA, " &
                        "e.FechaEmi As facFechaEmision,  CASE WHEN e.FormaPago = 'CO' THEN 1 WHEN e.FormaPago = 'CR' THEN 2  ELSE 1 END as CPago, e.Exento As facTotalExento " &
                        $"FROM EncBoleta e WHERE e.{Campo} = {Me.attrNumeroFactura} And e.Tpdoc = {TDocumento}"
                    Case 41
                        sql = $"Select e.{Campo} as NroFact, e.Observ As facObservacion, e.Total - e.MontoImp1 As facTotalNeto, e.Total As facTotal, e.MontoImp1 As facTotalIVA, " &
                        "e.FechaEmi As facFechaEmision,  CASE WHEN e.FormaPago = 'CO' THEN 1 WHEN e.FormaPago = 'CR' THEN 2  ELSE 1 END as CPago, e.Exento As facTotalExento " &
                        $"FROM EncBoleta e WHERE e.{Campo} = {Me.attrNumeroFactura} And e.Tpdoc = {TDocumento}"
                End Select
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    Select Case reader("CPago")
                        Case 1
                            tipoPago = "CONSTITUYE VENTA"
                        Case 2
                            tipoPago = "CONSTITUYE VENTA"
                        Case 3
                            tipoPago = "NO CONSTITUYE VENTA"
                    End Select
                    Dim param1 As New ReportParameter("paramNroFactura", reader("NroFact").ToString)
                    Dim param2 As New ReportParameter("paramObservacion", reader("facObservacion").ToString)
                    Dim param3 As New ReportParameter("paramTotal", FormatNumber(reader("facTotal").ToString, 0, , , True))
                    Dim param4 As New ReportParameter("paramTotalExento", FormatNumber(reader("facTotalExento").ToString, 0, , , True))
                    Dim param5 As New ReportParameter("paramTotalOtrosImp", FormatNumber("0", 0, , , True))
                    Dim param6 As New ReportParameter("paramTotalNeto", FormatNumber(cint(reader("facTotalNeto").ToString), 0, , , True))
                    Dim param7 As New ReportParameter("paramTotalIva", FormatNumber(reader("facTotalIVA").ToString, 0, , , True))
                    Dim param8 As New ReportParameter("paramFechaEmision", Format(reader("facFechaEmision"), "dd/MM/yyyy").ToString)
                    Dim param9 As New ReportParameter("paramTipoPago", tipoPago)
                    Dim param10 As New ReportParameter("ParamTpdoc", Tpdoc)
                    Dim param11 As New ReportParameter("ParamOficinaSII", OficinaSII)
                    Dim param12 As New ReportParameter("ParamCedible", Cedible)
                    Dim param13 As New ReportParameter("ParamRes", Resolucion)
                    Dim param14 As New ReportParameter("ParamAnionRes", AnoResolucion)
                    ReportViewer1.LocalReport.SetParameters({param1, param2, param3, param4, param5, param6, param7, param8, param9, param10, param11,param12, param13,param14})
                    ReportViewer1.RefreshReport()
                End While
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "ReportFacturacion", "SetParamFactura")
        End Try
    End Sub

    Private Sub SetParamSolicitante()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"Select CONCAT(rut,'-',div) AS rut, solicitante AS nombre FROM Solicitante WHERE nroFact = {Me.attrNumeroFactura}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    Dim param1 As New ReportParameter("paramSolicitanteRut", reader("rut").ToString)
                    Dim param2 As New ReportParameter("paramSolicitanteNombre", reader("nombre").ToString)
                    ReportViewer1.LocalReport.SetParameters({param1, param2})
                    ReportViewer1.RefreshReport()
                End While
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "ReportFacturacion", "SetParamSolicitante")
        End Try
    End Sub

    Private Sub ShowDataDetalleFactura()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim objDataset As DataSet = New dsDetalleFactura
                ' Crear un DataSet
                Dim ds As New DataSet("DataSetDetalle")

                ' Crear una tabla dentro del DataSet
                Dim dt As New DataTable("Detalle")
                dt.Columns.Add("CodArti", GetType(String))
                dt.Columns.Add("Descripcion", GetType(String))
                dt.Columns.Add("Cantidad", GetType(String))
                dt.Columns.Add("Unitario", GetType(String))
                dt.Columns.Add("Desc", GetType(String))
                dt.Columns.Add("TotCDesc", GetType(String))

                ' Agregar la tabla al DataSet
                ds.Tables.Add(dt)
                Dim sql = "SELECT 
                    CASE 
                        WHEN d.espromo = 1 THEN promociones.id 
                        ELSE Articulos.CodArti 
                    END AS CodArti,

                    CASE 
                        WHEN d.espromo = 1 THEN promociones.nombre 
                        ELSE Articulos.Descripcion 
                    END AS Descripcion,

                    ROUND(d.Cantidad, 2) AS Cantidad,
                    ROUND(d.Pbruto, 0) AS PBruto,
                    ROUND(d.TotBruto, 0) AS TotBruto,
                    ROUND(d.Unitario, 0) AS Unitario,
                    d.[Desc] AS Descuento,
                    d.TotCDesc
                FROM DetFactura d
                LEFT JOIN Articulos 
                    ON Articulos.CodArti = d.CodArticulo
                LEFT JOIN promociones 
                    ON promociones.id = d.idpromo
                WHERE d.NroFact = '" & Me.attrNumeroFactura & "' 
                  AND d.Tpdoc = '" & TDocumento & "'"
                Select Case TDocumento
                    Case 33
                        sql = "SELECT 
                            CASE 
                                WHEN d.espromo = 1 THEN promociones.id 
                                ELSE Articulos.CodArti 
                            END AS CodArti,

                            CASE 
                                WHEN d.espromo = 1 THEN promociones.nombre 
                                ELSE Articulos.Descripcion 
                            END AS Descripcion,

                            ROUND(d.Cantidad, 2) AS Cantidad,
                            ROUND(d.Pbruto, 0) AS PBruto,
                            ROUND(d.TotBruto, 0) AS TotBruto,
                            ROUND(d.Unitario, 0) AS Unitario,
                            d.[Desc] AS Descuento,
                            (d.TotCDesc + d.MontoExento) as TotCDesc
                        FROM DetFactura d
                        LEFT JOIN Articulos 
                            ON Articulos.CodArti = d.CodArticulo
                        LEFT JOIN promociones 
                            ON promociones.id = d.idpromo
                        WHERE d.NroFact = '" & Me.attrNumeroFactura & "' 
                          AND d.Tpdoc = '" & TDocumento & "'"
                    Case 34
                        sql = "SELECT 
                            CASE 
                                WHEN d.espromo = 1 THEN promociones.id 
                                ELSE Articulos.CodArti 
                            END AS CodArti,

                            CASE 
                                WHEN d.espromo = 1 THEN promociones.nombre 
                                ELSE Articulos.Descripcion 
                            END AS Descripcion,

                            ROUND(d.Cantidad, 2) AS Cantidad,
                            ROUND(d.Pbruto, 0) AS PBruto,
                            ROUND(d.TotBruto, 0) AS TotBruto,
                            ROUND(d.Unitario, 0) AS Unitario,
                            d.[Desc] AS Descuento,
                            (d.TotCDesc + d.MontoExento) as TotCDesc
                        FROM DetFactura d
                        LEFT JOIN Articulos 
                            ON Articulos.CodArti = d.CodArticulo
                        LEFT JOIN promociones 
                            ON promociones.id = d.idpromo
                        WHERE d.NroFact = '" & Me.attrNumeroFactura & "' 
                          AND d.Tpdoc = '" & TDocumento & "'"
                    Case 52
                        sql = "SELECT 
                            CASE 
                                WHEN d.espromo = 1 THEN promociones.id 
                                ELSE Articulos.CodArti 
                            END AS CodArti,

                            CASE 
                                WHEN d.espromo = 1 THEN promociones.nombre 
                                ELSE Articulos.Descripcion 
                            END AS Descripcion,

                            ROUND(d.Cantidad, 2) AS Cantidad,
                            ROUND(d.Pbruto, 0) AS PBruto,
                            ROUND(d.TotBruto, 0) AS TotBruto,
                            ROUND(d.Unitario, 0) AS Unitario,
                            d.[Desc] AS Descuento,
                            (d.TotCDesc + d.MontoExento) as TotCDesc
                        FROM DetDespacho d
                        LEFT JOIN Articulos 
                            ON Articulos.CodArti = d.CodArticulo
                        LEFT JOIN promociones 
                            ON promociones.id = d.idpromo
                        WHERE d.NroFact = '" & Me.attrNumeroFactura & "' 
                          AND d.Tpdoc = '" & TDocumento & "'"
                    Case 61
                        sql = "SELECT 
                            CASE 
                                WHEN d.espromo = 1 THEN promociones.id 
                                ELSE Articulos.CodArti 
                            END AS CodArti,

                            CASE 
                                WHEN d.espromo = 1 THEN promociones.nombre 
                                ELSE Articulos.Descripcion 
                            END AS Descripcion,

                            ROUND(d.Cantidad, 2) AS Cantidad,
                            ROUND(d.Pbruto, 0) AS PBruto,
                            ROUND(d.TotBruto, 0) AS TotBruto,
                            ROUND(d.Unitario, 0) AS Unitario,
                            d.[Desc] AS Descuento,
                            (d.TotCDesc + d.MontoExento) as TotCDesc
                        FROM Det_Credito d
                        LEFT JOIN Articulos 
                            ON Articulos.CodArti = d.CodArticulo
                        LEFT JOIN promociones 
                            ON promociones.id = d.idpromo
                        WHERE d.NroCred = '" & Me.attrNumeroFactura & "' 
                          AND d.Tpdoc = '" & TDocumento & "'"
                    Case 56
                        sql = "SELECT 
                            CASE 
                                WHEN d.espromo = 1 THEN promociones.id 
                                ELSE Articulos.CodArti 
                            END AS CodArti,

                            CASE 
                                WHEN d.espromo = 1 THEN promociones.nombre 
                                ELSE Articulos.Descripcion 
                            END AS Descripcion,

                            ROUND(d.Cantidad, 2) AS Cantidad,
                            ROUND(d.Pbruto, 0) AS PBruto,
                            ROUND(d.TotBruto, 0) AS TotBruto,
                            ROUND(d.Unitario, 0) AS Unitario,
                            d.[Desc] AS Descuento,
                            (d.TotCDesc + d.MontoExento) as TotCDesc
                        FROM Det_Debito d
                        LEFT JOIN Articulos 
                            ON Articulos.CodArti = d.CodArticulo
                        LEFT JOIN promociones 
                            ON promociones.id = d.idpromo
                        WHERE d.NroDebi = '" & Me.attrNumeroFactura & "' 
                          AND d.Tpdoc = '" & TDocumento & "'"
                    Case 39,41
                        sql = "SELECT 
                            CASE 
                                WHEN d.espromo = 1 THEN promociones.id 
                                ELSE Articulos.CodArti 
                            END AS CodArti,

                            CASE 
                                WHEN d.espromo = 1 THEN promociones.nombre 
                                ELSE Articulos.Descripcion 
                            END AS Descripcion,

                            ROUND(d.Cantidad, 2) AS Cantidad,
                            ROUND(d.Unitario, 0) AS PBruto,
                            ROUND(d.TotReal, 0) AS TotBruto,
                            ROUND(d.Unitario, 0) AS Unitario,
                            d.[Desc] AS Descuento,
                            (d.TotReal) as TotCDesc
                        FROM DetBoleta d
                        LEFT JOIN Articulos 
                            ON Articulos.CodArti = d.CodArticulo
                        LEFT JOIN promociones 
                            ON promociones.id = d.idpromo
                        WHERE d.NroFact = '" & Me.attrNumeroFactura & "' 
                          AND d.Tpdoc = '" & TDocumento & "'"
                End Select

                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                Dim x As Integer = 0
                While reader.Read
                    If x >= MaxDetalleItems Then
                        Exit While
                    End If
                    Dim Codigo = reader("CodArti").ToString
                    Dim Descripcion = reader("Descripcion").ToString
                    ds.Tables("Detalle").Rows.Add(
                        Codigo,
                        Descripcion,
                        FormatNumber(reader("Cantidad").ToString, 2, , , True),
                        FormatNumber(reader("Unitario").ToString, 0, , , True),
                        FormatNumber(reader("Descuento").ToString, 0, , , True),
                        FormatNumber(reader("TotCDesc").ToString, 0, , , True)
                        )

                    x += 1
                End While
                mycon.Close()

                While ds.Tables("Detalle").Rows.Count < MaxDetalleItems
                    ds.Tables("Detalle").Rows.Add("", "", "", "", "", "")
                End While
                Dim rds As New ReportDataSource With {
                    .Name = "dsDetalleFactura",
                    .Value = dt
                }
                ReportViewer1.LocalReport.DataSources.Add(rds)
                ReportViewer1.RefreshReport()
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "ReportFacturacion", "ShowDataDetalleFactura")
        End Try
    End Sub

    Private Sub ShowReferencias()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim objDataset As DataSet = New dsReferencias
                Dim sql = "SELECT CodigoReferencias.Descripcion AS tipoDocumento, Facturadas.NroGuia AS folio, FORMAT(Facturadas.fecha, 'dd/MM/yyyy') AS fechaEmision FROM Facturadas " &
                    $"LEFT JOIN CodigoReferencias On CodigoReferencias.Codigo = Facturadas.TpDocGuia WHERE Facturadas.NroFact = {Me.attrNumeroFactura} AND Facturadas.tpDocFact = '" & TDocumento & "'"
                If Me.TDocumento = 61 Then
                    sql =  " select c.Descripcion AS tipoDocumento,Factura as folio, CASE 
                        WHEN e.TipoDocReferen = 33 THEN FORMAT(EncF.FechaEmi, 'dd/MM/yyyy')
                        ELSE FORMAT(EncB.fechaBoleta , 'dd/MM/yyyy')
                    END AS fechaEmision from Enc_Credito e LEFT join CodigoReferencias c on e.TipoDocReferen = c.Codigo
                    left join EncFactura EncF on e.TipoDocReferen = encF.TpDoc and e.Factura = encF.NroFact
                    left join NC_BoletaElectronica EncB on e.TpDoc = encB.TpDoc and e.NroCred = encB.NroCred  WHERE e.NroCred = '" & Me.attrNumeroFactura & "' AND e.TpDoc = '" & TDocumento & "'"
                End If
                
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                objDataset.Tables(0).Clear()
                objDataset.Tables(0).Load(reader)
                Dim dt As DataTable = objDataset.Tables(0)

                ' Crear dos tablas auxiliares
                Dim dt1 As DataTable = dt.Clone()
                Dim dt2 As DataTable = dt.Clone()

                For i As Integer = 0 To dt.Rows.Count - 1
                    If i < MaxReferenciasItems Then
                        dt1.ImportRow(dt.Rows(i))
                    Else
                        If i <= (MaxReferenciasItems * 2) Then
                            dt2.ImportRow(dt.Rows(i))
                        End If
                    End If
                Next

                ' Pasar ambas tablas al reporte
                Dim rds1 As New ReportDataSource("dsReferencias", dt1)
                Dim rds2 As New ReportDataSource("dsReferencias2", dt2)

                ReportViewer1.LocalReport.DataSources.Add(rds1)
                ReportViewer1.LocalReport.DataSources.Add(rds2)

            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "ReportFacturacion", "ShowReferencias")
        End Try
        
    End Sub

    Private Function GetTedFromEncFactura()
        Try
            Dim Tpdoc As String = ""
            Dim Campo As String = ""
            Select Case TDocumento
                Case 33
                    Tpdoc = "EncFactura"
                    Campo = "NroFact"
                Case 34
                    Tpdoc = "EncFactura"
                    Campo = "NroFact"
                Case 52
                    Tpdoc = "EncDespacho"
                    Campo = "NroFact"
                Case 61
                    Tpdoc = "Enc_Credito"
                    Campo = "NroCred"
                Case 56
                    Tpdoc = "Enc_Debito"
                    Campo = "NroDebi"
                Case 39
                    Tpdoc = "EncBoleta"
                    Campo = "NroFact"
                Case 41
                    Tpdoc = "EncBoleta"
                    Campo = "NroFact"
            End Select
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"Select ted FROM {Tpdoc} WHERE {Campo}={Me.attrNumeroFactura}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    Return reader("ted")
                End While
                ReportViewer1.RefreshReport()
                Return ""
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "ReportFacturacion", "GetTedFromEncFactura")
            Return ""
        End Try
    End Function

    Private Sub ShowDataParamBasicos()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "Select TOP 1 CONCAT(Rut,'-',Dv) AS Rut FROM ParamBasicos"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    Dim param As New ReportParameter("paramRut", reader("Rut").ToString)
                    ReportViewer1.LocalReport.SetParameters(param)
                End While
                ReportViewer1.RefreshReport()
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "ReportFacturacion", "ShowDataParamBasicos")
        End Try
    End Sub

    Private Sub ReportFacturacion_Closed(sender As Object, e As EventArgs) Handles Me.Closed
        ReportViewer1.LocalReport.DataSources.Clear()
        ReportViewer1.Clear()
        ReportViewer1.Refresh()
        ReportViewer1.LocalReport.Refresh()
    End Sub

    Private Sub BtnCedible_Click(sender As Object, e As EventArgs) Handles BtnCedible.Click
        ' Configurar tamaño de página A4
            Dim pageSettings As New PageSettings With {
                .PaperSize = New PaperSize("A4", 827, 1169), ' medidas en centésimas de pulgada (8.27 x 11.69 pulgadas)
                .Margins = New Margins(40, 10, 10, 10) ' márgenes en centésimas de pulgada
                }

            ReportViewer1.SetPageSettings(pageSettings)
        ' Alternar el valor de la variable Cedible
        Cedible = Not Cedible
        If Cedible Then
            BtnCedible.Text = "Original"
        Else
            BtnCedible.Text = "Cedible"
        End If

        ' Crear el parámetro para el reporte
        Dim paramCedible As New ReportParameter("ParamCedible", Cedible.ToString())

        ' Limpiar parámetros anteriores y asignar el nuevo
        ReportViewer1.LocalReport.SetParameters(New ReportParameter() {paramCedible})

        ' Refrescar el reporte
        ReportViewer1.RefreshReport()

    End Sub

    Private Sub BtnPDF_Click(sender As Object, e As EventArgs) Handles BtnPDF.Click
        Try
            ' Configurar tamaño de página A4
            Dim pageSettings As New PageSettings With {
                .PaperSize = New PaperSize("A4", 827, 1169), ' medidas en centésimas de pulgada (8.27 x 11.69 pulgadas)
                .Margins = New Margins(100, 100, 50, 50) ' márgenes en centésimas de pulgada
                }
            ReportViewer1.SetPageSettings(pageSettings)
            Dim NombrePDF As String = ""
            Dim CarpetaLocal As String = Application.StartupPath
            Dim Carpeta As String = "PDF"

            Select Case TDocumento
                Case "33"
                    NombrePDF = "Factura_"
                Case "34"
                    NombrePDF = "Factura_Exenta_"
                Case "52"
                    NombrePDF = "Guia_Despacho_"
                Case "61"
                    NombrePDF = "Nota_Credito_"
                Case "56"
                    NombrePDF = "Nota_Debito_"
            End Select

            'Revisar si la carpeta existe, si no, crearla
            If Not Directory.Exists(CarpetaLocal & "/" & Carpeta) Then
                Directory.CreateDirectory(CarpetaLocal & "/" & Carpeta)
            End If

            ' Renderizar el reporte en formato PDF
            Dim bytes As Byte() = ReportViewer1.LocalReport.Render(
                "PDF", Nothing, Nothing, Nothing, Nothing, Nothing, Nothing)

            ' Definir la ruta de salida (ejemplo: Mis Documentos)
            Dim ruta As String = Path.Combine(CarpetaLocal & "/" & Carpeta,
                                              NombrePDF & Me.attrNumeroFactura & ".pdf")

            ' Guardar el archivo
            Using fs As New FileStream(ruta, FileMode.Create)
                fs.Write(bytes, 0, bytes.Length)
            End Using

            Me.Close
            ' Abrir automáticamente el PDF con el visor predeterminado
            Process.Start(New ProcessStartInfo(ruta) With {.UseShellExecute = True})

        Catch ex As Exception
            RegistrarLog(ex.Message, "ReportFacturacion", "BtnPDF_Click")
        End Try
    End Sub
End Class