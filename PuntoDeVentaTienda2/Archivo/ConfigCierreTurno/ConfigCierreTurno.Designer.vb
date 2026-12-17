<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ConfigCierreTurno
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.BtnAceptar = New System.Windows.Forms.Button()
        Me.BtnCerrar = New System.Windows.Forms.Button()
        Me.ChkInfVentasPorAtendedor = New System.Windows.Forms.CheckBox()
        Me.ChkInfVentasDeptoPorAtendedor = New System.Windows.Forms.CheckBox()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.ChkInfInfTotalPorDescuento = New System.Windows.Forms.CheckBox()
        Me.ChkInfVentasPorDepartamento = New System.Windows.Forms.CheckBox()
        Me.ChkInformeVentasPorFormaPago = New System.Windows.Forms.CheckBox()
        Me.ChkInformeVentasPorDoc = New System.Windows.Forms.CheckBox()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.GroupBox3 = New System.Windows.Forms.GroupBox()
        Me.ChkOmitirSinMovimiento = New System.Windows.Forms.CheckBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'BtnAceptar
        '
        Me.BtnAceptar.Location = New System.Drawing.Point(268, 344)
        Me.BtnAceptar.Name = "BtnAceptar"
        Me.BtnAceptar.Size = New System.Drawing.Size(96, 30)
        Me.BtnAceptar.TabIndex = 5
        Me.BtnAceptar.Text = "Guardar"
        Me.BtnAceptar.UseVisualStyleBackColor = True
        '
        'BtnCerrar
        '
        Me.BtnCerrar.Location = New System.Drawing.Point(170, 344)
        Me.BtnCerrar.Name = "BtnCerrar"
        Me.BtnCerrar.Size = New System.Drawing.Size(90, 30)
        Me.BtnCerrar.TabIndex = 4
        Me.BtnCerrar.Text = "Cerrar"
        Me.BtnCerrar.UseVisualStyleBackColor = True
        '
        'ChkInfVentasPorAtendedor
        '
        Me.ChkInfVentasPorAtendedor.AutoSize = True
        Me.ChkInfVentasPorAtendedor.Location = New System.Drawing.Point(16, 52)
        Me.ChkInfVentasPorAtendedor.Name = "ChkInfVentasPorAtendedor"
        Me.ChkInfVentasPorAtendedor.Size = New System.Drawing.Size(205, 17)
        Me.ChkInfVentasPorAtendedor.TabIndex = 1
        Me.ChkInfVentasPorAtendedor.Text = "Ventas por Producto por Atendedor"
        Me.ChkInfVentasPorAtendedor.UseVisualStyleBackColor = True
        '
        'ChkInfVentasDeptoPorAtendedor
        '
        Me.ChkInfVentasDeptoPorAtendedor.AutoSize = True
        Me.ChkInfVentasDeptoPorAtendedor.Location = New System.Drawing.Point(16, 26)
        Me.ChkInfVentasDeptoPorAtendedor.Name = "ChkInfVentasDeptoPorAtendedor"
        Me.ChkInfVentasDeptoPorAtendedor.Size = New System.Drawing.Size(230, 17)
        Me.ChkInfVentasDeptoPorAtendedor.TabIndex = 0
        Me.ChkInfVentasDeptoPorAtendedor.Text = "Ventas por Departamento por Atendedor"
        Me.ChkInfVentasDeptoPorAtendedor.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.ChkInfInfTotalPorDescuento)
        Me.GroupBox1.Controls.Add(Me.ChkInfVentasPorDepartamento)
        Me.GroupBox1.Controls.Add(Me.ChkInformeVentasPorFormaPago)
        Me.GroupBox1.Controls.Add(Me.ChkInformeVentasPorDoc)
        Me.GroupBox1.Location = New System.Drawing.Point(16, 14)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(348, 134)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Informes generales del turno"
        '
        'ChkInfInfTotalPorDescuento
        '
        Me.ChkInfInfTotalPorDescuento.AutoSize = True
        Me.ChkInfInfTotalPorDescuento.Location = New System.Drawing.Point(16, 104)
        Me.ChkInfInfTotalPorDescuento.Name = "ChkInfInfTotalPorDescuento"
        Me.ChkInfInfTotalPorDescuento.Size = New System.Drawing.Size(130, 17)
        Me.ChkInfInfTotalPorDescuento.TabIndex = 3
        Me.ChkInfInfTotalPorDescuento.Text = "Total de Descuentos"
        Me.ChkInfInfTotalPorDescuento.UseVisualStyleBackColor = True
        '
        'ChkInfVentasPorDepartamento
        '
        Me.ChkInfVentasPorDepartamento.AutoSize = True
        Me.ChkInfVentasPorDepartamento.Location = New System.Drawing.Point(16, 78)
        Me.ChkInfVentasPorDepartamento.Name = "ChkInfVentasPorDepartamento"
        Me.ChkInfVentasPorDepartamento.Size = New System.Drawing.Size(150, 17)
        Me.ChkInfVentasPorDepartamento.TabIndex = 2
        Me.ChkInfVentasPorDepartamento.Text = "Ventas por Departamento"
        Me.ChkInfVentasPorDepartamento.UseVisualStyleBackColor = True
        '
        'ChkInformeVentasPorFormaPago
        '
        Me.ChkInformeVentasPorFormaPago.AutoSize = True
        Me.ChkInformeVentasPorFormaPago.Location = New System.Drawing.Point(16, 52)
        Me.ChkInformeVentasPorFormaPago.Name = "ChkInformeVentasPorFormaPago"
        Me.ChkInformeVentasPorFormaPago.Size = New System.Drawing.Size(155, 17)
        Me.ChkInformeVentasPorFormaPago.TabIndex = 1
        Me.ChkInformeVentasPorFormaPago.Text = "Ventas por Forma de Pago"
        Me.ChkInformeVentasPorFormaPago.UseVisualStyleBackColor = True
        '
        'ChkInformeVentasPorDoc
        '
        Me.ChkInformeVentasPorDoc.AutoSize = True
        Me.ChkInformeVentasPorDoc.Location = New System.Drawing.Point(16, 26)
        Me.ChkInformeVentasPorDoc.Name = "ChkInformeVentasPorDoc"
        Me.ChkInformeVentasPorDoc.Size = New System.Drawing.Size(138, 17)
        Me.ChkInformeVentasPorDoc.TabIndex = 0
        Me.ChkInformeVentasPorDoc.Text = "Ventas por Documento"
        Me.ChkInformeVentasPorDoc.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.ChkInfVentasPorAtendedor)
        Me.GroupBox2.Controls.Add(Me.ChkInfVentasDeptoPorAtendedor)
        Me.GroupBox2.Location = New System.Drawing.Point(16, 160)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(348, 82)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Ventas por atendedor"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.ChkOmitirSinMovimiento)
        Me.GroupBox3.Location = New System.Drawing.Point(16, 254)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(348, 56)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Opciones de impresión"
        '
        'ChkOmitirSinMovimiento
        '
        Me.ChkOmitirSinMovimiento.AutoSize = True
        Me.ChkOmitirSinMovimiento.Location = New System.Drawing.Point(16, 24)
        Me.ChkOmitirSinMovimiento.Name = "ChkOmitirSinMovimiento"
        Me.ChkOmitirSinMovimiento.Size = New System.Drawing.Size(242, 17)
        Me.ChkOmitirSinMovimiento.TabIndex = 0
        Me.ChkOmitirSinMovimiento.Text = "Omitir grupos y filas sin movimiento ($0)"
        Me.ChkOmitirSinMovimiento.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.DimGray
        Me.Label1.Location = New System.Drawing.Point(18, 318)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(224, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Secciones a imprimir en el cierre de turno."
        '
        'ConfigCierreTurno
        '
        Me.AcceptButton = Me.BtnAceptar
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.BtnCerrar
        Me.ClientSize = New System.Drawing.Size(380, 388)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.BtnCerrar)
        Me.Controls.Add(Me.BtnAceptar)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "ConfigCierreTurno"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Configuración Cierre de Turno"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents BtnAceptar As Button
    Friend WithEvents BtnCerrar As Button
    Friend WithEvents ChkInfVentasPorAtendedor As CheckBox
    Friend WithEvents ChkInfVentasDeptoPorAtendedor As CheckBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents ChkOmitirSinMovimiento As CheckBox
    Friend WithEvents ChkInfInfTotalPorDescuento As CheckBox
    Friend WithEvents ChkInfVentasPorDepartamento As CheckBox
    Friend WithEvents ChkInformeVentasPorFormaPago As CheckBox
    Friend WithEvents ChkInformeVentasPorDoc As CheckBox
    Friend WithEvents Label1 As Label
End Class
