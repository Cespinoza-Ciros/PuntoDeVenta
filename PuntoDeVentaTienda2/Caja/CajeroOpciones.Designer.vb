<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class CajeroOpciones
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
        Me.BtnCerrarTurno = New System.Windows.Forms.Button()
        Me.BtnSalir = New System.Windows.Forms.Button()
        Me.BtnCancelarVenta = New System.Windows.Forms.Button()
        Me.BtnSeleccionarCliente = New System.Windows.Forms.Button()
        Me.BtnCancelar = New System.Windows.Forms.Button()
        Me.BtnDepositos = New System.Windows.Forms.Button()
        Me.BtnAbrirCaja = New System.Windows.Forms.Button()
        Me.SuspendLayout
        '
        'BtnCerrarTurno
        '
        Me.BtnCerrarTurno.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.BtnCerrarTurno.BackColor = System.Drawing.Color.DarkOrange
        Me.BtnCerrarTurno.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.BtnCerrarTurno.FlatAppearance.BorderSize = 0
        Me.BtnCerrarTurno.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnCerrarTurno.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnCerrarTurno.ForeColor = System.Drawing.Color.White
        Me.BtnCerrarTurno.Location = New System.Drawing.Point(25, 100)
        Me.BtnCerrarTurno.Name = "BtnCerrarTurno"
        Me.BtnCerrarTurno.Size = New System.Drawing.Size(228, 37)
        Me.BtnCerrarTurno.TabIndex = 15
        Me.BtnCerrarTurno.Text = "CIERRE CAJA"
        Me.BtnCerrarTurno.UseVisualStyleBackColor = false
        '
        'BtnSalir
        '
        Me.BtnSalir.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.BtnSalir.BackColor = System.Drawing.Color.DarkRed
        Me.BtnSalir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.BtnSalir.FlatAppearance.BorderSize = 0
        Me.BtnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnSalir.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnSalir.ForeColor = System.Drawing.Color.White
        Me.BtnSalir.Location = New System.Drawing.Point(25, 316)
        Me.BtnSalir.Name = "BtnSalir"
        Me.BtnSalir.Size = New System.Drawing.Size(228, 37)
        Me.BtnSalir.TabIndex = 14
        Me.BtnSalir.Text = "SALIR DEL SISTEMA"
        Me.BtnSalir.UseVisualStyleBackColor = false
        '
        'BtnCancelarVenta
        '
        Me.BtnCancelarVenta.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.BtnCancelarVenta.BackColor = System.Drawing.Color.DarkOrange
        Me.BtnCancelarVenta.Enabled = false
        Me.BtnCancelarVenta.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.BtnCancelarVenta.FlatAppearance.BorderSize = 0
        Me.BtnCancelarVenta.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnCancelarVenta.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnCancelarVenta.ForeColor = System.Drawing.Color.DimGray
        Me.BtnCancelarVenta.Location = New System.Drawing.Point(25, 186)
        Me.BtnCancelarVenta.Name = "BtnCancelarVenta"
        Me.BtnCancelarVenta.Size = New System.Drawing.Size(228, 37)
        Me.BtnCancelarVenta.TabIndex = 18
        Me.BtnCancelarVenta.Text = "CANCELAR VENTA"
        Me.BtnCancelarVenta.UseVisualStyleBackColor = false
        '
        'BtnSeleccionarCliente
        '
        Me.BtnSeleccionarCliente.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.BtnSeleccionarCliente.BackColor = System.Drawing.Color.DarkOrange
        Me.BtnSeleccionarCliente.Enabled = false
        Me.BtnSeleccionarCliente.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.BtnSeleccionarCliente.FlatAppearance.BorderSize = 0
        Me.BtnSeleccionarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnSeleccionarCliente.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnSeleccionarCliente.ForeColor = System.Drawing.Color.White
        Me.BtnSeleccionarCliente.Location = New System.Drawing.Point(25, 143)
        Me.BtnSeleccionarCliente.Name = "BtnSeleccionarCliente"
        Me.BtnSeleccionarCliente.Size = New System.Drawing.Size(228, 37)
        Me.BtnSeleccionarCliente.TabIndex = 19
        Me.BtnSeleccionarCliente.Text = "SELECCIONAR CLIENTE"
        Me.BtnSeleccionarCliente.UseVisualStyleBackColor = false
        '
        'BtnCancelar
        '
        Me.BtnCancelar.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.BtnCancelar.BackColor = System.Drawing.Color.DarkOrange
        Me.BtnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.BtnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.BtnCancelar.FlatAppearance.BorderSize = 0
        Me.BtnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnCancelar.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnCancelar.ForeColor = System.Drawing.Color.White
        Me.BtnCancelar.Location = New System.Drawing.Point(25, 238)
        Me.BtnCancelar.Name = "BtnCancelar"
        Me.BtnCancelar.Size = New System.Drawing.Size(228, 37)
        Me.BtnCancelar.TabIndex = 19
        Me.BtnCancelar.Text = "CERRAR"
        Me.BtnCancelar.UseVisualStyleBackColor = false
        '
        'BtnDepositos
        '
        Me.BtnDepositos.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.BtnDepositos.BackColor = System.Drawing.Color.DarkOrange
        Me.BtnDepositos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.BtnDepositos.FlatAppearance.BorderSize = 0
        Me.BtnDepositos.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnDepositos.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnDepositos.ForeColor = System.Drawing.Color.White
        Me.BtnDepositos.Location = New System.Drawing.Point(25, 57)
        Me.BtnDepositos.Name = "BtnDepositos"
        Me.BtnDepositos.Size = New System.Drawing.Size(228, 37)
        Me.BtnDepositos.TabIndex = 20
        Me.BtnDepositos.Text = "REALIZAR DEPOSITO"
        Me.BtnDepositos.UseVisualStyleBackColor = false
        '
        'BtnAbrirCaja
        '
        Me.BtnAbrirCaja.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left),System.Windows.Forms.AnchorStyles)
        Me.BtnAbrirCaja.BackColor = System.Drawing.Color.DarkOrange
        Me.BtnAbrirCaja.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(0,Byte),Integer), CType(CType(192,Byte),Integer), CType(CType(0,Byte),Integer))
        Me.BtnAbrirCaja.FlatAppearance.BorderSize = 0
        Me.BtnAbrirCaja.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.BtnAbrirCaja.Font = New System.Drawing.Font("Arial", 9!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0,Byte))
        Me.BtnAbrirCaja.ForeColor = System.Drawing.Color.White
        Me.BtnAbrirCaja.Location = New System.Drawing.Point(25, 14)
        Me.BtnAbrirCaja.Name = "BtnAbrirCaja"
        Me.BtnAbrirCaja.Size = New System.Drawing.Size(228, 37)
        Me.BtnAbrirCaja.TabIndex = 21
        Me.BtnAbrirCaja.Text = "ABRIR CAJA"
        Me.BtnAbrirCaja.UseVisualStyleBackColor = false
        '
        'CajeroOpciones
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.CancelButton = Me.BtnCancelar
        Me.ClientSize = New System.Drawing.Size(277, 376)
        Me.ControlBox = false
        Me.Controls.Add(Me.BtnAbrirCaja)
        Me.Controls.Add(Me.BtnDepositos)
        Me.Controls.Add(Me.BtnSalir)
        Me.Controls.Add(Me.BtnSeleccionarCliente)
        Me.Controls.Add(Me.BtnCancelar)
        Me.Controls.Add(Me.BtnCancelarVenta)
        Me.Controls.Add(Me.BtnCerrarTurno)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Name = "CajeroOpciones"
        Me.Text = "Opciones"
        Me.TopMost = true
        Me.ResumeLayout(false)

End Sub

    Friend WithEvents BtnCerrarTurno As Button
    Friend WithEvents BtnSalir As Button
    Friend WithEvents BtnCancelarVenta As Button
    Friend WithEvents BtnCancelar As Button
    Friend WithEvents BtnSeleccionarCliente As Button
    Friend WithEvents BtnDepositos As Button
    Friend WithEvents BtnAbrirCaja As Button
End Class
