Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Drawing.Text
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Public Module ThemeManager
    <DllImport("uxtheme.dll", CharSet:=CharSet.Unicode)>
    Private Function SetWindowTheme(hWnd As IntPtr, pszSubAppName As String, pszSubIdList As String) As Integer
    End Function
    Public Enum ThemePalette
        SoftDark = 0
        Light = 1
    End Enum

    Private _currentPalette As ThemePalette = LoadSavedPalette()
    Public Property CurrentPalette As ThemePalette
        Get
            Return _currentPalette
        End Get
        Set(value As ThemePalette)
            _currentPalette = value
        End Set
    End Property
    Public Event PaletteChanged()

    Private Function GetThemeConfigPath() As String
        Return System.IO.Path.Combine(Application.StartupPath, "theme.cfg")
    End Function

    Private Function LoadSavedPalette() As ThemePalette
        Try
            Dim p = GetThemeConfigPath()
            If System.IO.File.Exists(p) Then
                Dim val = System.IO.File.ReadAllText(p).Trim()
                If val.Equals("Light", StringComparison.OrdinalIgnoreCase) Then
                    Return ThemePalette.Light
                End If
            End If
        Catch
        End Try
        Return ThemePalette.SoftDark
    End Function

    Private Sub SavePalette(palette As ThemePalette)
        Try
            System.IO.File.WriteAllText(GetThemeConfigPath(), palette.ToString())
        Catch
        End Try
    End Sub

    ' --- Colores dinámicos según paleta activa (Oscuro Suave vs Claro) ---
    Public ReadOnly Property ColorBgMain As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(30, 41, 59), Color.FromArgb(241, 245, 249))       ' #1E293B vs #F1F5F9
        End Get
    End Property

    Public ReadOnly Property ColorSurface As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(39, 53, 73), Color.White)                         ' #273549 vs #FFFFFF
        End Get
    End Property

    Public ReadOnly Property ColorSurfaceAlt As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(51, 65, 85), Color.FromArgb(248, 250, 252))      ' #334155 vs #F8FAFC
        End Get
    End Property

    Public ReadOnly Property ColorHeaderDark As Color
        Get
            Return Color.FromArgb(15, 23, 42) ' #0F172A
        End Get
    End Property

    Public ReadOnly Property ColorHeaderSlate As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(15, 23, 42), Color.FromArgb(30, 41, 59))        ' #0F172A vs #1E293B
        End Get
    End Property

    Public ReadOnly Property ColorTextPrimary As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(241, 245, 249), Color.FromArgb(15, 23, 42))       ' #F1F5F9 vs #0F172A
        End Get
    End Property

    Public ReadOnly Property ColorTextSecondary As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(203, 213, 225), Color.FromArgb(71, 85, 105))      ' #CBD5E1 vs #475569
        End Get
    End Property

    Public ReadOnly Property ColorBorder As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(71, 85, 105), Color.FromArgb(203, 213, 225))      ' #475569 vs #CBD5E1
        End Get
    End Property

    Public ReadOnly Property ColorCardBorder As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(60, 76, 98), Color.FromArgb(226, 232, 240))       ' #3C4C62 vs #E2E8F0
        End Get
    End Property

    Public ReadOnly Property ColorGridSelection As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(42, 67, 101), Color.FromArgb(219, 234, 254))      ' #2A4365 vs #DBEAFE
        End Get
    End Property

    Public ReadOnly Property ColorGridSelectionText As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, ColorTextPrimary, Color.FromArgb(30, 58, 138))
        End Get
    End Property

    Public ReadOnly Property ColorTotalBg As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(30, 58, 95), Color.FromArgb(239, 246, 255))       ' #1E3A5F vs #EFF6FF
        End Get
    End Property

    Public ReadOnly Property ColorTotalBorder As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(59, 130, 246), Color.FromArgb(191, 219, 254))
        End Get
    End Property

    Public ReadOnly Property ColorPriceText As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(52, 211, 153), Color.FromArgb(15, 118, 110))      ' #34D399 vs #0F766E
        End Get
    End Property

    Public ReadOnly Property ColorBadgeBg As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(30, 58, 95), Color.FromArgb(239, 246, 255))
        End Get
    End Property

    Public ReadOnly Property ColorBadgeBorder As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(59, 130, 246), Color.FromArgb(147, 197, 253))
        End Get
    End Property

    Public ReadOnly Property ColorBadgeText As Color
        Get
            Return If(CurrentPalette = ThemePalette.SoftDark, Color.FromArgb(147, 197, 253), Color.FromArgb(37, 99, 235))
        End Get
    End Property

    ' --- Colores de acción consistentes ---
    Public ReadOnly ColorPrimary As Color = Color.FromArgb(37, 99, 235)           ' #2563EB
    Public ReadOnly ColorPrimaryHover As Color = Color.FromArgb(59, 130, 246)     ' #3B82F6
    Public ReadOnly ColorPrimaryDown As Color = Color.FromArgb(29, 78, 216)       ' #1D4ED8

    Public ReadOnly ColorSuccess As Color = Color.FromArgb(16, 185, 129)          ' #10B981
    Public ReadOnly ColorSuccessHover As Color = Color.FromArgb(5, 150, 105)      ' #059669
    Public ReadOnly ColorSuccessDown As Color = Color.FromArgb(4, 120, 87)        ' #047857

    Public ReadOnly ColorDanger As Color = Color.FromArgb(239, 68, 68)            ' #EF4444
    Public ReadOnly ColorDangerHover As Color = Color.FromArgb(220, 38, 38)       ' #DC2626
    Public ReadOnly ColorDangerDown As Color = Color.FromArgb(185, 28, 28)        ' #B91C1C

    Public ReadOnly ColorWarning As Color = Color.FromArgb(245, 158, 11)          ' #F59E0B
    Public ReadOnly ColorWarningHover As Color = Color.FromArgb(217, 119, 6)      ' #D97706

    Public ReadOnly ColorSecondary As Color = Color.FromArgb(71, 85, 105)         ' #475569
    Public ReadOnly ColorSecondaryHover As Color = Color.FromArgb(100, 116, 139)  ' #64748B

    Public ReadOnly ColorTileBg As Color = Color.FromArgb(20, 184, 166)           ' #14B8A6 (Teal 500 - vibrante en oscuro)
    Public ReadOnly ColorTileHover As Color = Color.FromArgb(13, 148, 136)        ' #0D9488
    Public ReadOnly ColorTileActive As Color = Color.FromArgb(245, 158, 11)       ' #F59E0B
    Public ReadOnly ColorTileActiveHover As Color = Color.FromArgb(217, 119, 6)   ' #D97706

    Public ReadOnly ColorDocActive As Color = Color.FromArgb(37, 99, 235)         ' #2563EB
    Public ReadOnly ColorDocInactive As Color = Color.FromArgb(51, 65, 85)        ' #334155

    Private Class PaintState
        Public Property Hovered As Boolean = False
        Public Property Pressed As Boolean = False
        Public Property Hooked As Boolean = False
        Public Property Mode As String = ""
        Public Property Radius As Integer = 10
        Public Property NormalColor As Color = ColorPrimary
        Public Property HoverColor As Color = ColorPrimaryHover
        Public Property DownColor As Color = ColorPrimaryDown
        Public Property TextColor As Color = Color.White
        Public Property BorderColor As Color = Color.Empty
        Public Property AccentColor As Color = ColorTileBg
        Public Property UseDocColors As Boolean = False
    End Class

    Private ReadOnly _states As New ConditionalWeakTable(Of Control, PaintState)()
    Private ReadOnly _ownerDrawTabs As New HashSet(Of Integer)()

    Private Function GetState(ctrl As Control) As PaintState
        Return _states.GetOrCreateValue(ctrl)
    End Function

    Public Sub SwitchPalette(newPalette As ThemePalette)
        CurrentPalette = newPalette
        SavePalette(newPalette)
        For Each frm As Form In Application.OpenForms
            If frm IsNot Nothing AndAlso Not frm.IsDisposed Then
                ApplyTheme(frm, True)
            End If
        Next
        RaiseEvent PaletteChanged()
    End Sub

    Public Function ModernFont(existing As Font, Optional minSize As Single = 8.25F) As Font
        If existing Is Nothing Then
            Return New Font("Segoe UI", minSize, FontStyle.Regular)
        End If
        Dim targetSize As Single = Math.Max(existing.Size, 8.25F)
        Return New Font("Segoe UI", targetSize, existing.Style, GraphicsUnit.Point)
    End Function

    Private ReadOnly _posCajeroForms As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase) From {
        "Acceso", "AperturaCaja", "Caja", "FormaPago", "PagosTarjeta",
        "CajeroOpciones", "CierreTurno", "Depositos", "EditarItem",
        "AgregarCliente", "SeleccionarArtiPromo", "SeleccionarPromo",
        "Vendedores", "DialogOK", "Mensaje"
    }

    Public Sub ApplyTheme(frm As Form, Optional styleFormBackColor As Boolean = True)
        If frm Is Nothing Then Return
        Dim prevPalette As ThemePalette = CurrentPalette
        Dim forcedLight As Boolean = False
        Try
            If Not _posCajeroForms.Contains(frm.Name) AndAlso CurrentPalette <> ThemePalette.Light Then
                CurrentPalette = ThemePalette.Light
                forcedLight = True
            End If
            SetDoubleBuffered(frm)
            frm.SuspendLayout()
            If styleFormBackColor AndAlso IsLightOrNeutralColor(frm.BackColor) Then
                frm.BackColor = ColorBgMain
            End If
            ApplyThemeToControls(frm.Controls)
            frm.ResumeLayout(True)
            frm.Invalidate(True)
        Catch
            ' Nunca interrumpir la carga del formulario por estilos
        Finally
            If forcedLight Then
                CurrentPalette = prevPalette
            End If
        End Try
    End Sub

    Private Sub SetDoubleBuffered(ctrl As Control)
        If ctrl Is Nothing Then Return
        Try
            Dim prop = GetType(Control).GetProperty("DoubleBuffered", Reflection.BindingFlags.Instance Or Reflection.BindingFlags.NonPublic)
            If prop IsNot Nothing Then
                prop.SetValue(ctrl, True, Nothing)
            End If
        Catch
        End Try
    End Sub

    Public Sub ApplyThemeToControls(controls As Control.ControlCollection)
        If controls Is Nothing Then Return
        For Each ctrl As Control In controls
            ApplyThemeToControl(ctrl)
        Next
    End Sub

    Public Sub ApplyThemeToControl(ctrl As Control)
        If ctrl Is Nothing Then Return

        If TypeOf ctrl Is MenuStrip Then
            StyleMenuStrip(DirectCast(ctrl, MenuStrip))
        ElseIf TypeOf ctrl Is Button Then
            StyleButton(DirectCast(ctrl, Button))
        ElseIf TypeOf ctrl Is RadioButton Then
            Dim rb = DirectCast(ctrl, RadioButton)
            If rb.Appearance = Appearance.Button Then
                Dim st = GetState(rb)
                If st.Mode = "product_card" Then
                    StyleProductCard(rb, st.AccentColor, rb.Image IsNot Nothing)
                Else
                    StyleTileRadioButton(rb, rb.Checked, st.UseDocColors)
                End If
            Else
                rb.Font = ModernFont(rb.Font, 8.25F)
                rb.ForeColor = ColorTextPrimary
                If IsLightOrNeutralColor(rb.BackColor) Then rb.BackColor = Color.Transparent
                HookDisabledCheckRadioPaint(rb)
            End If
        ElseIf TypeOf ctrl Is CheckBox Then
            Dim chk = DirectCast(ctrl, CheckBox)
            If chk.Appearance = Appearance.Button Then
                StyleToggleCheckBox(chk, chk.Checked)
            Else
                chk.Font = ModernFont(chk.Font, 8.25F)
                chk.ForeColor = ColorTextPrimary
                If IsLightOrNeutralColor(chk.BackColor) Then chk.BackColor = Color.Transparent
                HookDisabledCheckRadioPaint(chk)
            End If
        ElseIf TypeOf ctrl Is DataGridView Then
            StyleDataGridView(DirectCast(ctrl, DataGridView))
        ElseIf TypeOf ctrl Is TextBox Then
            StyleTextBox(DirectCast(ctrl, TextBox))
        ElseIf TypeOf ctrl Is MaskedTextBox Then
            Dim mtb = DirectCast(ctrl, MaskedTextBox)
            mtb.Font = ModernFont(mtb.Font, 9.5F)
            mtb.BackColor = ColorSurfaceAlt
            mtb.ForeColor = ColorTextPrimary
        ElseIf TypeOf ctrl Is ComboBox Then
            StyleComboBox(DirectCast(ctrl, ComboBox))
        ElseIf TypeOf ctrl Is DateTimePicker Then
            ctrl.Font = ModernFont(ctrl.Font, 9.5F)
        ElseIf TypeOf ctrl Is Label Then
            StyleLabel(DirectCast(ctrl, Label))
        ElseIf TypeOf ctrl Is GroupBox Then
            StyleGroupBox(DirectCast(ctrl, GroupBox))
        ElseIf TypeOf ctrl Is TabControl Then
            StyleTabControl(DirectCast(ctrl, TabControl))
        ElseIf TypeOf ctrl Is TableLayoutPanel Then
            Dim tlp = DirectCast(ctrl, TableLayoutPanel)
            If IsLightOrNeutralColor(tlp.BackColor) Then
                tlp.BackColor = Color.Transparent
            End If
        ElseIf TypeOf ctrl Is SplitContainer Then
            Dim sc = DirectCast(ctrl, SplitContainer)
            If IsLightOrNeutralColor(sc.BackColor) Then sc.BackColor = ColorBgMain
            If IsLightOrNeutralColor(sc.Panel1.BackColor) Then sc.Panel1.BackColor = ColorBgMain
            If IsLightOrNeutralColor(sc.Panel2.BackColor) Then sc.Panel2.BackColor = ColorBgMain
        ElseIf TypeOf ctrl Is Panel Then
            StylePanel(DirectCast(ctrl, Panel))
        End If

        If ctrl.HasChildren Then
            ApplyThemeToControls(ctrl.Controls)
        End If
    End Sub

    Public Sub StyleButton(btn As Button)
        If btn Is Nothing Then Return
        btn.Region = Nothing
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Cursor = Cursors.Hand
        btn.UseVisualStyleBackColor = False
        btn.Font = ModernFont(btn.Font, 9.0F)

        Dim key As String = (If(btn.Name, "") & " " & If(btn.Text, "")).ToLowerInvariant()
        Dim st = GetState(btn)
        st.Mode = "button"
        st.Radius = If(btn.Height >= 40, 10, 8)
        st.BorderColor = Color.Empty

        If ContainsAny(key, {"pagar", "confirmar", "aceptar", "guardar", "grabar", "ingresar", "entrar", "abrir", "emitir", "cobrar"}) Then
            SetStateColors(st, ColorSuccess, ColorSuccessHover, ColorSuccessDown, Color.White)
        ElseIf ContainsAny(key, {"eliminar", "borrar", "anular", "quitar", "salir"}) Then
            SetStateColors(st, ColorDanger, ColorDangerHover, ColorDangerDown, Color.White)
        ElseIf ContainsAny(key, {"cancelar", "cerrar", "volver", "limpiar"}) Then
            SetStateColors(st, ColorSecondary, ColorSecondaryHover, ColorHeaderSlate, Color.White)
        ElseIf ContainsAny(key, {"editar", "modificar", "cambiar", "dev"}) Then
            SetStateColors(st, ColorWarning, ColorWarningHover, ColorWarningHover, Color.White)
        ElseIf ContainsAny(key, {"agregar", "añadir", "nuevo", "crear", "buscar", "consultar", "imprimir", "seleccionar", "menu", "vendedor", "config"}) Then
            SetStateColors(st, ColorPrimary, ColorPrimaryHover, ColorPrimaryDown, Color.White)
        ElseIf btn.BackColor = Color.Firebrick OrElse btn.BackColor = Color.Red Then
            SetStateColors(st, ColorDanger, ColorDangerHover, ColorDangerDown, Color.White)
        ElseIf btn.BackColor = Color.Teal OrElse btn.BackColor = Color.Green OrElse btn.BackColor = Color.ForestGreen Then
            SetStateColors(st, ColorSuccess, ColorSuccessHover, ColorSuccessDown, Color.White)
        ElseIf btn.BackColor = Color.Blue OrElse btn.BackColor = Color.DodgerBlue OrElse btn.BackColor = Color.RoyalBlue Then
            SetStateColors(st, ColorPrimary, ColorPrimaryHover, ColorPrimaryDown, Color.White)
        ElseIf btn.BackColor = Color.Orange OrElse btn.BackColor = Color.DarkOrange Then
            SetStateColors(st, ColorWarning, ColorWarningHover, ColorWarningHover, Color.White)
        Else
            SetStateColors(st, ColorSurfaceAlt, ColorBorder, ColorSecondary, ColorTextPrimary)
            st.BorderColor = ColorBorder
        End If

        btn.BackColor = st.NormalColor
        btn.ForeColor = st.TextColor
        HookSmoothPaint(btn)
        btn.Invalidate()
    End Sub

    Public Sub StyleButtonCustom(btn As Button, normal As Color, hover As Color, down As Color, fore As Color, Optional borderCol As Color = Nothing, Optional radius As Integer = 10)
        If btn Is Nothing Then Return
        btn.Region = Nothing
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.Cursor = Cursors.Hand
        btn.UseVisualStyleBackColor = False
        btn.Font = ModernFont(btn.Font, 9.5F)

        Dim st = GetState(btn)
        st.Mode = "button"
        st.Radius = radius
        st.BorderColor = borderCol
        SetStateColors(st, normal, hover, down, fore)
        btn.BackColor = normal
        btn.ForeColor = fore
        HookSmoothPaint(btn)
        btn.Invalidate()
    End Sub

    Public Sub StyleTileRadioButton(rb As RadioButton, Optional isActive As Boolean = False, Optional useDocColors As Boolean = False)
        If rb Is Nothing Then Return
        rb.Region = Nothing
        rb.Appearance = Appearance.Button
        rb.FlatStyle = FlatStyle.Flat
        rb.FlatAppearance.BorderSize = 0
        rb.Cursor = Cursors.Hand
        rb.UseVisualStyleBackColor = False
        rb.Font = ModernFont(rb.Font, 9.0F)

        Dim st = GetState(rb)
        st.Mode = "tile"
        st.UseDocColors = useDocColors
        st.Radius = If(rb.Height >= 70, 12, 8)
        st.BorderColor = Color.Empty

        If useDocColors Then
            If isActive Then
                SetStateColors(st, ColorDocActive, ColorPrimaryHover, ColorPrimaryDown, Color.White)
            Else
                SetStateColors(st, ColorSurfaceAlt, ColorBorder, ColorSecondary, ColorTextSecondary)
                st.BorderColor = ColorBorder
            End If
        Else
            If isActive Then
                SetStateColors(st, ColorTileActive, ColorTileActiveHover, ColorTileActiveHover, Color.White)
            Else
                SetStateColors(st, ColorSurfaceAlt, ColorBorder, ColorSecondary, ColorTextPrimary)
                st.BorderColor = ColorBorder
            End If
        End If

        rb.BackColor = st.NormalColor
        rb.ForeColor = st.TextColor
        HookSmoothPaint(rb)
        rb.Invalidate()
    End Sub

    Public Sub StyleProductCard(rb As RadioButton, Optional accentColor As Color = Nothing, Optional hasCustomImage As Boolean = False)
        If rb Is Nothing Then Return
        rb.Region = Nothing
        rb.Appearance = Appearance.Button
        rb.FlatStyle = FlatStyle.Flat
        rb.FlatAppearance.BorderSize = 0
        rb.Cursor = Cursors.Hand
        rb.UseVisualStyleBackColor = False
        rb.Font = ModernFont(rb.Font, 9.0F)

        Dim st = GetState(rb)
        st.Mode = "product_card"
        st.Radius = 12
        st.AccentColor = If(accentColor = Color.Empty, ColorTileBg, accentColor)
        If CurrentPalette = ThemePalette.SoftDark Then
            st.NormalColor = ColorSurfaceAlt
            st.HoverColor = Color.FromArgb(65, 79, 103)
        Else
            st.NormalColor = ColorSurface
            st.HoverColor = ColorSurfaceAlt
        End If
        st.DownColor = ColorGridSelection
        st.BorderColor = ColorBorder
        st.TextColor = ColorTextPrimary

        If Not hasCustomImage Then
            rb.Image = Nothing
        End If

        rb.BackColor = st.NormalColor
        rb.ForeColor = st.TextColor
        HookSmoothPaint(rb)
        rb.Invalidate()
    End Sub

    Public Sub StyleToggleCheckBox(chk As CheckBox, Optional isActive As Boolean = False)
        If chk Is Nothing Then Return
        chk.Region = Nothing
        chk.Appearance = Appearance.Button
        chk.FlatStyle = FlatStyle.Flat
        chk.FlatAppearance.BorderSize = 0
        chk.Cursor = Cursors.Hand
        chk.UseVisualStyleBackColor = False
        chk.Font = ModernFont(chk.Font, 9.5F)

        Dim st = GetState(chk)
        st.Mode = "tile"
        st.Radius = 8
        st.BorderColor = Color.Empty
        If isActive Then
            SetStateColors(st, ColorTileActive, ColorTileActiveHover, ColorTileActiveHover, Color.White)
        Else
            SetStateColors(st, ColorSurfaceAlt, ColorBorder, ColorSecondary, ColorTextPrimary)
            st.BorderColor = ColorBorder
        End If
        chk.BackColor = st.NormalColor
        chk.ForeColor = st.TextColor
        HookSmoothPaint(chk)
        chk.Invalidate()
    End Sub

    Public Sub StyleCardPanel(pnl As Panel, Optional radius As Integer = 12, Optional fillColor As Color = Nothing, Optional borderColor As Color = Nothing)
        If pnl Is Nothing Then Return
        pnl.Region = Nothing
        pnl.BorderStyle = BorderStyle.None
        Dim parentBg As Color = If(pnl.Parent IsNot Nothing AndAlso Not IsLightOrNeutralColor(pnl.Parent.BackColor), pnl.Parent.BackColor, ColorBgMain)
        pnl.BackColor = parentBg

        Dim st = GetState(pnl)
        st.Mode = "card"
        st.Radius = radius
        st.NormalColor = If(fillColor = Color.Empty, ColorSurface, fillColor)
        st.BorderColor = If(borderColor = Color.Empty, ColorCardBorder, borderColor)
        HookSmoothPaint(pnl)
        pnl.Invalidate()
    End Sub

    Private Sub SetStateColors(st As PaintState, normal As Color, hover As Color, down As Color, fore As Color)
        st.NormalColor = normal
        st.HoverColor = hover
        st.DownColor = down
        st.TextColor = fore
    End Sub

    Private Sub HookSmoothPaint(ctrl As Control)
        SetDoubleBuffered(ctrl)
        Dim st = GetState(ctrl)
        If st.Hooked Then Return
        st.Hooked = True

        AddHandler ctrl.MouseEnter, Sub(s As Object, e As EventArgs)
                                        GetState(DirectCast(s, Control)).Hovered = True
                                        DirectCast(s, Control).Invalidate()
                                    End Sub
        AddHandler ctrl.MouseLeave, Sub(s As Object, e As EventArgs)
                                        Dim sCtrl = DirectCast(s, Control)
                                        Dim cst = GetState(sCtrl)
                                        cst.Hovered = False
                                        cst.Pressed = False
                                        sCtrl.Invalidate()
                                    End Sub
        AddHandler ctrl.MouseDown, Sub(s As Object, e As MouseEventArgs)
                                       GetState(DirectCast(s, Control)).Pressed = True
                                       DirectCast(s, Control).Invalidate()
                                   End Sub
        AddHandler ctrl.MouseUp, Sub(s As Object, e As MouseEventArgs)
                                     GetState(DirectCast(s, Control)).Pressed = False
                                     DirectCast(s, Control).Invalidate()
                                 End Sub

        AddHandler ctrl.Paint, AddressOf OnSmoothControlPaint
    End Sub

    Private Function ResolveEffectiveBackColor(ctrl As Control) As Color
        Dim cur As Control = ctrl
        While cur IsNot Nothing
            Dim st = GetState(cur)
            If st.Mode = "card" Then
                Return st.NormalColor
            End If
            If cur.BackColor <> Color.Transparent AndAlso cur.BackColor <> Color.Empty AndAlso cur.BackColor.A = 255 Then
                Return cur.BackColor
            End If
            cur = cur.Parent
        End While
        Return ColorBgMain
    End Function

    Private Sub HookDisabledCheckRadioPaint(ctrl As Control)
        Dim st = GetState(ctrl)
        If st.Hooked Then Return
        st.Hooked = True
        AddHandler ctrl.Paint, Sub(s As Object, e As PaintEventArgs)
                                   Dim c = DirectCast(s, Control)
                                   If c.Enabled OrElse CurrentPalette <> ThemePalette.SoftDark Then Return
                                   Dim g = e.Graphics
                                   g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
                                   Dim bgCol = ResolveEffectiveBackColor(c.Parent)
                                   Using b As New SolidBrush(bgCol)
                                       g.FillRectangle(b, New Rectangle(16, 0, Math.Max(1, c.Width - 16), c.Height))
                                   End Using
                                   Dim txtRect As New Rectangle(17, 0, Math.Max(1, c.Width - 17), c.Height)
                                   TextRenderer.DrawText(g, c.Text, c.Font, txtRect, ColorTextSecondary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
                               End Sub
    End Sub

    Private Sub OnSmoothControlPaint(sender As Object, e As PaintEventArgs)
        Dim ctrl = DirectCast(sender, Control)
        If ctrl.Width <= 2 OrElse ctrl.Height <= 2 Then Return
        Dim st = GetState(ctrl)

        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.PixelOffsetMode = PixelOffsetMode.HighQuality
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

        Dim parentBg As Color = ResolveEffectiveBackColor(ctrl.Parent)
        If st.Mode = "card" Then
            g.Clear(parentBg)
            Dim cardRect As New RectangleF(0.5F, 0.5F, ctrl.Width - 1.5F, ctrl.Height - 1.5F)
            Using path As GraphicsPath = CreateRoundedPath(cardRect, st.Radius)
                Using fillBrush As New SolidBrush(st.NormalColor)
                    g.FillPath(fillBrush, path)
                End Using
                If st.BorderColor <> Color.Empty Then
                    Using pen As New Pen(st.BorderColor, 1.0F)
                        g.DrawPath(pen, path)
                    End Using
                End If
            End Using
            Return
        End If

        g.Clear(parentBg)
        Dim rect As New RectangleF(0.5F, 0.5F, ctrl.Width - 1.5F, ctrl.Height - 1.5F)

        If st.Mode = "product_card" Then
            Dim rb = DirectCast(ctrl, RadioButton)
            Dim bgCol As Color = If(st.Pressed, st.DownColor, If(st.Hovered, st.HoverColor, st.NormalColor))
            Dim brdCol As Color = If(st.Hovered OrElse st.Pressed, ColorPrimaryHover, st.BorderColor)

            Using path As GraphicsPath = CreateRoundedPath(rect, st.Radius)
                Using fillBrush As New SolidBrush(bgCol)
                    g.FillPath(fillBrush, path)
                End Using

                Dim prevClip = g.Clip
                g.SetClip(path)
                Using accentBrush As New SolidBrush(st.AccentColor)
                    g.FillRectangle(accentBrush, 0, 0, ctrl.Width, 5)
                End Using
                g.Clip = prevClip

                Using pen As New Pen(brdCol, If(st.Hovered, 1.4F, 1.0F))
                    g.DrawPath(pen, path)
                End Using
            End Using

            DrawProductCardContent(g, rb, st)
            Return
        End If

        ' Botones y Tiles estándar suavizados
        Dim fillCol As Color = If(st.Pressed, st.DownColor, If(st.Hovered, st.HoverColor, st.NormalColor))
        Dim txtCol As Color = st.TextColor
        If Not ctrl.Enabled AndAlso st.NormalColor <> ColorSuccess Then
            fillCol = ColorSurface
            txtCol = Color.FromArgb(100, 116, 139)
        End If

        Using path As GraphicsPath = CreateRoundedPath(rect, st.Radius)
            Using fillBrush As New SolidBrush(fillCol)
                g.FillPath(fillBrush, path)
            End Using
            If st.BorderColor <> Color.Empty Then
                Using pen As New Pen(st.BorderColor, 1.0F)
                    g.DrawPath(pen, path)
                End Using
            End If
        End Using

        Dim img As Image = Nothing
        Dim isBgImg As Boolean = False
        If TypeOf ctrl Is Button Then
            Dim b = DirectCast(ctrl, Button)
            If b.Image IsNot Nothing Then
                img = b.Image
            ElseIf b.BackgroundImage IsNot Nothing AndAlso String.IsNullOrEmpty(ctrl.Text) Then
                img = b.BackgroundImage
                isBgImg = True
            End If
        ElseIf TypeOf ctrl Is RadioButton Then
            img = DirectCast(ctrl, RadioButton).Image
        End If

        If img IsNot Nothing Then
            If isBgImg AndAlso String.IsNullOrEmpty(ctrl.Text) Then
                Dim imgW = Math.Min(img.Width, ctrl.Width - 10)
                Dim imgH = Math.Min(img.Height, ctrl.Height - 10)
                Dim imgX = (ctrl.Width - imgW) \ 2
                Dim imgY = (ctrl.Height - imgH) \ 2
                g.DrawImage(img, New Rectangle(imgX, imgY, imgW, imgH))
            ElseIf ctrl.Height < 55 Then
                Dim imgSize = Math.Min(16, Math.Max(12, ctrl.Height - 8))
                Dim imgY = (ctrl.Height - imgSize) \ 2
                g.DrawImage(img, New Rectangle(8, imgY, imgSize, imgSize))
                Dim txtRect As New Rectangle(8 + imgSize + 4, 2, Math.Max(1, ctrl.Width - (8 + imgSize + 10)), ctrl.Height - 4)
                TextRenderer.DrawText(g, ctrl.Text, ctrl.Font, txtRect, txtCol, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
            Else
                Dim imgW = Math.Min(img.Width, ctrl.Width - 16)
                Dim imgH = Math.Min(img.Height, Math.Max(24, ctrl.Height - 36))
                Dim imgX = (ctrl.Width - imgW) \ 2
                g.DrawImage(img, New Rectangle(imgX, 8, imgW, imgH))
                Dim txtRect As New Rectangle(6, 8 + imgH + 2, ctrl.Width - 12, ctrl.Height - (8 + imgH + 6))
                TextRenderer.DrawText(g, ctrl.Text, ctrl.Font, txtRect, txtCol, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak)
            End If
        Else
            Dim txtRect As New Rectangle(6, 2, ctrl.Width - 12, ctrl.Height - 4)
            TextRenderer.DrawText(g, ctrl.Text, ctrl.Font, txtRect, txtCol, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak)
        End If
    End Sub

    Private Sub DrawProductCardContent(g As Graphics, rb As RadioButton, st As PaintState)
        Dim rawText As String = If(rb.Text, "")
        Dim parts As String() = rawText.Split(New String() {vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)
        Dim titleText As String = If(parts.Length > 0, parts(0).Trim(), rawText)
        Dim priceText As String = If(parts.Length > 1, parts(parts.Length - 1).Trim(), "")

        Dim topY As Integer = 12
        If rb.Image IsNot Nothing Then
            Dim badgeSize As Integer = 48
            Dim badgeX As Integer = (rb.Width - badgeSize) \ 2
            Dim badgeRect As New RectangleF(badgeX, 10, badgeSize, badgeSize)
            Using badgePath As GraphicsPath = CreateRoundedPath(badgeRect, 10)
                Using badgeBrush As New SolidBrush(Color.FromArgb(241, 245, 249))
                    g.FillPath(badgeBrush, badgePath)
                End Using
            End Using

            Dim imgSize As Integer = 38
            Dim imgX As Integer = (rb.Width - imgSize) \ 2
            g.DrawImage(rb.Image, New Rectangle(imgX, 15, imgSize, imgSize))
            topY = 62
        End If

        If priceText <> "" Then
            Dim titleH As Integer = Math.Max(22, rb.Height - topY - 28)
            Dim titleRect As New Rectangle(8, topY, rb.Width - 16, titleH)
            Dim titleFont As New Font("Segoe UI", 8.8F, FontStyle.Bold)
            TextRenderer.DrawText(g, titleText, titleFont, titleRect, ColorTextPrimary, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak Or TextFormatFlags.EndEllipsis)

            Dim priceRect As New Rectangle(8, rb.Height - 28, rb.Width - 16, 22)
            Dim priceFont As New Font("Segoe UI", 10.5F, FontStyle.Bold)
            TextRenderer.DrawText(g, priceText, priceFont, priceRect, ColorPriceText, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        Else
            Dim titleRect As New Rectangle(8, topY, rb.Width - 16, rb.Height - topY - 8)
            Dim titleFont As New Font("Segoe UI", 9.0F, FontStyle.Bold)
            TextRenderer.DrawText(g, titleText, titleFont, titleRect, ColorTextPrimary, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.WordBreak Or TextFormatFlags.EndEllipsis)
        End If
    End Sub

    Private Function CreateRoundedPath(rect As RectangleF, radius As Single) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim d As Single = Math.Min(radius * 2.0F, Math.Min(rect.Width, rect.Height))
        If d <= 1.0F Then
            path.AddRectangle(rect)
            Return path
        End If
        path.AddArc(rect.X, rect.Y, d, d, 180, 90)
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90)
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90)
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function

    Public Sub StyleDataGridView(dgv As DataGridView)
        If dgv Is Nothing Then Return
        dgv.BorderStyle = BorderStyle.None
        dgv.BackgroundColor = ColorSurface
        dgv.GridColor = ColorCardBorder
        dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        dgv.EnableHeadersVisualStyles = False
        dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None

        dgv.ColumnHeadersDefaultCellStyle.BackColor = ColorHeaderSlate
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorHeaderSlate
        dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White
        dgv.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        dgv.ColumnHeadersDefaultCellStyle.Padding = New Padding(6, 4, 6, 4)

        If dgv.ColumnHeadersHeight < 34 Then
            dgv.ColumnHeadersHeight = 36
        End If

        dgv.DefaultCellStyle.BackColor = ColorSurface
        dgv.DefaultCellStyle.ForeColor = ColorTextPrimary
        dgv.DefaultCellStyle.SelectionBackColor = ColorGridSelection
        dgv.DefaultCellStyle.SelectionForeColor = ColorGridSelectionText
        dgv.DefaultCellStyle.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        dgv.DefaultCellStyle.Padding = New Padding(4, 2, 4, 2)

        dgv.AlternatingRowsDefaultCellStyle.BackColor = ColorSurfaceAlt
        dgv.AlternatingRowsDefaultCellStyle.ForeColor = ColorTextPrimary
        dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColorGridSelection
        dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = ColorGridSelectionText

        dgv.RowHeadersDefaultCellStyle.BackColor = ColorSurfaceAlt
        dgv.RowHeadersDefaultCellStyle.ForeColor = ColorTextSecondary
        dgv.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        ApplyDarkScrollbar(dgv)
    End Sub

    Public Sub ApplyDarkScrollbar(ctrl As Control)
        If ctrl Is Nothing Then Return
        Try
            Dim themeName As String = If(CurrentPalette = ThemePalette.SoftDark, "DarkMode_Explorer", "Explorer")
            If ctrl.IsHandleCreated Then
                SetWindowTheme(ctrl.Handle, themeName, Nothing)
            Else
                AddHandler ctrl.HandleCreated, Sub(s As Object, e As EventArgs)
                                                   Try
                                                       Dim tn As String = If(CurrentPalette = ThemePalette.SoftDark, "DarkMode_Explorer", "Explorer")
                                                       SetWindowTheme(DirectCast(s, Control).Handle, tn, Nothing)
                                                   Catch
                                                   End Try
                                               End Sub
            End If
        Catch
        End Try
    End Sub

    Public Sub StyleTextBox(txt As TextBox)
        If txt Is Nothing Then Return
        txt.Font = ModernFont(txt.Font, 9.5F)
        If txt.BorderStyle = BorderStyle.Fixed3D Then
            txt.BorderStyle = BorderStyle.FixedSingle
        End If
        txt.BackColor = ColorSurfaceAlt
        txt.ForeColor = ColorTextPrimary
    End Sub

    Public Sub StyleComboBox(cmb As ComboBox)
        If cmb Is Nothing Then Return
        cmb.Font = ModernFont(cmb.Font, 8.25F)
        cmb.FlatStyle = FlatStyle.Flat
        cmb.BackColor = ColorSurfaceAlt
        cmb.ForeColor = ColorTextPrimary
        Try
            Dim themeName As String = If(CurrentPalette = ThemePalette.SoftDark, "DarkMode_CFD", "Explorer")
            If cmb.IsHandleCreated Then
                SetWindowTheme(cmb.Handle, themeName, Nothing)
            Else
                AddHandler cmb.HandleCreated, Sub(s As Object, e As EventArgs)
                                                  Try
                                                      Dim tn As String = If(CurrentPalette = ThemePalette.SoftDark, "DarkMode_CFD", "Explorer")
                                                      SetWindowTheme(DirectCast(s, Control).Handle, tn, Nothing)
                                                  Catch
                                                  End Try
                                              End Sub
            End If
        Catch
        End Try
    End Sub

    Public Sub StyleLabel(lbl As Label)
        If lbl Is Nothing Then Return
        lbl.Font = ModernFont(lbl.Font, 8.25F)
        If lbl.ForeColor <> Color.Red AndAlso lbl.ForeColor <> Color.Green AndAlso lbl.ForeColor <> ColorSuccess AndAlso lbl.ForeColor <> ColorDanger AndAlso lbl.ForeColor <> ColorWarning Then
            If lbl.ForeColor = Color.Blue OrElse lbl.ForeColor = Color.DarkBlue OrElse lbl.ForeColor = Color.Navy Then
                lbl.ForeColor = ColorPrimaryHover
            ElseIf lbl.ForeColor = Color.Gray OrElse lbl.ForeColor = Color.DimGray OrElse lbl.ForeColor = Color.DarkSlateGray Then
                lbl.ForeColor = ColorTextSecondary
            Else
                lbl.ForeColor = ColorTextPrimary
            End If
        End If
        If IsLightOrNeutralColor(lbl.BackColor) Then
            lbl.BackColor = Color.Transparent
        End If
        Dim lname As String = If(lbl.Name, "").ToLowerInvariant()
        Dim isValueDisplay As Boolean = lname.StartsWith("lbltotal") OrElse lname.StartsWith("lblprecio") OrElse
                                        lname.StartsWith("lblneto") OrElse lname.StartsWith("lblcosto") OrElse
                                        lname.StartsWith("lblmargen") OrElse lname.StartsWith("lbliva") OrElse
                                        lname.StartsWith("lblrut") OrElse lname.StartsWith("lblrs") OrElse
                                        lname = "lblturno" OrElse lname = "lblhora"
        If Not isValueDisplay AndAlso (lbl.TextAlign = ContentAlignment.MiddleRight OrElse lbl.TextAlign = ContentAlignment.TopRight OrElse lbl.TextAlign = ContentAlignment.BottomRight) Then
            lbl.TextAlign = ContentAlignment.MiddleLeft
            lbl.Padding = New Padding(0, 0, 6, 0)
        End If
    End Sub

    Public Sub StyleGroupBox(gb As GroupBox)
        If gb Is Nothing Then Return
        SetDoubleBuffered(gb)
        gb.Font = ModernFont(gb.Font, 8.25F)
        gb.ForeColor = ColorTextPrimary
        If IsLightOrNeutralColor(gb.BackColor) Then
            gb.BackColor = Color.Transparent
        End If

        Dim st = GetState(gb)
        If st.Hooked Then
            gb.Invalidate()
            Return
        End If
        st.Hooked = True
        st.Mode = "groupbox"

        AddHandler gb.Paint, Sub(s As Object, e As PaintEventArgs)
                                 Dim box = DirectCast(s, GroupBox)
                                 Dim g = e.Graphics
                                 g.SmoothingMode = SmoothingMode.AntiAlias
                                 g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
                                 Dim bgCol As Color = ResolveEffectiveBackColor(box.Parent)
                                 g.Clear(bgCol)

                                 Dim txtSize = TextRenderer.MeasureText(box.Text, box.Font)
                                 Dim topOffset As Integer = If(String.IsNullOrWhiteSpace(box.Text), 2, txtSize.Height \ 2)
                                 Dim rect As New RectangleF(0.5F, topOffset + 0.5F, box.Width - 1.5F, box.Height - topOffset - 1.5F)
                                 Using path As GraphicsPath = CreateRoundedPath(rect, 10)
                                     Using pen As New Pen(ColorCardBorder, 1.0F)
                                         g.DrawPath(pen, path)
                                     End Using
                                 End Using
                                 If Not String.IsNullOrWhiteSpace(box.Text) Then
                                     Dim txtRect As New Rectangle(10, 0, txtSize.Width + 6, txtSize.Height)
                                     Using b As New SolidBrush(bgCol)
                                         g.FillRectangle(b, txtRect)
                                     End Using
                                     TextRenderer.DrawText(g, box.Text, box.Font, txtRect, ColorTextPrimary, TextFormatFlags.Left Or TextFormatFlags.VerticalCenter)
                                 End If
                             End Sub
    End Sub

    Public Sub StyleTabControl(tc As TabControl)
        If tc Is Nothing Then Return
        tc.Font = ModernFont(tc.Font, 9.5F)
        For Each tp As TabPage In tc.TabPages
            tp.BackColor = ColorSurface
            tp.ForeColor = ColorTextPrimary
            ApplyDarkScrollbar(tp)
        Next

        Dim key As Integer = tc.GetHashCode()
        If _ownerDrawTabs.Contains(key) Then
            tc.Invalidate()
            Return
        End If
        _ownerDrawTabs.Add(key)

        tc.DrawMode = TabDrawMode.OwnerDrawFixed
        tc.SizeMode = TabSizeMode.Normal
        tc.Padding = New Point(14, 7)
        tc.ItemSize = New Size(0, 36)

        Dim attachPainter As Action = Sub()
                                          Dim p As New TabControlDarkPainter(tc)
                                      End Sub
        If tc.IsHandleCreated Then
            attachPainter()
        Else
            AddHandler tc.HandleCreated, Sub(s As Object, e As EventArgs) attachPainter()
        End If

        AddHandler tc.DrawItem, Sub(s As Object, e As DrawItemEventArgs)
                                    Dim tabCtrl = DirectCast(s, TabControl)
                                    If e.Index < 0 OrElse e.Index >= tabCtrl.TabPages.Count Then Return
                                    Dim g = e.Graphics
                                    g.SmoothingMode = SmoothingMode.AntiAlias
                                    g.PixelOffsetMode = PixelOffsetMode.HighQuality
                                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit

                                    Dim isSelected As Boolean = (tabCtrl.SelectedIndex = e.Index)
                                    Dim bgParent As Color = ColorSurface
                                    If tabCtrl.Parent IsNot Nothing Then
                                        Dim pst = GetState(tabCtrl.Parent)
                                        bgParent = If(pst.Mode = "card", pst.NormalColor, tabCtrl.Parent.BackColor)
                                    End If
                                    Dim fillCol As Color = If(isSelected, ColorPrimary, bgParent)
                                    Using fillBrush As New SolidBrush(fillCol)
                                        g.FillRectangle(fillBrush, e.Bounds)
                                    End Using

                                    If Not isSelected Then
                                        Using linePen As New Pen(ColorCardBorder, 1.0F)
                                            g.DrawLine(linePen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1)
                                        End Using
                                    End If

                                    Dim textCol As Color = If(isSelected, Color.White, ColorTextSecondary)
                                    Dim fnt As New Font("Segoe UI", 9.0F, If(isSelected, FontStyle.Bold, FontStyle.Regular))
                                    TextRenderer.DrawText(g, tabCtrl.TabPages(e.Index).Text, fnt, e.Bounds, textCol, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                                End Sub
    End Sub

    Private Class TabControlDarkPainter
        Inherits NativeWindow

        Private ReadOnly _tc As TabControl
        Private Const WM_ERASEBKGND As Integer = &H14
        Private Const WM_PAINT As Integer = &HF

        Public Sub New(tc As TabControl)
            _tc = tc
            Me.AssignHandle(tc.Handle)
            AddHandler tc.HandleDestroyed, Sub(s As Object, e As EventArgs) Me.ReleaseHandle()
        End Sub

        Protected Overrides Sub WndProc(ByRef m As Message)
            If m.Msg = WM_ERASEBKGND Then
                m.Result = New IntPtr(1)
                Return
            End If

            MyBase.WndProc(m)

            If m.Msg = WM_PAINT Then
                PaintDarkChrome()
            End If
        End Sub

        Private Sub PaintDarkChrome()
            If _tc Is Nothing OrElse _tc.IsDisposed OrElse _tc.Width <= 4 OrElse _tc.Height <= 4 Then Return
            Try
                Using g As Graphics = Graphics.FromHwnd(_tc.Handle)
                    Dim headerBg As Color = ColorSurface
                    If _tc.Parent IsNot Nothing Then
                        Dim pst = GetState(_tc.Parent)
                        headerBg = If(pst.Mode = "card", pst.NormalColor, _tc.Parent.BackColor)
                    End If

                    ' 1. Limpiar toda la franja superior de pestañas y repintar cada pestaña sin bordes blancos nativos
                    Dim stripH As Integer = If(_tc.TabCount > 0, _tc.GetTabRect(0).Bottom + 2, 38)
                    Using b As New SolidBrush(headerBg)
                        g.FillRectangle(b, 0, 0, _tc.Width, stripH)
                    End Using

                    g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit
                    For i As Integer = 0 To _tc.TabCount - 1
                        Dim tabRect As Rectangle = _tc.GetTabRect(i)
                        Dim isSel As Boolean = (_tc.SelectedIndex = i)
                        Dim drawRect As New Rectangle(tabRect.X + 1, tabRect.Y + 2, Math.Max(1, tabRect.Width - 3), Math.Max(1, tabRect.Height - 2))
                        Dim fillCol As Color = If(isSel, ColorPrimary, ColorSurfaceAlt)
                        Using tb As New SolidBrush(fillCol)
                            g.FillRectangle(tb, drawRect)
                        End Using
                        If Not isSel Then
                            Using tp As New Pen(ColorCardBorder, 1.0F)
                                g.DrawRectangle(tp, drawRect.X, drawRect.Y, drawRect.Width - 1, drawRect.Height - 1)
                            End Using
                        End If
                        Dim tCol As Color = If(isSel, Color.White, ColorTextSecondary)
                        Dim tFont As New Font("Segoe UI", 9.0F, If(isSel, FontStyle.Bold, FontStyle.Regular))
                        TextRenderer.DrawText(g, _tc.TabPages(i).Text, tFont, drawRect, tCol, TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
                    Next

                    Using p As New Pen(ColorCardBorder, 1.0F)
                        g.DrawLine(p, 0, stripH - 1, _tc.Width, stripH - 1)
                    End Using

                    ' 2. Cubrir el borde blanco 3D nativo de 4px alrededor del TabPage
                    Dim dr As Rectangle = _tc.DisplayRectangle
                    Using b As New SolidBrush(ColorSurface)
                        ' Izquierda, derecha, abajo y arriba del DisplayRectangle
                        g.FillRectangle(b, 0, dr.Top - 3, dr.Left, _tc.Height - (dr.Top - 3))
                        g.FillRectangle(b, dr.Right, dr.Top - 3, _tc.Width - dr.Right, _tc.Height - (dr.Top - 3))
                        g.FillRectangle(b, 0, dr.Bottom, _tc.Width, _tc.Height - dr.Bottom)
                        g.FillRectangle(b, 0, dr.Top - 3, _tc.Width, 3)
                    End Using
                    Using p As New Pen(ColorCardBorder, 1.0F)
                        g.DrawRectangle(p, 0, dr.Top - 2, _tc.Width - 1, _tc.Height - (dr.Top - 2) - 1)
                    End Using
                End Using
            Catch
            End Try
        End Sub
    End Class

    Public Sub StylePanel(pnl As Panel)
        If pnl Is Nothing Then Return
        Dim st = GetState(pnl)
        If st.Mode = "card" Then
            StyleCardPanel(pnl, st.Radius)
        ElseIf pnl.BorderStyle = BorderStyle.FixedSingle Then
            StyleCardPanel(pnl, 12)
        ElseIf IsLightOrNeutralColor(pnl.BackColor) Then
            pnl.BackColor = ColorBgMain
        End If
        If pnl.AutoScroll Then
            ApplyDarkScrollbar(pnl)
        End If
    End Sub

    Public Sub StyleMenuStrip(ms As MenuStrip)
        If ms Is Nothing Then Return
        ms.Font = New Font("Segoe UI", 9.5F, FontStyle.Regular)
        ms.BackColor = ColorHeaderDark
        ms.ForeColor = Color.White
        ms.Padding = New Padding(8, 4, 8, 4)
        ms.Renderer = New ModernMenuRenderer()
        ApplyMenuStripItemsTheme(ms.Items)
    End Sub

    Private Sub ApplyMenuStripItemsTheme(items As ToolStripItemCollection)
        If items Is Nothing Then Return
        For Each item As ToolStripItem In items
            item.ForeColor = ColorTextPrimary
            If TypeOf item Is ToolStripMenuItem Then
                Dim mi = DirectCast(item, ToolStripMenuItem)
                If mi.Owner IsNot Nothing AndAlso TypeOf mi.Owner Is MenuStrip Then
                    mi.ForeColor = Color.White
                End If
                If mi.HasDropDownItems Then
                    ApplyMenuStripItemsTheme(mi.DropDownItems)
                End If
            End If
        Next
    End Sub

    Private Class ModernMenuRenderer
        Inherits ToolStripProfessionalRenderer

        Public Sub New()
            MyBase.New(New ModernMenuColorTable())
        End Sub

        Protected Overrides Sub OnRenderItemText(e As ToolStripItemTextRenderEventArgs)
            If TypeOf e.ToolStrip Is MenuStrip Then
                e.TextColor = Color.White
            Else
                e.TextColor = If(e.Item.Enabled, ColorTextPrimary, ColorTextSecondary)
            End If
            MyBase.OnRenderItemText(e)
        End Sub
    End Class

    Private Function IsLightOrNeutralColor(c As Color) As Boolean
        Return c = SystemColors.Control OrElse
               c = SystemColors.ControlLight OrElse
               c = SystemColors.ControlLightLight OrElse
               c = SystemColors.ActiveBorder OrElse
               c = SystemColors.InactiveBorder OrElse
               c = SystemColors.ButtonFace OrElse
               c = SystemColors.ButtonHighlight OrElse
               c = SystemColors.ButtonShadow OrElse
               c = SystemColors.ActiveCaption OrElse
               c = SystemColors.InactiveCaption OrElse
               c = SystemColors.GradientActiveCaption OrElse
               c = SystemColors.GradientInactiveCaption OrElse
               c = SystemColors.Window OrElse
               c = SystemColors.Info OrElse
               c = SystemColors.Menu OrElse
               c = SystemColors.MenuBar OrElse
               c = SystemColors.ScrollBar OrElse
               c = Color.White OrElse
               c = Color.WhiteSmoke OrElse
               c = Color.Gainsboro OrElse
               c = Color.Silver OrElse
               c = Color.LightGray OrElse
               c = Color.DarkGray OrElse
               c = Color.DimGray OrElse
               c = Color.Empty
    End Function

    Private Function ContainsAny(text As String, keywords As String()) As Boolean
        For Each kw As String In keywords
            If text.Contains(kw) Then Return True
        Next
        Return False
    End Function

    Private Class ModernMenuColorTable
        Inherits ProfessionalColorTable

        Public Overrides ReadOnly Property MenuStripGradientBegin As Color
            Get
                Return ColorHeaderDark
            End Get
        End Property

        Public Overrides ReadOnly Property MenuStripGradientEnd As Color
            Get
                Return ColorHeaderDark
            End Get
        End Property

        Public Overrides ReadOnly Property MenuItemSelected As Color
            Get
                Return ColorPrimary
            End Get
        End Property

        Public Overrides ReadOnly Property MenuItemSelectedGradientBegin As Color
            Get
                Return ColorPrimary
            End Get
        End Property

        Public Overrides ReadOnly Property MenuItemSelectedGradientEnd As Color
            Get
                Return ColorPrimary
            End Get
        End Property

        Public Overrides ReadOnly Property MenuItemPressedGradientBegin As Color
            Get
                Return ColorHeaderSlate
            End Get
        End Property

        Public Overrides ReadOnly Property MenuItemPressedGradientEnd As Color
            Get
                Return ColorHeaderSlate
            End Get
        End Property

        Public Overrides ReadOnly Property MenuItemBorder As Color
            Get
                Return ColorPrimary
            End Get
        End Property

        Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
            Get
                Return ColorSurface
            End Get
        End Property

        Public Overrides ReadOnly Property ImageMarginGradientBegin As Color
            Get
                Return ColorSurfaceAlt
            End Get
        End Property

        Public Overrides ReadOnly Property ImageMarginGradientMiddle As Color
            Get
                Return ColorSurfaceAlt
            End Get
        End Property

        Public Overrides ReadOnly Property ImageMarginGradientEnd As Color
            Get
                Return ColorSurfaceAlt
            End Get
        End Property

        Public Overrides ReadOnly Property SeparatorDark As Color
            Get
                Return ColorBorder
            End Get
        End Property
    End Class
End Module
