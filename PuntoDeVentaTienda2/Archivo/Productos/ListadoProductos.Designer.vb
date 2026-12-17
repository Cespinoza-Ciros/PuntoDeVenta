<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ListadoProductosFacturas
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
        articulo = New DataGridViewTextBoxColumn()
        departamento = New DataGridViewTextBoxColumn()
        codigo_barras = New DataGridViewTextBoxColumn()
        BtnCerrar = New Button()
        TxtBusquedaProducto = New TextBox()
        Label1 = New Label()
        CType(DgvProductos, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' DgvProductos
        ' 
        DgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DgvProductos.Columns.AddRange(New DataGridViewColumn() {codigo, articulo, departamento, codigo_barras})
        DgvProductos.Location = New Point(12, 64)
        DgvProductos.Name = "DgvProductos"
        DgvProductos.RowHeadersVisible = False
        DgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        DgvProductos.Size = New Size(537, 246)
        DgvProductos.TabIndex = 0
        ' 
        ' codigo
        ' 
        codigo.Frozen = True
        codigo.HeaderText = "Código"
        codigo.Name = "codigo"
        codigo.ReadOnly = True
        ' 
        ' articulo
        ' 
        articulo.Frozen = True
        articulo.HeaderText = "Artículo"
        articulo.Name = "articulo"
        articulo.ReadOnly = True
        ' 
        ' departamento
        ' 
        departamento.Frozen = True
        departamento.HeaderText = "Departamento"
        departamento.Name = "departamento"
        departamento.ReadOnly = True
        departamento.Width = 230
        ' 
        ' codigo_barras
        ' 
        codigo_barras.Frozen = True
        codigo_barras.HeaderText = "Cod. Barras"
        codigo_barras.Name = "codigo_barras"
        codigo_barras.ReadOnly = True
        ' 
        ' BtnCerrar
        ' 
        BtnCerrar.Location = New Point(433, 316)
        BtnCerrar.Name = "BtnCerrar"
        BtnCerrar.Size = New Size(116, 30)
        BtnCerrar.TabIndex = 1
        BtnCerrar.Text = "Cerrar"
        BtnCerrar.UseVisualStyleBackColor = True
        ' 
        ' TxtBusquedaProducto
        ' 
        TxtBusquedaProducto.Location = New Point(12, 35)
        TxtBusquedaProducto.Name = "TxtBusquedaProducto"
        TxtBusquedaProducto.Size = New Size(323, 23)
        TxtBusquedaProducto.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.DodgerBlue
        Label1.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        Label1.ForeColor = SystemColors.ButtonFace
        Label1.Location = New Point(12, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(537, 23)
        Label1.TabIndex = 3
        Label1.Text = "Lista de productos"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ListadoProductos
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(561, 356)
        Controls.Add(Label1)
        Controls.Add(TxtBusquedaProducto)
        Controls.Add(BtnCerrar)
        Controls.Add(DgvProductos)
        Name = "ListadoProductos"
        Text = "Artículos"
        CType(DgvProductos, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DgvProductos As DataGridView
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents codigo As DataGridViewTextBoxColumn
    Friend WithEvents articulo As DataGridViewTextBoxColumn
    Friend WithEvents departamento As DataGridViewTextBoxColumn
    Friend WithEvents codigo_barras As DataGridViewTextBoxColumn
    Friend WithEvents TxtBusquedaProducto As TextBox
    Friend WithEvents Label1 As Label
End Class
