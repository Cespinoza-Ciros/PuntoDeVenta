<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConfigInicial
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.RdbGuiaDespacho = New System.Windows.Forms.RadioButton()
        Me.RdbFactura = New System.Windows.Forms.RadioButton()
        Me.RdbBoleta = New System.Windows.Forms.RadioButton()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.ChkDocPermitidoGDespacho = New System.Windows.Forms.CheckBox()
        Me.ChkDocPermitidoFactura = New System.Windows.Forms.CheckBox()
        Me.ChkDocPermitidoBoleta = New System.Windows.Forms.CheckBox()
        Me.ChkHabilitarConsultaStock = New System.Windows.Forms.CheckBox()
        Me.ChkHabilitarConsultaPrecio = New System.Windows.Forms.CheckBox()
        Me.ChkHabilitarAperturaCaja = New System.Windows.Forms.CheckBox()
        Me.ChkClaveCajero = New System.Windows.Forms.CheckBox()
        Me.CmbTipoTienda = New System.Windows.Forms.ComboBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.BtnCancelar = New System.Windows.Forms.Button()
        Me.GroupBox4 = New System.Windows.Forms.GroupBox()
        Me.ChckPagoTarjeta = New System.Windows.Forms.CheckBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.CmbTipoTarjeta = New System.Windows.Forms.ComboBox()
        Me.BtnBCI = New System.Windows.Forms.Button()
        Me.BtnMercadoPago = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout
        Me.GroupBox3.SuspendLayout
        Me.GroupBox2.SuspendLayout
        Me.GroupBox4.SuspendLayout
        Me.SuspendLayout
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.GroupBox4)
        Me.GroupBox1.Controls.Add(Me.GroupBox3)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Controls.Add(Me.ChkHabilitarConsultaStock)
        Me.GroupBox1.Controls.Add(Me.ChkHabilitarConsultaPrecio)
        Me.GroupBox1.Controls.Add(Me.ChkHabilitarAperturaCaja)
        Me.GroupBox1.Controls.Add(Me.ChkClaveCajero)
        Me.GroupBox1.Controls.Add(Me.CmbTipoTienda)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(395, 282)
        Me.GroupBox1.TabIndex = 1
        Me.GroupBox1.TabStop = false
        Me.GroupBox1.Text = "Parámetros"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.RdbGuiaDespacho)
        Me.GroupBox3.Controls.Add(Me.RdbFactura)
        Me.GroupBox3.Controls.Add(Me.RdbBoleta)
        Me.GroupBox3.Location = New System.Drawing.Point(27, 169)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(156, 94)
        Me.GroupBox3.TabIndex = 22
        Me.GroupBox3.TabStop = false
        Me.GroupBox3.Text = "Documento por defecto"
        '
        'RdbGuiaDespacho
        '
        Me.RdbGuiaDespacho.AutoSize = true
        Me.RdbGuiaDespacho.Location = New System.Drawing.Point(17, 65)
        Me.RdbGuiaDespacho.Name = "RdbGuiaDespacho"
        Me.RdbGuiaDespacho.Size = New System.Drawing.Size(99, 17)
        Me.RdbGuiaDespacho.TabIndex = 2
        Me.RdbGuiaDespacho.TabStop = true
        Me.RdbGuiaDespacho.Text = "Guía despacho"
        Me.RdbGuiaDespacho.UseVisualStyleBackColor = true
        '
        'RdbFactura
        '
        Me.RdbFactura.AutoSize = true
        Me.RdbFactura.Location = New System.Drawing.Point(17, 42)
        Me.RdbFactura.Name = "RdbFactura"
        Me.RdbFactura.Size = New System.Drawing.Size(61, 17)
        Me.RdbFactura.TabIndex = 1
        Me.RdbFactura.TabStop = true
        Me.RdbFactura.Text = "Factura"
        Me.RdbFactura.UseVisualStyleBackColor = true
        '
        'RdbBoleta
        '
        Me.RdbBoleta.AutoSize = true
        Me.RdbBoleta.Location = New System.Drawing.Point(17, 19)
        Me.RdbBoleta.Name = "RdbBoleta"
        Me.RdbBoleta.Size = New System.Drawing.Size(55, 17)
        Me.RdbBoleta.TabIndex = 0
        Me.RdbBoleta.TabStop = true
        Me.RdbBoleta.Text = "Boleta"
        Me.RdbBoleta.UseVisualStyleBackColor = true
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.ChkDocPermitidoGDespacho)
        Me.GroupBox2.Controls.Add(Me.ChkDocPermitidoFactura)
        Me.GroupBox2.Controls.Add(Me.ChkDocPermitidoBoleta)
        Me.GroupBox2.Location = New System.Drawing.Point(27, 69)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(156, 94)
        Me.GroupBox2.TabIndex = 21
        Me.GroupBox2.TabStop = false
        Me.GroupBox2.Text = "Documentos permitidos"
        '
        'ChkDocPermitidoGDespacho
        '
        Me.ChkDocPermitidoGDespacho.AutoSize = true
        Me.ChkDocPermitidoGDespacho.Location = New System.Drawing.Point(17, 65)
        Me.ChkDocPermitidoGDespacho.Name = "ChkDocPermitidoGDespacho"
        Me.ChkDocPermitidoGDespacho.Size = New System.Drawing.Size(102, 17)
        Me.ChkDocPermitidoGDespacho.TabIndex = 20
        Me.ChkDocPermitidoGDespacho.Text = "Guía Despacho"
        Me.ChkDocPermitidoGDespacho.UseVisualStyleBackColor = true
        '
        'ChkDocPermitidoFactura
        '
        Me.ChkDocPermitidoFactura.AutoSize = true
        Me.ChkDocPermitidoFactura.Location = New System.Drawing.Point(17, 42)
        Me.ChkDocPermitidoFactura.Name = "ChkDocPermitidoFactura"
        Me.ChkDocPermitidoFactura.Size = New System.Drawing.Size(62, 17)
        Me.ChkDocPermitidoFactura.TabIndex = 19
        Me.ChkDocPermitidoFactura.Text = "Factura"
        Me.ChkDocPermitidoFactura.UseVisualStyleBackColor = true
        '
        'ChkDocPermitidoBoleta
        '
        Me.ChkDocPermitidoBoleta.AutoSize = true
        Me.ChkDocPermitidoBoleta.Location = New System.Drawing.Point(17, 19)
        Me.ChkDocPermitidoBoleta.Name = "ChkDocPermitidoBoleta"
        Me.ChkDocPermitidoBoleta.Size = New System.Drawing.Size(56, 17)
        Me.ChkDocPermitidoBoleta.TabIndex = 18
        Me.ChkDocPermitidoBoleta.Text = "Boleta"
        Me.ChkDocPermitidoBoleta.UseVisualStyleBackColor = true
        '
        'ChkHabilitarConsultaStock
        '
        Me.ChkHabilitarConsultaStock.AutoSize = true
        Me.ChkHabilitarConsultaStock.Location = New System.Drawing.Point(205, 146)
        Me.ChkHabilitarConsultaStock.Name = "ChkHabilitarConsultaStock"
        Me.ChkHabilitarConsultaStock.Size = New System.Drawing.Size(152, 17)
        Me.ChkHabilitarConsultaStock.TabIndex = 18
        Me.ChkHabilitarConsultaStock.Text = "Habilitar Consulta de stock"
        Me.ChkHabilitarConsultaStock.UseVisualStyleBackColor = true
        '
        'ChkHabilitarConsultaPrecio
        '
        Me.ChkHabilitarConsultaPrecio.AutoSize = true
        Me.ChkHabilitarConsultaPrecio.Location = New System.Drawing.Point(205, 123)
        Me.ChkHabilitarConsultaPrecio.Name = "ChkHabilitarConsultaPrecio"
        Me.ChkHabilitarConsultaPrecio.Size = New System.Drawing.Size(156, 17)
        Me.ChkHabilitarConsultaPrecio.TabIndex = 17
        Me.ChkHabilitarConsultaPrecio.Text = "Habilitar Consulta de Precio"
        Me.ChkHabilitarConsultaPrecio.UseVisualStyleBackColor = true
        '
        'ChkHabilitarAperturaCaja
        '
        Me.ChkHabilitarAperturaCaja.AutoSize = true
        Me.ChkHabilitarAperturaCaja.Location = New System.Drawing.Point(205, 100)
        Me.ChkHabilitarAperturaCaja.Name = "ChkHabilitarAperturaCaja"
        Me.ChkHabilitarAperturaCaja.Size = New System.Drawing.Size(145, 17)
        Me.ChkHabilitarAperturaCaja.TabIndex = 16
        Me.ChkHabilitarAperturaCaja.Text = "Habilitar Apertura de caja"
        Me.ChkHabilitarAperturaCaja.UseVisualStyleBackColor = true
        '
        'ChkClaveCajero
        '
        Me.ChkClaveCajero.AutoSize = true
        Me.ChkClaveCajero.Location = New System.Drawing.Point(205, 77)
        Me.ChkClaveCajero.Name = "ChkClaveCajero"
        Me.ChkClaveCajero.Size = New System.Drawing.Size(165, 17)
        Me.ChkClaveCajero.TabIndex = 15
        Me.ChkClaveCajero.Text = "Solicitar clave cajero al pagar"
        Me.ChkClaveCajero.UseVisualStyleBackColor = true
        '
        'CmbTipoTienda
        '
        Me.CmbTipoTienda.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTipoTienda.FormattingEnabled = true
        Me.CmbTipoTienda.Location = New System.Drawing.Point(94, 23)
        Me.CmbTipoTienda.Name = "CmbTipoTienda"
        Me.CmbTipoTienda.Size = New System.Drawing.Size(276, 21)
        Me.CmbTipoTienda.TabIndex = 12
        '
        'Label1
        '
        Me.Label1.AutoSize = true
        Me.Label1.Location = New System.Drawing.Point(24, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(64, 13)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "Tipo Tienda"
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Location = New System.Drawing.Point(194, 300)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(100, 33)
        Me.BtnGuardar.TabIndex = 2
        Me.BtnGuardar.Text = "Guardar cambios"
        Me.BtnGuardar.UseVisualStyleBackColor = true
        '
        'BtnCancelar
        '
        Me.BtnCancelar.Location = New System.Drawing.Point(307, 300)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(100, 33)
        Me.BtnCancelar.TabIndex = 3
        Me.BtnCancelar.Text = "Cancelar"
        Me.BtnCancelar.UseVisualStyleBackColor = true
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.BtnMercadoPago)
        Me.GroupBox4.Controls.Add(Me.BtnBCI)
        Me.GroupBox4.Controls.Add(Me.CmbTipoTarjeta)
        Me.GroupBox4.Controls.Add(Me.Label2)
        Me.GroupBox4.Controls.Add(Me.ChckPagoTarjeta)
        Me.GroupBox4.Location = New System.Drawing.Point(194, 169)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(176, 94)
        Me.GroupBox4.TabIndex = 23
        Me.GroupBox4.TabStop = false
        Me.GroupBox4.Text = "Pago Tarjeta"
        '
        'ChckPagoTarjeta
        '
        Me.ChckPagoTarjeta.AutoSize = true
        Me.ChckPagoTarjeta.Location = New System.Drawing.Point(17, 19)
        Me.ChckPagoTarjeta.Name = "ChckPagoTarjeta"
        Me.ChckPagoTarjeta.Size = New System.Drawing.Size(87, 17)
        Me.ChckPagoTarjeta.TabIndex = 18
        Me.ChckPagoTarjeta.Text = "Pago Tarjeta"
        Me.ChckPagoTarjeta.UseVisualStyleBackColor = true
        '
        'Label2
        '
        Me.Label2.AutoSize = true
        Me.Label2.Location = New System.Drawing.Point(14, 39)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(64, 13)
        Me.Label2.TabIndex = 19
        Me.Label2.Text = "Tipo Tarjeta"
        '
        'CmbTipoTarjeta
        '
        Me.CmbTipoTarjeta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.CmbTipoTarjeta.Enabled = false
        Me.CmbTipoTarjeta.FormattingEnabled = true
        Me.CmbTipoTarjeta.Items.AddRange(New Object() {"SIN PAGO", "TRANSBANK", "BCIPAGOS", "MERCADOPAGO"})
        Me.CmbTipoTarjeta.Location = New System.Drawing.Point(84, 36)
        Me.CmbTipoTarjeta.Name = "CmbTipoTarjeta"
        Me.CmbTipoTarjeta.Size = New System.Drawing.Size(87, 21)
        Me.CmbTipoTarjeta.TabIndex = 20
        '
        'BtnBCI
        '
        Me.BtnBCI.Location = New System.Drawing.Point(11, 65)
        Me.BtnBCI.Name = "BtnBCI"
        Me.BtnBCI.Size = New System.Drawing.Size(67, 25)
        Me.BtnBCI.TabIndex = 21
        Me.BtnBCI.Text = "BCI"
        Me.BtnBCI.UseVisualStyleBackColor = true
        Me.BtnBCI.Visible = false
        '
        'BtnMercadoPago
        '
        Me.BtnMercadoPago.Location = New System.Drawing.Point(11, 65)
        Me.BtnMercadoPago.Name = "BtnMercadoPago"
        Me.BtnMercadoPago.Size = New System.Drawing.Size(100, 25)
        Me.BtnMercadoPago.TabIndex = 22
        Me.BtnMercadoPago.Text = "Mercado Pago"
        Me.BtnMercadoPago.UseVisualStyleBackColor = true
        Me.BtnMercadoPago.Visible = false
        '
        'ConfigInicial
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(422, 345)
        Me.Controls.Add(Me.BtnCancelar)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "ConfigInicial"
        Me.Text = "Configuración Inicial"
        Me.GroupBox1.ResumeLayout(false)
        Me.GroupBox1.PerformLayout
        Me.GroupBox3.ResumeLayout(false)
        Me.GroupBox3.PerformLayout
        Me.GroupBox2.ResumeLayout(false)
        Me.GroupBox2.PerformLayout
        Me.GroupBox4.ResumeLayout(false)
        Me.GroupBox4.PerformLayout
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents ChkHabilitarConsultaStock As CheckBox
    Friend WithEvents ChkHabilitarConsultaPrecio As CheckBox
    Friend WithEvents ChkHabilitarAperturaCaja As CheckBox
    Friend WithEvents ChkClaveCajero As CheckBox
    Friend WithEvents CmbTipoTienda As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents RdbGuiaDespacho As RadioButton
    Friend WithEvents RdbFactura As RadioButton
    Friend WithEvents RdbBoleta As RadioButton
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents ChkDocPermitidoGDespacho As CheckBox
    Friend WithEvents ChkDocPermitidoFactura As CheckBox
    Friend WithEvents ChkDocPermitidoBoleta As CheckBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents CmbTipoTarjeta As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents ChckPagoTarjeta As CheckBox
    Friend WithEvents BtnBCI As Button
    Friend WithEvents BtnMercadoPago As Button
End Class
