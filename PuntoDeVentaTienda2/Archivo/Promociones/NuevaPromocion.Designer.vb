<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class NuevaPromocion
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(NuevaPromocion))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TxtBusqueda = New System.Windows.Forms.TextBox()
        Me.DgvProductos = New System.Windows.Forms.DataGridView()
        Me.cod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.producto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.costo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.precioventa = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.agregar = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.DgvSeleccionados = New System.Windows.Forms.DataGridView()
        Me.slccod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.slcCosto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.slcProducto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.slcPrecio = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.slcCantidad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.accion = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.ChkActiva = New System.Windows.Forms.CheckBox()
        Me.ChkHabBase = New System.Windows.Forms.CheckBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.CmbProductoBase = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.NudHTermino = New System.Windows.Forms.NumericUpDown()
        Me.NudHInicio = New System.Windows.Forms.NumericUpDown()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TxtPorcentaje = New System.Windows.Forms.TextBox()
        Me.TxtFTermino = New System.Windows.Forms.TextBox()
        Me.BtnFTermino = New System.Windows.Forms.Button()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TxtFInicio = New System.Windows.Forms.TextBox()
        Me.BtnFInicio = New System.Windows.Forms.Button()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TxtNombrePromo = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtNuevoPrecioVenta = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LblTotalSinDescuento = New System.Windows.Forms.Label()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.BtnCerrar = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.LblCostoTotal = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.BtnLimpiar = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        CType(Me.DgvProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.DgvSeleccionados, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        CType(Me.NudHTermino, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.NudHInicio, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.TxtBusqueda)
        Me.GroupBox1.Controls.Add(Me.DgvProductos)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.GroupBox1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(29, 22)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(560, 202)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "1. Selección de productos"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(207, 26)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(58, 13)
        Me.Label8.TabIndex = 2
        Me.Label8.Text = "Busqueda:"
        '
        'TxtBusqueda
        '
        Me.TxtBusqueda.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtBusqueda.Location = New System.Drawing.Point(268, 23)
        Me.TxtBusqueda.Name = "TxtBusqueda"
        Me.TxtBusqueda.Size = New System.Drawing.Size(286, 20)
        Me.TxtBusqueda.TabIndex = 1
        '
        'DgvProductos
        '
        Me.DgvProductos.AllowUserToAddRows = False
        Me.DgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvProductos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cod, Me.producto, Me.costo, Me.precioventa, Me.agregar})
        Me.DgvProductos.Location = New System.Drawing.Point(6, 45)
        Me.DgvProductos.Name = "DgvProductos"
        Me.DgvProductos.RowHeadersVisible = False
        Me.DgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvProductos.Size = New System.Drawing.Size(548, 148)
        Me.DgvProductos.TabIndex = 0
        '
        'cod
        '
        Me.cod.Frozen = True
        Me.cod.HeaderText = "Código"
        Me.cod.Name = "cod"
        Me.cod.ReadOnly = True
        Me.cod.Width = 60
        '
        'producto
        '
        Me.producto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.producto.HeaderText = "Producto"
        Me.producto.Name = "producto"
        Me.producto.ReadOnly = True
        '
        'costo
        '
        Me.costo.HeaderText = "Costo"
        Me.costo.Name = "costo"
        Me.costo.Width = 70
        '
        'precioventa
        '
        Me.precioventa.HeaderText = "Precio Venta"
        Me.precioventa.Name = "precioventa"
        Me.precioventa.ReadOnly = True
        Me.precioventa.Width = 95
        '
        'agregar
        '
        Me.agregar.HeaderText = "Acción"
        Me.agregar.Name = "agregar"
        Me.agregar.ReadOnly = True
        Me.agregar.Text = "Agregar"
        Me.agregar.ToolTipText = "Agregar producto a la promoción"
        Me.agregar.Width = 70
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.LightGray
        Me.GroupBox2.Controls.Add(Me.DgvSeleccionados)
        Me.GroupBox2.Location = New System.Drawing.Point(17, 216)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(560, 202)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Productos Seleccionados"
        '
        'DgvSeleccionados
        '
        Me.DgvSeleccionados.AllowUserToAddRows = False
        Me.DgvSeleccionados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvSeleccionados.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.slccod, Me.slcCosto, Me.slcProducto, Me.slcPrecio, Me.slcCantidad, Me.accion})
        Me.DgvSeleccionados.Location = New System.Drawing.Point(6, 19)
        Me.DgvSeleccionados.MultiSelect = False
        Me.DgvSeleccionados.Name = "DgvSeleccionados"
        Me.DgvSeleccionados.ReadOnly = True
        Me.DgvSeleccionados.RowHeadersVisible = False
        Me.DgvSeleccionados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect
        Me.DgvSeleccionados.Size = New System.Drawing.Size(548, 174)
        Me.DgvSeleccionados.TabIndex = 1
        '
        'slccod
        '
        Me.slccod.HeaderText = "Código"
        Me.slccod.Name = "slccod"
        Me.slccod.ReadOnly = True
        Me.slccod.Width = 60
        '
        'slcCosto
        '
        Me.slcCosto.HeaderText = "costo"
        Me.slcCosto.Name = "slcCosto"
        Me.slcCosto.ReadOnly = True
        Me.slcCosto.Visible = False
        '
        'slcProducto
        '
        Me.slcProducto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.slcProducto.HeaderText = "Producto"
        Me.slcProducto.Name = "slcProducto"
        Me.slcProducto.ReadOnly = True
        '
        'slcPrecio
        '
        Me.slcPrecio.HeaderText = "Precio Venta"
        Me.slcPrecio.Name = "slcPrecio"
        Me.slcPrecio.ReadOnly = True
        Me.slcPrecio.Width = 95
        '
        'slcCantidad
        '
        Me.slcCantidad.HeaderText = "Cantidad"
        Me.slcCantidad.Name = "slcCantidad"
        Me.slcCantidad.ReadOnly = True
        Me.slcCantidad.Width = 70
        '
        'accion
        '
        Me.accion.HeaderText = "Acción"
        Me.accion.Name = "accion"
        Me.accion.ReadOnly = True
        Me.accion.Width = 70
        '
        'GroupBox3
        '
        Me.GroupBox3.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.GroupBox3.Controls.Add(Me.ChkActiva)
        Me.GroupBox3.Controls.Add(Me.ChkHabBase)
        Me.GroupBox3.Controls.Add(Me.Label11)
        Me.GroupBox3.Controls.Add(Me.CmbProductoBase)
        Me.GroupBox3.Controls.Add(Me.Label10)
        Me.GroupBox3.Controls.Add(Me.Label9)
        Me.GroupBox3.Controls.Add(Me.NudHTermino)
        Me.GroupBox3.Controls.Add(Me.NudHInicio)
        Me.GroupBox3.Controls.Add(Me.Label5)
        Me.GroupBox3.Controls.Add(Me.TxtPorcentaje)
        Me.GroupBox3.Controls.Add(Me.TxtFTermino)
        Me.GroupBox3.Controls.Add(Me.BtnFTermino)
        Me.GroupBox3.Controls.Add(Me.Label7)
        Me.GroupBox3.Controls.Add(Me.TxtFInicio)
        Me.GroupBox3.Controls.Add(Me.BtnFInicio)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Controls.Add(Me.TxtNombrePromo)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.TxtNuevoPrecioVenta)
        Me.GroupBox3.Controls.Add(Me.Label2)
        Me.GroupBox3.Location = New System.Drawing.Point(583, 10)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(398, 202)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "2. Información de la promoción"
        '
        'ChkActiva
        '
        Me.ChkActiva.AutoSize = True
        Me.ChkActiva.Location = New System.Drawing.Point(106, 169)
        Me.ChkActiva.Name = "ChkActiva"
        Me.ChkActiva.Size = New System.Drawing.Size(56, 17)
        Me.ChkActiva.TabIndex = 22
        Me.ChkActiva.Text = "Activa"
        Me.ChkActiva.UseVisualStyleBackColor = True
        '
        'ChkHabBase
        '
        Me.ChkHabBase.AutoSize = True
        Me.ChkHabBase.Location = New System.Drawing.Point(314, 66)
        Me.ChkHabBase.Name = "ChkHabBase"
        Me.ChkHabBase.Size = New System.Drawing.Size(69, 17)
        Me.ChkHabBase.TabIndex = 21
        Me.ChkHabBase.Text = "Modificar"
        Me.ChkHabBase.UseVisualStyleBackColor = True
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Location = New System.Drawing.Point(3, 67)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(77, 13)
        Me.Label11.TabIndex = 20
        Me.Label11.Text = "Producto Base"
        '
        'CmbProductoBase
        '
        Me.CmbProductoBase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbProductoBase.Enabled = False
        Me.CmbProductoBase.FormattingEnabled = True
        Me.CmbProductoBase.Location = New System.Drawing.Point(106, 64)
        Me.CmbProductoBase.Name = "CmbProductoBase"
        Me.CmbProductoBase.Size = New System.Drawing.Size(202, 21)
        Me.CmbProductoBase.TabIndex = 19
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(237, 146)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(30, 13)
        Me.Label10.TabIndex = 18
        Me.Label10.Text = "Hora"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(237, 121)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(30, 13)
        Me.Label9.TabIndex = 16
        Me.Label9.Text = "Hora"
        '
        'NudHTermino
        '
        Me.NudHTermino.Location = New System.Drawing.Point(272, 144)
        Me.NudHTermino.Maximum = New Decimal(New Integer() {24, 0, 0, 0})
        Me.NudHTermino.Name = "NudHTermino"
        Me.NudHTermino.Size = New System.Drawing.Size(42, 20)
        Me.NudHTermino.TabIndex = 17
        Me.NudHTermino.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.NudHTermino.Value = New Decimal(New Integer() {12, 0, 0, 0})
        '
        'NudHInicio
        '
        Me.NudHInicio.Location = New System.Drawing.Point(272, 119)
        Me.NudHInicio.Maximum = New Decimal(New Integer() {24, 0, 0, 0})
        Me.NudHInicio.Name = "NudHInicio"
        Me.NudHInicio.Size = New System.Drawing.Size(42, 20)
        Me.NudHInicio.TabIndex = 15
        Me.NudHInicio.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.NudHInicio.Value = New Decimal(New Integer() {12, 0, 0, 0})
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(223, 94)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(44, 13)
        Me.Label5.TabIndex = 13
        Me.Label5.Text = "Dcto. %"
        '
        'TxtPorcentaje
        '
        Me.TxtPorcentaje.Location = New System.Drawing.Point(273, 91)
        Me.TxtPorcentaje.Name = "TxtPorcentaje"
        Me.TxtPorcentaje.Size = New System.Drawing.Size(41, 20)
        Me.TxtPorcentaje.TabIndex = 12
        Me.TxtPorcentaje.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TxtFTermino
        '
        Me.TxtFTermino.Enabled = False
        Me.TxtFTermino.Location = New System.Drawing.Point(106, 143)
        Me.TxtFTermino.Name = "TxtFTermino"
        Me.TxtFTermino.Size = New System.Drawing.Size(93, 20)
        Me.TxtFTermino.TabIndex = 11
        Me.TxtFTermino.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BtnFTermino
        '
        Me.BtnFTermino.BackgroundImage = CType(resources.GetObject("BtnFTermino.BackgroundImage"), System.Drawing.Image)
        Me.BtnFTermino.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnFTermino.Location = New System.Drawing.Point(205, 140)
        Me.BtnFTermino.Name = "BtnFTermino"
        Me.BtnFTermino.Size = New System.Drawing.Size(25, 25)
        Me.BtnFTermino.TabIndex = 10
        Me.BtnFTermino.UseVisualStyleBackColor = True
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(3, 145)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(78, 13)
        Me.Label7.TabIndex = 9
        Me.Label7.Text = "Fecha Termino"
        '
        'TxtFInicio
        '
        Me.TxtFInicio.Enabled = False
        Me.TxtFInicio.Location = New System.Drawing.Point(106, 117)
        Me.TxtFInicio.Name = "TxtFInicio"
        Me.TxtFInicio.Size = New System.Drawing.Size(93, 20)
        Me.TxtFInicio.TabIndex = 8
        Me.TxtFInicio.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'BtnFInicio
        '
        Me.BtnFInicio.BackgroundImage = CType(resources.GetObject("BtnFInicio.BackgroundImage"), System.Drawing.Image)
        Me.BtnFInicio.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnFInicio.Location = New System.Drawing.Point(205, 114)
        Me.BtnFInicio.Name = "BtnFInicio"
        Me.BtnFInicio.Size = New System.Drawing.Size(25, 25)
        Me.BtnFInicio.TabIndex = 7
        Me.BtnFInicio.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(3, 120)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(65, 13)
        Me.Label6.TabIndex = 6
        Me.Label6.Text = "Fecha Inicio"
        '
        'TxtNombrePromo
        '
        Me.TxtNombrePromo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtNombrePromo.Location = New System.Drawing.Point(106, 37)
        Me.TxtNombrePromo.Name = "TxtNombrePromo"
        Me.TxtNombrePromo.Size = New System.Drawing.Size(277, 20)
        Me.TxtNombrePromo.TabIndex = 5
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(3, 40)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(97, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Nombre Promoción"
        '
        'TxtNuevoPrecioVenta
        '
        Me.TxtNuevoPrecioVenta.Location = New System.Drawing.Point(106, 91)
        Me.TxtNuevoPrecioVenta.Name = "TxtNuevoPrecioVenta"
        Me.TxtNuevoPrecioVenta.Size = New System.Drawing.Size(110, 20)
        Me.TxtNuevoPrecioVenta.TabIndex = 3
        Me.TxtNuevoPrecioVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(3, 94)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(103, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Nuevo Precio Venta"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(158, 165)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(110, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Precio Sin Descuento"
        '
        'LblTotalSinDescuento
        '
        Me.LblTotalSinDescuento.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblTotalSinDescuento.Location = New System.Drawing.Point(274, 160)
        Me.LblTotalSinDescuento.Name = "LblTotalSinDescuento"
        Me.LblTotalSinDescuento.Size = New System.Drawing.Size(115, 23)
        Me.LblTotalSinDescuento.TabIndex = 1
        Me.LblTotalSinDescuento.Text = "$0"
        Me.LblTotalSinDescuento.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'BtnGuardar
        '
        Me.BtnGuardar.BackgroundImage = CType(resources.GetObject("BtnGuardar.BackgroundImage"), System.Drawing.Image)
        Me.BtnGuardar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnGuardar.Location = New System.Drawing.Point(12, 448)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(120, 26)
        Me.BtnGuardar.TabIndex = 3
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = True
        '
        'BtnCerrar
        '
        Me.BtnCerrar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnCerrar.Location = New System.Drawing.Point(879, 448)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(120, 26)
        Me.BtnCerrar.TabIndex = 4
        Me.BtnCerrar.Text = "Cerrar"
        Me.BtnCerrar.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.BackColor = System.Drawing.Color.LightGray
        Me.GroupBox4.Controls.Add(Me.LblCostoTotal)
        Me.GroupBox4.Controls.Add(Me.Label4)
        Me.GroupBox4.Controls.Add(Me.Label1)
        Me.GroupBox4.Controls.Add(Me.LblTotalSinDescuento)
        Me.GroupBox4.Location = New System.Drawing.Point(583, 216)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(398, 202)
        Me.GroupBox4.TabIndex = 5
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Total Productos Seleccionados"
        '
        'LblCostoTotal
        '
        Me.LblCostoTotal.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LblCostoTotal.Location = New System.Drawing.Point(274, 138)
        Me.LblCostoTotal.Name = "LblCostoTotal"
        Me.LblCostoTotal.Size = New System.Drawing.Size(115, 23)
        Me.LblCostoTotal.TabIndex = 7
        Me.LblCostoTotal.Text = "$0"
        Me.LblCostoTotal.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(158, 143)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(34, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Costo"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.GroupBox4)
        Me.Panel1.Controls.Add(Me.GroupBox3)
        Me.Panel1.Location = New System.Drawing.Point(12, 12)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(987, 430)
        Me.Panel1.TabIndex = 6
        '
        'BtnLimpiar
        '
        Me.BtnLimpiar.BackgroundImage = CType(resources.GetObject("BtnLimpiar.BackgroundImage"), System.Drawing.Image)
        Me.BtnLimpiar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnLimpiar.Location = New System.Drawing.Point(141, 448)
        Me.BtnLimpiar.Name = "BtnLimpiar"
        Me.BtnLimpiar.Size = New System.Drawing.Size(138, 26)
        Me.BtnLimpiar.TabIndex = 7
        Me.BtnLimpiar.Text = "Limpiar Campos"
        Me.BtnLimpiar.UseVisualStyleBackColor = True
        Me.BtnLimpiar.Visible = False
        '
        'NuevaPromocion
        '
        Me.AcceptButton = Me.BtnGuardar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnCerrar
        Me.ClientSize = New System.Drawing.Size(1012, 486)
        Me.ControlBox = False
        Me.Controls.Add(Me.BtnLimpiar)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "NuevaPromocion"
        Me.Text = "NuevaPromocion"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.DgvProductos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.DgvSeleccionados, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.NudHTermino, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.NudHInicio, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents LblTotalSinDescuento As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents DgvProductos As DataGridView
    Friend WithEvents TxtNuevoPrecioVenta As TextBox
    Friend WithEvents DgvSeleccionados As DataGridView
    Friend WithEvents TxtNombrePromo As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents LblCostoTotal As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtFInicio As TextBox
    Friend WithEvents BtnFInicio As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents TxtFTermino As TextBox
    Friend WithEvents BtnFTermino As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents TxtBusqueda As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtPorcentaje As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents NudHInicio As NumericUpDown
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents NudHTermino As NumericUpDown
    Friend WithEvents Label11 As Label
    Friend WithEvents CmbProductoBase As ComboBox
    Friend WithEvents ChkHabBase As CheckBox
    Friend WithEvents ChkActiva As CheckBox
    Friend WithEvents BtnLimpiar As Button
    Friend WithEvents cod As DataGridViewTextBoxColumn
    Friend WithEvents producto As DataGridViewTextBoxColumn
    Friend WithEvents costo As DataGridViewTextBoxColumn
    Friend WithEvents precioventa As DataGridViewTextBoxColumn
    Friend WithEvents agregar As DataGridViewButtonColumn
    Friend WithEvents slccod As DataGridViewTextBoxColumn
    Friend WithEvents slcCosto As DataGridViewTextBoxColumn
    Friend WithEvents slcProducto As DataGridViewTextBoxColumn
    Friend WithEvents slcPrecio As DataGridViewTextBoxColumn
    Friend WithEvents slcCantidad As DataGridViewTextBoxColumn
    Friend WithEvents accion As DataGridViewButtonColumn
End Class
