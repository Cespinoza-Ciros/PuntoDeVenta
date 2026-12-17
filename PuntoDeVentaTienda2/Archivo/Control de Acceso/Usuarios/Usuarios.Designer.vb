<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Usuarios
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
        Panel1 = New Panel()
        Label6 = New Label()
        CmbCajas = New ComboBox()
        Label5 = New Label()
        CmbPerfiles = New ComboBox()
        Label4 = New Label()
        TxtPassConfirm = New TextBox()
        Label3 = New Label()
        TxtPass = New TextBox()
        TxtNombre = New TextBox()
        TxtCodigo = New TextBox()
        Label2 = New Label()
        Label1 = New Label()
        GroupBox1 = New GroupBox()
        ChkAdministrador = New CheckBox()
        Panel2 = New Panel()
        RdLecturaEscritura = New RadioButton()
        RdLectura = New RadioButton()
        DataGridView1 = New DataGridView()
        usrCod = New DataGridViewTextBoxColumn()
        usrNombre = New DataGridViewTextBoxColumn()
        BtnCerrar = New Button()
        BtnNuevo = New Button()
        BtnGuardar = New Button()
        BtnCancelar = New Button()
        BtnEliminar = New Button()
        BtnEditar = New Button()
        BtnConfirmar = New Button()
        Panel1.SuspendLayout()
        GroupBox1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ControlLightLight
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(CmbCajas)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(CmbPerfiles)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(TxtPassConfirm)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(TxtPass)
        Panel1.Controls.Add(TxtNombre)
        Panel1.Controls.Add(TxtCodigo)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(GroupBox1)
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(363, 283)
        Panel1.TabIndex = 0
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(187, 101)
        Label6.Name = "Label6"
        Label6.Size = New Size(80, 15)
        Label6.TabIndex = 13
        Label6.Text = "Caja asignada"
        ' 
        ' CmbCajas
        ' 
        CmbCajas.DropDownStyle = ComboBoxStyle.DropDownList
        CmbCajas.FormattingEnabled = True
        CmbCajas.Location = New Point(187, 119)
        CmbCajas.Name = "CmbCajas"
        CmbCajas.Size = New Size(164, 23)
        CmbCajas.TabIndex = 12
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(17, 101)
        Label5.Name = "Label5"
        Label5.Size = New Size(103, 15)
        Label5.TabIndex = 11
        Label5.Text = "Selección de Perfil"
        ' 
        ' CmbPerfiles
        ' 
        CmbPerfiles.DropDownStyle = ComboBoxStyle.DropDownList
        CmbPerfiles.FormattingEnabled = True
        CmbPerfiles.Location = New Point(17, 119)
        CmbPerfiles.Name = "CmbPerfiles"
        CmbPerfiles.Size = New Size(164, 23)
        CmbPerfiles.TabIndex = 10
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(187, 57)
        Label4.Name = "Label4"
        Label4.Size = New Size(124, 15)
        Label4.TabIndex = 7
        Label4.Text = "Confirmar Contraseña"
        ' 
        ' TxtPassConfirm
        ' 
        TxtPassConfirm.Location = New Point(187, 75)
        TxtPassConfirm.Name = "TxtPassConfirm"
        TxtPassConfirm.PasswordChar = "*"c
        TxtPassConfirm.Size = New Size(164, 23)
        TxtPassConfirm.TabIndex = 6
        TxtPassConfirm.UseSystemPasswordChar = True
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(17, 57)
        Label3.Name = "Label3"
        Label3.Size = New Size(67, 15)
        Label3.TabIndex = 5
        Label3.Text = "Contraseña"
        ' 
        ' TxtPass
        ' 
        TxtPass.Location = New Point(17, 75)
        TxtPass.Name = "TxtPass"
        TxtPass.PasswordChar = "*"c
        TxtPass.Size = New Size(164, 23)
        TxtPass.TabIndex = 4
        ' 
        ' TxtNombre
        ' 
        TxtNombre.Location = New Point(140, 31)
        TxtNombre.Name = "TxtNombre"
        TxtNombre.Size = New Size(211, 23)
        TxtNombre.TabIndex = 3
        ' 
        ' TxtCodigo
        ' 
        TxtCodigo.Enabled = False
        TxtCodigo.Location = New Point(17, 31)
        TxtCodigo.Name = "TxtCodigo"
        TxtCodigo.Size = New Size(117, 23)
        TxtCodigo.TabIndex = 2
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(140, 13)
        Label2.Name = "Label2"
        Label2.Size = New Size(51, 15)
        Label2.TabIndex = 1
        Label2.Text = "Nombre"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(17, 13)
        Label1.Name = "Label1"
        Label1.Size = New Size(46, 15)
        Label1.TabIndex = 0
        Label1.Text = "Código"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(ChkAdministrador)
        GroupBox1.Controls.Add(Panel2)
        GroupBox1.Location = New Point(17, 160)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(331, 119)
        GroupBox1.TabIndex = 14
        GroupBox1.TabStop = False
        GroupBox1.Text = "Permisos"
        ' 
        ' ChkAdministrador
        ' 
        ChkAdministrador.AutoSize = True
        ChkAdministrador.Location = New Point(6, 22)
        ChkAdministrador.Name = "ChkAdministrador"
        ChkAdministrador.Size = New Size(102, 19)
        ChkAdministrador.TabIndex = 8
        ChkAdministrador.Text = "Administrador"
        ChkAdministrador.UseVisualStyleBackColor = True
        ' 
        ' Panel2
        ' 
        Panel2.Controls.Add(RdLecturaEscritura)
        Panel2.Controls.Add(RdLectura)
        Panel2.Location = New Point(6, 47)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(211, 62)
        Panel2.TabIndex = 9
        ' 
        ' RdLecturaEscritura
        ' 
        RdLecturaEscritura.AutoSize = True
        RdLecturaEscritura.Location = New Point(5, 38)
        RdLecturaEscritura.Name = "RdLecturaEscritura"
        RdLecturaEscritura.Size = New Size(120, 19)
        RdLecturaEscritura.TabIndex = 1
        RdLecturaEscritura.TabStop = True
        RdLecturaEscritura.Text = "Lectura / Escritura"
        RdLecturaEscritura.UseVisualStyleBackColor = True
        ' 
        ' RdLectura
        ' 
        RdLectura.AutoSize = True
        RdLectura.Location = New Point(5, 13)
        RdLectura.Name = "RdLectura"
        RdLectura.Size = New Size(64, 19)
        RdLectura.TabIndex = 0
        RdLectura.TabStop = True
        RdLectura.Text = "Lectura"
        RdLectura.UseVisualStyleBackColor = True
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {usrCod, usrNombre})
        DataGridView1.Location = New Point(12, 297)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersVisible = False
        DataGridView1.RowTemplate.Resizable = DataGridViewTriState.False
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DataGridView1.Size = New Size(467, 166)
        DataGridView1.TabIndex = 4
        ' 
        ' usrCod
        ' 
        usrCod.Frozen = True
        usrCod.HeaderText = "Login"
        usrCod.Name = "usrCod"
        usrCod.ReadOnly = True
        usrCod.Resizable = DataGridViewTriState.False
        usrCod.Width = 130
        ' 
        ' usrNombre
        ' 
        usrNombre.Frozen = True
        usrNombre.HeaderText = "Nombre"
        usrNombre.Name = "usrNombre"
        usrNombre.ReadOnly = True
        usrNombre.Resizable = DataGridViewTriState.False
        usrNombre.Width = 340
        ' 
        ' BtnCerrar
        ' 
        BtnCerrar.Location = New Point(381, 475)
        BtnCerrar.Name = "BtnCerrar"
        BtnCerrar.Size = New Size(98, 23)
        BtnCerrar.TabIndex = 1
        BtnCerrar.Text = "Cerrar"
        BtnCerrar.UseVisualStyleBackColor = True
        ' 
        ' BtnNuevo
        ' 
        BtnNuevo.Location = New Point(381, 17)
        BtnNuevo.Name = "BtnNuevo"
        BtnNuevo.Size = New Size(98, 23)
        BtnNuevo.TabIndex = 2
        BtnNuevo.Text = "Nuevo"
        BtnNuevo.UseVisualStyleBackColor = True
        ' 
        ' BtnGuardar
        ' 
        BtnGuardar.Location = New Point(381, 46)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.Size = New Size(98, 23)
        BtnGuardar.TabIndex = 3
        BtnGuardar.Text = "Guardar"
        BtnGuardar.UseVisualStyleBackColor = True
        BtnGuardar.Visible = False
        ' 
        ' BtnCancelar
        ' 
        BtnCancelar.Location = New Point(381, 75)
        BtnCancelar.Name = "BtnCancelar"
        BtnCancelar.Size = New Size(98, 23)
        BtnCancelar.TabIndex = 4
        BtnCancelar.Text = "Cancelar"
        BtnCancelar.UseVisualStyleBackColor = True
        BtnCancelar.Visible = False
        ' 
        ' BtnEliminar
        ' 
        BtnEliminar.Location = New Point(381, 133)
        BtnEliminar.Name = "BtnEliminar"
        BtnEliminar.Size = New Size(98, 23)
        BtnEliminar.TabIndex = 6
        BtnEliminar.Text = "Eliminar"
        BtnEliminar.UseVisualStyleBackColor = True
        BtnEliminar.Visible = False
        ' 
        ' BtnEditar
        ' 
        BtnEditar.Location = New Point(381, 104)
        BtnEditar.Name = "BtnEditar"
        BtnEditar.Size = New Size(98, 23)
        BtnEditar.TabIndex = 7
        BtnEditar.Text = "Editar"
        BtnEditar.UseVisualStyleBackColor = True
        ' 
        ' BtnConfirmar
        ' 
        BtnConfirmar.Location = New Point(381, 46)
        BtnConfirmar.Name = "BtnConfirmar"
        BtnConfirmar.Size = New Size(98, 23)
        BtnConfirmar.TabIndex = 8
        BtnConfirmar.Text = "Confirmar"
        BtnConfirmar.UseVisualStyleBackColor = True
        ' 
        ' Usuarios
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(492, 510)
        Controls.Add(BtnConfirmar)
        Controls.Add(BtnEditar)
        Controls.Add(BtnEliminar)
        Controls.Add(BtnCancelar)
        Controls.Add(BtnGuardar)
        Controls.Add(BtnNuevo)
        Controls.Add(BtnCerrar)
        Controls.Add(Panel1)
        Controls.Add(DataGridView1)
        Name = "Usuarios"
        Text = "Mantenedor de usuarios"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtPass As TextBox
    Friend WithEvents TxtNombre As TextBox
    Friend WithEvents TxtCodigo As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents ChkAdministrador As CheckBox
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtPassConfirm As TextBox
    Friend WithEvents Panel2 As Panel
    Friend WithEvents RdLecturaEscritura As RadioButton
    Friend WithEvents RdLectura As RadioButton
    Friend WithEvents Label6 As Label
    Friend WithEvents CmbCajas As ComboBox
    Friend WithEvents Label5 As Label
    Friend WithEvents CmbPerfiles As ComboBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents BtnNuevo As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents BtnEliminar As Button
    Friend WithEvents BtnEditar As Button
    Friend WithEvents BtnConfirmar As Button
    Friend WithEvents usrCod As DataGridViewTextBoxColumn
    Friend WithEvents usrNombre As DataGridViewTextBoxColumn
End Class
