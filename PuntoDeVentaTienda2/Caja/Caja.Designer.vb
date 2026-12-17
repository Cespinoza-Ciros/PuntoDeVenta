<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Caja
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
        Me.components = New System.ComponentModel.Container()
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle36 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle29 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle30 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle33 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle34 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle35 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Caja))
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.DgvPdctosAgregados = New System.Windows.Forms.DataGridView()
        Me.idproducto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.chkselect = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.eliminar = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.restart = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.cantidad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.sumar = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.producto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.preciounidad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.total = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.totaliva = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.espromo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.um = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.coddepto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.costo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.exento = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.codImp1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.codImp2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.codImp3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Neto = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ProdPromos = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.LblTotalIva = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.LblTotalBase = New System.Windows.Forms.Label()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.LblTotal = New System.Windows.Forms.Label()
        Me.BtnPagar = New System.Windows.Forms.Button()
        Me.TxtBusqueda = New System.Windows.Forms.TextBox()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.LblVendedor = New System.Windows.Forms.Label()
        Me.BtnVendedor = New System.Windows.Forms.Button()
        Me.LblTurnoNombre = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtNroBoleta = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.TabsProductos = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.PanelMasVendidos = New System.Windows.Forms.Panel()
        Me.LblRangoMasVendido = New System.Windows.Forms.Label()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.TabPage3 = New System.Windows.Forms.TabPage()
        Me.TableLayoutPanel2 = New System.Windows.Forms.TableLayoutPanel()
        Me.LblCPNeto = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.LblCPProducto = New System.Windows.Forms.Label()
        Me.BtnConsultar = New System.Windows.Forms.Button()
        Me.TxtCodProducto = New System.Windows.Forms.TextBox()
        Me.TabPage4 = New System.Windows.Forms.TabPage()
        Me.TableLayoutPanel3 = New System.Windows.Forms.TableLayoutPanel()
        Me.LblTurno = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.BtnAñadir = New System.Windows.Forms.Button()
        Me.TxtCantidad = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.RdBoleta = New System.Windows.Forms.RadioButton()
        Me.RdGDespacho = New System.Windows.Forms.RadioButton()
        Me.RdFactura = New System.Windows.Forms.RadioButton()
        Me.BtnMenu = New System.Windows.Forms.Button()
        Me.PanelClientes = New System.Windows.Forms.Panel()
        Me.TableLayoutPanel4 = New System.Windows.Forms.TableLayoutPanel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.LblRutClienteSeleccionado = New System.Windows.Forms.Label()
        Me.LblRSClienteSeleccionado = New System.Windows.Forms.Label()
        Me.BtnQuitarClienteSeleccionado = New System.Windows.Forms.Button()
        Me.BtnCambiarClienteSeleccionado = New System.Windows.Forms.Button()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.PrintBoleta = New System.Drawing.Printing.PrintDocument()
        Me.PrintDTE = New System.Drawing.Printing.PrintDocument()
        Me.TabPage5 = New System.Windows.Forms.TabPage()
        Me.PanelRapido = New System.Windows.Forms.Panel()
        Me.Panel2.SuspendLayout
        CType(Me.DgvPdctosAgregados,System.ComponentModel.ISupportInitialize).BeginInit
        Me.TableLayoutPanel1.SuspendLayout
        Me.Panel4.SuspendLayout
        Me.Panel5.SuspendLayout
        CType(Me.SplitContainer1,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SplitContainer1.Panel1.SuspendLayout
        Me.SplitContainer1.Panel2.SuspendLayout
        Me.SplitContainer1.SuspendLayout
        Me.TabsProductos.SuspendLayout
        Me.TabPage1.SuspendLayout
        Me.TabPage3.SuspendLayout
        Me.TableLayoutPanel2.SuspendLayout
        Me.TableLayoutPanel3.SuspendLayout
        Me.Panel1.SuspendLayout
        Me.PanelClientes.SuspendLayout
        Me.TableLayoutPanel4.SuspendLayout
        Me.TabPage5.SuspendLayout
        Me.SuspendLayout
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.DgvPdctosAgregados)
        Me.Panel2.Controls.Add(Me.TableLayoutPanel1)
        Me.Panel2.Controls.Add(Me.Panel4)
        Me.Panel2.Controls.Add(Me.BtnPagar)
        Me.Panel2.Location = New System.Drawing.Point(5, 3)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(502, 477)
        Me.Panel2.TabIndex = 2
        '
        'DgvPdctosAgregados
        '
        Me.DgvPdctosAgregados.AllowUserToAddRows = false
        Me.DgvPdctosAgregados.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.DgvPdctosAgregados.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.DgvPdctosAgregados.BackgroundColor = System.Drawing.SystemColors.ControlLightLight
        Me.DgvPdctosAgregados.BorderStyle = System.Windows.Forms.BorderStyle.None
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle28.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle28.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        DataGridViewCellStyle28.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle28.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle28.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle28.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.DgvPdctosAgregados.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle28
        Me.DgvPdctosAgregados.ColumnHeadersHeight = 25
        Me.DgvPdctosAgregados.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.idproducto, Me.chkselect, Me.eliminar, Me.restart, Me.cantidad, Me.sumar, Me.producto, Me.preciounidad, Me.total, Me.totaliva, Me.espromo, Me.um, Me.coddepto, Me.costo, Me.exento, Me.codImp1, Me.codImp2, Me.codImp3, Me.Neto, Me.ProdPromos})
        Me.DgvPdctosAgregados.Location = New System.Drawing.Point(3, 4)
        Me.DgvPdctosAgregados.Name = "DgvPdctosAgregados"
        Me.DgvPdctosAgregados.RowHeadersVisible = false
        DataGridViewCellStyle36.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.DgvPdctosAgregados.RowsDefaultCellStyle = DataGridViewCellStyle36
        Me.DgvPdctosAgregados.RowTemplate.Height = 35
        Me.DgvPdctosAgregados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvPdctosAgregados.Size = New System.Drawing.Size(494, 282)
        Me.DgvPdctosAgregados.TabIndex = 5
        '
        'idproducto
        '
        Me.idproducto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        Me.idproducto.HeaderText = "ID Producto"
        Me.idproducto.Name = "idproducto"
        Me.idproducto.ReadOnly = true
        Me.idproducto.Visible = false
        '
        'chkselect
        '
        Me.chkselect.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.chkselect.HeaderText = ""
        Me.chkselect.Name = "chkselect"
        Me.chkselect.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.chkselect.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.chkselect.Visible = false
        '
        'eliminar
        '
        Me.eliminar.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        DataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle29.Font = New System.Drawing.Font("Arial", 20!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        DataGridViewCellStyle29.Padding = New System.Windows.Forms.Padding(5)
        Me.eliminar.DefaultCellStyle = DataGridViewCellStyle29
        Me.eliminar.HeaderText = ""
        Me.eliminar.Name = "eliminar"
        Me.eliminar.ReadOnly = true
        Me.eliminar.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.eliminar.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.eliminar.ToolTipText = "Eliminar Item seleccionado"
        Me.eliminar.Width = 35
        '
        'restart
        '
        Me.restart.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        DataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle30.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        DataGridViewCellStyle30.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle30.SelectionForeColor = System.Drawing.Color.Black
        Me.restart.DefaultCellStyle = DataGridViewCellStyle30
        Me.restart.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.restart.HeaderText = ""
        Me.restart.MinimumWidth = 60
        Me.restart.Name = "restart"
        Me.restart.ReadOnly = true
        Me.restart.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.restart.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.restart.Text = "-"
        Me.restart.UseColumnTextForButtonValue = true
        Me.restart.Width = 60
        '
        'cantidad
        '
        Me.cantidad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        DataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.cantidad.DefaultCellStyle = DataGridViewCellStyle31
        Me.cantidad.HeaderText = "Cant."
        Me.cantidad.Name = "cantidad"
        Me.cantidad.ReadOnly = true
        Me.cantidad.Width = 58
        '
        'sumar
        '
        Me.sumar.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        DataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle32.Font = New System.Drawing.Font("Microsoft Sans Serif", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        DataGridViewCellStyle32.ForeColor = System.Drawing.Color.Black
        DataGridViewCellStyle32.SelectionForeColor = System.Drawing.Color.Black
        Me.sumar.DefaultCellStyle = DataGridViewCellStyle32
        Me.sumar.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.sumar.HeaderText = ""
        Me.sumar.MinimumWidth = 60
        Me.sumar.Name = "sumar"
        Me.sumar.ReadOnly = true
        Me.sumar.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.sumar.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.sumar.Text = "+"
        Me.sumar.UseColumnTextForButtonValue = true
        Me.sumar.Width = 60
        '
        'producto
        '
        Me.producto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill
        DataGridViewCellStyle33.Format = "C0"
        DataGridViewCellStyle33.NullValue = Nothing
        Me.producto.DefaultCellStyle = DataGridViewCellStyle33
        Me.producto.HeaderText = "Producto"
        Me.producto.MinimumWidth = 200
        Me.producto.Name = "producto"
        Me.producto.ReadOnly = true
        '
        'preciounidad
        '
        Me.preciounidad.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        DataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle34.Format = "C0"
        DataGridViewCellStyle34.NullValue = "0"
        Me.preciounidad.DefaultCellStyle = DataGridViewCellStyle34
        Me.preciounidad.HeaderText = "Precio"
        Me.preciounidad.MinimumWidth = 77
        Me.preciounidad.Name = "preciounidad"
        Me.preciounidad.ReadOnly = true
        Me.preciounidad.Width = 77
        '
        'total
        '
        Me.total.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        DataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle35.Format = "C0"
        DataGridViewCellStyle35.NullValue = "0"
        Me.total.DefaultCellStyle = DataGridViewCellStyle35
        Me.total.HeaderText = "Total"
        Me.total.MinimumWidth = 77
        Me.total.Name = "total"
        Me.total.ReadOnly = true
        Me.total.Width = 77
        '
        'totaliva
        '
        Me.totaliva.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.totaliva.HeaderText = "IVA"
        Me.totaliva.Name = "totaliva"
        Me.totaliva.ReadOnly = true
        Me.totaliva.Visible = false
        Me.totaliva.Width = 58
        '
        'espromo
        '
        Me.espromo.HeaderText = "espromo"
        Me.espromo.Name = "espromo"
        Me.espromo.ReadOnly = true
        Me.espromo.Visible = false
        '
        'um
        '
        Me.um.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.um.HeaderText = "um"
        Me.um.Name = "um"
        Me.um.ReadOnly = true
        Me.um.Visible = false
        '
        'coddepto
        '
        Me.coddepto.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.coddepto.HeaderText = "coddepto"
        Me.coddepto.Name = "coddepto"
        Me.coddepto.ReadOnly = true
        Me.coddepto.Visible = false
        '
        'costo
        '
        Me.costo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.costo.HeaderText = "costo"
        Me.costo.Name = "costo"
        Me.costo.ReadOnly = true
        Me.costo.Visible = false
        '
        'exento
        '
        Me.exento.HeaderText = "exento"
        Me.exento.Name = "exento"
        Me.exento.ReadOnly = true
        Me.exento.Visible = false
        '
        'codImp1
        '
        Me.codImp1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.codImp1.HeaderText = "codImp1"
        Me.codImp1.Name = "codImp1"
        Me.codImp1.ReadOnly = true
        Me.codImp1.Visible = false
        '
        'codImp2
        '
        Me.codImp2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.codImp2.HeaderText = "codImp2"
        Me.codImp2.Name = "codImp2"
        Me.codImp2.ReadOnly = true
        Me.codImp2.Visible = false
        '
        'codImp3
        '
        Me.codImp3.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.codImp3.HeaderText = "codImp3"
        Me.codImp3.Name = "codImp3"
        Me.codImp3.ReadOnly = true
        Me.codImp3.Visible = false
        '
        'Neto
        '
        Me.Neto.HeaderText = "Neto"
        Me.Neto.Name = "Neto"
        Me.Neto.ReadOnly = true
        Me.Neto.Visible = false
        '
        'ProdPromos
        '
        Me.ProdPromos.HeaderText = "ProdPromos"
        Me.ProdPromos.Name = "ProdPromos"
        Me.ProdPromos.Visible = false
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 161!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66.87116!))
        Me.TableLayoutPanel1.Controls.Add(Me.LblTotalIva, 1, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Label5, 0, 1)
        Me.TableLayoutPanel1.Controls.Add(Me.Label4, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.LblTotalBase, 1, 0)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(3, 292)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 2
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(494, 62)
        Me.TableLayoutPanel1.TabIndex = 4
        '
        'LblTotalIva
        '
        Me.LblTotalIva.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LblTotalIva.Font = New System.Drawing.Font("Arial", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblTotalIva.ForeColor = System.Drawing.Color.Black
        Me.LblTotalIva.Location = New System.Drawing.Point(417, 33)
        Me.LblTotalIva.Name = "LblTotalIva"
        Me.LblTotalIva.Size = New System.Drawing.Size(73, 26)
        Me.LblTotalIva.TabIndex = 7
        Me.LblTotalIva.Text = "0"
        Me.LblTotalIva.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Font = New System.Drawing.Font("Arial", 7!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label5.ForeColor = System.Drawing.Color.DimGray
        Me.Label5.Location = New System.Drawing.Point(4, 31)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(21, 12)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "IVA"
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Font = New System.Drawing.Font("Arial", 7!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label4.ForeColor = System.Drawing.Color.DimGray
        Me.Label4.Location = New System.Drawing.Point(4, 1)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(73, 12)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "MONTO BASE"
        '
        'LblTotalBase
        '
        Me.LblTotalBase.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LblTotalBase.Font = New System.Drawing.Font("Arial", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblTotalBase.ForeColor = System.Drawing.Color.Black
        Me.LblTotalBase.Location = New System.Drawing.Point(417, 2)
        Me.LblTotalBase.Name = "LblTotalBase"
        Me.LblTotalBase.Size = New System.Drawing.Size(73, 26)
        Me.LblTotalBase.TabIndex = 6
        Me.LblTotalBase.Text = "0"
        Me.LblTotalBase.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Panel4
        '
        Me.Panel4.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.Label13)
        Me.Panel4.Controls.Add(Me.Label2)
        Me.Panel4.Controls.Add(Me.LblTotal)
        Me.Panel4.Location = New System.Drawing.Point(3, 360)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(494, 51)
        Me.Panel4.TabIndex = 1
        '
        'Label13
        '
        Me.Label13.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.Label13.Font = New System.Drawing.Font("Arial Rounded MT Bold", 25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label13.Location = New System.Drawing.Point(246, 6)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(46, 40)
        Me.Label13.TabIndex = 3
        Me.Label13.Text = "$"
        Me.Label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label2.ForeColor = System.Drawing.Color.DimGray
        Me.Label2.Location = New System.Drawing.Point(3, 6)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(97, 14)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "TOTAL A PAGAR:"
        '
        'LblTotal
        '
        Me.LblTotal.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LblTotal.Font = New System.Drawing.Font("Arial Rounded MT Bold", 25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblTotal.Location = New System.Drawing.Point(298, 6)
        Me.LblTotal.Name = "LblTotal"
        Me.LblTotal.Size = New System.Drawing.Size(191, 40)
        Me.LblTotal.TabIndex = 0
        Me.LblTotal.Text = "0"
        Me.LblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'BtnPagar
        '
        Me.BtnPagar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.BtnPagar.BackColor = System.Drawing.Color.Firebrick
        Me.BtnPagar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.BtnPagar.FlatAppearance.BorderSize = 0
        Me.BtnPagar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnPagar.Font = New System.Drawing.Font("Microsoft Sans Serif", 15!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnPagar.ForeColor = System.Drawing.Color.White
        Me.BtnPagar.Location = New System.Drawing.Point(3, 417)
        Me.BtnPagar.Name = "BtnPagar"
        Me.BtnPagar.Size = New System.Drawing.Size(495, 48)
        Me.BtnPagar.TabIndex = 3
        Me.BtnPagar.Text = "PAGAR"
        Me.BtnPagar.UseVisualStyleBackColor = false
        '
        'TxtBusqueda
        '
        Me.TxtBusqueda.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtBusqueda.Font = New System.Drawing.Font("Microsoft Sans Serif", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtBusqueda.ForeColor = System.Drawing.Color.DimGray
        Me.TxtBusqueda.Location = New System.Drawing.Point(73, 14)
        Me.TxtBusqueda.Margin = New System.Windows.Forms.Padding(5)
        Me.TxtBusqueda.Name = "TxtBusqueda"
        Me.TxtBusqueda.Size = New System.Drawing.Size(270, 23)
        Me.TxtBusqueda.TabIndex = 0
        '
        'Panel5
        '
        Me.Panel5.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.Panel5.BackColor = System.Drawing.Color.Silver
        Me.Panel5.Controls.Add(Me.LblVendedor)
        Me.Panel5.Controls.Add(Me.BtnVendedor)
        Me.Panel5.Controls.Add(Me.LblTurnoNombre)
        Me.Panel5.Controls.Add(Me.Label3)
        Me.Panel5.Controls.Add(Me.TxtNroBoleta)
        Me.Panel5.Controls.Add(Me.Label7)
        Me.Panel5.Controls.Add(Me.SplitContainer1)
        Me.Panel5.Controls.Add(Me.Panel1)
        Me.Panel5.Controls.Add(Me.BtnMenu)
        Me.Panel5.Controls.Add(Me.PanelClientes)
        Me.Panel5.Location = New System.Drawing.Point(12, 12)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(1015, 597)
        Me.Panel5.TabIndex = 6
        '
        'LblVendedor
        '
        Me.LblVendedor.AutoSize = true
        Me.LblVendedor.Font = New System.Drawing.Font("Arial", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblVendedor.Location = New System.Drawing.Point(391, 47)
        Me.LblVendedor.Name = "LblVendedor"
        Me.LblVendedor.Size = New System.Drawing.Size(115, 19)
        Me.LblVendedor.TabIndex = 34
        Me.LblVendedor.Text = "CodVendedor"
        Me.LblVendedor.Visible = false
        '
        'BtnVendedor
        '
        Me.BtnVendedor.BackColor = System.Drawing.Color.DarkOrange
        Me.BtnVendedor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.BtnVendedor.FlatAppearance.BorderSize = 0
        Me.BtnVendedor.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnVendedor.Font = New System.Drawing.Font("Microsoft Sans Serif", 15!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnVendedor.ForeColor = System.Drawing.Color.White
        Me.BtnVendedor.Location = New System.Drawing.Point(336, 5)
        Me.BtnVendedor.Name = "BtnVendedor"
        Me.BtnVendedor.Size = New System.Drawing.Size(279, 33)
        Me.BtnVendedor.TabIndex = 33
        Me.BtnVendedor.Text = "VENDEDOR"
        Me.BtnVendedor.UseVisualStyleBackColor = false
        '
        'LblTurnoNombre
        '
        Me.LblTurnoNombre.AutoSize = true
        Me.LblTurnoNombre.Font = New System.Drawing.Font("Arial", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblTurnoNombre.Location = New System.Drawing.Point(624, 9)
        Me.LblTurnoNombre.Name = "LblTurnoNombre"
        Me.LblTurnoNombre.Size = New System.Drawing.Size(113, 19)
        Me.LblTurnoNombre.TabIndex = 32
        Me.LblTurnoNombre.Text = "nombreTurno"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Font = New System.Drawing.Font("Arial", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label3.Location = New System.Drawing.Point(241, 11)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(89, 19)
        Me.Label3.TabIndex = 31
        Me.Label3.Text = "Atendedor"
        '
        'TxtNroBoleta
        '
        Me.TxtNroBoleta.Font = New System.Drawing.Font("Microsoft Sans Serif", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtNroBoleta.Location = New System.Drawing.Point(106, 8)
        Me.TxtNroBoleta.Name = "TxtNroBoleta"
        Me.TxtNroBoleta.ReadOnly = true
        Me.TxtNroBoleta.Size = New System.Drawing.Size(114, 23)
        Me.TxtNroBoleta.TabIndex = 30
        Me.TxtNroBoleta.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label7
        '
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 13!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label7.Location = New System.Drawing.Point(2, 10)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(108, 23)
        Me.Label7.TabIndex = 28
        Me.Label7.Text = "Nro. Boleta:"
        '
        'SplitContainer1
        '
        Me.SplitContainer1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.SplitContainer1.Location = New System.Drawing.Point(3, 119)
        Me.SplitContainer1.Name = "SplitContainer1"
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.TabsProductos)
        Me.SplitContainer1.Panel1.Controls.Add(Me.TableLayoutPanel3)
        Me.SplitContainer1.Panel1.Controls.Add(Me.TxtBusqueda)
        Me.SplitContainer1.Panel1.Controls.Add(Me.BtnAñadir)
        Me.SplitContainer1.Panel1.Controls.Add(Me.TxtCantidad)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.Panel2)
        Me.SplitContainer1.Size = New System.Drawing.Size(1012, 475)
        Me.SplitContainer1.SplitterDistance = 498
        Me.SplitContainer1.TabIndex = 27
        '
        'TabsProductos
        '
        Me.TabsProductos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.TabsProductos.Controls.Add(Me.TabPage1)
        Me.TabsProductos.Controls.Add(Me.TabPage2)
        Me.TabsProductos.Controls.Add(Me.TabPage5)
        Me.TabsProductos.Controls.Add(Me.TabPage3)
        Me.TabsProductos.Controls.Add(Me.TabPage4)
        Me.TabsProductos.ItemSize = New System.Drawing.Size(120, 30)
        Me.TabsProductos.Location = New System.Drawing.Point(0, 45)
        Me.TabsProductos.Name = "TabsProductos"
        Me.TabsProductos.SelectedIndex = 0
        Me.TabsProductos.Size = New System.Drawing.Size(502, 390)
        Me.TabsProductos.SizeMode = System.Windows.Forms.TabSizeMode.Fixed
        Me.TabsProductos.TabIndex = 12
        '
        'TabPage1
        '
        Me.TabPage1.AutoScroll = true
        Me.TabPage1.BackColor = System.Drawing.Color.Transparent
        Me.TabPage1.Controls.Add(Me.PanelMasVendidos)
        Me.TabPage1.Controls.Add(Me.LblRangoMasVendido)
        Me.TabPage1.Location = New System.Drawing.Point(4, 34)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(494, 352)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "MÁS VENDIDOS"
        '
        'PanelMasVendidos
        '
        Me.PanelMasVendidos.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.PanelMasVendidos.AutoScroll = true
        Me.PanelMasVendidos.Location = New System.Drawing.Point(0, -10)
        Me.PanelMasVendidos.Name = "PanelMasVendidos"
        Me.PanelMasVendidos.Size = New System.Drawing.Size(479, 325)
        Me.PanelMasVendidos.TabIndex = 32
        '
        'LblRangoMasVendido
        '
        Me.LblRangoMasVendido.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.LblRangoMasVendido.AutoSize = true
        Me.LblRangoMasVendido.Location = New System.Drawing.Point(3, 336)
        Me.LblRangoMasVendido.Name = "LblRangoMasVendido"
        Me.LblRangoMasVendido.Size = New System.Drawing.Size(279, 13)
        Me.LblRangoMasVendido.TabIndex = 31
        Me.LblRangoMasVendido.Text = "Productos más vendidos desde las 00:00 hasta las 00:00."
        '
        'TabPage2
        '
        Me.TabPage2.AutoScroll = true
        Me.TabPage2.Location = New System.Drawing.Point(4, 34)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Size = New System.Drawing.Size(494, 352)
        Me.TabPage2.TabIndex = 4
        Me.TabPage2.Text = "PROMOCIONES"
        Me.TabPage2.UseVisualStyleBackColor = true
        '
        'TabPage3
        '
        Me.TabPage3.BackColor = System.Drawing.Color.WhiteSmoke
        Me.TabPage3.Controls.Add(Me.TableLayoutPanel2)
        Me.TabPage3.Controls.Add(Me.BtnConsultar)
        Me.TabPage3.Controls.Add(Me.TxtCodProducto)
        Me.TabPage3.Location = New System.Drawing.Point(4, 34)
        Me.TabPage3.Name = "TabPage3"
        Me.TabPage3.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage3.Size = New System.Drawing.Size(494, 352)
        Me.TabPage3.TabIndex = 2
        Me.TabPage3.Text = "CONSULTA PRECIO"
        '
        'TableLayoutPanel2
        '
        Me.TableLayoutPanel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel2.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel2.ColumnCount = 2
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 161!))
        Me.TableLayoutPanel2.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 66.87116!))
        Me.TableLayoutPanel2.Controls.Add(Me.LblCPNeto, 1, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.Label9, 0, 1)
        Me.TableLayoutPanel2.Controls.Add(Me.Label10, 0, 0)
        Me.TableLayoutPanel2.Controls.Add(Me.LblCPProducto, 1, 0)
        Me.TableLayoutPanel2.Location = New System.Drawing.Point(0, 35)
        Me.TableLayoutPanel2.Name = "TableLayoutPanel2"
        Me.TableLayoutPanel2.RowCount = 2
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel2.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20!))
        Me.TableLayoutPanel2.Size = New System.Drawing.Size(494, 62)
        Me.TableLayoutPanel2.TabIndex = 5
        '
        'LblCPNeto
        '
        Me.LblCPNeto.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LblCPNeto.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblCPNeto.ForeColor = System.Drawing.Color.DimGray
        Me.LblCPNeto.Location = New System.Drawing.Point(166, 33)
        Me.LblCPNeto.Name = "LblCPNeto"
        Me.LblCPNeto.Size = New System.Drawing.Size(324, 26)
        Me.LblCPNeto.TabIndex = 7
        Me.LblCPNeto.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label9
        '
        Me.Label9.AutoSize = true
        Me.Label9.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label9.ForeColor = System.Drawing.Color.DimGray
        Me.Label9.Location = New System.Drawing.Point(4, 31)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(73, 15)
        Me.Label9.TabIndex = 5
        Me.Label9.Text = "Precio Neto"
        '
        'Label10
        '
        Me.Label10.AutoSize = true
        Me.Label10.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label10.ForeColor = System.Drawing.Color.DimGray
        Me.Label10.Location = New System.Drawing.Point(4, 1)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(59, 15)
        Me.Label10.TabIndex = 3
        Me.Label10.Text = "Producto"
        '
        'LblCPProducto
        '
        Me.LblCPProducto.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LblCPProducto.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblCPProducto.ForeColor = System.Drawing.Color.DimGray
        Me.LblCPProducto.Location = New System.Drawing.Point(166, 2)
        Me.LblCPProducto.Name = "LblCPProducto"
        Me.LblCPProducto.Size = New System.Drawing.Size(324, 26)
        Me.LblCPProducto.TabIndex = 6
        Me.LblCPProducto.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'BtnConsultar
        '
        Me.BtnConsultar.BackColor = System.Drawing.Color.DodgerBlue
        Me.BtnConsultar.FlatAppearance.BorderSize = 0
        Me.BtnConsultar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnConsultar.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnConsultar.ForeColor = System.Drawing.Color.White
        Me.BtnConsultar.Location = New System.Drawing.Point(217, 6)
        Me.BtnConsultar.Name = "BtnConsultar"
        Me.BtnConsultar.Size = New System.Drawing.Size(104, 23)
        Me.BtnConsultar.TabIndex = 1
        Me.BtnConsultar.Text = "Consultar"
        Me.BtnConsultar.UseVisualStyleBackColor = false
        '
        'TxtCodProducto
        '
        Me.TxtCodProducto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.TxtCodProducto.Font = New System.Drawing.Font("Arial", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtCodProducto.ForeColor = System.Drawing.Color.DimGray
        Me.TxtCodProducto.Location = New System.Drawing.Point(6, 6)
        Me.TxtCodProducto.Name = "TxtCodProducto"
        Me.TxtCodProducto.Size = New System.Drawing.Size(205, 23)
        Me.TxtCodProducto.TabIndex = 0
        Me.TxtCodProducto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'TabPage4
        '
        Me.TabPage4.AutoScroll = true
        Me.TabPage4.Location = New System.Drawing.Point(4, 34)
        Me.TabPage4.Name = "TabPage4"
        Me.TabPage4.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage4.Size = New System.Drawing.Size(494, 352)
        Me.TabPage4.TabIndex = 3
        Me.TabPage4.Text = "PRODUCTOS"
        Me.TabPage4.UseVisualStyleBackColor = true
        '
        'TableLayoutPanel3
        '
        Me.TableLayoutPanel3.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel3.BackColor = System.Drawing.Color.Gainsboro
        Me.TableLayoutPanel3.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.[Single]
        Me.TableLayoutPanel3.ColumnCount = 2
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.56557!))
        Me.TableLayoutPanel3.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 51.43443!))
        Me.TableLayoutPanel3.Controls.Add(Me.LblTurno, 1, 0)
        Me.TableLayoutPanel3.Controls.Add(Me.Label6, 0, 0)
        Me.TableLayoutPanel3.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.TableLayoutPanel3.Location = New System.Drawing.Point(7, 437)
        Me.TableLayoutPanel3.Name = "TableLayoutPanel3"
        Me.TableLayoutPanel3.RowCount = 1
        Me.TableLayoutPanel3.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46!))
        Me.TableLayoutPanel3.Size = New System.Drawing.Size(489, 32)
        Me.TableLayoutPanel3.TabIndex = 18
        '
        'LblTurno
        '
        Me.LblTurno.Anchor = System.Windows.Forms.AnchorStyles.Right
        Me.LblTurno.Font = New System.Drawing.Font("Arial", 10!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblTurno.ForeColor = System.Drawing.Color.Black
        Me.LblTurno.Location = New System.Drawing.Point(241, 14)
        Me.LblTurno.Name = "LblTurno"
        Me.LblTurno.Size = New System.Drawing.Size(244, 20)
        Me.LblTurno.TabIndex = 8
        Me.LblTurno.Text = "27/08/2024"
        Me.LblTurno.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Font = New System.Drawing.Font("Arial", 7!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label6.ForeColor = System.Drawing.Color.DimGray
        Me.Label6.Location = New System.Drawing.Point(4, 1)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(76, 12)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "FECHA TURNO"
        '
        'BtnAñadir
        '
        Me.BtnAñadir.BackColor = System.Drawing.Color.DodgerBlue
        Me.BtnAñadir.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.BtnAñadir.FlatAppearance.BorderSize = 0
        Me.BtnAñadir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnAñadir.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnAñadir.ForeColor = System.Drawing.Color.White
        Me.BtnAñadir.Location = New System.Drawing.Point(346, 14)
        Me.BtnAñadir.Name = "BtnAñadir"
        Me.BtnAñadir.Size = New System.Drawing.Size(77, 23)
        Me.BtnAñadir.TabIndex = 6
        Me.BtnAñadir.Text = "Añadir"
        Me.BtnAñadir.UseVisualStyleBackColor = false
        '
        'TxtCantidad
        '
        Me.TxtCantidad.Font = New System.Drawing.Font("Microsoft Sans Serif", 10!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.TxtCantidad.ForeColor = System.Drawing.Color.DimGray
        Me.TxtCantidad.Location = New System.Drawing.Point(13, 14)
        Me.TxtCantidad.Margin = New System.Windows.Forms.Padding(5)
        Me.TxtCantidad.Name = "TxtCantidad"
        Me.TxtCantidad.Size = New System.Drawing.Size(50, 23)
        Me.TxtCantidad.TabIndex = 17
        Me.TxtCantidad.Text = "1"
        Me.TxtCantidad.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.RdBoleta)
        Me.Panel1.Controls.Add(Me.RdGDespacho)
        Me.Panel1.Controls.Add(Me.RdFactura)
        Me.Panel1.Location = New System.Drawing.Point(3, 47)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(333, 39)
        Me.Panel1.TabIndex = 22
        '
        'RdBoleta
        '
        Me.RdBoleta.Appearance = System.Windows.Forms.Appearance.Button
        Me.RdBoleta.BackColor = System.Drawing.Color.Green
        Me.RdBoleta.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.RdBoleta.FlatAppearance.BorderSize = 0
        Me.RdBoleta.FlatAppearance.CheckedBackColor = System.Drawing.Color.Blue
        Me.RdBoleta.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Blue
        Me.RdBoleta.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Blue
        Me.RdBoleta.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RdBoleta.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.RdBoleta.ForeColor = System.Drawing.Color.White
        Me.RdBoleta.Location = New System.Drawing.Point(3, 3)
        Me.RdBoleta.Name = "RdBoleta"
        Me.RdBoleta.Size = New System.Drawing.Size(104, 34)
        Me.RdBoleta.TabIndex = 19
        Me.RdBoleta.Text = "BOLETA"
        Me.RdBoleta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.RdBoleta.UseVisualStyleBackColor = false
        '
        'RdGDespacho
        '
        Me.RdGDespacho.Appearance = System.Windows.Forms.Appearance.Button
        Me.RdGDespacho.BackColor = System.Drawing.Color.Green
        Me.RdGDespacho.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.RdGDespacho.FlatAppearance.BorderSize = 0
        Me.RdGDespacho.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RdGDespacho.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.RdGDespacho.ForeColor = System.Drawing.Color.White
        Me.RdGDespacho.Location = New System.Drawing.Point(223, 3)
        Me.RdGDespacho.Name = "RdGDespacho"
        Me.RdGDespacho.Size = New System.Drawing.Size(104, 34)
        Me.RdGDespacho.TabIndex = 21
        Me.RdGDespacho.Text = "G. DESPACHO"
        Me.RdGDespacho.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.RdGDespacho.UseVisualStyleBackColor = false
        '
        'RdFactura
        '
        Me.RdFactura.Appearance = System.Windows.Forms.Appearance.Button
        Me.RdFactura.BackColor = System.Drawing.Color.Green
        Me.RdFactura.CheckAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.RdFactura.FlatAppearance.BorderSize = 0
        Me.RdFactura.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.RdFactura.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.RdFactura.ForeColor = System.Drawing.Color.White
        Me.RdFactura.Location = New System.Drawing.Point(113, 3)
        Me.RdFactura.Name = "RdFactura"
        Me.RdFactura.Size = New System.Drawing.Size(104, 34)
        Me.RdFactura.TabIndex = 20
        Me.RdFactura.Text = "FACTURA"
        Me.RdFactura.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.RdFactura.UseVisualStyleBackColor = false
        '
        'BtnMenu
        '
        Me.BtnMenu.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.BtnMenu.BackColor = System.Drawing.Color.DarkOrange
        Me.BtnMenu.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnMenu.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.BtnMenu.FlatAppearance.BorderSize = 0
        Me.BtnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnMenu.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnMenu.ForeColor = System.Drawing.Color.White
        Me.BtnMenu.Location = New System.Drawing.Point(902, 3)
        Me.BtnMenu.Name = "BtnMenu"
        Me.BtnMenu.Size = New System.Drawing.Size(110, 35)
        Me.BtnMenu.TabIndex = 11
        Me.BtnMenu.Text = "MENÚ"
        Me.BtnMenu.UseVisualStyleBackColor = false
        '
        'PanelClientes
        '
        Me.PanelClientes.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.PanelClientes.BackColor = System.Drawing.Color.Gainsboro
        Me.PanelClientes.Controls.Add(Me.TableLayoutPanel4)
        Me.PanelClientes.Controls.Add(Me.BtnQuitarClienteSeleccionado)
        Me.PanelClientes.Controls.Add(Me.BtnCambiarClienteSeleccionado)
        Me.PanelClientes.Location = New System.Drawing.Point(510, 44)
        Me.PanelClientes.Name = "PanelClientes"
        Me.PanelClientes.Size = New System.Drawing.Size(498, 69)
        Me.PanelClientes.TabIndex = 26
        Me.PanelClientes.Visible = false
        '
        'TableLayoutPanel4
        '
        Me.TableLayoutPanel4.BackColor = System.Drawing.Color.Gainsboro
        Me.TableLayoutPanel4.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Outset
        Me.TableLayoutPanel4.ColumnCount = 2
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.53991!))
        Me.TableLayoutPanel4.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54.46009!))
        Me.TableLayoutPanel4.Controls.Add(Me.Label1, 0, 0)
        Me.TableLayoutPanel4.Controls.Add(Me.Label11, 0, 1)
        Me.TableLayoutPanel4.Controls.Add(Me.Label12, 0, 2)
        Me.TableLayoutPanel4.Controls.Add(Me.LblRutClienteSeleccionado, 1, 1)
        Me.TableLayoutPanel4.Controls.Add(Me.LblRSClienteSeleccionado, 1, 2)
        Me.TableLayoutPanel4.Location = New System.Drawing.Point(6, 0)
        Me.TableLayoutPanel4.Name = "TableLayoutPanel4"
        Me.TableLayoutPanel4.RowCount = 3
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50!))
        Me.TableLayoutPanel4.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20!))
        Me.TableLayoutPanel4.Size = New System.Drawing.Size(428, 69)
        Me.TableLayoutPanel4.TabIndex = 26
        '
        'Label1
        '
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte), true)
        Me.Label1.Location = New System.Drawing.Point(5, 2)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(186, 16)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "CLIENTE SELECCIONADO"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label11
        '
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label11.Location = New System.Drawing.Point(5, 20)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(186, 22)
        Me.Label11.TabIndex = 1
        Me.Label11.Text = "RUT"
        Me.Label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label12
        '
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.Label12.Location = New System.Drawing.Point(5, 44)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(186, 19)
        Me.Label12.TabIndex = 2
        Me.Label12.Text = "Razón Social"
        Me.Label12.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblRutClienteSeleccionado
        '
        Me.LblRutClienteSeleccionado.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblRutClienteSeleccionado.Location = New System.Drawing.Point(199, 20)
        Me.LblRutClienteSeleccionado.Name = "LblRutClienteSeleccionado"
        Me.LblRutClienteSeleccionado.Size = New System.Drawing.Size(181, 17)
        Me.LblRutClienteSeleccionado.TabIndex = 3
        Me.LblRutClienteSeleccionado.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'LblRSClienteSeleccionado
        '
        Me.LblRSClienteSeleccionado.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.LblRSClienteSeleccionado.Location = New System.Drawing.Point(199, 44)
        Me.LblRSClienteSeleccionado.Name = "LblRSClienteSeleccionado"
        Me.LblRSClienteSeleccionado.Size = New System.Drawing.Size(181, 17)
        Me.LblRSClienteSeleccionado.TabIndex = 4
        Me.LblRSClienteSeleccionado.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'BtnQuitarClienteSeleccionado
        '
        Me.BtnQuitarClienteSeleccionado.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.BtnQuitarClienteSeleccionado.BackColor = System.Drawing.Color.Firebrick
        Me.BtnQuitarClienteSeleccionado.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.BtnQuitarClienteSeleccionado.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnQuitarClienteSeleccionado.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.BtnQuitarClienteSeleccionado.FlatAppearance.BorderSize = 0
        Me.BtnQuitarClienteSeleccionado.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnQuitarClienteSeleccionado.Font = New System.Drawing.Font("Arial", 12!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnQuitarClienteSeleccionado.ForeColor = System.Drawing.Color.White
        Me.BtnQuitarClienteSeleccionado.Location = New System.Drawing.Point(452, 36)
        Me.BtnQuitarClienteSeleccionado.Name = "BtnQuitarClienteSeleccionado"
        Me.BtnQuitarClienteSeleccionado.Size = New System.Drawing.Size(36, 24)
        Me.BtnQuitarClienteSeleccionado.TabIndex = 25
        Me.BtnQuitarClienteSeleccionado.TabStop = false
        Me.BtnQuitarClienteSeleccionado.Text = "X"
        Me.BtnQuitarClienteSeleccionado.UseVisualStyleBackColor = false
        '
        'BtnCambiarClienteSeleccionado
        '
        Me.BtnCambiarClienteSeleccionado.Anchor = System.Windows.Forms.AnchorStyles.Top
        Me.BtnCambiarClienteSeleccionado.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.BtnCambiarClienteSeleccionado.BackgroundImage = CType(resources.GetObject("BtnCambiarClienteSeleccionado.BackgroundImage"),System.Drawing.Image)
        Me.BtnCambiarClienteSeleccionado.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center
        Me.BtnCambiarClienteSeleccionado.Cursor = System.Windows.Forms.Cursors.Hand
        Me.BtnCambiarClienteSeleccionado.FlatAppearance.BorderColor = System.Drawing.Color.Black
        Me.BtnCambiarClienteSeleccionado.FlatAppearance.BorderSize = 0
        Me.BtnCambiarClienteSeleccionado.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnCambiarClienteSeleccionado.Font = New System.Drawing.Font("Arial", 8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnCambiarClienteSeleccionado.ForeColor = System.Drawing.Color.White
        Me.BtnCambiarClienteSeleccionado.Location = New System.Drawing.Point(452, 7)
        Me.BtnCambiarClienteSeleccionado.Name = "BtnCambiarClienteSeleccionado"
        Me.BtnCambiarClienteSeleccionado.Size = New System.Drawing.Size(37, 23)
        Me.BtnCambiarClienteSeleccionado.TabIndex = 24
        Me.BtnCambiarClienteSeleccionado.UseVisualStyleBackColor = false
        '
        'Timer1
        '
        '
        'PrintBoleta
        '
        '
        'PrintDTE
        '
        '
        'TabPage5
        '
        Me.TabPage5.Controls.Add(Me.PanelRapido)
        Me.TabPage5.Location = New System.Drawing.Point(4, 34)
        Me.TabPage5.Name = "TabPage5"
        Me.TabPage5.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage5.Size = New System.Drawing.Size(494, 352)
        Me.TabPage5.TabIndex = 5
        Me.TabPage5.Text = "MENÚ RÁPIDO"
        Me.TabPage5.UseVisualStyleBackColor = true
        '
        'PanelRapido
        '
        Me.PanelRapido.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom)  _
            Or System.Windows.Forms.AnchorStyles.Left)  _
            Or System.Windows.Forms.AnchorStyles.Right),System.Windows.Forms.AnchorStyles)
        Me.PanelRapido.AutoScroll = true
        Me.PanelRapido.Location = New System.Drawing.Point(0, 0)
        Me.PanelRapido.Name = "PanelRapido"
        Me.PanelRapido.Size = New System.Drawing.Size(479, 325)
        Me.PanelRapido.TabIndex = 33
        '
        'Caja
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer), CType(CType(64,Byte),Integer))
        Me.ClientSize = New System.Drawing.Size(1039, 621)
        Me.Controls.Add(Me.Panel5)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None
        Me.KeyPreview = true
        Me.Name = "Caja"
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.Text = "Caja"
        Me.TopMost = true
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.Panel2.ResumeLayout(false)
        CType(Me.DgvPdctosAgregados,System.ComponentModel.ISupportInitialize).EndInit
        Me.TableLayoutPanel1.ResumeLayout(false)
        Me.TableLayoutPanel1.PerformLayout
        Me.Panel4.ResumeLayout(false)
        Me.Panel4.PerformLayout
        Me.Panel5.ResumeLayout(false)
        Me.Panel5.PerformLayout
        Me.SplitContainer1.Panel1.ResumeLayout(false)
        Me.SplitContainer1.Panel1.PerformLayout
        Me.SplitContainer1.Panel2.ResumeLayout(false)
        CType(Me.SplitContainer1,System.ComponentModel.ISupportInitialize).EndInit
        Me.SplitContainer1.ResumeLayout(false)
        Me.TabsProductos.ResumeLayout(false)
        Me.TabPage1.ResumeLayout(false)
        Me.TabPage1.PerformLayout
        Me.TabPage3.ResumeLayout(false)
        Me.TabPage3.PerformLayout
        Me.TableLayoutPanel2.ResumeLayout(false)
        Me.TableLayoutPanel2.PerformLayout
        Me.TableLayoutPanel3.ResumeLayout(false)
        Me.TableLayoutPanel3.PerformLayout
        Me.Panel1.ResumeLayout(false)
        Me.PanelClientes.ResumeLayout(false)
        Me.TableLayoutPanel4.ResumeLayout(false)
        Me.TabPage5.ResumeLayout(false)
        Me.ResumeLayout(false)

