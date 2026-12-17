Imports System.Data.Odbc
Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar
Imports Microsoft.Reporting.WinForms

Public Class LibrosVenta
    Private Tipo As String
    Sub New(ByVal Tipo1 As String)

        InitializeComponent() 'es necesario que lleve esta linea
        Tipo = Tipo1
    End Sub
    Private Sub LibrosVenta_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        If Tipo.Equals("39") Then
            Me.Text = "Libro de Ventas - Boleta"
            CheckExenta.Visible = True
        End If
        If Tipo.Equals("33") Then
            Me.Text = "Libro de Ventas - Facturas"
            CheckExenta.Visible = False
        End If
        LlenaMes()
        LlenaAño()
        ListarSucursales()
    End Sub
    Function LlenaMes()
        Try
            'Llena el combo de meses con identificador y nombre del mes
            Dim meses As New DataTable
            meses.Columns.Add("id")
            meses.Columns.Add("nombre")
            meses.Rows.Add("01", "Enero")
            meses.Rows.Add("02", "Febrero")
            meses.Rows.Add("03", "Marzo")
            meses.Rows.Add("04", "Abril")
            meses.Rows.Add("05", "Mayo")
            meses.Rows.Add("06", "Junio")
            meses.Rows.Add("07", "Julio")
            meses.Rows.Add("08", "Agosto")
            meses.Rows.Add("09", "Septiembre")
            meses.Rows.Add("10", "Octubre")
            meses.Rows.Add("11", "Noviembre")
            meses.Rows.Add("12", "Diciembre")
            CmbMes.ValueMember = "id"
            CmbMes.DisplayMember = "nombre"
            CmbMes.DataSource = meses
            'Asigna el mes actual al combo
            CmbMes.SelectedValue = Format(Date.Today, "MM")
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "LibroVenta", "LlenaMes")
            Return False
        End Try
    End Function
    Function LlenaAño()
        Try
            Dim Primero As Integer = PrimerAnio
            'Llena el combo de años con los últimos 5 años
            Dim años As New DataTable
            años.Columns.Add("id")
            años.Columns.Add("nombre")
            For i As Integer = Primero To Date.Today.Year
                Dim año = i
                años.Rows.Add(año, año)
            Next
            CmbAnio.ValueMember = "id"
            CmbAnio.DisplayMember = "nombre"
            CmbAnio.DataSource = años
            'Asigna el año actual al combo
            CmbAnio.SelectedValue = Date.Today.Year
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "LibroVenta", "LlenaAño")
            Return False
        End Try
    End Function
    Function PrimerAnio()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT COALESCE( YEAR( (SELECT MIN(fechaemi) FROM encfactura WHERE fechaemi IS NOT NULL AND fechaemi <> '') ), YEAR(CURDATE()) ) AS anio_resultado"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    Return reader("anio_resultado")
                End While
                Return Date.Now.Year
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "LibroVenta", "PrimerAnio")
            Return Date.Now.Year
        End Try
    End Function
    Function ListarSucursales()
        Try
            Dim I As Integer = 0
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "select t.estacion from (select estacion from encfactura group by estacion union all select estacion from encdespacho group by estacion union all select estacion from encboleta group by estacion) t group by t.estacion"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    ListBoxSucursales.Items.Add(reader("estacion"))
                    I = I +1
                End While
                Return True
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "LibroVenta", "ListarSucursales")
            Return False
        End Try
    End Function

    Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
        If Tipo.Equals("39") Then
            LibroBoletas_Electronico(CmbAnio.Text & "-" & CmbMes.SelectedValue & "-01", CmbAnio.Text & "-" & CmbMes.SelectedValue & "-" & Date.DaysInMonth(CInt(CmbAnio.Text), CInt(CmbMes.SelectedValue)), CmbMes.Text)
        End If
        If Tipo.Equals("33") Then
            Dim sucursales As String = ObtenerSucursalesSeleccionadas() ' función que arma la lista
            LibroVentasMes(CmbAnio.Text & "-" & CmbMes.SelectedValue & "-01", CmbAnio.Text & "-" & CmbMes.SelectedValue & "-" & Date.DaysInMonth(CInt(CmbAnio.Text), CInt(CmbMes.SelectedValue)), sucursales, CmbMes.Text) 
        End If
    End Sub
    Public Sub LibroBoletas_Electronico(fInicial As String, fFinal As String, Mes As String)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()

                ' 1. Ejecutar procedimiento almacenado
                Dim TpDoc As String = If(CheckExenta.Checked, "41", "39")
                Dim sucursales As String = ObtenerSucursalesSeleccionadas() ' función que arma la lista

                ' 1. Usamos la sintaxis { CALL NombreProcedimiento(?, ?, ?, ?) }
                ' 2. Cambiamos CommandType a Text (es más fiable para ODBC)
                Dim sqlCall As String = "{CALL PA_LibroBoletaElectronico_NEW(?, ?, ?, ?)}"

                Dim cmdProc As New OdbcCommand(sqlCall, mycon) With {
                    .CommandType = CommandType.Text 
                }
                cmdProc.Parameters.Clear() ' Buena práctica
                cmdProc.Parameters.Add(New OdbcParameter("@p_fecha_inicio", OdbcType.DateTime)).Value = fInicial
                cmdProc.Parameters.Add(New OdbcParameter("@p_fecha_fin", OdbcType.DateTime)).Value = fFinal
                cmdProc.Parameters.Add(New OdbcParameter("@p_Estacion", OdbcType.VarChar, 200)).Value = sucursales
                cmdProc.Parameters.Add(New OdbcParameter("@p_TPDoc", OdbcType.VarChar, 2)).Value = TpDoc
                
                cmdProc.ExecuteNonQuery()

                ' 2. Consultar datos para el reporte
                Dim sql = "SELECT * FROM rptbPunto"
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                Dim ds As New DataSet
                adapter.Fill(ds, "RptBPunto")

                ' Créditos
                Dim sucursalesList As String = String.Join(",", ObtenerSucursalesSeleccionadas().Split(","c).Select(Function(s) $"'{s.Trim()}'"))

                Dim sqlCreditos = "
                SELECT e.NroCred AS Nro, e.fep, e.ie, e.FechaEmi as Fecha, c.RSocial, CONCAT(e.RutCli,'-', c.Dv) AS Rut, e.tpdoc AS Tipo,
                       SUM(d.TotBruto) AS TOTAL,
                       ISNULL(SUM(d.MontoNeto),0) AS Neto,
                       ISNULL(SUM(d.MontoIva),0) AS IVA,
                       ISNULL(SUM(d.MontoImp),0) AS SumaOtroImp,
                       ISNULL(SUM(d.MontoExento),0) AS Exento
                FROM Enc_Credito e
                INNER JOIN Clientes c ON e.RutCli = c.Rut
                INNER JOIN Det_Credito d ON e.tpdoc = d.tpdoc AND e.NroCred = d.NroCred
                WHERE e.Nula = 0
                  AND e.TipoDocReferen = ?
                  AND e.Estacion IN (" & sucursalesList & ")
                  AND e.FechaEmi BETWEEN ? AND ?
                GROUP BY e.NroCred, e.fep, e.ie, c.RSocial, e.RutCli, c.Dv, e.FechaEmi, e.tpdoc
                ORDER BY e.NroCred ASC"
                Using cmd As New OdbcCommand(sqlCreditos, mycon)
                    cmd.Parameters.Add("@p_TPDoc", OdbcType.VarChar).Value = TpDoc
                    cmd.Parameters.Add(New OdbcParameter("@p_fecha_inicio", OdbcType.DateTime)).Value = fInicial
                    cmd.Parameters.Add(New OdbcParameter("@p_fecha_fin", OdbcType.DateTime)).Value = fFinal
                    Dim adapterCreditos As New OdbcDataAdapter(cmd)
                    adapterCreditos.Fill(ds, "RptCredito")
                End Using

                Dim rptPath As String = Application.StartupPath & "\Reportes\Libro_Ventas_Boleta.rdlc"

                ' 5. Pasar parámetros
                Dim parametros As New List(Of ReportParameter) From {
                    New ReportParameter("tpdoc", TpDoc),
                    New ReportParameter("fecha", Mes & " - " & CmbAnio.Text)
                }
                Dim frm As New rpt()
                Try
                    frm.TopMost = True
                    frm.StartPosition = FormStartPosition.CenterScreen
                    frm.WindowState = FormWindowState.Maximized
                    frm.CargarReporte(rptPath, ds, parametros)
                    frm.ShowDialog()
                Catch ex As Exception
                    MessageBox.Show("Error al generar reporte: " & ex.Message)
                End Try
                
            End Using

        Catch ex As Exception
            MessageBox.Show("Error al generar reporte: " & ex.Message)
        End Try
    End Sub
    Private Function ObtenerSucursalesSeleccionadas() As String
        Dim lista As New List(Of String)
        For i As Integer = 0 To ListBoxSucursales.Items.Count - 1
            Dim item = ListBoxSucursales.Items(i).ToString()
            If ListBoxSucursales.GetSelected(i) Then
                lista.Add(item)
            End If
        Next
        If lista.Count = 0 Then
            ' Si no seleccionó nada, incluir todas
            For Each item In ListBoxSucursales.Items
                lista.Add(item.ToString())
            Next
        End If
        Return String.Join(",", lista)
    End Function

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Me.Close()
    End Sub
    Public Sub LibroVentasMes(fInicial As String, fFinal As String, sucursales As String, Mes As String)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()

                ' Convertir fechas a DateTime para evitar problemas de formato
                Dim fechaIni As DateTime = fInicial
                Dim fechaFin As DateTime = fFinal

                ' Armar listas dinámicas para sucursales y cajas
                Dim sucursalesList As String = String.Join(",", sucursales.Split(","c).Select(Function(s) $"'{s.Trim()}'"))

                Dim ds As New DataSet()

                ' --- FACTURAS ---
                Dim sqlFacturas = "SELECT 
                    e.NroFact AS Numero, e.FechaEmi,
                    CASE WHEN e.Nula = 1 THEN '***NULO***' ELSE c.RSocial END AS RSocial,
                    CONCAT(e.RutCli,'-' ,c.Dv) AS RutCli, e.tpdoc AS Tipo,
                    CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.TotBruto),0) END AS SumaTotal,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoNeto),0) END AS SumaNetoAfecto,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoIva),0) END AS SumaIva,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoImp),0) END AS SumaOtroImp,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoExento),0) END AS SumaNetoExento
                    FROM EncFactura e
                    INNER JOIN Clientes c ON e.RutCli = c.Rut
                    INNER JOIN Detfactura d ON e.tpdoc = d.tpdoc AND e.NroFact = d.NroFact
                    WHERE e.Estacion IN (" & sucursalesList & ") 
                      AND e.FechaEmi BETWEEN ? AND ? and e.tpdoc = ?
                    GROUP BY e.NroFact, e.FechaEmi, c.RSocial, e.RutCli, c.Dv, e.tpdoc,e.Nula
                    ORDER BY e.NroFact ASC"

                Using cmd As New OdbcCommand(sqlFacturas, mycon)
                    cmd.Parameters.Add("@fInicial", OdbcType.DateTime).Value = fechaIni
                    cmd.Parameters.Add("@fFinal", OdbcType.DateTime).Value = fechaFin
                    cmd.Parameters.Add("@p_TPDoc", OdbcType.VarChar).Value = 33
                    Dim adapter As New OdbcDataAdapter(cmd)
                    adapter.Fill(ds, "Facturas")
                End Using

                ' --- FACTURAS EXENTAS---
                Dim sqlFacturasExe = "SELECT 
                    e.NroFact AS Numero, e.FechaEmi,
                    CASE WHEN e.Nula = 1 THEN '***NULO***' ELSE c.RSocial END AS RSocial,
                    CONCAT(e.RutCli,'-' ,c.Dv) AS RutCli, e.tpdoc AS Tipo,
                    CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.TotBruto),0) END AS SumaTotal,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoNeto),0) END AS SumaNetoAfecto,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoIva),0) END AS SumaIva,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoImp),0) END AS SumaOtroImp,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoExento),0) END AS SumaNetoExento
                    FROM EncFactura e
                    INNER JOIN Clientes c ON e.RutCli = c.Rut
                    INNER JOIN Detfactura d ON e.tpdoc = d.tpdoc AND e.NroFact = d.NroFact
                    WHERE e.Estacion IN (" & sucursalesList & ") 
                      AND e.FechaEmi BETWEEN ? AND ? and e.tpdoc = ?
                    GROUP BY e.NroFact, e.FechaEmi, c.RSocial, e.RutCli, c.Dv, e.tpdoc,e.Nula
                    ORDER BY e.NroFact ASC"

                Using cmd As New OdbcCommand(sqlFacturasExe, mycon)
                    cmd.Parameters.Add("@fInicial", OdbcType.DateTime).Value = fechaIni
                    cmd.Parameters.Add("@fFinal", OdbcType.DateTime).Value = fechaFin
                    cmd.Parameters.Add("@p_TPDoc", OdbcType.VarChar).Value = 34
                    Dim adapter As New OdbcDataAdapter(cmd)
                    adapter.Fill(ds, "FacturasExe")
                End Using

                ' --- DEBITOS ---
                Dim sqlDebitos = "
                    SELECT e.NroDebi AS Numero, e.FechaEmi, CASE WHEN e.Nula = 1 THEN '***NULO***' ELSE c.RSocial END AS RSocial,
                        CONCAT(e.RutCli,'-' ,c.Dv) AS RutCli, e.tpdoc AS Tipo,
                CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.TotBruto),0) END AS SumaTotal,
		            CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoNeto),0) END AS SumaNetoAfecto,
		            CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoIva),0) END AS SumaIva,
		            CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoImp),0) END AS SumaOtroImp,
		            CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoExento),0) END AS SumaNetoExento
                    FROM Enc_Debito e
                    INNER JOIN Clientes c ON e.RutCli = c.Rut
                    INNER JOIN Det_Debito d ON e.tpdoc = d.tpdoc AND e.NroDebi = d.NroDebi
                    WHERE e.Estacion IN (" & sucursalesList & ")
                        AND e.FechaEmi BETWEEN ? AND ? 
                    GROUP BY e.NroDebi, e.FechaEmi, c.RSocial, e.RutCli, c.Dv, e.tpdoc,e.Nula
                    ORDER BY e.NroDebi ASC"

                Using cmd As New OdbcCommand(sqlDebitos, mycon)
                    cmd.Parameters.Add("@fInicial", OdbcType.DateTime).Value = fechaIni
                    cmd.Parameters.Add("@fFinal", OdbcType.DateTime).Value = fechaFin
                    Dim adapter As New OdbcDataAdapter(cmd)
                    adapter.Fill(ds, "Debitos")
                End Using
                

                ' --- CREDITOS ---
                Dim sqlCreditos = "
                    SELECT e.NroCred AS Numero, e.FechaEmi, CASE WHEN e.Nula = 1 THEN '***NULO***' ELSE c.RSocial END AS RSocial,
                            CONCAT(e.RutCli,'-' ,c.Dv) AS RutCli, e.tpdoc AS Tipo,
                    CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.TotBruto),0) END AS SumaTotal,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoNeto),0) END AS SumaNetoAfecto,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoIva),0) END AS SumaIva,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoImp),0) END AS SumaOtroImp,
		             CASE WHEN e.Nula = 1 THEN 0 ELSE COALESCE(SUM(d.MontoExento),0) END AS SumaNetoExento
                    FROM Enc_Credito e
                    INNER JOIN Clientes c ON e.RutCli = c.Rut
                    INNER JOIN Det_Credito d ON e.tpdoc = d.tpdoc AND e.NroCred = d.NroCred
                    WHERE e.Estacion IN (" & sucursalesList & ")
                      AND e.FechaEmi BETWEEN ? AND ? and e.tipodocreferen in (33,34,56)
                    GROUP BY e.NroCred, e.FechaEmi, c.RSocial, e.RutCli, c.Dv, e.tpdoc,e.Nula
                    ORDER BY e.NroCred ASC"

                Using cmd As New OdbcCommand(sqlCreditos, mycon)
                    cmd.Parameters.Add("@fInicial", OdbcType.DateTime).Value = fechaIni
                    cmd.Parameters.Add("@fFinal", OdbcType.DateTime).Value = fechaFin
                    Dim adapter As New OdbcDataAdapter(cmd)
                    adapter.Fill(ds, "Creditos")
                End Using

                ' --- Ahora ya tienes Facturas, Debitos y Creditos en el mismo DataSet ---
                ' Puedes combinarlos en un DataTable final o pasarlos al RDLC como tres datasets separados

                Debug.WriteLine("Facturas: " & ds.Tables("Facturas").Rows.Count)
                'Debug.WriteLine("Debitos: " & ds.Tables("Debitos").Rows.Count)
                Debug.WriteLine("Creditos: " & ds.Tables("Creditos").Rows.Count)
                Dim rptPath As String = Application.StartupPath & "\Reportes\Libro_Ventas_Factura.rdlc"

                Dim parametros As New List(Of ReportParameter) From {
                    New ReportParameter("fecha", Mes & " - " & CmbAnio.Text)
                }
                Dim frm As New rpt()
                Try
                    frm.TopMost = True
                    frm.StartPosition = FormStartPosition.CenterScreen
                    frm.WindowState = FormWindowState.Maximized
                    frm.CargarReporte(rptPath, ds, parametros)
                    frm.ShowDialog()
                Catch ex As Exception
                    MessageBox.Show("Error al generar reporte: " & ex.Message)
                End Try
            End Using
        Catch ex As Exception
            MessageBox.Show("Error en LibroVentasMes: " & ex.Message)
        End Try
    End Sub
End Class