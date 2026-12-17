<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Cajeros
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
        TxtUsuario = New TextBox()
        Label3 = New Label()
        TxtDv = New TextBox()
        TxtNombreCompleto = New TextBox()
        Label2 = New Label()
        TxtRut = New TextBox()
        Label1 = New Label()
        DataGridView1 = New DataGridView()
        rut = New DataGridViewTextBoxColumn()
        usuario = New DataGridViewTextBoxColumn()
        nombreCompleto = New DataGridViewTextBoxColumn()
        BtnCerrar = New Button()
        BtnConfirmar = New Button()
        BtnEditar = New Button()
        BtnEliminar = New Button()
        BtnCancelar = New Button()
        BtnNuevo = New Button()
        BtnGuardar = New Button()
        Panel1.SuspendLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = SystemColors.ControlLightLight
        Panel1.Controls.Add(TxtUsuario)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(TxtDv)
        Panel1.Controls.Add(TxtNombreCompleto)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(TxtRut)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(12, 12)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(433, 161)
        Panel1.TabIndex = 0
        ' 
        ' TxtUsuario
        ' 
        TxtUsuario.Location = New Point(12, 116)
        TxtUsuario.Name = "TxtUsuario"
        TxtUsuario.Size = New Size(168, 23)
        TxtUsuario.TabIndex = 6
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(12, 98)
        Label3.Name = "Label3"
        Label3.Size = New Size(47, 15)
        Label3.TabIndex = 5
        Label3.Text = "Usuario"
        ' 
        ' TxtDv
        ' 
        TxtDv.Location = New Point(136, 28)
        TxtDv.Name = "TxtDv"
        TxtDv.Size = New Size(44, 23)
        TxtDv.TabIndex = 4
        ' 
        ' TxtNombreCompleto
        ' 
        TxtNombreCompleto.Location = New Point(12, 72)
        TxtNombreCompleto.Name = "TxtNombreCompleto"
        TxtNombreCompleto.Size = New Size(248, 23)
        TxtNombreCompleto.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 54)
        Label2.Name = "Label2"
        Label2.Size = New Size(107, 15)
        Label2.TabIndex = 2
        Label2.Text = "Nombre Completo"
        ' 
        ' TxtRut
        ' 
        TxtRut.Location = New Point(12, 28)
        TxtRut.Name = "TxtRut"
        TxtRut.Size = New Size(118, 23)
        TxtRut.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 10)
        Label1.Name = "Label1"
        Label1.Size = New Size(25, 15)
        Label1.TabIndex = 0
        Label1.Text = "Rut"
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Columns.AddRange(New DataGridViewColumn() {rut, usuario, nombreCompleto})
        DataGridView1.Location = New Point(12, 179)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersVisible = False
        DataGridView1.Size = New Size(433, 179)
        DataGridView1.TabIndex = 1
        ' 
        ' rut
        ' 
        rut.HeaderText = "Rut"
        rut.Name = "rut"
        rut.ReadOnly = True
        ' 
        ' usuario
        ' 
        usuario.HeaderText = "Usuario"
        usuario.Name = "usuario"
        usuario.ReadOnly = True
        ' 
        ' nombreCompleto
        ' 
        nombreCompleto.HeaderText = "Nombre Completo"
        nombreCompleto.Name = "nombreCompleto"
        nombreCompleto.ReadOnly = True
        nombreCompleto.Width = 230
        ' 
        ' BtnCerrar
        ' 
        BtnCerrar.Location = New Point(451, 361)
        BtnCerrar.Name = "BtnCerrar"
        BtnCerrar.Size = New Size(98, 23)
        BtnCerrar.TabIndex = 2
        BtnCerrar.Text = "Cerrar"
        BtnCerrar.UseVisualStyleBackColor = True
        ' 
        ' BtnConfirmar
        ' 
        BtnConfirmar.Location = New Point(451, 51)
        BtnConfirmar.Name = "BtnConfirmar"
        BtnConfirmar.Size = New Size(98, 23)
        BtnConfirmar.TabIndex = 13
        BtnConfirmar.Text = "Confirmar"
        BtnConfirmar.UseVisualStyleBackColor = True
        ' 
        ' BtnEditar
        ' 
        BtnEditar.Location = New Point(451, 109)
        BtnEditar.Name = "BtnEditar"
        BtnEditar.Size = New Size(98, 23)
        BtnEditar.TabIndex = 12
        BtnEditar.Text = "Editar"
        BtnEditar.UseVisualStyleBackColor = True
        ' 
        ' BtnEliminar
        ' 
        BtnEliminar.Location = New Point(451, 138)
        BtnEliminar.Name = "BtnEliminar"
        BtnEliminar.Size = New Size(98, 23)
        BtnEliminar.TabIndex = 11
        BtnEliminar.Text = "Eliminar"
        BtnEliminar.UseVisualStyleBackColor = True
        BtnEliminar.Visible = False
        ' 
        ' BtnCancelar
        ' 
        BtnCancelar.Location = New Point(451, 80)
        BtnCancelar.Name = "BtnCancelar"
        BtnCancelar.Size = New Size(98, 23)
        BtnCancelar.TabIndex = 10
        BtnCancelar.Text = "Cancelar"
        BtnCancelar.UseVisualStyleBackColor = True
        BtnCancelar.Visible = False
        ' 
        ' BtnNuevo
        ' 
        BtnNuevo.Location = New Point(451, 22)
        BtnNuevo.Name = "BtnNuevo"
        BtnNuevo.Size = New Size(98, 23)
        BtnNuevo.TabIndex = 9
        BtnNuevo.Text = "Nuevo"
        BtnNuevo.UseVisualStyleBackColor = True
        ' 
        ' BtnGuardar
        ' 
        BtnGuardar.Location = New Point(451, 51)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.Size = New Size(98, 23)
        BtnGuardar.TabIndex = 14
        BtnGuardar.Text = "Guardar"
        BtnGuardar.UseVisualStyleBackColor = True
        BtnGuardar.Visible = False
        ' 
        ' Cajeros
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(559, 396)
        Controls.Add(BtnGuardar)
        Controls.Add(BtnConfirmar)
        Controls.Add(BtnEditar)
        Controls.Add(BtnEliminar)
        Controls.Add(BtnCancelar)
        Controls.Add(BtnNuevo)
        Controls.Add(BtnCerrar)
        Controls.Add(DataGridView1)
        Controls.Add(Panel1)
        Name = "Cajeros"
        Text = "Cajeros"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents TxtRut As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtUsuario As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents TxtDv As TextBox
    Friend WithEvents TxtNombreCompleto As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents rut As DataGridViewTextBoxColumn
    Friend WithEvents usuario As DataGridViewTextBoxColumn
    Friend WithEvents nombreCompleto As DataGridViewTextBoxColumn
    Friend WithEvents BtnConfirmar As Button
    Friend WithEvents BtnEditar As Button
    Friend WithEvents BtnEliminar As Button
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents BtnNuevo As Button
    Friend WithEvents BtnGuardar As Button
End Class