End Sub
    Friend WithEvents BtnPagar As Button
    Friend WithEvents TxtBusqueda As TextBox
    Friend WithEvents LblTotal As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Label2 As Label
    Friend WithEvents Panel5 As Panel
    Friend WithEvents BtnAñadir As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Label5 As Label
    Friend WithEvents LblTotalIva As Label
    Friend WithEvents LblTotalBase As Label
    Friend WithEvents DgvPdctosAgregados As DataGridView
    Friend WithEvents BtnMenu As Button
    Friend WithEvents TabsProductos As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage4 As TabPage
    Friend WithEvents TxtCantidad As TextBox
    Friend WithEvents Timer1 As Timer
    Friend WithEvents TableLayoutPanel3 As TableLayoutPanel
    Friend WithEvents Label6 As Label
    Friend WithEvents LblTurno As Label
    Friend WithEvents RdBoleta As RadioButton
    Friend WithEvents RdGDespacho As RadioButton
    Friend WithEvents RdFactura As RadioButton
    Friend WithEvents TabPage3 As TabPage
    Friend WithEvents TxtCodProducto As TextBox
    Friend WithEvents BtnConsultar As Button
    Friend WithEvents TableLayoutPanel2 As TableLayoutPanel
    Friend WithEvents LblCPNeto As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents LblCPProducto As Label
    Friend WithEvents BtnQuitarClienteSeleccionado As Button
    Friend WithEvents BtnCambiarClienteSeleccionado As Button
    Friend WithEvents PanelClientes As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents Panel1 As Panel
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents Label7 As Label
    Friend WithEvents TxtNroBoleta As TextBox
    Friend WithEvents PrintBoleta As Printing.PrintDocument
    Friend WithEvents Label13 As Label
    Friend WithEvents LblRangoMasVendido As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents LblTurnoNombre As Label
    Friend WithEvents TableLayoutPanel4 As TableLayoutPanel
    Friend WithEvents Label1 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents LblRutClienteSeleccionado As Label
    Friend WithEvents LblRSClienteSeleccionado As Label
    Friend WithEvents PrintDTE As Printing.PrintDocument
    Friend WithEvents BtnVendedor As Button
    Friend WithEvents LblVendedor As Label
    Friend WithEvents idproducto As DataGridViewTextBoxColumn
    Friend WithEvents chkselect As DataGridViewCheckBoxColumn
    Friend WithEvents eliminar As DataGridViewTextBoxColumn
    Friend WithEvents restart As DataGridViewButtonColumn
    Friend WithEvents cantidad As DataGridViewTextBoxColumn
    Friend WithEvents sumar As DataGridViewButtonColumn
    Friend WithEvents producto As DataGridViewTextBoxColumn
    Friend WithEvents preciounidad As DataGridViewTextBoxColumn
    Friend WithEvents total As DataGridViewTextBoxColumn
    Friend WithEvents totaliva As DataGridViewTextBoxColumn
    Friend WithEvents espromo As DataGridViewTextBoxColumn
    Friend WithEvents um As DataGridViewTextBoxColumn
    Friend WithEvents coddepto As DataGridViewTextBoxColumn
    Friend WithEvents costo As DataGridViewTextBoxColumn
    Friend WithEvents exento As DataGridViewTextBoxColumn
    Friend WithEvents codImp1 As DataGridViewTextBoxColumn
    Friend WithEvents codImp2 As DataGridViewTextBoxColumn
    Friend WithEvents codImp3 As DataGridViewTextBoxColumn
    Friend WithEvents Neto As DataGridViewTextBoxColumn
    Friend WithEvents ProdPromos As DataGridViewTextBoxColumn
    Friend WithEvents PanelMasVendidos As Panel
    Friend WithEvents TabPage5 As TabPage
    Friend WithEvents PanelRapido As Panel
End Class
