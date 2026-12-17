<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Recetas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Recetas))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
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
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.DataInsumos = New System.Windows.Forms.DataGridView()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.TxtBusqueda = New System.Windows.Forms.TextBox()
        Me.DataPromos = New System.Windows.Forms.DataGridView()
        Me.cod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.prod = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.UniMed = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.agregar = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.Conver = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BtnEditar = New System.Windows.Forms.Button()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.BtnLimpiarCampos = New System.Windows.Forms.Button()
        Me.BtnConfirmarCambios = New System.Windows.Forms.Button()
        Me.ChkActivo = New System.Windows.Forms.CheckBox()
        Me.CmbDepartamentos = New System.Windows.Forms.ComboBox()
        Me.TxtPrecioVenta = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.TxtDescripcion = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.BtnIrListado = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtCodigo = New System.Windows.Forms.TextBox()
        Me.codigo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.descripcion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Cantidad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Unidad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.accion = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.Conversion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TabControl1.SuspendLayout
        Me.TabPage4.SuspendLayout
        CType(Me.DgvProductos,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TabPage2.SuspendLayout
        Me.GroupBox2.SuspendLayout
        CType(Me.DataInsumos,System.ComponentModel.ISupportInitialize).BeginInit
        Me.GroupBox1.SuspendLayout
        CType(Me.DataPromos,System.ComponentModel.ISupportInitialize).BeginInit
        Me.Panel4.SuspendLayout
        Me.SuspendLayout
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage4)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.ItemSize = New System.Drawing.Size(140, 30)
        Me.TabControl1.Location = New System.Drawing.Point(3, 3)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(769, 408)
        Me.TabControl1.TabIndex = 1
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
        Me.TabPage4.Size = New System.Drawing.Size(761, 370)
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
        Me.DgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvProductos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.DataGridViewTextBoxColumn1, Me.producto, Me.departamento, Me.codigo_barras})
        Me.DgvProductos.Location = New System.Drawing.Point(5, 54)
        Me.DgvProductos.Name = "DgvProductos"
        Me.DgvProductos.RowHeadersVisible = false
        Me.DgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvProductos.Size = New System.Drawing.Size(696, 310)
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
        Me.TabPage2.Controls.Add(Me.GroupBox2)
        Me.TabPage2.Controls.Add(Me.GroupBox1)
        Me.TabPage2.Controls.Add(Me.BtnEditar)
        Me.TabPage2.Controls.Add(Me.Panel4)
        Me.TabPage2.Controls.Add(Me.ChkActivo)
        Me.TabPage2.Controls.Add(Me.CmbDepartamentos)
        Me.TabPage2.Controls.Add(Me.TxtPrecioVenta)
        Me.TabPage2.Controls.Add(Me.Label3)
        Me.TabPage2.Controls.Add(Me.Label4)
        Me.TabPage2.Controls.Add(Me.TxtDescripcion)
        Me.TabPage2.Controls.Add(Me.Label2)
        Me.TabPage2.Controls.Add(Me.BtnIrListado)
        Me.TabPage2.Controls.Add(Me.Label1)
        Me.TabPage2.Controls.Add(Me.TxtCodigo)
        Me.TabPage2.Location = New System.Drawing.Point(4, 34)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(761, 370)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Producto"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.DataInsumos)
        Me.GroupBox2.Location = New System.Drawing.Point(354, 103)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(401, 209)
        Me.GroupBox2.TabIndex = 39
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Ingredientes Seleccionados"
        '
        'DataInsumos
        '
        Me.DataInsumos.AllowUserToAddRows = false
        Me.DataInsumos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataInsumos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.codigo, Me.descripcion, Me.Cantidad, Me.Unidad, Me.accion, Me.Conversion})
        Me.DataInsumos.Location = New System.Drawing.Point(6, 58)
        Me.DataInsumos.Name = "DataInsumos"
        Me.DataInsumos.RowHeadersVisible = false
        Me.DataInsumos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataInsumos.Size = New System.Drawing.Size(389, 145)
        Me.DataInsumos.TabIndex = 37
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.TxtBusqueda)
        Me.GroupBox1.Controls.Add(Me.DataPromos)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 103)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(342, 209)
        Me.GroupBox1.TabIndex = 38
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Seleccione Ingredientes"
        '
        'Label8
        '
        Me.Label8.AutoSize = true
        Me.Label8.Location = New System.Drawing.Point(8, 29)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(58, 13)
        Me.Label8.TabIndex = 39
        Me.Label8.Text = "Busqueda:"
        '
        'TxtBusqueda
        '
        Me.TxtBusqueda.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtBusqueda.Location = New System.Drawing.Point(69, 26)
        Me.TxtBusqueda.Name = "TxtBusqueda"
        Me.TxtBusqueda.Size = New System.Drawing.Size(267, 20)
        Me.TxtBusqueda.TabIndex = 38
        '
        'DataPromos
        '
        Me.DataPromos.AllowUserToAddRows = false
        Me.DataPromos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataPromos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.cod, Me.prod, Me.UniMed, Me.agregar, Me.Conver})
        Me.DataPromos.Location = New System.Drawing.Point(6, 58)
        Me.DataPromos.Name = "DataPromos"
        Me.DataPromos.RowHeadersVisible = false
        Me.DataPromos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DataPromos.Size = New System.Drawing.Size(330, 145)
        Me.DataPromos.TabIndex = 37
        '
        'cod
        '
        Me.cod.Frozen = true
        Me.cod.HeaderText = "Código"
        Me.cod.Name = "cod"
        Me.cod.ReadOnly = true
        Me.cod.Width = 60
        '
        'prod
        '
        Me.prod.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.prod.HeaderText = "Producto"
        Me.prod.Name = "prod"
        Me.prod.ReadOnly = true
        '
        'UniMed
        '
        Me.UniMed.HeaderText = "Unidad"
        Me.UniMed.Name = "UniMed"
        Me.UniMed.Width = 50
        '
        'agregar
        '
        Me.agregar.HeaderText = "Acción"
        Me.agregar.Name = "agregar"
        Me.agregar.ReadOnly = true
        Me.agregar.Text = "Agregar"
        Me.agregar.ToolTipText = "Agregar producto a la promoción"
        Me.agregar.Width = 70
        '
        'Conver
        '
        Me.Conver.HeaderText = "Conver"
        Me.Conver.Name = "Conver"
        Me.Conver.ReadOnly = true
        Me.Conver.Visible = false
        '
        'BtnEditar
        '
        Me.BtnEditar.BackgroundImage = CType(resources.GetObject("BtnEditar.BackgroundImage"),System.Drawing.Image)
        Me.BtnEditar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnEditar.Location = New System.Drawing.Point(193, 61)
        Me.BtnEditar.Name = "BtnEditar"
        Me.BtnEditar.Size = New System.Drawing.Size(89, 21)
        Me.BtnEditar.TabIndex = 36
        Me.BtnEditar.Text = "Editar"
        Me.BtnEditar.UseVisualStyleBackColor = true
        '
        'Panel4
        '
        Me.Panel4.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.Panel4.Controls.Add(Me.BtnLimpiarCampos)
        Me.Panel4.Controls.Add(Me.BtnConfirmarCambios)
        Me.Panel4.Location = New System.Drawing.Point(0, 333)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(749, 37)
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
        'ChkActivo
        '
        Me.ChkActivo.AutoSize = true
        Me.ChkActivo.Location = New System.Drawing.Point(123, 65)
        Me.ChkActivo.Name = "ChkActivo"
        Me.ChkActivo.Size = New System.Drawing.Size(56, 17)
        Me.ChkActivo.TabIndex = 5
        Me.ChkActivo.Text = "Activo"
        Me.ChkActivo.UseVisualStyleBackColor = true
        '
        'CmbDepartamentos
        '
        Me.CmbDepartamentos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbDepartamentos.FormattingEnabled = true
        Me.CmbDepartamentos.Location = New System.Drawing.Point(482, 23)
        Me.CmbDepartamentos.Name = "CmbDepartamentos"
        Me.CmbDepartamentos.Size = New System.Drawing.Size(196, 21)
        Me.CmbDepartamentos.TabIndex = 7
        '
        'TxtPrecioVenta
        '
        Me.TxtPrecioVenta.Location = New System.Drawing.Point(14, 62)
        Me.TxtPrecioVenta.Name = "TxtPrecioVenta"
        Me.TxtPrecioVenta.Size = New System.Drawing.Size(92, 20)
        Me.TxtPrecioVenta.TabIndex = 1
        Me.TxtPrecioVenta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(482, 7)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(86, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Departamentos *"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(14, 46)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(75, 13)
        Me.Label4.TabIndex = 0
        Me.Label4.Text = "Precio Venta *"
        '
        'TxtDescripcion
        '
        Me.TxtDescripcion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtDescripcion.Location = New System.Drawing.Point(190, 23)
        Me.TxtDescripcion.Name = "TxtDescripcion"
        Me.TxtDescripcion.Size = New System.Drawing.Size(280, 20)
        Me.TxtDescripcion.TabIndex = 5
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(190, 7)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Descripción *"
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
        'codigo
        '
        Me.codigo.Frozen = true
        Me.codigo.HeaderText = "Código"
        Me.codigo.Name = "codigo"
        Me.codigo.ReadOnly = true
        Me.codigo.Width = 60
        '
        'descripcion
        '
        Me.descripcion.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.descripcion.HeaderText = "Producto"
        Me.descripcion.Name = "descripcion"
        Me.descripcion.ReadOnly = true
        '
        'Cantidad
        '
        DataGridViewCellStyle1.Format = "N3"
        DataGridViewCellStyle1.NullValue = "0"
        Me.Cantidad.DefaultCellStyle = DataGridViewCellStyle1
        Me.Cantidad.HeaderText = "Cantidad"
        Me.Cantidad.Name = "Cantidad"
        '
        'Unidad
        '
        Me.Unidad.HeaderText = "Unidad"
        Me.Unidad.Name = "Unidad"
        Me.Unidad.Width = 50
        '
        'accion
        '
        Me.accion.HeaderText = "Acción"
        Me.accion.Name = "accion"
        Me.accion.ReadOnly = true
        Me.accion.Text = "Agregar"
        Me.accion.ToolTipText = "Agregar producto a la promoción"
        Me.accion.Width = 70
        '
        'Conversion
        '
        Me.Conversion.HeaderText = "Conversion"
        Me.Conversion.Name = "Conversion"
        Me.Conversion.Visible = false
        '
        'Recetas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(784, 450)
        Me.Controls.Add(Me.TabControl1)
        Me.Name = "Recetas"
        Me.Text = "Listado de Recetas"
        Me.TabControl1.ResumeLayout(false)
        Me.TabPage4.ResumeLayout(false)
        Me.TabPage4.PerformLayout
        CType(Me.DgvProductos,System.ComponentModel.ISupportInitialize).EndInit
        Me.TabPage2.ResumeLayout(false)
        Me.TabPage2.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        CType(Me.DataInsumos,System.ComponentModel.ISupportInitialize).EndInit
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        CType(Me.DataPromos,System.ComponentModel.ISupportInitialize).EndInit
        Me.Panel4.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents BtnBuscarProducto As Button
    Friend WithEvents Label19 As Label
    Friend WithEvents TxtBusquedaProducto As TextBox
    Friend WithEvents DgvProductos As DataGridView
    Friend WithEvents DataGridViewTextBoxColumn1 As DataGridViewTextBoxColumn
    Friend WithEvents producto As DataGridViewTextBoxColumn
    Friend WithEvents departamento As DataGridViewTextBoxColumn
    Friend WithEvents codigo_barras As DataGridViewTextBoxColumn
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents BtnEditar As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents BtnLimpiarCampos As Button
    Friend WithEvents BtnConfirmarCambios As Button
    Friend WithEvents ChkActivo As CheckBox
    Friend WithEvents CmbDepartamentos As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtDescripcion As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents BtnIrListado As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtCodigo As TextBox
    Friend WithEvents TxtPrecioVenta As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents DataPromos As DataGridView
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label8 As Label
    Friend WithEvents TxtBusqueda As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents DataInsumos As DataGridView
    Friend WithEvents cod As DataGridViewTextBoxColumn
    Friend WithEvents prod As DataGridViewTextBoxColumn
    Friend WithEvents UniMed As DataGridViewTextBoxColumn
    Friend WithEvents agregar As DataGridViewButtonColumn
    Friend WithEvents Conver As DataGridViewTextBoxColumn
    Friend WithEvents codigo As DataGridViewTextBoxColumn
    Friend WithEvents descripcion As DataGridViewTextBoxColumn
    Friend WithEvents Cantidad As DataGridViewTextBoxColumn
    Friend WithEvents Unidad As DataGridViewTextBoxColumn
    Friend WithEvents accion As DataGridViewButtonColumn
    Friend WithEvents Conversion As DataGridViewTextBoxColumn
End Class
