Imports System.Data.Odbc
Imports System.IO
Imports System.Threading
Imports DTEBoxCliente

Public Class FormaPago
    Dim path As String = Environment.CurrentDirectory()
    Dim TpDoc As String
    Sub New(ByVal Tpdoc1 As String)
        InitializeComponent() 'es necesario que lleve esta linea
        TpDoc = Tpdoc1
    End Sub
    Private Sub FormaPago_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        StyleCardPanel(PanelFPago, 14)
        StyleCardPanel(PanelCliente, 14)
        StyleCardPanel(PanelEfectivo, 14)
        CenterToScreen()
        If TpDoc = 39 Or TpDoc = 41 Then
            LlenarFPago("EFECTIVO")
        Else
            LlenarFPago("")
        End If

        TxtMontoAPagar.Text = Caja.TOTALAPAGAR
        TxtMontoEfectivo.Text = 0
        TxtMontoEfectivo.Select()
        TxtMontoEfectivo.Focus()
        TxtVuelto.Text = 0
    End Sub

    Public Sub LlenarFPago(Fpago)
        Dim Checked As Boolean = False
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Cpago As String = ""
                Select Case TpDoc
                    Case 39,41
                        Cpago = "Cpago in (1,2)"
                    Case 33,34
                        Cpago = "Cpago in (1,2)"
                    Case Else
                        Cpago = "Cpago in (1,2,3)"
                End Select

                Dim sql = $"SELECT codigo,descripcion FROM FormaPago where activo=1 and Cpago is not NULL and " & Cpago & " ORDER BY codigo"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                PanelFPago.Controls.Clear()
                If reader.HasRows Then
                    Checked = False
                    Dim margen_izq = 0
                    Dim margen_arriba = 10
                    Dim posicion_columna = 0
                    Dim productos_por_fila = 3
                    Dim contador_resultados = 0
                    While reader.Read
                        contador_resultados = contador_resultados + 1
                        posicion_columna = posicion_columna + 1
                        If posicion_columna = 1 Then
                            margen_izq = 20
                        Else
                            margen_izq = margen_izq + 150
                        End If

                        If Fpago.Equals(reader("descripcion")) Then
                            Checked = True
                        Else
                            Checked = False
                        End If
                        DibujarBtn(reader("codigo"), reader("descripcion"), margen_izq, margen_arriba, Checked)
                        If Fpago.Equals(reader("descripcion")) Then
                            Dim botonDinamico As RadioButton = PanelFPago.Controls.OfType(Of RadioButton)().FirstOrDefault(Function(b) b.Name = reader("codigo"))
                            If botonDinamico IsNot Nothing Then
                                botonDinamico.PerformClick()
                            End If

                        End If
                        If posicion_columna = productos_por_fila Then
                            margen_arriba = margen_arriba + 110
                            margen_izq = 0
                            posicion_columna = 0
                        End If
                    End While
                Else
                    TxtNombre.Text = ""
                End If
            Catch ex As Exception
            End Try
        End Using
    End Sub
    Private Sub DibujarBtn(index, nombre, M_Izq, M_Arriba, Checked)

        Dim ESP As Integer = M_Arriba 'Espacio entre CheckBoxs
        Dim Margen_Izq As Integer = M_Izq
        Dim Tipo As String = 1 '
        Dim I As Integer = 0
        Dim Cantidad As Integer = 3
        Dim pantalla As System.Windows.Forms.Screen = System.Windows.Forms.Screen.PrimaryScreen

        Try
            'Check Productos
            If (pantalla.Bounds.Width.ToString() >= pantalla.Bounds.Height.ToString()) Then
                Cantidad = 0
            Else
                If (pantalla.Bounds.Width.ToString() <= 1200) Then
                    Cantidad = 1
                Else
                    Cantidad = 3
                End If
            End If
            Dim ruta As String = path & "\iconos\Efectivo.png"

            Dim checK As New RadioButton
            With checK
                .Width = 140
                .Height = 100
                .Font = New Font("Segoe UI", 9, FontStyle.Bold)
                .Text = nombre
                .Image = Caja.RedimensionarImagen(ruta, 75, 50)
                .ImageAlign = ContentAlignment.TopCenter
                .TextAlign = ContentAlignment.BottomCenter
                .Checked = Checked
                .Name = index 'Ésta es la clave de la solución: le damos un nombre distintivo a cada checkbox para luego poder identificar sus propiedades
                .Location = New Point(Margen_Izq, ESP)
                .Visible = True
