<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FactListadoClientes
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
        Me.BtnCerrar = New System.Windows.Forms.Button()
        Me.BtnBuscar = New System.Windows.Forms.Button()
        Me.TxtBusqueda = New System.Windows.Forms.TextBox()
        Me.DgvClientes = New System.Windows.Forms.DataGridView()
        Me.rut = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.digito = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.razonSocial = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.LblRut = New System.Windows.Forms.Label()
        CType(Me.DgvClientes,System.ComponentModel.ISupportInitialize).BeginInit
        Me.SuspendLayout
        '
        'BtnCerrar
        '
        Me.BtnCerrar.Location = New System.Drawing.Point(474, 277)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(86, 26)
        Me.BtnCerrar.TabIndex = 11
        Me.BtnCerrar.Text = "Cerrar"
        Me.BtnCerrar.UseVisualStyleBackColor = true
        '
        'BtnBuscar
        '
        Me.BtnBuscar.Location = New System.Drawing.Point(194, 32)
        Me.BtnBuscar.Name = "BtnBuscar"
        Me.BtnBuscar.Size = New System.Drawing.Size(64, 20)
        Me.BtnBuscar.TabIndex = 10
        Me.BtnBuscar.Text = "Buscar"
        Me.BtnBuscar.UseVisualStyleBackColor = true
        '
        'TxtBusqueda
        '
        Me.TxtBusqueda.Location = New System.Drawing.Point(12, 32)
        Me.TxtBusqueda.Name = "TxtBusqueda"
        Me.TxtBusqueda.Size = New System.Drawing.Size(176, 20)
        Me.TxtBusqueda.TabIndex = 9
        '
        'DgvClientes
        '
        Me.DgvClientes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvClientes.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.rut, Me.digito, Me.razonSocial})
        Me.DgvClientes.Location = New System.Drawing.Point(12, 58)
        Me.DgvClientes.Name = "DgvClientes"
        Me.DgvClientes.RowHeadersVisible = false
        Me.DgvClientes.RowTemplate.Resizable = System.Windows.Forms.DataGridViewTriState.[False]
        Me.DgvClientes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.DgvClientes.Size = New System.Drawing.Size(548, 213)
        Me.DgvClientes.TabIndex = 8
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
        'digito
        '
        Me.digito.Frozen = true
        Me.digito.HeaderText = "Dígito"
        Me.digito.Name = "digito"
        Me.digito.ReadOnly = true
        Me.digito.Width = 50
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
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.Color.DodgerBlue
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 11!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.SystemColors.ButtonFace
        Me.Label1.Location = New System.Drawing.Point(12, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(547, 20)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Lista de clientes"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'LblRut
        '
        Me.LblRut.AutoSize = true
        Me.LblRut.Location = New System.Drawing.Point(12, 287)
        Me.LblRut.Name = "LblRut"
        Me.LblRut.Size = New System.Drawing.Size(39, 13)
        Me.LblRut.TabIndex = 13
        Me.LblRut.Text = "Label2"
        Me.LblRut.Visible = false
        '
        'FactListadoClientes
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(571, 312)
        Me.Controls.Add(Me.LblRut)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.BtnBuscar)
        Me.Controls.Add(Me.TxtBusqueda)
        Me.Controls.Add(Me.DgvClientes)
        Me.Name = "FactListadoClientes"
        Me.Text = "FactListadoClientes"
        CType(Me.DgvClientes,System.ComponentModel.ISupportInitialize).EndInit
        Me.ResumeLayout(false)
        Me.PerformLayout

End Sub

    Friend WithEvents BtnCerrar As Button
    Friend WithEvents BtnBuscar As Button
    Friend WithEvents TxtBusqueda As TextBox
    Friend WithEvents DgvClientes As DataGridView
    Friend WithEvents rut As DataGridViewTextBoxColumn
    Friend WithEvents digito As DataGridViewTextBoxColumn
    Friend WithEvents razonSocial As DataGridViewTextBoxColumn
    Friend WithEvents Label1 As Label
    Friend WithEvents LblRut As Label
End Class
