<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ListadoClientes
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
        Me.DgvClientes = New System.Windows.Forms.DataGridView()
        Me.rut = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.razonSocial = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.TxtBusqueda = New System.Windows.Forms.TextBox()
        Me.BtnBuscar = New System.Windows.Forms.Button()
        Me.BtnCerrar = New System.Windows.Forms.Button()
        CType(Me.DgvClientes,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'DgvClientes
        '
        Me.DgvClientes.AllowUserToAddRows = false
        Me.DgvClientes.AllowUserToDeleteRows = false
        Me.DgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvClientes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.rut, Me.razonSocial})
        Me.DgvClientes.Location = New System.Drawing.Point(10, 53)
        Me.DgvClientes.Name = "DgvClientes"
        Me.DgvClientes.ReadOnly = true
        Me.DgvClientes.RowHeadersVisible = false
        Me.DgvClientes.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvClientes.Size = New System.Drawing.Size(548, 213)
        Me.DgvClientes.TabIndex = 4
        '
        'rut
        '
        Me.rut.Frozen = true
        Me.rut.HeaderText = "Rut"
        Me.rut.Name = "rut"
        Me.rut.ReadOnly = true
        Me.rut.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.rut.Width = 150
        '
        'razonSocial
        '
        Me.razonSocial.Frozen = true
        Me.razonSocial.HeaderText = "Razón Social"
        Me.razonSocial.Name = "razonSocial"
        Me.razonSocial.ReadOnly = true
        Me.razonSocial.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.razonSocial.Width = 500
        '
        'TxtBusqueda
        '
        Me.TxtBusqueda.Location = New System.Drawing.Point(10, 28)
        Me.TxtBusqueda.Name = "TxtBusqueda"
        Me.TxtBusqueda.Size = New System.Drawing.Size(176, 20)
        Me.TxtBusqueda.TabIndex = 5
        '
        'BtnBuscar
        '
        Me.BtnBuscar.Location = New System.Drawing.Point(191, 28)
        Me.BtnBuscar.Name = "BtnBuscar"
        Me.BtnBuscar.Size = New System.Drawing.Size(64, 20)
        Me.BtnBuscar.TabIndex = 6
        Me.BtnBuscar.Text = "Buscar"
        Me.BtnBuscar.UseVisualStyleBackColor = true
        '
        'BtnCerrar
        '
        Me.BtnCerrar.Location = New System.Drawing.Point(471, 271)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(86, 26)
        Me.BtnCerrar.TabIndex = 7
        Me.BtnCerrar.Text = "Cerrar"
        Me.BtnCerrar.UseVisualStyleBackColor = true
        '
        'ListadoClientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(567, 305)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.BtnBuscar)
        Me.Controls.Add(Me.TxtBusqueda)
        Me.Controls.Add(Me.DgvClientes)
        Me.Name = "ListadoClientes"
        Me.Text = "ListadoClientes"
        CType(Me.DgvClientes,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

    Friend WithEvents DgvClientes As DataGridView
    Friend WithEvents rut As DataGridViewTextBoxColumn
    Friend WithEvents razonSocial As DataGridViewTextBoxColumn
    Friend WithEvents TxtBusqueda As TextBox
    Friend WithEvents BtnBuscar As Button
    Friend WithEvents BtnCerrar As Button
End Class
