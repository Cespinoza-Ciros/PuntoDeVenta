<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Compuestos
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
        DgvProductos = New DataGridView()
        codigo = New DataGridViewTextBoxColumn()
        descripcion = New DataGridViewTextBoxColumn()
        BtnCompuestosCerrar = New Button()
        TxtCompuestoBusqueda = New TextBox()
        BtnCompuestosBuscar = New Button()
        GroupBox1 = New GroupBox()
        DgvProductosRegistrados = New DataGridView()
        agregadoCodigo = New DataGridViewTextBoxColumn()
        agregadoDescripcion = New DataGridViewTextBoxColumn()
        agregadosCantidad = New DataGridViewTextBoxColumn()
        GroupBox2 = New GroupBox()
        BtnAgregar = New Button()
        TxtCantidad = New TextBox()
        TxtDescripcion = New TextBox()
        TxtCodigo = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        Label4 = New Label()
        CType(DgvProductos, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox1.SuspendLayout()
        CType(DgvProductosRegistrados, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' DgvProductos
        ' 
        DgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvProductos.Columns.AddRange(New DataGridViewColumn() {codigo, descripcion})
        DgvProductos.Location = New Point(12, 41)
        DgvProductos.Name = "DgvProductos"
        DgvProductos.RowHeadersVisible = False
        DgvProductos.Size = New Size(340, 181)
        DgvProductos.TabIndex = 0
        ' 
        ' codigo
        ' 
        codigo.Frozen = True
        codigo.HeaderText = "Código"
        codigo.Name = "codigo"
        codigo.ReadOnly = True
        ' 
        ' descripcion
        ' 
        descripcion.Frozen = True
        descripcion.HeaderText = "Descripción"
        descripcion.Name = "descripcion"
        descripcion.ReadOnly = True
        descripcion.Width = 230
        ' 
        ' BtnCompuestosCerrar
        ' 
        BtnCompuestosCerrar.Location = New Point(798, 228)
        BtnCompuestosCerrar.Name = "BtnCompuestosCerrar"
        BtnCompuestosCerrar.Size = New Size(107, 23)
        BtnCompuestosCerrar.TabIndex = 1
        BtnCompuestosCerrar.Text = "Cerrar"
        BtnCompuestosCerrar.UseVisualStyleBackColor = True
        ' 
        ' TxtCompuestoBusqueda
        ' 
        TxtCompuestoBusqueda.Location = New Point(12, 12)
        TxtCompuestoBusqueda.Name = "TxtCompuestoBusqueda"
        TxtCompuestoBusqueda.Size = New Size(186, 23)
        TxtCompuestoBusqueda.TabIndex = 2
        ' 
        ' BtnCompuestosBuscar
        ' 
        BtnCompuestosBuscar.Location = New Point(204, 12)
        BtnCompuestosBuscar.Name = "BtnCompuestosBuscar"
        BtnCompuestosBuscar.Size = New Size(75, 23)
        BtnCompuestosBuscar.TabIndex = 3
        BtnCompuestosBuscar.Text = "Buscar"
        BtnCompuestosBuscar.UseVisualStyleBackColor = True
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(DgvProductosRegistrados)
        GroupBox1.Location = New Point(564, 24)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(341, 198)
        GroupBox1.TabIndex = 4
        GroupBox1.TabStop = False
        GroupBox1.Text = "Registrado"
        ' 
        ' DgvProductosRegistrados
        ' 
        DgvProductosRegistrados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvProductosRegistrados.Columns.AddRange(New DataGridViewColumn() {agregadoCodigo, agregadoDescripcion, agregadosCantidad})
        DgvProductosRegistrados.Location = New Point(6, 42)
        DgvProductosRegistrados.Name = "DgvProductosRegistrados"
        DgvProductosRegistrados.RowHeadersVisible = False
        DgvProductosRegistrados.Size = New Size(327, 150)
        DgvProductosRegistrados.TabIndex = 0
        ' 
        ' agregadoCodigo
        ' 
        agregadoCodigo.Frozen = True
        agregadoCodigo.HeaderText = "Código"
        agregadoCodigo.Name = "agregadoCodigo"
        agregadoCodigo.ReadOnly = True
        agregadoCodigo.Width = 60
        ' 
        ' agregadoDescripcion
        ' 
        agregadoDescripcion.Frozen = True
        agregadoDescripcion.HeaderText = "Descripción"
        agregadoDescripcion.Name = "agregadoDescripcion"
        agregadoDescripcion.ReadOnly = True
        agregadoDescripcion.Width = 200
        ' 
        ' agregadosCantidad
        ' 
        agregadosCantidad.Frozen = True
        agregadosCantidad.HeaderText = "Cantidad"
        agregadosCantidad.Name = "agregadosCantidad"
        agregadosCantidad.ReadOnly = True
        agregadosCantidad.Width = 60
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(BtnAgregar)
        GroupBox2.Controls.Add(TxtCantidad)
        GroupBox2.Controls.Add(TxtDescripcion)
        GroupBox2.Controls.Add(TxtCodigo)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(Label1)
        GroupBox2.Location = New Point(358, 24)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(200, 198)
        GroupBox2.TabIndex = 5
        GroupBox2.TabStop = False
        GroupBox2.Text = "Seleccionado"
        ' 
        ' BtnAgregar
        ' 
        BtnAgregar.Location = New Point(59, 164)
        BtnAgregar.Name = "BtnAgregar"
        BtnAgregar.Size = New Size(75, 23)
        BtnAgregar.TabIndex = 6
        BtnAgregar.Text = "Agregar"
        BtnAgregar.UseVisualStyleBackColor = True
        ' 
        ' TxtCantidad
        ' 
        TxtCantidad.Location = New Point(19, 135)
        TxtCantidad.Name = "TxtCantidad"
        TxtCantidad.Size = New Size(55, 23)
        TxtCantidad.TabIndex = 5
        ' 
        ' TxtDescripcion
        ' 
        TxtDescripcion.Enabled = False
        TxtDescripcion.Location = New Point(19, 91)
        TxtDescripcion.Name = "TxtDescripcion"
        TxtDescripcion.Size = New Size(175, 23)
        TxtDescripcion.TabIndex = 4
        ' 
        ' TxtCodigo
        ' 
        TxtCodigo.Enabled = False
        TxtCodigo.Location = New Point(19, 47)
        TxtCodigo.Name = "TxtCodigo"
        TxtCodigo.Size = New Size(100, 23)
        TxtCodigo.TabIndex = 3
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(19, 117)
        Label3.Name = "Label3"
        Label3.Size = New Size(55, 15)
        Label3.TabIndex = 2
        Label3.Text = "Cantidad"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(19, 73)
        Label2.Name = "Label2"
        Label2.Size = New Size(69, 15)
        Label2.TabIndex = 1
        Label2.Text = "Descripción"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(19, 29)
        Label1.Name = "Label1"
        Label1.Size = New Size(46, 15)
        Label1.TabIndex = 0
        Label1.Text = "Código"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Italic)
        Label4.Location = New Point(570, 228)
        Label4.Name = "Label4"
        Label4.Size = New Size(210, 15)
        Label4.TabIndex = 6
        Label4.Text = "Doble click en un elemento para quitar"
        ' 
        ' Compuestos
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(913, 263)
        Controls.Add(Label4)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Controls.Add(BtnCompuestosBuscar)
        Controls.Add(TxtCompuestoBusqueda)
        Controls.Add(BtnCompuestosCerrar)
        Controls.Add(DgvProductos)
        Name = "Compuestos"
        Text = "Recetas y Combos"
        CType(DgvProductos, ComponentModel.ISupportInitialize).EndInit()
        GroupBox1.ResumeLayout(False)
        CType(DgvProductosRegistrados, ComponentModel.ISupportInitialize).EndInit()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DgvProductos As DataGridView
    Friend WithEvents BtnCompuestosCerrar As Button
    Friend WithEvents TxtCompuestoBusqueda As TextBox
    Friend WithEvents BtnCompuestosBuscar As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents DgvProductosRegistrados As DataGridView
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents BtnAgregar As Button
    Friend WithEvents TxtCantidad As TextBox
    Friend WithEvents TxtDescripcion As TextBox
    Friend WithEvents TxtCodigo As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents codigo As DataGridViewTextBoxColumn
    Friend WithEvents descripcion As DataGridViewTextBoxColumn
    Friend WithEvents agregadoCodigo As DataGridViewTextBoxColumn
    Friend WithEvents agregadoDescripcion As DataGridViewTextBoxColumn
    Friend WithEvents agregadosCantidad As DataGridViewTextBoxColumn
    Friend WithEvents Label4 As Label
End Class
