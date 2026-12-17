<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConfigProcesos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ConfigProcesos))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.BtnEditar = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.ChkInvPorTurno = New System.Windows.Forms.CheckBox()
        Me.ChkArqueoCaja = New System.Windows.Forms.CheckBox()
        Me.ChkImpGuiaDespacho = New System.Windows.Forms.CheckBox()
        Me.ChkSaltoAuto = New System.Windows.Forms.CheckBox()
        Me.ChkFactPorDetalle = New System.Windows.Forms.CheckBox()
        Me.ChkPrecioGuiaDesp = New System.Windows.Forms.CheckBox()
        Me.ChkPrecioBrutoFact = New System.Windows.Forms.CheckBox()
        Me.ChkImpBoleta = New System.Windows.Forms.CheckBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TxtMaxCantBoletas = New System.Windows.Forms.TextBox()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.ComboTurnos = New System.Windows.Forms.ComboBox()
        Me.TxtMesProceso = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.TxtMaxItems = New System.Windows.Forms.TextBox()
        Me.TxtNroGuiasFactura = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.TxtNroCaja = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.TxtPorMandatoDe = New System.Windows.Forms.TextBox()
        Me.TxtMaxMontoVenta = New System.Windows.Forms.TextBox()
        Me.TxtCodSucursal = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.TxtHasta = New System.Windows.Forms.MaskedTextBox()
        Me.TxtDesde = New System.Windows.Forms.MaskedTextBox()
        Me.ChkVentaNocturna = New System.Windows.Forms.CheckBox()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.BtnGuardar = New System.Windows.Forms.Button()
        Me.BtnCancelar = New System.Windows.Forms.Button()
        Me.GroupBox1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight
        Me.GroupBox1.Controls.Add(Me.BtnEditar)
        Me.GroupBox1.Controls.Add(Me.Panel2)
        Me.GroupBox1.Controls.Add(Me.Panel1)
        Me.GroupBox1.Controls.Add(Me.GroupBox2)
        Me.GroupBox1.Location = New System.Drawing.Point(10, 10)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(540, 327)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Configuración de procesos del sistema"
        '
        'BtnEditar
        '
        Me.BtnEditar.BackgroundImage = CType(resources.GetObject("BtnEditar.BackgroundImage"), System.Drawing.Image)
        Me.BtnEditar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.BtnEditar.Location = New System.Drawing.Point(6, 17)
        Me.BtnEditar.Name = "BtnEditar"
        Me.BtnEditar.Size = New System.Drawing.Size(96, 25)
        Me.BtnEditar.TabIndex = 35
        Me.BtnEditar.Text = "Editar"
        Me.BtnEditar.UseVisualStyleBackColor = True
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.ChkInvPorTurno)
        Me.Panel2.Controls.Add(Me.ChkArqueoCaja)
        Me.Panel2.Controls.Add(Me.ChkImpGuiaDespacho)
        Me.Panel2.Controls.Add(Me.ChkSaltoAuto)
        Me.Panel2.Controls.Add(Me.ChkFactPorDetalle)
        Me.Panel2.Controls.Add(Me.ChkPrecioGuiaDesp)
        Me.Panel2.Controls.Add(Me.ChkPrecioBrutoFact)
        Me.Panel2.Controls.Add(Me.ChkImpBoleta)
        Me.Panel2.Location = New System.Drawing.Point(5, 192)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(302, 111)
        Me.Panel2.TabIndex = 2
        '
        'ChkInvPorTurno
        '
        Me.ChkInvPorTurno.AutoSize = True
        Me.ChkInvPorTurno.Location = New System.Drawing.Point(171, 81)
        Me.ChkInvPorTurno.Name = "ChkInvPorTurno"
        Me.ChkInvPorTurno.Size = New System.Drawing.Size(118, 17)
        Me.ChkInvPorTurno.TabIndex = 31
        Me.ChkInvPorTurno.Text = "Inventario por turno"
        Me.ChkInvPorTurno.UseVisualStyleBackColor = True
        '
        'ChkArqueoCaja
        '
        Me.ChkArqueoCaja.AutoSize = True
        Me.ChkArqueoCaja.Location = New System.Drawing.Point(171, 60)
        Me.ChkArqueoCaja.Name = "ChkArqueoCaja"
        Me.ChkArqueoCaja.Size = New System.Drawing.Size(84, 17)
        Me.ChkArqueoCaja.TabIndex = 30
        Me.ChkArqueoCaja.Text = "Arqueo Caja"
        Me.ChkArqueoCaja.UseVisualStyleBackColor = True
        '
        'ChkImpGuiaDespacho
        '
        Me.ChkImpGuiaDespacho.AutoSize = True
        Me.ChkImpGuiaDespacho.Location = New System.Drawing.Point(13, 38)
        Me.ChkImpGuiaDespacho.Name = "ChkImpGuiaDespacho"
        Me.ChkImpGuiaDespacho.Size = New System.Drawing.Size(141, 17)
        Me.ChkImpGuiaDespacho.TabIndex = 25
        Me.ChkImpGuiaDespacho.Text = "Imprime Guía Despacho"
        Me.ChkImpGuiaDespacho.UseVisualStyleBackColor = True
        '
        'ChkSaltoAuto
        '
        Me.ChkSaltoAuto.AutoSize = True
        Me.ChkSaltoAuto.Location = New System.Drawing.Point(171, 38)
        Me.ChkSaltoAuto.Name = "ChkSaltoAuto"
        Me.ChkSaltoAuto.Size = New System.Drawing.Size(105, 17)
        Me.ChkSaltoAuto.TabIndex = 29
        Me.ChkSaltoAuto.Text = "Salto automático"
        Me.ChkSaltoAuto.UseVisualStyleBackColor = True
        '
        'ChkFactPorDetalle
        '
        Me.ChkFactPorDetalle.AutoSize = True
        Me.ChkFactPorDetalle.Location = New System.Drawing.Point(171, 16)
        Me.ChkFactPorDetalle.Name = "ChkFactPorDetalle"
        Me.ChkFactPorDetalle.Size = New System.Drawing.Size(114, 17)
        Me.ChkFactPorDetalle.TabIndex = 28
        Me.ChkFactPorDetalle.Text = "Factura por detalle"
        Me.ChkFactPorDetalle.UseVisualStyleBackColor = True
        '
        'ChkPrecioGuiaDesp
        '
        Me.ChkPrecioGuiaDesp.AutoSize = True
        Me.ChkPrecioGuiaDesp.Location = New System.Drawing.Point(13, 60)
        Me.ChkPrecioGuiaDesp.Name = "ChkPrecioGuiaDesp"
        Me.ChkPrecioGuiaDesp.Size = New System.Drawing.Size(135, 17)
        Me.ChkPrecioGuiaDesp.TabIndex = 26
        Me.ChkPrecioGuiaDesp.Text = "Precio Guía Despacho"
        Me.ChkPrecioGuiaDesp.UseVisualStyleBackColor = True
        '
        'ChkPrecioBrutoFact
        '
        Me.ChkPrecioBrutoFact.AutoSize = True
        Me.ChkPrecioBrutoFact.Location = New System.Drawing.Point(13, 16)
        Me.ChkPrecioBrutoFact.Name = "ChkPrecioBrutoFact"
        Me.ChkPrecioBrutoFact.Size = New System.Drawing.Size(143, 17)
        Me.ChkPrecioBrutoFact.TabIndex = 24
        Me.ChkPrecioBrutoFact.Text = "Precio Bruto Facturación"
        Me.ChkPrecioBrutoFact.UseVisualStyleBackColor = True
        '
        'ChkImpBoleta
        '
        Me.ChkImpBoleta.AutoSize = True
        Me.ChkImpBoleta.Location = New System.Drawing.Point(13, 81)
        Me.ChkImpBoleta.Name = "ChkImpBoleta"
        Me.ChkImpBoleta.Size = New System.Drawing.Size(95, 17)
        Me.ChkImpBoleta.TabIndex = 27
        Me.ChkImpBoleta.Text = "Imprime Boleta"
        Me.ChkImpBoleta.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.TxtMaxCantBoletas)
        Me.Panel1.Controls.Add(Me.Label13)
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.ComboTurnos)
        Me.Panel1.Controls.Add(Me.TxtMesProceso)
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.Label7)
        Me.Panel1.Controls.Add(Me.TxtMaxItems)
        Me.Panel1.Controls.Add(Me.TxtNroGuiasFactura)
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.TxtNroCaja)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.TxtPorMandatoDe)
        Me.Panel1.Controls.Add(Me.TxtMaxMontoVenta)
        Me.Panel1.Controls.Add(Me.TxtCodSucursal)
        Me.Panel1.Controls.Add(Me.Label5)
        Me.Panel1.Location = New System.Drawing.Point(5, 45)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(529, 141)
        Me.Panel1.TabIndex = 2
        '
        'TxtMaxCantBoletas
        '
        Me.TxtMaxCantBoletas.Location = New System.Drawing.Point(171, 73)
        Me.TxtMaxCantBoletas.Name = "TxtMaxCantBoletas"
        Me.TxtMaxCantBoletas.Size = New System.Drawing.Size(86, 20)
        Me.TxtMaxCantBoletas.TabIndex = 5
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Location = New System.Drawing.Point(406, 116)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(40, 13)
        Me.Label13.TabIndex = 33
        Me.Label13.Text = "Turnos"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(102, 16)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Mes Proceso"
        '
        'ComboTurnos
        '
        Me.ComboTurnos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.ComboTurnos.FormattingEnabled = True
        Me.ComboTurnos.Items.AddRange(New Object() {"1", "2", "3"})
        Me.ComboTurnos.Location = New System.Drawing.Point(451, 114)
        Me.ComboTurnos.Name = "ComboTurnos"
        Me.ComboTurnos.Size = New System.Drawing.Size(56, 21)
        Me.ComboTurnos.TabIndex = 32
        '
        'TxtMesProceso
        '
        Me.TxtMesProceso.Location = New System.Drawing.Point(171, 13)
        Me.TxtMesProceso.Name = "TxtMesProceso"
        Me.TxtMesProceso.Size = New System.Drawing.Size(86, 20)
        Me.TxtMesProceso.TabIndex = 1
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(365, 91)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(117, 13)
        Me.Label8.TabIndex = 15
        Me.Label8.Text = "Nro. Guías Por Factura"
        '
        'Label2
        '
        Me.Label2.Location = New System.Drawing.Point(13, 46)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(153, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Máx. items en detalle de factura"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(406, 66)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(68, 13)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Número Caja"
        '
        'TxtMaxItems
        '
        Me.TxtMaxItems.Location = New System.Drawing.Point(171, 43)
        Me.TxtMaxItems.Name = "TxtMaxItems"
        Me.TxtMaxItems.Size = New System.Drawing.Size(86, 20)
        Me.TxtMaxItems.TabIndex = 3
        '
        'TxtNroGuiasFactura
        '
        Me.TxtNroGuiasFactura.Location = New System.Drawing.Point(477, 88)
        Me.TxtNroGuiasFactura.Name = "TxtNroGuiasFactura"
        Me.TxtNroGuiasFactura.Size = New System.Drawing.Size(30, 20)
        Me.TxtNroGuiasFactura.TabIndex = 13
        '
        'Label3
        '
        Me.Label3.Location = New System.Drawing.Point(48, 75)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(117, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Máx. cantidad en boleta"
        '
        'TxtNroCaja
        '
        Me.TxtNroCaja.Location = New System.Drawing.Point(477, 63)
        Me.TxtNroCaja.Name = "TxtNroCaja"
        Me.TxtNroCaja.Size = New System.Drawing.Size(30, 20)
        Me.TxtNroCaja.TabIndex = 12
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(334, 16)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(85, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Por mandato de:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(393, 41)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(84, 13)
        Me.Label6.TabIndex = 11
        Me.Label6.Text = "Código Sucursal"
        '
        'TxtPorMandatoDe
        '
        Me.TxtPorMandatoDe.Location = New System.Drawing.Point(421, 13)
        Me.TxtPorMandatoDe.Name = "TxtPorMandatoDe"
        Me.TxtPorMandatoDe.Size = New System.Drawing.Size(86, 20)
        Me.TxtPorMandatoDe.TabIndex = 7
        '
        'TxtMaxMontoVenta
        '
        Me.TxtMaxMontoVenta.Location = New System.Drawing.Point(171, 101)
        Me.TxtMaxMontoVenta.Name = "TxtMaxMontoVenta"
        Me.TxtMaxMontoVenta.Size = New System.Drawing.Size(86, 20)
        Me.TxtMaxMontoVenta.TabIndex = 10
        '
        'TxtCodSucursal
        '
        Me.TxtCodSucursal.Location = New System.Drawing.Point(477, 38)
        Me.TxtCodSucursal.Name = "TxtCodSucursal"
        Me.TxtCodSucursal.Size = New System.Drawing.Size(30, 20)
        Me.TxtCodSucursal.TabIndex = 8
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(61, 103)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(107, 13)
        Me.Label5.TabIndex = 9
        Me.Label5.Text = "Monto Máximo Venta"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.TxtHasta)
        Me.GroupBox2.Controls.Add(Me.TxtDesde)
        Me.GroupBox2.Controls.Add(Me.ChkVentaNocturna)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Location = New System.Drawing.Point(313, 192)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(221, 111)
        Me.GroupBox2.TabIndex = 34
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Nocturno"
        '
        'TxtHasta
        '
        Me.TxtHasta.Location = New System.Drawing.Point(160, 56)
        Me.TxtHasta.Mask = "00:00"
        Me.TxtHasta.Name = "TxtHasta"
        Me.TxtHasta.Size = New System.Drawing.Size(53, 20)
        Me.TxtHasta.TabIndex = 22
        Me.TxtHasta.ValidatingType = GetType(Date)
        '
        'TxtDesde
        '
        Me.TxtDesde.Location = New System.Drawing.Point(54, 56)
        Me.TxtDesde.Mask = "00:00"
        Me.TxtDesde.Name = "TxtDesde"
        Me.TxtDesde.Size = New System.Drawing.Size(53, 20)
        Me.TxtDesde.TabIndex = 21
        Me.TxtDesde.ValidatingType = GetType(Date)
        '
        'ChkVentaNocturna
        '
        Me.ChkVentaNocturna.AutoSize = True
        Me.ChkVentaNocturna.Location = New System.Drawing.Point(14, 35)
        Me.ChkVentaNocturna.Name = "ChkVentaNocturna"
        Me.ChkVentaNocturna.Size = New System.Drawing.Size(101, 17)
        Me.ChkVentaNocturna.TabIndex = 16
        Me.ChkVentaNocturna.Text = "Venta Nocturna"
        Me.ChkVentaNocturna.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(12, 59)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(38, 13)
        Me.Label9.TabIndex = 17
        Me.Label9.Text = "Desde"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Location = New System.Drawing.Point(124, 59)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(35, 13)
        Me.Label10.TabIndex = 18
        Me.Label10.Text = "Hasta"
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(450, 342)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(85, 25)
        Me.Button1.TabIndex = 1
        Me.Button1.Text = "Cerrar"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'BtnGuardar
        '
        Me.BtnGuardar.Location = New System.Drawing.Point(15, 342)
        Me.BtnGuardar.Name = "BtnGuardar"
        Me.BtnGuardar.Size = New System.Drawing.Size(85, 25)
        Me.BtnGuardar.TabIndex = 2
        Me.BtnGuardar.Text = "Guardar"
        Me.BtnGuardar.UseVisualStyleBackColor = True
        '
        'BtnCancelar
        '
        Me.BtnCancelar.Location = New System.Drawing.Point(106, 342)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(85, 25)
        Me.BtnCancelar.TabIndex = 3
        Me.BtnCancelar.Text = "Cancelar"
        Me.BtnCancelar.UseVisualStyleBackColor = True
        '
        'ConfigProcesos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(562, 374)
        Me.Controls.Add(Me.BtnCancelar)
        Me.Controls.Add(Me.BtnGuardar)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "ConfigProcesos"
        Me.Text = "Configuración de Procesos"
        Me.GroupBox1.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtMesProceso As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtCodSucursal As TextBox
    Friend WithEvents TxtPorMandatoDe As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtMaxCantBoletas As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtMaxItems As TextBox
    Friend WithEvents TxtMaxMontoVenta As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtNroCaja As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents ChkVentaNocturna As CheckBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents TxtNroGuiasFactura As TextBox
    Friend WithEvents ChkPrecioBrutoFact As CheckBox
    Friend WithEvents ChkInvPorTurno As CheckBox
    Friend WithEvents ChkArqueoCaja As CheckBox
    Friend WithEvents ChkSaltoAuto As CheckBox
    Friend WithEvents ChkFactPorDetalle As CheckBox
    Friend WithEvents ChkImpBoleta As CheckBox
    Friend WithEvents ChkPrecioGuiaDesp As CheckBox
    Friend WithEvents ChkImpGuiaDespacho As CheckBox
    Friend WithEvents Label13 As Label
    Friend WithEvents ComboTurnos As ComboBox
    Friend WithEvents Button1 As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents BtnEditar As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents TxtHasta As MaskedTextBox
    Friend WithEvents TxtDesde As MaskedTextBox
End Class
