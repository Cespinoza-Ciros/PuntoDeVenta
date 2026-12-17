<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Cajas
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Cajas))
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Panel1 = New Panel()
        Panel2 = New Panel()
        btnEliminar = New Button()
        BtnLimpiar = New Button()
        BtnGuardar = New Button()
        GroupBox2 = New GroupBox()
        DataGridView1 = New DataGridView()
        codigo = New DataGridViewTextBoxColumn()
        descripcion = New DataGridViewTextBoxColumn()
        nFactura = New DataGridViewTextBoxColumn()
        nGuia = New DataGridViewTextBoxColumn()
        nBoleta = New DataGridViewTextBoxColumn()
        boletaInmediata = New DataGridViewCheckBoxColumn()
        NVPendiente = New DataGridViewCheckBoxColumn()
        GroupBox3 = New GroupBox()
        Label2 = New Label()
        Label1 = New Label()
        TxtCodigo = New TextBox()
        TxtDescripcion = New TextBox()
        PictureBox1 = New PictureBox()
        GroupBox1 = New GroupBox()
        CheckNVP = New CheckBox()
        CheckBoleta = New CheckBox()
        Label7 = New Label()
        Label6 = New Label()
        TxtNBoleta = New TextBox()
        Label5 = New Label()
        TxtNGuia = New TextBox()
        Label4 = New Label()
        TxtNFactura = New TextBox()
        Label3 = New Label()
        Button1 = New Button()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        GroupBox2.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox3.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ControlLightLight
        Panel1.Controls.Add(Panel2)
        Panel1.Controls.Add(GroupBox2)
        Panel1.Controls.Add(GroupBox3)
        Panel1.Controls.Add(GroupBox1)
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(743, 531)
        Panel1.TabIndex = 0
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = SystemColors.ButtonFace
        Panel2.Controls.Add(btnEliminar)
        Panel2.Controls.Add(BtnLimpiar)
        Panel2.Controls.Add(BtnGuardar)
        Panel2.Location = New Point(12, 290)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(719, 40)
        Panel2.TabIndex = 35
        ' 
        ' btnEliminar
        ' 
        btnEliminar.BackColor = SystemColors.ButtonHighlight
        btnEliminar.BackgroundImage = CType(resources.GetObject("btnEliminar.BackgroundImage"), Image)
        btnEliminar.BackgroundImageLayout = ImageLayout.None
        btnEliminar.Location = New Point(196, 8)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(89, 24)
        btnEliminar.TabIndex = 7
        btnEliminar.Text = "Eliminar"
        btnEliminar.UseVisualStyleBackColor = False
        ' 
        ' BtnLimpiar
        ' 
        BtnLimpiar.BackColor = SystemColors.ButtonHighlight
        BtnLimpiar.BackgroundImage = CType(resources.GetObject("BtnLimpiar.BackgroundImage"), Image)
        BtnLimpiar.BackgroundImageLayout = ImageLayout.None
        BtnLimpiar.Location = New Point(101, 8)
        BtnLimpiar.Name = "BtnLimpiar"
        BtnLimpiar.Size = New Size(89, 24)
        BtnLimpiar.TabIndex = 6
        BtnLimpiar.Text = "Limpiar"
        BtnLimpiar.UseVisualStyleBackColor = False
        ' 
        ' BtnGuardar
        ' 
        BtnGuardar.BackColor = SystemColors.ButtonHighlight
        BtnGuardar.BackgroundImage = CType(resources.GetObject("BtnGuardar.BackgroundImage"), Image)
        BtnGuardar.BackgroundImageLayout = ImageLayout.None
        BtnGuardar.Location = New Point(6, 8)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.Size = New Size(89, 24)
        BtnGuardar.TabIndex = 4
        BtnGuardar.Text = "Guardar"
        BtnGuardar.UseVisualStyleBackColor = False
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = SystemColors.ControlLightLight
        GroupBox2.Controls.Add(DataGridView1)
        GroupBox2.Location = New Point(12, 336)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(719, 188)
        GroupBox2.TabIndex = 2
        GroupBox2.TabStop = False
        GroupBox2.Text = "Listado de cajas"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AllowUserToDeleteRows = False
        DataGridView1.AllowUserToOrderColumns = True
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {codigo, descripcion, nFactura, nGuia, nBoleta, boletaInmediata, NVPendiente})
        DataGridView1.Location = New Point(6, 22)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.ReadOnly = True
        DataGridView1.RowHeadersVisible = False
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.Size = New Size(699, 160)
        DataGridView1.TabIndex = 0
        ' 
        ' codigo
        ' 
        codigo.Frozen = True
        codigo.HeaderText = "Código"
        codigo.Name = "codigo"
        codigo.ReadOnly = True
        codigo.Width = 70
        ' 
        ' descripcion
        ' 
        descripcion.Frozen = True
        descripcion.HeaderText = "Descripción"
        descripcion.Name = "descripcion"
        descripcion.ReadOnly = True
        ' 
        ' nFactura
        ' 
        DataGridViewCellStyle1.ForeColor = Color.Red
        nFactura.DefaultCellStyle = DataGridViewCellStyle1
        nFactura.Frozen = True
        nFactura.HeaderText = "N° Factura"
        nFactura.Name = "nFactura"
        nFactura.ReadOnly = True
        ' 
        ' nGuia
        ' 
        DataGridViewCellStyle2.ForeColor = Color.Red
        nGuia.DefaultCellStyle = DataGridViewCellStyle2
        nGuia.Frozen = True
        nGuia.HeaderText = "N° Guía"
        nGuia.Name = "nGuia"
        nGuia.ReadOnly = True
        ' 
        ' nBoleta
        ' 
        DataGridViewCellStyle3.ForeColor = Color.Red
        nBoleta.DefaultCellStyle = DataGridViewCellStyle3
        nBoleta.Frozen = True
        nBoleta.HeaderText = "N° Boleta"
        nBoleta.Name = "nBoleta"
        nBoleta.ReadOnly = True
        ' 
        ' boletaInmediata
        ' 
        boletaInmediata.Frozen = True
        boletaInmediata.HeaderText = "Boleta Inmediata"
        boletaInmediata.Name = "boletaInmediata"
        boletaInmediata.ReadOnly = True
        ' 
        ' NVPendiente
        ' 
        NVPendiente.Frozen = True
        NVPendiente.HeaderText = "N.V. Pendiente"
        NVPendiente.Name = "NVPendiente"
        NVPendiente.ReadOnly = True
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(Label2)
        GroupBox3.Controls.Add(Label1)
        GroupBox3.Controls.Add(TxtCodigo)
        GroupBox3.Controls.Add(TxtDescripcion)
        GroupBox3.Controls.Add(PictureBox1)
        GroupBox3.Location = New Point(12, 14)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(719, 145)
        GroupBox3.TabIndex = 6
        GroupBox3.TabStop = False
        GroupBox3.Text = "Caja"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(143, 74)
        Label2.Name = "Label2"
        Label2.Size = New Size(69, 15)
        Label2.TabIndex = 2
        Label2.Text = "Descripción"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(143, 45)
        Label1.Name = "Label1"
        Label1.Size = New Size(46, 15)
        Label1.TabIndex = 1
        Label1.Text = "Código"
        ' 
        ' TxtCodigo
        ' 
        TxtCodigo.CharacterCasing = CharacterCasing.Upper
        TxtCodigo.Location = New Point(218, 42)
        TxtCodigo.Name = "TxtCodigo"
        TxtCodigo.Size = New Size(100, 23)
        TxtCodigo.TabIndex = 3
        ' 
        ' TxtDescripcion
        ' 
        TxtDescripcion.CharacterCasing = CharacterCasing.Upper
        TxtDescripcion.Location = New Point(218, 71)
        TxtDescripcion.Name = "TxtDescripcion"
        TxtDescripcion.Size = New Size(341, 23)
        TxtDescripcion.TabIndex = 4
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), Image)
        PictureBox1.BackgroundImageLayout = ImageLayout.Stretch
        PictureBox1.Location = New Point(24, 22)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(100, 100)
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(CheckNVP)
        GroupBox1.Controls.Add(CheckBoleta)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(TxtNBoleta)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(TxtNGuia)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(TxtNFactura)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Location = New Point(12, 165)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(719, 119)
        GroupBox1.TabIndex = 5
        GroupBox1.TabStop = False
        GroupBox1.Text = "Último Documento Emitido"
        ' 
        ' CheckNVP
        ' 
        CheckNVP.AutoSize = True
        CheckNVP.Location = New Point(491, 58)
        CheckNVP.Name = "CheckNVP"
        CheckNVP.Size = New Size(15, 14)
        CheckNVP.TabIndex = 6
        CheckNVP.UseVisualStyleBackColor = True
        ' 
        ' CheckBoleta
        ' 
        CheckBoleta.AutoSize = True
        CheckBoleta.Location = New Point(491, 29)
        CheckBoleta.Name = "CheckBoleta"
        CheckBoleta.Size = New Size(15, 14)
        CheckBoleta.TabIndex = 5
        CheckBoleta.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(352, 59)
        Label7.Name = "Label7"
        Label7.Size = New Size(121, 15)
        Label7.TabIndex = 4
        Label7.Text = "Nota Venta Pendiente"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(352, 30)
        Label6.Name = "Label6"
        Label6.Size = New Size(104, 15)
        Label6.TabIndex = 2
        Label6.Text = "Boleta Espera (NV)"
        ' 
        ' TxtNBoleta
        ' 
        TxtNBoleta.Location = New Point(151, 85)
        TxtNBoleta.MaxLength = 11
        TxtNBoleta.Name = "TxtNBoleta"
        TxtNBoleta.Size = New Size(151, 23)
        TxtNBoleta.TabIndex = 3
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(12, 88)
        Label5.Name = "Label5"
        Label5.Size = New Size(57, 15)
        Label5.TabIndex = 2
        Label5.Text = "N° Boleta"
        ' 
        ' TxtNGuia
        ' 
        TxtNGuia.Location = New Point(151, 56)
        TxtNGuia.MaxLength = 11
        TxtNGuia.Name = "TxtNGuia"
        TxtNGuia.Size = New Size(151, 23)
        TxtNGuia.TabIndex = 3
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(12, 59)
        Label4.Name = "Label4"
        Label4.Size = New Size(133, 15)
        Label4.TabIndex = 2
        Label4.Text = "N° de guía de despacho"
        ' 
        ' TxtNFactura
        ' 
        TxtNFactura.Location = New Point(151, 27)
        TxtNFactura.MaxLength = 11
        TxtNFactura.Name = "TxtNFactura"
        TxtNFactura.Size = New Size(151, 23)
        TxtNFactura.TabIndex = 1
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 30)
        Label3.Name = "Label3"
        Label3.Size = New Size(63, 15)
        Label3.TabIndex = 0
        Label3.Text = "N° Factura"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(672, 549)
        Button1.Name = "Button1"
        Button1.Size = New Size(75, 23)
        Button1.TabIndex = 1
        Button1.Text = "Cerrar"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Cajas
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(759, 578)
        Controls.Add(Button1)
        Controls.Add(Panel1)
        Name = "Cajas"
        Text = "Mantenedor de cajas"
        Panel1.ResumeLayout(False)
        Panel2.ResumeLayout(False)
        GroupBox2.ResumeLayout(False)
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TxtDescripcion As TextBox
    Friend WithEvents TxtCodigo As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button1 As Button
    Friend WithEvents TxtNFactura As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents CheckNVP As CheckBox
    Friend WithEvents CheckBoleta As CheckBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents TxtNBoleta As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtNGuia As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnEliminar As Button
    Friend WithEvents BtnLimpiar As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents codigo As DataGridViewTextBoxColumn
    Friend WithEvents descripcion As DataGridViewTextBoxColumn
    Friend WithEvents nFactura As DataGridViewTextBoxColumn
    Friend WithEvents nGuia As DataGridViewTextBoxColumn
    Friend WithEvents nBoleta As DataGridViewTextBoxColumn
    Friend WithEvents boletaInmediata As DataGridViewCheckBoxColumn
    Friend WithEvents NVPendiente As DataGridViewCheckBoxColumn
End Class
