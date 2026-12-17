Imports System.ComponentModel
Imports System.Data.Odbc
Imports System.Diagnostics.Eventing.Reader
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Net.WebRequestMethods
Imports System.Runtime.CompilerServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Input
Imports DocumentoBoleta.SiiDte
Imports DocumentoDTE.SiiDte
Imports DTEBoxCliente
Imports GenerarTed
Imports Microsoft.Reporting.WinForms
Imports Microsoft.ReportingServices.ReportProcessing.ReportObjectModel
Imports ZXing

Public Class Facturas

    Private IVA = GetTasaByCod("IVA")
    Private ATTR_DocumentoActualExiste = False
    Public SolicitanteRut As String
    Public SolicitanteDv As String
    Public SolicitanteNombre As String
    Private TDocumento As String = 33
    Dim Lectura As Boolean = False
    ' Declaración a nivel de clase (fuera de cualquier Sub)
    Private frmReferencias As Referencias


    Sub New(ByVal Tpdoc As String)

        InitializeComponent() 'es necesario que lleve esta linea
        TDocumento = Tpdoc 
    End Sub
    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub Facturas_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        TxtNroFactura.Text= ObtenerNroDte(TDocumento)
       ' Restablecer estilos de celdas
        DgvPdctosAgregados.DefaultCellStyle = New DataGridViewCellStyle()

        ' Restablecer estilos de encabezados
        DgvPdctosAgregados.ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle()

        ' Restablecer estilos de filas alternas (si los habías cambiado)
        DgvPdctosAgregados.AlternatingRowsDefaultCellStyle = New DataGridViewCellStyle()
        StyleDataGridView(DgvPdctosAgregados)


        Select Case TDocumento
            Case "33"
                Me.Text = "Factura Electrónica"
                GroupBox1.Text = "Factura"
            Case "34"
                Me.Text = "Factura Exenta Electrónica"
                GroupBox1.Text = "Factura Exenta"
            Case "61"
                Me.Text = "Nota de Crédito Electrónica"
                GroupBox1.Text = "Nota de Crédito"
                BtnGuardar.Enabled = False
                BtnAnular.Enabled = False
            Case "56"
                Me.Text = "Nota de Débito Electrónica"
                GroupBox1.Text = "Nota de Débito"
            Case "52"
                Me.Text = "Guía de Despacho Electrónica"
                GroupBox1.Text = "Guía de Despacho"
            Case "39"
                Me.Text = "Boleta Electrónica"
                GroupBox1.Text = "Boleta"
                GroupCliente.Visible = False
                GroupComunas.Visible = False
                GroupDescuentos.Visible = False
                GroupPatente.Visible = False
                LblObs.Visible = False
                TxtObservacion.Visible = False
                BtnReferencias.Visible = False
                BtnGuardar.Enabled = False
        End Select
        LoadComboBoxFormaDePago()
        LoadComboBoxBodegas()
        LoadComboBoxAtendedores()
        LoadComboBoxTurnos()
        
        LblTpdoc.Text = TDocumento
        TxtFechaEmitida.Text = Format(Date.Now, "dd/MM/yyyy")
        CenterToParent()

        RdTipoPrecioVenta.Checked = True
        RdTipoPrecioMayorista.Checked = False
        RdTipoPrecioDistribuidor.Checked = False
        If Gl_LISTASPRECIO = "s" Then
            GpbTipoPrecio.Visible = True
            If Gl_LISTASPREDEFECTO = "s" Then
                GpbTipoPrecio.Enabled = True
            End If
        End If
        TxtRut.Select()
        BtnImprimir.Enabled = False
        DisabledFields(True)
        LblEstadoSII.Text = ""
        LblDocAnulado.Text = ""
        CmbEmitida.SelectedIndex = 0
    End Sub

    Private Sub LoadComboBoxSucursales(rut As String)
        'CmbSucursales.Items.clear()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT NSucCLi, RutCli, UPPER(RSocialSuc) AS razonSocial 
                            FROM SucursalCli 
                            WHERE RutCli = '{rut}' 
                            ORDER BY RSocialSuc"

                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)

                ' Si no hay registros, agregamos la sucursal ficticia
                If dt.Rows.Count = 0 Then
                    'dt.Columns.Add("NSucCLi", GetType(Integer))
                    'dt.Columns.Add("RutCli", GetType(String))
                    'dt.Columns.Add("razonSocial", GetType(String))

                    Dim row As DataRow = dt.NewRow()
                    row("NSucCLi") = 999
                    row("RutCli") = rut
                    row("razonSocial") = "SIN SUCURSAL"
                    dt.Rows.Add(row)
                End If

                CmbSucursales.ValueMember = "NSucCLi"
                CmbSucursales.DisplayMember = "razonSocial"
                CmbSucursales.DataSource = dt
                CmbSucursales.SelectedIndex = 0

            Catch ex As Exception
                RegistrarLog(ex.Message, "Facturas", "LoadComboBoxSucursales")
            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxTipoVehiculo()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Tipo_V FROM Clientes GROUP BY Tipo_V ORDER BY Tipo_V"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbTipoVehiculo.ValueMember = "Tipo_V"
                CmbTipoVehiculo.DisplayMember = "Tipo_V"
                CmbTipoVehiculo.DataSource = dt
                CmbTipoVehiculo.SelectedIndex = 0
            Catch ex As Exception
                RegistrarLog(ex.Message, "Facturas", "LoadComboBoxTipoVehiculo")
            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxTurnos()
        Dim TurnoMax As Integer = 3
        Try
            CmbTurno.Items.Clear()
            Using Mycon As New OdbcConnection(myStringConnection)
                Try
                    Dim Sql = "SELECT Variable FROM ConfigCaja where Parametro='TurnoMax' and Caja='?'"
                    Mycon.Open()
                    Using cmd As New OdbcCommand(Sql, Mycon)
                        cmd.Parameters.AddWithValue("Caja", Gl_Caja)
                        Using reader As OdbcDataReader = cmd.ExecuteReader()
                            If reader.Read() Then
                                TurnoMax = Convert.ToInt32(reader("Variable"))
                            End If
                        End Using
                    End Using
                Catch ex As Exception
                    RegistrarLog(ex.Message, "Facturas", "LoadComboBoxTurnos")
                End Try
            End Using
            ' Crear lista de turnos
            Dim listaTurnos As New List(Of KeyValuePair(Of Integer, String))
            For i = 1 To TurnoMax
                listaTurnos.Add(New KeyValuePair(Of Integer, String)(i, "TURNO " & i))
            Next

            ' Enlazar al ComboBox
            CmbTurno.DataSource = listaTurnos
            CmbTurno.DisplayMember = "Value"
            CmbTurno.ValueMember = "Key"


            CmbTurno.SelectedIndex = 1
        Catch ex As Exception
            RegistrarLog(ex.Message, "Facturas", "LoadComboBoxTurnos")
        End Try
        



    End Sub

    Private Sub LoadComboBoxFormaDePago()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Codigo, Descripcion FROM CondPagos WHERE Codigo IN(1,2) order by codigo asc"
                select Case TDocumento
                    Case 52
                        Sql = $"SELECT Codigo, Descripcion FROM CondPagos WHERE Codigo IN(1,2,3) order by codigo asc"
                End Select
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbFormaPago1.ValueMember = "Codigo"
                CmbFormaPago1.DisplayMember = "Descripcion"
                CmbFormaPago1.DataSource = dt
                CmbFormaPago1.SelectedIndex = 0
            Catch ex As Exception
                RegistrarLog(ex.Message, "Facturas", "LoadComboBoxFormaDePago")
            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxFormaDePago2(fpago As Integer)
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Codigo, Descripcion FROM FormaPago WHERE CPago = {fpago} order by codigo asc"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbFormaPago2.ValueMember = "Codigo"
                CmbFormaPago2.DisplayMember = "Descripcion"
                CmbFormaPago2.DataSource = dt
                CmbFormaPago2.SelectedIndex = 0
            Catch ex As Exception
                RegistrarLog(ex.Message, "Facturas", "LoadComboBoxFormaDePago2")
            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxBodegas()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Codigo, Descripcion FROM Bodegas WHERE Codigo IN(1,2) ORDER BY Descripcion ASC"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbBodega.ValueMember = "Codigo"
                CmbBodega.DisplayMember = "Descripcion"
                CmbBodega.DataSource = dt
                CmbBodega.SelectedIndex = 1
                CmbBodega.Enabled = Gl_Caja = 99
            Catch ex As Exception
                RegistrarLog(ex.Message, "Facturas", "LoadComboBoxBodegas")
            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxAtendedores()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Vendedor, Nombre, CONCAT(Vendedor, ' ', Nombre) As codnombbre FROM Vendedor ORDER BY Vendedor"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbAtendedor.ValueMember = "Vendedor"
                CmbAtendedor.DisplayMember = "codnombbre"
                CmbAtendedor.DataSource = dt
                CmbAtendedor.SelectedIndex = 0
            Catch ex As Exception
                RegistrarLog(ex.Message, "Facturas", "LoadComboBoxAtendedores")
            End Try
        End Using
    End Sub

    Private Sub TxtRut_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtRut.KeyPress
        SoloNumerico(e)
        If e.KeyChar = Chr(13) Then
            BuscarCliente()
            CmbEmitida.SelectedIndex = 0
            'CmbTurno.SelectedIndex = 0
        End If
    End Sub

    Public Sub BuscarCliente()
        Dim rut As String = TxtRut.Text
        Dim existe = ClienteExiste(rut)
        If TDocumento = 39 Or TDocumento = 41 then
            If existe Then
                LoadComboBoxSucursales(rut)
                LoadComboBoxTipoVehiculo()
                ObtenerDataCliente(rut)
                TxtProdCodigo.Select()
            Else
                'MsgBox("Cliente con rut '" & rut & "' no encontrado.")
            End If
        Else
            If existe Then
                LoadComboBoxSucursales(rut)
                LoadComboBoxTipoVehiculo()
                ObtenerDataCliente(rut)
                TxtProdCodigo.Select()
            Else
                MsgBox("Cliente con rut '" & rut & "' no encontrado.")
            End If
        End If
        
    End Sub

    Private Function ClienteExiste(rut As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM Clientes WHERE rut = '{rut}'"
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

    Private Sub TxtProdCodigo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtProdCodigo.KeyPress
        SoloNumerico(e)
        If e.KeyChar = Chr(13) Then
            Try
                Dim codigo = TxtProdCodigo.Text
                Dim search = SearchProduct(codigo)
                Select Case search
                    Case "no_exists"
                        TxtProdCantidad.Text = ""
                        TxtProdUM.Text = ""
                        TxtProdDescripcion.Text = ""
                        TxtProdPrecio.Text = ""
                        TxtProdDesc.Text = ""
                        TxtProdTotal.Text = ""
                        TxtProdCodigo.SelectAll()
                        TxtProdCodigo.Select()
                        MsgBox("No se ha encontrado el artículo")
                    Case "no_active"
                        MsgBox("El producto seleccionado no está activo")
                    Case Else
                        TxtProdCantidad.Select()
                        TxtProdCantidad.Text = 1
                        TxtProdCantidad.SelectAll()
                End Select
            Catch ex As Exception
                MsgBox(ex.Message, vbCritical, "Error")
            End Try
        End If
    End Sub

    Private Sub TxtProdCantidad_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtProdCantidad.KeyPress
        If e.KeyChar = Chr(13) Then
            TxtProdPrecio.Select()
            TxtProdPrecio.SelectAll()
            TxtProdTotal.Focus
            CalcularProd()
        End If
    End Sub

    Private Sub TxtProdPrecio_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtProdPrecio.KeyPress
        If e.KeyChar = Chr(13) Then

            TxtProdTotal.Select()
            TxtProdTotal.SelectAll()

            If TxtProdCantidad.Text < 0 Or TxtProdCantidad.Text = "" Then
                TxtProdCantidad.Text = 0
            End If

            If TxtProdPrecio.Text < 0 Or TxtProdPrecio.Text = "" Then
                TxtProdPrecio.Text = 0
            End If
            CalcularProd()
            
        End If
    End Sub
    Public Function CalcularProd()
        Try
            Dim cantidad = TxtProdCantidad.Text
            Dim precio = TxtProdPrecio.Text
            Dim descuento = TxtProdDesc.Text

            precio -= (precio * (descuento / 100))

            TxtProdTotal.Text = (cantidad * precio)
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "Facturas", "CalcularProd")
            Return False
        End Try
    End Function
    Private Sub TxtProdTotal_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtProdTotal.KeyPress
        If e.KeyChar = Chr(13) Then
            Try
                Dim CodProducto As String = TxtProdCodigo.Text
                If ProductoExisteEnBD(codProducto) Then
                    AgregarProductosCarrito(codProducto, TxtProdCantidad.Text,DgvPdctosAgregados,False,owner:= Me)
                Else
                    MsgBox("Producto no encontrado", vbOKOnly, "Sistema Caja")
                End If
                'AgregarProductosCarrito(TxtProdCodigo.Text,TxtProdCantidad.Text,DgvPdctosAgregados,owner:= Me)

                TxtProdCantidad.Text = ""
                TxtProdUM.Text = ""
                TxtProdDescripcion.Text = ""
                TxtProdPrecio.Text = ""
                TxtProdDesc.Text = ""
                TxtProdTotal.Text = ""
                TxtProdCodigo.Text = ""

                TxtProdCodigo.Select()
                CalculateTotal()
            Catch ex As Exception
                MsgBox(ex.Message, vbOKOnly, "Error")
            End Try
        End If
    End Sub

    Private Sub CalculateTotal()
        Try
            If DgvPdctosAgregados.RowCount = 0 Then
                TxtTotalBase.Text = 0
                LblTotal.Text = 0
                TxtTotalIva.Text = 0
                TxtTotalExento.Text = 0
                Exit Sub
            End If
            If DgvPdctosAgregados.RowCount > 0 Then
                Dim total = 0
                Dim exento = 0
                Dim total_iva As Decimal = 0
                Dim total_base As Integer
                For index As Integer = 0 To DgvPdctosAgregados.RowCount - 1
                    total += DgvPdctosAgregados.Rows(index).Cells("total").Value
                    If DgvPdctosAgregados.Rows(index).Cells("exento").Value = "N" then
                        total_iva += DgvPdctosAgregados.Rows(index).Cells("totaliva").Value
                    Else
                        exento += DgvPdctosAgregados.Rows(index).Cells("total").Value
                    End if
                Next
                total_iva = FormatNumber(Math.Round(total_iva, 0), 0)
                total_base = total - total_iva - exento

                'TOTALIVAMONTO = total_iva

                TxtTotalBase.Text = FormatNumber(Math.Round(total_base, 0), 0)
                TxtTotalNeto.Text = FormatNumber(Math.Round(total_base, 0), 0)
                LblTotal.Text = FormatNumber(Math.Round(total, 0), 0)
                TxtTotalIva.Text = FormatNumber(Math.Round(total_iva, 0), 0)
                TxtTotalExento.Text = FormatNumber(Math.Round(exento, 0), 0)
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "Facturas", "CalcularTotal")
        End Try
        'Dim lbl_total = If(LblTotal.Text = "", 0, CType(LblTotal.Text, Integer))

        'Dim base = If(TxtTotalBase.Text = "", 0, TxtTotalBase.Text)
        'Dim neto = If(TxtTotalNeto.Text = "", 0, TxtTotalNeto.Text)
        'Dim flete = If(TxtFlete.Text = "", 0, GetValorFlete(TxtProdCodigo.Text))
        'Dim iva = If(TxtTotalIva.Text = "", 0, TxtTotalIva.Text)
        'Dim descuento As Integer

        'If Trim(TxtDescuento.Text) = "" Or Trim(TxtDescuento.Text) = "0" Then
        '    descuento = 0
        'Else
        '    descuento = descuento / 100
        'End If

        'LblTotal.Text = Math.Round(lbl_total - (lbl_total * descuento) + TxtProdTotal.Text)

        'Dim totalNeto = (TxtProdTotal.Text / (1 + (IVA / 100)))
        'totalNeto = totalNeto + neto

        'TxtTotalNeto.Text = Math.Round(totalNeto)

        'Dim totalBase = totalNeto
        'TxtTotalBase.Text = Math.Round(totalBase)

        'iva = LblTotal.Text - TxtTotalNeto.Text
        'TxtTotalIva.Text = Math.Round(iva)

    End Sub

    Private Function GetValorFlete(CodArti As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT flete FROM Articulos WHERE CodArti='{CodArti}' order by codarti asc"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            If reader.HasRows Then
                While reader.Read
                    Return reader("flete").ToString
                End While
            Else
                Return "articulo_no_encontrado"
            End If
            Return "error"
        End Using
    End Function

    Private Function SearchProduct(codigo As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT CodArti, Descripcion, Uni_Medida, PVenta, [Desc] AS descuento, C10 FROM Articulos WHERE CodArti='{codigo}' order by codarti asc"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader()
            If reader.HasRows Then
                While reader.Read
                    If reader("C10") = "S" Then
                        TxtProdDescripcion.Text = reader("Descripcion")
                        TxtProdUM.Text = reader("Uni_Medida")
                        TxtProdPrecio.Text = reader("PVenta")
                        TxtProdDesc.Text = 0 'reader("descuento")
                        Return "true"
                    Else
                        Return "no_active"
                    End If
                End While
            Else
                Return "no_exists"
            End If
            Return "false"
        End Using
    End Function

    Private Sub ObtenerDataCliente(rut As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql =
                    $"SELECT Clientes.Dv, UPPER(Clientes.Direccion) AS direccion, UPPER(Clientes.RSocial) AS rsocial, Clientes.Tipo_V, Clientes.Telefono, 
                    UPPER(Clientes.Giro) AS giro , UPPER(Comunas.nombre) AS comuna, UPPER(Provincias.nombre) AS provincia
                    FROM Clientes  
                    LEFT JOIN Comunas ON Comunas.idComuna = Clientes.id_comuna
                    LEFT JOIN Provincias ON Provincias.idProvincia = Clientes.id_provincia
                    WHERE Rut = '{rut}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                While reader.Read
                    TxtDv.Text = reader("Dv")
                    TxtDireccion.Text = reader("Direccion")
                    TxtRazonSocial.Text = reader("RSocial")
                    CmbTipoVehiculo.SelectedValue = reader("Tipo_V")
                    TxtTelefono.Text = reader("Telefono")
                    TxtGiro.Text = reader("Giro")
                    TxtComuna.Text = reader("comuna")
                    TxtProvincia.Text = reader("provincia")
                End While
            Catch ex As Exception
                RegistrarLog(ex.Message, "Facturas", "ObtenerDataCliente")
            End Try
        End Using
    End Sub

    Private Sub CmbFormaPago1_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbFormaPago1.SelectedValueChanged
        If CmbFormaPago1.SelectedValue Is Nothing Then
            LoadComboBoxFormaDePago2(1)
        Else
            LoadComboBoxFormaDePago2(CmbFormaPago1.SelectedValue)
        End If
        
    End Sub

    Private Sub DgvPdctosAgregados_CellMouseDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPdctosAgregados.CellDoubleClick
        If e.RowIndex = -1 Then
            Exit Sub
        End If
        Try
            Dim idproducto = DgvPdctosAgregados.Rows(e.RowIndex).Cells("idproducto").Value
            Dim esPromo = DgvPdctosAgregados.Rows(e.RowIndex).Cells("espromo").Value
            Dim Cantidad As Integer = DgvPdctosAgregados.Rows(e.RowIndex).Cells("Cantidad").Value
            Dim row As DataGridViewRow = DgvPdctosAgregados.Rows(e.RowIndex)
            If esPromo Then
                idproducto = idproducto.ToString.Replace("999000", "")
            End If
            Dim pregunta = "¿Desea quitar el producto '" & row.Cells("producto").Value & "' del carrito?"

            Dim a As New DialogOK With {
                .PREGUNTA = pregunta
            }

            If a.ShowDialog(Me) = DialogResult.OK Then
                DgvPdctosAgregados.Rows.Remove(row)
                'CalcularTotal()
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "Facturas", "DgvPdctosAgregados_CellClick")
        End Try
        
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If TxtRut.Text = "" And TDocumento <> 39 And TDocumento <> 41 Then
            MsgBox("No ha ingresado rut de cliente", vbOKOnly, "Sistema Facturación")
            TxtRut.Select()
            Exit Sub
        End If
        If TDocumento = 39 Or TDocumento = 41 Then
            MsgBox("No se puede generar documento", vbOKOnly, "Sistema Facturación")
            Exit Sub
        End If
            If DgvPdctosAgregados.Rows.Count > 0 Then
            Dim frm As New Solicitante(TxtRut.Text,TDocumento)
            Try
                frm.TopMost = True
                frm.StartPosition = FormStartPosition.CenterScreen
                frm.WindowState = FormWindowState.Normal
                If frm.ShowDialog(Me) = DialogResult.OK Then
                    SolicitanteRut = frm.TxtSolicitanteRut.Text
                    SolicitanteDv = frm.TxtSolicitanteDv.Text
                    SolicitanteNombre = frm.CmbSolicitantes.Text
                End If
            Catch ex As Exception
                MessageBox.Show("Error al generar reporte: " & ex.Message)
            End Try
            Dim existe = ExisteSolicitud()
            If existe = "false" Then
                RegistrarSolicitante()
            End If
            Dim facturaGuardada = GuardarFactura()
            If facturaGuardada = False Then
                Exit Sub
            End If
            For i = 0 To DgvPdctosAgregados.Rows.Count - 1
                RegistrarDetalleDTE(TxtNroFactura.Text, TDocumento, i,DgvPdctosAgregados,IVA)
            Next
            If GL_ADMIN = 1 Then
                UpdateCaja()
            End If
            ActualizarTablaConfigur(TxtNroFactura.Text, TDocumento)
            If ValidarReferencias() = True Then
                GuardarReferencia()
                Dim a As New ReportFacturacion(TxtNroFactura.Text,TDocumento) With {
                        .StartPosition = FormStartPosition.CenterScreen,
                        .TopMost = True
                    }
                a.ShowDialog(Me) 
                'Al finalizar limpia
                BtnReferencias.Visible = True
                ClearFields()
                DisabledFields(True)
            Else
                MsgBox("Verifique las fechas de las referencias asociadas, no deben ser mayor a la fecha del documento.", vbOKOnly, "Sistema Facturación")
            End If

        Else
            MsgBox("No se han ingresado productos", vbOKOnly, "Sistema Facturación")
            TxtProdCodigo.SelectAll()
        End If
    End Sub

    Private Sub RegistrarSolicitante()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim nroFact = "'" & TxtNroFactura.Text & "'"
                Dim solicitante = "'" & SolicitanteNombre & "'"
                Dim rut = "'" & SolicitanteRut & "'"
                Dim div = "'" & SolicitanteDv & "'"
                Dim envase = "'" & TxtEnvase.Text & "'"
                Dim tipodoc = "'" & TDocumento & "'"
                Dim rutP = "'" & TxtRut.Text & "'"
                Dim sql = "INSERT INTO solicitante ([nroFact], [solicitante], [rut], [div], [envase], [tipodoc], [rutP])" &
                $"VALUES({nroFact}, {solicitante}, {rut}, {div}, {envase}, {tipodoc}, {rutP})"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Facturas", "RegistrarSolicitante")
        End Try
        
    End Sub

    Private Function ExisteSolicitud()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM Solicitante WHERE rut ='{SolicitanteRut}' AND rutp = '{TxtRut.Text}' AND tipodoc='{TDocumento}' AND nroFact='{TxtNroFactura.Text}'"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader()
            If reader.HasRows Then
                Return "true"
            Else
                Return "false"
            End If
            Return "error"
        End Using
    End Function
    Private Function GuardarFactura()
        If ValidarCaf(TDocumento,TxtNroFactura.Text) Then
            Dim rutEmisor As String = BuscarEnParamBasicos("Rut") & "-" & BuscarEnParamBasicos("Dv")
            Dim folio As String = TxtNroFactura.Text
            Dim rutReceptor As String = TxtRut.Text & "-" & TxtDv.Text
            Dim rSocialReceptor As String = TxtRazonSocial.Text
            Dim monto As String = Format(LblTotal.Text, "0")
            Dim item As String = DgvPdctosAgregados.Rows(0).Cells(3).Value 'nombre del primer artículo
            Dim caf As String = GetCafXml(TDocumento, TxtNroFactura.Text)
            Dim Cpago As String = CmbFormaPago1.SelectedValue.ToString()
            Dim Fpago As String = CmbFormaPago2.SelectedValue.ToString()

            Dim obj As New CrearTed
            Dim TED = obj.Generar(rutEmisor, TDocumento, folio, rutReceptor, rSocialReceptor, monto, item, caf)
            'InsertTED(TED)
            Dim Fecha As DateTime = DateTime.ParseExact(TxtFechaEmitida.Text, "dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)
            Dim FechaEmi As String = Fecha.ToString("yyyy-MM-dd HH:mm:ss")
            Dim FechaVen As String = Fecha.ToString("yyyy-MM-dd")
            Dim Hora As String = DateTime.Now.ToString("HH:mm")
            'convertir en enteros
            Dim Neto As Integer = CInt(TxtTotalNeto.Text)
            Dim Iva As Integer = CInt(TxtTotalIva.Text)
            Dim Total As Integer = CInt(LblTotal.Text)
            Dim Exento As Integer = CInt(TxtTotalExento.Text)

            Dim DTEregistrada = RegistrarDte(folio, ted,TDocumento,Cpago,Fpago,rutReceptor,0,Neto,Iva,Total,CmbAtendedor.SelectedValue.ToString(),FechaEmi,FechaVen,Hora,Exento)
            Return True
        Else
            MsgBox("No tienes folios disponibles para el documento solicitado", vbOKOnly, "Sistema Facturación")
            Return False
        End If
    End Function


    Private Function GetDiaPago()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT DiaPago FROM Clientes WHERE Rut='{TxtRut.Text}'"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            If reader.HasRows Then
                While reader.Read
                    Return reader("DiaPago")
                End While
            Else
                Return "no_data"
            End If
            Return "error"
        End Using
    End Function

    Private Function GetCampoArticulo(CodArti As String, Column As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT {Column} FROM Articulos WHERE CodArti='{CodArti}'"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            If reader.HasRows Then
                While reader.Read
                    Return reader(Column)
                End While
            Else
                Return "no_data"
            End If
            Return "error"
        End Using
    End Function

    Private Function GetFechaTurno()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT fecha FROM turnos WHERE codcaja = {Gl_Caja}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            If reader.Read Then
                Return reader("fecha")
            End If
            Return "error"
        End Using
    End Function

    Private Function GetNumeroIslas()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT TOP 1 numeroIslas FROM estacion_de_Servicio"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            If reader.Read Then
                Return reader("numeroIslas")
            End If
        End Using
        Return "error"
    End Function

    Private Function GetValueTableImpuesto(Codigo As String, Column As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT {Column} FROM Impuesto WHERE Codigo='{Codigo}'"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            If reader.HasRows Then
                Return reader(Column)
            Else
                Return "0"
            End If
        End Using
    End Function

    Private Sub UpdateCaja()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"UPDATE Cajas SET nFactura='{TxtNroFactura.Text}' WHERE idcaja='{Gl_Caja}'"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            cmd.ExecuteNonQuery()
        End Using
    End Sub

    Private Sub BtnRecorrerDgv_Click(sender As Object, e As EventArgs)
        MsgBox(Gl_PRECIOBRUTO)
    End Sub

    Private Sub BtnReferencias_Click(sender As Object, e As EventArgs) Handles BtnReferencias.Click
        If frmReferencias Is Nothing Then
            frmReferencias =  New Referencias(TxtNroFactura.Text,TDocumento,Lectura) With {
                .StartPosition = FormStartPosition.CenterScreen,
                .TopMost = True
            }
        End If
        
        frmReferencias.ShowDialog(Me) 
    End Sub
    ' Función aparte que recibe el formulario
    Private Function ObtenerReferencias(frm As Referencias) As DataGridView
        Return frm.DgvReferencias
    End Function

    Private Function ValidarReferencias()
        Try
            If frmReferencias Is Nothing OrElse frmReferencias.DgvReferencias Is Nothing Then
                Return True ' o False, según lo que quieras devolver si no hay referencias
            End If
            Dim dgv = frmReferencias.DgvReferencias
            For i = 0 To dgv.RowCount - 1
                Dim fechaFilaActual = CType(dgv.Rows(i).Cells(2).Value, Date)
                If CType(TxtFechaEmitida.Text, Date) < fechaFilaActual Then
                    Return False
                ElseIf CType(TxtFechaEmitida.Text, Date) >= fechaFilaActual Then
                    Return True
                End If
            Next
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "Facturas", "ValidarReferencias")
            Return False
        End Try
    End Function

    Public Sub GuardarReferencia()
        Try
            If frmReferencias Is Nothing OrElse frmReferencias.DgvReferencias Is Nothing Then
                Exit Sub ' o False, según lo que quieras devolver si no hay referencias
            End If
            Dim dgv = frmReferencias.DgvReferencias
            For i = 0 To dgv.RowCount - 1
                Using mycon As New OdbcConnection(myStringConnection)
                    Dim nrofactura = TxtNroFactura.Text
                    Dim RefTipoDocumento = dgv.Rows(i).Cells(0).Value
                    Dim RefFolio = dgv.Rows(i).Cells(1).Value
                    Dim RefFecha = dgv.Rows(i).Cells(2).Value
                    Dim sql = "INSERT INTO Facturadas([NroFact],[NroGuia],[TpDocGuia],[tpDocFact],[Fecha])" &
                        $"VALUES({nrofactura}, '{RefFolio}', '{RefTipoDocumento}', {TDocumento}, '{RefFecha}') "
                    mycon.Open()
                    Dim cmd As New OdbcCommand(sql, mycon)
                    If RefTipoDocumento <> "" Then
                        cmd.ExecuteNonQuery()
                    End If
                End Using
            Next
        Catch ex As Exception
            RegistrarLog(ex.Message, "Facturas", "GuardarReferencia")
        End Try
    End Sub

    Private Sub TxtProdCodigo_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtProdCodigo.KeyDown
        If e.KeyCode = Keys.F1 Then
            FactListadoProductos.ShowDialog()
            TxtProdCodigo.Text = FactListadoProductos.LblCodArti.Text
        End If
    End Sub

    Private Sub TxtRut_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtRut.KeyDown
        If e.KeyCode = Keys.F1 Then
            FactListadoClientes.ShowDialog()
            TxtRut.Text = FactListadoClientes.LblRut.Text
            BuscarCliente()
        End If
    End Sub

    Private Sub Btn_BuscarFactura_Click(sender As Object, e As EventArgs) Handles Btn_BuscarFactura.Click
        FacturasBuscar.ShowDialog()
        If BuscarFactura(FacturasBuscar.TxtCodigoFactura.Text) = "facturada_no_encontrada" Then
        Else
            BuscarCliente()
            'Close()
        End If
    End Sub

    Private Sub BtnImprimir_Click(sender As Object, e As EventArgs) Handles BtnImprimir.Click
        Dim a As New ReportFacturacion(TxtNroFactura.Text,TDocumento) With {
                .StartPosition = FormStartPosition.CenterScreen,
                .TopMost = True
            }
        a.Show(Me) 
    End Sub



    Private Sub BtnNuevo_Click(sender As Object, e As EventArgs) Handles BtnNuevo.Click
        BtnReferencias.Visible = True
        ClearFields()
        DisabledFields(True)
    End Sub

    Public Function BuscarFactura(NroFactura As String, Optional action As String = "")
        If NroFactura = "" Then
            MsgBox("No se ha ingresado el número de documento", vbOKOnly, "Sistema Facturación")
            Return "facturada_no_encontrada"
        End If
        Dim filter As String
        Dim top As String = ""
        Select Case action
            Case "next"
                top = "TOP 1"
                select Case TDocumento
                    Case 61
                        filter = $"WHERE e.NroCred > {NroFactura} and e.Tpdoc='{TDocumento}'"
                    Case else 
                        filter = $"WHERE e.NroFact > {NroFactura} and e.Tpdoc='{TDocumento}'"
                End Select
                
            Case "prev"
                top = "TOP 1"
                select Case TDocumento
                    Case 61
                        filter = $"WHERE e.NroCred < {NroFactura} and e.Tpdoc='{TDocumento}' ORDER BY NroFact DESC"
                    Case else 
                        filter = $"WHERE e.NroFact < {NroFactura} and e.Tpdoc='{TDocumento}' ORDER BY NroFact DESC"
                End Select
                
            Case Else
                select Case TDocumento
                    Case 61
                        filter = $"WHERE e.NroCred = {NroFactura} and e.Tpdoc='{TDocumento}' ORDER BY NroFact DESC"
                    Case else 
                        filter = $"WHERE e.NroFact = {NroFactura} and e.Tpdoc='{TDocumento}' ORDER BY NroFact DESC"
                End Select
        End Select
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT {top} FORMAT(e.NroFact,'0000000000') AS NROFACT, e.RutCli, e.Base AS TOTAL_BASE, e.Neto AS TOTAL_NETO, " &
                    "e.MontoImp1 AS TOTAL_IVA, e.Total AS TOTAL, e.Observ AS OBS, FORMAT(e.FechaEmi, 'dd/MM/yyyy') AS FECHA_EMI, " &
                    "e.Emitida, e.Turno,e.Exento " &
                $"FROM EncFactura e {filter}"
            select Case TDocumento
                Case 33
                    sql = $"SELECT {top} FORMAT(e.NroFact,'0000000000') AS NROFACT, e.RutCli, e.Base AS TOTAL_BASE, e.Neto AS TOTAL_NETO, " &
                    "e.MontoImp1 AS TOTAL_IVA, e.Total AS TOTAL, e.Observ AS OBS, FORMAT(e.FechaEmi, 'dd/MM/yyyy') AS FECHA_EMI, " &
                    "e.Emitida, e.Turno,e.Exento " &
                    $"FROM EncFactura e {filter}"
                Case 34
                    sql = $"SELECT {top} FORMAT(e.NroFact,'0000000000') AS NROFACT, e.RutCli, e.Base AS TOTAL_BASE, e.Neto AS TOTAL_NETO, " &
                    "e.MontoImp1 AS TOTAL_IVA, e.Total AS TOTAL, e.Observ AS OBS, FORMAT(e.FechaEmi, 'dd/MM/yyyy') AS FECHA_EMI, " &
                    "e.Emitida, e.Turno,e.Exento " &
                    $"FROM EncFactura e {filter}"
                case 52
                    sql = $"SELECT {top} FORMAT(e.NroFact,'0000000000') AS NROFACT, e.RutCli, e.Base AS TOTAL_BASE, e.Neto AS TOTAL_NETO, " &
                    "e.MontoImp1 AS TOTAL_IVA, e.Total AS TOTAL, e.Observ AS OBS, FORMAT(e.FechaEmi, 'dd/MM/yyyy') AS FECHA_EMI, " &
                    "e.Emitida, e.Turno,e.Exento " &
                    $"FROM EncDespacho e {filter}"
                case 61
                    sql = $"SELECT {top} FORMAT(e.NroCred,'0000000000') AS NROFACT, e.RutCli, e.Base AS TOTAL_BASE, e.Neto AS TOTAL_NETO, " &
                    "e.MontoImp1 AS TOTAL_IVA, e.Total AS TOTAL, e.Observ AS OBS, FORMAT(e.FechaEmi, 'dd/MM/yyyy') AS FECHA_EMI, " &
                    "1 as Emitida, e.Turno,e.Exento " &
                    $"FROM Enc_Credito e {filter}"
                Case 39,41
                    sql = $"SELECT {top} FORMAT(e.NroFact,'0000000000') AS NROFACT, e.RutCli, e.Total -  (e.MontoImp1 + e.Exento) AS TOTAL_BASE, e.Total -  (e.MontoImp1 + e.Exento) AS TOTAL_NETO, e.MontoImp1 AS TOTAL_IVA, e.Total AS TOTAL, e.Observ AS OBS, FORMAT(e.FechaEmi, 'dd/MM/yyyy') AS FECHA_EMI, e.Emitida, e.idturno as Turno,e.Exento " &
                    $"FROM EncBoleta e {filter}"
            End Select
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            If reader.HasRows Then
                TxtNroFactura.Text = reader("NROFACT").ToString
                TxtRut.Text = reader("RutCli").ToString
                TxtFechaEmitida.Text = reader("FECHA_EMI").ToString
                TxtObservacion.Text = reader("OBS").ToString
                CmbEmitida.SelectedIndex = If(reader("Emitida") <> 0, reader("Emitida"), -1)
                Dim turno As Integer = Convert.ToInt32(reader("Turno"))
                CmbTurno.Enabled =True
                If turno > 0 Then
                    CmbTurno.SelectedValue = turno
                Else
                    CmbTurno.SelectedIndex = -1
                End If



                TxtTotalBase.Text = reader("TOTAL_BASE").ToString
                TxtTotalIva.Text = reader("TOTAL_IVA").ToString
                TxtTotalNeto.Text = reader("TOTAL_NETO").ToString
                LblTotal.Text = reader("TOTAL").ToString
                TxtTotalExento.Text = reader("Exento").ToString
                LoadDatagrid(reader("NROFACT").ToString)
                Lectura = True
                DisabledFields(False)
                LblEstadoSII.Text = ObtenerEstadoDTE(TxtNroFactura.Text, TDocumento)
                Select Case LblEstadoSII.Text
                    Case "DOK","RPR","RLV"
                        LblEstadoSII.ForeColor = Color.Green
                    Case "RCH","FAU"
                        LblEstadoSII.ForeColor = Color.Red
                    Case Else
                        LblEstadoSII.Text = "SIN ESTADO SII"
                        LblEstadoSII.ForeColor = Color.Black
                End Select
                If TDocumento = 33 Or TDocumento = 34 Or TDocumento = 39 Then
                    LblDocAnulado.Text = EstadoconNC(TxtNroFactura.Text, TDocumento)
                    If LblDocAnulado.Text <> "" Then
                        LblDocAnulado.ForeColor = Color.Red
                        LblDocAnulado.Visible = True
                        BtnAnular.Enabled = False
                    Else
                        LblDocAnulado.Visible = False
                        BtnAnular.Enabled = True
                    End If
                Else
                    If TDocumento = 61 Then
                        BtnAnular.Enabled = False
                    Else
                        If TDocumento = 52 Then
                            LblDocAnulado.ForeColor = Color.Red
                            LblDocAnulado.Text = EstadoGuia(TxtNroFactura.Text, TDocumento)
                            LblDocAnulado.Visible = True
                        Else
                             LblDocAnulado.Visible = False
                        End If
                       
                    End If
                    
                End if
                Return "factura_encontrada"
            Else
                MsgBox("No se ha encontrado el documento indicado", vbOKOnly, "Sistema Facturación")
                Lectura = False
                Return "facturada_no_encontrada"
            End If
        End Using
    End Function

    Private Sub LoadDatagrid(NroFactura As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = "SELECT CASE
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
            Select Case TDocumento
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
                Case 39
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
                        END AS Descripcion, d.Unitario AS PRECIO, d.[Desc] AS DESCUENTO, d.TotReal AS TOTAL,d.espromo as ESPROMO,d.idpromo as IDPROMO " &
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
                        END AS CodPorImp3, d.MontoNeto - d.MontoExento as NETO,d.MontoIVA as IVA " &
                        "FROM DetBoleta d " &
                        "LEFT JOIN Articulos ON Articulos.CodArti = d.CodArticulo " &
                        "left join promociones on promociones.id = d.idpromo " &
                        "WHERE d.NroFact = ? and d.Tpdoc=?"
                Case 61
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
                        "FROM Det_credito d " &
                        "LEFT JOIN Articulos ON Articulos.CodArti = d.CodArticulo " &
                        "left join promociones on promociones.id = d.idpromo " &
                        "WHERE d.NroCred = ? and d.Tpdoc=?"
            End Select
            DgvPdctosAgregados.Rows.Clear()
            Using cmd As New OdbcCommand(sql, mycon)
                cmd.Parameters.AddWithValue("@NroFact", cint(NroFactura))
                cmd.Parameters.AddWithValue("@Tpdoc", TDocumento)
                mycon.Open()
                Using reader = cmd.ExecuteReader()
                    While reader.Read()
                        AgregarFilaArticulo(reader, reader("Cantidad"),DgvPdctosAgregados,Me)
                    End While
                End Using
            End Using
            
        End Using
    End Sub

    Private Sub DisabledFields(ByRef Enabled As Boolean)
        'BtnReferencias.Enabled = Enabled
        'combobox
        CmbSucursales.Enabled = Enabled
        CmbTipoVehiculo.Enabled = Enabled
        CmbBodega.Enabled = Enabled
        CmbAtendedor.Enabled = Enabled
        CmbFormaPago1.Enabled = Enabled
        CmbFormaPago2.Enabled = Enabled
        CmbEmitida.Enabled = Enabled
        CmbTurno.Enabled = Enabled
        'textbox
        GroupCliente.Enabled = Enabled
        GroupComunas.Enabled = Enabled
        GroupPatente.Enabled = Enabled
        GroupBox8.Enabled = Enabled
        TxtObservacion.Enabled = Enabled
        TxtFechaEmitida.Enabled = Enabled

        DgvPdctosAgregados.Enabled = Enabled
        TxtProdCodigo.Enabled = Enabled
        TxtProdCantidad.Enabled = Enabled
        TxtProdPrecio.Enabled = False 'Enabled
        TxtProdTotal.Enabled = Enabled

        TxtNroFactura.Enabled = Enabled

        TxtDescuento.Enabled = Enabled
        TxtFlete.Enabled = Enabled
        TxtRecargo.Enabled = Enabled

        BtnAnular.Enabled = Not Enabled 
        BtnGuardar.Enabled = Enabled 
        If TDocumento = 61 Then
            BtnNuevo.Enabled = False
            BtnAnular.Enabled = False
            BtnGuardar.Enabled = False
        End If

    End Sub

    Private Sub ClearFields()
        'Información Cliente
        TxtRut.Text = ""
        TxtDv.Text = ""
        TxtRazonSocial.Text = ""
        TxtDireccion.Text = ""
        TxtGiro.Text = ""
        TxtTelefono.Text = ""
        CmbSucursales.SelectedIndex = 0
        CmbTipoVehiculo.SelectedIndex = 0
        CmbFormaPago1.SelectedIndex = 0
        CmbFormaPago2.SelectedIndex = 0
        'ubicacion
        TxtComuna.Text = ""
        TxtProvincia.Text = ""
        'Otros
        TxtEnvase.Text = ""
        TxtPatente.Text = ""
        TxtObservacion.Text = ""
        CmbBodega.SelectedIndex = 0
        CmbAtendedor.SelectedIndex = 0
        RdTipoPrecioVenta.Checked = False
        RdTipoPrecioDistribuidor.Checked = False
        RdTipoPrecioMayorista.Checked = False

        DgvPdctosAgregados.Rows.Clear()
        TxtNroFactura.Text = ObtenerNroDte(TDocumento)
        TxtFechaEmitida.Text = Format(Date.Now, "dd/MM/yyyy")
        CmbEmitida.SelectedIndex = 1
        CmbTurno.SelectedIndex = 1

        TxtTotalBase.Text = ""
        TxtTotalIva.Text = ""
        TxtTotalNeto.Text = ""
        LblTotal.Text = ""
        TxtTotalExento.Text = ""

        'combobox
        CmbSucursales.Enabled = True
        CmbTipoVehiculo.Enabled = True
        CmbBodega.Enabled = True
        CmbAtendedor.Enabled = True
        CmbFormaPago1.Enabled = True
        CmbFormaPago2.Enabled = True
        CmbEmitida.Enabled = True
        CmbTurno.Enabled = True

        'textbox
        GroupCliente.Enabled = True
        GroupComunas.Enabled = True
        GroupPatente.Enabled = True
        GroupBox8.Enabled = True

        TxtObservacion.Enabled = True
        TxtFechaEmitida.Enabled = True

        'buttons
        BtnGuardar.Enabled = True
        BtnAnular.Enabled = False

        'datagridview
        DgvPdctosAgregados.Enabled = True
        Panel1.Enabled = True

        DgvPdctosAgregados.Enabled = True
        TxtProdCodigo.Enabled = True
        TxtProdCantidad.Enabled = True
        TxtProdPrecio.Enabled = False
        TxtProdTotal.Enabled = True
        Lectura = False
        LblEstadoSII.Text = ""
        LblDocAnulado.Text = ""
    End Sub

    Private Sub BtnSiguiente_Click(sender As Object, e As EventArgs) Handles BtnSiguiente.Click
        BuscarFactura(TxtNroFactura.Text, "next")
        BuscarCliente()
    End Sub

    Private Sub BtnAnterior_Click(sender As Object, e As EventArgs) Handles BtnAnterior.Click
        BuscarFactura(TxtNroFactura.Text, "prev")
        BuscarCliente()
    End Sub

    Private Sub TxtNroFactura_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtNroFactura.KeyPress
        SoloNumerico(e)
    End Sub

    Private Sub TxtNroFactura_LostFocus(sender As Object, e As EventArgs) Handles TxtNroFactura.LostFocus
        Dim fexiste = DTEExiste(TxtNroFactura.Text,TDocumento)
        If fexiste = True Then
            MsgBox("Factura ya emitida", vbCritical, "Sistema de Facturación")
            TxtNroFactura.Text= ObtenerNroDte(TDocumento)
        End If
    End Sub



    Private Sub TxtNroFactura_TextChanged(sender As Object, e As EventArgs) Handles TxtNroFactura.TextChanged
        Dim fexiste = DTEExiste(TxtNroFactura.Text,TDocumento)
        If fexiste = True Then
            Me.ATTR_DocumentoActualExiste = True
            TxtProdCodigo.Enabled = False
            TxtProdCantidad.Enabled = False
            TxtProdPrecio.Enabled = False
            TxtProdTotal.Enabled = False

            BtnImprimir.Enabled = True
        Else
            Me.ATTR_DocumentoActualExiste = False
            TxtProdCodigo.Enabled = True
            TxtProdCantidad.Enabled = True
            TxtProdPrecio.Enabled = False
            TxtProdTotal.Enabled = True

            BtnImprimir.Enabled = False
        End If
    End Sub

    Private Sub BtnAnular_Click(sender As Object, e As EventArgs) Handles BtnAnular.Click
        Try
            Dim respuesta
            'Validar Estado SII
            LblEstadoSII.Text = ObtenerEstadoDTE(TxtNroFactura.Text, TDocumento)
                Select Case LblEstadoSII.Text
                    Case "DOK","RPR","RLV"
                    Case Else
                        respuesta = MsgBox("El documento no tiene estado SII",  vbYes, "Anular Factura")
                        If respuesta = vbOK Then
                            Exit Sub
                        End If
                End Select
            Select Case TDocumento
                Case 33, 34
                    respuesta = MsgBox("¿Está seguro que desea anular la factura?", vbYesNo + vbQuestion, "Anular Factura")
                    If respuesta = vbYes Then
                        LblDocAnulado.Text = EstadoconNC(TxtNroFactura.Text, TDocumento)
                        If LblDocAnulado.Text <> "" Then
                            LblDocAnulado.ForeColor = Color.Red
                            LblDocAnulado.Visible = True
                            BtnAnular.Enabled = False
                            respuesta = MsgBox("La factura : " & TxtNroFactura.Text & " se encuentra anulada",  vbYes, "Anular Factura")
                            If respuesta = vbOK Then
                                Exit Sub
                            End If
                        Else
                            LblDocAnulado.Visible = False
                            BtnAnular.Enabled = True
                        End If
                        Dim Pagada As String = BuscaBasicos("Pagada", "EncFactura", " where NroFact='" & TxtNroFactura.Text & "' and Tpdoc='" & TDocumento & "'")
                        If Pagada = "1" Then
                            respuesta = MsgBox("La factura : " & TxtNroFactura.Text & " se encuentra cancelada,esta seguro de continuar",  vbYesNo + vbQuestion, "Anular Factura")
                            If respuesta = vbNo Then
                                Exit Sub
                            End If
                        End If
                        Dim Total As String = LblTotal.Text
                        'Obtener el primer item de la tabla DgvProductos
                        Dim PrimerItem As String = DgvPdctosAgregados.Rows(0).Cells(6).Value.ToString()
                        Dim a As New AnulaDTE(TxtNroFactura.Text,TDocumento,TxtRut.Text,PrimerItem,Total,DgvPdctosAgregados) With {
                                .StartPosition = FormStartPosition.CenterScreen,
                                .TopMost = True
                            }
                        a.ShowDialog(Me) 
                        LblDocAnulado.Text = EstadoconNC(TxtNroFactura.Text, TDocumento)
                    End If
                Case 52
                    respuesta = MsgBox("¿Está seguro que desea anular esta Guía de Despacho?", vbYesNo + vbQuestion, "Anular Guía")
                    If respuesta = vbYes Then
                        LblDocAnulado.Text = EstadoGuia(TxtNroFactura.Text, TDocumento)
                        If LblDocAnulado.Text <> "" Then
                            LblDocAnulado.ForeColor = Color.Red
                            LblDocAnulado.Visible = True
                            BtnAnular.Enabled = False
                            respuesta = MsgBox("La Guía : " & TxtNroFactura.Text & " se encuentra anulada",  vbYes, "Anular Guía")
                            If respuesta = vbOK Then
                                Exit Sub
                            End If
                        Else
                            LblDocAnulado.Visible = False
                            BtnAnular.Enabled = True
                        End If
                        DescontarInventario(TxtNroFactura.Text, TDocumento, TxtNroFactura.Text, TDocumento)
                        Dim NewReg As String = 2
                        Dim sql As String = ""
                        sql = "UPDATE Encdespacho SET Nula=1,newReg = " & NewReg & " WHERE NroFact = " & CStr(TxtNroFactura.Text) & " and TpDoc = " & CStr(TDocumento) & ""
                        Ejecutar_Sql(sql)
                        Dim tipoD As String = "M"
                        sql = "delete from guiasTCT WHERE tipo = '" & tipoD & "' and  guiaSal = " & CStr(TxtNroFactura.Text)
                        Ejecutar_Sql(sql)
                        tipoD = "S"
                        sql = "delete from guiasStg WHERE tipo = '" & tipoD & "' and  guiaSal = " & CStr(TxtNroFactura.Text)
                        Ejecutar_Sql(sql)

                        MsgBox("Guia Anulada")
                        LblDocAnulado.Text = EstadoGuia(TxtNroFactura.Text, TDocumento)
                    End If
                Case 39, 41
                    respuesta = MsgBox("¿Está seguro que desea anular la boleta?", vbYesNo + vbQuestion, "Anular Boleta")
                    If respuesta = vbYes Then
                        LblDocAnulado.Text = EstadoconNC(TxtNroFactura.Text, TDocumento)
                        If LblDocAnulado.Text <> "" Then
                            LblDocAnulado.ForeColor = Color.Red
                            LblDocAnulado.Visible = True
                            BtnAnular.Enabled = False
                            respuesta = MsgBox("La factura : " & TxtNroFactura.Text & " se encuentra anulada",  vbYes, "Anular Boleta")
                            If respuesta = vbOK Then
                                Exit Sub
                            End If
                        Else
                            LblDocAnulado.Visible = False
                            BtnAnular.Enabled = True
                        End If
                        Dim Pagada As String = BuscaBasicos("Pagada", "EncBoleta", " where NroFact='" & TxtNroFactura.Text & "' and Tpdoc='" & TDocumento & "'")
                        If Pagada = "1" Then
                            respuesta = MsgBox("La Boleta : " & TxtNroFactura.Text & " se encuentra cancelada,esta seguro de continuar",  vbYesNo + vbQuestion, "Anular Factura")
                            If respuesta = vbNo Then
                                Exit Sub
                            End If
                        End If
                        Dim Total As String = LblTotal.Text
                        'Obtener el primer item de la tabla DgvProductos
                        Dim PrimerItem As String = DgvPdctosAgregados.Rows(0).Cells(6).Value.ToString()
                        Dim a As New AnulaDTE(TxtNroFactura.Text,TDocumento,TxtRut.Text,PrimerItem,Total,DgvPdctosAgregados) With {
                                .StartPosition = FormStartPosition.CenterScreen,
                                .TopMost = True
                            }
                        a.ShowDialog(Me) 
                        LblDocAnulado.Text = EstadoconNC(TxtNroFactura.Text, TDocumento)
                    End If
            End Select
            BtnNuevo.PerformClick
        Catch ex As Exception
             RegistrarLog(ex.Message, "Facturas", "BtnAnular")
        End Try
    End Sub

End Class