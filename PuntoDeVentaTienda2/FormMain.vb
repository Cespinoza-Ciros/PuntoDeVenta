Imports System.Data.Odbc
Imports System.IO
Imports System.Net
Imports System.Reflection.Emit
Imports System.Security.Policy

Public Class FormMain

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.WindowState = FormWindowState.Maximized
        BtnConfigInicial.BackgroundImage = Nothing
        BtnConfigInicial.Text = "Config. Inicial"
        BtnConfigInicial.Size = New Size(116, 30)
        BtnConfigInicial.Left = Me.ClientSize.Width - 132

        ApplyTheme(Me)
        Panel1.BackColor = ColorHeaderDark
        lblFecha.ForeColor = ColorTextSecondary
        lblHora.ForeColor = ColorTextSecondary
        If Not UsuarioEstaLogueado() Then
            Environment.Exit(0)
            Return ' corta aquí y no ejecuta el resto
        End If

        ActualizarBD()
        Me.CenterToScreen()
        LoadConfig()
        LoadConfigCaja()
        System.Threading.Tasks.Task.Run(Async Function()
                                            Await InterpagosPortalSync.SincronizarCredencialesAsync()
                                        End Function)
        Timer1.Enabled = True
        ConfigForms()
        AgregarMenuAuditoriaItems()
        AgregarMenuConexionBD()
        
        ValidarConfigInicial()
        RestringirMenu()
    End Sub

    Private Sub AgregarMenuConexionBD()
        Try
            Const itemName As String = "ConexionBaseDatosToolStripMenuItem"
            If ArchivoToolStripMenuItem IsNot Nothing AndAlso Not ArchivoToolStripMenuItem.DropDownItems.ContainsKey(itemName) Then
                Dim item As New ToolStripMenuItem("Conexión Base de Datos...") With {
                    .Name = itemName
                }
                AddHandler item.Click, Sub()
                                           If MostrarDialogoConexionBD(Me) Then
                                               LoadConfig()
                                               LoadConfigCaja()
                                               MsgBox("Conexión actualizada a: " & ResumenConexionActual(), vbInformation, "Conexión BD")
                                           End If
                                       End Sub
                ArchivoToolStripMenuItem.DropDownItems.Add(item)
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "FormMain", "AgregarMenuConexionBD")
        End Try
    End Sub

    Private Sub AgregarMenuAuditoriaItems()
        Try
            Const itemName As String = "AuditoriaItemsEliminadosToolStripMenuItem"
            If InformesToolStripMenuItem IsNot Nothing AndAlso Not InformesToolStripMenuItem.DropDownItems.ContainsKey(itemName) Then
                Dim item As New ToolStripMenuItem("Auditoría Ítems Eliminados") With {
                    .Name = itemName
                }
                AddHandler item.Click, AddressOf AbrirVisorAuditoriaItems
                InformesToolStripMenuItem.DropDownItems.Add(item)
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "FormMain", "AgregarMenuAuditoriaItems")
        End Try
    End Sub

    Private Sub AbrirVisorAuditoriaItems(sender As Object, e As EventArgs)
        AsegurarTablaAuditoriaEliminacion()

        Using frm As New Form() With {
            .Text = "Auditoría de Ítems Eliminados / Cancelados",
            .Size = New Size(1050, 560),
            .StartPosition = FormStartPosition.CenterParent,
            .MinimizeBox = False
        }
            Dim topPanel As New Panel() With {
                .Dock = DockStyle.Top,
                .Height = 48,
                .Padding = New Padding(10, 10, 10, 6)
            }
            Dim lblFiltro As New System.Windows.Forms.Label() With {
                .Text = "Buscar (vendedor / producto / acción):",
                .AutoSize = True,
                .Location = New Point(12, 15)
            }
            Dim txtFiltro As New TextBox() With {
                .Location = New Point(235, 12),
                .Width = 240
            }
            Dim chkFecha As New CheckBox() With {
                .Text = "Filtrar fecha:",
                .AutoSize = True,
                .Location = New Point(490, 14)
            }
            Dim dtpFecha As New DateTimePicker() With {
                .Format = DateTimePickerFormat.Short,
                .Location = New Point(590, 12),
                .Width = 110,
                .Enabled = False
            }
            Dim btnActualizar As New Button() With {
                .Text = "Actualizar",
                .Location = New Point(715, 10),
                .Size = New Size(100, 27)
            }

            Dim dgv As New DataGridView() With {
                .Dock = DockStyle.Fill,
                .ReadOnly = True,
                .AllowUserToAddRows = False,
                .AllowUserToDeleteRows = False,
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                .RowHeadersVisible = False
            }

            Dim cargarDatos As Action = Sub()
                                            Try
                                                Dim dt As New DataTable()
                                                Using conn As New OdbcConnection(myStringConnection)
                                                    conn.Open()
                                                    Dim sb As New System.Text.StringBuilder()
                                                    sb.Append("SELECT TOP 200 FechaHora, FechaTurno, Turno, Caja, UsuarioCajero, NombreVendedor, Accion, CodArticulo, Descripcion, Cantidad, PrecioUnitario, TotalLinea ")
                                                    sb.Append("FROM AuditoriaEliminacionItems WHERE 1=1 ")

                                                    Using cmd As New OdbcCommand()
                                                        cmd.Connection = conn
                                                        Dim filtro As String = txtFiltro.Text.Trim()
                                                        If Not String.IsNullOrEmpty(filtro) Then
                                                            sb.Append("AND (NombreVendedor LIKE ? OR Descripcion LIKE ? OR Accion LIKE ? OR UsuarioCajero LIKE ?) ")
                                                            Dim pat As String = "%" & filtro & "%"
                                                            cmd.Parameters.AddWithValue("@p1", pat)
                                                            cmd.Parameters.AddWithValue("@p2", pat)
                                                            cmd.Parameters.AddWithValue("@p3", pat)
                                                            cmd.Parameters.AddWithValue("@p4", pat)
                                                        End If
                                                        If chkFecha.Checked Then
                                                            sb.Append("AND CONVERT(date, FechaHora) = ? ")
                                                            cmd.Parameters.AddWithValue("@f1", dtpFecha.Value.ToString("yyyy-MM-dd"))
                                                        End If
                                                        sb.Append("ORDER BY Id DESC")
                                                        cmd.CommandText = sb.ToString()
                                                        Using ad As New OdbcDataAdapter(cmd)
                                                            ad.Fill(dt)
                                                        End Using
                                                    End Using
                                                End Using
                                                dgv.DataSource = dt
                                            Catch ex As Exception
                                                MsgBox("Error al cargar auditoría: " & ex.Message, vbCritical, "Auditoría")
                                            End Try
                                        End Sub

            AddHandler chkFecha.CheckedChanged, Sub() dtpFecha.Enabled = chkFecha.Checked
            AddHandler btnActualizar.Click, Sub() cargarDatos()
            AddHandler txtFiltro.KeyDown, Sub(s, ke)
                                              If ke.KeyCode = Keys.Enter Then
                                                  ke.SuppressKeyPress = True
                                                  cargarDatos()
                                              End If
                                          End Sub

            topPanel.Controls.AddRange({lblFiltro, txtFiltro, chkFecha, dtpFecha, btnActualizar})
            frm.Controls.Add(dgv)
            frm.Controls.Add(topPanel)
            ApplyTheme(frm)
            cargarDatos()
            frm.ShowDialog(Me)
        End Using
    End Sub

    Public Function ValidarCajaAbiertav3()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = "SELECT * FROM AperturasCaja WHERE CONVERT(date,Fecha) = CONVERT(date, GETDATE())"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    Return True
                Else
                    Return False
                End If
            Catch ex As Exception
                Return "error"
            End Try
        End Using
    End Function

    Public Function ValidarCajaAbierta() As Boolean
        Try
            Dim dtAperturas As New DataTable
            Dim cajaAbierta As New Boolean

            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"SELECT turno FROM AperturasCaja WHERE Fecha = '{Gl_FechaTurno}' and turno = '{GL_TURNO}' and codcaja = '{Gl_Caja}'"
                mycon.Open()
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                adapter.Fill(dtAperturas)
            End Using

            If dtAperturas.Rows.Count > 0 Then 'hay apertura de una o más cajas
                'For x = 0 To dtAperturas.Rows.Count - 1
                '    Using mycon As New OdbcConnection(myStringConnection)
                '        Dim sql = $"SELECT Turno FROM HistCierreTurno WHERE Fecha = '{Gl_FechaTurno}' AND Turno = '{dtAperturas.Rows(x).Item("turno")}' and CodCaja='{Gl_Caja}' ORDER BY Fecha DESC"
                '        mycon.Open()
                '        Dim cmd As New OdbcCommand(sql, mycon)
                '        Dim reader = cmd.ExecuteReader
                '        If reader.HasRows Then 'el turno inició y cerró
                '            cajaAbierta = False
                '        Else 'el turno inicio, pero no cerró
                '            cajaAbierta = True
                '        End If
                '    End Using
                'Next
                cajaAbierta = True
            Else
                cajaAbierta = False 'no se registran aperturas de cajas con fecha actual
            End If

            Return cajaAbierta
        Catch ex As Exception
            RegistrarLog(ex.Message, "FormMain", "ValidarCajaAbierta")
            Return False
        End Try
    End Function

    Public Sub RestringirMenu()
        Try
            Select Case GL_ADMIN
                Case 1 'admin
                    MenuStrip1.Items.Item("ArchivoToolStripMenuItem").Enabled = True
                    MenuStrip1.Items.Item("MovimientosToolStripMenuItem").Enabled = True
                    MenuStrip1.Items.Item("CajaToolStripMenuItem").Enabled = False
                Case 0 'cajero
                    If NOT IsNothing(MenuStrip1.Items.Item("ArchivoToolStripMenuItem")) Then
                        MenuStrip1.Items.Item("ArchivoToolStripMenuItem").Enabled = False
                        MenuStrip1.Items.Item("MovimientosToolStripMenuItem").Enabled = False
                        MenuStrip1.Items.Item("CajaToolStripMenuItem").Enabled = False
                    End IF
                    If GL_APERTURACAJAAUTO = 1 Then
                        If ValidarCajaAbierta() = False Then 'False = No hay cajas abiertas; True = Hay una caja sin cerrar
                            AperturaCaja.ShowDialog()
                        End If
                        Caja.ShowDialog()
                        Me.Close()
                    Else
                        GL_IDAPERTURACAJA = AperturaCaja.GetLastIdApertura()
                        Caja.ShowDialog()
                        Me.Close()
                    End If
            End Select
        Catch ex As Exception
            RegistrarLog(ex.Message, "FormMain", "RestringirMenu")
        End Try
        
    End Sub
    Public Function UsuarioEstaLogueado() As Boolean
        If GL_LOGGED = False Then
            ' Crear instancia del formulario de acceso
            Using accesoForm As New Acceso()
                Dim Res As DialogResult = accesoForm.ShowDialog()

                If Res = DialogResult.OK Then
                    accesoForm.Close()
                    GL_LOGGED = True
                    Return True
                Else
                    Application.Exit()
                    Return False
                End If
            End Using

            'Dim accesoForm As New Acceso()
            'Dim Res As DialogResult = accesoForm.ShowDialog()
            'If Res = DialogResult.OK Then
            '    Return True
            'Else
            '    Application.Exit()
            '    Return False
            'End If
        ElseIf GL_LOGGED = True Then
            Acceso.Close()
            Return True
        End If
        Return True
    End Function
    

    Public Sub ValidarConfigInicial()
        If ConfigInicialSeteada() = False And GL_LOGGED = True Then
            MenuStrip1.Enabled = False
            If GL_ADMIN = 1 Then
                'ConfigInicial.ShowDialog()
            Else
                MsgBox("No se puede ingresar como cajero hasta que se realice la configuración inicial por parte del Administrador.", vbOKOnly, "Sistema Gestión de Tienda")
            End If
        Else
            MenuStrip1.Enabled = True
        End If
    End Sub

    Public Function ConfigInicialSeteada()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT * FROM configCaja"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    Return True
                Else
                    Return False
                End If
            End Using
        Catch ex As Exception
            
            Return False
        End Try
        
    End Function
    Private Sub ConfigForms()
        'ventanas con tamaño fijo, no se puede modificar su tamaño
        Productos.FormBorderStyle = FormBorderStyle.FixedSingle
        'ListadoProductos.FormBorderStyle = FormBorderStyle.FixedSingle
    End Sub
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblHora.Text = DateTime.Now.ToString("HH:mm")
        lblFecha.Text = Date.Now.ToLongDateString()
    End Sub
    Private Sub DepartamentosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DepartamentosToolStripMenuItem.Click
        Departamentos.ShowDialog()
    End Sub
    Private Sub SalirToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles SalirToolStripMenuItem.Click
        Application.Exit()
    End Sub
    Private Sub ProductosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProductosToolStripMenuItem.Click
        Dim frm = New Productos
        frm.ShowDialog()
    End Sub
    Private Sub ImpuestosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ImpuestosToolStripMenuItem.Click
        Impuestos.ShowDialog()
    End Sub
    Private Sub FormasDePagoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FormasDePagoToolStripMenuItem.Click
        FormasDePago.ShowDialog()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs)
        Dim res = MsgBox("¿Desea salir del sistema?", vbYesNo, "Saliendo del sistema.")
        If res = vbYes Then
            Application.Exit()
        End If
    End Sub
    Private Sub AtendedorToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AtendedorToolStripMenuItem.Click
        Atendedores.ShowDialog()
    End Sub
    Private Sub CajasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CajasToolStripMenuItem.Click
        Cajas.ShowDialog()
    End Sub

    Private Sub ConfiguraciónDTElectrónicosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConfiguraciónDTElectrónicosToolStripMenuItem.Click
        ConfigDTE.ShowDialog()
    End Sub

    Private Sub ConfiguraciónDeProcesosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConfiguraciónDeProcesosToolStripMenuItem.Click
        ConfigProcesos.ShowDialog()
    End Sub

    Private Sub AsignaciónDeFoliosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AsignaciónDeFoliosToolStripMenuItem.Click
        AsignacionFolios.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub ClientesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClientesToolStripMenuItem.Click
        Dim frm = New Clientes
        frm.ShowDialog()
        'Clientes.ShowDialog()
    End Sub

    Private Sub UsuariosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UsuariosToolStripMenuItem.Click
        Usuarios.ShowDialog()
    End Sub

    Private Sub CajerosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CajerosToolStripMenuItem.Click
        Cajeros.ShowDialog()
    End Sub

    Private Sub PerfilesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PerfilesToolStripMenuItem.Click
        Perfiles.ShowDialog()
    End Sub
    Private sub ModuloDTE(ByRef Tpdoc)
        Try
            Dim frm As Form = Application.OpenForms.OfType(Of Facturas)().FirstOrDefault()

            If frm Is Nothing Then
                frm = New Facturas(Tpdoc) With {
                    .StartPosition = FormStartPosition.CenterScreen
                }
                frm.Show(Me)
            Else
                frm.Focus() ' Trae al frente la ventana ya abierta
            End If

        Catch ex As Exception

        End Try
    End sub
    Private Sub FacturasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FacturasToolStripMenuItem.Click

        ModuloDTE(33)
    End Sub

    Private Sub FormMain_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown
        Select Case e.KeyCode
            Case Keys.F5
                ModuloDTE(33)
            Case Keys.F12
                Dim res = MsgBox("¿Desea salir del sistema?", vbYesNo, "Saliendo del sistema.")
                If res = vbYes Then
                    Application.Exit()
                End If
        End Select
    End Sub

    Private Sub CajaToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CajaToolStripMenuItem.Click
        Caja.ShowDialog()
    End Sub

    Private Sub ConfiguraciónInicialToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConfiguraciónInicialToolStripMenuItem.Click
        ConfigInicial.ShowDialog()
    End Sub

    Private Sub BtnConfigInicial_Click(sender As Object, e As EventArgs) Handles BtnConfigInicial.Click
        ConfigInicial.ShowDialog()
    End Sub

    Private Sub BtnDEV_Click(sender As Object, e As EventArgs) Handles BtnDEV.Click
        frmdevapi.ShowDialog()
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Dim res = MsgBox("¿Desea salir del sistema?", vbYesNo, "Saliendo del sistema.")
        If res = vbYes Then
            Application.Exit()
        End If
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        frmdevapiBoletas.ShowDialog()
    End Sub

    Private Sub PromocionesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles PromocionesToolStripMenuItem.Click
        Promociones.ShowDialog()
    End Sub

    Private Sub ConfiguraciónCierreTurnoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConfiguraciónCierreTurnoToolStripMenuItem.Click
        ConfigCierreTurno.ShowDialog()
    End Sub

    Private Sub RecetasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RecetasToolStripMenuItem.Click
        Recetas.ShowDialog()
    End Sub

    Private Sub GuiaDeDespachoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GuiaDeDespachoToolStripMenuItem.Click
        ModuloDTE(52)
    End Sub

    Private Sub BoletasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles BoletasToolStripMenuItem.Click
        ModuloDTE(39)
    End Sub

    Private Sub NotaDeCréditoToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles NotaDeCréditoToolStripMenuItem.Click
        ModuloDTE(61)
    End Sub

    Private Sub LibroDeBoletasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LibroDeBoletasToolStripMenuItem.Click
        Dim a As New LibrosVenta(39) With {
            .StartPosition = FormStartPosition.CenterScreen,
            .TopMost = True
        }

        If a.ShowDialog(Me) = DialogResult.OK Then

        End If
    End Sub

    Private Sub LibroDeFacturasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LibroDeFacturasToolStripMenuItem.Click
        Dim a As New LibrosVenta(33) With {
            .StartPosition = FormStartPosition.CenterScreen,
            .TopMost = True
        }

        If a.ShowDialog(Me) = DialogResult.OK Then

        End If
    End Sub

    Private Sub InformeDeRecaudaciónToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles InformeDeRecaudaciónToolStripMenuItem.Click

    End Sub
End Class
