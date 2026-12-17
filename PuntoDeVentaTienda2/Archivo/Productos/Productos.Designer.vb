<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Productos
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Productos))
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.BtnBuscarProducto = New System.Windows.Forms.Button()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.TxtBusquedaProducto = New System.Windows.Forms.TextBox()
        Me.DgvProductos = New System.Windows.Forms.DataGridView()
        Me.DataGridViewTextBoxColumn1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.producto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.departamento = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.codigo_barras = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.GroupBox11 = New System.Windows.Forms.GroupBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.TxtGrados = New System.Windows.Forms.TextBox()
        Me.ChkPesable = New System.Windows.Forms.CheckBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.GroupBox10 = New System.Windows.Forms.GroupBox()
        Me.TxtTipoEnvase = New System.Windows.Forms.ComboBox()
        Me.TxtCantidadxEnvase = New System.Windows.Forms.TextBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.GroupBox9 = New System.Windows.Forms.GroupBox()
        Me.TxtDescuento = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.TxtCosto = New System.Windows.Forms.TextBox()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.BtnLimpiarCampos = New System.Windows.Forms.Button()
        Me.BtnConfirmarCambios = New System.Windows.Forms.Button()
        Me.GroupBox5 = New System.Windows.Forms.GroupBox()
        Me.ChkPromocion = New System.Windows.Forms.CheckBox()
        Me.ChkCompuesto = New System.Windows.Forms.CheckBox()
        Me.ChkEditaPrecio = New System.Windows.Forms.CheckBox()
        Me.ChkActivo = New System.Windows.Forms.CheckBox()
        Me.ChkEnComanda = New System.Windows.Forms.CheckBox()
        Me.ChkBotonRapido = New System.Windows.Forms.CheckBox()
        Me.CmbDepartamentos = New System.Windows.Forms.ComboBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtDescripcion = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.ChkExento = New System.Windows.Forms.CheckBox()
        Me.CmbImpto3 = New System.Windows.Forms.ComboBox()
        Me.CmbImpto2 = New System.Windows.Forms.ComboBox()
        Me.CmbImpto1 = New System.Windows.Forms.ComboBox()
        Me.LblImptoTitulo_3 = New System.Windows.Forms.Label()
        Me.LblImptoTitulo_2 = New System.Windows.Forms.Label()
        Me.LblImptoTitulo_1 = New System.Windows.Forms.Label()
        Me.BtnIrListado = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtCodigo = New System.Windows.Forms.TextBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.TxtPrecioMayorista = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TxtPrecioDistribuidor = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TxtPrecioVenta = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.TxtCritico = New System.Windows.Forms.TextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.TxtTeorico = New System.Windows.Forms.TextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.ChkSeleccion = New System.Windows.Forms.CheckBox()
        Me.TxtInicial = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.TxtUnitMayorista = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TxtUnitDistribuidor = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TxtUnitDeVenta = New System.Windows.Forms.TextBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.BtnCBCancelar = New System.Windows.Forms.Button()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.TxtCBBarraDescripcion = New System.Windows.Forms.TextBox()
        Me.TxtCBBarraCodigo = New System.Windows.Forms.TextBox()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.LblCBDescripcion = New System.Windows.Forms.Label()
        Me.LblCBCodArticulo = New System.Windows.Forms.Label()
        Me.BtnCBEliminarCodigo = New System.Windows.Forms.Button()
        Me.BtnCBGuardar = New System.Windows.Forms.Button()
        Me.DgvCodigosBarra = New System.Windows.Forms.DataGridView()
        Me.codigo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.descripcion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.Panel8 = New System.Windows.Forms.Panel()
        Me.BtnPreciosGuardar = New System.Windows.Forms.Button()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.LblMargen = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.LblDepartamento = New System.Windows.Forms.Label()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.LblCodigo = New System.Windows.Forms.Label()
        Me.LblDescripcion = New System.Windows.Forms.Label()
        Me.GroupBox8 = New System.Windows.Forms.GroupBox()
        Me.TxtPrecioPublico = New System.Windows.Forms.TextBox()
        Me.LblNetoMayorista = New System.Windows.Forms.Label()
        Me.Label80 = New System.Windows.Forms.Label()
        Me.LblNetoDistribuidor = New System.Windows.Forms.Label()
        Me.Label78 = New System.Windows.Forms.Label()
        Me.LblNetoPublico = New System.Windows.Forms.Label()
        Me.Label76 = New System.Windows.Forms.Label()
        Me.Label74 = New System.Windows.Forms.Label()
        Me.LblMargenRealPorcentaje = New System.Windows.Forms.Label()
        Me.LblMargenRealMonto = New System.Windows.Forms.Label()
        Me.Label72 = New System.Windows.Forms.Label()
        Me.LblPrecioSugerido = New System.Windows.Forms.Label()
        Me.Label69 = New System.Windows.Forms.Label()
        Me.LblPrecio = New System.Windows.Forms.Label()
        Me.Label67 = New System.Windows.Forms.Label()
        Me.LblIvaPtje = New System.Windows.Forms.Label()
        Me.LblIvaMonto = New System.Windows.Forms.Label()
        Me.Label65 = New System.Windows.Forms.Label()
        Me.LblMargenPorcentaje = New System.Windows.Forms.Label()
        Me.LblMargenMonto = New System.Windows.Forms.Label()
        Me.Label61 = New System.Windows.Forms.Label()
        Me.LblParametro = New System.Windows.Forms.Label()
        Me.Label59 = New System.Windows.Forms.Label()
        Me.LblTotalCostoNeto = New System.Windows.Forms.Label()
        Me.Label57 = New System.Windows.Forms.Label()
        Me.GroupBox7 = New System.Windows.Forms.GroupBox()
        Me.Label55 = New System.Windows.Forms.Label()
        Me.Label54 = New System.Windows.Forms.Label()
        Me.LblTasaImpt2 = New System.Windows.Forms.Label()
        Me.LblMontoImpt2 = New System.Windows.Forms.Label()
        Me.LblImptoTitulo2 = New System.Windows.Forms.Label()
        Me.GroupBox6 = New System.Windows.Forms.GroupBox()
        Me.TxtPrecioEnvase = New System.Windows.Forms.TextBox()
        Me.TxtUnidadesEnvase = New System.Windows.Forms.TextBox()
        Me.BtnCalcular = New System.Windows.Forms.Button()
        Me.TxtFleteMonto = New System.Windows.Forms.TextBox()
        Me.TxtDctoPtje3 = New System.Windows.Forms.TextBox()
        Me.TxtDctoPtje2 = New System.Windows.Forms.TextBox()
        Me.TxtDctoPtje1 = New System.Windows.Forms.TextBox()
        Me.Label47 = New System.Windows.Forms.Label()
        Me.Label48 = New System.Windows.Forms.Label()
        Me.LblFleteMontoUnidad = New System.Windows.Forms.Label()
        Me.Label51 = New System.Windows.Forms.Label()
        Me.LblDctoMonto3 = New System.Windows.Forms.Label()
        Me.Label46 = New System.Windows.Forms.Label()
        Me.LblDctoMonto2 = New System.Windows.Forms.Label()
        Me.Label43 = New System.Windows.Forms.Label()
        Me.Label40 = New System.Windows.Forms.Label()
        Me.Label39 = New System.Windows.Forms.Label()
        Me.LblDctoMonto1 = New System.Windows.Forms.Label()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.LblCostoBase = New System.Windows.Forms.Label()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.CmbUniMed = New System.Windows.Forms.ComboBox()
        Me.BtnLast = New System.Windows.Forms.Button()
        Me.BtnNext = New System.Windows.Forms.Button()
        Me.BtnFirst = New System.Windows.Forms.Button()
        Me.BtnPrevious = New System.Windows.Forms.Button()
        Me.BtnEditar = New System.Windows.Forms.Button()
        Me.TabControl1.SuspendLayout
        Me.TabPage4.SuspendLayout
        CType(Me.DgvProductos,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabPage2.SuspendLayout
        Me.GroupBox11.SuspendLayout
        Me.GroupBox10.SuspendLayout
        Me.GroupBox9.SuspendLayout
        Me.Panel4.SuspendLayout
        Me.GroupBox5.SuspendLayout
        Me.GroupBox4.SuspendLayout
        Me.GroupBox1.SuspendLayout
        Me.GroupBox3.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.TabPage3.SuspendLayout
        Me.Panel6.SuspendLayout
        Me.Panel5.SuspendLayout
        CType(Me.DgvCodigosBarra,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabPage1.SuspendLayout
        Me.Panel8.SuspendLayout
        Me.Panel7.SuspendLayout
        Me.GroupBox8.SuspendLayout
        Me.GroupBox7.SuspendLayout
        Me.GroupBox6.SuspendLayout
        Me.Panel1.SuspendLayout
        Me.SuspendLayout
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage4)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Controls.Add(Me.TabPage3)
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.ItemSize = New System.Drawing.Size(140, 30)
        Me.TabControl1.Location = New System.Drawing.Point(10, 10)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(705, 408)
        Me.TabControl1.TabIndex = 0
        '
        'TabPage4
        '
        Me.TabPage4.Controls.Add(Me.BtnBuscarProducto)
        Me.TabPage4.Controls.Add(Me.Label19)
        Me.TabPage4.Controls.Add(Me.TxtBusquedaProducto)
        Me.TabPage4.Controls.Add(Me.DgvProductos)
        Me.TabPage4.Location = New System.Drawing.Point(4, 34)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(697, 370)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "Lista de Productos"
        Me.TabPage4.UseVisualStyleBackColor = true
        '
        'BtnBuscarProducto
        '
        Me.BtnBuscarProducto.Location = New System.Drawing.Point(287, 29)
        Me.BtnBuscarProducto.Name = "BtnBuscarProducto"
        Me.BtnBuscarProducto.Size = New System.Drawing.Size(64, 20)
        Me.BtnBuscarProducto.TabIndex = 7
        Me.BtnBuscarProducto.Text = "Buscar"
        Me.BtnBuscarProducto.UseVisualStyleBackColor = true
        '
        'Label19
        '
        Me.Label19.BackColor = System.Drawing.Color.RoyalBlue
        Me.Label19.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold)
        Me.Label19.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label19.Location = New System.Drawing.Point(5, 6)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(688, 20)
        Me.Label19.TabIndex = 6
        Me.Label19.Text = "Lista de productos"
        Me.Label19.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'TxtBusquedaProducto
        '
        Me.TxtBusquedaProducto.Location = New System.Drawing.Point(5, 29)
        Me.TxtBusquedaProducto.Name = "TxtBusquedaProducto"
        Me.TxtBusquedaProducto.Size = New System.Drawing.Size(277, 20)
        Me.TxtBusquedaProducto.TabIndex = 5
        '
        'DgvProductos
        '
        Me.DgvProductos.AllowUserToAddRows = false
        Me.DgvProductos.AllowUserToDeleteRows = false
        Me.DgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvProductos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.producto, Me.departamento, Me.codigo_barras})
        Me.DgvProductos.Location = New System.Drawing.Point(5, 54)
        Me.DgvProductos.Name = "DgvProductos"
        Me.DgvProductos.ReadOnly = true
        Me.DgvProductos.RowHeadersVisible = false
        Me.DgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvProductos.Size = New System.Drawing.Size(688, 310)
        Me.DgvProductos.TabIndex = 4
        '
        'DataGridViewTextBoxColumn1
        '
        Me.DataGridViewTextBoxColumn1.Frozen = true
        Me.DataGridViewTextBoxColumn1.HeaderText = "Código"
        Me.DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1"
        Me.DataGridViewTextBoxColumn1.ReadOnly = true
        '
        'producto
        '
        Me.producto.Frozen = true
        Me.producto.HeaderText = "Producto"
        Me.producto.Name = "producto"
        Me.producto.ReadOnly = true
        Me.producto.Width = 300
        '
        'departamento
        '
        Me.departamento.Frozen = true
        Me.departamento.HeaderText = "Departamento"
        Me.departamento.Name = "departamento"
        Me.departamento.ReadOnly = true
        Me.departamento.Width = 230
        '
        'codigo_barras
        '
        Me.codigo_barras.Frozen = true
        Me.codigo_barras.HeaderText = "Cod. Barras"
        Me.codigo_barras.Name = "codigo_barras"
        Me.codigo_barras.ReadOnly = true
        '
        'TabPage2
        '
        Me.TabPage2.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.TabPage2.Controls.Add(Me.BtnEditar)
        Me.TabPage2.Controls.Add(Me.GroupBox11)
        Me.TabPage2.Controls.Add(Me.GroupBox10)
        Me.TabPage2.Controls.Add(Me.GroupBox9)
        Me.TabPage2.Controls.Add(Me.Panel4)
        Me.TabPage2.Controls.Add(Me.GroupBox5)
        Me.TabPage2.Controls.Add(Me.CmbDepartamentos)
        Me.TabPage2.Controls.Add(Me.Label3)
        Me.TabPage2.Controls.Add(Me.TxtDescripcion)
        Me.TabPage2.Controls.Add(Me.Label2)
        Me.TabPage2.Controls.Add(Me.GroupBox4)
        Me.TabPage2.Controls.Add(Me.BtnIrListado)
        Me.TabPage2.Controls.Add(Me.Label1)
        Me.TabPage2.Controls.Add(Me.TxtCodigo)
        Me.TabPage2.Controls.Add(Me.GroupBox1)
        Me.TabPage2.Controls.Add(Me.GroupBox3)
        Me.TabPage2.Controls.Add(Me.GroupBox2)
        Me.TabPage2.Location = New System.Drawing.Point(4, 34)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(697, 370)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Producto"
        '
        'GroupBox11
        '
        Me.GroupBox11.Controls.Add(Me.CmbUniMed)
        Me.GroupBox11.Controls.Add(Me.Label12)
        Me.GroupBox11.Controls.Add(Me.TxtGrados)
        Me.GroupBox11.Controls.Add(Me.ChkPesable)
        Me.GroupBox11.Controls.Add(Me.Label13)
        Me.GroupBox11.Location = New System.Drawing.Point(304, 62)
        Me.GroupBox11.Name = "GroupBox11"
        Me.GroupBox11.Size = New System.Drawing.Size(240, 67)
        Me.GroupBox11.TabIndex = 27
        Me.GroupBox11.TabStop = false
        '
        'Label12
        '
        Me.Label12.AutoSize = true
        Me.Label12.Location = New System.Drawing.Point(9, 12)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(79, 13)
        Me.Label12.TabIndex = 0
        Me.Label12.Text = "Unidad Medida"
        '
        'TxtGrados
        '
        Me.TxtGrados.Location = New System.Drawing.Point(95, 33)
        Me.TxtGrados.Margin = New System.Windows.Forms.Padding(1)
        Me.TxtGrados.Name = "TxtGrados"
        Me.TxtGrados.Size = New System.Drawing.Size(86, 20)
        Me.TxtGrados.TabIndex = 3
        Me.TxtGrados.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'ChkPesable
        '
        Me.ChkPesable.AutoSize = true
        Me.ChkPesable.Location = New System.Drawing.Point(170, 10)
        Me.ChkPesable.Name = "ChkPesable"
        Me.ChkPesable.Size = New System.Drawing.Size(64, 17)
        Me.ChkPesable.TabIndex = 4
        Me.ChkPesable.Text = "Pesable"
        Me.ChkPesable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ChkPesable.UseVisualStyleBackColor = true
        '
        'Label13
        '
        Me.Label13.AutoSize = true
        Me.Label13.Location = New System.Drawing.Point(9, 34)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(41, 13)
        Me.Label13.TabIndex = 1
        Me.Label13.Text = "Grados"
        '
        'GroupBox10
        '
        Me.GroupBox10.Controls.Add(Me.TxtTipoEnvase)
        Me.GroupBox10.Controls.Add(Me.TxtCantidadxEnvase)
        Me.GroupBox10.Controls.Add(Me.Label10)
        Me.GroupBox10.Controls.Add(Me.Label11)
        Me.GroupBox10.Location = New System.Drawing.Point(304, 3)
        Me.GroupBox10.Name = "GroupBox10"
        Me.GroupBox10.Size = New System.Drawing.Size(240, 55)
        Me.GroupBox10.TabIndex = 26
        Me.GroupBox10.TabStop = false
        '
        'TxtTipoEnvase
        '
        Me.TxtTipoEnvase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.TxtTipoEnvase.FormattingEnabled = true
        Me.TxtTipoEnvase.Location = New System.Drawing.Point(12, 28)
        Me.TxtTipoEnvase.Name = "TxtTipoEnvase"
        Me.TxtTipoEnvase.Size = New System.Drawing.Size(96, 21)
        Me.TxtTipoEnvase.TabIndex = 4
        '
        'TxtCantidadxEnvase
        '
        Me.TxtCantidadxEnvase.Location = New System.Drawing.Point(134, 29)
        Me.TxtCantidadxEnvase.Name = "TxtCantidadxEnvase"
        Me.TxtCantidadxEnvase.Size = New System.Drawing.Size(89, 20)
        Me.TxtCantidadxEnvase.TabIndex = 3
        Me.TxtCantidadxEnvase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label10
        '
        Me.Label10.AutoSize = true
        Me.Label10.Location = New System.Drawing.Point(9, 12)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(74, 13)
        Me.Label10.TabIndex = 0
        Me.Label10.Text = "Tipo Envase *"
        '
        'Label11
        '
        Me.Label11.AutoSize = true
        Me.Label11.Location = New System.Drawing.Point(131, 12)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(103, 13)
        Me.Label11.TabIndex = 1
        Me.Label11.Text = "Cantidad x Envase *"
        '
        'GroupBox9
        '
        Me.GroupBox9.Controls.Add(Me.TxtDescuento)
        Me.GroupBox9.Controls.Add(Me.Label17)
        Me.GroupBox9.Controls.Add(Me.TxtCosto)
        Me.GroupBox9.Controls.Add(Me.Label18)
        Me.GroupBox9.Location = New System.Drawing.Point(561, 7)
        Me.GroupBox9.Name = "GroupBox9"
        Me.GroupBox9.Size = New System.Drawing.Size(117, 116)
        Me.GroupBox9.TabIndex = 25
        Me.GroupBox9.TabStop = false
        '
        'TxtDescuento
        '
        Me.TxtDescuento.Location = New System.Drawing.Point(12, 83)
        Me.TxtDescuento.Name = "TxtDescuento"
        Me.TxtDescuento.Size = New System.Drawing.Size(86, 20)
        Me.TxtDescuento.TabIndex = 17
        Me.TxtDescuento.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label17
        '
        Me.Label17.AutoSize = true
        Me.Label17.Location = New System.Drawing.Point(12, 16)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(34, 13)
        Me.Label17.TabIndex = 14
        Me.Label17.Text = "Costo"
        '
        'TxtCosto
        '
        Me.TxtCosto.Location = New System.Drawing.Point(12, 39)
        Me.TxtCosto.Name = "TxtCosto"
        Me.TxtCosto.Size = New System.Drawing.Size(86, 20)
        Me.TxtCosto.TabIndex = 15
        Me.TxtCosto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label18
        '
        Me.Label18.AutoSize = true
        Me.Label18.Location = New System.Drawing.Point(12, 66)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(70, 13)
        Me.Label18.TabIndex = 16
        Me.Label18.Text = "% Descuento"
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel4.Controls.Add(Me.BtnLimpiarCampos)
        Me.Panel4.Controls.Add(Me.BtnConfirmarCambios)
        Me.Panel4.Location = New System.Drawing.Point(0, 333)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(699, 37)
        Me.Panel4.TabIndex = 24
        '
        'BtnLimpiarCampos
        '
        Me.BtnLimpiarCampos.Location = New System.Drawing.Point(121, 6)
        Me.BtnLimpiarCampos.Name = "BtnLimpiarCampos"
        Me.BtnLimpiarCampos.Size = New System.Drawing.Size(100, 26)
        Me.BtnLimpiarCampos.TabIndex = 6
        Me.BtnLimpiarCampos.Text = "Limpiar"
        Me.BtnLimpiarCampos.UseVisualStyleBackColor = true
        '
        'BtnConfirmarCambios
        '
        Me.BtnConfirmarCambios.BackColor = System.Drawing.SystemColors.ControlLight
        Me.BtnConfirmarCambios.Location = New System.Drawing.Point(6, 6)
        Me.BtnConfirmarCambios.Name = "BtnConfirmarCambios"
        Me.BtnConfirmarCambios.Size = New System.Drawing.Size(110, 26)
        Me.BtnConfirmarCambios.TabIndex = 5
        Me.BtnConfirmarCambios.Text = "Guardar"
        Me.BtnConfirmarCambios.UseVisualStyleBackColor = false
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.ChkPromocion)
        Me.GroupBox5.Controls.Add(Me.ChkCompuesto)
        Me.GroupBox5.Controls.Add(Me.ChkEditaPrecio)
        Me.GroupBox5.Controls.Add(Me.ChkActivo)
        Me.GroupBox5.Controls.Add(Me.ChkEnComanda)
        Me.GroupBox5.Controls.Add(Me.ChkBotonRapido)
        Me.GroupBox5.Location = New System.Drawing.Point(423, 134)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(255, 115)
        Me.GroupBox5.TabIndex = 19
        Me.GroupBox5.TabStop = false
        Me.GroupBox5.Text = "Configuraciones"
        '
        'ChkPromocion
        '
        Me.ChkPromocion.AutoSize = true
        Me.ChkPromocion.Location = New System.Drawing.Point(129, 40)
        Me.ChkPromocion.Name = "ChkPromocion"
        Me.ChkPromocion.Size = New System.Drawing.Size(117, 17)
        Me.ChkPromocion.TabIndex = 22
        Me.ChkPromocion.Text = "Ingrediente Receta"
        Me.ChkPromocion.UseVisualStyleBackColor = true
        '
        'ChkCompuesto
        '
        Me.ChkCompuesto.AutoSize = true
        Me.ChkCompuesto.Enabled = false
        Me.ChkCompuesto.Location = New System.Drawing.Point(129, 18)
        Me.ChkCompuesto.Name = "ChkCompuesto"
        Me.ChkCompuesto.Size = New System.Drawing.Size(76, 17)
        Me.ChkCompuesto.TabIndex = 21
        Me.ChkCompuesto.Text = "Es Receta"
        Me.ChkCompuesto.UseVisualStyleBackColor = true
        '
        'ChkEditaPrecio
        '
        Me.ChkEditaPrecio.AutoSize = true
        Me.ChkEditaPrecio.Location = New System.Drawing.Point(11, 18)
        Me.ChkEditaPrecio.Name = "ChkEditaPrecio"
        Me.ChkEditaPrecio.Size = New System.Drawing.Size(83, 17)
        Me.ChkEditaPrecio.TabIndex = 20
        Me.ChkEditaPrecio.Text = "Edita Precio"
        Me.ChkEditaPrecio.UseVisualStyleBackColor = true
        '
        'ChkActivo
        '
        Me.ChkActivo.AutoSize = true
        Me.ChkActivo.Location = New System.Drawing.Point(11, 84)
        Me.ChkActivo.Name = "ChkActivo"
        Me.ChkActivo.Size = New System.Drawing.Size(56, 17)
        Me.ChkActivo.TabIndex = 5
        Me.ChkActivo.Text = "Activo"
        Me.ChkActivo.UseVisualStyleBackColor = true
        '
        'ChkEnComanda
        '
        Me.ChkEnComanda.AutoSize = true
        Me.ChkEnComanda.Location = New System.Drawing.Point(11, 41)
        Me.ChkEnComanda.Name = "ChkEnComanda"
        Me.ChkEnComanda.Size = New System.Drawing.Size(87, 17)
        Me.ChkEnComanda.TabIndex = 4
        Me.ChkEnComanda.Text = "En Comanda"
        Me.ChkEnComanda.UseVisualStyleBackColor = true
        '
        'ChkBotonRapido
        '
        Me.ChkBotonRapido.AutoSize = true
        Me.ChkBotonRapido.Location = New System.Drawing.Point(11, 62)
        Me.ChkBotonRapido.Name = "ChkBotonRapido"
        Me.ChkBotonRapido.Size = New System.Drawing.Size(109, 17)
        Me.ChkBotonRapido.TabIndex = 2
        Me.ChkBotonRapido.Text = "Botón rápido (BT)"
        Me.ChkBotonRapido.UseVisualStyleBackColor = true
        '
        'CmbDepartamentos
        '
        Me.CmbDepartamentos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDepartamentos.FormattingEnabled = true
        Me.CmbDepartamentos.Location = New System.Drawing.Point(14, 99)
        Me.CmbDepartamentos.Name = "CmbDepartamentos"
        Me.CmbDepartamentos.Size = New System.Drawing.Size(280, 21)
        Me.CmbDepartamentos.TabIndex = 7
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(14, 83)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(86, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Departamentos *"
        '
        'TxtDescripcion
        '
        Me.TxtDescripcion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtDescripcion.Location = New System.Drawing.Point(14, 61)
        Me.TxtDescripcion.Name = "TxtDescripcion"
        Me.TxtDescripcion.Size = New System.Drawing.Size(280, 20)
        Me.TxtDescripcion.TabIndex = 5
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(14, 45)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Descripción *"
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.ChkExento)
        Me.GroupBox4.Controls.Add(Me.CmbImpto3)
        Me.GroupBox4.Controls.Add(Me.CmbImpto2)
        Me.GroupBox4.Controls.Add(Me.CmbImpto1)
        Me.GroupBox4.Controls.Add(Me.LblImptoTitulo_3)
        Me.GroupBox4.Controls.Add(Me.LblImptoTitulo_2)
        Me.GroupBox4.Controls.Add(Me.LblImptoTitulo_1)
        Me.GroupBox4.Location = New System.Drawing.Point(304, 258)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(374, 69)
        Me.GroupBox4.TabIndex = 18
        Me.GroupBox4.TabStop = false
        Me.GroupBox4.Text = "Impuestos"
        '
        'ChkExento
        '
        Me.ChkExento.AutoSize = true
        Me.ChkExento.Location = New System.Drawing.Point(10, 30)
        Me.ChkExento.Name = "ChkExento"
        Me.ChkExento.Size = New System.Drawing.Size(59, 17)
        Me.ChkExento.TabIndex = 23
        Me.ChkExento.Text = "Exento"
        Me.ChkExento.UseVisualStyleBackColor = true
        '
        'CmbImpto3
        '
        Me.CmbImpto3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpto3.FormattingEnabled = true
        Me.CmbImpto3.Location = New System.Drawing.Point(288, 28)
        Me.CmbImpto3.Name = "CmbImpto3"
        Me.CmbImpto3.Size = New System.Drawing.Size(80, 21)
        Me.CmbImpto3.TabIndex = 22
        '
        'CmbImpto2
        '
        Me.CmbImpto2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpto2.FormattingEnabled = true
        Me.CmbImpto2.Location = New System.Drawing.Point(184, 28)
        Me.CmbImpto2.Name = "CmbImpto2"
        Me.CmbImpto2.Size = New System.Drawing.Size(80, 21)
        Me.CmbImpto2.TabIndex = 22
        '
        'CmbImpto1
        '
        Me.CmbImpto1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbImpto1.FormattingEnabled = true
        Me.CmbImpto1.Location = New System.Drawing.Point(75, 28)
        Me.CmbImpto1.Name = "CmbImpto1"
        Me.CmbImpto1.Size = New System.Drawing.Size(80, 21)
        Me.CmbImpto1.TabIndex = 21
        '
        'LblImptoTitulo_3
        '
        Me.LblImptoTitulo_3.AutoSize = true
        Me.LblImptoTitulo_3.Location = New System.Drawing.Point(287, 12)
        Me.LblImptoTitulo_3.Name = "LblImptoTitulo_3"
        Me.LblImptoTitulo_3.Size = New System.Drawing.Size(81, 13)
        Me.LblImptoTitulo_3.TabIndex = 20
        Me.LblImptoTitulo_3.Text = "Código Impto. 3"
        '
        'LblImptoTitulo_2
        '
        Me.LblImptoTitulo_2.AutoSize = true
        Me.LblImptoTitulo_2.Location = New System.Drawing.Point(183, 12)
        Me.LblImptoTitulo_2.Name = "LblImptoTitulo_2"
        Me.LblImptoTitulo_2.Size = New System.Drawing.Size(81, 13)
        Me.LblImptoTitulo_2.TabIndex = 19
        Me.LblImptoTitulo_2.Text = "Código Impto. 2"
        '
        'LblImptoTitulo_1
        '
        Me.LblImptoTitulo_1.AutoSize = true
        Me.LblImptoTitulo_1.Location = New System.Drawing.Point(74, 12)
        Me.LblImptoTitulo_1.Name = "LblImptoTitulo_1"
        Me.LblImptoTitulo_1.Size = New System.Drawing.Size(24, 13)
        Me.LblImptoTitulo_1.TabIndex = 0
        Me.LblImptoTitulo_1.Text = "IVA"
        '
        'BtnIrListado
        '
        Me.BtnIrListado.Location = New System.Drawing.Point(145, 22)
        Me.BtnIrListado.Name = "BtnIrListado"
        Me.BtnIrListado.Size = New System.Drawing.Size(34, 21)
        Me.BtnIrListado.TabIndex = 2
        Me.BtnIrListado.Text = "..."
        Me.BtnIrListado.UseVisualStyleBackColor = true
        Me.BtnIrListado.Visible = false
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(14, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(83, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Código Interno *"
        '
        'TxtCodigo
        '
        Me.TxtCodigo.Location = New System.Drawing.Point(14, 23)
        Me.TxtCodigo.Name = "TxtCodigo"
        Me.TxtCodigo.Size = New System.Drawing.Size(127, 20)
        Me.TxtCodigo.TabIndex = 1
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.TxtPrecioMayorista)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.TxtPrecioDistribuidor)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.TxtPrecioVenta)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Location = New System.Drawing.Point(14, 124)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(126, 149)
        Me.GroupBox1.TabIndex = 9
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Precios Públicos"
        '
        'TxtPrecioMayorista
        '
        Me.TxtPrecioMayorista.Location = New System.Drawing.Point(21, 110)
        Me.TxtPrecioMayorista.Name = "TxtPrecioMayorista"
        Me.TxtPrecioMayorista.Size = New System.Drawing.Size(92, 20)
        Me.TxtPrecioMayorista.TabIndex = 5
        Me.TxtPrecioMayorista.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(21, 94)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(85, 13)
        Me.Label6.TabIndex = 4
        Me.Label6.Text = "Precio Mayorista"
        '
        'TxtPrecioDistribuidor
        '
        Me.TxtPrecioDistribuidor.Location = New System.Drawing.Point(21, 71)
        Me.TxtPrecioDistribuidor.Name = "TxtPrecioDistribuidor"
        Me.TxtPrecioDistribuidor.Size = New System.Drawing.Size(92, 20)
        Me.TxtPrecioDistribuidor.TabIndex = 3
        Me.TxtPrecioDistribuidor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(21, 55)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(92, 13)
        Me.Label5.TabIndex = 2
        Me.Label5.Text = "Precio Distribuidor"
        '
        'TxtPrecioVenta
        '
        Me.TxtPrecioVenta.Location = New System.Drawing.Point(21, 33)
        Me.TxtPrecioVenta.Name = "TxtPrecioVenta"
        Me.TxtPrecioVenta.Size = New System.Drawing.Size(92, 20)
        Me.TxtPrecioVenta.TabIndex = 1
        Me.TxtPrecioVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(21, 17)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 13)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Precio Venta *"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.TxtCritico)
        Me.GroupBox3.Controls.Add(Me.Label16)
        Me.GroupBox3.Controls.Add(Me.TxtTeorico)
        Me.GroupBox3.Controls.Add(Me.Label15)
        Me.GroupBox3.Controls.Add(Me.ChkSeleccion)
        Me.GroupBox3.Controls.Add(Me.TxtInicial)
        Me.GroupBox3.Controls.Add(Me.Label14)
        Me.GroupBox3.Location = New System.Drawing.Point(305, 134)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(112, 115)
        Me.GroupBox3.TabIndex = 13
        Me.GroupBox3.TabStop = false
        Me.GroupBox3.Text = "Inventario"
        '
        'TxtCritico
        '
        Me.TxtCritico.Location = New System.Drawing.Point(50, 88)
        Me.TxtCritico.Name = "TxtCritico"
        Me.TxtCritico.Size = New System.Drawing.Size(49, 20)
        Me.TxtCritico.TabIndex = 7
        Me.TxtCritico.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label16
        '
        Me.Label16.AutoSize = true
        Me.Label16.Location = New System.Drawing.Point(5, 90)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(38, 13)
        Me.Label16.TabIndex = 6
        Me.Label16.Text = "Crítico"
        '
        'TxtTeorico
        '
        Me.TxtTeorico.Location = New System.Drawing.Point(50, 62)
        Me.TxtTeorico.Name = "TxtTeorico"
        Me.TxtTeorico.Size = New System.Drawing.Size(49, 20)
        Me.TxtTeorico.TabIndex = 5
        Me.TxtTeorico.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label15
        '
        Me.Label15.AutoSize = true
        Me.Label15.Location = New System.Drawing.Point(5, 65)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(43, 13)
        Me.Label15.TabIndex = 4
        Me.Label15.Text = "Teórico"
        '
        'ChkSeleccion
        '
        Me.ChkSeleccion.AutoSize = true
        Me.ChkSeleccion.Location = New System.Drawing.Point(9, 18)
        Me.ChkSeleccion.Name = "ChkSeleccion"
        Me.ChkSeleccion.Size = New System.Drawing.Size(73, 17)
        Me.ChkSeleccion.TabIndex = 1
        Me.ChkSeleccion.Text = "Selección"
        Me.ChkSeleccion.UseVisualStyleBackColor = true
        '
        'TxtInicial
        '
        Me.TxtInicial.Location = New System.Drawing.Point(50, 37)
        Me.TxtInicial.Name = "TxtInicial"
        Me.TxtInicial.Size = New System.Drawing.Size(49, 20)
        Me.TxtInicial.TabIndex = 3
        Me.TxtInicial.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label14
        '
        Me.Label14.AutoSize = true
        Me.Label14.Location = New System.Drawing.Point(5, 40)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(34, 13)
        Me.Label14.TabIndex = 2
        Me.Label14.Text = "Inicial"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.TxtUnitMayorista)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Controls.Add(Me.TxtUnitDistribuidor)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.TxtUnitDeVenta)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Location = New System.Drawing.Point(145, 124)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(148, 149)
        Me.GroupBox2.TabIndex = 10
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Precios Netos"
        '
        'TxtUnitMayorista
        '
        Me.TxtUnitMayorista.Location = New System.Drawing.Point(23, 110)
        Me.TxtUnitMayorista.Name = "TxtUnitMayorista"
        Me.TxtUnitMayorista.Size = New System.Drawing.Size(92, 20)
        Me.TxtUnitMayorista.TabIndex = 11
        Me.TxtUnitMayorista.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(23, 94)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(77, 13)
        Me.Label7.TabIndex = 10
        Me.Label7.Text = "Unit. Mayorista"
        '
        'TxtUnitDistribuidor
        '
        Me.TxtUnitDistribuidor.Location = New System.Drawing.Point(23, 71)
        Me.TxtUnitDistribuidor.Name = "TxtUnitDistribuidor"
        Me.TxtUnitDistribuidor.Size = New System.Drawing.Size(92, 20)
        Me.TxtUnitDistribuidor.TabIndex = 9
        Me.TxtUnitDistribuidor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label8
        '
        Me.Label8.AutoSize = true
        Me.Label8.Location = New System.Drawing.Point(23, 55)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(84, 13)
        Me.Label8.TabIndex = 8
        Me.Label8.Text = "Unit. Distribuidor"
        '
        'TxtUnitDeVenta
        '
        Me.TxtUnitDeVenta.Location = New System.Drawing.Point(23, 33)
        Me.TxtUnitDeVenta.Name = "TxtUnitDeVenta"
        Me.TxtUnitDeVenta.Size = New System.Drawing.Size(92, 20)
        Me.TxtUnitDeVenta.TabIndex = 7
        Me.TxtUnitDeVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label9
        '
        Me.Label9.AutoSize = true
        Me.Label9.Location = New System.Drawing.Point(23, 17)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(77, 13)
        Me.Label9.TabIndex = 6
        Me.Label9.Text = "Unit. De Venta"
        '
        'TabPage3
        '
        Me.TabPage3.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.TabPage3.Controls.Add(Me.BtnCBCancelar)
        Me.TabPage3.Controls.Add(Me.Label30)
        Me.TabPage3.Controls.Add(Me.Panel6)
        Me.TabPage3.Controls.Add(Me.Panel5)
        Me.TabPage3.Controls.Add(Me.BtnCBEliminarCodigo)
        Me.TabPage3.Controls.Add(Me.BtnCBGuardar)
        Me.TabPage3.Controls.Add(Me.DgvCodigosBarra)
        Me.TabPage3.Location = New System.Drawing.Point(4, 34)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(697, 370)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "Códigos de barras"
        '
        'BtnCBCancelar
        '
        Me.BtnCBCancelar.Location = New System.Drawing.Point(3, 287)
        Me.BtnCBCancelar.Name = "BtnCBCancelar"
        Me.BtnCBCancelar.Size = New System.Drawing.Size(92, 26)
        Me.BtnCBCancelar.TabIndex = 13
        Me.BtnCBCancelar.Text = "Cancelar"
        Me.BtnCBCancelar.UseVisualStyleBackColor = true
        '
        'Label30
        '
        Me.Label30.BackColor = System.Drawing.Color.RoyalBlue
        Me.Label30.Font = New System.Drawing.Font("Segoe UI", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label30.ForeColor = System.Drawing.Color.White
        Me.Label30.Location = New System.Drawing.Point(0, 0)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(699, 20)
        Me.Label30.TabIndex = 11
        Me.Label30.Text = "Administrador Códigos de barra"
        '
        'Panel6
        '
        Me.Panel6.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel6.Controls.Add(Me.Label29)
        Me.Panel6.Controls.Add(Me.Label28)
        Me.Panel6.Controls.Add(Me.TxtCBBarraDescripcion)
        Me.Panel6.Controls.Add(Me.TxtCBBarraCodigo)
        Me.Panel6.Location = New System.Drawing.Point(99, 256)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(409, 57)
        Me.Panel6.TabIndex = 10
        '
        'Label29
        '
        Me.Label29.AutoSize = true
        Me.Label29.Location = New System.Drawing.Point(260, 3)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(63, 13)
        Me.Label29.TabIndex = 4
        Me.Label29.Text = "Descripción"
        '
        'Label28
        '
        Me.Label28.AutoSize = true
        Me.Label28.Location = New System.Drawing.Point(54, 3)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(40, 13)
        Me.Label28.TabIndex = 3
        Me.Label28.Text = "Código"
        '
        'TxtCBBarraDescripcion
        '
        Me.TxtCBBarraDescripcion.Location = New System.Drawing.Point(143, 19)
        Me.TxtCBBarraDescripcion.Name = "TxtCBBarraDescripcion"
        Me.TxtCBBarraDescripcion.Size = New System.Drawing.Size(261, 20)
        Me.TxtCBBarraDescripcion.TabIndex = 2
        Me.TxtCBBarraDescripcion.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtCBBarraCodigo
        '
        Me.TxtCBBarraCodigo.Location = New System.Drawing.Point(4, 19)
        Me.TxtCBBarraCodigo.Name = "TxtCBBarraCodigo"
        Me.TxtCBBarraCodigo.Size = New System.Drawing.Size(136, 20)
        Me.TxtCBBarraCodigo.TabIndex = 1
        Me.TxtCBBarraCodigo.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel5
        '
        Me.Panel5.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.Panel5.Controls.Add(Me.Label21)
        Me.Panel5.Controls.Add(Me.Label20)
        Me.Panel5.Controls.Add(Me.LblCBDescripcion)
        Me.Panel5.Controls.Add(Me.LblCBCodArticulo)
        Me.Panel5.Location = New System.Drawing.Point(131, 23)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(567, 30)
        Me.Panel5.TabIndex = 9
        '
        'Label21
        '
        Me.Label21.AutoSize = true
        Me.Label21.Location = New System.Drawing.Point(218, 8)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(63, 13)
        Me.Label21.TabIndex = 10
        Me.Label21.Text = "Descripción"
        '
        'Label20
        '
        Me.Label20.AutoSize = true
        Me.Label20.Location = New System.Drawing.Point(22, 8)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(86, 13)
        Me.Label20.TabIndex = 9
        Me.Label20.Text = "Código Producto"
        '
        'LblCBDescripcion
        '
        Me.LblCBDescripcion.BackColor = System.Drawing.SystemColors.Control
        Me.LblCBDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblCBDescripcion.Location = New System.Drawing.Point(282, 4)
        Me.LblCBDescripcion.Name = "LblCBDescripcion"
        Me.LblCBDescripcion.Size = New System.Drawing.Size(280, 20)
        Me.LblCBDescripcion.TabIndex = 8
        Me.LblCBDescripcion.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblCBCodArticulo
        '
        Me.LblCBCodArticulo.BackColor = System.Drawing.SystemColors.Control
        Me.LblCBCodArticulo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblCBCodArticulo.Location = New System.Drawing.Point(111, 4)
        Me.LblCBCodArticulo.Name = "LblCBCodArticulo"
        Me.LblCBCodArticulo.Size = New System.Drawing.Size(101, 20)
        Me.LblCBCodArticulo.TabIndex = 7
        Me.LblCBCodArticulo.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'BtnCBEliminarCodigo
        '
        Me.BtnCBEliminarCodigo.Location = New System.Drawing.Point(512, 256)
        Me.BtnCBEliminarCodigo.Name = "BtnCBEliminarCodigo"
        Me.BtnCBEliminarCodigo.Size = New System.Drawing.Size(81, 39)
        Me.BtnCBEliminarCodigo.TabIndex = 6
        Me.BtnCBEliminarCodigo.Text = "Elininar Código"
        Me.BtnCBEliminarCodigo.UseVisualStyleBackColor = true
        '
        'BtnCBGuardar
        '
        Me.BtnCBGuardar.Location = New System.Drawing.Point(3, 256)
        Me.BtnCBGuardar.Name = "BtnCBGuardar"
        Me.BtnCBGuardar.Size = New System.Drawing.Size(92, 26)
        Me.BtnCBGuardar.TabIndex = 4
        Me.BtnCBGuardar.Text = "Guardar Cambios"
        Me.BtnCBGuardar.UseVisualStyleBackColor = true
        '
        'DgvCodigosBarra
        '
        Me.DgvCodigosBarra.AllowUserToAddRows = false
        Me.DgvCodigosBarra.AllowUserToDeleteRows = false
        Me.DgvCodigosBarra.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvCodigosBarra.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.codigo, Me.descripcion})
        Me.DgvCodigosBarra.Location = New System.Drawing.Point(5, 58)
        Me.DgvCodigosBarra.Name = "DgvCodigosBarra"
        Me.DgvCodigosBarra.ReadOnly = true
        Me.DgvCodigosBarra.RowHeadersVisible = false
        Me.DgvCodigosBarra.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvCodigosBarra.Size = New System.Drawing.Size(588, 192)
        Me.DgvCodigosBarra.TabIndex = 0
        '
        'codigo
        '
        Me.codigo.Frozen = true
        Me.codigo.HeaderText = "Código"
        Me.codigo.Name = "codigo"
        Me.codigo.ReadOnly = true
        Me.codigo.Width = 240
        '
        'descripcion
        '
        Me.descripcion.Frozen = true
        Me.descripcion.HeaderText = "Descripción"
        Me.descripcion.Name = "descripcion"
        Me.descripcion.ReadOnly = true
        Me.descripcion.Width = 450
        '
        'TabPage1
        '
        Me.TabPage1.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.TabPage1.Controls.Add(Me.Panel8)
        Me.TabPage1.Controls.Add(Me.Panel7)
        Me.TabPage1.Controls.Add(Me.GroupBox8)
        Me.TabPage1.Controls.Add(Me.GroupBox7)
        Me.TabPage1.Controls.Add(Me.GroupBox6)
        Me.TabPage1.Location = New System.Drawing.Point(4, 34)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(697, 370)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Cálculo precios"
        '
        'Panel8
        '
        Me.Panel8.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel8.Controls.Add(Me.BtnPreciosGuardar)
        Me.Panel8.Location = New System.Drawing.Point(0, 335)
        Me.Panel8.Name = "Panel8"
        Me.Panel8.Size = New System.Drawing.Size(699, 37)
        Me.Panel8.TabIndex = 25
        '
        'BtnPreciosGuardar
        '
        Me.BtnPreciosGuardar.BackColor = System.Drawing.SystemColors.ControlLight
        Me.BtnPreciosGuardar.Location = New System.Drawing.Point(9, 6)
        Me.BtnPreciosGuardar.Name = "BtnPreciosGuardar"
        Me.BtnPreciosGuardar.Size = New System.Drawing.Size(110, 26)
        Me.BtnPreciosGuardar.TabIndex = 5
        Me.BtnPreciosGuardar.Text = "Guardar"
        Me.BtnPreciosGuardar.UseVisualStyleBackColor = false
        '
        'Panel7
        '
        Me.Panel7.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.Panel7.Controls.Add(Me.LblMargen)
        Me.Panel7.Controls.Add(Me.Label22)
        Me.Panel7.Controls.Add(Me.Label23)
        Me.Panel7.Controls.Add(Me.Label24)
        Me.Panel7.Controls.Add(Me.LblDepartamento)
        Me.Panel7.Controls.Add(Me.Label25)
        Me.Panel7.Controls.Add(Me.LblCodigo)
        Me.Panel7.Controls.Add(Me.LblDescripcion)
        Me.Panel7.Location = New System.Drawing.Point(0, 0)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(699, 42)
        Me.Panel7.TabIndex = 14
        '
        'LblMargen
        '
        Me.LblMargen.BackColor = System.Drawing.SystemColors.Control
        Me.LblMargen.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblMargen.Location = New System.Drawing.Point(629, 10)
        Me.LblMargen.Name = "LblMargen"
        Me.LblMargen.Size = New System.Drawing.Size(51, 20)
        Me.LblMargen.TabIndex = 11
        Me.LblMargen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label22
        '
        Me.Label22.AutoSize = true
        Me.Label22.Location = New System.Drawing.Point(5, 13)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(40, 13)
        Me.Label22.TabIndex = 0
        Me.Label22.Text = "Código"
        '
        'Label23
        '
        Me.Label23.AutoSize = true
        Me.Label23.Location = New System.Drawing.Point(107, 13)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(63, 13)
        Me.Label23.TabIndex = 1
        Me.Label23.Text = "Descripción"
        '
        'Label24
        '
        Me.Label24.AutoSize = true
        Me.Label24.Location = New System.Drawing.Point(404, 13)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(74, 13)
        Me.Label24.TabIndex = 2
        Me.Label24.Text = "Departamento"
        '
        'LblDepartamento
        '
        Me.LblDepartamento.BackColor = System.Drawing.SystemColors.Control
        Me.LblDepartamento.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblDepartamento.Location = New System.Drawing.Point(480, 10)
        Me.LblDepartamento.Name = "LblDepartamento"
        Me.LblDepartamento.Size = New System.Drawing.Size(86, 20)
        Me.LblDepartamento.TabIndex = 10
        Me.LblDepartamento.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label25
        '
        Me.Label25.AutoSize = true
        Me.Label25.Location = New System.Drawing.Point(583, 13)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(43, 13)
        Me.Label25.TabIndex = 3
        Me.Label25.Text = "Margen"
        '
        'LblCodigo
        '
        Me.LblCodigo.BackColor = System.Drawing.SystemColors.Control
        Me.LblCodigo.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblCodigo.Location = New System.Drawing.Point(48, 10)
        Me.LblCodigo.Name = "LblCodigo"
        Me.LblCodigo.Size = New System.Drawing.Size(53, 20)
        Me.LblCodigo.TabIndex = 9
        Me.LblCodigo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblDescripcion
        '
        Me.LblDescripcion.BackColor = System.Drawing.SystemColors.Control
        Me.LblDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblDescripcion.Location = New System.Drawing.Point(168, 10)
        Me.LblDescripcion.Name = "LblDescripcion"
        Me.LblDescripcion.Size = New System.Drawing.Size(231, 20)
        Me.LblDescripcion.TabIndex = 4
        Me.LblDescripcion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'GroupBox8
        '
        Me.GroupBox8.Controls.Add(Me.TxtPrecioPublico)
        Me.GroupBox8.Controls.Add(Me.LblNetoMayorista)
        Me.GroupBox8.Controls.Add(Me.Label80)
        Me.GroupBox8.Controls.Add(Me.LblNetoDistribuidor)
        Me.GroupBox8.Controls.Add(Me.Label78)
        Me.GroupBox8.Controls.Add(Me.LblNetoPublico)
        Me.GroupBox8.Controls.Add(Me.Label76)
        Me.GroupBox8.Controls.Add(Me.Label74)
        Me.GroupBox8.Controls.Add(Me.LblMargenRealPorcentaje)
        Me.GroupBox8.Controls.Add(Me.LblMargenRealMonto)
        Me.GroupBox8.Controls.Add(Me.Label72)
        Me.GroupBox8.Controls.Add(Me.LblPrecioSugerido)
        Me.GroupBox8.Controls.Add(Me.Label69)
        Me.GroupBox8.Controls.Add(Me.LblPrecio)
        Me.GroupBox8.Controls.Add(Me.Label67)
        Me.GroupBox8.Controls.Add(Me.LblIvaPtje)
        Me.GroupBox8.Controls.Add(Me.LblIvaMonto)
        Me.GroupBox8.Controls.Add(Me.Label65)
        Me.GroupBox8.Controls.Add(Me.LblMargenPorcentaje)
        Me.GroupBox8.Controls.Add(Me.LblMargenMonto)
        Me.GroupBox8.Controls.Add(Me.Label61)
        Me.GroupBox8.Controls.Add(Me.LblParametro)
        Me.GroupBox8.Controls.Add(Me.Label59)
        Me.GroupBox8.Controls.Add(Me.LblTotalCostoNeto)
        Me.GroupBox8.Controls.Add(Me.Label57)
        Me.GroupBox8.Location = New System.Drawing.Point(459, 48)
        Me.GroupBox8.Name = "GroupBox8"
        Me.GroupBox8.Size = New System.Drawing.Size(229, 274)
        Me.GroupBox8.TabIndex = 13
        Me.GroupBox8.TabStop = false
        Me.GroupBox8.Text = "Total"
        '
        'TxtPrecioPublico
        '
        Me.TxtPrecioPublico.Location = New System.Drawing.Point(138, 158)
        Me.TxtPrecioPublico.Name = "TxtPrecioPublico"
        Me.TxtPrecioPublico.Size = New System.Drawing.Size(86, 20)
        Me.TxtPrecioPublico.TabIndex = 18
        Me.TxtPrecioPublico.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'LblNetoMayorista
        '
        Me.LblNetoMayorista.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblNetoMayorista.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblNetoMayorista.Location = New System.Drawing.Point(138, 218)
        Me.LblNetoMayorista.Name = "LblNetoMayorista"
        Me.LblNetoMayorista.Size = New System.Drawing.Size(86, 20)
        Me.LblNetoMayorista.TabIndex = 35
        Me.LblNetoMayorista.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label80
        '
        Me.Label80.AutoSize = true
        Me.Label80.Location = New System.Drawing.Point(5, 224)
        Me.Label80.Name = "Label80"
        Me.Label80.Size = New System.Drawing.Size(78, 13)
        Me.Label80.TabIndex = 34
        Me.Label80.Text = "Neto Mayorista"
        '
        'LblNetoDistribuidor
        '
        Me.LblNetoDistribuidor.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblNetoDistribuidor.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblNetoDistribuidor.Location = New System.Drawing.Point(138, 198)
        Me.LblNetoDistribuidor.Name = "LblNetoDistribuidor"
        Me.LblNetoDistribuidor.Size = New System.Drawing.Size(86, 20)
        Me.LblNetoDistribuidor.TabIndex = 33
        Me.LblNetoDistribuidor.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label78
        '
        Me.Label78.AutoSize = true
        Me.Label78.Location = New System.Drawing.Point(5, 205)
        Me.Label78.Name = "Label78"
        Me.Label78.Size = New System.Drawing.Size(85, 13)
        Me.Label78.TabIndex = 32
        Me.Label78.Text = "Neto Distribuidor"
        '
        'LblNetoPublico
        '
        Me.LblNetoPublico.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblNetoPublico.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblNetoPublico.Location = New System.Drawing.Point(138, 178)
        Me.LblNetoPublico.Name = "LblNetoPublico"
        Me.LblNetoPublico.Size = New System.Drawing.Size(86, 20)
        Me.LblNetoPublico.TabIndex = 31
        Me.LblNetoPublico.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label76
        '
        Me.Label76.AutoSize = true
        Me.Label76.Location = New System.Drawing.Point(5, 185)
        Me.Label76.Name = "Label76"
        Me.Label76.Size = New System.Drawing.Size(68, 13)
        Me.Label76.TabIndex = 30
        Me.Label76.Text = "Neto Público"
        '
        'Label74
        '
        Me.Label74.AutoSize = true
        Me.Label74.Location = New System.Drawing.Point(5, 165)
        Me.Label74.Name = "Label74"
        Me.Label74.Size = New System.Drawing.Size(75, 13)
        Me.Label74.TabIndex = 28
        Me.Label74.Text = "Precio Público"
        '
        'LblMargenRealPorcentaje
        '
        Me.LblMargenRealPorcentaje.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblMargenRealPorcentaje.Location = New System.Drawing.Point(98, 137)
        Me.LblMargenRealPorcentaje.Name = "LblMargenRealPorcentaje"
        Me.LblMargenRealPorcentaje.Size = New System.Drawing.Size(35, 20)
        Me.LblMargenRealPorcentaje.TabIndex = 27
        '
        'LblMargenRealMonto
        '
        Me.LblMargenRealMonto.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblMargenRealMonto.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblMargenRealMonto.Location = New System.Drawing.Point(138, 137)
        Me.LblMargenRealMonto.Name = "LblMargenRealMonto"
        Me.LblMargenRealMonto.Size = New System.Drawing.Size(86, 20)
        Me.LblMargenRealMonto.TabIndex = 26
        Me.LblMargenRealMonto.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label72
        '
        Me.Label72.AutoSize = true
        Me.Label72.Location = New System.Drawing.Point(5, 144)
        Me.Label72.Name = "Label72"
        Me.Label72.Size = New System.Drawing.Size(68, 13)
        Me.Label72.TabIndex = 25
        Me.Label72.Text = "Márgen Real"
        '
        'LblPrecioSugerido
        '
        Me.LblPrecioSugerido.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.LblPrecioSugerido.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblPrecioSugerido.Location = New System.Drawing.Point(138, 117)
        Me.LblPrecioSugerido.Name = "LblPrecioSugerido"
        Me.LblPrecioSugerido.Size = New System.Drawing.Size(86, 20)
        Me.LblPrecioSugerido.TabIndex = 24
        Me.LblPrecioSugerido.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label69
        '
        Me.Label69.AutoSize = true
        Me.Label69.Location = New System.Drawing.Point(5, 124)
        Me.Label69.Name = "Label69"
        Me.Label69.Size = New System.Drawing.Size(82, 13)
        Me.Label69.TabIndex = 23
        Me.Label69.Text = "Precio Sugerido"
        '
        'LblPrecio
        '
        Me.LblPrecio.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblPrecio.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblPrecio.Location = New System.Drawing.Point(138, 97)
        Me.LblPrecio.Name = "LblPrecio"
        Me.LblPrecio.Size = New System.Drawing.Size(86, 20)
        Me.LblPrecio.TabIndex = 22
        Me.LblPrecio.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label67
        '
        Me.Label67.AutoSize = true
        Me.Label67.Location = New System.Drawing.Point(5, 104)
        Me.Label67.Name = "Label67"
        Me.Label67.Size = New System.Drawing.Size(37, 13)
        Me.Label67.TabIndex = 21
        Me.Label67.Text = "Precio"
        '
        'LblIvaPtje
        '
        Me.LblIvaPtje.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblIvaPtje.Location = New System.Drawing.Point(98, 77)
        Me.LblIvaPtje.Name = "LblIvaPtje"
        Me.LblIvaPtje.Size = New System.Drawing.Size(35, 20)
        Me.LblIvaPtje.TabIndex = 20
        Me.LblIvaPtje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblIvaMonto
        '
        Me.LblIvaMonto.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblIvaMonto.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblIvaMonto.Location = New System.Drawing.Point(138, 77)
        Me.LblIvaMonto.Name = "LblIvaMonto"
        Me.LblIvaMonto.Size = New System.Drawing.Size(86, 20)
        Me.LblIvaMonto.TabIndex = 19
        Me.LblIvaMonto.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label65
        '
        Me.Label65.AutoSize = true
        Me.Label65.Location = New System.Drawing.Point(5, 84)
        Me.Label65.Name = "Label65"
        Me.Label65.Size = New System.Drawing.Size(35, 13)
        Me.Label65.TabIndex = 18
        Me.Label65.Text = "IVA %"
        '
        'LblMargenPorcentaje
        '
        Me.LblMargenPorcentaje.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblMargenPorcentaje.Location = New System.Drawing.Point(98, 57)
        Me.LblMargenPorcentaje.Name = "LblMargenPorcentaje"
        Me.LblMargenPorcentaje.Size = New System.Drawing.Size(35, 20)
        Me.LblMargenPorcentaje.TabIndex = 17
        '
        'LblMargenMonto
        '
        Me.LblMargenMonto.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblMargenMonto.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblMargenMonto.Location = New System.Drawing.Point(138, 57)
        Me.LblMargenMonto.Name = "LblMargenMonto"
        Me.LblMargenMonto.Size = New System.Drawing.Size(86, 20)
        Me.LblMargenMonto.TabIndex = 16
        Me.LblMargenMonto.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label61
        '
        Me.Label61.AutoSize = true
        Me.Label61.Location = New System.Drawing.Point(5, 64)
        Me.Label61.Name = "Label61"
        Me.Label61.Size = New System.Drawing.Size(54, 13)
        Me.Label61.TabIndex = 15
        Me.Label61.Text = "Márgen %"
        '
        'LblParametro
        '
        Me.LblParametro.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblParametro.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblParametro.Location = New System.Drawing.Point(138, 37)
        Me.LblParametro.Name = "LblParametro"
        Me.LblParametro.Size = New System.Drawing.Size(86, 20)
        Me.LblParametro.TabIndex = 14
        Me.LblParametro.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label59
        '
        Me.Label59.AutoSize = true
        Me.Label59.Location = New System.Drawing.Point(5, 44)
        Me.Label59.Name = "Label59"
        Me.Label59.Size = New System.Drawing.Size(55, 13)
        Me.Label59.TabIndex = 13
        Me.Label59.Text = "Parámetro"
        '
        'LblTotalCostoNeto
        '
        Me.LblTotalCostoNeto.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblTotalCostoNeto.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblTotalCostoNeto.Location = New System.Drawing.Point(138, 16)
        Me.LblTotalCostoNeto.Name = "LblTotalCostoNeto"
        Me.LblTotalCostoNeto.Size = New System.Drawing.Size(86, 20)
        Me.LblTotalCostoNeto.TabIndex = 12
        Me.LblTotalCostoNeto.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label57
        '
        Me.Label57.AutoSize = true
        Me.Label57.Location = New System.Drawing.Point(5, 23)
        Me.Label57.Name = "Label57"
        Me.Label57.Size = New System.Drawing.Size(87, 13)
        Me.Label57.TabIndex = 11
        Me.Label57.Text = "Total Costo Neto"
        '
        'GroupBox7
        '
        Me.GroupBox7.Controls.Add(Me.Label55)
        Me.GroupBox7.Controls.Add(Me.Label54)
        Me.GroupBox7.Controls.Add(Me.LblTasaImpt2)
        Me.GroupBox7.Controls.Add(Me.LblMontoImpt2)
        Me.GroupBox7.Controls.Add(Me.LblImptoTitulo2)
        Me.GroupBox7.Location = New System.Drawing.Point(235, 48)
        Me.GroupBox7.Name = "GroupBox7"
        Me.GroupBox7.Size = New System.Drawing.Size(219, 274)
        Me.GroupBox7.TabIndex = 12
        Me.GroupBox7.TabStop = false
        Me.GroupBox7.Text = "Impuestos"
        '
        'Label55
        '
        Me.Label55.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label55.Location = New System.Drawing.Point(122, 16)
        Me.Label55.Name = "Label55"
        Me.Label55.Size = New System.Drawing.Size(86, 20)
        Me.Label55.TabIndex = 17
        Me.Label55.Text = "Monto"
        Me.Label55.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label54
        '
        Me.Label54.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label54.Location = New System.Drawing.Point(81, 16)
        Me.Label54.Name = "Label54"
        Me.Label54.Size = New System.Drawing.Size(35, 20)
        Me.Label54.TabIndex = 16
        Me.Label54.Text = "%"
        Me.Label54.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblTasaImpt2
        '
        Me.LblTasaImpt2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblTasaImpt2.Location = New System.Drawing.Point(81, 43)
        Me.LblTasaImpt2.Name = "LblTasaImpt2"
        Me.LblTasaImpt2.Size = New System.Drawing.Size(35, 20)
        Me.LblTasaImpt2.TabIndex = 14
        Me.LblTasaImpt2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblMontoImpt2
        '
        Me.LblMontoImpt2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblMontoImpt2.Location = New System.Drawing.Point(122, 43)
        Me.LblMontoImpt2.Name = "LblMontoImpt2"
        Me.LblMontoImpt2.Size = New System.Drawing.Size(86, 20)
        Me.LblMontoImpt2.TabIndex = 11
        Me.LblMontoImpt2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblImptoTitulo2
        '
        Me.LblImptoTitulo2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblImptoTitulo2.Location = New System.Drawing.Point(17, 44)
        Me.LblImptoTitulo2.Name = "LblImptoTitulo2"
        Me.LblImptoTitulo2.Size = New System.Drawing.Size(57, 13)
        Me.LblImptoTitulo2.TabIndex = 0
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.TxtPrecioEnvase)
        Me.GroupBox6.Controls.Add(Me.TxtUnidadesEnvase)
        Me.GroupBox6.Controls.Add(Me.BtnCalcular)
        Me.GroupBox6.Controls.Add(Me.TxtFleteMonto)
        Me.GroupBox6.Controls.Add(Me.TxtDctoPtje3)
        Me.GroupBox6.Controls.Add(Me.TxtDctoPtje2)
        Me.GroupBox6.Controls.Add(Me.TxtDctoPtje1)
        Me.GroupBox6.Controls.Add(Me.Label47)
        Me.GroupBox6.Controls.Add(Me.Label48)
        Me.GroupBox6.Controls.Add(Me.LblFleteMontoUnidad)
        Me.GroupBox6.Controls.Add(Me.Label51)
        Me.GroupBox6.Controls.Add(Me.LblDctoMonto3)
        Me.GroupBox6.Controls.Add(Me.Label46)
        Me.GroupBox6.Controls.Add(Me.LblDctoMonto2)
        Me.GroupBox6.Controls.Add(Me.Label43)
        Me.GroupBox6.Controls.Add(Me.Label40)
        Me.GroupBox6.Controls.Add(Me.Label39)
        Me.GroupBox6.Controls.Add(Me.LblDctoMonto1)
        Me.GroupBox6.Controls.Add(Me.Label36)
        Me.GroupBox6.Controls.Add(Me.LblCostoBase)
        Me.GroupBox6.Controls.Add(Me.Label35)
        Me.GroupBox6.Controls.Add(Me.Label27)
        Me.GroupBox6.Controls.Add(Me.Label26)
        Me.GroupBox6.Location = New System.Drawing.Point(0, 48)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(230, 274)
        Me.GroupBox6.TabIndex = 8
        Me.GroupBox6.TabStop = false
        Me.GroupBox6.Text = "Costo Base"
        '
        'TxtPrecioEnvase
        '
        Me.TxtPrecioEnvase.Location = New System.Drawing.Point(133, 24)
        Me.TxtPrecioEnvase.Name = "TxtPrecioEnvase"
        Me.TxtPrecioEnvase.Size = New System.Drawing.Size(86, 20)
        Me.TxtPrecioEnvase.TabIndex = 32
        Me.TxtPrecioEnvase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtUnidadesEnvase
        '
        Me.TxtUnidadesEnvase.Location = New System.Drawing.Point(133, 43)
        Me.TxtUnidadesEnvase.Name = "TxtUnidadesEnvase"
        Me.TxtUnidadesEnvase.Size = New System.Drawing.Size(86, 20)
        Me.TxtUnidadesEnvase.TabIndex = 31
        Me.TxtUnidadesEnvase.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BtnCalcular
        '
        Me.BtnCalcular.Location = New System.Drawing.Point(63, 246)
        Me.BtnCalcular.Name = "BtnCalcular"
        Me.BtnCalcular.Size = New System.Drawing.Size(97, 20)
        Me.BtnCalcular.TabIndex = 30
        Me.BtnCalcular.Text = "Calcular"
        Me.BtnCalcular.UseVisualStyleBackColor = true
        '
        'TxtFleteMonto
        '
        Me.TxtFleteMonto.Location = New System.Drawing.Point(75, 214)
        Me.TxtFleteMonto.Name = "TxtFleteMonto"
        Me.TxtFleteMonto.Size = New System.Drawing.Size(53, 20)
        Me.TxtFleteMonto.TabIndex = 14
        Me.TxtFleteMonto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TxtDctoPtje3
        '
        Me.TxtDctoPtje3.Location = New System.Drawing.Point(97, 158)
        Me.TxtDctoPtje3.Name = "TxtDctoPtje3"
        Me.TxtDctoPtje3.Size = New System.Drawing.Size(31, 20)
        Me.TxtDctoPtje3.TabIndex = 13
        Me.TxtDctoPtje3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TxtDctoPtje2
        '
        Me.TxtDctoPtje2.Location = New System.Drawing.Point(97, 133)
        Me.TxtDctoPtje2.Name = "TxtDctoPtje2"
        Me.TxtDctoPtje2.Size = New System.Drawing.Size(31, 20)
        Me.TxtDctoPtje2.TabIndex = 12
        Me.TxtDctoPtje2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TxtDctoPtje1
        '
        Me.TxtDctoPtje1.Location = New System.Drawing.Point(97, 109)
        Me.TxtDctoPtje1.Name = "TxtDctoPtje1"
        Me.TxtDctoPtje1.Size = New System.Drawing.Size(31, 20)
        Me.TxtDctoPtje1.TabIndex = 12
        Me.TxtDctoPtje1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label47
        '
        Me.Label47.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label47.Location = New System.Drawing.Point(133, 187)
        Me.Label47.Name = "Label47"
        Me.Label47.Size = New System.Drawing.Size(86, 20)
        Me.Label47.TabIndex = 29
        Me.Label47.Text = "Monto Unid."
        Me.Label47.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label48
        '
        Me.Label48.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label48.Location = New System.Drawing.Point(75, 187)
        Me.Label48.Name = "Label48"
        Me.Label48.Size = New System.Drawing.Size(53, 20)
        Me.Label48.TabIndex = 28
        Me.Label48.Text = "Monto"
        Me.Label48.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblFleteMontoUnidad
        '
        Me.LblFleteMontoUnidad.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblFleteMontoUnidad.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblFleteMontoUnidad.Location = New System.Drawing.Point(133, 216)
        Me.LblFleteMontoUnidad.Name = "LblFleteMontoUnidad"
        Me.LblFleteMontoUnidad.Size = New System.Drawing.Size(86, 20)
        Me.LblFleteMontoUnidad.TabIndex = 26
        Me.LblFleteMontoUnidad.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label51
        '
        Me.Label51.AutoSize = true
        Me.Label51.Location = New System.Drawing.Point(17, 217)
        Me.Label51.Name = "Label51"
        Me.Label51.Size = New System.Drawing.Size(30, 13)
        Me.Label51.TabIndex = 25
        Me.Label51.Text = "Flete"
        '
        'LblDctoMonto3
        '
        Me.LblDctoMonto3.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblDctoMonto3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblDctoMonto3.Location = New System.Drawing.Point(133, 158)
        Me.LblDctoMonto3.Name = "LblDctoMonto3"
        Me.LblDctoMonto3.Size = New System.Drawing.Size(86, 20)
        Me.LblDctoMonto3.TabIndex = 23
        Me.LblDctoMonto3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label46
        '
        Me.Label46.AutoSize = true
        Me.Label46.Location = New System.Drawing.Point(17, 160)
        Me.Label46.Name = "Label46"
        Me.Label46.Size = New System.Drawing.Size(69, 13)
        Me.Label46.TabIndex = 22
        Me.Label46.Text = "Desc. 2 Prov"
        '
        'LblDctoMonto2
        '
        Me.LblDctoMonto2.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblDctoMonto2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblDctoMonto2.Location = New System.Drawing.Point(133, 133)
        Me.LblDctoMonto2.Name = "LblDctoMonto2"
        Me.LblDctoMonto2.Size = New System.Drawing.Size(86, 20)
        Me.LblDctoMonto2.TabIndex = 20
        Me.LblDctoMonto2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label43
        '
        Me.Label43.AutoSize = true
        Me.Label43.Location = New System.Drawing.Point(17, 138)
        Me.Label43.Name = "Label43"
        Me.Label43.Size = New System.Drawing.Size(69, 13)
        Me.Label43.TabIndex = 19
        Me.Label43.Text = "Desc. 1 Prov"
        '
        'Label40
        '
        Me.Label40.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label40.Location = New System.Drawing.Point(133, 88)
        Me.Label40.Name = "Label40"
        Me.Label40.Size = New System.Drawing.Size(86, 20)
        Me.Label40.TabIndex = 18
        Me.Label40.Text = "Monto"
        Me.Label40.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label39
        '
        Me.Label39.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Label39.Location = New System.Drawing.Point(97, 88)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(31, 20)
        Me.Label39.TabIndex = 17
        Me.Label39.Text = "%"
        Me.Label39.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblDctoMonto1
        '
        Me.LblDctoMonto1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblDctoMonto1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblDctoMonto1.Location = New System.Drawing.Point(133, 111)
        Me.LblDctoMonto1.Name = "LblDctoMonto1"
        Me.LblDctoMonto1.Size = New System.Drawing.Size(86, 20)
        Me.LblDctoMonto1.TabIndex = 15
        Me.LblDctoMonto1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label36
        '
        Me.Label36.AutoSize = true
        Me.Label36.Location = New System.Drawing.Point(17, 112)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(58, 13)
        Me.Label36.TabIndex = 14
        Me.Label36.Text = "Desc. Item"
        '
        'LblCostoBase
        '
        Me.LblCostoBase.BackColor = System.Drawing.SystemColors.ControlLight
        Me.LblCostoBase.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblCostoBase.Location = New System.Drawing.Point(133, 64)
        Me.LblCostoBase.Name = "LblCostoBase"
        Me.LblCostoBase.Size = New System.Drawing.Size(86, 20)
        Me.LblCostoBase.TabIndex = 13
        Me.LblCostoBase.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label35
        '
        Me.Label35.AutoSize = true
        Me.Label35.Font = New System.Drawing.Font("Segoe UI", 9!, System.Drawing.FontStyle.Bold)
        Me.Label35.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.Label35.Location = New System.Drawing.Point(17, 71)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(67, 15)
        Me.Label35.TabIndex = 12
        Me.Label35.Text = "Costo Base"
        '
        'Label27
        '
        Me.Label27.AutoSize = true
        Me.Label27.Location = New System.Drawing.Point(17, 50)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(91, 13)
        Me.Label27.TabIndex = 1
        Me.Label27.Text = "Unidades Envase"
        '
        'Label26
        '
        Me.Label26.AutoSize = true
        Me.Label26.Location = New System.Drawing.Point(17, 31)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(76, 13)
        Me.Label26.TabIndex = 0
        Me.Label26.Text = "Precio Envase"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(633, 422)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(79, 28)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Cerrar"
        Me.Button1.UseVisualStyleBackColor = true
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.BtnLast)
        Me.Panel1.Controls.Add(Me.BtnNext)
        Me.Panel1.Controls.Add(Me.BtnFirst)
        Me.Panel1.Controls.Add(Me.BtnPrevious)
        Me.Panel1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Panel1.Location = New System.Drawing.Point(256, 422)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(157, 33)
        Me.Panel1.TabIndex = 36
        Me.Panel1.Visible = false
        '
        'CmbUniMed
        '
        Me.CmbUniMed.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbUniMed.FormattingEnabled = true
        Me.CmbUniMed.Location = New System.Drawing.Point(95, 8)
        Me.CmbUniMed.Name = "CmbUniMed"
        Me.CmbUniMed.Size = New System.Drawing.Size(70, 21)
        Me.CmbUniMed.TabIndex = 5
        '
        'BtnLast
        '
        Me.BtnLast.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.BtnLast.BackgroundImage = CType(resources.GetObject("BtnLast.BackgroundImage"),System.Drawing.Image)
        Me.BtnLast.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnLast.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnLast.Location = New System.Drawing.Point(107, 5)
        Me.BtnLast.Name = "BtnLast"
        Me.BtnLast.Size = New System.Drawing.Size(21, 22)
        Me.BtnLast.TabIndex = 13
        Me.BtnLast.UseVisualStyleBackColor = false
        '
        'BtnNext
        '
        Me.BtnNext.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.BtnNext.BackgroundImage = CType(resources.GetObject("BtnNext.BackgroundImage"),System.Drawing.Image)
        Me.BtnNext.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnNext.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnNext.Location = New System.Drawing.Point(81, 5)
        Me.BtnNext.Name = "BtnNext"
        Me.BtnNext.Size = New System.Drawing.Size(21, 22)
        Me.BtnNext.TabIndex = 10
        Me.BtnNext.UseVisualStyleBackColor = false
        '
        'BtnFirst
        '
        Me.BtnFirst.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.BtnFirst.BackgroundImage = CType(resources.GetObject("BtnFirst.BackgroundImage"),System.Drawing.Image)
        Me.BtnFirst.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnFirst.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnFirst.Location = New System.Drawing.Point(27, 5)
        Me.BtnFirst.Name = "BtnFirst"
        Me.BtnFirst.Size = New System.Drawing.Size(21, 22)
        Me.BtnFirst.TabIndex = 12
        Me.BtnFirst.UseVisualStyleBackColor = false
        '
        'BtnPrevious
        '
        Me.BtnPrevious.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.BtnPrevious.BackgroundImage = CType(resources.GetObject("BtnPrevious.BackgroundImage"),System.Drawing.Image)
        Me.BtnPrevious.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnPrevious.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnPrevious.Location = New System.Drawing.Point(54, 5)
        Me.BtnPrevious.Name = "BtnPrevious"
        Me.BtnPrevious.Size = New System.Drawing.Size(21, 22)
        Me.BtnPrevious.TabIndex = 11
        Me.BtnPrevious.UseVisualStyleBackColor = false
        '
        'BtnEditar
        '
        Me.BtnEditar.BackgroundImage = CType(resources.GetObject("BtnEditar.BackgroundImage"),System.Drawing.Image)
        Me.BtnEditar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnEditar.Location = New System.Drawing.Point(202, 22)
        Me.BtnEditar.Name = "BtnEditar"
        Me.BtnEditar.Size = New System.Drawing.Size(89, 21)
        Me.BtnEditar.TabIndex = 36
        Me.BtnEditar.Text = "Editar"
        Me.BtnEditar.UseVisualStyleBackColor = true
        '
        'Productos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(726, 461)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.TabControl1)
        Me.Name = "Productos"
        Me.Text = "Productos"
        Me.TabControl1.ResumeLayout(false)
        Me.TabPage4.ResumeLayout(false)
        Me.TabPage4.PerformLayout
        CType(Me.DgvProductos,System.ComponentModel.ISupportInitialize).EndInit
        Me.TabPage2.ResumeLayout(false)
        Me.TabPage2.PerformLayout
        Me.GroupBox11.ResumeLayout(false)
        Me.GroupBox11.PerformLayout
        Me.GroupBox10.ResumeLayout(false)
        Me.GroupBox10.PerformLayout
        Me.GroupBox9.ResumeLayout(false)
        Me.GroupBox9.PerformLayout
        Me.Panel4.ResumeLayout(false)
        Me.GroupBox5.ResumeLayout(false)
        Me.GroupBox5.PerformLayout
        Me.GroupBox4.ResumeLayout(false)
        Me.GroupBox4.PerformLayout
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox3.ResumeLayout(false)
        Me.GroupBox3.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.TabPage3.ResumeLayout(false)
        Me.Panel6.ResumeLayout(false)
        Me.Panel6.PerformLayout
        Me.Panel5.ResumeLayout(false)
        Me.Panel5.PerformLayout
        CType(Me.DgvCodigosBarra,System.ComponentModel.ISupportInitialize).EndInit
        Me.TabPage1.ResumeLayout(false)
        Me.Panel8.ResumeLayout(false)
        Me.Panel7.ResumeLayout(false)
        Me.Panel7.PerformLayout
        Me.GroupBox8.ResumeLayout(false)
        Me.GroupBox8.PerformLayout
        Me.GroupBox7.ResumeLayout(false)
        Me.GroupBox6.ResumeLayout(false)
        Me.GroupBox6.PerformLayout
        Me.Panel1.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtCodigo As TextBox
    Friend WithEvents BtnIrListado As Button
    Friend WithEvents CmbDepartamentos As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtDescripcion As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtPrecioVenta As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtUnitMayorista As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents TxtUnitDistribuidor As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents TxtUnitDeVenta As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents TxtPrecioMayorista As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents TxtPrecioDistribuidor As TextBox
    Friend WithEvents TxtCantidadxEnvase As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents ChkPesable As CheckBox
    Friend WithEvents TxtGrados As TextBox
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents TxtCritico As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents TxtTeorico As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents TxtInicial As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents ChkSeleccion As CheckBox
    Friend WithEvents TxtDescuento As TextBox
    Friend WithEvents Label18 As Label
    Friend WithEvents TxtCosto As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents LblImptoTitulo_1 As Label
    Friend WithEvents LblImptoTitulo_3 As Label
    Friend WithEvents LblImptoTitulo_2 As Label
    Friend WithEvents CmbImpto3 As ComboBox
    Friend WithEvents CmbImpto2 As ComboBox
    Friend WithEvents CmbImpto1 As ComboBox
    Friend WithEvents ChkEditaPrecio As CheckBox
    Friend WithEvents GroupBox5 As GroupBox
    Friend WithEvents ChkEnComanda As CheckBox
    Friend WithEvents ChkBotonRapido As CheckBox
    Friend WithEvents ChkExento As CheckBox
    Friend WithEvents Label25 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents GroupBox6 As GroupBox
    Friend WithEvents Label27 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents LblMargen As Label
    Friend WithEvents LblDepartamento As Label
    Friend WithEvents LblCodigo As Label
    Friend WithEvents LblDescripcion As Label
    Friend WithEvents Label39 As Label
    Friend WithEvents LblDctoMonto1 As Label
    Friend WithEvents Label36 As Label
    Friend WithEvents LblCostoBase As Label
    Friend WithEvents Label35 As Label
    Friend WithEvents Label47 As Label
    Friend WithEvents Label48 As Label
    Friend WithEvents LblFleteMontoUnidad As Label
    Friend WithEvents Label51 As Label
    Friend WithEvents LblDctoMonto3 As Label
    Friend WithEvents Label46 As Label
    Friend WithEvents LblDctoMonto2 As Label
    Friend WithEvents Label43 As Label
    Friend WithEvents Label40 As Label
    Friend WithEvents TxtDctoPtje2 As TextBox
    Friend WithEvents TxtDctoPtje1 As TextBox
    Friend WithEvents TxtDctoPtje3 As TextBox
    Friend WithEvents GroupBox7 As GroupBox
    Friend WithEvents LblMontoImpt2 As Label
    Friend WithEvents LblImptoTitulo2 As Label
    Friend WithEvents BtnCalcular As Button
    Friend WithEvents TxtFleteMonto As TextBox
    Friend WithEvents GroupBox8 As GroupBox
    Friend WithEvents LblTotalCostoNeto As Label
    Friend WithEvents Label57 As Label
    Friend WithEvents Label55 As Label
    Friend WithEvents Label54 As Label
    Friend WithEvents LblTasaImpt2 As Label
    Friend WithEvents LblPrecio As Label
    Friend WithEvents Label67 As Label
    Friend WithEvents LblIvaPtje As Label
    Friend WithEvents LblIvaMonto As Label
    Friend WithEvents Label65 As Label
    Friend WithEvents LblMargenPorcentaje As Label
    Friend WithEvents LblMargenMonto As Label
    Friend WithEvents Label61 As Label
    Friend WithEvents LblParametro As Label
    Friend WithEvents Label59 As Label
    Friend WithEvents TxtPrecioPublico As TextBox
    Friend WithEvents LblNetoMayorista As Label
    Friend WithEvents Label80 As Label
    Friend WithEvents LblNetoDistribuidor As Label
    Friend WithEvents Label78 As Label
    Friend WithEvents LblNetoPublico As Label
    Friend WithEvents Label76 As Label
    Friend WithEvents Label74 As Label
    Friend WithEvents LblMargenRealPorcentaje As Label
    Friend WithEvents LblMargenRealMonto As Label
    Friend WithEvents Label72 As Label
    Friend WithEvents LblPrecioSugerido As Label
    Friend WithEvents Label69 As Label
    Friend WithEvents TxtPrecioEnvase As TextBox
    Friend WithEvents TxtUnidadesEnvase As TextBox
    Friend WithEvents BtnConfirmarCambios As Button
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents DgvCodigosBarra As DataGridView
    Friend WithEvents TxtCBBarraDescripcion As TextBox
    Friend WithEvents TxtCBBarraCodigo As TextBox
    Friend WithEvents BtnCBEliminarCodigo As Button
    Friend WithEvents BtnCBGuardar As Button
    Friend WithEvents LblCBDescripcion As Label
    Friend WithEvents LblCBCodArticulo As Label
    Friend WithEvents codigo As DataGridViewTextBoxColumn
    Friend WithEvents descripcion As DataGridViewTextBoxColumn
    Friend WithEvents Panel1 As Panel
    Friend WithEvents BtnLast As Button
    Friend WithEvents BtnNext As Button
    Friend WithEvents BtnFirst As Button
    Friend WithEvents BtnPrevious As Button
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents Label19 As Label
    Friend WithEvents TxtBusquedaProducto As TextBox
    Friend WithEvents DgvProductos As DataGridView
    Friend WithEvents ChkActivo As CheckBox
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Label29 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents BtnCBCancelar As Button
    Friend WithEvents Panel8 As Panel
    Friend WithEvents BtnPreciosGuardar As Button
    Friend WithEvents GroupBox11 As GroupBox
    Friend WithEvents GroupBox10 As GroupBox
    Friend WithEvents GroupBox9 As GroupBox
    Friend WithEvents BtnBuscarProducto As Button
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents producto As DataGridViewTextBoxColumn
    Friend WithEvents departamento As DataGridViewTextBoxColumn
    Friend WithEvents codigo_barras As DataGridViewTextBoxColumn
    Friend WithEvents BtnLimpiarCampos As Button
    Friend WithEvents TxtTipoEnvase As ComboBox
    Friend WithEvents ChkPromocion As CheckBox
    Friend WithEvents ChkCompuesto As CheckBox
    Friend WithEvents BtnEditar As Button
    Friend WithEvents CmbUniMed As ComboBox
End Class
