Imports System.Data.Common
Imports System.Data.Odbc
Imports System.Data.SqlClient
Imports System.Diagnostics.Eventing.Reader
Imports System.Globalization
Imports System.IO
Imports System.Management.Instrumentation
Imports System.Reflection
Imports System.Threading
Imports System.Windows.Forms
Imports GenerarTed
Imports Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel
Imports Newtonsoft.Json.Linq

Public Class Caja
    Dim path As String = Environment.CurrentDirectory()
    Private MASVENDIDOS_DIASDESDE = -90 'se consideraran 
    Private MASVENDIDOS_HHMIN = 0 'desde x hora
    Private MASVENDIDOS_HHMAX = 0 'hasta x hora
    Private _dteDefectoCaja As String = "B"
    Private Sub Caja_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        WindowState = FormWindowState.Maximized
        AddHandler ThemeManager.PaletteChanged, AddressOf AplicarEstiloCaja
        AplicarEstiloCaja()
        PoblarDgvPromociones()
        CenterToScreen()
        TabsProductos.SelectedTab = TabPage1
        TxtBusqueda.Select()
        'Obtener turno actual
        'LblTurno.Text = DateTime.Now.ToString("dd/MM/yyyy")
        ActualizarTurno()
        AplicarConfigDocumentosCaja()
        
        'config datagridview
        DgvPdctosAgregados.Columns("total").DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-US")
        DgvPdctosAgregados.Columns("total").DefaultCellStyle.Format = "C0"
        DgvPdctosAgregados.Columns("preciounidad").DefaultCellStyle.FormatProvider = CultureInfo.GetCultureInfo("en-US")
        DgvPdctosAgregados.Columns("preciounidad").DefaultCellStyle.Format = "C0"
        'SetConfigCmbAtendedores()
        'SetIniCmbAtendedores()
        VendedoresApertura()
        SetConfigMasVendidos()
        RenderRBMasVendidos()
        PoblarDgvDepartamentos("")
    End Sub

    Public Sub AplicarEstiloCaja()
        Me.BackColor = ColorBgMain
        SplitContainer1.BackColor = ColorBgMain
        SplitContainer1.Panel1.BackColor = ColorBgMain
        SplitContainer1.Panel2.BackColor = ColorBgMain
        ApplyTheme(Me)
        StyleCardPanel(Panel2, 12)
        If DgvPdctosAgregados.Left < 8 Then
            DgvPdctosAgregados.Left = 8
            DgvPdctosAgregados.Top = 8
            DgvPdctosAgregados.Width = Panel2.ClientSize.Width - 16
            DgvPdctosAgregados.Height = TableLayoutPanel1.Top - 12
        End If
        StyleCardPanel(Panel4, 10, ColorTotalBg, ColorTotalBorder)
        StyleCardPanel(Panel5, 12)
        StyleCardPanel(PanelClientes, 10, ColorSurfaceAlt, ColorBorder)

        ' Evitar que SplitContainer1 y TableLayoutPanel3 sobresalgan de las esquinas redondeadas de Panel5
        If SplitContainer1.Left < 8 Then
            SplitContainer1.Left = 8
            SplitContainer1.Width = Panel5.ClientSize.Width - 16
            SplitContainer1.Height = Panel5.ClientSize.Height - SplitContainer1.Top - 8
        End If

        ' Limpiar PanelClientes y sus botones (Cambiar / Quitar)
        TableLayoutPanel4.CellBorderStyle = TableLayoutPanelCellBorderStyle.None
        TableLayoutPanel4.BackColor = ColorSurfaceAlt
        TableLayoutPanel4.Location = New Point(8, 4)
        TableLayoutPanel4.Size = New Size(Math.Max(280, PanelClientes.Width - 118), PanelClientes.Height - 8)
        For Each c As Control In TableLayoutPanel4.Controls
            c.BackColor = ColorSurfaceAlt
        Next
        BtnCambiarClienteSeleccionado.BackgroundImage = Nothing
        BtnCambiarClienteSeleccionado.Text = "Cambiar"
        BtnCambiarClienteSeleccionado.SetBounds(PanelClientes.Width - 104, 8, 94, 26)
        StyleButtonCustom(BtnCambiarClienteSeleccionado, ColorPrimary, ColorPrimaryHover, ColorPrimaryDown, Color.White, Nothing, 7)
        BtnCambiarClienteSeleccionado.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)

        BtnQuitarClienteSeleccionado.Text = "Quitar"
        BtnQuitarClienteSeleccionado.SetBounds(PanelClientes.Width - 104, 38, 94, 26)
        StyleButtonCustom(BtnQuitarClienteSeleccionado, ColorDanger, ColorDangerHover, ColorDangerDown, Color.White, Nothing, 7)
        BtnQuitarClienteSeleccionado.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)

        ' Header superior oscuro limpio y alineado
        Panel1.BackColor = ColorSurface
        Panel1.Location = New Point(11, Panel1.Location.Y)
        Label7.BackColor = ColorSurface
        Label7.ForeColor = ColorTextSecondary
        Label7.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        Label7.AutoSize = True
        Label7.Location = New Point(14, 14)

        TxtNroBoleta.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)
        TxtNroBoleta.BackColor = ColorSurfaceAlt
        TxtNroBoleta.ForeColor = ColorTextPrimary
        TxtNroBoleta.BorderStyle = BorderStyle.FixedSingle
        TxtNroBoleta.TextAlign = HorizontalAlignment.Center
        TxtNroBoleta.SetBounds(112, 11, 116, 26)

        Label3.BackColor = ColorSurface
        Label3.ForeColor = ColorTextSecondary
        Label3.Font = New Font("Segoe UI", 10.0F, FontStyle.Regular)
        Label3.Text = "Atendedor:"
        Label3.Location = New Point(246, 15)

        BtnVendedor.SetBounds(326, 9, 190, 30)
        StyleButtonCustom(BtnVendedor, ColorBadgeBg, ColorGridSelection, ColorPrimaryDown, ColorBadgeText, ColorBadgeBorder, 8)
        BtnVendedor.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)

        LblTurnoNombre.BackColor = ColorSurface
        LblTurnoNombre.ForeColor = ColorTextPrimary
        LblTurnoNombre.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        LblTurnoNombre.Location = New Point(534, 15)

        ' Alinear barra de búsqueda y botón Añadir
        TxtCantidad.Font = New Font("Segoe UI", 11.0F, FontStyle.Regular)
        TxtBusqueda.Font = New Font("Segoe UI", 11.0F, FontStyle.Regular)
        TxtCantidad.SetBounds(12, 12, 52, 27)
        TxtBusqueda.SetBounds(72, 12, 268, 27)
        BtnAñadir.SetBounds(348, 11, 88, 29)

        TableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.None
        TableLayoutPanel1.BackColor = ColorSurface
        TableLayoutPanel3.CellBorderStyle = TableLayoutPanelCellBorderStyle.None
        TableLayoutPanel3.BackColor = ColorSurface
        Label6.BackColor = ColorSurface
        Label6.ForeColor = ColorTextSecondary
        LblTurno.BackColor = ColorSurface
        LblTurno.ForeColor = ColorTextPrimary
        PanelMasVendidos.BackColor = ColorSurface
        PanelRapido.BackColor = ColorSurface
        ApplyDarkScrollbar(PanelMasVendidos)
        ApplyDarkScrollbar(PanelRapido)
        If PanelMasVendidos.Top < 0 Then
            PanelMasVendidos.Height -= (4 - PanelMasVendidos.Top)
            PanelMasVendidos.Top = 4
        End If

        Label2.BackColor = ColorTotalBg
        Label2.ForeColor = ColorBadgeText
        Label13.BackColor = ColorTotalBg
        Label13.ForeColor = ColorTextPrimary
        LblTotal.BackColor = ColorTotalBg
        LblTotal.ForeColor = ColorTextPrimary
        LblTotalBase.ForeColor = ColorTextSecondary
        LblTotalIva.ForeColor = ColorTextSecondary
    End Sub

    Public Sub ActualizarTurno()
        LblTurnoNombre.Text = IIf(GL_TURNO = 0, "Ningún turno iniciado", "TURNO " & GL_TURNO)
        LblTurno.Text = Gl_FechaTurno
    End Sub

    '39/41 = Boleta
    '33/34 = Factura
    '52 = GFactura
    Private TIPODOCUMENTO = 1
    Private CEDIBLE = 1
    Private IVA = GetTasaByCod("IVA")
    Private NUMERODTE As Integer
    Public FORMAPAGOSELECCIONADO As Integer
    Public PAGOEFECTIVO As Integer
    Public VUELTO As Integer
    Public TOTALAPAGAR As Integer = 0
    Public TOTALIVAMONTO As Integer = 0
    Public TOTALEXENTOMONTO As Integer = 0
    
    'Datos clienes desde Form FormaPago
    Public CLIENTE_SELECCIONADO = False
    Public CLIENTE_SELECCIONADO_RUT
    Public CLIENTE_SELECCIONADO_DV

    Private Sub SetConfigMasVendidos()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT TOP 1 * FROM PromosBloquesHorario 
                WHERE DATEPART(HOUR ,(CAST(GETDATE() AS TIME))) >= hdesde 
                AND DATEPART(HOUR ,(CAST(GETDATE() AS TIME))) <= hhasta"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    While reader.Read
                        MASVENDIDOS_HHMIN = reader("hdesde")
                        MASVENDIDOS_HHMAX = reader("hhasta")
                    End While
                    LblRangoMasVendido.Text = "Productos más vendidos desde las " & MASVENDIDOS_HHMIN & ":00 hasta las " & MASVENDIDOS_HHMAX & ":00 en los últimos " & MASVENDIDOS_DIASDESDE * -1 & " días."
                End If
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "SetConfigMasVendidos")
        End Try
    End Sub

    Private Sub PoblarDgvPromociones()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = "SELECT p.id, p.nombre, p.precio AS precioPromo, " &
                            "STUFF((SELECT ' + ' + b.Descripcion " &
                                  "From Articulos b " &
                                  "Left Join productos_promociones pp ON pp.idProducto = b.CodArti " &
                                  "WHERE b.CodArti = pp.idProducto  " &
                                  "AND pp.idPromocion = p.id " &
                                  "FOR XML PATH('')), 1, 3, '') AS productos " &
                        "FROM promociones p where p.activo=1 " &
                        "GROUP BY p.id, p.nombre, p.precio "
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Dim margen_izq = 0
                    Dim margen_arriba = 10
                    Dim posicion_columna = 0
                    ' --- Cálculo dinámico ---
                    Dim anchoDisponible As Integer = TabPage2.ClientSize.Width - 40 ' margen lateral
                    Dim anchoBoton As Integer = 140 ' valor base
                    Dim productos_por_fila As Integer = Math.Max(1, anchoDisponible \ anchoBoton)
                    Dim contador_resultados = 0
                    Dim id_producto_unico = Nothing
                    Dim nombre_item = ""
                    While reader.Read
                        contador_resultados = contador_resultados + 1
                        posicion_columna = posicion_columna + 1
                        If posicion_columna = 1 Then
                            margen_izq = 20
                        Else
                            margen_izq = margen_izq + 150
                        End If

                        nombre_item = reader("nombre") '& " " & reader("productos") & vbNewLine & "[$" & reader("precioPromo") & "]"

                        'DibujarRbPromociones(reader("id"), nombre_item, margen_izq, margen_arriba)
                        DibujarBtn(reader("id"),nombre_item,reader("precioPromo"),True, margen_izq, margen_arriba,TabPage2)
                        If posicion_columna = productos_por_fila Then
                            margen_arriba = margen_arriba + anchoBoton
                            margen_izq = 0
                            posicion_columna = 0
                        End If
                        id_producto_unico = reader("id")
                    End While
                    If contador_resultados = 1 Then
                        AgregarProductosCarrito(id_producto_unico,TxtCantidad.Text,DgvPdctosAgregados,False,owner:= Me)
                        CalcularTotal()
                    End If
                End If
            Catch ex As Exception
                RegistrarLog(ex.Message, "Caja", "PoblarDgvPromociones")
            End Try
        End Using
    End Sub

    Private Sub PoblarDgvDepartamentos(ByRef coddepto As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim margen_izq = 20
                Dim margen_arriba = 10
                Dim posicion_columna = 0
                ' --- Cálculo dinámico ---
                Dim anchoDisponible As Integer = TabPage5.ClientSize.Width - 40 ' margen lateral
                Dim anchoBoton As Integer = 150 ' valor base
                Dim productos_por_fila As Integer = Math.Max(1, anchoDisponible \ anchoBoton)


                Dim contador_resultados = 0
                Dim id_producto_unico = Nothing
                Dim nombre_item = ""
                Dim sql = "select d.CodDepto as id, d.Descripcion as nombre, 0 as precioPromo from Departamentos d left join iconos i on d.Imagen = i.id where menuRapido = 1"
                If coddepto <> "" Then
                    sql = "select CodArti AS id,Descripcion as nombre,PVenta as preciopromo from Articulos where BTS=1 AND C10='S' AND CodDepto = " & coddepto
                End If
                PanelRapido.Controls.Clear
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                   
                    While reader.Read
                        contador_resultados = contador_resultados + 1
                        posicion_columna = posicion_columna + 1
                        If posicion_columna = 1 Then
                            margen_izq = 20
                        Else
                            margen_izq = margen_izq + anchoBoton
                        End If

                        nombre_item = reader("nombre") '& " " & reader("productos") & vbNewLine & "[$" & reader("precioPromo") & "]"

                        'DibujarRbPromociones(reader("id"), nombre_item, margen_izq, margen_arriba)
                        If coddepto <> "" Then
                            DibujarBtn(reader("id"),nombre_item,reader("precioPromo"),False, margen_izq, margen_arriba,TabPage5)
                        Else
                            
                            DibujarBtnDepto(reader("id"),nombre_item,reader("precioPromo"),False, margen_izq, margen_arriba,TabPage5)
                        End If
                        
                        If posicion_columna = productos_por_fila Then
                            margen_arriba = margen_arriba + anchoBoton
                            margen_izq = 20
                            posicion_columna = 0
                        End If
                        id_producto_unico = reader("id")
                    End While
                    
                End If
                If coddepto <> "" Then 
                    If posicion_columna = productos_por_fila Then
                        margen_arriba = margen_arriba + anchoBoton
                        margen_izq = 20
                        posicion_columna = 0
                    Else
                        if posicion_columna = 0 then
                            margen_izq = 20
                        Else
                            margen_izq = margen_izq + anchoBoton
                        End If
                    End If
                    DibujarBtnDepto(0,"****VOLVER****",0,False, margen_izq, margen_arriba,TabPage5)
                End If
            Catch ex As Exception
                RegistrarLog(ex.Message, "Caja", "PoblarDgvDepartamentos")
            End Try
        End Using
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)
        Dim res = MsgBox("¿Desea salir del sistema?", vbYesNo, "Saliendo del sistema.")
        If res = vbYes Then
            Application.Exit()
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        Timer1.Interval = 500 'milisegundos de espera luego de terminar de escribir
        TabPage4.Controls.Clear()
        If IsNumeric(TxtBusqueda.Text) Then
            Timer1.Interval = 1
            LlenarDataGridProductos(True, TxtBusqueda.Text)
        Else
            LlenarDataGridProductos(False, TxtBusqueda.Text)
        End If
        Timer1.Stop()
    End Sub

    Private Sub DibujarRbPromociones(index, nombre, M_Izq, M_Arriba)

        Dim ESP As Integer = M_Arriba 'Espacio entre CheckBoxs
        Dim Margen_Izq As Integer = M_Izq
        Dim Tipo As String = 1 '
        Dim I As Integer = 0
        Dim Cantidad As Integer = 3
        Dim pantalla As System.Windows.Forms.Screen = System.Windows.Forms.Screen.PrimaryScreen

        Try
            'Check Productos
            If (pantalla.Bounds.Width.ToString() >= pantalla.Bounds.Height.ToString()) Then
                Cantidad = 0
            Else
                If (pantalla.Bounds.Width.ToString() <= 1200) Then
                    Cantidad = 1
                Else
                    Cantidad = 3
                End If
            End If
            Dim checK As New RadioButton
            With checK
                .Width = 140
                .Height = 100
                .Font = New Font("Segoe UI", 9, FontStyle.Bold)
                .Text = nombre
                .TextAlign = ContentAlignment.MiddleCenter
                .Name = index 'Ésta es la clave de la solución: le damos un nombre distintivo a cada checkbox para luego poder identificar sus propiedades
                .Location = New Point(Margen_Izq, ESP)
                .Visible = True
                .Appearance = Appearance.Button
            End With
            StyleProductCard(checK, ColorWarning, False)
            AddHandler checK.Click, AddressOf CheckPromocion_Clicked
            TabPage2.Controls.Add(checK)
            checK.BringToFront() 'Indispensable para que se vea el checkbox
            I = I + 1
            Dim Tooltip2 As New ToolTip
            Tooltip2.SetToolTip(checK, nombre)
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "DibujarRbPromociones")
        End Try

    End Sub

    Private Sub CheckPromocion_Clicked(sender As Object, e As EventArgs)
        Dim rb As RadioButton = DirectCast(sender, RadioButton)
        AgregarProductosCarrito(rb.Name,TxtCantidad.Text,DgvPdctosAgregados, promo:=True,owner:= Me)
        CalcularTotal()
    End Sub

    Private Function BuscarPorCodigoBarra(cod)
        If IsNumeric(cod) = False Then
            Return False
        End If
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT * FROM Articulos a " &
                    "LEFT JOIN Barra b ON b.CodArti = a.CodArti " &
                    $"WHERE b.CodBarra={cod}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    Return reader("CodArti")
                End If
                Return False
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "BuscarPorCodigoBarra")
            Return False
        End Try
    End Function

    Private Sub TxtBusqueda_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtBusqueda.KeyDown
        Try
            If e.KeyCode = Keys.Enter Then
                Dim codProducto = TxtBusqueda.Text.Trim()

                If codProducto = "" Then Exit Sub

                Dim rspPorCodigoBarra = BuscarPorCodigoBarra(codProducto)
                If rspPorCodigoBarra <> False Then
                    codProducto = rspPorCodigoBarra
                End If

                If ProductoExisteEnBD(codProducto) Then
                    AgregarProductosCarrito(codProducto, TxtCantidad.Text,DgvPdctosAgregados,False,owner:= Me)
                    CalcularTotal()
                Else
                    MsgBox("Producto no encontrado", vbOKOnly, "Sistema Caja")
                End If

                TxtBusqueda.Text = ""
                TxtCantidad.Text = 1
                TxtBusqueda.Select()
                e.Handled = True
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "TxtBusqueda_KeyDown")
        End Try
    End Sub

    Private Sub TxtBusqueda_TextChanged(sender As Object, e As EventArgs) Handles TxtBusqueda.TextChanged
        ' Solo activar Timer si el usuario está escribiendo manualmente
        Try
            If TxtBusqueda.Focused AndAlso TxtBusqueda.TextLength >= 3 Then
                Timer1.Stop()
                Timer1.Start()
                TabsProductos.SelectedTab = TabPage4
                TxtBusqueda.Focus()
            Else
                Timer1.Stop()
                TabPage4.Controls.Clear()
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "TxtBusqueda_TextChanged")
        End Try
        
    End Sub


    Public Sub LlenarDataGridProductos(Optional numeric As Boolean = False, Optional filtro As String = "")
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sqlpromo = ""
                Dim sql = ""
                If filtro <> "" Then
                    If numeric = True Then
                        sql = sql & $" AND CodArti LIKE '%{filtro}%'"
                        sqlpromo = $" AND id LIKE '%{filtro}%'"
                    Else
                        sql = sql & $" AND Descripcion LIKE '%{filtro}%'"
                        sqlpromo = $" AND nombre LIKE '%{filtro}%'"
                    End If
                End If

                sql = "SELECT id, nombre, precio, 1 AS espromo " &
                        $"FROM promociones WHERE activo = 1 {sqlpromo} " &
                        "UNION ALL " &
                        "SELECT TOP 10 CodArti AS id, Descripcion AS nombre, PVenta AS precio, 0 AS espromo " &
                        $"FROM Articulos WHERE C10 = 'S' {sql} " &
                        "ORDER BY espromo DESC, 2 ASC"

                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    TabPage4.Controls.Clear()
                    Dim margen_izq = 0
                    Dim margen_arriba = 10
                    Dim posicion_columna = 0
                    ' --- Cálculo dinámico ---
                    Dim anchoDisponible As Integer = TabPage4.ClientSize.Width - 40 ' margen lateral
                    Dim anchoBoton As Integer = 140 ' valor base
                    Dim productos_por_fila As Integer = Math.Max(1, anchoDisponible \ anchoBoton)
                    Dim contador_resultados = 0
                    Dim id_producto_unico = Nothing
                    Dim espromo = False
                    Dim nombre_item = "" 'nombre que se mostrará en los radiobuttons
                    While reader.Read
                        contador_resultados = contador_resultados + 1
                        posicion_columna = posicion_columna + 1
                        If posicion_columna = 1 Then
                            margen_izq = 20
                        Else
                            margen_izq = margen_izq + 150
                        End If

                        espromo = If(reader("espromo") = 1, True, False)
                        nombre_item = reader("nombre")' & vbNewLine & "[$" & reader("precio") & "]"

                        'DibujarRbProductos(reader("id"), nombre_item, espromo, margen_izq, margen_arriba)
                        DibujarBtn(reader("id"),nombre_item,reader("precio"),espromo, margen_izq, margen_arriba,TabPage4)
                        If posicion_columna = productos_por_fila Then
                            margen_arriba = margen_arriba + anchoBoton
                            margen_izq = 0
                            posicion_columna = 0
                        End If
                        id_producto_unico = reader("id")
                    End While
                    If contador_resultados = 1 Then
                        AgregarProductosCarrito(id_producto_unico, TxtCantidad.Text, DgvPdctosAgregados, espromo,owner:= Me)
                        CalcularTotal()
                        TxtBusqueda.Text = ""
                        TxtBusqueda.Focus()

                    End If
                End If
            Catch ex As Exception
                RegistrarLog(ex.Message, "Caja", "LlenarDataGridProductos")
            End Try
        End Using
    End Sub

    Private Sub DibujarRbProductos(index, nombre, espromo, M_Izq, M_Arriba)

        Dim ESP As Integer = M_Arriba 'Espacio entre CheckBoxs
        Dim Margen_Izq As Integer = M_Izq
        Dim Tipo As String = 1 '
        Dim I As Integer = 0
        Dim Cantidad As Integer = 3
        Dim pantalla As System.Windows.Forms.Screen = System.Windows.Forms.Screen.PrimaryScreen

        Try
            'Check Productos
            If (pantalla.Bounds.Width.ToString() >= pantalla.Bounds.Height.ToString()) Then
                Cantidad = 0
            Else
                If (pantalla.Bounds.Width.ToString() <= 1200) Then
                    Cantidad = 1
                Else
                    Cantidad = 3
                End If
            End If
            Dim checK As New RadioButton
            Dim name = If(espromo = True, "#" & index, index) 'si es promo, lo identifico con el simbolo #. Luego al usar CheckProductos_Clicked() se discrimina entre producto o promo según tenga esté símbolo
            With checK
                .Width = 140
                .Height = 100
                .Font = New Font("Segoe UI", 9, FontStyle.Bold)
                .Text = nombre
                .TextAlign = ContentAlignment.MiddleCenter
                .Name = name 'Ésta es la clave de la solución: le damos un nombre distintivo a cada checkbox para luego poder identificar sus propiedades
                .Location = New Point(Margen_Izq, ESP)
                .Visible = True
                .Appearance = Appearance.Button
            End With
            StyleProductCard(checK, If(espromo, ColorWarning, ColorTileBg), False)
            AddHandler checK.Click, AddressOf CheckProductos_Clicked
            TabPage4.Controls.Add(checK)
            checK.BringToFront() 'Indispensable para que se vea el checkbox
            I = I + 1
            Dim Tooltip2 As New ToolTip
            Tooltip2.SetToolTip(checK, nombre)
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "DibujarRbProductos")
        End Try

    End Sub

    Private Sub CheckProductos_Clicked(sender As Object, e As EventArgs)
        Dim rb As RadioButton = DirectCast(sender, RadioButton)
        Dim espromo = False
        Dim id
        If IsNumeric(rb.Name) Then
            espromo = False
            id = rb.Name
        Else
            espromo = True
            id = rb.Name.ToString.Replace("#", "")
        End If
            
        AgregarProductosCarrito(id,TxtCantidad.Text,DgvPdctosAgregados, espromo,owner:= Me)
        CalcularTotal()
    End Sub

    Private Sub CheckDepto_Clicked(sender As Object, e As EventArgs)
        Dim rb As RadioButton = DirectCast(sender, RadioButton)
        If rb.Name = "Volver" Then
            PoblarDgvDepartamentos("")
        Else
            PoblarDgvDepartamentos(rb.Name)
        End If
        
    End Sub

    Public Sub CalcularTotal()
        Try
            If DgvPdctosAgregados.RowCount = 0 Then
                LblTotalBase.Text = 0
                LblTotal.Text = 0
                LblTotalIva.Text = 0
                TOTALEXENTOMONTO = 0
                Exit Sub
            End If
            If DgvPdctosAgregados.RowCount > 0 Then
                Dim total = 0
                Dim total_iva As Decimal = 0
                Dim total_base As Integer
                Dim total_exento As Integer = 0
                For index As Integer = 0 To DgvPdctosAgregados.RowCount - 1
                    total = total + DgvPdctosAgregados.Rows(index).Cells("total").Value
                    If DgvPdctosAgregados.Rows(index).Cells("exento").Value = "N" then
                        total_iva = total_iva + DgvPdctosAgregados.Rows(index).Cells("totaliva").Value
                    Else
                        total_exento = total_exento + DgvPdctosAgregados.Rows(index).Cells("total").Value
                    End if
                Next
                total_iva = FormatNumber(Math.Round(total_iva, 0), 0)
                total_base = total - total_iva - total_exento

                TOTALIVAMONTO = total_iva
                TOTALEXENTOMONTO = total_exento

                LblTotalBase.Text = FormatNumber(Math.Round(total_base, 0), 0)
                LblTotal.Text = FormatNumber(Math.Round(total, 0), 0)
                LblTotalIva.Text = FormatNumber(Math.Round(total_iva, 0), 0)
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "CalcularTotal")
        End Try
        
    End Sub

    

    

    Public Sub PublicAgregarProductosCarrito(array)
        Try
            Dim posicion = 0
            Dim row As New DataGridViewRow
            Dim promo = 0
            Dim ListadoPromo As String = ""
            Dim dtPromos As String
            Dim PromosEnCarrito As List(Of String) = New List(Of String)
            For Each obj In array
                If posicion = 0 Then 'la posición 0 es lapromo. Aquí se agrega la promo al carrito
                    promo = CType(obj, Integer)
                    dtPromos = ObtenerProductosDePromo(promo)
                    PromosEnCarrito = dtPromos.Split(","c).ToList()
                Else 'aquí se quitan los productos de la promoción del carrito
                    For i = 0 To DgvPdctosAgregados.RowCount - 1
                        If obj = DgvPdctosAgregados.Rows(i).Cells("idproducto").Value Then
                            'DgvPdctosAgregados.Rows.Remove(DgvPdctosAgregados.Rows(i))
                            i = DgvPdctosAgregados.RowCount
                        End If
                        'Capturar productos de la promo
                    Next
                    For Each Promos In PromosEnCarrito
                        If Promos = obj Then
                            ListadoPromo = ListadoPromo & obj & ","
                        End If
                    Next
                End If
                posicion = 1
            Next
            'Reemplazar la ultima coma por punto y coma
            If ListadoPromo.Length > 0 Then
                ListadoPromo = ListadoPromo.Remove(ListadoPromo.Length - 1) & ";"
            End If

            Dim productoFinal As String = ProcesarUnicaPromo(ListadoPromo, promo, 1,DgvPdctosAgregados,owner)

            If String.IsNullOrEmpty(productoFinal) Then
                Exit Sub
            End If


            AgregarProductosCarrito(promo, TxtCantidad.Text,DgvPdctosAgregados, True,ListadoPromo,owner:= Me)
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "PublicAgregarProductosCarrito")
        End Try
        
    End Sub
    
    'Private Function QuitarProductodelCarro(CodArti As String) As Boolean
    '    Try
    '        For Each row As DataGridViewRow In DgvPdctosAgregados.Rows
    '            If row.Cells("idproducto").Value.ToString() = CodArti Then
    '                DgvPdctosAgregados.Rows.Remove(row)
    '                Exit For
    '            End If
    '        Next
    '        Return True
    '    Catch ex As Exception
    '        RegistrarLog(ex.Message, "Caja", "QuitarProductodelCarro")
    '        Return False
    '    End Try
    'End Function


    'Private Sub AgregarProductosCarrito(idProducto As Object, Cant As Integer, Optional promo As Boolean = False, Optional ArtiPromo As String = "")
    '    Try
    '        ' Validación inicial: asegurar que idProducto sea numérico
    '        Dim idProdInt As Integer
    '        Dim ProductoPromociones As String = ""
    '        If Not Integer.TryParse(idProducto.ToString(), idProdInt) Then Exit Sub

    '        ' --- IDENTIFICACIÓN DE PROMOCIONES ---
    '        If DgvPdctosAgregados.RowCount > 0 Then
    '            Dim dtPromos As DataTable
    '            Dim dtProducto As DataTable

    '            If promo Then
    '                dtPromos = ObtenerPromosDelProducto(idProdInt)
    '                dtProducto = GetDataTableFromTable("productos_promociones", $"WHERE idProducto = {idProdInt}")
    '                'idProducto = "999000" & idProdInt ' prefijo para identificar promo
    '            Else
    '                dtPromos = ObtenerPromosDelProducto(idProdInt)
    '                dtProducto = GetDataTableFromTable("articulos", $"WHERE codarti = {idProdInt}")
    '            End If

    '            Dim productoEsBase As Boolean = False
    '            Dim OtrosProductosEnPromo As Integer = 0
    '            Dim filaEliminada As DataGridViewRow = Nothing
    '            Dim numeroPromos As Integer = 0
    '            Dim indexPromoAgregar As Integer = 0
    '            Dim AlPromos As New List(Of Integer)
    '            Dim eliminarFila As Boolean = False

    '            If dtPromos.Rows.Count > 0 Then
    '                For i = 0 To dtPromos.Rows.Count - 1
    '                    productoEsBase = (dtPromos.Rows(i).Item("base") = 1)
    '                    Dim dtProductosOpcionales = ObtenerProductosDePromo(dtPromos.Rows(i).Item("idPromocion"), productoEsBase)

    '                    For x = 0 To dtProductosOpcionales.Rows.Count - 1
    '                        For j = 0 To DgvPdctosAgregados.RowCount - 1
    '                            If DgvPdctosAgregados.Rows(j).Cells("idproducto").Value.ToString() = dtProductosOpcionales.Rows(x).Item("idProducto").ToString() Then
    '                                ' otro producto del carrito en la misma promo
    '                                ProductoPromociones = ProductoPromociones & idProducto & "," & DgvPdctosAgregados.Rows(j).Cells("idproducto").Value.ToString() & ";"
    '                                'If CInt(DgvPdctosAgregados.Rows(j).Cells("cantidad").Value) = 1 Then
    '                                '    filaEliminada = DgvPdctosAgregados.Rows(j)
    '                                '    eliminarFila = True
    '                                'Else
    '                                '    DgvPdctosAgregados.Rows(j).Cells("cantidad").Value =
    '                                '        CInt(DgvPdctosAgregados.Rows(j).Cells("cantidad").Value) - 1
    '                                'End If
    '                                OtrosProductosEnPromo = 1
                                    
    '                                indexPromoAgregar = CInt(dtPromos.Rows(i).Item("idPromocion"))
    '                                'Guardar si es distinta a las ingresadas
    '                                If Not AlPromos.Contains(indexPromoAgregar) Then   
    '                                    numeroPromos += 1
    '                                    AlPromos.Add(indexPromoAgregar)
    '                                End If
    '                            End If
    '                        Next
    '                    Next
    '                Next

    '                If indexPromoAgregar <> 0 Then
    '                    If numeroPromos > 1 Then
    '                        Dim arr As New ArrayList(AlPromos) ' convierte List(Of Integer) a ArrayList
    '                        SeleccionarPromo.AlPromos = arr
    '                        SeleccionarPromo.ProdPromos = ProductoPromociones

    '                        SeleccionarPromo.ShowDialog()
    '                        Exit Sub
    '                    Else
    '                        ' obtner los productos de la promo
    '                        ' Dividir la cadena en un array
    '                        Dim promos() As String = ProductoPromociones.Split(";"c)
    '                        Dim Promodata As String = ""
    '                        ' Quitar el último elemento si existe
    '                        If promos.Length > 0 Then
                                
    '                            ' Tomar todos menos el último
    '                            Dim newPromos As String = String.Join(";", promos.Take(promos.Length - 1))
    '                            'quitar repetidos
    '                            Dim distinctPromos = newPromos.Distinct().ToArray()
    '                            newPromos = newPromos & ";"
    '                            Promodata = newPromos
    '                        Else
    '                            Promodata = ""
    '                        End If
    '                        If eliminarFila AndAlso filaEliminada IsNot Nothing Then
    '                            DgvPdctosAgregados.Rows.Remove(filaEliminada)
    '                        End If
    '                        AgregarProductosCarrito(indexPromoAgregar, Cant, True,Promodata)
    '                        Exit Sub
    '                    End If
    '                End If
    '            End If
    '        End If

    '        ' --- SI YA EXISTE EN EL CARRITO ---
    '        If DgvPdctosAgregados.RowCount > 0 Then
    '            For index As Integer = 0 To DgvPdctosAgregados.RowCount - 1
    '                Dim existe As Boolean = (DgvPdctosAgregados.Rows(index).Cells("idproducto").Value.ToString() = idProducto.ToString())
    '                If promo Then
    '                    existe = (DgvPdctosAgregados.Rows(index).Cells("idproducto").Value.ToString() = "999000" & idProducto.ToString())
    '                Else
    '                    existe = (DgvPdctosAgregados.Rows(index).Cells("idproducto").Value.ToString() = idProducto.ToString())
    '                End If
    '                If existe Then
    '                    Dim cantidad = CInt(DgvPdctosAgregados.Rows(index).Cells("cantidad").Value)
    '                    Dim precioxunidad = CDec(DgvPdctosAgregados.Rows(index).Cells("preciounidad").Value)
    '                    Dim exento = (DgvPdctosAgregados.Rows(index).Cells("exento").Value.ToString() = "S")

    '                    Dim totales = CalcularTotales(precioxunidad, cantidad + Cant, exento)
    '                    Dim Promodata As String = ""
                        
    '                    If Cant > 0 Then
    '                        If promo Then
    '                            'Revisar si existen más de un producto opcional en la promoción
    '                            Dim CantProd As Integer = BuscaBasicos("count(*) as Total", "productos_promociones", "where base = 0 and idPromocion=" & idProducto)

    '                            If ArtiPromo = "" Then
    '                                If CantProd > 1 Then
    '                                    'Obtener productos opcionales
    '                                    Dim dtProductosOpcionales = ObtenerProductosNoBaseDePromo(idProducto)
    '                                    Dim a As New SeleccionarArtiPromo(dtProductosOpcionales)
    '                                    a.StartPosition = FormStartPosition.CenterParent

    '                                    If a.ShowDialog(Me) = DialogResult.OK Then
    '                                        ProductoPromociones = BuscaBasicos("idproducto", "productos_promociones", "where base = 1 and idPromocion=" & idProducto) & "," & a.LblSeleccionado.Text
    '                                    Else
    '                                        Exit Sub
    '                                    End If
    '                                    'Mostrar mensaje de selección de productos
    '                                    MsgBox("La promoción incluye los siguientes productos opcionales:" & vbNewLine & ProductoPromociones & vbNewLine & "Por favor, agregue los productos uno por uno al carrito.", vbInformation, "Selección de productos opcionales")
    '                                Else
    '                                    ProductoPromociones = ObtenerProductosDePromo(idProducto)
    '                                End If
    '                            Else
    '                                ProductoPromociones = ArtiPromo.ToString()
    '                            End if
    '                            Promodata = DgvPdctosAgregados.Rows(index).Cells("ProdPromos").Value & ProductoPromociones & ";"
    '                        Else
    '                            Promodata = ""
    '                        End If
                            
    '                    Else
    '                        'Quitar cod Promo si la cantidad es menor a 0
    '                        If Cant < 0 Then
    '                            Dim currentPromos As String = DgvPdctosAgregados.Rows(index).Cells("ProdPromos").Value.ToString()
    '                            currentPromos = currentPromos.Remove(currentPromos.Length - 1) ' Quitar el último ';'
    '                            ' Dividir la cadena en un array
    '                            Dim promos() As String = currentPromos.Split(";"c)

    '                            ' Quitar el último elemento si existe
    '                            If promos.Length > 0 Then
    '                                ' Tomar todos menos el último
    '                                Dim newPromos As String = String.Join(";", promos.Take(promos.Length - 1))
    '                                newPromos = newPromos & ";"
    '                                Promodata = newPromos
    '                            Else
    '                                Promodata = ""
    '                            End If

    '                        End If
    '                    End If
    '                    ' Actualización de valores
    '                    DgvPdctosAgregados.Rows(index).Cells("cantidad").Value = cantidad + Cant
    '                    DgvPdctosAgregados.Rows(index).Cells("total").Value = totales.Total
    '                    DgvPdctosAgregados.Rows(index).Cells("totaliva").Value = totales.IVA
    '                    DgvPdctosAgregados.Rows(index).Cells("Neto").Value = totales.Neto
    '                    DgvPdctosAgregados.Rows(index).Cells("ProdPromos").Value = Promodata

    '                    TxtCantidad.Text = "1"
    '                    TxtBusqueda.Text = ""
    '                    TxtBusqueda.Select()
    '                    CalcularTotal()
    '                    Exit Sub
    '                End If   
    '            Next
    '        End If

    '        ' --- SI ES PROMO ---
    '        If promo Then
    '            'Revisar si existen más de un producto opcional en la promoción
    '            Dim CantProd As Integer = BuscaBasicos("count(*) as Total","productos_promociones","where base = 0 and idPromocion=" & idProducto)
    '            ProductoPromociones = ""
    '            If ArtiPromo = "" Then
    '                If CantProd > 1 Then
    '                    'Obtener productos opcionales
    '                    Dim dtProductosOpcionales = ObtenerProductosNoBaseDePromo(idProducto)
    '                    Dim a As New SeleccionarArtiPromo(dtProductosOpcionales)
    '                    a.StartPosition =FormStartPosition.CenterParent

    '                    If a.ShowDialog(Me) = DialogResult.OK Then
    '                        ProductoPromociones = BuscaBasicos("idproducto","productos_promociones","where base = 1 and idPromocion=" & idProducto) & "," & a.LblSeleccionado.Text & ";"
    '                    End If
    '                    'Mostrar mensaje de selección de productos
    '                    MsgBox("La promoción incluye los siguientes productos opcionales:" & vbNewLine & ProductoPromociones & vbNewLine & "Por favor, agregue los productos uno por uno al carrito.", vbInformation, "Selección de productos opcionales")
    '                Else
    '                    ProductoPromociones = ObtenerProductosDePromo(idProducto) & ";"
    '                End If
    '            Else
    '                ProductoPromociones = ArtiPromo.ToString() & ";"
    '            End if

    '            Using mycon As New OdbcConnection(myStringConnection)
    '                'idProdInt = CInt(idProducto.ToString().Replace("999000", ""))
    '                Dim sql = "SELECT TOP 1 * FROM promociones WHERE id=?"
    '                mycon.Open()
    '                Using cmd As New OdbcCommand(sql, mycon)
    '                    cmd.Parameters.AddWithValue("@id", idProdInt)
    '                    Using reader = cmd.ExecuteReader()
    '                        While reader.Read()
    '                            Dim total = CDec(reader("precio")) * Cant
    '                            Dim neto = Math.Round(total / (1 + (IVA / 100)), 0)
    '                            Dim montoIva = total - neto

    '                            DgvPdctosAgregados.Rows.Add(
    '                                "999000" & reader("id"),
    '                                False,
    '                                "X",
    '                                "",
    '                                Cant,
    '                                "",
    '                                reader("nombre").ToString(),
    '                                reader("precio"),
    '                                total,
    '                                montoIva,
    '                                1,
    '                                "UN",
    '                                "888",
    '                                "0",
    '                                "N",
    '                                "IVA",
    '                                "",
    '                                "",
    '                                neto,
    '                                ProductoPromociones
    '                            )
    '                        End While
    '                    End Using
    '                End Using
    '            End Using
    '            Exit Sub
    '        End If

    '        ' --- SI ES ARTÍCULO NORMAL ---
    '        Using mycon As New OdbcConnection(myStringConnection)
    '            Dim sql = "SELECT TOP 1 * FROM Articulos WHERE CodArti=? AND C10='S'"
    '            mycon.Open()
    '            Using cmd As New OdbcCommand(sql, mycon)
    '                cmd.Parameters.AddWithValue("@CodArti", idProdInt)
    '                Using reader = cmd.ExecuteReader()
    '                    While reader.Read()
    '                        Dim precio = CDec(reader("PVenta"))
    '                        Dim exento = (reader("Exento").ToString() = "S")
    '                        Dim totales = CalcularTotales(precio, Cant, exento)

    '                        DgvPdctosAgregados.Rows.Add(
    '                            reader("CodArti"),
    '                            CheckState.Unchecked,
    '                            "X",
    '                            "",
    '                            Cant,
    '                            "",
    '                            reader("Descripcion").ToString(),
    '                            precio,
    '                            precio * Cant,
    '                            totales.IVA,
    '                            0,
    '                            reader("Uni_Medida"),
    '                            reader("CodDepto"),
    '                            reader("Costo"),
    '                            reader("Exento"),
    '                            reader("CodPorImp1"),
    '                            reader("CodPorImp2"),
    '                            reader("CodPorImp3"),
    '                            totales.Neto,
    '                            ""
    '                        )
    '                    End While
    '                End Using
    '            End Using
    '        End Using

    '        TxtBusqueda.Text = ""
    '        TxtCantidad.Text = "1"
    '        CalcularTotal()

    '    Catch ex As Exception
    '        RegistrarLog(ex.Message, "Caja", "AgregarProductosCarrito")
    '    End Try
    'End Sub

    ' --- Función auxiliar para cálculos ---
   
    Private function ObtenerProductosDePromo(idProducto)
        Try
            Dim Listado As String = ""
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT idProducto FROM productos_promociones WHERE idPromocion=?"
                mycon.Open()
                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.AddWithValue("@id", idProducto)
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Listado = Listado & reader("idProducto") & ","
                        End While
                    End Using
                End Using
            End Using
            Return Listado
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "ObtenerProductosDePromo")
            Return ""
        End Try
    End function

    

    Private Sub DgvPdctosAgregados_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvPdctosAgregados.CellClick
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
            Select Case e.ColumnIndex
                Case 2

                    Dim pregunta = "¿Desea quitar el producto '" & row.Cells("producto").Value & "' del carrito?"

                    Dim a As New DialogOK()
                    a.PREGUNTA = pregunta

                    If a.ShowDialog(Me) = DialogResult.OK Then
                        AuditarItemEliminado("ELIMINAR_ITEM", row)
                        DgvPdctosAgregados.Rows.Remove(row)
                        CalcularTotal()
                    End If
                Case 5
                    Cantidad = 1
                    AgregarProductosCarrito(idproducto,Cantidad, DgvPdctosAgregados,esPromo,"",owner:= Me)
                    CalcularTotal()
                Case 3
                    If Cantidad > 1 Then
                        AuditarItemEliminado("REDUCIR_CANTIDAD", row, 1D)
                        Cantidad = - 1
                        AgregarProductosCarrito(idproducto,Cantidad,  DgvPdctosAgregados,esPromo,"",owner:= Me)
                        CalcularTotal()
                    End If
            End Select
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "DgvPdctosAgregados_CellClick")
        End Try
        
    End Sub

    Private Sub DgvPdctosAgregados_SelectionChanged(sender As Object, e As EventArgs) Handles DgvPdctosAgregados.SelectionChanged

        If DgvPdctosAgregados.RowCount = 0 Then
            Exit Sub
        End If

        Dim index = DgvPdctosAgregados.CurrentRow.Index

        If index = -1 Then
            Exit Sub
        End If

        Dim row = DgvPdctosAgregados.Rows(index)
        Dim st As New DataGridViewCellStyle
        With st
            '.BackColor = Color.Black
        End With
        row.Cells("sumar").Style = st
    End Sub

    

    Public Function GetTasaByCod(Codigo As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT tasa FROM Impuesto WHERE Codigo='{Codigo}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Return reader("tasa")
                Else
                    Return False
                End If
            Catch ex As Exception
                RegistrarLog(ex.Message, "Caja", "GetTasaByCod")
                Return False
            End Try
        End Using
    End Function

    Private Sub BtnAñadir_Click(sender As Object, e As EventArgs) Handles BtnAñadir.Click
        AgregarProductosCarrito(TxtBusqueda.Text,TxtCantidad.Text,DgvPdctosAgregados,False,"",owner:= Me)
        CalcularTotal()
    End Sub

    Private Sub AplicarConfigDocumentosCaja()
        Dim permBoleta As Boolean = True
        Dim permFactura As Boolean = True
        Dim permGuia As Boolean = True
        _dteDefectoCaja = "B"

        Try
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim sql As String = "SELECT parametro, Variable FROM configCaja WHERE Caja = ? AND parametro IN ('BOLETA','FACTURA','GUIA','DTE_DEFECTO')"
                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.AddWithValue("@Caja", Convert.ToString(Gl_Caja))
                    Using reader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim p As String = Convert.ToString(reader("parametro")).Trim().ToUpperInvariant()
                            Dim v As String = Convert.ToString(reader("Variable")).Trim().ToUpperInvariant()
                            Select Case p
                                Case "BOLETA"
                                    permBoleta = (v = "1")
                                Case "FACTURA"
                                    permFactura = (v = "1")
                                Case "GUIA"
                                    permGuia = (v = "1")
                                Case "DTE_DEFECTO"
                                    If v = "B" OrElse v = "F" OrElse v = "G" Then
                                        _dteDefectoCaja = v
                                    End If
                            End Select
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "AplicarConfigDocumentosCaja")
        End Try

        If Not permBoleta AndAlso Not permFactura AndAlso Not permGuia Then
            permBoleta = True
        End If

        RdBoleta.Visible = permBoleta
        RdBoleta.Enabled = permBoleta
        RdFactura.Visible = permFactura
        RdFactura.Enabled = permFactura
        RdGDespacho.Visible = permGuia
        RdGDespacho.Enabled = permGuia

        SeleccionarDocumentoPorDefecto()
    End Sub

    Private Sub SeleccionarDocumentoPorDefecto()
        Dim targetRadio As RadioButton = Nothing
        Dim targetTpdoc As Integer = 39

        Select Case _dteDefectoCaja
            Case "F"
                If RdFactura.Enabled Then
                    targetRadio = RdFactura
                    targetTpdoc = 33
                End If
            Case "G"
                If RdGDespacho.Enabled Then
                    targetRadio = RdGDespacho
                    targetTpdoc = 52
                End If
            Case Else
                If RdBoleta.Enabled Then
                    targetRadio = RdBoleta
                    targetTpdoc = 39
                End If
        End Select

        If targetRadio Is Nothing Then
            If RdBoleta.Enabled Then
                targetRadio = RdBoleta
                targetTpdoc = 39
            ElseIf RdFactura.Enabled Then
                targetRadio = RdFactura
                targetTpdoc = 33
            ElseIf RdGDespacho.Enabled Then
                targetRadio = RdGDespacho
                targetTpdoc = 52
            End If
        End If

        If targetRadio IsNot Nothing Then
            TIPODOCUMENTO = targetTpdoc
            targetRadio.Checked = True
            TxtNroBoleta.Text = ObtenerNroDte(TIPODOCUMENTO)
            NUMERODTE = TxtNroBoleta.Text
        End If
    End Sub

    Public Sub AuditarItemEliminado(accion As String, row As DataGridViewRow, Optional cantidadOverride As Decimal? = Nothing)
        Try
            If row Is Nothing OrElse row.IsNewRow Then Return

            Dim codArt As String = Convert.ToString(row.Cells("idproducto").Value).Trim()
            Dim desc As String = Convert.ToString(row.Cells("producto").Value).Trim()
            Dim cantVal As Decimal = If(cantidadOverride.HasValue, cantidadOverride.Value, ParseDecimalCelda(row.Cells("cantidad").Value))
            Dim precioUnit As Decimal = ParseDecimalCelda(row.Cells("preciounidad").Value)
            Dim totalLinea As Decimal = If(cantidadOverride.HasValue, precioUnit * cantVal, ParseDecimalCelda(row.Cells("total").Value))

            Dim idVend As Integer = 0
            Integer.TryParse(LblVendedor.Text, idVend)
            Dim nomVend As String = ""
            If idVend > 0 Then
                nomVend = BuscaBasicos("Nombre", "Vendedor", " WHERE Vendedor = " & idVend)
            End If
            If String.IsNullOrWhiteSpace(nomVend) Then
                nomVend = Convert.ToString(GL_USERNAME)
            End If

            RegistrarAuditoriaEliminacionItem(accion, codArt, desc, cantVal, precioUnit, totalLinea, idVend, nomVend)
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "AuditarItemEliminado")
        End Try
    End Sub

    Private Shared Function ParseDecimalCelda(val As Object) As Decimal
        If val Is Nothing OrElse val Is DBNull.Value Then Return 0D
        Dim res As Decimal = 0D
        If Decimal.TryParse(Convert.ToString(val).Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, res) Then
            Return res
        End If
        Decimal.TryParse(Convert.ToString(val).Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, res)
        Return res
    End Function

    Private Sub RdBoleta_CheckedChanged(sender As Object, e As EventArgs) Handles RdBoleta.CheckedChanged
        If RdBoleta.Checked Then
            TIPODOCUMENTO = 39
            TxtNroBoleta.Text = ObtenerNroDte(TIPODOCUMENTO)
            StyleTileRadioButton(RdBoleta, True, useDocColors:=True)
            StyleTileRadioButton(RdFactura, False, useDocColors:=True)
            StyleTileRadioButton(RdGDespacho, False, useDocColors:=True)
            PanelClientes.Visible = False
        End If
    End Sub

    Private Sub RdFactura_CheckedChanged(sender As Object, e As EventArgs) Handles RdFactura.CheckedChanged
        If RdFactura.Checked Then
            TIPODOCUMENTO = 33
            TxtNroBoleta.Text = ObtenerNroDte(TIPODOCUMENTO)
            StyleTileRadioButton(RdBoleta, False, useDocColors:=True)
            StyleTileRadioButton(RdFactura, True, useDocColors:=True)
            StyleTileRadioButton(RdGDespacho, False, useDocColors:=True)
            'Habilitar datos de cliente
            PanelClientes.Visible = True
        End If
    End Sub

    Private Sub RdGDespacho_CheckedChanged(sender As Object, e As EventArgs) Handles RdGDespacho.CheckedChanged
        If RdGDespacho.Checked Then
            TIPODOCUMENTO = 52
            TxtNroBoleta.Text = ObtenerNroDte(TIPODOCUMENTO)
            StyleTileRadioButton(RdBoleta, False, useDocColors:=True)
            StyleTileRadioButton(RdFactura, False, useDocColors:=True)
            StyleTileRadioButton(RdGDespacho, True, useDocColors:=True)
            'Habilitar datos de cliente
            PanelClientes.Visible = True
        End If
    End Sub

    Private Sub BtnMenu_Click(sender As Object, e As EventArgs) Handles BtnMenu.Click
        CajeroOpciones.ShowDialog()
    End Sub

    Private Sub BtnConsultar_Click(sender As Object, e As EventArgs) Handles BtnConsultar.Click
        If TxtCodProducto.Text <> "" Then
            If BuscarProductoPorCodBarra(TxtCodProducto.Text) = False Then
                MsgBox("Producto no encontrado", vbOKOnly, "Sistema de Caja")
            End If
        End If
    End Sub

    Public Function BuscarProductoPorCodBarra(cod)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = "SELECT TOP 1 Articulos.PVenta, Articulos.Descripcion FROM Barra " &
                "LEFT JOIN Articulos ON Articulos.CodArti = Barra.CodArti " &
                $"WHERE Barra.CodBarra = {cod}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            If reader.HasRows Then
                While reader.Read
                    LblCPProducto.Text = reader("Descripcion")
                    LblCPNeto.Text = "$" & Format(reader("PVenta"), "##,000")
                End While
                Return True
            Else
                Return False
            End If
        End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "BuscarProductoPorCodBarra")
            Return False
        End Try
    End Function

    Public Sub BuscarProducto(idProducto)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"SELECT Descripcion, PVenta FROM Articulos WHERE CodArti = {idProducto}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    While reader.Read
                        LblCPProducto.Text = reader("Descripcion")
                        LblCPNeto.Text = "$" & Format(reader("PVenta"), "##,000")
                    End While
                End If
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "BuscarProducto")
        End Try
        
    End Sub

    Private Sub TxtCodProducto_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtCodProducto.KeyDown
        If TxtCodProducto.Text <> "" Then
            If e.KeyCode = Keys.Enter Then
                If BuscarProductoPorCodBarra(TxtCodProducto.Text) = False Then
                    MsgBox("Producto no encontrado", vbOKOnly, "Sistema de Caja")
                End If
                'BuscarProducto(TxtCodProducto.Text)
                TxtCodProducto.Text = ""
                TxtCantidad.Text = 1
                TxtCodProducto.Select()
            End If
        End If
    End Sub

    Private Sub BtnQuitarClienteSeleccionado_Click(sender As Object, e As EventArgs) Handles BtnQuitarClienteSeleccionado.Click
        LblRutClienteSeleccionado.Text = ""
        LblRSClienteSeleccionado.Text = ""
    End Sub

    Private Sub BtnCambiarClienteSeleccionado_Click(sender As Object, e As EventArgs) Handles BtnCambiarClienteSeleccionado.Click
        AgregarCliente.ShowDialog()
    End Sub

    
    Private Function ObtenerFolios(ByRef Tpdoc As Integer) As Integer
        Try
            If Tpdoc = 0 Then Return 0
            If Tpdoc = 99 Then
                Dim NroTicket As Integer = BuscaBasicos("COALESCE(MAX(Nrofact),0)", "EncTicket", " ")
                Return NroTicket + 1
            End If

            Dim Campo As String = ""
            Dim Tabla As String = ""
            ObtenerCampoYTabla(Tpdoc, Campo, Tabla)
            If String.IsNullOrEmpty(Campo) OrElse String.IsNullOrEmpty(Tabla) Then Return 0

            Dim UltimoDte As Integer = Ultimo_DTE(Tpdoc) + 1
            Dim Existe As Boolean = True
            Do While Existe
                UltimoDte = CorrelativoDTE(Tpdoc, UltimoDte)
                'Dim Cadena = $"SELECT COUNT(*) FROM {Tabla} WHERE tpdoc = @tpdoc AND {Campo} = @folio"
                Dim Cadena = $"SELECT COUNT(*) FROM [{Tabla}] WHERE tpdoc = ? AND [{Campo}] = ?"


                Using mycon As New OdbcConnection(myStringConnection)
                    mycon.Open()
                    Using cmd As New OdbcCommand(Cadena, mycon)
                        cmd.Parameters.Add("@tpdoc", OdbcType.VarChar).Value = Tpdoc
                        cmd.Parameters.Add("@folio", OdbcType.Int).Value = UltimoDte

                        Dim ExistenFolios As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                        If ExistenFolios > 0 Then
                            UltimoDte += 1
                        Else
                            Existe = False
                        End If
                    End Using
                End Using

            Loop
            Return UltimoDte
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "ObtenerFolios")
            Return 0
        End Try
    End Function
    Private Sub ObtenerCampoYTabla(tpdoc As Integer, ByRef campo As String, ByRef tabla As String)
        Select Case tpdoc
            Case 39, 41
                campo = "Nrofact"
                tabla = "EncBoleta"
            Case 33, 34
                campo = "Nrofact"
                tabla = "EncFactura"
            Case 52
                campo = "Nrofact"
                tabla = "EncDespacho"
            Case Else
                campo = ""
                tabla = ""
        End Select
    End Sub
    Public Function Ultimo_DTE(ByRef Tpdoc As String)
        Dim Folio As Int64 = 0
        Try
            Select Case Tpdoc
                Case 33
                    Folio = BuscaBasicos("isnull(max(NroFac),0)", "configur", "")
                Case 34
                    Folio = BuscaBasicos("isnull(max(NroFacExenta),0)", "configur", "")
                Case 52
                    Folio = BuscaBasicos("isnull(max(NroGuia),0)", "configur", "")
                Case 39
                    Folio = BuscaBasicos("isnull(max(BoletaAfecta),0)", "configur", "")
                Case 41
                    Folio = BuscaBasicos("isnull(max(BoletaExenta),0)", "configur", "")
            End Select
            Return Folio
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "Ultimo_DTE")
            Return Folio
        End Try
    End Function
    Public Function CorrelativoDTE(ByRef TpDoc As String, ByRef NroFact As String)
        Dim Sql As String = ""
        Dim NuevoDTE As Long
        Dim Total As Long
        Try
            Total = 0
            'Revisamos si el DTE es el ultimo del CAF
            Using mycon As New OdbcConnection(myStringConnection)
                Sql = "select count(*) as Total from caf where fhasta ='" & NroFact - 1 & "' and tpdoc='" & TpDoc & "'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)  
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    Total = FormatNumber(reader("Total").ToString, 0)
                End While
                mycon.Close()
            End Using
            If Total > 0 Then
                Using mycon As New OdbcConnection(myStringConnection)
                    Sql = "select top 1 fdesde from caf where fdesde>'" & NroFact - 1 & "' and tpdoc='" & TpDoc & "' and sucursal='" & Gl_Sucursal & "'  order by fdesde asc"
                    mycon.Open()
                    Dim cmd As New OdbcCommand(sql, mycon)  
                    Dim reader = cmd.ExecuteReader
                    While reader.Read
                        NuevoDTE = FormatNumber(reader("Total").ToString, 0)
                    End While
                    mycon.Close()
                End Using
                Return NuevoDTE
            Else
                Return NroFact
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "CorrelativoDTE")
            Return NroFact
        End Try

    End Function
    Private Sub BtnPagar_Click(sender As Object, e As EventArgs) Handles BtnPagar.Click
        If TIPODOCUMENTO <> 39 And TIPODOCUMENTO <> 41 Then
            If LblRutClienteSeleccionado.Text = "" Then
                Dim a As New Mensaje("Problemas en Generar Documento", "Error al intentar pagar. No se encuentra rut para generar este documento", 2) With {
                    .TopMost = True,
                    .StartPosition = FormStartPosition.CenterScreen
                }
                If a.ShowDialog(Me) = DialogResult.OK Then
                End If
                Exit Sub
            End If
        End If
        If DgvPdctosAgregados.RowCount < 1 Then
            Dim a As New Mensaje("Sistema Cajero", "No ha agregado productos al carrito", 3) With {
                .TopMost = True,
                .StartPosition = FormStartPosition.CenterScreen
            }
            If a.ShowDialog(Me) = DialogResult.OK Then
            End If
            Exit Sub
        End If
        
        If RdBoleta.Checked Then
            'Validar si documento es exento
            Dim EsExento As Boolean = True
            For Each row As DataGridViewRow In DgvPdctosAgregados.Rows
                If row.Cells("exento").Value = "N" Then
                    EsExento = False 'es Exenta
                    Exit For
                End If
            Next
            If EsExento And TIPODOCUMENTO = 39 Then
                TIPODOCUMENTO = 41 'Boleta Exenta
            End If
            Dim f As New FormaPago(TIPODOCUMENTO) With {
                .MaximizeBox = False,
                .FormBorderStyle = Windows.Forms.FormBorderStyle.None
            }
            If (f.ShowDialog(Me) = DialogResult.OK) Then

            End If
        End If
        If RdFactura.Checked Then
            'Validar si documento es exento
            Dim EsExento As Boolean = True
            For Each row As DataGridViewRow In DgvPdctosAgregados.Rows
                If row.Cells("exento").Value = "N" Then
                    EsExento = False 'es Exenta
                    Exit For
                End If
            Next
            If EsExento And TIPODOCUMENTO = 33 Then
                TIPODOCUMENTO = 34 'Factura Exenta
            End If
            Dim f As New FormaPago(TIPODOCUMENTO) With {
                .MaximizeBox = False,
                .FormBorderStyle = Windows.Forms.FormBorderStyle.None
            }
            If (f.ShowDialog(Me) = DialogResult.OK) Then

            End If
        End If
        If RdGDespacho.Checked Then
            Dim f As New FormaPago(TIPODOCUMENTO) With {
                .MaximizeBox = False,
                .FormBorderStyle = Windows.Forms.FormBorderStyle.None
            }
            If (f.ShowDialog(Me) = DialogResult.OK) Then

            End If
        End If
    End Sub

    Public Sub Pagar(Cpago,Fpago,Rut,Dv,Solicitante) 'Método principal para realizar pago
        Try
            Dim RutE
            Select Case TIPODOCUMENTO
                Case 39, 41 'Boleta
                    Dim boleta_generada = GenerarBoleta(Cpago,Fpago)
                Case 33,34 'Factura
                    RutE = If(LblRutClienteSeleccionado.Text <> "", LblRutClienteSeleccionado.Text, "0")
                    RutE = QuitarGuionYDV(RutE)
                    Dim factura_generada = GenerarDTE(Cpago,Fpago,Rut,Dv,Solicitante,RutE)
                Case 52 'Guia de despacho
                    RutE = If(LblRutClienteSeleccionado.Text <> "", LblRutClienteSeleccionado.Text, "0")
                    RutE = QuitarGuionYDV(RutE)
                    Dim factura_generada = GenerarDTE(Cpago,Fpago,Rut,Dv,Solicitante,RutE)
            End Select
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "Pagar")
        End Try

    End Sub
    

    Public Function GenerarDTE(Cpago,Fpago,Rut,Dv,Solicitante,RutE)
        Try
            Dim sql As String = ""
            If TIPODOCUMENTO <> 39 And TIPODOCUMENTO <> 41 Then
                If LblRutClienteSeleccionado.Text = "" Then
                    Dim a As New Mensaje("Problemas en Generar Documento", "Error al intentar pagar. No se encuentra rut para generar este documento", 2) With {
                        .TopMost = True,
                        .StartPosition = FormStartPosition.CenterScreen
                    }
                    If a.ShowDialog(Me) = DialogResult.OK Then
                    End If
                    Return False
                End If
            End If
            NUMERODTE = ObtenerNroDte(TIPODOCUMENTO)
            Dim ted = GenerarTed(NUMERODTE, TIPODOCUMENTO)
            If ted = "" Then
                Dim a As New Mensaje("Problemas en Generar Documento","Error al intentar pagar. No existe folio para generar documento",2)
                If a.ShowDialog(Me) = DialogResult.OK Then
                End If
                Return False
            End If
            Dim FechaEmi As String = Date.Now.ToString("yyyy-MM-dd HH:mm:ss")
            Dim FechaVen As String = Date.Now.ToString("yyyy-MM-dd")
            Dim Hora As String = DateTime.Now.ToString("HH:mm")
            Dim DTEregistrada = RegistrarDte(NUMERODTE, ted,TIPODOCUMENTO,Cpago,Fpago,LblRutClienteSeleccionado.Text,PAGOEFECTIVO,LblTotalBase.Text,TOTALIVAMONTO,TOTALAPAGAR,LblVendedor.Text,FechaEmi,FechaVen,Hora, TOTALEXENTOMONTO)
            If DTEregistrada = True Then
                For i = 0 To DgvPdctosAgregados.Rows.Count - 1
                    Dim detalle_registrado = RegistrarDetalleDTE(NUMERODTE, TIPODOCUMENTO, i,DgvPdctosAgregados,IVA)
                Next
                ActualizarTablaConfigur(NUMERODTE, TIPODOCUMENTO)
                'Graba Solicitante en caso de Factura o Guia
                If TIPODOCUMENTO = 33 Or TIPODOCUMENTO = 34 Or TIPODOCUMENTO = 52 Then
                    If Rut <> "" Then
                        GrabarSolicitante(NUMERODTE, TIPODOCUMENTO,Rut,Dv,Solicitante,RutE)
                    End If
                End If
                If GL_PagosTarjeta = 1 Then
                    If GL_TipoPagoTarjeta = 2 Then 'BciPagos
                        sql = "update Pagos_BCIPagos set NroFact=" & NUMERODTE & ",Tpdoc=" & TIPODOCUMENTO & " where SaleResponseId=" & GlbIdTransaccionTarjeta
                        Ejecutar_Sql(sql)
                    ElseIf GL_TipoPagoTarjeta = 3 Then 'MercadoPago
                        If Not String.IsNullOrWhiteSpace(GlbIdTransaccionTarjeta) Then
                            sql = "update Pagos_Pasarela set NroFact=" & NUMERODTE & ",Tpdoc=" & TIPODOCUMENTO & " where id=" & GlbIdTransaccionTarjeta
                            Ejecutar_Sql(sql)
                        End If
                    End If
                End If
                CEDIBLE = 0
                PrintDTE.Print()
                CEDIBLE = 1
                PrintDTE.Print()
                CEDIBLE = 0
                CajeroOpciones.ReiniciarVenta()
                RenderRBMasVendidos()
                'Actualizar la tabla encabezado
                
                If TIPODOCUMENTO = 33 Or TIPODOCUMENTO = 34 Then
                    Sql = "update EncFactura set Accion=0,estadoenvi=0 where nrofact=" & NUMERODTE & " and tpdoc=" & TIPODOCUMENTO
                    Ejecutar_Sql(sql)
                End If
                If TIPODOCUMENTO = 52 Then
                    Sql = "update EncDespacho set Accion=0,estadoenvi=0 where nrofact=" & NUMERODTE & " and tpdoc=" & TIPODOCUMENTO
                    Ejecutar_Sql(sql)
                End If
                
                
                CLIENTE_SELECCIONADO = False
                'validar tipo de documento por defecto
                GlbIdTransaccionTarjeta = ""
                SeleccionarDocumentoPorDefecto()
                TOTALEXENTOMONTO = 0

            Else
                Dim a As New Mensaje("Problemas en Generar Documento","Error al intentar pagar. No se pudo guardar este documento",2)
                a.TopMost = True
                a.StartPosition = FormStartPosition.CenterScreen
                If a.ShowDialog(Me) = DialogResult.OK Then
                End If
            End If
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function GenerarBoleta(Cpago,Fpago)
        Try
            Dim sql As String = ""
            NUMERODTE = ObtenerFolios(TIPODOCUMENTO)
            Dim ted = GenerarTed(NUMERODTE, TIPODOCUMENTO)
            If ted = "" Then
                Dim a As New Mensaje("Problemas en Generar Boleta","Error al intentar pagar. No existe folio para generar documento",2)
                If a.ShowDialog(Me) = DialogResult.OK Then
                End If
                Return False
            End If
            Dim Exento As Integer = CInt(TOTALEXENTOMONTO)
            Dim boleta_registrada = RegistrarBoleta(NUMERODTE, ted,TIPODOCUMENTO,Cpago,Fpago,Exento)
            If boleta_registrada = True Then
                For i = 0 To DgvPdctosAgregados.Rows.Count - 1
                    Dim detalle_registrado = RegistrarDetalleBoleta(NUMERODTE, TIPODOCUMENTO, i)
                Next
                ActualizarTablaConfigur(NUMERODTE,TIPODOCUMENTO)
                If GL_PagosTarjeta = 1 Then
                    If GL_TipoPagoTarjeta = 2 Then 'BciPagos
                        sql = "update Pagos_BCIPagos set NroFact=" & NUMERODTE & ",Tpdoc=" & TIPODOCUMENTO & " where SaleResponseId=" & GlbIdTransaccionTarjeta
                        Ejecutar_Sql(sql)
                    ElseIf GL_TipoPagoTarjeta = 3 Then 'MercadoPago
                        If Not String.IsNullOrWhiteSpace(GlbIdTransaccionTarjeta) Then
                            sql = "update Pagos_Pasarela set NroFact=" & NUMERODTE & ",Tpdoc=" & TIPODOCUMENTO & " where id=" & GlbIdTransaccionTarjeta
                            Ejecutar_Sql(sql)
                        End If
                    End If

                End If
                Thread.Sleep(1000) ' Pequeña pausa para evitar múltiples ejecuciones

                PrintBoleta.Print()
                CajeroOpciones.ReiniciarVenta()
                RenderRBMasVendidos()
                'Actualizar la tabla encabezado
                sql = "update EncBoleta set Accion=0,estadoenvi=0 where nrofact=" & NUMERODTE & " and tpdoc=" & TIPODOCUMENTO
                Ejecutar_Sql(sql)
                
                CLIENTE_SELECCIONADO = False
                GlbIdTransaccionTarjeta = ""
                SeleccionarDocumentoPorDefecto()
            Else
                MsgBox("Error al intentar pagar")
            End If
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "GenerarBoleta")
            Return False
        End Try
    End Function

    Public Function RegistrarBoleta(NroDoc, ted,Tpdoc,Cpago,Fpago,Exento)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim monto_iva = TOTALIVAMONTO
                Dim rut_cliente = "0"
                If RdFactura.Checked = True Then
                    rut_cliente = If(LblRutClienteSeleccionado.Text <> "", LblRutClienteSeleccionado.Text, "0")
                    rut_cliente = QuitarGuionYDV(rut_cliente)
                End If
                Dim efectivo = 0
                Dim vuelto = 0
                If FORMAPAGOSELECCIONADO = 1 Then 'Pago en efectivo
                    vuelto = PAGOEFECTIVO - TOTALAPAGAR
                End If
                Dim Cancelado As Integer = 0
                Dim CondPago As String = ""
                Select Case Cpago
                    Case 1 'Efectivo
                        CondPago = "CO"
                        Cancelado = 1
                    Case 2 'Tarjeta Crédito
                        CondPago = "CR"
                        Cancelado = 1
                    Case 3 'Traslado
                        CondPago = "ST"
                        Cancelado = 0
                End Select

                Dim sql = "INSERT INTO EncBoleta(NroFact,FechaEmi,HoraEmi,NombreCajero,CodCajero,Total,Efectivo,Vuelto,Descuento,Observ,Vendedor,CodImp1,MontoImp1,CodImp2,MontoImp2," &
                "CodImp3,MontoImp3,CodImp4,MontoImp4,CodImp5,MontoImp5,CodImp6,MontoImp6,FormaPago,NroDoc,BncCodigo,fecha_cheque,nulo,fechacierre,idturno,rutcli,Cancelada,Estacion," &
                "Emitida,NewReg,FechaTurno,CCosto,Bodega,Isla,accion,EstadoEnvi,ted,tpdoc,FPago,Exento) VALUES("
                sql = sql + $"{NroDoc}," 'NroFact
                sql = sql + $"{SQL_CONVERT(Date.Now.ToString("yyyy-MM-dd"))}," 'FechaEmi
                sql = sql + $"{SQL_CONVERT(DateTime.Now.ToString("HH:mm"))}," 'HoraEmi
                sql = sql + $"'{GL_USERNAME}'," 'NombreCajero
                sql = sql + $"'{Gl_Caja}'," 'CodCajero
                sql = sql + $"{TOTALAPAGAR}," 'Total
                sql = sql + $"{PAGOEFECTIVO}," 'Efectivo
                sql = sql + $"{vuelto}," 'Vuelto
                sql = sql + $"NULL," 'Descuento
                sql = sql + $"NULL," 'Observ
                sql = sql + $"{LblVendedor.Text}," 'Vendedor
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
                sql = sql + $"'{CondPago}'," 'FormaPago
                sql = sql + $"''," 'NroDoc
                sql = sql + $"'0'," 'BncCodigo
                sql = sql + $"NULL," 'fecha_cheque
                sql = sql + $"'0'," 'nulo
                sql = sql + $"{SQL_CONVERT(Date.Now.ToString("yyyy-MM-dd"))}," 'fechacierre
                sql = sql + $"'{GL_TURNO}'," 'idturno
                sql = sql + $"{rut_cliente}," 'rutcli
                sql = sql + $"'{Cancelado}'," 'Cancelada
                sql = sql + $"'{Gl_Sucursal}'," 'Estacion
                sql = sql + $"1," 'Emitida
                sql = sql + $"1," 'NewReg
                Dim fechaTurnoDate As String = " CONVERT(datetime, '" & cdate(Gl_FechaTurno).ToString("yyyy-MM-dd") & "', 120) "

                sql = sql + $"{fechaTurnoDate}," 'FechaTurno
                sql = sql + $"NULL," 'CCosto
                sql = sql + $"1," 'Bodega
                sql = sql + $"0," 'Isla
                sql = sql + $"1," 'accion
                sql = sql + $"1," 'EstadoEnvi
                sql = sql + $"'{ted}'," 'ted
                sql = sql + $"{Tpdoc}," 'tpdoc
                sql = sql + $"{Fpago}," 'FPago
                sql = sql + $"{Exento})" 'Exento
                'RegistrarLog(sql, "Caja", "RegistrarBoleta")
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "RegistrarBoleta")
            Return False
        End Try
    End Function

    Public Function RegistrarDetalleBoleta(NroDoc, Tpdoc, index)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim CodPromocion = "NULL"
            Dim CodArticulo = "NULL"
            Dim costo As Decimal 
            Dim Unitario = DgvPdctosAgregados.Rows(index).Cells("preciounidad").Value
            Dim Cantidad = DgvPdctosAgregados.Rows(index).Cells("cantidad").Value
            Dim TotReal = DgvPdctosAgregados.Rows(index).Cells("total").Value
            Dim MontoIva = DgvPdctosAgregados.Rows(index).Cells("totaliva").Value
            Dim espromo = DgvPdctosAgregados.Rows(index).Cells("espromo").Value
            Dim ProdPromos = DgvPdctosAgregados.Rows(index).Cells("ProdPromos").Value

            Dim um = DgvPdctosAgregados.Rows(index).Cells("um").Value
            Dim CodDepto = DgvPdctosAgregados.Rows(index).Cells("coddepto").Value
            Dim valor As Object = DgvPdctosAgregados.Rows(index).Cells("costo").Value
            If Not IsDBNull(valor) AndAlso valor IsNot Nothing Then
                 costo = Convert.ToDecimal(valor)

                If (DgvPdctosAgregados.Rows(index).Cells("costo").Value > 0) Then
                    Costo = DgvPdctosAgregados.Rows(index).Cells("costo").Value
                Else
                    Costo = 0
                End If
            Else
                Costo = 0
            End If

            Dim CodImp1 = DgvPdctosAgregados.Rows(index).Cells("codImp1").Value
            Dim CodImp2 = DgvPdctosAgregados.Rows(index).Cells("codImp2").Value
            Dim CodImp3 = DgvPdctosAgregados.Rows(index).Cells("codImp3").Value
            Dim Exento = DgvPdctosAgregados.Rows(index).Cells("exento").Value


            If espromo Then
                CodPromocion = DgvPdctosAgregados.Rows(index).Cells("idproducto").Value
                CodArticulo = CodPromocion
            Else
                CodArticulo = DgvPdctosAgregados.Rows(index).Cells("idproducto").Value
            End If

            Dim MontoNeto = TotReal - MontoIva
            Dim TasaIva = IVA
            Dim MontoExento = 0

            If Exento = "S" Then
                MontoNeto = 0
                TasaIva = 0
                MontoIva = 0
                MontoExento = TotReal
            End If


            Try
                Dim sql = "INSERT INTO DetBoleta(NroFact,Item,CodArticulo,Cantidad,Unitario,CodBarra,[Desc],TotReal,um,CodDepto,Costo,CodCajero,diferencia,tpdoc,CodImp,MontoImp,MontoNeto,MontoIva,TasaIVA,MontoExento, espromo, idpromo) VALUES("
                sql = sql + $"'{NroDoc}'," 'NroFact
                sql = sql + $"'{index + 1}'," 'Item
                sql = sql + $"{CodArticulo}," 'CodArticulo
                sql = sql + $"'{Cantidad}'," 'Cantidad
                sql = sql + $"'{Unitario}'," 'Unitario
                sql = sql + $"0," 'CodBarra
                sql = sql + $"0," 'Desc
                sql = sql + $"'{TotReal}'," 'TotReal
                sql = sql + $"'{um}'," 'um
                sql = sql + $"'{CodDepto}'," 'CodDepto
                sql = sql + $"'{Str(Costo)}'," 'Costo
                sql = sql + $"'{Gl_Caja}'," 'CodCajero
                sql = sql + $"''," 'diferencia
                sql = sql + $"{Tpdoc}," 'tpdoc
                sql = sql + $"0," 'CodImp
                sql = sql + $"0," 'MontoImp
                sql = sql + $"{MontoNeto}," 'MontoNeto
                sql = sql + $"{MontoIva}," 'MontoIVA
                sql = sql + $"{TasaIva}," 'TasaIVA
                sql = sql + $"{MontoExento}," 'MontoExento
                sql = sql + $"{espromo}," 'espromo
                If (espromo) Then
                    'Quitar "999000" de el codigo de promocion
                    CodPromocion = CodPromocion.Replace("999000", "")
                End If
                sql = sql + $"{CodPromocion}" 'CodPromocion
                sql = sql + $")"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()

                'Guardar Registro si es promo
                If espromo Then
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
                        GuardarPromos(kvp.Key, NroDoc, Tpdoc, Unitario, kvp.Value,CodPromocion)
                    Next

                Else
                    'Guardar Inventario
                    Dim CodBodega As Integer = 1 ' Hacer funcion para obtener bodega segun caja
                    If Not ActualizarInventario(CodArticulo,Cantidad,True,CodBodega,"V",Costo,MontoNeto) Then
                        RegistrarLog("Hay problemas para guardar Inventario", "Caja", "RegistrarDetalleDTE")
                    End If
                    'Guardar Insumos
                    GuardarInsumos(CodArticulo,NroDoc,TpDoc,Unitario,Cantidad)
                    
                End If
                
                Return True
            Catch ex As Exception
                RegistrarLog(ex.Message, "Caja", "RegistrarDetalleBoleta")
                Return False
            End Try
        End Using
    End Function

    Private Function GenerarTed(NroDoc, Tpdoc)
        Try
            Dim rutEmisor As String = BuscarEnParamBasicos("Rut") & "-" & BuscarEnParamBasicos("Dv")
            Dim tipoDocu As String = Tpdoc
            Dim folio As String = NroDoc
            Dim rutReceptor As String = LblRutClienteSeleccionado.Text
            Dim rSocialReceptor As String = LblRSClienteSeleccionado.Text
            Dim monto As String = Format(cint(LblTotal.Text), "0")
            Dim item As String = DgvPdctosAgregados.Rows(0).Cells("producto").Value 'nombre del primer artículo
            Dim caf As String = GetCafXml(NroDoc,Tpdoc)
            Dim TED As String = ""
            If caf.Equals("no_data") Then
                RegistrarLog("No Existe Folios para generar documento", "TED", "GenerarTed")
                Return ""
            End If
            Dim obj As New CrearTed
            Try
                TED = obj.Generar(rutEmisor, tipoDocu, folio, rutReceptor, rSocialReceptor, monto, item, caf)
            Catch ex As NullReferenceException
                RegistrarLog(ex.Message, "TED", "GenerarTed")
                Dim a As New Mensaje("Problema para Generar TED", "Ha ocurrido un problema para generar TED. CAF con problemas, consulte con administración", 2) With {
                    .StartPosition = FormStartPosition.CenterScreen,
                    .TopMost = True
                }

                If a.ShowDialog(Me) = DialogResult.OK Then
                    Return ""
                End If
            End Try
            
            Return TED
        Catch ex As Exception
            RegistrarLog(ex.Message, "TED", "GenerarTed")
            Return ""
        End Try
    End Function

    Private Function BuscarEnParamBasicos(column As String)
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

    Private Function GetCafXml(ByRef NroDoc As Integer,ByRef Tpdoc As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM caf WHERE tpdoc='{Tpdoc}' And fdesde <= '{NroDoc}' AND fhasta >= '{NroDoc}'"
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

    Public Function GetDataTableFromTable(Tabla, Optional filtro = "") As DataTable
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM {Tabla} {filtro}"
            Dim adapter As New OdbcDataAdapter(sql, mycon)
            mycon.Open()
            Dim dt As DataTable = New DataTable
            adapter.Fill(dt)
            Return dt
        End Using
    End Function

    Private Sub RenderRBMasVendidos()
        Dim dt = GetMasVendidos()
        Dim margen_izq = 0
        Dim margen_arriba = 20
        Dim posicion_columna = 0
        ' --- Cálculo dinámico ---
        Dim anchoDisponible As Integer = TabPage1.ClientSize.Width - 40 ' margen lateral
        Dim anchoBoton As Integer = 150 ' valor base
        Dim productos_por_fila As Integer = Math.Max(1, anchoDisponible \ anchoBoton)
        Dim contador_resultados = 0
        'TabPage1.Controls.Clear
        PanelMasVendidos.Controls.Clear()
        For x = 0 To dt.Rows.Count - 1
            contador_resultados = contador_resultados + 1
            posicion_columna = posicion_columna + 1
            If posicion_columna = 1 Then
                margen_izq = 20
            Else
                margen_izq = margen_izq + anchoBoton
            End If
            Dim espromo = IIf(dt.Rows(x).Item("espromo") = 1, True, False)
            DibujarBtn(dt.Rows(x).Item("cod"), dt.Rows(x).Item("nombre"), dt.Rows(x).Item("pventa"), espromo, margen_izq, margen_arriba,TabPage1)
            If posicion_columna = productos_por_fila Then
                margen_arriba = margen_arriba + anchoBoton
                margen_izq = 0
                posicion_columna = 0
            End If
        Next
    End Sub

    'sección: Dibujar botones de productos
    Private Sub DibujarBtnDepto(index As String, nombre As String, precio As Integer, espromo As Boolean, M_Izq As Integer, M_Arriba As Integer, Tab As TabPage)
        Dim ESP As Integer = M_Arriba 'Espacio entre CheckBoxs
        Dim Margen_Izq As Integer = M_Izq
        Dim Tipo As String = 1 '
        Dim I As Integer = 0
        Dim pantalla As System.Windows.Forms.Screen = System.Windows.Forms.Screen.PrimaryScreen

        Try
            Dim CodDepto As String = index
            
            Dim Img As String = ""
            If nombre = "****VOLVER****" then
                Img  = "volver.png"
                nombre = "VOLVER"
                index = "Volver"
            Else
                Img  = BuscaBasicos("ruta_imagen","DEPARTAMENTOS d left join iconos i on d.Imagen = i.id","  WHERE CodDepto =" & CodDepto)
            End If

            Dim ruta As String = path & "\iconos\" & Img
            If File.Exists(ruta) Then
            Else
                ruta = path & "\iconos\NO_EXISTE_ICONO.png"
            End If
            Dim tieneImgReal As Boolean = File.Exists(ruta) AndAlso Not ruta.EndsWith("NO_EXISTE_ICONO.png", StringComparison.OrdinalIgnoreCase)
            Dim checK As New RadioButton
            Dim name = index 'si es promo, lo identifico con el simbolo #. Luego al usar CheckProductos_Clicked() se discrimina entre producto o promo según tenga esté símbolo
            With checK
                .Width = 140
                .Height = 130
                .Font = New Font("Segoe UI", 9, FontStyle.Bold)
                .Text = nombre 
                If tieneImgReal Then .Image = RedimensionarImagen(ruta, 52, 52)
                .Name = name 'Ésta es la clave de la solución: le damos un nombre distintivo a cada checkbox para luego poder identificar sus propiedades
                .Location = New Point(Margen_Izq, ESP)
                .Visible = True
                .Appearance = Appearance.Button
            End With
            StyleProductCard(checK, ColorPrimary, tieneImgReal)
            AddHandler checK.Click, AddressOf CheckDepto_Clicked
            If Tab.Name.Equals("TabPage1") Then
                PanelMasVendidos.Controls.Add(checK)
            ElseIf Tab.Name.Equals("TabPage5") Then
                PanelRapido.Controls.Add(checK)
            Else
                Tab.Controls.Add(checK)
            End If
            
            checK.BringToFront() 'Indispensable para que se vea el checkbox
            I = I + 1
            Dim Tooltip2 As New ToolTip
            Tooltip2.SetToolTip(checK, nombre)
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "DibujarBtn")
        End Try
    End Sub
    Private Sub DibujarBtn(index As String, nombre As String, precio As Integer, espromo As Boolean, M_Izq As Integer, M_Arriba As Integer, Tab As TabPage)
        Dim ESP As Integer = M_Arriba 'Espacio entre CheckBoxs
        Dim Margen_Izq As Integer = M_Izq
        Dim Tipo As String = 1 '
        Dim I As Integer = 0
        Dim pantalla As System.Windows.Forms.Screen = System.Windows.Forms.Screen.PrimaryScreen

        Try
            Dim CodDepto As String = ""
            Dim Img As String = ""
            If not espromo Then
                CodDepto = BuscaBasicos("CodDepto", "Articulos", " WHERE CodArti =" & index)
                Img = BuscaBasicos("ruta_imagen","DEPARTAMENTOS d left join iconos i on d.Imagen = i.id","  WHERE CodDepto =" & CodDepto)
            End If


            Dim ruta As String = path & "\iconos\" & Img
            If File.Exists(ruta) Then
            Else
                If espromo Then
                    ruta = path & "\iconos\PROMOCIONES.png"
                Else
                    ruta = path & "\iconos\NO_EXISTE_ICONO.png"
                End If
            End If
            Dim tieneImgReal As Boolean = File.Exists(ruta) AndAlso Not ruta.EndsWith("NO_EXISTE_ICONO.png", StringComparison.OrdinalIgnoreCase)
            Dim checK As New RadioButton
            Dim name = If(espromo = True, "#" & index, index) 'si es promo, lo identifico con el simbolo #. Luego al usar CheckProductos_Clicked() se discrimina entre producto o promo según tenga esté símbolo
            With checK
                .Width = 140
                .Height = 130
                .Font = New Font("Segoe UI", 9, FontStyle.Bold)
                .Text = nombre & vbCrLf & "$" & precio
                If tieneImgReal Then .Image = RedimensionarImagen(ruta, 52, 52)
                .Name = name 'Ésta es la clave de la solución: le damos un nombre distintivo a cada checkbox para luego poder identificar sus propiedades
                .Location = New Point(Margen_Izq, ESP)
                .Visible = True
                .Appearance = Appearance.Button
            End With
            StyleProductCard(checK, If(espromo, ColorWarning, ColorTileBg), tieneImgReal)
            AddHandler checK.Click, AddressOf CheckProductos_Clicked
            If Tab.Name.Equals("TabPage1") Then
                PanelMasVendidos.Controls.Add(checK)
            ElseIf Tab.Name.Equals("TabPage5") Then
                PanelRapido.Controls.Add(checK)
            Else
                Tab.Controls.Add(checK)
            End If
            
            checK.BringToFront() 'Indispensable para que se vea el checkbox
            I = I + 1
            Dim Tooltip2 As New ToolTip
            Tooltip2.SetToolTip(checK, nombre)
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "DibujarBtn")
        End Try
    End Sub
    Public Function RedimensionarImagen(ruta As String, ancho As Integer, alto As Integer) As Image
        Dim original As Image = Image.FromFile(ruta)
        Return New Bitmap(original, ancho, alto)
    End Function

    Private Function GetMasVendidos() As DataTable
        Dim dt As New DataTable
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT TOP 16 foo.* FROM ( " &
                    "SELECT TOP 16 db.CodArticulo AS cod, a.Descripcion AS nombre, a.PVenta AS pventa, 0 AS espromo, sum(db.Cantidad) AS total " &
                    "FROM EncBoleta eb " &
                    "INNER JOIN DetBoleta db ON db.NroFact = eb.NroFact " &
                    "INNER JOIN Articulos a ON a.CodArti = db.CodArticulo " &
                    $"WHERE eb.FechaEmi >= DATEADD(DAY, {MASVENDIDOS_DIASDESDE}, GETDATE()) " &
                    $"AND DATEPART(HOUR ,(CAST(eb.HoraEmi AS TIME))) >= {MASVENDIDOS_HHMIN} " &
                    $"AND DATEPART(HOUR ,(CAST(eb.HoraEmi AS TIME))) <= {MASVENDIDOS_HHMAX} " &
                    "AND ISNULL(db.espromo, 0) = 0 " &
                    "GROUP BY db.CodArticulo, a.Descripcion, a.PVenta " &
                    "UNION ALL " &
                    "SELECT TOP 16 p.id AS cod, p.nombre AS nombre, p.precio AS pventa, 1 AS espromo, sum(db.Cantidad) AS total " &
                    "FROM EncBoleta eb " &
                    "INNER JOIN DetBoleta db ON db.NroFact = eb.NroFact AND db.tpdoc = eb.tpdoc " &
                    "INNER JOIN promociones p ON p.id = db.idpromo " &
                    $"WHERE eb.FechaEmi >= DATEADD(DAY, {MASVENDIDOS_DIASDESDE}, GETDATE()) " &
                    $"AND DATEPART(HOUR ,(CAST(eb.HoraEmi AS TIME))) >= {MASVENDIDOS_HHMIN} " &
                    $"AND DATEPART(HOUR ,(CAST(eb.HoraEmi AS TIME))) <= {MASVENDIDOS_HHMAX} " &
                    "AND db.espromo = 1 " &
                    "GROUP BY p.id , p.nombre, p.precio " &
                    ") AS foo ORDER BY foo.total DESC"
                mycon.Open()
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                adapter.Fill(dt)
                Return dt
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "GetMasVendidos")
            Return dt
        End Try
    End Function

    Private Function HayClienteSeleccionado()
        If RdBoleta.Checked Then
            If CLIENTE_SELECCIONADO = True Then
                Return True
            End If
        End If

        If RdFactura.Checked Then
            If LblRutClienteSeleccionado.Text <> "" Then
                Return True
            End If
        End If
        Return False
    End Function

    Private Function GetCliente(rut As Integer) As DataTable
        Dim dt As New DataTable
        Try
            
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"SELECT TOP 1 rut,dv, Direccion AS direccion, RSocial AS nombre,comuna,ciudad,giro FROM clientes WHERE rut = '{rut}'"
                mycon.Open()
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                adapter.Fill(dt)
                Return dt
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "GetCliente")
            Return dt
        End Try
    End Function

    Private Sub PrintBoleta_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintBoleta.PrintPage
        Try
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None
            Dim font = "Arial"
            Dim dtParamBasicos = GetDataTableFromTable("ParamBasicos")
            Dim dtSucursales = GetDataTableFromTable("Sucursales")

            Dim Salto As Integer = 0
            Dim SaltoLetraChica As Integer = 15
            ' La fuente a usar
            Dim prFont As New Font(font, 15, FontStyle.Regular)
            ' la posición superior
            Dim MuestraTotales As Boolean = False
            'imprimimos la fecha y hora
            prFont = New Font(font, 9, FontStyle.Bold)
            Salto = Salto + 70
            Dim rect1 As New Rectangle(3, 0, 280, Salto)

            Using borderPen As New Pen(Color.Black, 1.5F)
                e.Graphics.DrawRectangle(borderPen, rect1)
            End Using
            Dim stringFormat As New StringFormat With {
                .Alignment = StringAlignment.Center,
                .LineAlignment = StringAlignment.Center
            }

            Dim stringFormatCenter As New StringFormat With {
                .Alignment = StringAlignment.Center,
                .LineAlignment = StringAlignment.Center
            }

            Dim stringFormatLeft As New StringFormat With {
                .Alignment = StringAlignment.Near,
                .LineAlignment = StringAlignment.Near
            }
            Dim TextoDocumento As String = "R.U.T " & FormatNumber(dtParamBasicos.Rows(0).Item("Rut"), 0) & "-" & dtParamBasicos.Rows(0).Item("Dv") & vbCrLf
            Select TIPODOCUMENTO
                Case 39
                    TextoDocumento = TextoDocumento & "BOLETA ELECTRONICA"
                Case 41
                    TextoDocumento = TextoDocumento & "BOLETA ELECTRONICA EXENTA"
            End Select
            TextoDocumento = TextoDocumento & vbCrLf
            TextoDocumento = TextoDocumento & FormatNumber(Math.Round(NUMERODTE, 0), 0) & vbCrLf
            e.Graphics.DrawString(TextoDocumento, prFont, Brushes.Black, rect1, stringFormat)
            'SII
            Salto = Salto + 5
            e.Graphics.DrawString(dtParamBasicos.Rows(0).Item("OficinaSII"), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 15), stringFormat)
            'Razon Social
            Dim SaltoLineaEmi As Integer
            SaltoLineaEmi = 1
            Salto = Salto + 15
            prFont = New Font(font, 7.5F, FontStyle.Bold)
            e.Graphics.DrawString(dtParamBasicos.Rows(0).Item("RazonSocial"), prFont, Brushes.Black, 0, Salto)
            'Direccion y Giro
            prFont = New Font(font, 7, FontStyle.Bold)

            Dim DireccionEmi As String = Convert.ToString(dtParamBasicos.Rows(0).Item("Direccion")).Trim()

            Salto = Salto + SaltoLetraChica

            Dim dirRect As New RectangleF(60, Salto, 220, 80)
            e.Graphics.DrawString(("Casa Matriz: ").PadRight(12), prFont, Brushes.Black, New RectangleF(0, Salto, 62, 15))
            e.Graphics.DrawString(DireccionEmi, prFont, Brushes.Black, dirRect)
            Dim hDir As Integer = CInt(Math.Ceiling(e.Graphics.MeasureString(DireccionEmi, prFont, 220).Height))
            Salto = Salto + Math.Max(SaltoLetraChica, hDir + 2)

            Dim GiroEmi As String = Convert.ToString(dtParamBasicos.Rows(0).Item("Giro")).Trim()

            Dim giroRect As New RectangleF(28, Salto, 252, 80)
            e.Graphics.DrawString(("Giro: "), prFont, Brushes.Black, New RectangleF(0, Salto, 30, 15))
            e.Graphics.DrawString(GiroEmi, prFont, Brushes.Black, giroRect)
            Dim hGiro As Integer = CInt(Math.Ceiling(e.Graphics.MeasureString(GiroEmi, prFont, 252).Height))
            Salto = Salto + Math.Max(SaltoLetraChica, hGiro + 2)
            SaltoLineaEmi = 1

            prFont = New Font(font, 7, FontStyle.Bold)

            'Dim dtCiudad = GetDataTableFromTable("Provincias", $"WHERE idProvincia = '{dtParamBasicos.Rows(0).Item("Ciudad")}'")
            Dim dtCiudad = dtParamBasicos.Rows(0).Item("Ciudad")

            Dim tablaVacia As Boolean = dtSucursales Is Nothing OrElse
                                 dtSucursales.Columns.Count = 0 OrElse
                                 dtSucursales.Rows.Count = 0 OrElse
                                 dtSucursales.Rows.Cast(Of DataRow).All(Function(row) String.IsNullOrWhiteSpace(row("CodSucursal").ToString()) AndAlso
                                                                                 String.IsNullOrWhiteSpace(row("Estacion").ToString()))

            If Not tablaVacia Then
                Dim nombreSucursal As String = Convert.ToString(dtSucursales.Rows(0).Item("NombreEstacion")).Trim()
                e.Graphics.DrawString("Sucursal: ", prFont, Brushes.Black, New RectangleF(0, Salto, 50, 15))
                e.Graphics.DrawString(nombreSucursal, prFont, Brushes.Black, New RectangleF(48, Salto, 232, 60))
                Dim hSuc As Integer = CInt(Math.Ceiling(e.Graphics.MeasureString(nombreSucursal, prFont, 232).Height))
                Salto = Salto + Math.Max(SaltoLetraChica, hSuc + 2)
            End If

            e.Graphics.DrawString(("Ciudad: "), prFont, Brushes.Black, New RectangleF(0, Salto, 45, 15))
            'e.Graphics.DrawString(dtCiudad.Rows(0).Item("Nombre"), prFont, Brushes.Black, New Rectangle(40, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(Convert.ToString(dtCiudad).Trim(), prFont, Brushes.Black, New RectangleF(40, Salto, 240, 15))

            If HayClienteSeleccionado() = True Then
                'DATOS CLIENTE
                Dim dtCliente = GetCliente(NUMERODTE)

                For x = 0 To dtCliente.Rows.Count - 1

                    Salto = Salto + (SaltoLetraChica * SaltoLineaEmi + 2)

                    e.Graphics.DrawString(("Rut Cliente: "), prFont, Brushes.Black, New Rectangle(0, Salto, 60, 10 * SaltoLineaEmi))
                    e.Graphics.DrawString(dtCliente.Rows(x).Item("rut"), prFont, Brushes.Black, New Rectangle(60, Salto, 220, 10 * SaltoLineaEmi))

                    Salto = Salto + (SaltoLetraChica * SaltoLineaEmi + 2)

                    e.Graphics.DrawString(("Nombre Cliente: "), prFont, Brushes.Black, New Rectangle(0, Salto, 77, 10 * SaltoLineaEmi))
                    e.Graphics.DrawString(dtCliente.Rows(x).Item("nombre"), prFont, Brushes.Black, New Rectangle(77, Salto, 203, 10 * SaltoLineaEmi))

                    Salto = Salto + (SaltoLetraChica * SaltoLineaEmi + 2)

                    e.Graphics.DrawString(("Direccion Cliente: "), prFont, Brushes.Black, New Rectangle(0, Salto, 85, 10 * SaltoLineaEmi))
                    e.Graphics.DrawString(dtCliente.Rows(x).Item("direccion"), prFont, Brushes.Black, New Rectangle(85, Salto, 190, 10 * SaltoLineaEmi))
                Next
                'FIN DATOS CLIENTE
            End If

            Salto = Salto + (SaltoLetraChica * SaltoLineaEmi + 2)

            Dim blackPen As Pen = New Pen(Color.Black, 1.5F)
            Dim point1 As PointF = New PointF(0, Salto + 2)
            Dim point2 As PointF = New PointF(280, Salto + 2)
            e.Graphics.DrawLine(blackPen, point1, point2)

            Dim dtEncBoleta = GetDataTableFromTable("EncBoleta", $"WHERE NroFact = {NUMERODTE} and Tpdoc = {TIPODOCUMENTO}")

            prFont = New Font(font, 7, FontStyle.Bold)

            Salto = Salto + (15)
            e.Graphics.DrawString(("Fecha emision: "), prFont, Brushes.Black, New Rectangle(0, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(Format(dtEncBoleta.Rows(0).Item("FechaEmi"), "dd-MM-yyyy") & " " & Format(dtEncBoleta.Rows(0).Item("HoraEmi"), "HH:mm:ss"), prFont, Brushes.Black, New Rectangle(75, Salto, 270, 10 * SaltoLineaEmi))

            Salto = Salto + (15)
            e.Graphics.DrawString(("Caja: "), prFont, Brushes.Black, New Rectangle(0, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(Format(CType(Gl_Caja, Integer), "00"), prFont, Brushes.Black, New Rectangle(30, Salto, 270, 10 * SaltoLineaEmi))
            Dim Cpago As Integer = 1
            Select Case dtEncBoleta.Rows(0).Item("FormaPago")
                Case "CO"
                    Cpago = 1
                Case "CR"
                    Cpago = 2
                Case "ST"
                    Cpago = 3
            End Select


            Dim dtFormaPago = GetDataTableFromTable("FormaPago", $"WHERE Codigo = " & dtEncBoleta.Rows(0).Item("FPago"))
            Dim dtCondPago = GetDataTableFromTable("CondPagos", $"WHERE Codigo = " & Cpago)

            Salto = Salto + (15)
            e.Graphics.DrawString(("Cond. Pago: "), prFont, Brushes.Black, New Rectangle(0, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(dtCondPago.Rows(0).Item("Descripcion"), prFont, Brushes.Black, New Rectangle(60, Salto, 270, 10 * SaltoLineaEmi))

            Salto = Salto + (15)

            e.Graphics.DrawString(("Forma Pago: "), prFont, Brushes.Black, New Rectangle(0, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(dtFormaPago.Rows(0).Item("Descripcion"), prFont, Brushes.Black, New Rectangle(60, Salto, 270, 10 * SaltoLineaEmi))

            Salto = Salto + (15)

            point1 = New PointF(0, Salto)
            point2 = New PointF(280, Salto)
            e.Graphics.DrawLine(blackPen, point1, point2)

            'Agregar datos de Pago con Tarjeta
            If GL_PagosTarjeta.Equals(1) And (dtFormaPago.Rows(0).Item("Descripcion").Equals("TRANSBANK") Or dtFormaPago.Rows(0).Item("Descripcion").Equals("BCIPAGOS") Or dtFormaPago.Rows(0).Item("Descripcion").Equals("MERCADOPAGO")) Then
                Select Gl_TipoPagoTarjeta
                    Case "1" 'Transbank
                        'Obtener datos del Pago
                        'Dim DatosT As New RespuestaTransbank
                        'DatosT = DB.Instancia.TransbankDetalle(LblEpsonTPDoc.Text, LblEpsonNroDoc.Text)
                        'Salto = Salto + (SaltoLetraChica * 2) + 3
                        'point1 = New PointF(0, Salto)
                        'point2 = New PointF(280, Salto)
                        'e.Graphics.DrawLine(blackPen, point1, point2)

                        'Salto = Salto + SaltoLetraChica
                        'e.Graphics.DrawString(("DETALLE TRANSBANK"), prFont, Brushes.Black, 0, Salto)
                        'Salto = Salto + SaltoLetraChica

                        'e.Graphics.DrawString(("NRO TARJETA"), prFont, Brushes.Black, 0, Salto)
                        'e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        'e.Graphics.DrawString("************" & DatosT.Last4Digits, prFont, Brushes.Black, 95, Salto)
                        'Salto = Salto + SaltoLetraChica

                        'e.Graphics.DrawString(("TERMINAL"), prFont, Brushes.Black, 0, Salto)
                        'e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        'e.Graphics.DrawString(DatosT.TerminalId, prFont, Brushes.Black, 95, Salto)

                        'Salto = Salto + SaltoLetraChica

                        'e.Graphics.DrawString(("NUM_OPER"), prFont, Brushes.Black, 0, Salto)
                        'e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        'e.Graphics.DrawString(DatosT.OperationNumber, prFont, Brushes.Black, 95, Salto)

                        'Salto = Salto + SaltoLetraChica

                        'e.Graphics.DrawString(("COD_AUTO"), prFont, Brushes.Black, 0, Salto)
                        'e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        'e.Graphics.DrawString(DatosT.AuthorizationCode, prFont, Brushes.Black, 95, Salto)

                        'Salto = Salto + SaltoLetraChica
                        'Dim TipoTarjeta As String = ""
                        'Select DatosT.CardType
                        '    Case "DB"
                        '        TipoTarjeta = "TARJETA DEBITO"
                        '    Case "VI"
                        '        TipoTarjeta = "TARJETA VISA"
                        '    Case "CR"
                        '        TipoTarjeta = "TARJETA CREDITO"
                        'End Select
                        'e.Graphics.DrawString(("TIPO_TARJETA"), prFont, Brushes.Black, 0, Salto)
                        'e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        'e.Graphics.DrawString(DatosT.CardType & " - " & TipoTarjeta, prFont, Brushes.Black, 95, Salto)

                        'Salto = Salto + (SaltoLetraChica * 2) + 3
                        'point1 = New PointF(0, Salto)
                        'point2 = New PointF(280, Salto)
                        'e.Graphics.DrawLine(blackPen, point1, point2)
                    Case "2" 'BCIPagos
                        Dim DatosT As New RespuestaPagosTarjeta
                        DatosT = BCIPagosDetalle(NUMERODTE, TIPODOCUMENTO)

                        Salto = Salto + SaltoLetraChica
                        e.Graphics.DrawString(("DETALLE BCI PAGOS"), prFont, Brushes.Black, 0, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("NRO TARJETA"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.Last4Digits, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica


                        e.Graphics.DrawString(("TERMINAL"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.TerminalId, prFont, Brushes.Black, 95, Salto)

                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("NUM_OPER"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.OperationNumber, prFont, Brushes.Black, 95, Salto)

                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("COD_AUTO"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.AuthorizationCode, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("TIPO_TARJETA"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.CardBrand, prFont, Brushes.Black, 95, Salto)

                        Salto = Salto + SaltoLetraChica
                        point1 = New PointF(0, Salto)
                        point2 = New PointF(280, Salto)
                        e.Graphics.DrawLine(blackPen, point1, point2)
                    Case "3" 'MercadoPago
                        Dim DatosT As New RespuestaPagosTarjeta
                        DatosT = MercadoPagoDetalle(NUMERODTE, TIPODOCUMENTO)

                        Salto = Salto + SaltoLetraChica
                        e.Graphics.DrawString(("DETALLE MERCADO PAGO"), prFont, Brushes.Black, 0, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("NRO TARJETA"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString("****" & DatosT.Last4Digits, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("TERMINAL"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.TerminalId, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica

                        Dim numOperMP As String = If(Not String.IsNullOrWhiteSpace(DatosT.OperationNumber), DatosT.OperationNumber, DatosT.Ticket)
                        e.Graphics.DrawString(("NUM_OPER"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(numOperMP, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("COD_AUTO"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.AuthorizationCode, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("TIPO_TARJETA"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.CardBrand & " " & DatosT.CardType, prFont, Brushes.Black, 95, Salto)

                        Salto = Salto + SaltoLetraChica
                        point1 = New PointF(0, Salto)
                        point2 = New PointF(280, Salto)
                        e.Graphics.DrawLine(blackPen, point1, point2)

                    Case Else

                End Select
            End If


            Salto = Salto + (15)

            e.Graphics.DrawString(("CANT"), prFont, Brushes.Black, New Rectangle(0, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(("PRODUCTO"), prFont, Brushes.Black, New Rectangle(50, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(("P.UNIT"), prFont, Brushes.Black, New Rectangle(170, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(("TOTAL"), prFont, Brushes.Black, New Rectangle(230, Salto, 270, 10 * SaltoLineaEmi))

            Salto = Salto + (15)

            point1 = New PointF(0, Salto)
            point2 = New PointF(280, Salto)
            e.Graphics.DrawLine(blackPen, point1, point2)

            Dim total = 0
            Dim totalPorProducto = 0

            stringFormat.Alignment = StringAlignment.Far
            stringFormat.LineAlignment = StringAlignment.Far
            'Detalle
            Dim dtDetBoleta = GetDataTableFromTable("DetBoleta", $"WHERE NroFact = {NUMERODTE} and Tpdoc = {TIPODOCUMENTO}")
            Dim total_iva = 0
            For Each dtRow as DataRow in dtDetBoleta.Rows
                'Aquí se podría agregar lógica para imprimir detalles adicionales si es necesario
                Salto = Salto + (15)
                Dim nombre_item As String
                If dtRow("espromo") Then
                    'quitar cod promo "999000"
                    Dim Cod As String
                    Cod = dtRow("CodArticulo").ToString.Replace("999000","")
                    Dim articulo = GetDataTableFromTable("promociones", $"WHERE id = " & Cod)
                    nombre_item = articulo.Rows(0).Item("nombre").ToString()
                else
                    Dim articulo = GetDataTableFromTable("Articulos", $"WHERE CodArti = " & dtRow("CodArticulo").ToString)
                    nombre_item = articulo.Rows(0).Item("Descripcion").ToString()
                End if
                If nombre_item.Length > 18 Then
                    nombre_item = nombre_item.Remove(18) & "."
                End If
                total_iva = total_iva + dtRow("MontoIva")
                e.Graphics.DrawString(dtRow("Cantidad").ToString(), prFont, Brushes.Black, New Rectangle(5, Salto, 270, 10 * SaltoLineaEmi))
                e.Graphics.DrawString(nombre_item, prFont, Brushes.Black, New Rectangle(50, Salto, 270, 10 * SaltoLineaEmi))
                e.Graphics.DrawString(("$" & FormatNumber(Math.Round(dtRow("Unitario"), 0), 0)), prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormat)
                e.Graphics.DrawString(("$" & FormatNumber(Math.Round(dtRow("TotReal"), 0), 0)), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormat)
                total += dtRow("TotReal")
            Next

            Salto = Salto + (15)

            point1 = New PointF(0, Salto)
            point2 = New PointF(280, Salto)
            e.Graphics.DrawLine(blackPen, point1, point2)

            Salto = Salto + (15)

            e.Graphics.DrawString(("TOTAL"), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormatLeft)
            e.Graphics.DrawString(("$" & FormatNumber(Math.Round(total, 0), 0)), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormat)

            Salto = Salto + (15)

            point1 = New PointF(0, Salto)
            point2 = New PointF(280, Salto)
            e.Graphics.DrawLine(blackPen, point1, point2)

            Salto = Salto + (15)

            Dim pago As Integer = total

            If FORMAPAGOSELECCIONADO = 1 Then
                pago = dtEncBoleta.Rows(0).Item("Efectivo")
            End If

            e.Graphics.DrawString(("PAGO"), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormatLeft)
            e.Graphics.DrawString(("$" & FormatNumber(Math.Round(pago), 0, 0)), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormat)

            Salto = Salto + (15)

            e.Graphics.DrawString(("VUELTO"), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormatLeft)
            e.Graphics.DrawString(("$" & FormatNumber(Math.Round(dtEncBoleta.Rows(0).Item("Vuelto"), 0), 0)), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormat)

            Salto = Salto + (15)

            'atendedor
            Dim Vendedor As String = BuscaBasicos("Nombre", "Vendedor", " WHERE Vendedor =" & dtEncBoleta.Rows(0).Item("Vendedor"))
            e.Graphics.DrawString(("Atendedor: " & Vendedor), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormatCenter)

            Salto = Salto + (15)

            point1 = New PointF(0, Salto)
            point2 = New PointF(280, Salto)
            e.Graphics.DrawLine(blackPen, point1, point2)

            Salto = Salto + (15)

            If TIPODOCUMENTO = 39 Then
                e.Graphics.DrawString("El IVA de esta Boleta es de $" & CType(total_iva, Integer), prFont, Brushes.Black, New Rectangle(60, Salto, 270, 10 * SaltoLineaEmi))
            End if
            Dim Message As String = If(IsDBNull(dtEncBoleta.Rows(0).Item("ted")), "", dtEncBoleta.Rows(0).Item("ted").ToString())
            Salto = Salto + SaltoLetraChica
            Dim altoTimbre As Integer = DibujarTimbrePDF417(e.Graphics, Message, Salto)
            Salto = Salto + altoTimbre + 10

            prFont = New Font(font, 7, FontStyle.Bold)

            Dim txt_resolucion = "Timbre Electronico SII" & vbCrLf & "Res "

            Dim FechaResolucion As String = ""
            'revisar si la fecha es nula o vacia
            If dtParamBasicos.Rows(0).Item("FechaResolucion") Is DBNull.Value Then
                FechaResolucion = Date.Now()
                'Extraer año de la fecha
                FechaResolucion = Year(FechaResolucion)
            Else
                FechaResolucion = dtParamBasicos.Rows(0).Item("FechaResolucion")
                'Extraer año de la fecha
                FechaResolucion = Year(FechaResolucion)
            End If

            txt_resolucion = txt_resolucion & dtParamBasicos.Rows(0).Item("Resolucion") & " de " & FechaResolucion
            txt_resolucion = txt_resolucion & " verifique documento www.sii.cl"

            stringFormat.Alignment = StringAlignment.Center
            stringFormat.LineAlignment = StringAlignment.Center

            e.Graphics.DrawString(txt_resolucion, prFont, Brushes.Black, New Rectangle(0, Salto, 280, 30), stringFormat)

            e.HasMorePages = False
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "PrintBoleta_PrintPage")
        End Try
    End Sub

    Private Sub LblTotal_TextChanged(sender As Object, e As EventArgs) Handles LblTotal.TextChanged
        TOTALAPAGAR = LblTotal.Text
    End Sub

    Private Function ObtenerAtendedoresDesdeApertura() As DataTable
        Dim dt As New DataTable
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT v.Vendedor AS id, v.Nombre AS nombre FROM AperturasCaja ac " &
                      "LEFT JOIN AperturasCajasAtendedores aca ON aca.idApertura = ac.id " &
                      "LEFT JOIN Vendedor v ON v.Vendedor = aca.idAtendedores " &
                      "WHERE ac.fecha = ? and ac.Turno= ? group by v.Vendedor,v.Nombre"

                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.Parameters.AddWithValue("@fecha", Gl_FechaTurno)
                cmd.Parameters.AddWithValue("@Turno", GL_TURNO)

                mycon.Open()
                Dim adapter As New OdbcDataAdapter(cmd)
                adapter.Fill(dt)
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "ObtenerAtendedoresDesdeApertura")
        End Try
        Return dt
    End Function
    Private Function VendedoresApertura()
        Dim dt As New DataTable
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT top(1) v.Vendedor AS id, v.Nombre AS nombre FROM AperturasCaja ac " &
                      "LEFT JOIN AperturasCajasAtendedores aca ON aca.idApertura = ac.id " &
                      "LEFT JOIN Vendedor v ON v.Vendedor = aca.idAtendedores " &
                      "WHERE ac.fecha = ? and ac.Turno= ?  and ac.atendedorIni = v.Vendedor group by v.Vendedor,v.Nombre"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.Parameters.AddWithValue("@fecha", Gl_FechaTurno)
                cmd.Parameters.AddWithValue("@Turno", GL_TURNO)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    BtnVendedor.Text = reader("nombre")
                    LblVendedor.Text = reader("id")
                End While
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "ObtenerAtendedoresDesdeApertura")
        End Try
        Return dt
    End Function
    '
    'Public Sub SetIniCmbAtendedores()
    '    Dim sql = ""
    '    Try
    '        Using mycon As New OdbcConnection(myStringConnection)
    '            sql = $"SELECT * FROM AperturasCaja WHERE fecha = '{Gl_FechaActual}'"
    '            mycon.Open()
    '            Dim cmd As New OdbcCommand(sql, mycon)
    '            Dim reader = cmd.ExecuteReader
    '            While reader.Read
    '                CmbAtendedores.SelectedValue = reader("atendedorIni")
    '            End While
    '        End Using
           
    '    Catch ex As Exception
    '        RegistrarLog(ex.Message, "Caja", "SetIniCmbAtendedores")
    '    End Try
    'End Sub

    'Private Sub CargarCmbAtendedores()
    '    Try
    '        Using mycon As New OdbcConnection(myStringConnection)
    '            Dim dt As New DataTable
    '            Dim sql = "SELECT Vendedor AS id, Nombre AS nombre FROM Vendedor"
    '            mycon.Open()
    '            Dim adapter As New OdbcDataAdapter(sql, mycon)
    '            adapter.Fill(dt)
    '            CmbAtendedores.ValueMember = "id"
    '            CmbAtendedores.DisplayMember = "nombre"
    '            CmbAtendedores.DataSource = dt
    '            CmbAtendedores.SelectedIndex = 0
    '        End Using
             
    '    Catch ex As Exception
    '        RegistrarLog(ex.Message, "Caja", "CargarCmbAtendedores")
    '    End Try
    'End Sub

    'Private Sub CargarCmbAtendedoresSeleccionados(dt As DataTable)
    '    CmbAtendedores.ValueMember = "id"
    '    CmbAtendedores.DisplayMember = "nombre"
    '    CmbAtendedores.DataSource = dt
    '    CmbAtendedores.SelectedIndex = 0
        
    'End Sub

    Private Sub Caja_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.Escape Then
            Dim res = MsgBox("¿Desea salir del sistema?", vbYesNo, "Saliendo del sistema.")
            If res = vbYes Then
                Application.Exit()
            End If
        End If
    End Sub

    Private Sub TxtCodProducto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCodProducto.KeyPress
        SoloNumerico(e)
    End Sub
    Private Sub TabsProductos_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabsProductos.SelectedIndexChanged
        ' Code to execute after the selected tab has changed
        ' You can check TabControl1.SelectedIndex or TabControl1.SelectedTab to identify the new tab
        'MessageBox.Show("Selected tab index changed to: " & TabsProductos.SelectedIndex.ToString())
        Select TabsProductos.SelectedIndex.ToString()
            Case 0
                SetConfigMasVendidos()
                RenderRBMasVendidos()
            Case 1
                PoblarDgvPromociones()
            Case 2
                PoblarDgvDepartamentos("")
            Case 4
                If TabPage4.Controls.Count = 0 Then
                    LlenarDataGridProductos(IsNumeric(TxtBusqueda.Text), TxtBusqueda.Text.Trim())
                End If
        End Select
    End Sub

    Private Sub PrintDTE_PrintPage(sender As Object, e As Printing.PrintPageEventArgs) Handles PrintDTE.PrintPage
        Try
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None
            Dim font = "Arial"
            Dim dtParamBasicos = GetDataTableFromTable("ParamBasicos")
            Dim dtSucursales = GetDataTableFromTable("Sucursales")

            Dim Salto As Integer = 0
            Dim SaltoLetraChica As Integer = 15
            ' La fuente a usar
            Dim prFont As New Font(font, 15, FontStyle.Regular)
            ' la posición superior
            Dim MuestraTotales As Boolean = False
            'imprimimos la fecha y hora
            prFont = New Font(font, 9, FontStyle.Bold)
            Salto = Salto + 70
            Dim rect1 As New Rectangle(3, 0, 280, Salto)

            Using borderPen As New Pen(Color.Black, 1.5F)
                e.Graphics.DrawRectangle(borderPen, rect1)
            End Using
            Dim stringFormat As New StringFormat With {
                .Alignment = StringAlignment.Center,
                .LineAlignment = StringAlignment.Center
            }

            Dim stringFormatCenter As New StringFormat With {
                .Alignment = StringAlignment.Center,
                .LineAlignment = StringAlignment.Center
            }

            Dim stringFormatLeft As New StringFormat With {
                .Alignment = StringAlignment.Near,
                .LineAlignment = StringAlignment.Near
            }
            Dim TextoDocumento As String = "R.U.T " & FormatNumber(dtParamBasicos.Rows(0).Item("Rut"), 0) & "-" & dtParamBasicos.Rows(0).Item("Dv") & vbCrLf
            Select TIPODOCUMENTO
                Case 33
                    TextoDocumento = TextoDocumento & "FACTURA ELECTRONICA"
                Case 34
                    TextoDocumento = TextoDocumento & "FACTURA ELECTRONICA EXENTA"
                Case 52
                    TextoDocumento = TextoDocumento & "GUIA DE DESPACHO ELECTRONICA"
            End Select
            TextoDocumento = TextoDocumento & vbCrLf
            TextoDocumento = TextoDocumento & FormatNumber(Math.Round(NUMERODTE, 0), 0) & vbCrLf
            e.Graphics.DrawString(TextoDocumento, prFont, Brushes.Black, rect1, stringFormat)
            'SII
            Salto = Salto + 5
            e.Graphics.DrawString(dtParamBasicos.Rows(0).Item("OficinaSII"), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 15), stringFormat)
            'Razon Social
            Dim SaltoLineaEmi As Integer
            SaltoLineaEmi = 1
            Salto = Salto + 15
            prFont = New Font(font, 7.5F, FontStyle.Bold)
            e.Graphics.DrawString(dtParamBasicos.Rows(0).Item("RazonSocial"), prFont, Brushes.Black, 0, Salto)
            'Direccion y Giro
            prFont = New Font(font, 7, FontStyle.Bold)

            Dim DireccionEmi As String = Convert.ToString(dtParamBasicos.Rows(0).Item("Direccion")).Trim()

            Salto = Salto + SaltoLetraChica

            Dim dirRect As New RectangleF(60, Salto, 220, 80)
            e.Graphics.DrawString(("Casa Matriz: ").PadRight(12), prFont, Brushes.Black, New RectangleF(0, Salto, 62, 15))
            e.Graphics.DrawString(DireccionEmi, prFont, Brushes.Black, dirRect)
            Dim hDir As Integer = CInt(Math.Ceiling(e.Graphics.MeasureString(DireccionEmi, prFont, 220).Height))
            Salto = Salto + Math.Max(SaltoLetraChica, hDir + 2)

            Dim GiroEmi As String = Convert.ToString(dtParamBasicos.Rows(0).Item("Giro")).Trim()

            Dim giroRect As New RectangleF(28, Salto, 252, 80)
            e.Graphics.DrawString(("Giro: "), prFont, Brushes.Black, New RectangleF(0, Salto, 30, 15))
            e.Graphics.DrawString(GiroEmi, prFont, Brushes.Black, giroRect)
            Dim hGiro As Integer = CInt(Math.Ceiling(e.Graphics.MeasureString(GiroEmi, prFont, 252).Height))
            Salto = Salto + Math.Max(SaltoLetraChica, hGiro + 2)
            SaltoLineaEmi = 1

            prFont = New Font(font, 7, FontStyle.Bold)

            'Dim dtCiudad = GetDataTableFromTable("Provincias", $"WHERE idProvincia = '{dtParamBasicos.Rows(0).Item("Ciudad")}'")
            Dim dtCiudad = dtParamBasicos.Rows(0).Item("Ciudad")

            Dim tablaVacia As Boolean = dtSucursales Is Nothing OrElse
                                 dtSucursales.Columns.Count = 0 OrElse
                                 dtSucursales.Rows.Count = 0 OrElse
                                 dtSucursales.Rows.Cast(Of DataRow).All(Function(row) String.IsNullOrWhiteSpace(row("CodSucursal").ToString()) AndAlso
                                                                                 String.IsNullOrWhiteSpace(row("Estacion").ToString()))

            If Not tablaVacia Then
                Dim nombreSucursal As String = Convert.ToString(dtSucursales.Rows(0).Item("NombreEstacion")).Trim()
                e.Graphics.DrawString("Sucursal: ", prFont, Brushes.Black, New RectangleF(0, Salto, 50, 15))
                e.Graphics.DrawString(nombreSucursal, prFont, Brushes.Black, New RectangleF(48, Salto, 232, 60))
                Dim hSuc As Integer = CInt(Math.Ceiling(e.Graphics.MeasureString(nombreSucursal, prFont, 232).Height))
                Salto = Salto + Math.Max(SaltoLetraChica, hSuc + 2)
            End If

            e.Graphics.DrawString(("Ciudad: "), prFont, Brushes.Black, New RectangleF(0, Salto, 45, 15))
            'e.Graphics.DrawString(dtCiudad.Rows(0).Item("Nombre"), prFont, Brushes.Black, New Rectangle(40, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(Convert.ToString(dtCiudad).Trim(), prFont, Brushes.Black, New RectangleF(40, Salto, 240, 15))
            Dim DtEncFactura As new DataTable

            If TIPODOCUMENTO = 33 Or TIPODOCUMENTO = 34 Then
                DtEncFactura = GetDataTableFromTable("EncFactura", $"WHERE NroFact = {NUMERODTE} and Tpdoc = {TIPODOCUMENTO}")
            ElseIf TIPODOCUMENTO = 52 Then
                DtEncFactura = GetDataTableFromTable("EncDespacho", $"WHERE NroFact = {NUMERODTE} and Tpdoc = {TIPODOCUMENTO}")
            End If

            If DtEncFactura.Rows(0).Item("RutCli") <> 0 Then
                'DATOS CLIENTE
                Dim dtCliente = GetCliente(DtEncFactura.Rows(0).Item("RutCli"))

                For x = 0 To dtCliente.Rows.Count - 1
                    Salto = Salto + (SaltoLetraChica * SaltoLineaEmi)
                    Dim blackPen2 As Pen = New Pen(Color.Black, 1.5F)
                    Dim point12 As PointF = New PointF(0, Salto + 2)
                    Dim point22 As PointF = New PointF(280, Salto + 2)
                    e.Graphics.DrawLine(blackPen2, point12, point22)
                    Salto = Salto + (SaltoLetraChica * SaltoLineaEmi)

                    e.Graphics.DrawString(("Rut: "), prFont, Brushes.Black, New Rectangle(0, Salto, 70, 10 * SaltoLineaEmi))
                    e.Graphics.DrawString(FormatNumber(Trim(dtCliente.Rows(x).Item("rut")), 0) & "-" & dtCliente.Rows(x).Item("dv"), prFont, Brushes.Black, New Rectangle(70, Salto, 220, 10 * SaltoLineaEmi))

                    Salto = Salto + (SaltoLetraChica * SaltoLineaEmi)

                    e.Graphics.DrawString(("Razón Social: "), prFont, Brushes.Black, New Rectangle(0, Salto, 70, 10 * SaltoLineaEmi))
                    e.Graphics.DrawString(dtCliente.Rows(x).Item("nombre"), prFont, Brushes.Black, New Rectangle(70, Salto, 220, 10 * SaltoLineaEmi))

                    Salto = Salto + (SaltoLetraChica * SaltoLineaEmi)

                    e.Graphics.DrawString(("Direccion: "), prFont, Brushes.Black, New Rectangle(0, Salto, 70, 10 * SaltoLineaEmi))
                    e.Graphics.DrawString(dtCliente.Rows(x).Item("direccion") & ", " &dtCliente.Rows(x).Item("Comuna") & ", " &dtCliente.Rows(x).Item("Ciudad"), prFont, Brushes.Black, New Rectangle(70, Salto, 220, 10 * SaltoLineaEmi))
                    
                    Salto = Salto + (SaltoLetraChica * SaltoLineaEmi)

                    e.Graphics.DrawString(("Giro: "), prFont, Brushes.Black, New Rectangle(0, Salto, 70, 10 * SaltoLineaEmi))
                    e.Graphics.DrawString(dtCliente.Rows(x).Item("giro"), prFont, Brushes.Black, New Rectangle(70, Salto, 220, 10 * SaltoLineaEmi))
                Next
                'FIN DATOS CLIENTE
            End If

            Salto = Salto + (SaltoLetraChica * SaltoLineaEmi + 2)

            Dim blackPen As Pen = New Pen(Color.Black, 1.5F)
            Dim point1 As PointF = New PointF(0, Salto + 2)
            Dim point2 As PointF = New PointF(280, Salto + 2)
            e.Graphics.DrawLine(blackPen, point1, point2)

            
            prFont = New Font(font, 7, FontStyle.Bold)

            Salto = Salto + (15)
            e.Graphics.DrawString(("Fecha emision: "), prFont, Brushes.Black, New Rectangle(0, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(Format(DtEncFactura.Rows(0).Item("FechaEmi"), "dd-MM-yyyy HH:mm:ss"), prFont, Brushes.Black, New Rectangle(75, Salto, 270, 10 * SaltoLineaEmi))

            Salto = Salto + (15)
            e.Graphics.DrawString(("Caja: "), prFont, Brushes.Black, New Rectangle(0, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(Format(CType(Gl_Caja, Integer), "00"), prFont, Brushes.Black, New Rectangle(30, Salto, 270, 10 * SaltoLineaEmi))
            Dim Cpago As Integer = DtEncFactura.Rows(0).Item("CPago")

            Dim dtFormaPago = GetDataTableFromTable("FormaPago", $"WHERE Codigo = " & DtEncFactura.Rows(0).Item("FPago"))
            Dim dtCondPago = GetDataTableFromTable("CondPagos", $"WHERE Codigo = " & Cpago)

            Salto = Salto + (15)
            e.Graphics.DrawString(("Cond. Pago: "), prFont, Brushes.Black, New Rectangle(0, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(dtCondPago.Rows(0).Item("Descripcion"), prFont, Brushes.Black, New Rectangle(60, Salto, 270, 10 * SaltoLineaEmi))

            Salto = Salto + (15)

            e.Graphics.DrawString(("Forma Pago: "), prFont, Brushes.Black, New Rectangle(0, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(dtFormaPago.Rows(0).Item("Descripcion"), prFont, Brushes.Black, New Rectangle(60, Salto, 270, 10 * SaltoLineaEmi))

            Salto = Salto + (15)

            point1 = New PointF(0, Salto)
            point2 = New PointF(280, Salto)
            e.Graphics.DrawLine(blackPen, point1, point2)

            'Agregar datos de Pago con Tarjeta
            If GL_PagosTarjeta.Equals(1) And (dtFormaPago.Rows(0).Item("Descripcion").Equals("TRANSBANK") Or dtFormaPago.Rows(0).Item("Descripcion").Equals("BCIPAGOS") Or dtFormaPago.Rows(0).Item("Descripcion").Equals("MERCADOPAGO")) Then
                Select Gl_TipoPagoTarjeta
                    Case "1" 'Transbank
                        'Obtener datos del Pago
                        'Dim DatosT As New RespuestaTransbank
                        'DatosT = DB.Instancia.TransbankDetalle(LblEpsonTPDoc.Text, LblEpsonNroDoc.Text)
                        'Salto = Salto + (SaltoLetraChica * 2) + 3
                        'point1 = New PointF(0, Salto)
                        'point2 = New PointF(280, Salto)
                        'e.Graphics.DrawLine(blackPen, point1, point2)

                        'Salto = Salto + SaltoLetraChica
                        'e.Graphics.DrawString(("DETALLE TRANSBANK"), prFont, Brushes.Black, 0, Salto)
                        'Salto = Salto + SaltoLetraChica

                        'e.Graphics.DrawString(("NRO TARJETA"), prFont, Brushes.Black, 0, Salto)
                        'e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        'e.Graphics.DrawString("************" & DatosT.Last4Digits, prFont, Brushes.Black, 95, Salto)
                        'Salto = Salto + SaltoLetraChica

                        'e.Graphics.DrawString(("TERMINAL"), prFont, Brushes.Black, 0, Salto)
                        'e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        'e.Graphics.DrawString(DatosT.TerminalId, prFont, Brushes.Black, 95, Salto)

                        'Salto = Salto + SaltoLetraChica

                        'e.Graphics.DrawString(("NUM_OPER"), prFont, Brushes.Black, 0, Salto)
                        'e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        'e.Graphics.DrawString(DatosT.OperationNumber, prFont, Brushes.Black, 95, Salto)

                        'Salto = Salto + SaltoLetraChica

                        'e.Graphics.DrawString(("COD_AUTO"), prFont, Brushes.Black, 0, Salto)
                        'e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        'e.Graphics.DrawString(DatosT.AuthorizationCode, prFont, Brushes.Black, 95, Salto)

                        'Salto = Salto + SaltoLetraChica
                        'Dim TipoTarjeta As String = ""
                        'Select DatosT.CardType
                        '    Case "DB"
                        '        TipoTarjeta = "TARJETA DEBITO"
                        '    Case "VI"
                        '        TipoTarjeta = "TARJETA VISA"
                        '    Case "CR"
                        '        TipoTarjeta = "TARJETA CREDITO"
                        'End Select
                        'e.Graphics.DrawString(("TIPO_TARJETA"), prFont, Brushes.Black, 0, Salto)
                        'e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        'e.Graphics.DrawString(DatosT.CardType & " - " & TipoTarjeta, prFont, Brushes.Black, 95, Salto)

                        'Salto = Salto + (SaltoLetraChica * 2) + 3
                        'point1 = New PointF(0, Salto)
                        'point2 = New PointF(280, Salto)
                        'e.Graphics.DrawLine(blackPen, point1, point2)
                    Case "2" 'BCIPagos
                        Dim DatosT As New RespuestaPagosTarjeta
                        DatosT = BCIPagosDetalle(NUMERODTE, TIPODOCUMENTO)
                        
                        Salto = Salto + SaltoLetraChica
                        e.Graphics.DrawString(("DETALLE BCI PAGOS"), prFont, Brushes.Black, 0, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("NRO TARJETA"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.Last4Digits, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica


                        e.Graphics.DrawString(("TERMINAL"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.TerminalId, prFont, Brushes.Black, 95, Salto)

                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("NUM_OPER"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.OperationNumber, prFont, Brushes.Black, 95, Salto)

                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("COD_AUTO"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.AuthorizationCode, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("TIPO_TARJETA"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.CardBrand, prFont, Brushes.Black, 95, Salto)

                        Salto = Salto + SaltoLetraChica
                        point1 = New PointF(0, Salto)
                        point2 = New PointF(280, Salto)
                        e.Graphics.DrawLine(blackPen, point1, point2)
                    Case "3" 'MercadoPago
                        Dim DatosT As New RespuestaPagosTarjeta
                        DatosT = MercadoPagoDetalle(NUMERODTE, TIPODOCUMENTO)

                        Salto = Salto + SaltoLetraChica
                        e.Graphics.DrawString(("DETALLE MERCADO PAGO"), prFont, Brushes.Black, 0, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("NRO TARJETA"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString("****" & DatosT.Last4Digits, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("TERMINAL"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.TerminalId, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica

                        Dim numOperMP As String = If(Not String.IsNullOrWhiteSpace(DatosT.OperationNumber), DatosT.OperationNumber, DatosT.Ticket)
                        e.Graphics.DrawString(("NUM_OPER"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(numOperMP, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("COD_AUTO"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.AuthorizationCode, prFont, Brushes.Black, 95, Salto)
                        Salto = Salto + SaltoLetraChica

                        e.Graphics.DrawString(("TIPO_TARJETA"), prFont, Brushes.Black, 0, Salto)
                        e.Graphics.DrawString(": ", prFont, Brushes.Black, 90, Salto)
                        e.Graphics.DrawString(DatosT.CardBrand & " " & DatosT.CardType, prFont, Brushes.Black, 95, Salto)

                        Salto = Salto + SaltoLetraChica
                        point1 = New PointF(0, Salto)
                        point2 = New PointF(280, Salto)
                        e.Graphics.DrawLine(blackPen, point1, point2)

                    Case Else

                End Select
            End If


            Salto = Salto + (15)

            e.Graphics.DrawString(("CANT"), prFont, Brushes.Black, New Rectangle(0, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(("PRODUCTO"), prFont, Brushes.Black, New Rectangle(50, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(("P.UNIT"), prFont, Brushes.Black, New Rectangle(170, Salto, 270, 10 * SaltoLineaEmi))
            e.Graphics.DrawString(("TOTAL"), prFont, Brushes.Black, New Rectangle(230, Salto, 270, 10 * SaltoLineaEmi))

            Salto = Salto + (15)

            point1 = New PointF(0, Salto)
            point2 = New PointF(280, Salto)
            e.Graphics.DrawLine(blackPen, point1, point2)

            Dim total = 0
            Dim totalPorProducto = 0

            stringFormat.Alignment = StringAlignment.Far
            stringFormat.LineAlignment = StringAlignment.Far
            'Detalle
            Dim DtDetFactura As new DataTable
            If TIPODOCUMENTO = 33 Or TIPODOCUMENTO = 34 Then
                DtDetFactura = GetDataTableFromTable("DetFactura", $"WHERE NroFact = {NUMERODTE} and Tpdoc = {TIPODOCUMENTO}")
            ElseIf TIPODOCUMENTO = 52 Then
                DtDetFactura = GetDataTableFromTable("DetDespacho", $"WHERE NroFact = {NUMERODTE} and Tpdoc = {TIPODOCUMENTO}")
            End If
            Dim total_iva = 0
            Dim total_neto = 0
            Dim total_exento= 0
            For Each dtRow as DataRow in DtDetFactura.Rows
                'Aquí se podría agregar lógica para imprimir detalles adicionales si es necesario
                Salto = Salto + (15)
                Dim nombre_item As String
                If dtRow("espromo") Then
                    'quitar cod promo "999000"
                    Dim Cod As String
                    Cod = dtRow("CodArticulo").ToString.Replace("999000","")
                    Dim articulo = GetDataTableFromTable("promociones", $"WHERE id = " & Cod)
                    nombre_item = articulo.Rows(0).Item("nombre").ToString()
                else
                    Dim articulo = GetDataTableFromTable("Articulos", $"WHERE CodArti = " & dtRow("CodArticulo").ToString)
                    nombre_item = articulo.Rows(0).Item("Descripcion").ToString()
                End if
                If nombre_item.Length > 18 Then
                    nombre_item = nombre_item.Remove(18) & "."
                End If
                total_iva = total_iva + dtRow("MontoIva")
                total_neto = total_neto + dtRow("MontoNeto")
                total_exento = total_exento + dtRow("MontoExento")
                e.Graphics.DrawString(dtRow("Cantidad").ToString(), prFont, Brushes.Black, New Rectangle(5, Salto, 270, 10 * SaltoLineaEmi))
                e.Graphics.DrawString(nombre_item, prFont, Brushes.Black, New Rectangle(50, Salto, 270, 10 * SaltoLineaEmi))
                e.Graphics.DrawString(("$" & FormatNumber(Math.Round(dtRow("Unitario"), 0), 0)), prFont, Brushes.Black, New Rectangle(0, Salto, 210, 11), stringFormat)
                e.Graphics.DrawString(("$" & FormatNumber(Math.Round(dtRow("TotBruto"), 0), 0)), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormat)
                total += dtRow("TotBruto")
            Next

            Salto = Salto + (15)

            point1 = New PointF(0, Salto)
            point2 = New PointF(280, Salto)
            e.Graphics.DrawLine(blackPen, point1, point2)

            Salto = Salto + (15)

            e.Graphics.DrawString(("NETO"), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormatLeft)
            e.Graphics.DrawString(("$" & FormatNumber(Math.Round(total_neto, 0), 0)), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormat)
            Salto = Salto + (15)
            e.Graphics.DrawString(("EXENTO"), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormatLeft)
            e.Graphics.DrawString(("$" & FormatNumber(Math.Round(total_exento, 0), 0)), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormat)
            Salto = Salto + (15)
            e.Graphics.DrawString(("IVA"), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormatLeft)
            e.Graphics.DrawString(("$" & FormatNumber(Math.Round(total_iva, 0), 0)), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormat)
            Salto = Salto + (15)
            e.Graphics.DrawString(("TOTAL"), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormatLeft)
            e.Graphics.DrawString(("$" & FormatNumber(Math.Round(total, 0), 0)), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormat)

            Salto = Salto + (15)

            point1 = New PointF(0, Salto)
            point2 = New PointF(280, Salto)
            e.Graphics.DrawLine(blackPen, point1, point2)

            Salto = Salto + (15)

            'atendedor
            Dim Vendedor As String = BuscaBasicos("Nombre", "Vendedor", " WHERE Vendedor =" & DtEncFactura.Rows(0).Item("Vendedor"))
            e.Graphics.DrawString(("Atendedor: " & Vendedor), prFont, Brushes.Black, New Rectangle(0, Salto, 280, 11), stringFormatCenter)

            Salto = Salto + (15)

            point1 = New PointF(0, Salto)
            point2 = New PointF(280, Salto)
            e.Graphics.DrawLine(blackPen, point1, point2)

            Salto = Salto + (15)

            If CEDIBLE = 1 Then
                Dim Solicitante As String = BuscaBasicos("Solicitante", "Solicitante", " WHERE nrofact =" & NUMERODTE & " AND TipoDoc =" & TIPODOCUMENTO)
                Dim RutSol As String = BuscaBasicos("rut", "Solicitante", " WHERE nrofact =" & NUMERODTE & " AND TipoDoc =" & TIPODOCUMENTO)
                Dim DvSol As String = BuscaBasicos("div", "Solicitante", " WHERE nrofact =" & NUMERODTE & " AND TipoDoc =" & TIPODOCUMENTO)
                e.Graphics.DrawString("Nombre", prFont, Brushes.Black, 0, Salto)
                e.Graphics.DrawString(": ", prFont, Brushes.Black, 12, Salto)
                e.Graphics.DrawString(Solicitante, prFont, Brushes.Black, 55, Salto)
                Salto = Salto + (15)
                point1 = New PointF(55, Salto)
                point2 = New PointF(280, Salto)
                e.Graphics.DrawLine(blackPen, point1, point2)
                Salto = Salto + (15)
                e.Graphics.DrawString("Rut", prFont, Brushes.Black, 0, Salto)
                e.Graphics.DrawString(": ", prFont, Brushes.Black, 12, Salto)
                e.Graphics.DrawString(RutSol & "-" & Helpers.GetDigitoRut(RutSol), prFont, Brushes.Black, 55, Salto)
                Salto = Salto + (15)
                point1 = New PointF(55, Salto)
                point2 = New PointF(280, Salto)
                e.Graphics.DrawLine(blackPen, point1, point2)
                Salto = Salto + (15)
                e.Graphics.DrawString("Recinto", prFont, Brushes.Black, 0, Salto)
                e.Graphics.DrawString(": ", prFont, Brushes.Black, 12, Salto)
                Salto = Salto + (15)
                point1 = New PointF(55, Salto)
                point2 = New PointF(280, Salto)
                e.Graphics.DrawLine(blackPen, point1, point2)
                Salto = Salto + (15)
                e.Graphics.DrawString("Fecha", prFont, Brushes.Black, 0, Salto)
                e.Graphics.DrawString(": ", prFont, Brushes.Black, 12, Salto)
                e.Graphics.DrawString("", prFont, Brushes.Black, 55, Salto)
                Salto = Salto + (15)
                point1 = New PointF(55, Salto)
                point2 = New PointF(280, Salto)
                e.Graphics.DrawLine(blackPen, point1, point2)
                Salto = Salto + (15)
                e.Graphics.DrawString("Firma ", prFont, Brushes.Black, 0, Salto)
                e.Graphics.DrawString(": ", prFont, Brushes.Black, 12, Salto)
                Salto = Salto + (15)
                point1 = New PointF(55, Salto)
                point2 = New PointF(280, Salto)
                e.Graphics.DrawLine(blackPen, point1, point2)

                Salto = Salto + (15)
                point1 = New PointF(0, Salto)
                point2 = New PointF(280, Salto)
                e.Graphics.DrawLine(blackPen, point1, point2)
                stringFormat.Alignment = StringAlignment.Far
                stringFormat.LineAlignment = StringAlignment.Far
                Salto = Salto + (15)
                e.Graphics.DrawString("CEDIBLE CON SU FACTURA", prFont, Brushes.Black, New Rectangle(0, Salto, 280, 15), stringFormat)
                Salto = Salto + (15)
                Dim TextoAcuse As String = "'El acuse de recibo que se declara en este acto, de acuerdo a lo  dispuesto en la letra b) del Art. 4, y la letra c) del Art. 5 de la Ley 19.983, acreditaque la entrega de mercaderias o " & Chr(10) & "servicio(s) prestado(s) ha(n) sido recibido(s).'"
                stringFormat.Alignment = StringAlignment.Near
                stringFormat.LineAlignment = StringAlignment.Near
                e.Graphics.DrawString(TextoAcuse, prFont, Brushes.Black, New Rectangle(0, Salto, 280, 45), stringFormat)
                Salto = Salto + (45)
                point1 = New PointF(0, Salto)
                point2 = New PointF(280, Salto)
                e.Graphics.DrawLine(blackPen, point1, point2)
            End if
            Dim Message As String = If(IsDBNull(DtEncFactura.Rows(0).Item("ted")), "", DtEncFactura.Rows(0).Item("ted").ToString())
            Salto = Salto + SaltoLetraChica
            Dim altoTimbre As Integer = DibujarTimbrePDF417(e.Graphics, Message, Salto)
            Salto = Salto + altoTimbre + 10

            prFont = New Font(font, 7, FontStyle.Bold)

            Dim txt_resolucion = "Timbre Electronico SII" & vbCrLf & "Res "

            Dim FechaResolucion As String = ""
            'revisar si la fecha es nula o vacia
            If dtParamBasicos.Rows(0).Item("FechaResolucion") Is DBNull.Value Then
                FechaResolucion = Date.Now()
                'Extraer año de la fecha
                FechaResolucion = Year(FechaResolucion)
            Else
                FechaResolucion = dtParamBasicos.Rows(0).Item("FechaResolucion")
                'Extraer año de la fecha
                FechaResolucion = Year(FechaResolucion)
            End If

            txt_resolucion = txt_resolucion & dtParamBasicos.Rows(0).Item("Resolucion") & " de " & FechaResolucion       
            txt_resolucion = txt_resolucion & " verifique documento www.sii.cl"

            stringFormat.Alignment = StringAlignment.Center
            stringFormat.LineAlignment = StringAlignment.Center

            e.Graphics.DrawString(txt_resolucion, prFont, Brushes.Black, New Rectangle(0, Salto, 280, 30), stringFormat)

            e.HasMorePages = False
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "PrintDTE_PrintPage")
        End Try
    End Sub

    Private Function EstaFuenteInstalada(nombreFuente As String) As Boolean
        Try
            Using col As New System.Drawing.Text.InstalledFontCollection()
                For Each fam As FontFamily In col.Families
                    If String.Equals(fam.Name, nombreFuente, StringComparison.OrdinalIgnoreCase) Then
                        Return True
                    End If
                Next
            End Using
        Catch
        End Try
        Return False
    End Function

    Private Function DibujarTimbrePDF417(g As Graphics, ted As String, y As Integer, Optional anchoTicket As Integer = 280, Optional maxAncho As Integer = 270) As Integer
        If String.IsNullOrWhiteSpace(ted) Then
            Return 0
        End If

        ' 1) Usar MW6PDF417 por defecto si la fuente está instalada en Windows
        If EstaFuenteInstalada("MW6 PDF417R3") Then
            Try
                Dim PDF417FontObj As New MW6PDF417.Font()
                Dim Mode As Integer = 0
                Dim ECLevel As Integer = 5
                Dim Rows As Integer = 3
                Dim Columns As Integer = 12
                Dim TruncateSymbol As Boolean = False
                Dim HandleTilde As Boolean = False
                PDF417FontObj.Encode(ted, Mode, ECLevel, Rows, Columns, TruncateSymbol, HandleTilde)

                Dim RowCount As Integer = PDF417FontObj.GetRows()
                Dim altoMw6 As Single = 0
                Using sb As New SolidBrush(Color.Black), fn As New Font("MW6 PDF417R3", 5, GraphicsUnit.Pixel)
                    Dim lineH As Single = fn.GetHeight()
                    For I As Integer = 0 To (RowCount - 1)
                        g.DrawString(PDF417FontObj.GetRowStringAt(I), fn, sb, 10, y + I * lineH)
                    Next
                    altoMw6 = RowCount * lineH
                End Using
                Return CInt(Math.Ceiling(altoMw6))
            Catch ex As Exception
                RegistrarLog("Fallback a ZXing en timbre PDF417: " & ex.Message, "Caja", "DibujarTimbrePDF417")
            End Try
        End If

        ' 2) Fallback automático con ZXing.Net (no requiere fuente instalada)
        Dim generarBitmap = Function(usarDimensiones As Boolean) As Bitmap
                                Dim options As New ZXing.PDF417.PDF417EncodingOptions With {
                                    .ErrorCorrection = ZXing.PDF417.Internal.PDF417ErrorCorrectionLevel.L5,
                                    .CharacterSet = "ISO-8859-1",
                                    .DisableECI = True,
                                    .Margin = 0,
                                    .NoPadding = True,
                                    .PureBarcode = True,
                                    .Width = 546,
                                    .Height = 220
                                }
                                If usarDimensiones Then
                                    options.Dimensions = New ZXing.PDF417.Internal.Dimensions(9, 12, 3, 90)
                                End If
                                Dim writer As New ZXing.BarcodeWriter With {
                                    .Format = ZXing.BarcodeFormat.PDF_417,
                                    .Options = options
                                }
                                Return writer.Write(ted)
                            End Function

        Dim bmp As Bitmap = Nothing
        Try
            Try
                bmp = generarBitmap(True)
            Catch ex As ZXing.WriterException
                bmp = generarBitmap(False)
            End Try

            If bmp Is Nothing OrElse bmp.Width <= 0 OrElse bmp.Height <= 0 Then
                Return 0
            End If

            Dim dpiX As Single = If(g.DpiX > 0, g.DpiX, 203.0F)
            Dim dpiY As Single = If(g.DpiY > 0, g.DpiY, 203.0F)
            Dim maxDotsX As Integer = CInt(Math.Floor((maxAncho / 100.0F) * dpiX))
            Dim dotsPorModuloX As Integer = Math.Max(1, maxDotsX \ bmp.Width)
            Dim anchoDibujo As Single = (bmp.Width * dotsPorModuloX * 100.0F) / dpiX
            Dim altoDibujo As Single

            If anchoDibujo > maxAncho Then
                anchoDibujo = maxAncho
                altoDibujo = CSng(Math.Max(75.0, Math.Round((bmp.Height * 0.65) * (anchoDibujo / CDbl(bmp.Width)))))
            Else
                Dim numFilas As Integer = Math.Max(1, bmp.Height \ 4)
                Dim dotsPorFilaY As Integer = Math.Max(2, CInt(Math.Round(dotsPorModuloX * 2.5 * (dpiY / dpiX))))
                altoDibujo = (numFilas * dotsPorFilaY * 100.0F) / dpiY
            End If

            Dim xCentrado As Single = Math.Max(0.0F, (anchoTicket - anchoDibujo) / 2.0F)
            Dim gState = g.Save()
            Try
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None
                g.DrawImage(bmp, New RectangleF(xCentrado, y, anchoDibujo, altoDibujo))
            Finally
                g.Restore(gState)
            End Try

            Return CInt(Math.Ceiling(altoDibujo))
        Finally
            If bmp IsNot Nothing Then
                bmp.Dispose()
            End If
        End Try
    End Function
    Private Sub TxtBusqueda_Leave(sender As Object, e As EventArgs) Handles TxtBusqueda.Leave
        TxtBusqueda.Focus()
    End Sub

    Private Sub BtnVendedor_Click(sender As Object, e As EventArgs) Handles BtnVendedor.Click
        Try
            Dim f As New Vendedores(LblVendedor.Text) With {
                .MaximizeBox = False,
                .FormBorderStyle = Windows.Forms.FormBorderStyle.None,
                .StartPosition = FormStartPosition.CenterParent
            }
            If (f.ShowDialog(Me) = DialogResult.OK) Then
                LblVendedor.Text = f.LblCodVendedor.Text
                BtnVendedor.Text = f.LblVendedor.Text
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "BtnVendedor_Click")
        End Try
    End Sub
    Private Function GrabarSolicitante(ByRef NroFact As Long, ByRef Tpdoc As String,ByRef rut As Long, ByRef dv As String, ByRef nombre As String, ByRef RutP As String) As Boolean
        Try
            If rut = 0 and dv = "" Then
                Return False
            End If
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql As String
                sql = "INSERT INTO Solicitante (nroFact,Solicitante,rut,div,Envase,tipodoc,rutP) VALUES (?, ?, ?,?, ?, ?,?)"
                mycon.Open()
                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.Add("@NroFact", OdbcType.BigInt).Value = NroFact
                    cmd.Parameters.Add("@Solicitante", OdbcType.VarChar).Value = nombre
                    cmd.Parameters.Add("@Rut", OdbcType.BigInt).Value = rut
                    cmd.Parameters.Add("@Dv", OdbcType.Char).Value = Helpers.GetDigitoRut(rut)
                    cmd.Parameters.Add("@Envase", OdbcType.Char).Value = ""
                    cmd.Parameters.Add("@tipodoc", OdbcType.Char).Value = Tpdoc
                    cmd.Parameters.Add("@RutP", OdbcType.VarChar).Value = RutP
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "GrabarSolicitante")
            Return False
        End Try
    End Function
    Private isDragging As Boolean = False
    Private startPoint As Point

    Private Sub Panel1_MouseDown(sender As Object, e As MouseEventArgs) Handles PanelMasVendidos.MouseDown
        isDragging = True
        startPoint = e.Location
    End Sub

    Private Sub Panel1_MouseMove(sender As Object, e As MouseEventArgs) Handles PanelMasVendidos.MouseMove
        If isDragging Then
            Dim dx As Integer = startPoint.X - e.X
            Dim dy As Integer = startPoint.Y - e.Y
            PanelMasVendidos.AutoScrollPosition = New Point(PanelMasVendidos.AutoScrollPosition.X + dx,
                                                  PanelMasVendidos.AutoScrollPosition.Y + dy)
            startPoint = e.Location
        End If
    End Sub

    Private Sub Panel1_MouseUp(sender As Object, e As MouseEventArgs) Handles PanelMasVendidos.MouseUp
        isDragging = False
    End Sub

End Class