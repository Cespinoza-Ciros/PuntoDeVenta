<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FactListadoProductos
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtBusquedaProducto = New System.Windows.Forms.TextBox()
        Me.BtnCerrar = New System.Windows.Forms.Button()
        Me.DgvProductos = New System.Windows.Forms.DataGridView()
        Me.codigo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.articulo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.departamento = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.codigo_barras = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.LblCodArti = New System.Windows.Forms.Label()
        CType(Me.DgvProductos,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.DodgerBlue
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(460, 20)
        Me.Label1.TabIndex = 7
        Me.Label1.Text = "Lista de productos"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'TxtBusquedaProducto
        '
        Me.TxtBusquedaProducto.Location = New System.Drawing.Point(12, 31)
        Me.TxtBusquedaProducto.Name = "TxtBusquedaProducto"
        Me.TxtBusquedaProducto.Size = New System.Drawing.Size(277, 20)
        Me.TxtBusquedaProducto.TabIndex = 6
        '
        'BtnCerrar
        '
        Me.BtnCerrar.Location = New System.Drawing.Point(441, 275)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(99, 26)
        Me.BtnCerrar.TabIndex = 5
        Me.BtnCerrar.Text = "Cerrar"
        Me.BtnCerrar.UseVisualStyleBackColor = true
        '
        'DgvProductos
        '
        Me.DgvProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvProductos.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.codigo, Me.articulo, Me.departamento, Me.codigo_barras})
        Me.DgvProductos.Location = New System.Drawing.Point(12, 56)
        Me.DgvProductos.Name = "DgvProductos"
        Me.DgvProductos.RowHeadersVisible = false
        Me.DgvProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvProductos.Size = New System.Drawing.Size(528, 213)
        Me.DgvProductos.TabIndex = 4
        '
        'codigo
        '
        Me.codigo.Frozen = true
        Me.codigo.HeaderText = "Código"
        Me.codigo.Name = "codigo"
        Me.codigo.ReadOnly = true
        '
        'articulo
        '
        Me.articulo.Frozen = true
        Me.articulo.HeaderText = "Artículo"
        Me.articulo.Name = "articulo"
        Me.articulo.ReadOnly = true
        '
        'departamento
        '
        Me.departamento.Frozen = true
        Me.departamento.HeaderText = "Departamento"
        Me.departamento.Name = "departamento"
        Me.departamento.ReadOnly = true
        Me.departamento.Width = 230
        '
        'codigo_barras
        '
        Me.codigo_barras.Frozen = true
        Me.codigo_barras.HeaderText = "Cod. Barras"
        Me.codigo_barras.Name = "codigo_barras"
        Me.codigo_barras.ReadOnly = true
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(295, 31)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 20)
        Me.Button1.TabIndex = 8
        Me.Button1.Text = "Buscar"
        Me.Button1.UseVisualStyleBackColor = true
        '
        'LblCodArti
        '
        Me.LblCodArti.AutoSize = true
        Me.LblCodArti.Location = New System.Drawing.Point(16, 287)
        Me.LblCodArti.Name = "LblCodArti"
        Me.LblCodArti.Size = New System.Drawing.Size(39, 13)
        Me.LblCodArti.TabIndex = 9
        Me.LblCodArti.Text = "Label2"
        Me.LblCodArti.Visible = false
        '
        'FactListadoProductos
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(552, 309)
        Me.Controls.Add(Me.LblCodArti)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtBusquedaProducto)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.DgvProductos)
        Me.Name = "FactListadoProductos"
        Me.Text = "FactListadoProductos"
        CType(Me.DgvProductos,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents TxtBusquedaProducto As TextBox
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents DgvProductos As DataGridView
    Friend WithEvents codigo As DataGridViewTextBoxColumn
    Friend WithEvents articulo As DataGridViewTextBoxColumn
    Friend WithEvents departamento As DataGridViewTextBoxColumn
    Friend WithEvents codigo_barras As DataGridViewTextBoxColumn
    Friend WithEvents Button1 As Button
    Friend WithEvents LblCodArti As Label
End Class
