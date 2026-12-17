<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AsignacionFolios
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AsignacionFolios))
        BtnCerrar = New Button()
        GroupBox1 = New GroupBox()
        TxtBoletasExHasta = New TextBox()
        TxtRangBoletasHasta = New TextBox()
        TxtRangNotasCredito = New TextBox()
        TxtRangNotasDebito = New TextBox()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        TxtRangGuiaDespacho = New TextBox()
        TxtRangFacturasEx = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        TxtRangFacturas = New TextBox()
        Label1 = New Label()
        BtnActualizarCAF = New Button()
        GroupBox2 = New GroupBox()
        TxtIniBoletasExenta = New TextBox()
        TxtIniBoletasAfecta = New TextBox()
        TxtIniNotasCreditos = New TextBox()
        TxtIniNotasDebito = New TextBox()
        Label11 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label10 = New Label()
        TxtIniGDespacho = New TextBox()
        TxtIniFacturasEx = New TextBox()
        TxtIniFacturas = New TextBox()
        Label9 = New Label()
        Label8 = New Label()
        BtnGuardar = New Button()
        BtnCancelar = New Button()
        BtnFoliosAut = New Button()
        BtnEditar = New Button()
        OfdUpdateCAF = New OpenFileDialog()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' BtnCerrar
        ' 
        BtnCerrar.Location = New Point(481, 394)
        BtnCerrar.Name = "BtnCerrar"
        BtnCerrar.Size = New Size(75, 23)
        BtnCerrar.TabIndex = 0
        BtnCerrar.Text = "Cerrar"
        BtnCerrar.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(TxtBoletasExHasta)
        GroupBox1.Controls.Add(TxtRangBoletasHasta)
        GroupBox1.Controls.Add(TxtRangNotasCredito)
        GroupBox1.Controls.Add(TxtRangNotasDebito)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(TxtRangGuiaDespacho)
        GroupBox1.Controls.Add(TxtRangFacturasEx)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(TxtRangFacturas)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Location = New Point(9, 66)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(547, 148)
        GroupBox1.TabIndex = 1
        GroupBox1.TabStop = False
        GroupBox1.Text = "Límite de Rango de Folios"
        ' 
        ' TxtBoletasExHasta
        ' 
        TxtBoletasExHasta.Location = New Point(368, 118)
        TxtBoletasExHasta.Name = "TxtBoletasExHasta"
        TxtBoletasExHasta.Size = New Size(100, 23)
        TxtBoletasExHasta.TabIndex = 14
        TxtBoletasExHasta.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtRangBoletasHasta
        ' 
        TxtRangBoletasHasta.Location = New Point(368, 89)
        TxtRangBoletasHasta.Name = "TxtRangBoletasHasta"
        TxtRangBoletasHasta.Size = New Size(100, 23)
        TxtRangBoletasHasta.TabIndex = 13
        TxtRangBoletasHasta.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtRangNotasCredito
        ' 
        TxtRangNotasCredito.Location = New Point(368, 60)
        TxtRangNotasCredito.Name = "TxtRangNotasCredito"
        TxtRangNotasCredito.Size = New Size(100, 23)
        TxtRangNotasCredito.TabIndex = 12
        TxtRangNotasCredito.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtRangNotasDebito
        ' 
        TxtRangNotasDebito.Location = New Point(368, 31)
        TxtRangNotasDebito.Name = "TxtRangNotasDebito"
        TxtRangNotasDebito.Size = New Size(100, 23)
        TxtRangNotasDebito.TabIndex = 11
        TxtRangNotasDebito.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(268, 121)
        Label7.Name = "Label7"
        Label7.Size = New Size(60, 15)
        Label7.TabIndex = 10
        Label7.Text = "Boletas Ex"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(268, 92)
        Label6.Name = "Label6"
        Label6.Size = New Size(56, 15)
        Label6.TabIndex = 9
        Label6.Text = "Boletas A"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(268, 63)
        Label5.Name = "Label5"
        Label5.Size = New Size(85, 15)
        Label5.TabIndex = 8
        Label5.Text = "Notas Créditos"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(268, 34)
        Label4.Name = "Label4"
        Label4.Size = New Size(76, 15)
        Label4.TabIndex = 7
        Label4.Text = "Notas Débito"
        ' 
        ' TxtRangGuiaDespacho
        ' 
        TxtRangGuiaDespacho.Location = New Point(116, 92)
        TxtRangGuiaDespacho.Name = "TxtRangGuiaDespacho"
        TxtRangGuiaDespacho.Size = New Size(100, 23)
        TxtRangGuiaDespacho.TabIndex = 6
        TxtRangGuiaDespacho.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtRangFacturasEx
        ' 
        TxtRangFacturasEx.Location = New Point(116, 63)
        TxtRangFacturasEx.Name = "TxtRangFacturasEx"
        TxtRangFacturasEx.Size = New Size(100, 23)
        TxtRangFacturasEx.TabIndex = 5
        TxtRangFacturasEx.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(16, 95)
        Label3.Name = "Label3"
        Label3.Size = New Size(86, 15)
        Label3.TabIndex = 4
        Label3.Text = "Guía Despacho"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(16, 66)
        Label2.Name = "Label2"
        Label2.Size = New Size(94, 15)
        Label2.TabIndex = 3
        Label2.Text = "Facturas Exentas"
        ' 
        ' TxtRangFacturas
        ' 
        TxtRangFacturas.Location = New Point(116, 34)
        TxtRangFacturas.Name = "TxtRangFacturas"
        TxtRangFacturas.Size = New Size(100, 23)
        TxtRangFacturas.TabIndex = 2
        TxtRangFacturas.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(16, 37)
        Label1.Name = "Label1"
        Label1.Size = New Size(51, 15)
        Label1.TabIndex = 1
        Label1.Text = "Facturas"
        ' 
        ' BtnActualizarCAF
        ' 
        BtnActualizarCAF.Location = New Point(357, 22)
        BtnActualizarCAF.Name = "BtnActualizarCAF"
        BtnActualizarCAF.Size = New Size(123, 23)
        BtnActualizarCAF.TabIndex = 0
        BtnActualizarCAF.Text = "Actualizar CAF"
        BtnActualizarCAF.UseVisualStyleBackColor = True
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(TxtIniBoletasExenta)
        GroupBox2.Controls.Add(TxtIniBoletasAfecta)
        GroupBox2.Controls.Add(TxtIniNotasCreditos)
        GroupBox2.Controls.Add(TxtIniNotasDebito)
        GroupBox2.Controls.Add(Label11)
        GroupBox2.Controls.Add(Label12)
        GroupBox2.Controls.Add(Label13)
        GroupBox2.Controls.Add(Label14)
        GroupBox2.Controls.Add(Label10)
        GroupBox2.Controls.Add(TxtIniGDespacho)
        GroupBox2.Controls.Add(TxtIniFacturasEx)
        GroupBox2.Controls.Add(TxtIniFacturas)
        GroupBox2.Controls.Add(Label9)
        GroupBox2.Controls.Add(Label8)
        GroupBox2.Location = New Point(9, 220)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(547, 158)
        GroupBox2.TabIndex = 2
        GroupBox2.TabStop = False
        GroupBox2.Text = "Inicio de folios"
        ' 
        ' TxtIniBoletasExenta
        ' 
        TxtIniBoletasExenta.Location = New Point(368, 120)
        TxtIniBoletasExenta.Name = "TxtIniBoletasExenta"
        TxtIniBoletasExenta.Size = New Size(100, 23)
        TxtIniBoletasExenta.TabIndex = 22
        TxtIniBoletasExenta.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtIniBoletasAfecta
        ' 
        TxtIniBoletasAfecta.Location = New Point(368, 91)
        TxtIniBoletasAfecta.Name = "TxtIniBoletasAfecta"
        TxtIniBoletasAfecta.Size = New Size(100, 23)
        TxtIniBoletasAfecta.TabIndex = 21
        TxtIniBoletasAfecta.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtIniNotasCreditos
        ' 
        TxtIniNotasCreditos.Location = New Point(368, 62)
        TxtIniNotasCreditos.Name = "TxtIniNotasCreditos"
        TxtIniNotasCreditos.Size = New Size(100, 23)
        TxtIniNotasCreditos.TabIndex = 20
        TxtIniNotasCreditos.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtIniNotasDebito
        ' 
        TxtIniNotasDebito.Location = New Point(368, 33)
        TxtIniNotasDebito.Name = "TxtIniNotasDebito"
        TxtIniNotasDebito.Size = New Size(100, 23)
        TxtIniNotasDebito.TabIndex = 19
        TxtIniNotasDebito.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(268, 123)
        Label11.Name = "Label11"
        Label11.Size = New Size(83, 15)
        Label11.TabIndex = 18
        Label11.Text = "Boletas Exenta"
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(268, 94)
        Label12.Name = "Label12"
        Label12.Size = New Size(82, 15)
        Label12.TabIndex = 17
        Label12.Text = "Boletas Afecta"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(268, 65)
        Label13.Name = "Label13"
        Label13.Size = New Size(85, 15)
        Label13.TabIndex = 16
        Label13.Text = "Notas Créditos"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(268, 36)
        Label14.Name = "Label14"
        Label14.Size = New Size(76, 15)
        Label14.TabIndex = 15
        Label14.Text = "Notas Débito"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(16, 94)
        Label10.Name = "Label10"
        Label10.Size = New Size(73, 15)
        Label10.TabIndex = 5
        Label10.Text = "G. Despacho"
        ' 
        ' TxtIniGDespacho
        ' 
        TxtIniGDespacho.Location = New Point(116, 91)
        TxtIniGDespacho.Name = "TxtIniGDespacho"
        TxtIniGDespacho.Size = New Size(100, 23)
        TxtIniGDespacho.TabIndex = 4
        TxtIniGDespacho.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtIniFacturasEx
        ' 
        TxtIniFacturasEx.Location = New Point(116, 62)
        TxtIniFacturasEx.Name = "TxtIniFacturasEx"
        TxtIniFacturasEx.Size = New Size(100, 23)
        TxtIniFacturasEx.TabIndex = 3
        TxtIniFacturasEx.TextAlign = HorizontalAlignment.Right
        ' 
        ' TxtIniFacturas
        ' 
        TxtIniFacturas.Location = New Point(116, 33)
        TxtIniFacturas.Name = "TxtIniFacturas"
        TxtIniFacturas.Size = New Size(100, 23)
        TxtIniFacturas.TabIndex = 2
        TxtIniFacturas.TextAlign = HorizontalAlignment.Right
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(16, 65)
        Label9.Name = "Label9"
        Label9.Size = New Size(94, 15)
        Label9.TabIndex = 1
        Label9.Text = "Facturas Exentas"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(16, 36)
        Label8.Name = "Label8"
        Label8.Size = New Size(51, 15)
        Label8.TabIndex = 0
        Label8.Text = "Facturas"
        ' 
        ' BtnGuardar
        ' 
        BtnGuardar.Location = New Point(31, 394)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.Size = New Size(75, 23)
        BtnGuardar.TabIndex = 3
        BtnGuardar.Text = "Guardar"
        BtnGuardar.UseVisualStyleBackColor = True
        ' 
        ' BtnCancelar
        ' 
        BtnCancelar.Location = New Point(112, 394)
        BtnCancelar.Name = "BtnCancelar"
        BtnCancelar.Size = New Size(75, 23)
        BtnCancelar.TabIndex = 4
        BtnCancelar.Text = "Cancelar"
        BtnCancelar.UseVisualStyleBackColor = True
        ' 
        ' BtnFoliosAut
        ' 
        BtnFoliosAut.Location = New Point(34, 22)
        BtnFoliosAut.Name = "BtnFoliosAut"
        BtnFoliosAut.Size = New Size(88, 23)
        BtnFoliosAut.TabIndex = 15
        BtnFoliosAut.Text = "Folios Auto."
        BtnFoliosAut.UseVisualStyleBackColor = True
        ' 
        ' BtnEditar
        ' 
        BtnEditar.BackgroundImage = CType(resources.GetObject("BtnEditar.BackgroundImage"), Image)
        BtnEditar.BackgroundImageLayout = ImageLayout.None
        BtnEditar.Location = New Point(137, 22)
        BtnEditar.Name = "BtnEditar"
        BtnEditar.Size = New Size(75, 23)
        BtnEditar.TabIndex = 16
        BtnEditar.Text = "Editar"
        BtnEditar.UseVisualStyleBackColor = True
        ' 
        ' AsignacionFolios
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        ClientSize = New Size(568, 429)
        Controls.Add(BtnEditar)
        Controls.Add(BtnFoliosAut)
        Controls.Add(BtnCancelar)
        Controls.Add(BtnGuardar)
        Controls.Add(GroupBox2)
        Controls.Add(BtnActualizarCAF)
        Controls.Add(GroupBox1)
        Controls.Add(BtnCerrar)
        Font = New Font("Segoe UI", 9F)
        Name = "AsignacionFolios"
        Text = "Asignación de Folios"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents BtnCerrar As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtRangGuiaDespacho As TextBox
    Friend WithEvents TxtRangFacturasEx As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents TxtRangFacturas As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnActualizarCAF As Button
    Friend WithEvents TxtRangNotasCredito As TextBox
    Friend WithEvents TxtRangNotasDebito As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TxtBoletasExHasta As TextBox
    Friend WithEvents TxtRangBoletasHasta As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents TxtIniGDespacho As TextBox
    Friend WithEvents TxtIniFacturasEx As TextBox
    Friend WithEvents TxtIniFacturas As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents TxtIniBoletasExenta As TextBox
    Friend WithEvents TxtIniBoletasAfecta As TextBox
    Friend WithEvents TxtIniNotasCreditos As TextBox
    Friend WithEvents TxtIniNotasDebito As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents BtnFoliosAut As Button
    Friend WithEvents BtnEditar As Button
    Friend WithEvents OfdUpdateCAF As OpenFileDialog
End Class
