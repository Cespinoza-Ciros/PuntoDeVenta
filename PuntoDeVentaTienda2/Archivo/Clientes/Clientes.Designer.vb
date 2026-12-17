<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Clientes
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtRut = New System.Windows.Forms.TextBox()
        Me.TxtDv = New System.Windows.Forms.TextBox()
        Me.TxtRazonSocial = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtAlias = New System.Windows.Forms.TextBox()
        Me.TxtDireccion = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TxtCodPostal = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TxtTelefono = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TxtEmail = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.BtnVerClientes = New System.Windows.Forms.Button()
        Me.CmbComunas = New System.Windows.Forms.ComboBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.BtnNuevo = New System.Windows.Forms.Button()
        Me.ChkVuelta = New System.Windows.Forms.CheckBox()
        Me.BtnEditar = New System.Windows.Forms.Button()
        Me.CmbProvincia = New System.Windows.Forms.ComboBox()
        Me.CmbMensaje = New System.Windows.Forms.ComboBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label18 = New System.Windows.Forms.Label()
        Me.TxtCreditoAprobado = New System.Windows.Forms.TextBox()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.ChkMoroso = New System.Windows.Forms.CheckBox()
        Me.MtxtInteresMora = New System.Windows.Forms.MaskedTextBox()
        Me.Label16 = New System.Windows.Forms.Label()
        Me.MtxtInteresMes = New System.Windows.Forms.MaskedTextBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.RdMayorista = New System.Windows.Forms.RadioButton()
        Me.RdDistribucion = New System.Windows.Forms.RadioButton()
        Me.RdVenta = New System.Windows.Forms.RadioButton()
        Me.TxtDiaPago = New System.Windows.Forms.TextBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.CmbRepartidor = New System.Windows.Forms.ComboBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.CmbCondPago = New System.Windows.Forms.ComboBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.CmbTipoVehiculo = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.CmbGiro = New System.Windows.Forms.ComboBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.BtnCancelar = New System.Windows.Forms.Button()
        Me.BtnEliminar = New System.Windows.Forms.Button()
        Me.TabControl1 = New System.Windows.Forms.TabControl()
        Me.TabPage1 = New System.Windows.Forms.TabPage()
        Me.TabPage2 = New System.Windows.Forms.TabPage()
        Me.BtnSucEliminar = New System.Windows.Forms.Button()
        Me.BtnSucGuardar = New System.Windows.Forms.Button()
        Me.TxtSucCIudad = New System.Windows.Forms.TextBox()
        Me.TxtSucDireccion = New System.Windows.Forms.TextBox()
        Me.TxtSucRazonSocial = New System.Windows.Forms.TextBox()
        Me.TxtSucNumero = New System.Windows.Forms.TextBox()
        Me.LblRutCliente = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.DgvSucursales = New System.Windows.Forms.DataGridView()
        Me.numero = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.razon_social = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.direccion = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ciudad = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.GroupBox1.SuspendLayout
        Me.Panel1.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.TabControl1.SuspendLayout
        Me.TabPage1.SuspendLayout
        Me.TabPage2.SuspendLayout
        CType(Me.DgvSucursales,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(5, 24)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(24, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Rut"
        '
        'TxtRut
        '
        Me.TxtRut.Enabled = false
        Me.TxtRut.Location = New System.Drawing.Point(5, 42)
        Me.TxtRut.MaxLength = 8
        Me.TxtRut.Name = "TxtRut"
        Me.TxtRut.Size = New System.Drawing.Size(86, 20)
        Me.TxtRut.TabIndex = 1
        '
        'TxtDv
        '
        Me.TxtDv.Enabled = false
        Me.TxtDv.Location = New System.Drawing.Point(96, 42)
        Me.TxtDv.Name = "TxtDv"
        Me.TxtDv.Size = New System.Drawing.Size(25, 20)
        Me.TxtDv.TabIndex = 2
        '
        'TxtRazonSocial
        '
        Me.TxtRazonSocial.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtRazonSocial.Location = New System.Drawing.Point(5, 81)
        Me.TxtRazonSocial.Name = "TxtRazonSocial"
        Me.TxtRazonSocial.Size = New System.Drawing.Size(334, 20)
        Me.TxtRazonSocial.TabIndex = 5
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(5, 65)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(70, 13)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "Razón Social"
        '
        'Label3
        '
        Me.Label3.AutoSize = true
        Me.Label3.Location = New System.Drawing.Point(352, 65)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(29, 13)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Alias"
        '
        'TxtAlias
        '
        Me.TxtAlias.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtAlias.Location = New System.Drawing.Point(352, 81)
        Me.TxtAlias.Name = "TxtAlias"
        Me.TxtAlias.Size = New System.Drawing.Size(174, 20)
        Me.TxtAlias.TabIndex = 7
        '
        'TxtDireccion
        '
        Me.TxtDireccion.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.TxtDireccion.Location = New System.Drawing.Point(5, 119)
        Me.TxtDireccion.Name = "TxtDireccion"
        Me.TxtDireccion.Size = New System.Drawing.Size(334, 20)
        Me.TxtDireccion.TabIndex = 9
        '
        'Label4
        '
        Me.Label4.AutoSize = true
        Me.Label4.Location = New System.Drawing.Point(5, 103)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(52, 13)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "Dirección"
        '
        'Label5
        '
        Me.Label5.AutoSize = true
        Me.Label5.Location = New System.Drawing.Point(5, 141)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(95, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Ciudad / Provincia"
        '
        'TxtCodPostal
        '
        Me.TxtCodPostal.Location = New System.Drawing.Point(352, 119)
        Me.TxtCodPostal.Name = "TxtCodPostal"
        Me.TxtCodPostal.Size = New System.Drawing.Size(117, 20)
        Me.TxtCodPostal.TabIndex = 13
        '
        'Label6
        '
        Me.Label6.AutoSize = true
        Me.Label6.Location = New System.Drawing.Point(352, 103)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(72, 13)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Código Postal"
        '
        'TxtTelefono
        '
        Me.TxtTelefono.Location = New System.Drawing.Point(5, 195)
        Me.TxtTelefono.Name = "TxtTelefono"
        Me.TxtTelefono.Size = New System.Drawing.Size(116, 20)
        Me.TxtTelefono.TabIndex = 15
        '
        'Label7
        '
        Me.Label7.AutoSize = true
        Me.Label7.Location = New System.Drawing.Point(5, 179)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(49, 13)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Teléfono"
        '
        'TxtEmail
        '
        Me.TxtEmail.Location = New System.Drawing.Point(127, 195)
        Me.TxtEmail.Name = "TxtEmail"
        Me.TxtEmail.Size = New System.Drawing.Size(167, 20)
        Me.TxtEmail.TabIndex = 17
        '
        'Label8
        '
        Me.Label8.AutoSize = true
        Me.Label8.Location = New System.Drawing.Point(127, 179)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(94, 13)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "Correo Electrónico"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.BtnVerClientes)
        Me.GroupBox1.Controls.Add(Me.CmbComunas)
        Me.GroupBox1.Controls.Add(Me.Label19)
        Me.GroupBox1.Controls.Add(Me.BtnNuevo)
        Me.GroupBox1.Controls.Add(Me.ChkVuelta)
        Me.GroupBox1.Controls.Add(Me.BtnEditar)
        Me.GroupBox1.Controls.Add(Me.CmbProvincia)
        Me.GroupBox1.Controls.Add(Me.CmbMensaje)
        Me.GroupBox1.Controls.Add(Me.Panel1)
        Me.GroupBox1.Controls.Add(Me.MtxtInteresMora)
        Me.GroupBox1.Controls.Add(Me.Label16)
        Me.GroupBox1.Controls.Add(Me.MtxtInteresMes)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.TxtDv)
        Me.GroupBox1.Controls.Add(Me.TxtDiaPago)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.TxtRut)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.CmbRepartidor)
        Me.GroupBox1.Controls.Add(Me.Label12)
        Me.GroupBox1.Controls.Add(Me.CmbCondPago)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.CmbTipoVehiculo)
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.CmbGiro)
        Me.GroupBox1.Controls.Add(Me.TxtAlias)
        Me.GroupBox1.Controls.Add(Me.TxtTelefono)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.TxtEmail)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.TxtRazonSocial)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.TxtCodPostal)
        Me.GroupBox1.Controls.Add(Me.TxtDireccion)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Location = New System.Drawing.Point(5, 7)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(548, 341)
        Me.GroupBox1.TabIndex = 18
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Información de Clientes"
        '
        'BtnVerClientes
        '
        Me.BtnVerClientes.Location = New System.Drawing.Point(130, 36)
        Me.BtnVerClientes.Name = "BtnVerClientes"
        Me.BtnVerClientes.Size = New System.Drawing.Size(91, 30)
        Me.BtnVerClientes.TabIndex = 44
        Me.BtnVerClientes.Text = "Clientes"
        Me.BtnVerClientes.UseVisualStyleBackColor = true
        '
        'CmbComunas
        '
        Me.CmbComunas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbComunas.FormattingEnabled = true
        Me.CmbComunas.Location = New System.Drawing.Point(177, 157)
        Me.CmbComunas.Name = "CmbComunas"
        Me.CmbComunas.Size = New System.Drawing.Size(116, 21)
        Me.CmbComunas.TabIndex = 43
        '
        'Label19
        '
        Me.Label19.AutoSize = true
        Me.Label19.Location = New System.Drawing.Point(177, 141)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(46, 13)
        Me.Label19.TabIndex = 42
        Me.Label19.Text = "Comuna"
        '
        'BtnNuevo
        '
        Me.BtnNuevo.Location = New System.Drawing.Point(433, 10)
        Me.BtnNuevo.Name = "BtnNuevo"
        Me.BtnNuevo.Size = New System.Drawing.Size(100, 30)
        Me.BtnNuevo.TabIndex = 40
        Me.BtnNuevo.Text = "Nuevo Cliente"
        Me.BtnNuevo.UseVisualStyleBackColor = true
        '
        'ChkVuelta
        '
        Me.ChkVuelta.AutoSize = true
        Me.ChkVuelta.Location = New System.Drawing.Point(283, 58)
        Me.ChkVuelta.Name = "ChkVuelta"
        Me.ChkVuelta.Size = New System.Drawing.Size(56, 17)
        Me.ChkVuelta.TabIndex = 39
        Me.ChkVuelta.Text = "Vuelta"
        Me.ChkVuelta.UseVisualStyleBackColor = true
        '
        'BtnEditar
        '
        Me.BtnEditar.Location = New System.Drawing.Point(327, 10)
        Me.BtnEditar.Name = "BtnEditar"
        Me.BtnEditar.Size = New System.Drawing.Size(100, 30)
        Me.BtnEditar.TabIndex = 37
        Me.BtnEditar.Text = "Editar"
        Me.BtnEditar.UseVisualStyleBackColor = true
        Me.BtnEditar.Visible = false
        '
        'CmbProvincia
        '
        Me.CmbProvincia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbProvincia.FormattingEnabled = true
        Me.CmbProvincia.Location = New System.Drawing.Point(5, 157)
        Me.CmbProvincia.Name = "CmbProvincia"
        Me.CmbProvincia.Size = New System.Drawing.Size(167, 21)
        Me.CmbProvincia.TabIndex = 36
        '
        'CmbMensaje
        '
        Me.CmbMensaje.FormattingEnabled = true
        Me.CmbMensaje.Location = New System.Drawing.Point(5, 309)
        Me.CmbMensaje.Name = "CmbMensaje"
        Me.CmbMensaje.Size = New System.Drawing.Size(193, 21)
        Me.CmbMensaje.TabIndex = 35
        '
        'Panel1
        '
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label18)
        Me.Panel1.Controls.Add(Me.TxtCreditoAprobado)
        Me.Panel1.Controls.Add(Me.Label17)
        Me.Panel1.Controls.Add(Me.ChkMoroso)
        Me.Panel1.Location = New System.Drawing.Point(311, 200)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(215, 91)
        Me.Panel1.TabIndex = 34
        '
        'Label18
        '
        Me.Label18.AutoSize = true
        Me.Label18.Location = New System.Drawing.Point(100, 52)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(13, 13)
        Me.Label18.TabIndex = 3
        Me.Label18.Text = "$"
        '
        'TxtCreditoAprobado
        '
        Me.TxtCreditoAprobado.Location = New System.Drawing.Point(115, 49)
        Me.TxtCreditoAprobado.Name = "TxtCreditoAprobado"
        Me.TxtCreditoAprobado.Size = New System.Drawing.Size(96, 20)
        Me.TxtCreditoAprobado.TabIndex = 2
        Me.TxtCreditoAprobado.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label17
        '
        Me.Label17.AutoSize = true
        Me.Label17.Location = New System.Drawing.Point(8, 52)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(89, 13)
        Me.Label17.TabIndex = 1
        Me.Label17.Text = "Crédito Aprobado"
        '
        'ChkMoroso
        '
        Me.ChkMoroso.AutoSize = true
        Me.ChkMoroso.Location = New System.Drawing.Point(8, 18)
        Me.ChkMoroso.Name = "ChkMoroso"
        Me.ChkMoroso.Size = New System.Drawing.Size(61, 17)
        Me.ChkMoroso.TabIndex = 0
        Me.ChkMoroso.Text = "Moroso"
        Me.ChkMoroso.UseVisualStyleBackColor = true
        '
        'MtxtInteresMora
        '
        Me.MtxtInteresMora.Location = New System.Drawing.Point(381, 309)
        Me.MtxtInteresMora.Mask = "00,000"
        Me.MtxtInteresMora.Name = "MtxtInteresMora"
        Me.MtxtInteresMora.Size = New System.Drawing.Size(65, 20)
        Me.MtxtInteresMora.TabIndex = 33
        Me.MtxtInteresMora.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label16
        '
        Me.Label16.AutoSize = true
        Me.Label16.Location = New System.Drawing.Point(381, 294)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(66, 13)
        Me.Label16.TabIndex = 32
        Me.Label16.Text = "Interés Mora"
        '
        'MtxtInteresMes
        '
        Me.MtxtInteresMes.Location = New System.Drawing.Point(311, 309)
        Me.MtxtInteresMes.Mask = "00,000"
        Me.MtxtInteresMes.Name = "MtxtInteresMes"
        Me.MtxtInteresMes.Size = New System.Drawing.Size(65, 20)
        Me.MtxtInteresMes.TabIndex = 31
        Me.MtxtInteresMes.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Label15
        '
        Me.Label15.AutoSize = true
        Me.Label15.Location = New System.Drawing.Point(311, 294)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(62, 13)
        Me.Label15.TabIndex = 30
        Me.Label15.Text = "Interés Mes"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.RdMayorista)
        Me.GroupBox2.Controls.Add(Me.RdDistribucion)
        Me.GroupBox2.Controls.Add(Me.RdVenta)
        Me.GroupBox2.Location = New System.Drawing.Point(311, 144)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(214, 51)
        Me.GroupBox2.TabIndex = 29
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Tipo Precio"
        '
        'RdMayorista
        '
        Me.RdMayorista.AutoSize = true
        Me.RdMayorista.Location = New System.Drawing.Point(137, 19)
        Me.RdMayorista.Name = "RdMayorista"
        Me.RdMayorista.Size = New System.Drawing.Size(70, 17)
        Me.RdMayorista.TabIndex = 2
        Me.RdMayorista.TabStop = true
        Me.RdMayorista.Text = "Mayorista"
        Me.RdMayorista.UseVisualStyleBackColor = true
        '
        'RdDistribucion
        '
        Me.RdDistribucion.AutoSize = true
        Me.RdDistribucion.Location = New System.Drawing.Point(56, 19)
        Me.RdDistribucion.Name = "RdDistribucion"
        Me.RdDistribucion.Size = New System.Drawing.Size(80, 17)
        Me.RdDistribucion.TabIndex = 1
        Me.RdDistribucion.TabStop = true
        Me.RdDistribucion.Text = "Distribución"
        Me.RdDistribucion.UseVisualStyleBackColor = true
        '
        'RdVenta
        '
        Me.RdVenta.AutoSize = true
        Me.RdVenta.Location = New System.Drawing.Point(5, 19)
        Me.RdVenta.Name = "RdVenta"
        Me.RdVenta.Size = New System.Drawing.Size(53, 17)
        Me.RdVenta.TabIndex = 0
        Me.RdVenta.TabStop = true
        Me.RdVenta.Text = "Venta"
        Me.RdVenta.UseVisualStyleBackColor = true
        '
        'TxtDiaPago
        '
        Me.TxtDiaPago.Location = New System.Drawing.Point(203, 309)
        Me.TxtDiaPago.Name = "TxtDiaPago"
        Me.TxtDiaPago.Size = New System.Drawing.Size(91, 20)
        Me.TxtDiaPago.TabIndex = 28
        '
        'Label14
        '
        Me.Label14.AutoSize = true
        Me.Label14.Location = New System.Drawing.Point(203, 294)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(68, 13)
        Me.Label14.TabIndex = 27
        Me.Label14.Text = "Día de Pago"
        '
        'Label13
        '
        Me.Label13.AutoSize = true
        Me.Label13.Location = New System.Drawing.Point(5, 294)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(47, 13)
        Me.Label13.TabIndex = 25
        Me.Label13.Text = "Mensaje"
        '
        'CmbRepartidor
        '
        Me.CmbRepartidor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbRepartidor.FormattingEnabled = true
        Me.CmbRepartidor.Location = New System.Drawing.Point(159, 271)
        Me.CmbRepartidor.Name = "CmbRepartidor"
        Me.CmbRepartidor.Size = New System.Drawing.Size(134, 21)
        Me.CmbRepartidor.TabIndex = 24
        '
        'Label12
        '
        Me.Label12.AutoSize = true
        Me.Label12.Location = New System.Drawing.Point(159, 256)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(56, 13)
        Me.Label12.TabIndex = 23
        Me.Label12.Text = "Repartidor"
        '
        'CmbCondPago
        '
        Me.CmbCondPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbCondPago.FormattingEnabled = true
        Me.CmbCondPago.Location = New System.Drawing.Point(5, 271)
        Me.CmbCondPago.Name = "CmbCondPago"
        Me.CmbCondPago.Size = New System.Drawing.Size(150, 21)
        Me.CmbCondPago.TabIndex = 22
        '
        'Label11
        '
        Me.Label11.AutoSize = true
        Me.Label11.Location = New System.Drawing.Point(5, 256)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(97, 13)
        Me.Label11.TabIndex = 21
        Me.Label11.Text = "Condición de Pago"
        '
        'CmbTipoVehiculo
        '
        Me.CmbTipoVehiculo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTipoVehiculo.FormattingEnabled = true
        Me.CmbTipoVehiculo.Location = New System.Drawing.Point(203, 233)
        Me.CmbTipoVehiculo.Name = "CmbTipoVehiculo"
        Me.CmbTipoVehiculo.Size = New System.Drawing.Size(91, 21)
        Me.CmbTipoVehiculo.TabIndex = 20
        '
        'Label10
        '
        Me.Label10.AutoSize = true
        Me.Label10.Location = New System.Drawing.Point(203, 218)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(74, 13)
        Me.Label10.TabIndex = 19
        Me.Label10.Text = "Tipo Vehículo"
        '
        'CmbGiro
        '
        Me.CmbGiro.FormattingEnabled = true
        Me.CmbGiro.Location = New System.Drawing.Point(5, 233)
        Me.CmbGiro.Name = "CmbGiro"
        Me.CmbGiro.Size = New System.Drawing.Size(193, 21)
        Me.CmbGiro.TabIndex = 18
        '
        'Label9
        '
        Me.Label9.AutoSize = true
        Me.Label9.Location = New System.Drawing.Point(5, 218)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(26, 13)
        Me.Label9.TabIndex = 0
        Me.Label9.Text = "Giro"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(445, 421)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(114, 27)
        Me.Button1.TabIndex = 19
        Me.Button1.Text = "Cerrar"
        Me.Button1.UseVisualStyleBackColor = true
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Location = New System.Drawing.Point(5, 353)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(86, 26)
        Me.BtnGuardar.TabIndex = 20
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = true
        '
        'BtnCancelar
        '
        Me.BtnCancelar.Location = New System.Drawing.Point(101, 353)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(86, 26)
        Me.BtnCancelar.TabIndex = 21
        Me.BtnCancelar.Text = "Cancelar"
        Me.BtnCancelar.UseVisualStyleBackColor = true
        '
        'BtnEliminar
        '
        Me.BtnEliminar.Location = New System.Drawing.Point(325, 353)
        Me.BtnEliminar.Name = "BtnEliminar"
        Me.BtnEliminar.Size = New System.Drawing.Size(86, 26)
        Me.BtnEliminar.TabIndex = 22
        Me.BtnEliminar.Text = "Eliminar"
        Me.BtnEliminar.UseVisualStyleBackColor = true
        '
        'TabControl1
        '
        Me.TabControl1.Controls.Add(Me.TabPage1)
        Me.TabControl1.Controls.Add(Me.TabPage2)
        Me.TabControl1.Location = New System.Drawing.Point(3, 5)
        Me.TabControl1.Name = "TabControl1"
        Me.TabControl1.SelectedIndex = 0
        Me.TabControl1.Size = New System.Drawing.Size(567, 411)
        Me.TabControl1.TabIndex = 23
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.BtnEliminar)
        Me.TabPage1.Controls.Add(Me.GroupBox1)
        Me.TabPage1.Controls.Add(Me.BtnCancelar)
        Me.TabPage1.Controls.Add(Me.BtnGuardar)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(559, 385)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Detalle Cliente"
        Me.TabPage1.UseVisualStyleBackColor = true
        '
        'TabPage2
        '
        Me.TabPage2.Controls.Add(Me.BtnSucEliminar)
        Me.TabPage2.Controls.Add(Me.BtnSucGuardar)
        Me.TabPage2.Controls.Add(Me.TxtSucCIudad)
        Me.TabPage2.Controls.Add(Me.TxtSucDireccion)
        Me.TabPage2.Controls.Add(Me.TxtSucRazonSocial)
        Me.TabPage2.Controls.Add(Me.TxtSucNumero)
        Me.TabPage2.Controls.Add(Me.LblRutCliente)
        Me.TabPage2.Controls.Add(Me.Label20)
        Me.TabPage2.Controls.Add(Me.DgvSucursales)
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(559, 385)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Sucursales"
        Me.TabPage2.UseVisualStyleBackColor = true
        '
        'BtnSucEliminar
        '
        Me.BtnSucEliminar.Location = New System.Drawing.Point(440, 319)
        Me.BtnSucEliminar.Name = "BtnSucEliminar"
        Me.BtnSucEliminar.Size = New System.Drawing.Size(92, 26)
        Me.BtnSucEliminar.TabIndex = 9
        Me.BtnSucEliminar.Text = "Elininar Código"
        Me.BtnSucEliminar.UseVisualStyleBackColor = true
        '
        'BtnSucGuardar
        '
        Me.BtnSucGuardar.Location = New System.Drawing.Point(14, 319)
        Me.BtnSucGuardar.Name = "BtnSucGuardar"
        Me.BtnSucGuardar.Size = New System.Drawing.Size(94, 26)
        Me.BtnSucGuardar.TabIndex = 7
        Me.BtnSucGuardar.Text = "Guardar Cambios"
        Me.BtnSucGuardar.UseVisualStyleBackColor = true
        '
        'TxtSucCIudad
        '
        Me.TxtSucCIudad.Location = New System.Drawing.Point(423, 60)
        Me.TxtSucCIudad.Name = "TxtSucCIudad"
        Me.TxtSucCIudad.Size = New System.Drawing.Size(121, 20)
        Me.TxtSucCIudad.TabIndex = 6
        '
        'TxtSucDireccion
        '
        Me.TxtSucDireccion.Location = New System.Drawing.Point(293, 60)
        Me.TxtSucDireccion.Name = "TxtSucDireccion"
        Me.TxtSucDireccion.Size = New System.Drawing.Size(127, 20)
        Me.TxtSucDireccion.TabIndex = 5
        '
        'TxtSucRazonSocial
        '
        Me.TxtSucRazonSocial.Location = New System.Drawing.Point(83, 60)
        Me.TxtSucRazonSocial.Name = "TxtSucRazonSocial"
        Me.TxtSucRazonSocial.Size = New System.Drawing.Size(205, 20)
        Me.TxtSucRazonSocial.TabIndex = 4
        '
        'TxtSucNumero
        '
        Me.TxtSucNumero.Location = New System.Drawing.Point(8, 60)
        Me.TxtSucNumero.Name = "TxtSucNumero"
        Me.TxtSucNumero.Size = New System.Drawing.Size(71, 20)
        Me.TxtSucNumero.TabIndex = 3
        '
        'LblRutCliente
        '
        Me.LblRutCliente.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.LblRutCliente.Location = New System.Drawing.Point(409, 16)
        Me.LblRutCliente.Name = "LblRutCliente"
        Me.LblRutCliente.Size = New System.Drawing.Size(144, 20)
        Me.LblRutCliente.TabIndex = 2
        Me.LblRutCliente.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'Label20
        '
        Me.Label20.AutoSize = true
        Me.Label20.Location = New System.Drawing.Point(345, 23)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(62, 13)
        Me.Label20.TabIndex = 1
        Me.Label20.Text = "Rut Cliente:"
        '
        'DgvSucursales
        '
        Me.DgvSucursales.AllowUserToAddRows = false
        Me.DgvSucursales.AllowUserToDeleteRows = false
        Me.DgvSucursales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvSucursales.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.numero, Me.razon_social, Me.direccion, Me.ciudad})
        Me.DgvSucursales.Location = New System.Drawing.Point(8, 85)
        Me.DgvSucursales.Name = "DgvSucursales"
        Me.DgvSucursales.ReadOnly = true
        Me.DgvSucursales.RowHeadersVisible = false
        Me.DgvSucursales.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvSucursales.Size = New System.Drawing.Size(550, 229)
        Me.DgvSucursales.TabIndex = 0
        '
        'numero
        '
        Me.numero.Frozen = true
        Me.numero.HeaderText = "Número"
        Me.numero.Name = "numero"
        Me.numero.ReadOnly = true
        Me.numero.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.numero.Width = 80
        '
        'razon_social
        '
        Me.razon_social.Frozen = true
        Me.razon_social.HeaderText = "Razón Social"
        Me.razon_social.Name = "razon_social"
        Me.razon_social.ReadOnly = true
        Me.razon_social.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.razon_social.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.razon_social.Width = 250
        '
        'direccion
        '
        Me.direccion.Frozen = true
        Me.direccion.HeaderText = "Dirección"
        Me.direccion.Name = "direccion"
        Me.direccion.ReadOnly = true
        Me.direccion.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.direccion.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.direccion.Width = 150
        '
        'ciudad
        '
        Me.ciudad.Frozen = true
        Me.ciudad.HeaderText = "Ciudad"
        Me.ciudad.Name = "ciudad"
        Me.ciudad.ReadOnly = true
        Me.ciudad.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.ciudad.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        Me.ciudad.Width = 150
        '
        'Clientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(571, 454)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.TabControl1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.Name = "Clientes"
        Me.Text = "Clientes"
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.Panel1.ResumeLayout(false)
        Me.Panel1.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.TabControl1.ResumeLayout(false)
        Me.TabPage1.ResumeLayout(false)
        Me.TabPage2.ResumeLayout(false)
        Me.TabPage2.PerformLayout
        CType(Me.DgvSucursales,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TxtRut As TextBox
    Friend WithEvents TxtDv As TextBox
    Friend WithEvents TxtRazonSocial As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtAlias As TextBox
    Friend WithEvents TxtDireccion As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtCodPostal As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents TxtTelefono As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents TxtEmail As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents CmbRepartidor As ComboBox
    Friend WithEvents Label12 As Label
    Friend WithEvents CmbCondPago As ComboBox
    Friend WithEvents Label11 As Label
    Friend WithEvents CmbTipoVehiculo As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents CmbGiro As ComboBox
    Friend WithEvents Label9 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents TxtDiaPago As TextBox
    Friend WithEvents Label14 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents MtxtInteresMes As MaskedTextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents RdMayorista As RadioButton
    Friend WithEvents RdDistribucion As RadioButton
    Friend WithEvents RdVenta As RadioButton
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label18 As Label
    Friend WithEvents TxtCreditoAprobado As TextBox
    Friend WithEvents Label17 As Label
    Friend WithEvents ChkMoroso As CheckBox
    Friend WithEvents MtxtInteresMora As MaskedTextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents CmbMensaje As ComboBox
    Friend WithEvents CmbProvincia As ComboBox
    Friend WithEvents BtnEditar As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents ChkVuelta As CheckBox
    Friend WithEvents BtnNuevo As Button
    Friend WithEvents Label19 As Label
    Friend WithEvents BtnEliminar As Button
    Friend WithEvents CmbComunas As ComboBox
    Friend WithEvents TabControl1 As TabControl
    Friend WithEvents TabPage1 As TabPage
    Friend WithEvents TabPage2 As TabPage
    Friend WithEvents DgvSucursales As DataGridView
    Friend WithEvents LblRutCliente As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents numero As DataGridViewTextBoxColumn
    Friend WithEvents razon_social As DataGridViewTextBoxColumn
    Friend WithEvents direccion As DataGridViewTextBoxColumn
    Friend WithEvents ciudad As DataGridViewTextBoxColumn
    Friend WithEvents TxtSucRazonSocial As TextBox
    Friend WithEvents TxtSucNumero As TextBox
    Friend WithEvents TxtSucCIudad As TextBox
    Friend WithEvents TxtSucDireccion As TextBox
    Friend WithEvents BtnSucGuardar As Button
    Friend WithEvents BtnSucEliminar As Button
    Friend WithEvents BtnVerClientes As Button
End Class
