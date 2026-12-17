Public Class CajeroOpciones
    Private _btnTema As Button = Nothing

    Private Sub BtnSalir_Click(sender As Object, e As EventArgs) Handles BtnSalir.Click
        Dim a As New DialogOK()
        a.PREGUNTA = "¿Desea salir del sistema?"
        If a.ShowDialog(Me) = DialogResult.OK Then
            Me.Close()
            FormMain.Close()
            Application.Exit()
        End If
    End Sub

    Private Sub CajeroOpciones_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AplicarLayoutOpciones()
    End Sub

    Private Sub AplicarLayoutOpciones()
        Me.BackColor = ColorBgMain
        Me.ClientSize = New Size(476, 404)
        ApplyTheme(Me)

        ' Layout moderno en grilla de 2 columnas + selector de tema + footer
        Dim pad As Integer = 20
        Dim gap As Integer = 14
        Dim colW As Integer = (Me.ClientSize.Width - (pad * 2) - gap) \ 2
        Dim btnH As Integer = 64
        Dim topY As Integer = 58

        ' Fila 1: Apertura y Depósitos
        BtnAbrirCaja.SetBounds(pad, topY, colW, btnH)
        BtnDepositos.SetBounds(pad + colW + gap, topY, colW, btnH)

        ' Fila 2: Cierre de Caja y Seleccionar Cliente
        BtnCerrarTurno.SetBounds(pad, topY + btnH + gap, colW, btnH)
        BtnSeleccionarCliente.SetBounds(pad + colW + gap, topY + btnH + gap, colW, btnH)

        ' Fila 3: Cancelar Venta (ancho completo)
        BtnCancelarVenta.SetBounds(pad, topY + (btnH + gap) * 2, (colW * 2) + gap, 44)

        ' Fila 4: Selector de Modo Oscuro (Soft vs Deep) para pruebas visuales
        If _btnTema Is Nothing Then
            _btnTema = New Button() With {.Name = "BtnTemaVisual"}
            AddHandler _btnTema.Click, AddressOf BtnTema_Click
            Me.Controls.Add(_btnTema)
        End If
        _btnTema.SetBounds(pad, topY + (btnH + gap) * 2 + 56, (colW * 2) + gap, 36)
        _btnTema.Text = If(CurrentPalette = ThemePalette.SoftDark, "TEMA ACTUAL: OSCURO SUAVE (clic para cambiar a Claro)", "TEMA ACTUAL: CLARO (clic para cambiar a Oscuro)")
        StyleButtonCustom(_btnTema, ColorBadgeBg, ColorGridSelection, ColorPrimaryDown, ColorBadgeText, ColorBadgeBorder, 8)

        ' Footer: Salir del sistema (izq) y Cerrar modal (der)
        Dim footerY As Integer = Me.ClientSize.Height - 58
        BtnSalir.SetBounds(pad, footerY, colW, 42)
        BtnCancelar.SetBounds(pad + colW + gap, footerY, colW, 42)

        ' Estilos semánticos coherentes
        StyleButtonCustom(BtnDepositos, ColorPrimary, ColorPrimaryHover, ColorPrimaryDown, Color.White)
        StyleButtonCustom(BtnCerrarTurno, ColorWarning, ColorWarningHover, ColorWarningHover, Color.White)
        StyleButtonCustom(BtnSeleccionarCliente, ColorSurfaceAlt, ColorBorder, ColorSecondary, ColorTextSecondary, ColorBorder)
        StyleButtonCustom(BtnCancelarVenta, ColorSurfaceAlt, ColorBorder, ColorSecondary, ColorTextSecondary, ColorBorder)
        StyleButtonCustom(BtnSalir, ColorDanger, ColorDangerHover, ColorDangerDown, Color.White)
        StyleButtonCustom(BtnCancelar, ColorSecondary, ColorSecondaryHover, ColorHeaderSlate, Color.White)

        'habilitar apertura de caja
        If FormMain.ValidarCajaAbierta() = True Then
            BtnAbrirCaja.Enabled = False
            BtnAbrirCaja.Text = "CAJA ABIERTA"
            StyleButtonCustom(BtnAbrirCaja, ColorSuccess, ColorSuccess, ColorSuccess, Color.White)
            BtnCerrarTurno.Enabled = True
        Else
            BtnCerrarTurno.Enabled = False
            BtnAbrirCaja.Text = "ABRIR CAJA"
            StyleButtonCustom(BtnAbrirCaja, ColorPrimary, ColorPrimaryHover, ColorPrimaryDown, Color.White)
            BtnAbrirCaja.Enabled = True
        End If

        CenterToScreen()
    End Sub

    Private Sub BtnTema_Click(sender As Object, e As EventArgs)
        Dim nextPalette = If(CurrentPalette = ThemePalette.SoftDark, ThemePalette.Light, ThemePalette.SoftDark)
        SwitchPalette(nextPalette)
        AplicarLayoutOpciones()
    End Sub

    Private Sub CajeroOpciones_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        Dim g = e.Graphics
        g.TextRenderingHint = Drawing.Text.TextRenderingHint.ClearTypeGridFit
        Using hdrBrush As New SolidBrush(ColorHeaderDark)
            g.FillRectangle(hdrBrush, 0, 0, Me.ClientSize.Width, 44)
        End Using
        Using titleFont As New Font("Segoe UI", 11.0F, FontStyle.Bold)
            TextRenderer.DrawText(g, "Opciones de Caja", titleFont, New Rectangle(20, 0, Me.ClientSize.Width - 40, 44), Color.White, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
        End Using
    End Sub

    Private Sub BtnCancelar_Click_1(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Close()
    End Sub

    Private Sub BtnCancelarVenta_Click(sender As Object, e As EventArgs) Handles BtnCancelarVenta.Click
        Dim a As New DialogOK()
        a.PREGUNTA = "¿Desea cancelar la venta?"
        If a.ShowDialog(Me) = DialogResult.OK Then
            For Each r As DataGridViewRow In Caja.DgvPdctosAgregados.Rows
                If Not r.IsNewRow Then
                    Caja.AuditarItemEliminado("CANCELAR_VENTA", r)
                End If
            Next
            ReiniciarVenta()
            Close()
        End If
    End Sub

    Public Sub ReiniciarVenta()
        Caja.DgvPdctosAgregados.Rows.Clear()
        Caja.CalcularTotal()
        Caja.TxtBusqueda.Text = ""
        Caja.TxtCantidad.Text = 1
        Caja.TxtBusqueda.Select()
        Caja.PanelClientes.Visible = False
        Caja.LblRutClienteSeleccionado.Text = ""
        Caja.LblRSClienteSeleccionado.Text = ""
        
    End Sub

    Private Sub BtnAgregarCliente_Click(sender As Object, e As EventArgs) Handles BtnSeleccionarCliente.Click
        'AgregarCliente.ShowDialog()
    End Sub

    Private Sub BtnCerrarTurno_Click(sender As Object, e As EventArgs) Handles BtnCerrarTurno.Click
        If GL_ARQUEOCAJA = 1 Then
            CierreTurno.ShowDialog()
        Else
            CierreTurno.PrintDocument.Print()
        End If
    End Sub

    Private Sub BtnDepositos_Click(sender As Object, e As EventArgs) Handles BtnDepositos.Click
        Depositos.ShowDialog()
    End Sub

    Private Sub BtnAbrirCaja_Click(sender As Object, e As EventArgs) Handles BtnAbrirCaja.Click
        AperturaCaja.ShowDialog()
        Close()
    End Sub
End Class