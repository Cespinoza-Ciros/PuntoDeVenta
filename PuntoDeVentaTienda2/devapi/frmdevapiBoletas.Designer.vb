<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmdevapiBoletas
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
        Me.txtRequest = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtResponse = New System.Windows.Forms.TextBox()
        Me.BtnEnvioAPI = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtRequest
        '
        Me.txtRequest.Location = New System.Drawing.Point(12, 75)
        Me.txtRequest.Multiline = True
        Me.txtRequest.Name = "txtRequest"
        Me.txtRequest.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRequest.Size = New System.Drawing.Size(431, 365)
        Me.txtRequest.TabIndex = 16
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(446, 59)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 13)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "Respuesta"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 59)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 13)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "Petición"
        '
        'TxtResponse
        '
        Me.TxtResponse.Location = New System.Drawing.Point(449, 75)
        Me.TxtResponse.Multiline = True
        Me.TxtResponse.Name = "TxtResponse"
        Me.TxtResponse.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TxtResponse.Size = New System.Drawing.Size(434, 105)
        Me.TxtResponse.TabIndex = 13
        '
        'BtnEnvioAPI
        '
        Me.BtnEnvioAPI.Location = New System.Drawing.Point(233, 9)
        Me.BtnEnvioAPI.Name = "BtnEnvioAPI"
        Me.BtnEnvioAPI.Size = New System.Drawing.Size(80, 41)
        Me.BtnEnvioAPI.TabIndex = 12
        Me.BtnEnvioAPI.Text = "DEV Envío API"
        Me.BtnEnvioAPI.UseVisualStyleBackColor = True
        '
        'frmdevapiBoletas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(895, 502)
        Me.Controls.Add(Me.txtRequest)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtResponse)
        Me.Controls.Add(Me.BtnEnvioAPI)
        Me.Name = "frmdevapiBoletas"
        Me.Text = "frmdevapiBoletas"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtRequest As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtResponse As TextBox
    Friend WithEvents BtnEnvioAPI As Button
End Class
