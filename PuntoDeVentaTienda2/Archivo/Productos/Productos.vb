Imports System.Data.Odbc
Imports System.Data.SqlTypes
Imports System.Reflection
Imports DocumentoDTE.SiiDte

Public Class Productos

    Private totalDescuento As Double = "0.000"
    Private totalImpuestos As Double = "0.000"
    Private costoBase As Double = "0.000"
    Private TasaIva = GetTasaByCod("IVA")

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub

    Private Sub Productos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        Form_Estados(false)
        LoadComboBoxDepartamentos()
        LoadComboBoxUniMed()
        LoadComboBoxImpuestos1()
        LoadComboBoxImpuestos2()
        LoadComboBoxImpuestos3()
        LblIvaPtje.Text = GetTasaByCod("IVA")
        FillDataGrid()
        'GetFirstProduct()
        FillLabelImpuesto()
        Calculate()
        'SwitchFieldsEnable("inicial")
        'SwitchFieldsCBEnable("inicial")
        TabControl1.SelectedIndex = 0
        FillCmbTipoEnvase()
    End Sub

    Private Sub DgvProductos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvProductos.CellClick
        If e.RowIndex <> -1 Then
            Dim Row = DgvProductos.CurrentRow()
            Dim a = Row.Cells(0).Value() 'valor de la primera columna de la fila seleccionada, en este caso es el código del producto
            FillFieldsByCod(a)
            FillDatagridCodigosBarra(a)
            Form_Estados(False)
            TabControl1.SelectedTab = TabControl1.TabPages(1)
        End If
    End Sub

    Private Sub BtnIrListado_Click(sender As Object, e As EventArgs) Handles BtnIrListado.Click
        'ListadoProductos.ShowDialog()
    End Sub

    Private Sub GetFirstProduct()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = "SELECT TOP 1 CodArti FROM Articulos ORDER BY CodArti"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    While reader.Read()
                        FillFieldsByCod(reader("CodArti")) 'obtiene la información del artículo
                    End While
                Else
                    MsgBox("No se encontró ningún producto registrado para mostrar.")
                End If
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxDepartamentos()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT CodDepto, Descripcion FROM Departamentos ORDER BY Descripcion"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbDepartamentos.ValueMember = "CodDepto"
                CmbDepartamentos.DisplayMember = "Descripcion"
                CmbDepartamentos.DataSource = dt
                CmbDepartamentos.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub
    Private Sub LoadComboBoxUniMed()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT TipoMedida FROM UnidadMedida ORDER BY id desc"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbUniMed.ValueMember = "TipoMedida"
                CmbUniMed.DisplayMember = "TipoMedida"
                CmbUniMed.DataSource = dt
                CmbUniMed.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub
    Private Sub FillCmbTipoEnvase()
        Using mycon As New OdbcConnection(myStringConnection)
            mycon.Open()
            Dim sql = "SELECT TipoEnvase, count(*) FROM Articulos a GROUP BY TipoEnvase ORDER BY 2 DESC, TipoEnvase ASC"
            Dim dt As New DataTable
            Dim adapter As New OdbcDataAdapter(sql, mycon)
            adapter.Fill(dt)
            TxtTipoEnvase.ValueMember = "TipoEnvase"
            TxtTipoEnvase.DisplayMember = "TipoEnvase"
            TxtTipoEnvase.DataSource = dt
        End Using
    End Sub

    Private Sub LoadComboBoxImpuestos1()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Codigo FROM Impuesto WHERE Codigo='IVA' ORDER BY Codigo"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbImpto1.ValueMember = "Codigo"
                CmbImpto1.DisplayMember = "Codigo"
                CmbImpto1.DataSource = dt
                CmbImpto1.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxImpuestos2()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Codigo FROM Impuesto ORDER BY Codigo"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbImpto2.ValueMember = "Codigo"
                CmbImpto2.DisplayMember = "Codigo"
                CmbImpto2.DataSource = dt
                CmbImpto2.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub LoadComboBoxImpuestos3()
        Using Mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Codigo FROM Impuesto ORDER BY Codigo"
                Mycon.Open()
                Dim dt As New DataTable()
                Dim adapter As New OdbcDataAdapter(Sql, Mycon)
                adapter.Fill(dt)
                CmbImpto3.ValueMember = "Codigo"
                CmbImpto3.DisplayMember = "Codigo"
                CmbImpto3.DataSource = dt
                CmbImpto3.SelectedIndex = -1
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Public Sub FillFieldsByCod(CodProducto As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Articulos LEFT JOIN Departamentos ON Departamentos.CodDepto = Articulos.CodDepto WHERE Articulos.CodArti='{CodProducto}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    While reader.Read()
                        '*1° Pestaña *
                        'TextBox
                        TxtCodigo.Text = reader("CodArti").ToString()
                        TxtDescripcion.Text = reader("Descripcion").ToString()
                        TxtPrecioVenta.Text = reader("PVenta").ToString()
                        TxtPrecioDistribuidor.Text = reader("PDist").ToString()
                        TxtPrecioMayorista.Text = reader("PMayo").ToString()
                        TxtUnitDeVenta.Text = reader("PUVentaP").ToString()
                        TxtUnitDistribuidor.Text = reader("PUDist").ToString()
                        TxtUnitMayorista.Text = reader("PUMayo").ToString()
                        TxtTipoEnvase.Text = reader("TipoEnvase").ToString()
                        TxtCantidadxEnvase.Text = reader("CantxEnvase").ToString()
                        CmbUniMed.Text = reader("Uni_Medida").ToString()
                        TxtGrados.Text = reader("Grados").ToString()
                        TxtCritico.Text = reader("CRITICO").ToString()
                        TxtCosto.Text = reader("Costo").ToString()
                        TxtDescuento.Text = reader("desc").ToString()

                        'Checkbox
                        ChkPesable.Checked = iif(reader("C4").ToString="2",True,False)
                        ChkEditaPrecio.Checked = iif(reader("ModificaPrecio").ToString = "1",True,False)
                        ChkSeleccion.Checked = iif(reader("C17").ToString = "S",True,False) 'S=true; N=false
                        ChkBotonRapido.Checked = IIf(reader("BTS").ToString, True, False)
                        ChkEnComanda.Checked = IIf(reader("comanda").ToString = "1", True, False)
                        ChkActivo.Checked = IIf(reader("C10").ToString = "S", True, False) 'S=true
                        ChkExento.Checked = IIf(reader("Exento").ToString = "S", True, False) 'S=true
                        ChkCompuesto.Checked = IIf(reader("ArtComp").ToString = "S", True, False) 'S=true; N=false
                        Dim valor As Object = reader("Promocion").ToString

                        If Not IsDBNull(valor) AndAlso valor IsNot Nothing Then
                            If valor.Equals("") Then
                                ChkPromocion.Checked = false
                            Else 
                                 ChkPromocion.Checked = iif(reader("Promocion").ToString,True,False)
                            End If
                           
                            
                        Else
                            ChkPromocion.Checked = false
                        End If
                        

                        'Combobox
                        If DBNull.Value.Equals(reader("CodDepto")) Then
                            CmbDepartamentos.SelectedIndex = -1
                        Else
                            CmbDepartamentos.SelectedValue = reader("CodDepto")
                        End If

                        CmbImpto1.SelectedValue = reader("CodPorImp1")
                        CmbImpto2.SelectedValue = reader("CodPorImp2")
                        CmbImpto3.SelectedValue = reader("CodPorImp3")

                        '* 2° Pestaña *
                        'labels
                        LblCodigo.Text = TxtCodigo.Text
                        LblDescripcion.Text = TxtDescripcion.Text
                        LblDepartamento.Text = CmbDepartamentos.Text

                        If GetMargenByCod(reader("CodDepto")) = False Then
                            LblMargen.Text = 0
                        Else
                            LblMargen.Text = Format(GetMargenByCod(reader("CodDepto")) / 100, "0.00")
                        End If

                        TxtPrecioEnvase.Text = reader("PrecioEnvase")
                        TxtUnidadesEnvase.Text = TxtCantidadxEnvase.Text
                        TxtDctoPtje1.Text = reader("DescItem")
                        TxtDctoPtje2.Text = reader("Desc1Prov")
                        TxtDctoPtje3.Text = reader("Desc2Prov")
                        TxtFleteMonto.Text = reader("flete")

                        'datos que se obtienen de "inventario"
                        Using mycon2 As New OdbcConnection(myStringConnection)
                            Dim sql2 = $"SELECT SUM(sinicial) AS sini, SUM(compra) AS cpra, SUM(venta) AS vta, SUM(ajuste) AS aju, SUM(traspasos) AS trasp FROM Inventario WHERE CodArti='{CodProducto}'"
                            mycon2.Open()
                            Dim cmd2 As New OdbcCommand(sql2, mycon2)
                            Dim reader2 = cmd2.ExecuteReader()
                            If reader2.HasRows Then
                                While reader2.Read()
                                    TxtInicial.Text = reader2("sini").ToString()
                                    TxtTeorico.Text = reader2("sini") + reader2("cpra") + reader2("vta") + reader2("trasp") + reader2("aju")
                                End While
                            Else
                                TxtInicial.Text = "0"
                            End If
                        End Using

                        'Pestaña Código de barra
                        LblCBCodArticulo.Text = reader("CodArti").ToString()
                        LblCBDescripcion.Text = reader("Descripcion").ToString()
                    End While
                    FillLabelImpuesto()
                    FillDatagridCodigosBarra(CodProducto)
                    Calculate()
                Else
                End If
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub Calculate()
        If TxtPrecioEnvase.Text <> "" And TxtUnidadesEnvase.Text <> "" Then
            Try
                If TxtPrecioEnvase.Text <> 0 And TxtUnidadesEnvase.Text <> 0 Then
                    LblCostoBase.Text = Format(CType(TxtPrecioEnvase.Text, Double) / CType(TxtUnidadesEnvase.Text, Double), "0.000").ToString
                Else
                    LblCostoBase.Text = Format(0, "0.000").ToString
                End If
                Me.costoBase = CType(LblCostoBase.Text, Double)

                If TxtDctoPtje1.Text <> "" Then
                    LblDctoMonto1.Text = Format((TxtDctoPtje1.Text * LblCostoBase.Text) / 100, "0.000")
                Else
                    LblDctoMonto1.Text = "0.000"
                End If

                If TxtDctoPtje2.Text <> "" And TxtDctoPtje2.Text <> "0" Then
                    LblDctoMonto2.Text = Format((((LblCostoBase.Text - LblDctoMonto1.Text) * TxtDctoPtje1.Text) / 100), "0.000")
                Else
                    LblDctoMonto2.Text = "0.000"
                End If

                If TxtDctoPtje3.Text <> "" And TxtDctoPtje3.Text <> "0" Then
                    LblDctoMonto3.Text = Format((((LblCostoBase.Text - LblDctoMonto2.Text) * TxtDctoPtje2.Text) / 100), "0.000")
                Else
                    LblDctoMonto3.Text = "0.000"
                End If

                If TxtFleteMonto.Text <> "" And TxtFleteMonto.Text <> "0" Then
                    LblFleteMontoUnidad.Text = Format((TxtFleteMonto.Text / TxtUnidadesEnvase.Text), "0.000")
                End If

                Dim dcto1 = CType(LblDctoMonto1.Text, Integer)
                Dim dcto2 = CType(LblDctoMonto2.Text, Integer)
                Dim dcto3 = CType(LblDctoMonto3.Text, Integer)
                Me.totalDescuento = dcto1 + dcto2 + dcto3
                CalculateTotales()
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub CalculateTotales() 'esto calcula el grupo "Total" de la pestaña 2 
        Try
            Dim otrosImpuestos = 0
            Dim PrecioNetoPMargen As Double
            Dim PrecioPublico As Double

            TxtFleteMonto.Text = If(TxtFleteMonto.Text <> "", TxtFleteMonto.Text, 0)

            If CmbImpto2.Visible And CmbImpto2.SelectedText <> "" Then
                otrosImpuestos = CmbImpto2.SelectedValue
            End If


            LblTotalCostoNeto.Text = Format(Me.costoBase - Me.totalDescuento + CType(TxtFleteMonto.Text, Double) + otrosImpuestos, "0.000")
            LblParametro.Text = Format(LblTotalCostoNeto.Text / LblMargen.Text, "0.000")

            If LblMargen.Text = "" Then
                LblMargenPorcentaje.Text = ""
            Else
                LblMargenPorcentaje.Text = Format((1 - CType(LblMargen.Text, Double)) * 100, "0.00")
                LblMargenMonto.Text = Format(LblParametro.Text - LblTotalCostoNeto.Text, "0.000")
            End If

            If ChkExento.Checked = False Then
                LblIvaMonto.Text = Format((LblParametro.Text * (CType(LblIvaPtje.Text, Double) / 100)), "0.000")
            Else
                LblIvaMonto.Text = 0
            End If

            LblPrecio.Text = Format(CType(LblParametro.Text, Double) + CType(LblIvaMonto.Text, Double), "0.000")
            LblPrecioSugerido.Text = Math.Round(CType(LblPrecio.Text, Double) / 10, 0) * 10
            TxtPrecioPublico.Text = Math.Round(CType(TxtPrecioVenta.Text, Double), 0)

            PrecioPublico = TxtPrecioPublico.Text

            If ChkExento.Checked Then
                LblNetoPublico.Text = TxtPrecioPublico.Text
                PrecioNetoPMargen = PrecioPublico
            Else
                LblNetoPublico.Text = Math.Round(TxtPrecioVenta.Text / ((TasaIva / 100) + 1), 0)
                PrecioNetoPMargen = PrecioPublico / ((TasaIva / 100) + 1)
            End If

            LblMargenRealMonto.Text = Format(PrecioNetoPMargen - LblTotalCostoNeto.Text, "0.000")
            LblNetoDistribuidor.Text = TxtPrecioDistribuidor.Text
            LblNetoMayorista.Text = TxtPrecioMayorista.Text

            If PrecioNetoPMargen = 0 Then
                LblMargenRealPorcentaje.Text = 0
            Else
                LblMargenRealPorcentaje.Text = Format((LblMargenRealMonto.Text / PrecioNetoPMargen) * 100, "0.00")
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub BtnCalcular_Click(sender As Object, e As EventArgs) Handles BtnCalcular.Click
        Calculate()
    End Sub

    Private Function GetTasaByCod(Codigo As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"Select tasa FROM Impuesto WHERE Codigo='{Codigo}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Return reader("tasa")
                Else
                    Return False
                End If
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function GetMargenByCod(Codigo As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT TOP 1 Margen FROM Departamentos WHERE CodDepto='{Codigo}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Return reader("Margen")
                Else
                    Return False
                End If
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub FillLabelImpuesto()
        If CmbImpto2.SelectedIndex <> -1 Then
            LblTasaImpt2.Text = GetTasaByCod(CmbImpto2.SelectedValue) 'según el código del impuesto del combobox, se obtiene su tasa en %
            LblMontoImpt2.Text = Format((((Me.costoBase - Me.totalDescuento) * LblTasaImpt2.Text) / 100), "0.000")
            LblImptoTitulo2.Text = CmbImpto2.SelectedValue
        Else
            LblTasaImpt2.Text = ""
            LblMontoImpt2.Text = ""
            LblImptoTitulo2.Text = ""
        End If
    End Sub

    Private Sub CmbImpto2_SelectedValueChanged(sender As Object, e As EventArgs) Handles CmbImpto2.SelectedValueChanged
        FillLabelImpuesto()
    End Sub

    Private Sub ChkExento_CheckedChanged(sender As Object, e As EventArgs) Handles ChkExento.CheckedChanged
        ValidateChkExento()
        Calculate()
    End Sub

    Private Sub ValidateChkExento()
        Dim Enable = If(ChkExento.Checked, False, True)
        LblImptoTitulo_1.Visible = Enable
        LblImptoTitulo_2.Visible = Enable
        LblImptoTitulo_3.Visible = Enable
        CmbImpto1.Visible = Enable
        CmbImpto2.Visible = Enable
        CmbImpto3.Visible = Enable
    End Sub

    

    Private Sub BtnNuevoArticulo_Click(sender As Object, e As EventArgs)

    End Sub

    Private Function RegistrarProducto()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim activo = If(ChkActivo.Checked, "S", "N")
                Dim sql = $"INSERT INTO Articulos(CodArti, Descripcion, CodBarra, C10, C1) VALUES('{TxtCodigo.Text}', '{TxtDescripcion.Text}', 0, '{activo}', 'A')"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function ActualizarProducto()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim descripcion = If(TxtDescripcion.Text <> "", "'" & TxtDescripcion.Text & "'", "NULL")

                Dim precioVenta = If(TxtPrecioVenta.Text <> "", "REPLACE('" & TxtPrecioVenta.Text & "',',','.')", "0")
                Dim precioDistribucion = If(TxtPrecioDistribuidor.Text <> "", "REPLACE('" & TxtPrecioDistribuidor.Text & "',',','.')", 0)
                Dim precioMayorista = If(TxtPrecioMayorista.Text <> "", "REPLACE('" & TxtPrecioMayorista.Text & "',',','.')", 0)
                Dim precioUnitarioVenta = If(TxtUnitDeVenta.Text <> "", "REPLACE('" & TxtUnitDeVenta.Text & "',',','.')", 0)
                Dim precioUnitarioDistribucion = If(TxtUnitDistribuidor.Text <> "", "REPLACE('" & TxtUnitDistribuidor.Text & "',',','.')", 0)
                Dim precioUnitarioMayorista = If(TxtUnitMayorista.Text <> "", "REPLACE('" & TxtUnitMayorista.Text & "',',','.')", 0)
                Dim flete = If(TxtFleteMonto.Text <> "", "REPLACE('" & TxtFleteMonto.Text & "',',','.')", 0)

                Dim tipoEnvase = If(TxtTipoEnvase.Text <> "", "'" & TxtTipoEnvase.Text & "'", "NULL")
                Dim cantidadxEnvase = If(TxtCantidadxEnvase.Text <> "", "REPLACE('" & TxtCantidadxEnvase.Text & "',',','.')", "1")
                Dim precioEnvase = 0
                Dim unidadMedida = If(CmbUniMed.Text <> "", "'" & CmbUniMed.Text & "'", "NULL")
                Dim grados = If(TxtGrados.Text <> "", "'" & TxtGrados.Text & "'", "NULL")

                Dim inicial = If(TxtInicial.Text <> "", TxtInicial.Text, "NULL")
                Dim teorico = If(TxtTeorico.Text <> "", TxtTeorico.Text, "NULL")
                Dim critico = If(TxtCritico.Text <> "", "REPLACE('" & TxtCritico.Text & "',',','.')", "NULL")

                Dim costo = If(TxtCosto.Text <> "", "REPLACE('" & TxtCosto.Text & "',',','.')", "NULL")
                Dim desc = If(TxtDescuento.Text <> "", "REPLACE('" & TxtDescuento.Text & "',',','.')", "NULL")

                Dim ComboImpt1 = If(CmbImpto1.SelectedIndex <> -1, "'" & CmbImpto1.SelectedValue & "'", "NULL")
                Dim ComboImpt2 = If(CmbImpto2.SelectedIndex <> -1, "'" & CmbImpto2.SelectedValue & "'", "NULL")
                Dim ComboImpt3 = If(CmbImpto3.SelectedIndex <> -1, "'" & CmbImpto3.SelectedValue & "'", "NULL")
                Dim Departamento = If(CmbDepartamentos.SelectedIndex <> -1, CmbDepartamentos.SelectedValue, "NULL")

                Dim editaPrecio = If(ChkEditaPrecio.Checked, 1, 0)
                Dim enComanda = If(ChkEnComanda.Checked, 1, 0)
                Dim botonRapido = If(ChkBotonRapido.Checked, 1, 0)
                Dim pesable = If(ChkPesable.Checked, 2, 1)
                Dim seleccion = If(ChkSeleccion.Checked, "'S'", "'N'")
                Dim activo = If(ChkActivo.Checked, "'S'", "'N'")
                Dim exento = If(ChkExento.Checked, "'S'", "'N'")
                Dim compuesto = If(ChkCompuesto.Checked, "'S'", "'N'")
                Dim Insumo = If(ChkPromocion.Checked, 1, 0)

                Dim sql = $"UPDATE Articulos SET 
                    descripcion = {descripcion},
                    CodDepto = {Departamento},
                    PVenta = {precioVenta},
                    PDist = {precioDistribucion},
                    PMayo = {precioMayorista},
                    PUVentaP = {precioUnitarioVenta},
                    PUDist = {precioUnitarioDistribucion},
                    PUMayo = {precioUnitarioMayorista},
                    TipoEnvase = {tipoEnvase},
                    CantxEnvase = {cantidadxEnvase},
                    Uni_Medida = {unidadMedida},
                    Grados = {grados},
                    CRITICO = {critico},
                    Costo = {costo}, 
                    [Desc] = {desc},
                    CodPorImp1 = {ComboImpt1},
                    CodPorImp2 = {ComboImpt2},
                    CodPorImp3 = {ComboImpt3},
                    C10 = {activo},
                    ModificaPrecio = {editaPrecio},
                    comanda = {enComanda},
                    BTS = {botonRapido},
                    C4 = {pesable},
                    C17 = {seleccion},
                    exento = {exento},
                    PrecioEnvase = {precioEnvase},
                    ArtComp = {compuesto},
                    flete = {flete},
                    Promocion = {Insumo}
                    WHERE CodArti = '{TxtCodigo.Text}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                MsgBox(ex.Message)
                Return False
            End Try


        End Using
    End Function

    Private Sub BtnRegistrar_Click(sender As Object, e As EventArgs)
        If MandatoryFields() = True Then 'se validan campos obligatorios
            Dim response = MsgBox("Está a punto de registrar el producto '" & TxtDescripcion.Text & "'. ¿Desea continuar?", vbYesNoCancel, "Registro producto")
            If response = vbYes Then
                Dim registroProducto = RegistrarProducto()

                If registroProducto = True Then
                    Dim actualizacionProducto = ActualizarProducto()

                    If actualizacionProducto = True Then
                        RegisterInInventory(TxtCodigo.Text, 1) 'se registra en bodega 1
                        RegisterInInventory(TxtCodigo.Text, 2) 'se registra en bodega 2
                        FillFieldsByCod(TxtCodigo.Text) 'se llenan los campos con el nuevo producto
                        FillDataGrid() 'se carga nuevamente el datagrid de productos
                        MsgBox("Producto registrado correctamente.", vbOKOnly, "Registro producto")
                    End If
                Else
                    MsgBox("Error al intentar registrar el producto", vbOKOnly, "Sistema Punto de Venta")
                End If
            End If
        Else
            MsgBox("Faltan campos obligatorios", vbOKOnly, "Error - Sistema Punto de Venta")
        End If
    End Sub

    Private Sub BtnConfirmarCambios_Click(sender As Object, e As EventArgs) Handles BtnConfirmarCambios.Click
        If MandatoryFields() = True Then 'se validan campos obligatorios
            'Calcular Neto precio venta
            Dim precioVenta = If(TxtPrecioVenta.Text <> "", cint(TxtPrecioVenta.Text), "0")
            Dim PrecioNetoVenta As Double = precioVenta / ((TasaIva / 100) + 1)
            TxtUnitDeVenta.Text = Format(PrecioNetoVenta, "0.000")
            Select Case ProductoExiste()
                Case True 'producto existe, se procede a actualizar
                    Dim response = MsgBox("Está a punto de actualizar este registro. ¿Desea continuar?", vbYesNoCancel, "Actualización producto")
                    If response = vbYes Then
                        Dim actualizado = ActualizarProducto()
                        If actualizado = True Then
                            FillFieldsByCod(TxtCodigo.Text) 'se llenan los campos con el nuevo producto
                            MsgBox("El producto se ha actualizado correctamente.", vbOKOnly, "Actualización Producto")
                        Else
                            MsgBox("Ha ocurrido un problema al intentar actualizar el producto.", vbOKOnly, "Error")
                        End If
                    End If
                Case False 'producto no existe, se procede a registrar
                    Dim response = MsgBox("Está a punto de registrar el producto '" & TxtDescripcion.Text & "'. ¿Desea continuar?", vbYesNoCancel, "Registro producto")
                    If response = vbYes Then
                        Dim registroProducto = RegistrarProducto()

                        If registroProducto = True Then
                            Dim actualizacionProducto = ActualizarProducto()

                            If actualizacionProducto = True Then
                                'Revisar las bodegas
                                Try
                                    Using mycon As New OdbcConnection(myStringConnection)
                                        mycon.Open()
                                        Dim sql = "select * from Bodegas"
                                        Dim cmd As New OdbcCommand(sql, mycon)
                                        Dim reader = cmd.ExecuteReader
                                        If reader.HasRows Then
                                           While reader.Read()
                                                RegisterInInventory(TxtCodigo.Text, cint(reader("Codigo")))
                                           End While
                                        End If
                                    End Using
                                Catch ex As Exception
                                    RegistrarLog(ex.Message, "Productos", "BtnConfirmaCambios")
                                End Try
                                FillFieldsByCod(TxtCodigo.Text) 'se llenan los campos con el nuevo producto
                                FillDataGrid() 'se carga nuevamente el datagrid de productos
                                MsgBox("Producto registrado correctamente.", vbOKOnly, "Registro producto")
                                Form_Estados(False)
                            End If
                        Else
                            MsgBox("Error al intentar registrar el producto", vbOKOnly, "Sistema Punto de Venta")
                        End If
                    End If
            End Select
        Else
            MsgBox("Algunos campos obligatorios están vacíos", vbOKOnly, "Error - Sistema Punto de Venta")
        End If
    End Sub

    Private Function ProductoExiste() As Boolean
        Dim existe = False
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim sql = $"SELECT 1 FROM Articulos WHERE CodArti = {TxtCodigo.Text}"
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    existe = True
                Else
                    existe = False
                End If
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "Productos", "ProductoExiste")
        End Try
        Return existe
    End Function

    Private Function MandatoryFields()
        If TxtCodigo.Text = "" Or
            CmbDepartamentos.SelectedIndex = -1 Or
            TxtDescripcion.Text = "" Or
            TxtPrecioVenta.Text = "" Or
            TxtTipoEnvase.Text = "" Or
            TxtCantidadxEnvase.Text = "" Then
            Return False
        Else
            Return True
        End If
    End Function

    Private Function RegisterInInventory(codProducto As String, Bodega As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim fecha = BuscaBasicos("MesA","InventarioMes","")
                Dim departamento = If(CmbDepartamentos.SelectedIndex <> -1, CmbDepartamentos.SelectedValue, "NULL")
                Dim codArticulo = TxtCodigo.Text
                Dim sinicial = TxtInicial.Text
                Dim sql = $"INSERT INTO Inventario VALUES('{fecha}','{departamento}','{codArticulo}','0','{sinicial}',0,0,0,0,0,0,0,0,0,0,0,{Bodega},0);"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function IsInInventory(codProducto As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Inventario WHERE CodArti='{codProducto}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub BtnEditar_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub BtnCancelarEdicion_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub BtnEliminar_Click(sender As Object, e As EventArgs)
        If ChkActivo.Checked Then
            EnableProduct(TxtCodigo.Text, "N")
            FillFieldsByCod(TxtCodigo.Text)
        Else
            EnableProduct(TxtCodigo.Text, "S")
            FillFieldsByCod(TxtCodigo.Text)
        End If
    End Sub

    Private Function EnableProduct(codArti As String, enable As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"UPDATE Articulos SET C10 = '{enable}' WHERE CodArti={codArti}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    'PESTAÑA CÓDIGO DE BARRA
    Public Sub FillDatagridCodigosBarra(CodigoArticulo As String)
        LblCBCodArticulo.Text = CodigoArticulo
        LblCBDescripcion.Text = TxtDescripcion.Text
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Barra WHERE CodArti = '{CodigoArticulo}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                DgvCodigosBarra.Rows.Clear()
                If reader.HasRows Then
                    While reader.Read()
                        DgvCodigosBarra.Rows.Add(
                            reader("CodBarra").ToString,
                            reader("Descripcion").ToString
                            )
                    End While
                End If
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Private Sub DgvCodigosBarra_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgvCodigosBarra.CellClick
        Dim Row = DgvCodigosBarra.CurrentRow()
        TxtCBBarraCodigo.Text = Row.Cells(0).Value()
        TxtCBBarraDescripcion.Text = Row.Cells(1).Value()
        'Panel6.Visible = True
        BtnCBGuardar.Visible = True
        BtnCBCancelar.Visible = True
        BtnCBEliminarCodigo.Visible = True
    End Sub

    Private Function ValidateCodigoBarra(codArti As String, codBarra As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"SELECT * FROM Barra WHERE CodArti = '{codArti}' And CodBarra='{codBarra}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                Return True
            End Try
        End Using
    End Function

    Private Function RegistrarCodBarra()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"INSERT INTO Barra (CodArti, CodBarra, Descripcion) VALUES('{TxtCodigo.Text}', '{TxtCBBarraCodigo.Text}', '{TxtCBBarraDescripcion.Text}')"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function BorrarCodigoBarra(codArti As String, codBarra As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"DELETE FROM Barra WHERE CodArti = '{codArti}' And CodBarra='{codBarra}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Function ActualizarCodigoBarra(codArti As String, codBarra As String, descripcion As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"UPDATE Barra SET Descripcion='{descripcion}' WHERE CodArti = '{codArti}' And CodBarra='{codBarra}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub BtnCBEliminarCodigo_Click(sender As Object, e As EventArgs) Handles BtnCBEliminarCodigo.Click

        Dim response = MsgBox("¿Seguro que desea eliminar este código de barra (" & TxtCBBarraCodigo.Text & ")?", vbYesNoCancel, "Eliminar código de barra")

        If response = vbYes Then
            Dim codigoBarraEliminado = BorrarCodigoBarra(TxtCodigo.Text, TxtCBBarraCodigo.Text)
            If codigoBarraEliminado = True Then
                FillDatagridCodigosBarra(TxtCodigo.Text)
                TxtCBBarraCodigo.Text = ""
                TxtCBBarraDescripcion.Text = ""
                MsgBox("Código de barra eliminado.", vbOKOnly, "Eliminar código de barra")
            Else
                MsgBox("Hubo un problema al intentar eliminar el código de barra.", vbOKOnly, "Eliminar código de barra")
            End If
        End If

    End Sub

    Private Sub BtnCBGuardar_Click(sender As Object, e As EventArgs) Handles BtnCBGuardar.Click
        If ProductoExiste() = False Then
            MsgBox("Producto seleccionado no se encuentra", vbOKOnly, "Sistema Punto de Venta")
            Exit Sub
        End If
        If TxtCBBarraCodigo.Text <> "" Or TxtCBBarraDescripcion.Text <> "" Then
            Dim codigoBarraExiste = ValidateCodigoBarra(TxtCodigo.Text, TxtCBBarraCodigo.Text)
            If codigoBarraExiste = True Then
                Dim codigoActualizado = ActualizarCodigoBarra(TxtCodigo.Text, TxtCBBarraCodigo.Text, TxtCBBarraDescripcion.Text)
                If codigoActualizado = True Then
                    FillDatagridCodigosBarra(TxtCodigo.Text)
                    MsgBox("Código de barra actualizado", vbOKOnly, "Éxito")
                End If
            Else
                If RegistrarCodBarra() = True Then
                    FillDatagridCodigosBarra(TxtCodigo.Text)
                    MsgBox("Código de barra registrado", vbOKOnly, "Éxito")
                End If
            End If
        Else
            MsgBox("Campos vacíos", vbOKOnly, "Error")
        End If
    End Sub

    Private Sub BtnFirst_Click(sender As Object, e As EventArgs) Handles BtnFirst.Click
        FillFieldsByCod(ShiftArticulos("first"))
    End Sub

    Private Sub BtnNext_Click(sender As Object, e As EventArgs) Handles BtnNext.Click
        FillFieldsByCod(ShiftArticulos("next"))
    End Sub

    Private Sub BtnPrevious_Click(sender As Object, e As EventArgs) Handles BtnPrevious.Click
        FillFieldsByCod(ShiftArticulos("prev"))
    End Sub

    Private Sub BtnLast_Click(sender As Object, e As EventArgs) Handles BtnLast.Click
        FillFieldsByCod(ShiftArticulos("last"))
    End Sub

    Private Function ShiftArticulos(Operation As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = ""
                Select Case Operation
                    Case "next"
                        sql = $"SELECT TOP 1 * FROM Articulos WHERE CodArti > {TxtCodigo.Text} ORDER BY CodArti ASC"
                    Case "prev"
                        sql = $"SELECT TOP 1 * FROM Articulos WHERE CodArti < {TxtCodigo.Text} ORDER BY CodArti DESC"
                    Case "first"
                        sql = $"SELECT TOP 1 * FROM Articulos ORDER BY CodArti ASC"
                    Case "last"
                        sql = $"SELECT TOP 1 * FROM Articulos ORDER BY CodArti DESC"
                    Case Else
                        sql = $"SELECT TOP 1 * FROM Articulos ORDER BY CodArti ASC"
                End Select
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    While reader.Read()
                        Return reader("CodArti")
                    End While
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub TxtCodigo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtCodigo.KeyPress
        If e.KeyChar = Chr(13) Then
            FillFieldsByCod(TxtCodigo.Text)
        End If
    End Sub

    Private Sub TxtCodigo_LostFocus(sender As Object, e As EventArgs) Handles TxtCodigo.LostFocus
        FillFieldsByCod(TxtCodigo.Text)
    End Sub

    Private Sub FillDataGrid(Optional filter = "")
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = ""
                If filter = "" Then
                    sql = $"SELECT Articulos.CodArti, Articulos.Descripcion, Departamentos.Descripcion As departamento, Articulos.CodBarra FROM Articulos
                    LEFT JOIN Departamentos ON Departamentos.CodDepto = Articulos.CodDepto ORDER BY Articulos.CodArti, Articulos.Descripcion"
                Else
                    sql = $"SELECT Articulos.CodArti, Articulos.Descripcion, Departamentos.Descripcion As departamento, Articulos.CodBarra FROM Articulos
                    LEFT JOIN Departamentos ON Departamentos.CodDepto = Articulos.CodDepto WHERE Articulos.Descripcion LIKE '%{filter}%' OR Articulos.CodArti LIKE '%{filter}%' OR  Departamentos.Descripcion LIKE '%{filter}%'
                    ORDER BY Articulos.CodArti, Articulos.Descripcion"
                End If
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                DgvProductos.Rows.Clear()
                While reader.Read()
                    DgvProductos.Rows.Add(
                        reader("CodArti").ToString,
                        reader("Descripcion").ToString,
                        reader("departamento").ToString,
                        reader("Codbarra").ToString
                    )
                End While
                DgvProductos.ClearSelection()
            Catch ex As Exception
            End Try
        End Using
    End Sub

    Private Sub ChkPesable_CheckedChanged(sender As Object, e As EventArgs) Handles ChkPesable.CheckedChanged
        CmbUniMed.Text = If(ChkPesable.Checked, "GR", CmbUniMed.Text)
    End Sub

    Private Function ProductExists()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM Articulos WHERE CodArti='{TxtCodigo.Text}'"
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

    Private Sub TxtCodigo_TextChanged(sender As Object, e As EventArgs) Handles TxtCodigo.TextChanged
        If ProductExists() = True Then
            'BtnRegistrar.Visible = False
        Else
            'BtnRegistrar.Visible = True
        End If
    End Sub

    Private Sub BtnCBNuevoCodigo_Click(sender As Object, e As EventArgs)
        SwitchFieldsCBEnable("nuevo_codigo")
    End Sub

    Private Sub BtnCBCancelar_Click(sender As Object, e As EventArgs) Handles BtnCBCancelar.Click
        SwitchFieldsCBEnable("inicial")
    End Sub

    Public Sub SwitchFieldsCBEnable(action As String)
        Select Case action
            Case "inicial"
                'Panel6.Visible = False
                BtnCBGuardar.Visible = False
                BtnCBCancelar.Visible = False
                BtnCBEliminarCodigo.Visible = False
            Case "nuevo_codigo"
                'Panel6.Visible = True
                BtnCBGuardar.Visible = True
                BtnCBCancelar.Visible = True
                BtnCBEliminarCodigo.Visible = False
                TxtCBBarraCodigo.Text = ""
                TxtCBBarraDescripcion.Text = ""
        End Select
    End Sub

    Private Sub BtnPreciosGuardar_Click(sender As Object, e As EventArgs) Handles BtnPreciosGuardar.Click
        Dim updated = UpdateProductoPrecio()
        If updated Then
            FillFieldsByCod(TxtCodigo.Text)
            MsgBox("Precio de artículo actualizado", vbOKOnly, "Éxito")
        End If
    End Sub

    Private Function UpdateProductoPrecio()
        Using mycon As New OdbcConnection(myStringConnection)
            Dim precioEnvase = If(TxtPrecioEnvase.Text <> "", TxtPrecioEnvase.Text, "0")
            Dim descItem = If(TxtDctoPtje1.Text <> "", TxtDctoPtje1.Text, "0")
            Dim codArticulo = TxtCodigo.Text
            Dim sql = $"UPDATE Articulos SET PrecioEnvase = {precioEnvase}, DescItem = {descItem} WHERE CodArti={codArticulo}"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            cmd.ExecuteNonQuery()
            Return True
        End Using
    End Function

    Private Sub TxtBusquedaProducto_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtBusquedaProducto.KeyPress
        If TxtBusquedaProducto.TextLength >= 3 Then
            FillDataGrid(TxtBusquedaProducto.Text)
        End If
        If TxtBusquedaProducto.Text = "" Then
            FillDataGrid()
        End If
    End Sub

    Private Sub BtnVerCompuestos_Click(sender As Object, e As EventArgs) 
        Compuestos.ShowDialog()
    End Sub

    Private Sub BtnBuscarProducto_Click(sender As Object, e As EventArgs) Handles BtnBuscarProducto.Click
        If TxtBusquedaProducto.Text <> "" Then
            FillDataGrid(TxtBusquedaProducto.Text)
        Else
            FillDataGrid()
        End If
    End Sub
    Private Sub BtnLimpiarCampos_Click(sender As Object, e As EventArgs) Handles BtnLimpiarCampos.Click
        Limpiar()
    End Sub

    Private Sub ClearTabControl(ByVal tb As TabControl)
        For Each page As TabPage In TabControl1.TabPages
            ClearFields(page)
        Next

    End Sub

    Private Sub ClearFields(ByVal cntr As Control)
        For Each ctl As Control In cntr.Controls
            If TypeOf ctl Is TextBox OrElse TypeOf ctl Is ComboBox Then
                ctl.Text = ""
            ElseIf ctl.HasChildren Then
                ClearFields(ctl)
            End If
        Next
        For Each Check As CheckBox In Me.TabPage2.Controls.OfType(Of CheckBox)()
            Check.checked = false
        Next
    End Sub

    Private Sub TabControl1_Selecting(sender As Object, e As TabControlCancelEventArgs) Handles TabControl1.Selecting

        Select Case TabControl1.SelectedIndex
            Case 0
                Panel1.Visible = False
            Case Else
                Panel1.Visible = True
        End Select
    End Sub

    Private Sub BtnEditar_Click_1(sender As Object, e As EventArgs) Handles BtnEditar.Click
        If TxtDescripcion.Enabled = False Then
            Form_Estados(True)
        Else
            Form_Estados(False)
        End If
    End Sub
    Private Sub Form_Estados(Enable As Boolean)
        'For Each myTxtBox As Control In Me.TabPage2.Controls.OfType(Of TextBox)()
        '    myTxtBox.Enabled = Enable
        'Next
        TxtDescripcion.Enabled = Enable
        CmbDepartamentos.Enabled = Enable
        TxtPrecioVenta.Enabled = Enable
        TxtPrecioDistribuidor.Enabled = Enable
        TxtPrecioMayorista.Enabled = Enable
        TxtUnitDeVenta.Enabled = Enable
        TxtUnitDistribuidor.Enabled = Enable
        TxtUnitMayorista.Enabled = Enable
        TxtTipoEnvase.Enabled = Enable
        TxtCantidadxEnvase.Enabled = Enable
        CmbUniMed.Enabled = Enable
        ChkPesable.Enabled = Enable
        TxtGrados.Enabled = Enable
        ChkSeleccion.Enabled = Enable
        TxtInicial.Enabled = Enable
        TxtTeorico.Enabled = Enable
        TxtCritico.Enabled = Enable
        TxtCosto.Enabled = Enable
        TxtDescuento.Enabled = Enable
        ChkEditaPrecio.Enabled = Enable
        ChkEnComanda.Enabled = Enable
        ChkBotonRapido.Enabled = Enable
        ChkActivo.Enabled = Enable
        'ChkCompuesto.Enabled = Enable
        ChkPromocion.Enabled = Enable
        ChkExento.Enabled = Enable
        CmbImpto1.Enabled = Enable
        CmbImpto2.Enabled = Enable
        CmbImpto3.Enabled = Enable

        BtnConfirmarCambios.Enabled = Enable
        BtnLimpiarCampos.Enabled = Enable
    End Sub
    Private Sub Limpiar()
        TxtCodigo.Text = ""
        TxtDescripcion.Text = ""
        CmbDepartamentos.SelectedIndex = 0
        TxtPrecioVenta.Text = 0
        TxtPrecioDistribuidor.Text = 0
        TxtPrecioMayorista.Text = 0
        TxtUnitDeVenta.Text = 0
        TxtUnitDistribuidor.Text = 0
        TxtUnitMayorista.Text = 0
        TxtTipoEnvase.SelectedIndex = 0
        TxtCantidadxEnvase.Text = ""
        CmbUniMed.Text = ""
        ChkPesable.Checked = False
        TxtGrados.Text = ""
        ChkSeleccion.Checked = False
        TxtInicial.Text = ""
        TxtTeorico.Text = ""
        TxtCritico.Text = ""
        TxtCosto.Text = ""
        TxtDescuento.Text = ""
        ChkEditaPrecio.Checked = False
        ChkEnComanda.Checked = False
        ChkBotonRapido.Checked = False
        ChkActivo.Checked = False
        'ChkCompuesto.Checked = False
        ChkPromocion.Checked = False
        ChkExento.Checked = False
        CmbImpto1.SelectedIndex = -1
        CmbImpto2.SelectedIndex = -1
        CmbImpto3.SelectedIndex = -1
    End Sub

End Class