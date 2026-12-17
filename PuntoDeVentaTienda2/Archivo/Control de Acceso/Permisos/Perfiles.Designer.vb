<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Perfiles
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
        TrvPerfiles = New TreeView()
        BtnCerrar = New Button()
        Label1 = New Label()
        txtCodigo = New TextBox()
        TxtDescripcion = New TextBox()
        Label2 = New Label()
        GroupBox1 = New GroupBox()
        DgvPerfiles = New DataGridView()
        cod = New DataGridViewTextBoxColumn()
        desc = New DataGridViewTextBoxColumn()
        GroupBox2 = New GroupBox()
        BtnEditar = New Button()
        BtnGuardar = New Button()
        BtnCancelar = New Button()
        BtnEliminar = New Button()
        BtnNuevo = New Button()
        BtnRegistrar = New Button()
        GroupBox1.SuspendLayout()
        CType(DgvPerfiles, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' TrvPerfiles
        ' 
        TrvPerfiles.CheckBoxes = True
        TrvPerfiles.FullRowSelect = True
        TrvPerfiles.Location = New Point(6, 22)
        TrvPerfiles.Name = "TrvPerfiles"
        TrvPerfiles.Size = New Size(296, 255)
        TrvPerfiles.TabIndex = 0
        ' 
        ' BtnCerrar
        ' 
        BtnCerrar.Location = New Point(521, 368)
        BtnCerrar.Name = "BtnCerrar"
        BtnCerrar.Size = New Size(75, 23)
        BtnCerrar.TabIndex = 1
        BtnCerrar.Text = "Cerrar"
        BtnCerrar.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(12, 10)
        Label1.Name = "Label1"
        Label1.Size = New Size(46, 15)
        Label1.TabIndex = 2
        Label1.Text = "Código"
        ' 
        ' txtCodigo
        ' 
        txtCodigo.Enabled = False
        txtCodigo.Location = New Point(86, 6)
        txtCodigo.Name = "txtCodigo"
        txtCodigo.Size = New Size(100, 23)
        txtCodigo.TabIndex = 3
        ' 
        ' TxtDescripcion
        ' 
        TxtDescripcion.Enabled = False
        TxtDescripcion.Location = New Point(86, 35)
        TxtDescripcion.Name = "TxtDescripcion"
        TxtDescripcion.Size = New Size(228, 23)
        TxtDescripcion.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(12, 38)
        Label2.Name = "Label2"
        Label2.Size = New Size(69, 15)
        Label2.TabIndex = 5
        Label2.Text = "Descripción"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(DgvPerfiles)
        GroupBox1.Location = New Point(329, 74)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(285, 283)
        GroupBox1.TabIndex = 7
        GroupBox1.TabStop = False
        GroupBox1.Text = "Perfiles"
        ' 
        ' DgvPerfiles
        ' 
        DgvPerfiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvPerfiles.Columns.AddRange(New DataGridViewColumn() {cod, desc})
        DgvPerfiles.Location = New Point(6, 22)
        DgvPerfiles.Name = "DgvPerfiles"
        DgvPerfiles.RowHeadersVisible = False
        DgvPerfiles.Size = New Size(273, 255)
        DgvPerfiles.TabIndex = 0
        ' 
        ' cod
        ' 
        cod.Frozen = True
        cod.HeaderText = "Código"
        cod.Name = "cod"
        cod.ReadOnly = True
        ' 
        ' desc
        ' 
        desc.Frozen = True
        desc.HeaderText = "Descripción"
        desc.Name = "desc"
        desc.ReadOnly = True
        desc.Width = 180
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(TrvPerfiles)
        GroupBox2.Location = New Point(12, 74)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(311, 283)
        GroupBox2.TabIndex = 8
        GroupBox2.TabStop = False
        GroupBox2.Text = "Permisos"
        ' 
        ' BtnEditar
        ' 
        BtnEditar.Location = New Point(140, 368)
        BtnEditar.Name = "BtnEditar"
        BtnEditar.Size = New Size(107, 23)
        BtnEditar.TabIndex = 9
        BtnEditar.Text = "Editar"
        BtnEditar.UseVisualStyleBackColor = True
        ' 
        ' BtnGuardar
        ' 
        BtnGuardar.Location = New Point(140, 368)
        BtnGuardar.Name = "BtnGuardar"
        BtnGuardar.Size = New Size(107, 23)
        BtnGuardar.TabIndex = 10
        BtnGuardar.Text = "Guardar cambios"
        BtnGuardar.UseVisualStyleBackColor = True
        ' 
        ' BtnCancelar
        ' 
        BtnCancelar.Location = New Point(253, 368)
        BtnCancelar.Name = "BtnCancelar"
        BtnCancelar.Size = New Size(75, 23)
        BtnCancelar.TabIndex = 11
        BtnCancelar.Text = "Cancelar"
        BtnCancelar.UseVisualStyleBackColor = True
        ' 
        ' BtnEliminar
        ' 
        BtnEliminar.Location = New Point(334, 368)
        BtnEliminar.Name = "BtnEliminar"
        BtnEliminar.Size = New Size(75, 23)
        BtnEliminar.TabIndex = 12
        BtnEliminar.Text = "Eliminar"
        BtnEliminar.UseVisualStyleBackColor = True
        ' 
        ' BtnNuevo
        ' 
        BtnNuevo.Location = New Point(27, 368)
        BtnNuevo.Name = "BtnNuevo"
        BtnNuevo.Size = New Size(107, 23)
        BtnNuevo.TabIndex = 13
        BtnNuevo.Text = "Nuevo Perfil"
        BtnNuevo.UseVisualStyleBackColor = True
        ' 
        ' BtnRegistrar
        ' 
        BtnRegistrar.Location = New Point(27, 368)
        BtnRegistrar.Name = "BtnRegistrar"
        BtnRegistrar.Size = New Size(107, 23)
        BtnRegistrar.TabIndex = 14
        BtnRegistrar.Text = "Confirmar"
        BtnRegistrar.UseVisualStyleBackColor = True
        ' 
        ' Perfiles
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(620, 401)
        Controls.Add(BtnRegistrar)
        Controls.Add(BtnNuevo)
        Controls.Add(BtnEditar)
        Controls.Add(BtnEliminar)
        Controls.Add(BtnCancelar)
        Controls.Add(BtnGuardar)
        Controls.Add(GroupBox1)
        Controls.Add(Label2)
        Controls.Add(TxtDescripcion)
        Controls.Add(txtCodigo)
        Controls.Add(Label1)
        Controls.Add(BtnCerrar)
        Controls.Add(GroupBox2)
        Name = "Perfiles"
        Text = "Permisos"
        GroupBox1.ResumeLayout(False)
        CType(DgvPerfiles, ComponentModel.ISupportInitialize).EndInit()
        GroupBox2.ResumeLayout(False)
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents TrvPerfiles As TreeView
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtCodigo As TextBox
    Friend WithEvents TxtDescripcion As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents DgvPerfiles As DataGridView
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents cod As DataGridViewTextBoxColumn
    Friend WithEvents desc As DataGridViewTextBoxColumn
    Friend WithEvents BtnEditar As Button
    Friend WithEvents BtnGuardar As Button
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents BtnEliminar As Button
    Friend WithEvents BtnNuevo As Button
    Friend WithEvents BtnRegistrar As Button
End Class
