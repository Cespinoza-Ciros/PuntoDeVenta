
Public Class Functions
    Public Sub LimpiarCampos(Item As String, Optional LostFocus As Boolean = False)
        Select Case Item
            Case "Impuestos"
                If LostFocus = False Then
                    Impuestos.TxtCodigo.Text = ""
                End If
                Impuestos.TxtDescripcion.Text = ""
                Impuestos.TxtTasa.Text = ""
            Case "Departamentos"
                If LostFocus = False Then
                    Departamentos.txtCodigo.Text = ""
                End If
                Departamentos.txtDescripcion.Text = ""
                Departamentos.txtParametro.Text = ""
                Departamentos.checkMenuRapido.Checked = False
                Departamentos.btnEliminar.Enabled = False
                Departamentos.PictureBox1.Image = Nothing
            Case "FormasDePagos"
                If LostFocus = False Then
                    FormasDePago.TxtCodigo.Text = ""
                End If
                FormasDePago.TxtDescripcion.Text = ""
                FormasDePago.ComboCPago.SelectedIndex = -1
            Case "Atendedores"
                If LostFocus = False Then
                    Atendedores.TxtCodigo.Text = ""
                End If
                Atendedores.TxtNombre.Text = ""
                Atendedores.TxtGanancia.Text = ""
                Atendedores.ComboTipo.SelectedIndex = -1
            Case "Cajas"
                If LostFocus = False Then
                    Cajas.TxtCodigo.Text = ""
                End If
                Cajas.TxtDescripcion.Text = ""
                Cajas.TxtNBoleta.Text = ""
                Cajas.TxtNFactura.Text = ""
                Cajas.TxtNGuia.Text = ""
                Cajas.CheckBoleta.Checked = False
                Cajas.CheckNVP.Checked = False
        End Select
    End Sub
    Public Sub SoloNumerico(e)
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub
End Class
