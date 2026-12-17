<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmdevapi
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
        Me.components = New System.ComponentModel.Container()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.BtnEnvioAPI = New System.Windows.Forms.Button()
        Me.TxtResponse = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtRequest = New System.Windows.Forms.TextBox()
        Me.ImageList1 = New System.Windows.Forms.ImageList(Me.components)
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(786, 459)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(132, 46)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Cerrar"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'BtnEnvioAPI
        '
        Me.BtnEnvioAPI.Location = New System.Drawing.Point(233, 22)
        Me.BtnEnvioAPI.Name = "BtnEnvioAPI"
        Me.BtnEnvioAPI.Size = New System.Drawing.Size(115, 41)
        Me.BtnEnvioAPI.TabIndex = 7
        Me.BtnEnvioAPI.Text = "DEV Envío API"
        Me.BtnEnvioAPI.UseVisualStyleBackColor = True
        '
        'TxtResponse
        '
        Me.TxtResponse.Location = New System.Drawing.Point(449, 88)
        Me.TxtResponse.Multiline = True
        Me.TxtResponse.Name = "TxtResponse"
        Me.TxtResponse.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.TxtResponse.Size = New System.Drawing.Size(469, 105)
        Me.TxtResponse.TabIndex = 8
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(12, 72)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 13)
        Me.Label1.TabIndex = 9
        Me.Label1.Text = "Petición"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(446, 72)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(58, 13)
        Me.Label2.TabIndex = 10
        Me.Label2.Text = "Respuesta"
        '
        'txtRequest
        '
        Me.txtRequest.Location = New System.Drawing.Point(12, 88)
        Me.txtRequest.Multiline = True
        Me.txtRequest.Name = "txtRequest"
        Me.txtRequest.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtRequest.Size = New System.Drawing.Size(431, 365)
        Me.txtRequest.TabIndex = 11
        '
        'ImageList1
        '
        Me.ImageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit
        Me.ImageList1.ImageSize = New System.Drawing.Size(16, 16)
        Me.ImageList1.TransparentColor = System.Drawing.Color.Transparent
        '
        'frmdevapi
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(930, 517)
        Me.Controls.Add(Me.txtRequest)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TxtResponse)
        Me.Controls.Add(Me.BtnEnvioAPI)
        Me.Controls.Add(Me.Button1)
        Me.Name = "frmdevapi"
        Me.Text = "frmdevapi"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents BtnEnvioAPI As Button
    Friend WithEvents TxtResponse As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtRequest As TextBox
    Friend WithEvents ImageList1 As ImageList
End Class
