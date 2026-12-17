<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ConfigDTE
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(ConfigDTE))
        BtnCerrar = New Button()
        Panel1 = New Panel()
        BtnCancelar = New Button()
        BtnGuardar = New Button()
        GroupBox4 = New GroupBox()
        CmbComunas = New ComboBox()
        CmbProvincia = New ComboBox()
        Label18 = New Label()
        BtnEditar = New Button()
        TxtRut = New TextBox()
        Label17 = New Label()
        Label16 = New Label()
        Label15 = New Label()
        TxtDireccion = New TextBox()
        Label14 = New Label()
        Label13 = New Label()
        TxtGiro = New TextBox()
        Label12 = New Label()
        TxtTelefono = New TextBox()
        Label11 = New Label()
        CmbActividadEconomica = New ComboBox()
        Label1 = New Label()
        TxtRazonSocial = New TextBox()
        TxtRutDv = New TextBox()
        TxtWeb = New TextBox()
        GroupBox2 = New GroupBox()
        TxtDteOficinas = New TextBox()
        Label9 = New Label()
        TxtDteAnio = New TextBox()
        Label8 = New Label()
        TxtDteNResolucion = New TextBox()
        Label7 = New Label()
        GroupBox3 = New GroupBox()
        TxtUrl = New TextBox()
        Label10 = New Label()
        GroupBox1 = New GroupBox()
        TxtRepRutDv = New TextBox()
        TxtRepNombre = New TextBox()
        TxtRepRut = New TextBox()
        Label4 = New Label()
        Label3 = New Label()
        Button2 = New Button()
        Panel1.SuspendLayout()
        GroupBox4.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' BtnCerrar
        ' 
        BtnCerrar.Location = New Point(820, 317)
        BtnCerrar.Name = "BtnCerrar"
        BtnCerrar.Size = New Size(84, 30)
        BtnCerrar.TabIndex = 0
        BtnCerrar.Text = "Cerrar"
        BtnCerrar.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ControlLightLight
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(BtnCancelar)
        Panel1.Controls.Add(BtnGuardar)
        Panel1.Controls.Add(BtnCerrar)
        Panel1.Controls.Add(GroupBox4)
        Panel1.Controls.Add(GroupBox2)
        Panel1.Controls.Add(GroupBox3)
        Panel1.Controls.Add(GroupBox1)
        Panel1.Controls.Add(Button2)
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(920, 358)
        Panel1.TabIndex = 1
        ' 
        ' BtnCancelar
        ' 
        BtnCancelar.Location = New Point(730, 317)
        BtnCancelar.Name = "BtnCancelar"
        BtnCancelar.Size = New Size(84, 30)
        BtnCancelar.TabIndex = 28
        BtnCancelar.Text = "Cancelar"
        BtnCancelar.UseVisualStyleBackColor = True
        BtnCancelar.Visible = False
        ' 
        ' BtnGuardar
        ' 
        BtnGuardar.Location = New Point(637, 317)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.RightToLeft = RightToLeft.No
        BtnGuardar.Size = New Size(87, 30)
        BtnGuardar.TabIndex = 26
        BtnGuardar.Text = "Guardar"
        BtnGuardar.UseVisualStyleBackColor = True
        BtnGuardar.Visible = False
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(CmbComunas)
        GroupBox4.Controls.Add(CmbProvincia)
        GroupBox4.Controls.Add(Label18)
        GroupBox4.Controls.Add(BtnEditar)
        GroupBox4.Controls.Add(TxtRut)
        GroupBox4.Controls.Add(Label17)
        GroupBox4.Controls.Add(Label16)
        GroupBox4.Controls.Add(Label15)
        GroupBox4.Controls.Add(TxtDireccion)
        GroupBox4.Controls.Add(Label14)
        GroupBox4.Controls.Add(Label13)
        GroupBox4.Controls.Add(TxtGiro)
        GroupBox4.Controls.Add(Label12)
        GroupBox4.Controls.Add(TxtTelefono)
        GroupBox4.Controls.Add(Label11)
        GroupBox4.Controls.Add(CmbActividadEconomica)
        GroupBox4.Controls.Add(Label1)
        GroupBox4.Controls.Add(TxtRazonSocial)
        GroupBox4.Controls.Add(TxtRutDv)
        GroupBox4.Controls.Add(TxtWeb)
        GroupBox4.Location = New Point(12, 12)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(462, 297)
        GroupBox4.TabIndex = 24
        GroupBox4.TabStop = False
        ' 
        ' CmbComunas
        ' 
        CmbComunas.DropDownStyle = ComboBoxStyle.DropDownList
        CmbComunas.FormattingEnabled = True
        CmbComunas.Location = New Point(165, 196)
        CmbComunas.Name = "CmbComunas"
        CmbComunas.Size = New Size(251, 23)
        CmbComunas.TabIndex = 44
        ' 
        ' CmbProvincia
        ' 
        CmbProvincia.DropDownStyle = ComboBoxStyle.DropDownList
        CmbProvincia.FormattingEnabled = True
        CmbProvincia.Location = New Point(165, 167)
        CmbProvincia.Name = "CmbProvincia"
        CmbProvincia.Size = New Size(251, 23)
        CmbProvincia.TabIndex = 37
        ' 
        ' Label18
        ' 
        Label18.AutoSize = True
        Label18.Location = New Point(24, 259)
        Label18.Name = "Label18"
        Label18.Size = New Size(31, 15)
        Label18.TabIndex = 19
        Label18.Text = "Web"
        ' 
        ' BtnEditar
        ' 
        BtnEditar.BackgroundImage = CType(resources.GetObject("BtnEditar.BackgroundImage"), Image)
        BtnEditar.BackgroundImageLayout = ImageLayout.Center
        BtnEditar.Cursor = Cursors.Hand
        BtnEditar.Location = New Point(426, 17)
        BtnEditar.Name = "BtnEditar"
        BtnEditar.RightToLeft = RightToLeft.No
        BtnEditar.Size = New Size(30, 30)
        BtnEditar.TabIndex = 27
        BtnEditar.UseVisualStyleBackColor = True
        ' 
        ' TxtRut
        ' 
        TxtRut.Location = New Point(165, 22)
        TxtRut.Name = "TxtRut"
        TxtRut.Size = New Size(130, 23)
        TxtRut.TabIndex = 1
        ' 
        ' Label17
        ' 
        Label17.AutoSize = True
        Label17.Location = New Point(24, 230)
        Label17.Name = "Label17"
        Label17.Size = New Size(52, 15)
        Label17.TabIndex = 18
        Label17.Text = "Teléfono"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.Location = New Point(24, 172)
        Label16.Name = "Label16"
        Label16.Size = New Size(105, 15)
        Label16.TabIndex = 17
        Label16.Text = "Ciudad / Provincia"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.Location = New Point(24, 199)
        Label15.Name = "Label15"
        Label15.Size = New Size(69, 15)
        Label15.TabIndex = 16
        Label15.Text = "Comuna (*)"
        ' 
        ' TxtDireccion
        ' 
        TxtDireccion.CharacterCasing = CharacterCasing.Upper
        TxtDireccion.Location = New Point(165, 138)
        TxtDireccion.Name = "TxtDireccion"
        TxtDireccion.Size = New Size(251, 23)
        TxtDireccion.TabIndex = 6
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.Location = New Point(24, 141)
        Label14.Name = "Label14"
        Label14.Size = New Size(73, 15)
        Label14.TabIndex = 15
        Label14.Text = "Dirección (*)"
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.Location = New Point(24, 112)
        Label13.Name = "Label13"
        Label13.Size = New Size(45, 15)
        Label13.TabIndex = 14
        Label13.Text = "Giro (*)"
        ' 
        ' TxtGiro
        ' 
        TxtGiro.CharacterCasing = CharacterCasing.Upper
        TxtGiro.Location = New Point(165, 109)
        TxtGiro.Name = "TxtGiro"
        TxtGiro.Size = New Size(251, 23)
        TxtGiro.TabIndex = 5
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.Location = New Point(24, 83)
        Label12.Name = "Label12"
        Label12.Size = New Size(135, 15)
        Label12.TabIndex = 2
        Label12.Text = "Actividad Económica (*)"
        ' 
        ' TxtTelefono
        ' 
        TxtTelefono.Location = New Point(165, 227)
        TxtTelefono.Name = "TxtTelefono"
        TxtTelefono.Size = New Size(125, 23)
        TxtTelefono.TabIndex = 10
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.Location = New Point(24, 54)
        Label11.Name = "Label11"
        Label11.Size = New Size(88, 15)
        Label11.TabIndex = 1
        Label11.Text = "Razón social (*)"
        ' 
        ' CmbActividadEconomica
        ' 
        CmbActividadEconomica.Font = New Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        CmbActividadEconomica.FormattingEnabled = True
        CmbActividadEconomica.Location = New Point(165, 80)
        CmbActividadEconomica.Name = "CmbActividadEconomica"
        CmbActividadEconomica.Size = New Size(251, 21)
        CmbActividadEconomica.TabIndex = 4
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(24, 25)
        Label1.Name = "Label1"
        Label1.Size = New Size(41, 15)
        Label1.TabIndex = 0
        Label1.Text = "Rut (*)"
        ' 
        ' TxtRazonSocial
        ' 
        TxtRazonSocial.CharacterCasing = CharacterCasing.Upper
        TxtRazonSocial.Location = New Point(165, 51)
        TxtRazonSocial.Name = "TxtRazonSocial"
        TxtRazonSocial.Size = New Size(251, 23)
        TxtRazonSocial.TabIndex = 3
        ' 
        ' TxtRutDv
        ' 
        TxtRutDv.Location = New Point(301, 22)
        TxtRutDv.Name = "TxtRutDv"
        TxtRutDv.Size = New Size(28, 23)
        TxtRutDv.TabIndex = 2
        ' 
        ' TxtWeb
        ' 
        TxtWeb.Location = New Point(165, 256)
        TxtWeb.Name = "TxtWeb"
        TxtWeb.Size = New Size(264, 23)
        TxtWeb.TabIndex = 13
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(TxtDteOficinas)
        GroupBox2.Controls.Add(Label9)
        GroupBox2.Controls.Add(TxtDteAnio)
        GroupBox2.Controls.Add(Label8)
        GroupBox2.Controls.Add(TxtDteNResolucion)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Location = New Point(492, 12)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(412, 100)
        GroupBox2.TabIndex = 22
        GroupBox2.TabStop = False
        GroupBox2.Text = "DTE"
        ' 
        ' TxtDteOficinas
        ' 
        TxtDteOficinas.Location = New Point(120, 67)
        TxtDteOficinas.Name = "TxtDteOficinas"
        TxtDteOficinas.Size = New Size(264, 23)
        TxtDteOficinas.TabIndex = 5
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Location = New Point(21, 70)
        Label9.Name = "Label9"
        Label9.Size = New Size(87, 15)
        Label9.TabIndex = 4
        Label9.Text = "Oficinas S.I.I (*)"
        ' 
        ' TxtDteAnio
        ' 
        TxtDteAnio.Location = New Point(302, 32)
        TxtDteAnio.Name = "TxtDteAnio"
        TxtDteAnio.Size = New Size(82, 23)
        TxtDteAnio.TabIndex = 3
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Location = New Point(251, 35)
        Label8.Name = "Label8"
        Label8.Size = New Size(45, 15)
        Label8.TabIndex = 2
        Label8.Text = "Año (*)"
        ' 
        ' TxtDteNResolucion
        ' 
        TxtDteNResolucion.Location = New Point(120, 32)
        TxtDteNResolucion.Name = "TxtDteNResolucion"
        TxtDteNResolucion.Size = New Size(125, 23)
        TxtDteNResolucion.TabIndex = 1
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(21, 35)
        Label7.Name = "Label7"
        Label7.Size = New Size(98, 15)
        Label7.TabIndex = 0
        Label7.Text = "N° Resolución (*)"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(TxtUrl)
        GroupBox3.Controls.Add(Label10)
        GroupBox3.Location = New Point(492, 118)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(412, 57)
        GroupBox3.TabIndex = 2
        GroupBox3.TabStop = False
        GroupBox3.Text = "Verificación de boletas"
        ' 
        ' TxtUrl
        ' 
        TxtUrl.Location = New Point(120, 25)
        TxtUrl.Name = "TxtUrl"
        TxtUrl.Size = New Size(264, 23)
        TxtUrl.TabIndex = 1
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.Location = New Point(19, 28)
        Label10.Name = "Label10"
        Label10.Size = New Size(28, 15)
        Label10.TabIndex = 0
        Label10.Text = "URL"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(TxtRepRutDv)
        GroupBox1.Controls.Add(TxtRepNombre)
        GroupBox1.Controls.Add(TxtRepRut)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Location = New Point(492, 182)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(412, 94)
        GroupBox1.TabIndex = 14
        GroupBox1.TabStop = False
        GroupBox1.Text = "Representante Legal"
        ' 
        ' TxtRepRutDv
        ' 
        TxtRepRutDv.Location = New Point(252, 26)
        TxtRepRutDv.Name = "TxtRepRutDv"
        TxtRepRutDv.Size = New Size(28, 23)
        TxtRepRutDv.TabIndex = 4
        ' 
        ' TxtRepNombre
        ' 
        TxtRepNombre.Location = New Point(120, 57)
        TxtRepNombre.Name = "TxtRepNombre"
        TxtRepNombre.Size = New Size(264, 23)
        TxtRepNombre.TabIndex = 3
        ' 
        ' TxtRepRut
        ' 
        TxtRepRut.Location = New Point(120, 26)
        TxtRepRut.Name = "TxtRepRut"
        TxtRepRut.Size = New Size(125, 23)
        TxtRepRut.TabIndex = 2
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(21, 60)
        Label4.Name = "Label4"
        Label4.Size = New Size(67, 15)
        Label4.TabIndex = 1
        Label4.Text = "Nombre (*)"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(21, 31)
        Label3.Name = "Label3"
        Label3.Size = New Size(41, 15)
        Label3.TabIndex = 0
        Label3.Text = "Rut (*)"
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(66, 321)
        Button2.Name = "Button2"
        Button2.Size = New Size(75, 23)
        Button2.TabIndex = 9
        Button2.Text = "Sucursales"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' ConfigDTE
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(940, 376)
        Controls.Add(Panel1)
        Name = "ConfigDTE"
        Text = "Parámetros Básicos"
        Panel1.ResumeLayout(False)
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents BtnCerrar As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents TxtRepRutDv As TextBox
    Friend WithEvents TxtRepNombre As TextBox
    Friend WithEvents TxtRepRut As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents TxtDteOficinas As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents TxtDteAnio As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents TxtDteNResolucion As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents TxtUrl As TextBox
    Friend WithEvents Label10 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtRut As TextBox
    Friend WithEvents TxtWeb As TextBox
    Friend WithEvents TxtRutDv As TextBox
    Friend WithEvents TxtRazonSocial As TextBox
    Friend WithEvents CmbActividadEconomica As ComboBox
    Friend WithEvents TxtTelefono As TextBox
    Friend WithEvents TxtGiro As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents TxtDireccion As TextBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnEditar As Button
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents CmbProvincia As ComboBox
    Friend WithEvents CmbComunas As ComboBox
End Class