#Disable Warning BC42025 ' Acceso del miembro compartido, el miembro de constante, el miembro de enumeración o el tipo anidado a través de una instancia
                .BackgroundImageLayout = BackgroundImageLayout.Stretch
#Enable Warning BC42025 ' Acceso del miembro compartido, el miembro de constante, el miembro de enumeración o el tipo anidado a través de una instancia
                .Appearance = Appearance.Button
            End With
            StyleTileRadioButton(checK, Checked)
            AddHandler checK.Click, AddressOf CheckFpago_Clicked
            PanelFPago.Controls.Add(checK)
            checK.BringToFront() 'Indispensable para que se vea el checkbox
            I = I + 1
            Dim Tooltip2 As New ToolTip
            Tooltip2.SetToolTip(checK, nombre)
        Catch ex As Exception
        End Try

    End Sub
    Private Sub CheckFpago_Clicked(sender As Object, e As EventArgs)

        Dim rb As RadioButton = DirectCast(sender, RadioButton)
        If rb.Checked Then
            For Each ctrl As Control In Me.PanelFPago.Controls
                If TypeOf ctrl Is RadioButton Then
                    Dim otherRb = DirectCast(ctrl, RadioButton)
                    otherRb.Checked = False
                    StyleTileRadioButton(otherRb, False)
                End If
            Next
            rb.Checked = True
            StyleTileRadioButton(rb, True)
            Dim Fpago As Integer = rb.Name
            LblFpago.Text = Fpago
            Dim Cpago As Integer = BuscaBasicos("Cpago", "FormaPago", " where Codigo=" & Fpago)
            LblCpago.Text = Cpago
            LblTextoPago.Visible = True
            LblFormaPago.Text = rb.Text
            LblFormaPago.Visible = True
            Select Case LblCpago.Text
                Case 1
                    PanelEfectivo.Visible = (Fpago = 1)
                    PanelCliente.Visible = False
                    If Fpago = 1 Then
                        TxtMontoEfectivo.Focus()
                    End If
                Case 2
                    If TpDoc <> 39 And TpDoc <> 41 Then
                        PanelEfectivo.Visible = False
                        PanelCliente.Visible = True
                    Else
                        PanelEfectivo.Visible = False
                        PanelCliente.Visible = False
                    End If
                Case 3
                    If TpDoc <> 39 And TpDoc <> 41 Then
                        PanelEfectivo.Visible = False
                        PanelCliente.Visible = True
                    Else
                        PanelEfectivo.Visible = False
                        PanelCliente.Visible = False
                    End If
                    
                Case Else
                    PanelEfectivo.Visible = False
                    PanelCliente.Visible = False
            End Select
        Else
            rb.Checked = False
            StyleTileRadioButton(rb, False)
        End If



    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Close()
    End Sub

    Private Sub BtnConfirmar_Click(sender As Object, e As EventArgs) Handles BtnConfirmar.Click
        ' Si ya se está procesando, no continuar
        Me.Hide()
        Try
            BtnConfirmar.Enabled = False
            Dim montoefectivo = IIf(TxtMontoEfectivo.Text = "", 0, TxtMontoEfectivo.Text)

            If LblFpago.Text.Equals("1") Then
                If TxtMontoEfectivo.Text < Caja.TOTALAPAGAR Then
                    Dim a As New Mensaje("Sistema Punto de Venta","El monto en efectivo no puede ser menor al monto total",2)
                    If a.ShowDialog(Me) = DialogResult.OK Then

                    End If
                    BtnConfirmar.Enabled = True
                    Exit Sub
                End If
                If TxtVuelto.Text < 0 Or TxtVuelto.Text = "" Then
                    Dim a As New Mensaje("Sistema Punto de Venta","El vuelto no puede ser menor a cero",2)
                    If a.ShowDialog(Me) = DialogResult.OK Then

                    End If
                    BtnConfirmar.Enabled = True
                    Exit Sub
                End If
            End If

            Caja.FORMAPAGOSELECCIONADO = LblFpago.Text
            Caja.PAGOEFECTIVO = montoefectivo
            Caja.VUELTO = TxtVuelto.Text
            TxtVuelto.Text = 0
            TxtMontoEfectivo.Text = 0

            If LblCpago.Equals(2) Then
                If TxtRut.Text <> "" Then
                    Caja.CLIENTE_SELECCIONADO = True
                    Caja.CLIENTE_SELECCIONADO_RUT = TxtRut.Text
                    Caja.CLIENTE_SELECCIONADO_DV = TxtDv.Text
                End If
            End If
            'Validar si existe pago con tarjeta
            If LblFpago.Text.Equals("102") OrElse LblFpago.Text.Equals("103") Then
                If GL_PagosTarjeta = 1 Then
                    Select Case GL_TipoPagoTarjeta
                        Case 1 ' Transabank

                        Case 2, 3 ' BCIPagos, MercadoPago

                            Dim f As New PagosTarjeta(Caja.TOTALAPAGAR, GL_TipoPagoTarjeta) With {
                                    .MaximizeBox = False,
                                    .MinimizeBox = False,
                                    .FormBorderStyle = Windows.Forms.FormBorderStyle.FixedDialog,
                                    .StartPosition = FormStartPosition.CenterParent
                                }
                            If (f.ShowDialog(Me) = DialogResult.OK) Then
                            Else
                                Exit Sub
                            End If

                    End Select
                    'MsgBox("Pago con Tarjeta Deshabilitado. Contacte al Administrador del Sistema", vbOKOnly, "Sistema de Caja")
                    BtnConfirmar.Enabled = True
                    'Exit Sub
                End If
            End If
            Caja.Pagar(LblCpago.Text,LblFpago.Text,TxtRut.Text,TxtDv.Text,TxtNombre.Text)
            

            'registrar cliente nuevo si no existe
            BtnConfirmar.Enabled = True
            Close()
        Catch ex As Exception
            RegistrarLog(ex.Message, "FormaPago", "BtnConfirmar_Click")
            BtnConfirmar.Enabled = True
         Finally
            BtnConfirmar.Enabled = True
        End Try
    End Sub

    Private Sub TxtMontoEfectivo_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtMontoEfectivo.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True   ' Evita que se procese Enter
            e.Handled = True
            ' Opcional: mover el foco al siguiente control
            Me.SelectNextControl(TxtMontoEfectivo, True, True, True, True)
        End If
    End Sub


    Private Sub CmbCondicionPago_SelectedValueChanged(sender As Object, e As EventArgs) 
        Select Case LblCpago.Text
            Case 1
                PanelEfectivo.Visible = LblFpago.Text.Equals("1")
                PanelCliente.Visible = False
            Case 2
                PanelEfectivo.Visible = False
                PanelCliente.Visible = True
            Case Else
                PanelEfectivo.Visible = False
                PanelCliente.Visible = False
        End Select
    End Sub

    Private Sub CmbFormaPago_SelectedValueChanged(sender As Object, e As EventArgs) 
        If LblFpago.Equals(1) Then
            TxtMontoEfectivo.Text = 0
            TxtVuelto.Text = 0
            PanelEfectivo.Visible = True
        Else
            PanelEfectivo.Visible = False
        End If
    End Sub

    Private Sub TxtMontoEfectivo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtMontoEfectivo.KeyPress
        SoloNumerico(e)
        If Char.IsDigit(e.KeyChar) = False Or TxtMontoEfectivo.Text < 0 Then
            TxtMontoEfectivo.Text = ""
        End If
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            Me.SelectNextControl(TxtMontoEfectivo, True, True, True, True)
        End If
    End Sub

    Private Sub TxtMontoEfectivo_KeyUp(sender As Object, e As KeyEventArgs) Handles TxtMontoEfectivo.KeyUp
        Try
            If TxtMontoEfectivo.Text <> "" Then
                TxtVuelto.Text = CType(TxtMontoEfectivo.Text, Integer) - CType(Caja.TOTALAPAGAR, Integer)
            Else
                TxtMontoEfectivo.Text = 0
                TxtVuelto.Text = 0
            End If
        Catch ex As Exception
        End Try
        If e.KeyCode = Keys.Enter Then
            e.Handled = True
            Me.SelectNextControl(TxtMontoEfectivo, True, True, True, True)
        End If
    End Sub

    Private Sub TxtRut_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtRut.KeyDown
        If e.KeyCode = Keys.F1 Then
            Dim form As New AgregarCliente()
            Dim dt As New DataTable
            form.FROM_FORMAPAGO = True
            form.ShowDialog()
            dt = form.dtCliente
            For x = 0 To dt.Rows.Count - 1
                TxtRut.Text = form.dtCliente.Rows(x).Item("RUT")
            Next
        End If
    End Sub


    Private Sub TxtRut_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtRut.KeyPress
        SoloNumerico(e)
        
    End Sub

    Private Sub LblEfectivo_KeyDown(sender As Object, e As KeyEventArgs) Handles LblEfectivo.KeyDown

    End Sub

    Private Sub TxtRut_LostFocus(sender As Object, e As EventArgs) Handles TxtRut.LostFocus
        TxtDv.Text = Helpers.GetDigitoRut(TxtRut.Text)
    End Sub
End Class