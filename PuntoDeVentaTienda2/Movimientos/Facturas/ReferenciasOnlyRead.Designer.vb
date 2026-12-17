<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ReferenciasOnlyRead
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
        Me.DgvReferencias = New System.Windows.Forms.DataGridView()
        Me.tipodocumento = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.folio = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.fecha = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.BtnCerrar = New System.Windows.Forms.Button()
        CType(Me.DgvReferencias, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'DgvReferencias
        '
        Me.DgvReferencias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DgvReferencias.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.tipodocumento, Me.folio, Me.fecha})
        Me.DgvReferencias.Location = New System.Drawing.Point(4, 16)
        Me.DgvReferencias.Name = "DgvReferencias"
        Me.DgvReferencias.ReadOnly = True
        Me.DgvReferencias.Size = New System.Drawing.Size(484, 261)
        Me.DgvReferencias.TabIndex = 1
        '
        'tipodocumento
        '
        Me.tipodocumento.Frozen = True
        Me.tipodocumento.HeaderText = "Tipo Documento"
        Me.tipodocumento.Name = "tipodocumento"
        Me.tipodocumento.ReadOnly = True
        Me.tipodocumento.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.tipodocumento.Width = 200
        '
        'folio
        '
        Me.folio.Frozen = True
        Me.folio.HeaderText = "Folio"
        Me.folio.Name = "folio"
        Me.folio.ReadOnly = True
        Me.folio.Width = 120
        '
        'fecha
        '
        Me.fecha.Frozen = True
        Me.fecha.HeaderText = "Fecha"
        Me.fecha.Name = "fecha"
        Me.fecha.ReadOnly = True
        Me.fecha.Width = 120
        '
        'BtnCerrar
        '
        Me.BtnCerrar.Location = New System.Drawing.Point(413, 283)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(75, 23)
        Me.BtnCerrar.TabIndex = 2
        Me.BtnCerrar.Text = "Cerrar"
        Me.BtnCerrar.UseVisualStyleBackColor = True
        '
        'ReferenciasOnlyRead
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(492, 316)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.DgvReferencias)
        Me.Name = "ReferenciasOnlyRead"
        Me.Text = "ReferenciasOnlyRead"
        CType(Me.DgvReferencias, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents DgvReferencias As DataGridView
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents tipodocumento As DataGridViewTextBoxColumn
    Friend WithEvents folio As DataGridViewTextBoxColumn
    Friend WithEvents fecha As DataGridViewTextBoxColumn
End Class
