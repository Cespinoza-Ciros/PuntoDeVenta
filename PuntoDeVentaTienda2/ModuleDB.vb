Imports System.Data.Odbc
Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Drawing
Imports System.Management.Instrumentation
Imports System.Net.PeerToPeer.Collaboration
Imports System.Windows.Forms
Imports System.Xml.Linq
Imports Microsoft.ReportingServices.ReportProcessing.OnDemandReportObjectModel
Imports Microsoft.Win32

Module ModuleDB
    Public Class ConfigConexionBD
        Public Property ModoConexion As String = "DSN" ' "DSN" o "DIRECTO"
        Public Property Server As String = ""
        Public Property Database As String = "BDTIENDA"
        Public Property Driver As String = ""
        Public Property TrustedConnection As Boolean = False
        Public Property User As String = "admin"
        Public Property Password As String = ""
        Public Property Caja As String = "1"
    End Class

    Public myStringConnection As String = ConstruirConnectionString(CargarConfigConexionBD())
    Public myConnection As New OdbcConnection With {.ConnectionString = myStringConnection}
    Public myCommand As New OdbcCommand With {.Connection = myConnection}
    Public myAdapter As New OdbcDataAdapter(myCommand)

    Public Function ObtenerRutaConfXml() As String
        Return System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, xmldata)
    End Function

    Public Function CargarConfigConexionBD() As ConfigConexionBD
        Dim cfg As New ConfigConexionBD()
        Try
            Dim xmlPath As String = ObtenerRutaConfXml()
            If Not System.IO.File.Exists(xmlPath) Then
                Return cfg
            End If

            Dim xDoc As XDocument = XDocument.Load(xmlPath)
            Dim xRoot As XElement = xDoc.Root
            If xRoot Is Nothing Then Return cfg

            Dim leerElem = Function(nombre As String) As String
                               Dim el = xRoot.Element(nombre)
                               Return If(el IsNot Nothing, el.Value.Trim(), Nothing)
                           End Function

            Dim dbVal = leerElem("DATABASE")
            If Not String.IsNullOrWhiteSpace(dbVal) Then cfg.Database = dbVal

            Dim cajaVal = leerElem("CAJA")
            If Not String.IsNullOrWhiteSpace(cajaVal) Then cfg.Caja = cajaVal

            Dim srvVal = leerElem("SERVER")
            If srvVal IsNot Nothing Then cfg.Server = srvVal

            Dim drvVal = leerElem("DRIVER")
            If drvVal IsNot Nothing Then cfg.Driver = drvVal

            Dim modoVal = leerElem("MODO_CONEXION")
            If Not String.IsNullOrWhiteSpace(modoVal) Then
                cfg.ModoConexion = modoVal.ToUpperInvariant()
            ElseIf Not String.IsNullOrWhiteSpace(cfg.Server) Then
                cfg.ModoConexion = "DIRECTO"
            Else
                cfg.ModoConexion = "DSN"
            End If

            Dim trustedVal = leerElem("TRUSTED_CONNECTION")
            If Not String.IsNullOrWhiteSpace(trustedVal) Then
                cfg.TrustedConnection = (trustedVal = "1" OrElse trustedVal.Equals("True", StringComparison.OrdinalIgnoreCase) OrElse trustedVal.Equals("Yes", StringComparison.OrdinalIgnoreCase))
            End If

            Dim usrVal = leerElem("DB_USER")
            If usrVal IsNot Nothing Then cfg.User = usrVal

            Dim pwdVal = leerElem("DB_PASSWORD")
            If pwdVal IsNot Nothing Then cfg.Password = pwdVal
        Catch ex As Exception
        End Try
        Return cfg
    End Function

    Public Sub GuardarConfigConexionBD(cfg As ConfigConexionBD)
        If cfg Is Nothing Then Return
        Dim xmlPath As String = ObtenerRutaConfXml()
        Dim xDoc As XDocument
        If System.IO.File.Exists(xmlPath) Then
            xDoc = XDocument.Load(xmlPath)
            If xDoc.Root Is Nothing Then
                xDoc = New XDocument(New XElement("Configuracion"))
            End If
        Else
            xDoc = New XDocument(New XElement("Configuracion"))
        End If

        Dim xRoot As XElement = xDoc.Root
        Dim setElem = Sub(nombre As String, valor As String)
                          Dim el = xRoot.Element(nombre)
                          If el Is Nothing Then
                              xRoot.Add(New XElement(nombre, If(valor, "")))
                          Else
                              el.Value = If(valor, "")
                          End If
                      End Sub

        setElem("MODO_CONEXION", If(String.IsNullOrWhiteSpace(cfg.ModoConexion), "DSN", cfg.ModoConexion.Trim().ToUpperInvariant()))
        setElem("SERVER", If(cfg.Server, "").Trim())
        setElem("DATABASE", If(cfg.Database, "").Trim())
        setElem("DRIVER", If(cfg.Driver, "").Trim())
        setElem("TRUSTED_CONNECTION", If(cfg.TrustedConnection, "1", "0"))
        setElem("DB_USER", If(cfg.User, "").Trim())
        setElem("DB_PASSWORD", If(cfg.Password, ""))
        setElem("CAJA", If(String.IsNullOrWhiteSpace(cfg.Caja), "1", cfg.Caja.Trim()))

        xDoc.Save(xmlPath)
    End Sub

    Public Function ListarDriversOdbcSql() As List(Of String)
        Dim result As New List(Of String)()
        Try
            Dim view As RegistryView = If(Environment.Is64BitProcess, RegistryView.Registry64, RegistryView.Registry32)
            Using baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view)
                Using key = baseKey.OpenSubKey("SOFTWARE\ODBC\ODBCINST.INI\ODBC Drivers")
                    If key IsNot Nothing Then
                        Dim raw As New List(Of String)()
                        For Each name In key.GetValueNames()
                            If name.IndexOf("SQL Server", StringComparison.OrdinalIgnoreCase) >= 0 Then
                                raw.Add(name)
                            End If
                        Next
                        Dim preferidos As String() = {
                            "ODBC Driver 18 for SQL Server",
                            "ODBC Driver 17 for SQL Server",
                            "ODBC Driver 11 for SQL Server",
                            "SQL Server Native Client 11.0",
                            "SQL Server"
                        }
                        For Each pref In preferidos
                            If raw.Contains(pref) AndAlso Not result.Contains(pref) Then
                                result.Add(pref)
                            End If
                        Next
                        For Each r In raw
                            If Not result.Contains(r) Then result.Add(r)
                        Next
                    End If
                End Using
            End Using
        Catch
        End Try
        Return result
    End Function

    Public Function ListarDsnsOdbc() As List(Of String)
        Dim setDsns As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim view As RegistryView = If(Environment.Is64BitProcess, RegistryView.Registry64, RegistryView.Registry32)
        For Each hive In New RegistryHive() {RegistryHive.CurrentUser, RegistryHive.LocalMachine}
            Try
                Using baseKey = RegistryKey.OpenBaseKey(hive, view)
                    Using key = baseKey.OpenSubKey("SOFTWARE\ODBC\ODBC.INI\ODBC Data Sources")
                        If key IsNot Nothing Then
                            For Each name In key.GetValueNames()
                                If Not String.IsNullOrWhiteSpace(name) Then
                                    setDsns.Add(name)
                                End If
                            Next
                        End If
                    End Using
                End Using
            Catch
            End Try
        Next
        Dim list = setDsns.ToList()
        list.Sort(StringComparer.OrdinalIgnoreCase)
        Return list
    End Function

    Public Function ConstruirConnectionString(cfg As ConfigConexionBD) As String
        If cfg Is Nothing Then cfg = New ConfigConexionBD()
        If String.Equals(cfg.ModoConexion, "DIRECTO", StringComparison.OrdinalIgnoreCase) AndAlso Not String.IsNullOrWhiteSpace(cfg.Server) Then
            Dim drv As String = If(cfg.Driver, "").Trim()
            If String.IsNullOrWhiteSpace(drv) OrElse drv.Equals("(Automático)", StringComparison.OrdinalIgnoreCase) Then
                Dim disponibles = ListarDriversOdbcSql()
                drv = If(disponibles.Count > 0, disponibles(0), "SQL Server")
            End If

            Dim sb As New System.Text.StringBuilder()
            sb.Append($"Driver={{{drv}}};Server={cfg.Server.Trim()};Database={cfg.Database.Trim()};")
            If drv.IndexOf("18", StringComparison.OrdinalIgnoreCase) >= 0 Then
                sb.Append("Encrypt=No;TrustServerCertificate=Yes;")
            ElseIf drv.IndexOf("17", StringComparison.OrdinalIgnoreCase) >= 0 Then
                sb.Append("TrustServerCertificate=Yes;")
            End If
            If cfg.TrustedConnection Then
                sb.Append("Trusted_Connection=Yes;")
            Else
                sb.Append($"Uid={cfg.User};Pwd={cfg.Password};")
            End If
            Return sb.ToString()
        Else
            Dim dsnName As String = If(String.IsNullOrWhiteSpace(cfg.Database), "BDTIENDA", cfg.Database.Trim())
            If cfg.TrustedConnection Then
                Return $"DSN={dsnName};Trusted_Connection=Yes;"
            Else
                Return $"DSN={dsnName};Uid={cfg.User};Pwd={cfg.Password};"
            End If
        End If
    End Function

    Public Sub RecargarConexionBD()
        Dim cfg = CargarConfigConexionBD()
        myStringConnection = ConstruirConnectionString(cfg)
        Try
            If myConnection.State <> ConnectionState.Closed Then
                myConnection.Close()
            End If
        Catch
        End Try
        myConnection.ConnectionString = myStringConnection
        If Not String.IsNullOrWhiteSpace(cfg.Caja) Then
            Gl_Caja = cfg.Caja.Trim()
        End If
    End Sub

    Public Function ResumenConexionActual() As String
        Dim cfg = CargarConfigConexionBD()
        If String.Equals(cfg.ModoConexion, "DIRECTO", StringComparison.OrdinalIgnoreCase) AndAlso Not String.IsNullOrWhiteSpace(cfg.Server) Then
            Return $"{cfg.Server} / {cfg.Database}"
        End If
        Return $"DSN: {cfg.Database}"
    End Function

    Public Function ProbarConexionBD(connStr As String, ByRef mensajeDetalle As String) As Boolean
        Try
            Using conn As New OdbcConnection(connStr)
                conn.ConnectionTimeout = 5
                conn.Open()
                Dim dbName As String = ""
                Dim srvName As String = ""
                Using cmd As New OdbcCommand("SELECT DB_NAME(), @@SERVERNAME", conn)
                    Using r = cmd.ExecuteReader()
                        If r.Read() Then
                            dbName = If(r(0) Is DBNull.Value, "", r(0).ToString())
                            srvName = If(r(1) Is DBNull.Value, "", r(1).ToString())
                        End If
                    End Using
                End Using

                Dim razon As String = ""
                Try
                    Using cmd2 As New OdbcCommand("SELECT TOP 1 RazonSocial FROM ParamBasicos", conn)
                        Dim obj = cmd2.ExecuteScalar()
                        If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                            razon = obj.ToString().Trim()
                        End If
                    End Using
                Catch
                End Try

                mensajeDetalle = $"Conectado a [{dbName}] en {srvName}"
                If Not String.IsNullOrWhiteSpace(razon) Then
                    mensajeDetalle &= $" ({razon})"
                End If
                Return True
            End Using
        Catch ex As Exception
            mensajeDetalle = ex.Message
            Return False
        End Try
    End Function

    Public Function MostrarDialogoConexionBD(Optional owner As IWin32Window = Nothing) As Boolean
        Dim cfgActual = CargarConfigConexionBD()
        Dim guardado As Boolean = False

        Using frm As New Form() With {
            .Text = "Configurar Conexión a Base de Datos",
            .Size = New Size(530, 455),
            .FormBorderStyle = FormBorderStyle.FixedDialog,
            .MaximizeBox = False,
            .MinimizeBox = False,
            .StartPosition = If(owner IsNot Nothing, FormStartPosition.CenterParent, FormStartPosition.CenterScreen)
        }
            Dim rdbDirecto As New RadioButton() With {
                .Text = "Conexión Directa (Red / IP / LocalDB)",
                .AutoSize = True,
                .Location = New Point(20, 16)
            }
            Dim rdbDsn As New RadioButton() With {
                .Text = "DSN ODBC existente (32-bit)",
                .AutoSize = True,
                .Location = New Point(280, 16)
            }

            Dim grpConn As New GroupBox() With {
                .Text = "Parámetros de Servidor y Base de Datos",
                .Location = New Point(18, 46),
                .Size = New Size(478, 178)
            }

            Dim lblServer As New Label() With {.Text = "Servidor / IP:", .AutoSize = True, .Location = New Point(14, 28)}
            Dim txtServer As New TextBox() With {.Location = New Point(132, 25), .Size = New Size(328, 22), .Text = cfgActual.Server}
            Dim lblEjemplo As New Label() With {
                .Text = "Ej: (localdb)\MSSQLLocalDB   o   192.168.1.50\SQLEXPRESS   o   .\SQLEXPRESS",
                .AutoSize = True,
                .Font = New Font("Segoe UI", 7.5F, FontStyle.Italic),
                .Location = New Point(132, 50)
            }

            Dim lblDsn As New Label() With {.Text = "Nombre DSN:", .AutoSize = True, .Location = New Point(14, 28)}
            Dim cmbDsn As New ComboBox() With {.Location = New Point(132, 25), .Size = New Size(328, 22), .DropDownStyle = ComboBoxStyle.DropDown}
            For Each d In ListarDsnsOdbc()
                cmbDsn.Items.Add(d)
            Next
            cmbDsn.Text = cfgActual.Database

            Dim lblDb As New Label() With {.Text = "Base de Datos:", .AutoSize = True, .Location = New Point(14, 78)}
            Dim txtDb As New TextBox() With {.Location = New Point(132, 75), .Size = New Size(220, 22), .Text = cfgActual.Database}

            Dim lblCaja As New Label() With {.Text = "N° Caja:", .AutoSize = True, .Location = New Point(365, 78)}
            Dim txtCaja As New TextBox() With {.Location = New Point(416, 75), .Size = New Size(44, 22), .Text = cfgActual.Caja}

            Dim lblDriver As New Label() With {.Text = "Driver ODBC:", .AutoSize = True, .Location = New Point(14, 114)}
            Dim cmbDriver As New ComboBox() With {.Location = New Point(132, 111), .Size = New Size(328, 22), .DropDownStyle = ComboBoxStyle.DropDownList}
            cmbDriver.Items.Add("(Automático)")
            For Each drv In ListarDriversOdbcSql()
                cmbDriver.Items.Add(drv)
            Next
            If Not String.IsNullOrWhiteSpace(cfgActual.Driver) AndAlso cmbDriver.Items.Contains(cfgActual.Driver) Then
                cmbDriver.SelectedItem = cfgActual.Driver
            Else
                cmbDriver.SelectedIndex = 0
            End If

            grpConn.Controls.AddRange(New Control() {lblServer, txtServer, lblEjemplo, lblDsn, cmbDsn, lblDb, txtDb, lblCaja, txtCaja, lblDriver, cmbDriver})

            Dim grpAuth As New GroupBox() With {
                .Text = "Autenticación",
                .Location = New Point(18, 232),
                .Size = New Size(478, 96)
            }
            Dim chkTrusted As New CheckBox() With {
                .Text = "Usar Autenticación de Windows (Trusted Connection, sin usuario/clave)",
                .AutoSize = True,
                .Location = New Point(14, 22),
                .Checked = cfgActual.TrustedConnection
            }
            Dim lblUser As New Label() With {.Text = "Usuario SQL:", .AutoSize = True, .Location = New Point(14, 56)}
            Dim txtUser As New TextBox() With {.Location = New Point(96, 53), .Size = New Size(125, 22), .Text = cfgActual.User}
            Dim lblPass As New Label() With {.Text = "Contraseña:", .AutoSize = True, .Location = New Point(232, 56)}
            Dim txtPass As New TextBox() With {.Location = New Point(308, 53), .Size = New Size(95, 22), .Text = cfgActual.Password, .UseSystemPasswordChar = True}
            Dim chkMostrarPass As New CheckBox() With {.Text = "Ver", .AutoSize = True, .Location = New Point(410, 55)}
            grpAuth.Controls.AddRange(New Control() {chkTrusted, lblUser, txtUser, lblPass, txtPass, chkMostrarPass})

            Dim lblEstado As New Label() With {
                .Location = New Point(18, 334),
                .Size = New Size(478, 36),
                .Text = "Actual: " & ResumenConexionActual()
            }

            Dim btnProbar As New Button() With {.Text = "Probar Conexión", .Location = New Point(18, 376), .Size = New Size(140, 32)}
            Dim btnGuardar As New Button() With {.Text = "Guardar", .Location = New Point(290, 376), .Size = New Size(98, 32)}
            Dim btnCancelar As New Button() With {.Text = "Cancelar", .Location = New Point(398, 376), .Size = New Size(98, 32)}

            Dim actualizarControles As Action = Sub()
                                                  Dim esDirecto As Boolean = rdbDirecto.Checked
                                                  lblServer.Visible = esDirecto
                                                  txtServer.Visible = esDirecto
                                                  lblEjemplo.Visible = esDirecto
                                                  lblDb.Visible = esDirecto
                                                  txtDb.Visible = esDirecto
                                                  lblDriver.Visible = esDirecto
                                                  cmbDriver.Visible = esDirecto
                                                  lblDsn.Visible = Not esDirecto
                                                  cmbDsn.Visible = Not esDirecto
                                                  lblCaja.Location = If(esDirecto, New Point(365, 78), New Point(14, 78))
                                                  txtCaja.Location = If(esDirecto, New Point(416, 75), New Point(132, 75))

                                                  Dim usarSqlAuth As Boolean = Not chkTrusted.Checked
                                                  txtUser.Enabled = usarSqlAuth
                                                  txtPass.Enabled = usarSqlAuth
                                                  chkMostrarPass.Enabled = usarSqlAuth
                                              End Sub

            Dim leerFormulario As Func(Of ConfigConexionBD) = Function()
                                                                  Dim c As New ConfigConexionBD()
                                                                  c.ModoConexion = If(rdbDirecto.Checked, "DIRECTO", "DSN")
                                                                  c.Server = txtServer.Text.Trim()
                                                                  c.Database = If(rdbDirecto.Checked, txtDb.Text.Trim(), cmbDsn.Text.Trim())
                                                                  c.Driver = If(cmbDriver.SelectedItem IsNot Nothing, cmbDriver.SelectedItem.ToString(), "")
                                                                  c.TrustedConnection = chkTrusted.Checked
                                                                  c.User = txtUser.Text.Trim()
                                                                  c.Password = txtPass.Text
                                                                  c.Caja = If(String.IsNullOrWhiteSpace(txtCaja.Text), "1", txtCaja.Text.Trim())
                                                                  Return c
                                                              End Function

            AddHandler rdbDirecto.CheckedChanged, Sub() actualizarControles()
            AddHandler rdbDsn.CheckedChanged, Sub() actualizarControles()
            AddHandler chkTrusted.CheckedChanged, Sub() actualizarControles()
            AddHandler chkMostrarPass.CheckedChanged, Sub() txtPass.UseSystemPasswordChar = Not chkMostrarPass.Checked

            AddHandler btnProbar.Click, Sub()
                                            Dim c = leerFormulario()
                                            If String.Equals(c.ModoConexion, "DIRECTO", StringComparison.OrdinalIgnoreCase) AndAlso String.IsNullOrWhiteSpace(c.Server) Then
                                                lblEstado.ForeColor = Color.IndianRed
                                                lblEstado.Text = "Ingresa el nombre o IP del servidor SQL."
                                                Return
                                            End If
                                            If String.IsNullOrWhiteSpace(c.Database) Then
                                                lblEstado.ForeColor = Color.IndianRed
                                                lblEstado.Text = If(c.ModoConexion = "DIRECTO", "Ingresa el nombre de la Base de Datos.", "Ingresa o selecciona el nombre del DSN.")
                                                Return
                                            End If

                                            lblEstado.ForeColor = Color.SteelBlue
                                            lblEstado.Text = "Probando conexión..."
                                            Application.DoEvents()

                                            Dim detalle As String = ""
                                            If ProbarConexionBD(ConstruirConnectionString(c), detalle) Then
                                                lblEstado.ForeColor = Color.SeaGreen
                                                lblEstado.Text = detalle
                                            Else
                                                lblEstado.ForeColor = Color.IndianRed
                                                lblEstado.Text = "Error: " & detalle
                                            End If
                                        End Sub

            AddHandler btnGuardar.Click, Sub()
                                             Dim c = leerFormulario()
                                             If String.Equals(c.ModoConexion, "DIRECTO", StringComparison.OrdinalIgnoreCase) AndAlso String.IsNullOrWhiteSpace(c.Server) Then
                                                 MsgBox("Debe ingresar el Servidor / IP.", vbExclamation, "Conexión BD")
                                                 txtServer.Focus()
                                                 Return
                                             End If
                                             If String.IsNullOrWhiteSpace(c.Database) Then
                                                 MsgBox(If(c.ModoConexion = "DIRECTO", "Debe ingresar el nombre de la Base de Datos.", "Debe ingresar o seleccionar un DSN."), vbExclamation, "Conexión BD")
                                                 Return
                                             End If

                                             GuardarConfigConexionBD(c)
                                             RecargarConexionBD()
                                             guardado = True
                                             frm.DialogResult = DialogResult.OK
                                             frm.Close()
                                         End Sub

            AddHandler btnCancelar.Click, Sub()
                                              frm.DialogResult = DialogResult.Cancel
                                              frm.Close()
                                          End Sub

            frm.Controls.AddRange(New Control() {rdbDirecto, rdbDsn, grpConn, grpAuth, lblEstado, btnProbar, btnGuardar, btnCancelar})
            ApplyTheme(frm)
            lblEjemplo.ForeColor = ColorTextSecondary

            If String.Equals(cfgActual.ModoConexion, "DIRECTO", StringComparison.OrdinalIgnoreCase) Then
                rdbDirecto.Checked = True
            Else
                rdbDsn.Checked = True
            End If
            actualizarControles()

            If owner IsNot Nothing Then
                frm.ShowDialog(owner)
            Else
                frm.ShowDialog()
            End If
        End Using

        Return guardado
    End Function

    Public Function GetDataBase()
        Return CargarConfigConexionBD().Database
    End Function
    Public Function GetCaja()
        Return CargarConfigConexionBD().Caja
    End Function
    Public Function ActualizarBD()
        Try
            Dim Verifica As String = ""
            Dim Sql As String = ""
            'Verificar si la tabla tiene la columna
            If Not ExisteColumna("ControlVersiones", "Aplicacion") Then
                MsgBox("Advertencia: No existen parámetros. Se realizará una actualización.", vbOKOnly, "Actualización")
                Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('ControlVersiones') AND name = 'Aplicacion') BEGIN ALTER TABLE ControlVersiones ADD Aplicacion varchar(50) NULL END"
                Ejecutar_Sql(Sql)
                Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('ControlVersiones') AND name = 'Caja') BEGIN ALTER TABLE ControlVersiones ADD Caja int NULL END"
                Ejecutar_Sql(Sql)
            End If
            'Verificar la version
            
            Dim Version As String = Trim(BuscaBasicos("nroVersion", "ControlVersiones", " where Variable='Aplicacion'"))
            'Version 0 sin datos
            If Version = "" Then
                'MsgBox("Instalando tablas y parámetros necesarios. Espere...", vbOKOnly, "Actualización")
                If Not ExisteTabla("AperturasCaja") Then
                    Sql = "CREATE TABLE [dbo].[AperturasCaja]([id] [int] IDENTITY(1,1) NOT NULL,[fecha] [datetime] NOT NULL,[montoApertura] [int] NOT NULL,[turno] [tinyint] NOT NULL,[atendedorIni] [tinyint] NOT NULL,[codCaja] [tinyint] NOT NULL,PRIMARY KEY CLUSTERED ([id] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[AperturasCaja] ADD  DEFAULT ((0)) FOR [montoApertura]"
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[AperturasCaja] ADD  DEFAULT ((0)) FOR [turno]"
                    Ejecutar_Sql(Sql)
                End If
                If not ExisteTabla("tipoTienda") Then
                    Sql = "CREATE TABLE [dbo].[tipoTienda](	[id] [int] IDENTITY(1,1) NOT NULL,	[nombre] [varchar](50) NOT NULL,	[activa] [tinyint] NOT NULL,PRIMARY KEY CLUSTERED (	[id] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"                  
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[tipoTienda] ADD  DEFAULT ((1)) FOR [activa]"
                    Ejecutar_Sql(Sql)
                End If
                If not ExisteTabla("configInicial") Then
                    Sql = "CREATE TABLE [dbo].[configInicial](	[id] [int] IDENTITY(1,1) NOT NULL,	[tipoTienda] [tinyint] NOT NULL,	[permiteBoleta] [tinyint] NOT NULL,	[permiteFactura] [tinyint] NOT NULL,	[permiteGdespacho] [tinyint] NOT NULL,	[docPorDefecto] [tinyint] NOT NULL,	[solicitarClaveCajero] [tinyint] NOT NULL,	[aperturaCaja] [tinyint] NOT NULL,	[consultaDePrecio] [tinyint] NOT NULL,	[consultaStock] [tinyint] NOT NULL,	[updated] [datetime] NOT NULL,PRIMARY KEY CLUSTERED (	[id] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"                  
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[configInicial] ADD  DEFAULT ((0)) FOR [permiteBoleta]"
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[configInicial] ADD  DEFAULT ((0)) FOR [permiteFactura]"
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[configInicial] ADD  DEFAULT ((0)) FOR [permiteGdespacho]"
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[configInicial] ADD  DEFAULT ((0)) FOR [docPorDefecto]"
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[configInicial] ADD  DEFAULT ((0)) FOR [solicitarClaveCajero]"
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[configInicial] ADD  DEFAULT ((0)) FOR [aperturaCaja]"
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[configInicial] ADD  DEFAULT ((0)) FOR [consultaDePrecio]"
                    Ejecutar_Sql(Sql)
                    Sql = "ALTER TABLE [dbo].[configInicial] ADD  DEFAULT ((0)) FOR [consultaStock]"
                    Ejecutar_Sql(Sql)
                    Sql = "INSERT INTO [dbo].[tipoTienda]([nombre],[activa]) VALUES ('Tienda Conveniencia',1)"
                    Ejecutar_Sql(Sql)
                    Sql = "INSERT INTO [dbo].[tipoTienda]([nombre],[activa]) VALUES ('Ferretería',1)"
                    Ejecutar_Sql(Sql)
                    Sql = "INSERT INTO [dbo].[tipoTienda]([nombre],[activa]) VALUES ('Panadería',1)"
                    Ejecutar_Sql(Sql)
                End If
                If not ExisteTabla("LogErrors") Then
                    Sql="CREATE TABLE [dbo].[LogErrors]([id] [int] IDENTITY(1,1) NOT NULL,[mensaje] [text] NULL,[timestamp] [datetime] NOT NULL,[sucursal] [varchar](50) NOT NULL,[caja] [int] NOT NULL,[documento] [varchar](30) NOT NULL,[funcion] [varchar](100) NULL,PRIMARY KEY CLUSTERED (	[id] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
                    Ejecutar_Sql(Sql)
                    Sql="ALTER TABLE [dbo].[LogErrors] ADD  DEFAULT (getdate()) FOR [timestamp]"
                    Ejecutar_Sql(Sql)
                End If
                If not ExisteTabla("promociones") Then
                    Sql="CREATE TABLE [dbo].[promociones]([id] [int] IDENTITY(1,1) NOT NULL,[nombre] [varchar](150) NOT NULL,[precio] [int] NOT NULL,[fechaInicio] [datetime] NOT NULL,[fechaTermino] [datetime] NOT NULL,[activo] [tinyint] NOT NULL,PRIMARY KEY CLUSTERED (	[id] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"
                    Ejecutar_Sql(Sql)
                    Sql="ALTER TABLE [dbo].[promociones] ADD  DEFAULT ((1)) FOR [activo]"
                    Ejecutar_Sql(Sql)
                End If
                If not ExisteTabla("productos_promociones") Then
                    Sql="CREATE TABLE [dbo].[productos_promociones]([idPromocion] [int] NOT NULL,[idProducto] [int] NOT NULL,[base] [tinyint] NOT NULL,[cantidad] [int] NOT NULL) ON [PRIMARY]"                    
                    Ejecutar_Sql(Sql)
                    Sql="ALTER TABLE [dbo].[productos_promociones] ADD  DEFAULT ((0)) FOR [base]"
                    Ejecutar_Sql(Sql)
                    Sql="ALTER TABLE [dbo].[productos_promociones] ADD  DEFAULT ((1)) FOR [cantidad]"
                    Ejecutar_Sql(Sql)
                End If
                If not ExisteTabla("AperturasCajasAtendedores") Then
                    Sql="CREATE TABLE [dbo].[AperturasCajasAtendedores]([id] [int] IDENTITY(1,1) NOT NULL,[idApertura] [int] NOT NULL,[idAtendedores] [int] NOT NULL,PRIMARY KEY CLUSTERED ([id] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"
                    Ejecutar_Sql(Sql)
                End If
                If not ExisteTabla("PromosBloquesHorario") Then
                    Sql="CREATE TABLE [dbo].[PromosBloquesHorario](	[idbloque] [int] IDENTITY(1,1) NOT NULL,[hdesde] [tinyint] NOT NULL,[hhasta] [tinyint] NOT NULL,PRIMARY KEY CLUSTERED (	[idbloque] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"
                    Ejecutar_Sql(Sql)
                End If
                'Agregar columnas a la tabla detboleta
                If Not ExisteColumna("detboleta", "espromo") Then
                    Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('detboleta') AND name = 'espromo') BEGIN ALTER TABLE detboleta ADD espromo bit NOT NULL CONSTRAINT DF_detboleta_espromo DEFAULT (0) END"
                    Ejecutar_Sql(Sql)
                    Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('detboleta') AND name = 'idpromo') BEGIN ALTER TABLE detboleta ADD idpromo int NULL END"
                    Ejecutar_Sql(Sql)
                End If
                'Agregar columnas a la tabla detfactura
                If Not ExisteColumna("detfactura", "espromo") Then
                    Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('detfactura') AND name = 'espromo') BEGIN ALTER TABLE detfactura ADD espromo bit NOT NULL CONSTRAINT DF_detfactura_espromo DEFAULT (0) END"
                    Ejecutar_Sql(Sql)
                    Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('detfactura') AND name = 'idpromo') BEGIN ALTER TABLE detfactura ADD idpromo int NULL END"
                    Ejecutar_Sql(Sql)
                End If

                If Not ExisteColumna("detdespacho", "espromo") Then
                    Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('detdespacho') AND name = 'espromo') BEGIN ALTER TABLE detdespacho ADD espromo bit NOT NULL CONSTRAINT DF_detdespacho_espromo DEFAULT (0) END"
                    Ejecutar_Sql(Sql)
                    Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('detdespacho') AND name = 'idpromo') BEGIN ALTER TABLE detdespacho ADD idpromo int NULL END"
                    Ejecutar_Sql(Sql)
                End If
                If Not ExisteColumna("det_credito", "espromo") Then
                    Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('det_credito') AND name = 'espromo') BEGIN ALTER TABLE det_credito ADD espromo bit NOT NULL CONSTRAINT DF_det_credito_espromo DEFAULT (0) END"
                    Ejecutar_Sql(Sql)
                    Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('det_credito') AND name = 'idpromo') BEGIN ALTER TABLE det_credito ADD idpromo int NULL END"
                    Ejecutar_Sql(Sql)
                End If

                If not ExisteTabla("configCaja") Then
                    Sql="CREATE TABLE [dbo].[ConfigCaja]([IdConfigCaja] [int] IDENTITY(1,1) NOT NULL,[Parametro] [varchar](50) NULL,[Variable] [varchar](100) NULL,[Caja] [varchar](10) NULL,PRIMARY KEY CLUSTERED (	[IdConfigCaja] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"                    
                    Ejecutar_Sql(Sql)
                End If
                If Not ExisteColumna("Enc_credito", "Estacion") Then
                    Sql = "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Enc_credito]') AND name = 'Estacion') alter table Enc_credito add Estacion varchar(3) null"
                    Ejecutar_Sql(Sql)
                    Sql = "update enc_credito set Estacion = (select Sucursal from CONFIGUR)"
                    Ejecutar_Sql(Sql)
                End If
                If Not ExisteColumna("Enc_debito", "Estacion") Then
                    Sql = "IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[Enc_debito]') AND name = 'Estacion') alter table Enc_debito add Estacion varchar(3) null"
                    Ejecutar_Sql(Sql)
                    Sql = "update enc_debito set Estacion = (select Sucursal from CONFIGUR)"
                    Ejecutar_Sql(Sql)
                End If

                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'INFORME_VENTAS_POR_ATENDEDORES' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('INFORME_VENTAS_POR_ATENDEDORES', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'INFORME_VENTAS_DEPTO_POR_ATENDEDOR' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('INFORME_VENTAS_DEPTO_POR_ATENDEDOR', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'INFORME_VENTAS_POR_DEPARTAMENTO' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('INFORME_VENTAS_POR_DEPARTAMENTO', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'INFORME_TOTAL_DESCUENTOS' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('INFORME_TOTAL_DESCUENTOS', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'INFORME_VENTAS_POR_DOCUMENTOS' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('INFORME_VENTAS_POR_DOCUMENTOS', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'INFORME_VENTAS_POR_FORMAPAGO' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('INFORME_VENTAS_POR_FORMAPAGO', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'INFORME_OMITIR_SIN_MOVIMIENTO' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('INFORME_OMITIR_SIN_MOVIMIENTO', 1,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'CLAVE_CAJERO' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('CLAVE_CAJERO', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'APERTURA_CAJA' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('APERTURA_CAJA', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'CONSULTA_PRECIO' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('CONSULTA_PRECIO', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'CONSULTA_STOCK' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('CONSULTA_STOCK', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'proveedor' AND Caja = '" & Gl_Caja & "') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('proveedor', 4,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'cod_empresa') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('cod_empresa', 1,NULL) END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'cod_sistema') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('cod_sistema', 'F',NULL) END END"
                Ejecutar_Sql(Sql)
                If not ExisteTabla("iconos") Then
                    Sql = "CREATE TABLE iconos (id [int] IDENTITY(1,1) NOT NULL,nombre VARCHAR(100), ruta_imagen VARCHAR(255));"
                    Ejecutar_Sql(Sql)
                End If
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'CHICLES') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('CHICLES', 'CHICLES.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'SNACKS DULCES') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('SNACKS DULCES', 'SNACKS DULCES.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'HOGAR') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('HOGAR', 'HOGAR.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'TABACOS') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('TABACOS', 'TABACOS.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'BOLLERIA') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('BOLLERIA', 'BOLLERIA.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'MASAS') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('MASAS', 'MASAS.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'BEBIDAS') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('BEBIDAS', 'BEBIDAS.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'SNACKS SALADOS') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('SNACKS SALADOS', 'SNACKS SALADOS.png') END END"
                Ejecutar_Sql(Sql)
                'Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'PROMOCIONES') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('PROMOCIONES', 'PROMOCIONES.png') END END"
                'Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'COMIDA') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('COMIDA', 'COMIDA.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'SANDWICHES') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('SANDWICHES', 'SANDWICHES.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'CONGELADOS') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('CONGELADOS', 'CONGELADOS.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'ENCENDEDOR') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('ENCENDEDOR', 'ENCENDEDOR.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'CAFE') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('CAFE', 'CAFE.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'GALLETAS') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('GALLETAS', 'GALLETAS.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'HELADOS') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('HELADOS', 'HELADOS.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'ACCESORIOS') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('ACCESORIOS', 'ACCESORIOS.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'INGREDIENTES') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('INGREDIENTES', 'INGREDIENTES.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM iconos WHERE nombre = 'INSUMOS') BEGIN INSERT INTO iconos (nombre, ruta_imagen) VALUES ('INSUMOS', 'INSUMOS.png') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF EXISTS (SELECT 1 from INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Departamentos' AND COLUMN_NAME = 'Imagen' and DATA_TYPE = 'IMAGE') BEGIN ALTER TABLE [dbo].[Departamentos] DROP COLUMN [Imagen] END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT 1 from INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Departamentos' AND COLUMN_NAME = 'Imagen' and DATA_TYPE = 'VARCHAR') BEGIN ALTER TABLE [dbo].[Departamentos] ADD [Imagen] VARCHAR(100) NULL END END"
                Ejecutar_Sql(Sql)
                If not ExisteTabla("DetPromociones") Then
                    Sql = "CREATE TABLE [dbo].[DetPromociones]([NroFact] [bigint] NOT NULL,[Tpdoc] [int] NOT NULL,[CodPromo] [int] NOT NULL,[CodArti] [int] NOT NULL,[PrecioPromo] [bigint] NULL,[PrecioArt] [bigint] NULL,[CostoArt] [float] NULL,[Cantidad] [int] NULL,[Fecha] [datetime] NULL,[Caja] [int] NULL,CONSTRAINT [PK_DetPromociones] PRIMARY KEY CLUSTERED ([NroFact],[Tpdoc],[CodPromo],[CodArti])) ON [PRIMARY]"
                    Ejecutar_Sql(Sql)
                End If
                Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('FormaPago') AND name = 'activo') BEGIN ALTER TABLE FormaPago ADD activo int NOT NULL default 1 END"
                Ejecutar_Sql(Sql)
                'Agregar Formas de pago para Pago con Tarjeta
                '101 - Transbank
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM FormaPago WHERE descripcion = 'TRANSBANK') BEGIN INSERT INTO FormaPago (codigo,descripcion,seleccionado,Cpago, activo) VALUES (101,'TRANSBANK',0,1,0) END END"
                Ejecutar_Sql(Sql)
                '102 - BCI PAGOS
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM FormaPago WHERE descripcion = 'BCIPAGOS') BEGIN INSERT INTO FormaPago (codigo,descripcion,seleccionado,Cpago, activo) VALUES (102,'BCIPAGOS',0,1,0) END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'PAGO_TARJETA') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('PAGO_TARJETA', '0','" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'TIPO_TARJETA') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('TIPO_TARJETA', '0','" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'BOLETA') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('BOLETA', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'FACTURA') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('FACTURA', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'GUIA') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('GUIA', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'DTE_DEFECTO') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('DTE_DEFECTO', '','" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'TIPO_TIENDA') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('TIPO_TIENDA', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'FACTURA') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('FACTURA', 0,'" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)
                'Crear tabla PagosTarjeta_POS para BCI Pagos
                If not ExisteTabla("PagosTarjeta_POS") Then
                    Sql = "CREATE TABLE [dbo].[PagosTarjeta_POS]([id] [int] NULL,[POS_ID] [varchar](20) NULL,[descripcion] [varchar](50) NULL,[Caja] [int] NULL,[Activa] [int] NULL,CONSTRAINT [const_PagosTarjeta_POS] UNIQUE NONCLUSTERED ([POS_ID] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"
                    Ejecutar_Sql(Sql)
                End If
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'URL_BCIPAGOS') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('URL_BCIPAGOS', '',NULL) END END"
                Ejecutar_Sql(Sql)
                'Crear tabla Pagos_BCIPagos para BCI Pagos
                If not ExisteTabla("Pagos_BCIPagos") Then
                    Sql = "CREATE TABLE [dbo].[Pagos_BCIPagos]([SaleResponseId] [int] IDENTITY(1,1) NOT NULL,[Amount] [money] NULL,[AnswerKey] [nvarchar](255) NULL,[AuthCode] [nvarchar](20) NULL,[AuthDateTime] [datetime] NULL,[AuthHostMsgType] [nvarchar](10) NULL,[AuthHostProcessCode] [nvarchar](10) NULL,[AuthRRN] [nvarchar](20) NULL,[AuthResultCode] [nvarchar](10) NULL,[AuthTicket] [int] NULL,[BranchIdentification] [nvarchar](50) NULL,[CardCategory_ForeignIdentifier] [nvarchar](50) NULL,[CardCategory_Name] [nvarchar](50) NULL,[CardDescription] [nvarchar](50) NULL,[CardHashing] [nvarchar](255) NULL,[CardNumber] [nvarchar](30) NULL,[CardReadMode] [nvarchar](5) NULL,[CardReadModeDescription] [nvarchar](50) NULL,[CardTypeDescription] [nvarchar](5) NULL,[CompanyIdentification] [nvarchar](50) NULL,[CurrencyCode] [int] NULL,[CurrencyDescription] [nvarchar](10) NULL,[CurrencySymbol] [nvarchar](10) NULL,[HostID] [int] NULL,[HostMsgType] [nvarchar](10) NULL,[MerchantCategory_Code] [int] NULL,[MerchantID] [nvarchar](50) NULL,[POSIdentification] [nvarchar](50) NULL,[PaymentMethodDescription] [nvarchar](50) NULL,[PaymentMethodId] [int] NULL,[Plan_Cashback_IsAllowed] [bit] NULL,[Plan_Category] [int] NULL,[Plan_Currency] [int] NULL,[Plan_Deferral_IsAllowed] [bit] NULL,"
	                Sql &= "[Plan_Description] [nvarchar](50) NULL,[Plan_FacilityPayments] [int] NULL,[Plan_FacilityType] [nvarchar](10) NULL,[Plan_ForeignIdentifier] [nvarchar](10) NULL,[Plan_Host_Id] [int] NULL,[Plan_Id] [nvarchar](100) NULL,[Plan_IsDynamic] [bit] NULL,[Plan_Rate] [decimal](10, 2) NULL,[PlanDescription] [nvarchar](50) NULL,[PublicAnswerKey] [nvarchar](255) NULL,[Reference] [nvarchar](50) NULL,[ResponseCode] [int] NULL,[ResponseMessage] [nvarchar](100) NULL,[Sequence] [nvarchar](255) NULL,[SettlementBatchNumber] [int] NULL,[SystemIdentification] [nvarchar](10) NULL,[TaxFinancialCostPercentage] [int] NULL,[TerminalID] [nvarchar](50) NULL,[TerminalTrace] [int] NULL,[TipAmount] [money] NULL,[TransactionAuthenticationType] [nvarchar](5) NULL,[TransactionDescription] [nvarchar](50) NULL,[TransactionFacilityPayments] [int] NULL,[TransactionFacilityType] [nvarchar](10) NULL,[TransactionRequestAmount] [money] NULL,[TransactionResolutionMode] [nvarchar](20) NULL,[TransmitionDateTime] [datetime] NULL,[ValueFacilityPayments] [money] NULL,[NroFact] [bigint] NULL,[Tpdoc] [varchar](3) NULL,[FechaTurno] [date] NULL,[Turno] [int] NULL,[Caja] [int] NULL,[NroTransaccion] [varchar](50) NULL,[TransactionId] [varchar](50) NULL,[IdPOS] [int] NULL,PRIMARY KEY CLUSTERED ([SaleResponseId] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"
                    Ejecutar_Sql(Sql)
                End If
                Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('Pagos_BCIPagos') AND name = 'TransactionId') BEGIN ALTER TABLE Pagos_BCIPagos ADD TransactionId varchar(50) NULL END"
                Ejecutar_Sql(Sql)
                Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('Pagos_BCIPagos') AND name = 'IdPOS') BEGIN ALTER TABLE Pagos_BCIPagos ADD IdPOS int NULL END"
                Ejecutar_Sql(Sql)
                Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('PagosTarjeta_POS') AND name = 'Activa') BEGIN ALTER TABLE PagosTarjeta_POS ADD Activa int NULL END"
                Ejecutar_Sql(Sql)
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM FormaPago WHERE codigo = 103) BEGIN INSERT INTO FormaPago (codigo,descripcion,seleccionado,Cpago, activo) VALUES (103,'MERCADOPAGO',0,1,0) END END"
                Ejecutar_Sql(Sql)
                If Not ExisteTabla("MercadoPago_Operations") Then
                    Sql = "CREATE TABLE [dbo].[MercadoPago_Operations]([ExternalReference] [varchar](64) NOT NULL PRIMARY KEY, [IdempotencyKey] [varchar](100) NULL, [Amount] [int] NOT NULL, [TerminalId] [varchar](100) NULL, [PaymentMethod] [varchar](30) NULL, [ExpirationTime] [varchar](30) NULL, [PrintOnTerminal] [varchar](30) NULL, [TaxCondition] [varchar](40) NULL, [ScreenTime] [varchar](30) NULL, [Description] [varchar](200) NULL, [CancelIdempotencyKey] [varchar](100) NULL, [OrderId] [varchar](100) NULL, [PaymentId] [varchar](100) NULL, [TipAmount] [varchar](30) NULL, [RefundedAmount] [varchar](30) NULL, [RefundIdempotencyKey] [varchar](100) NULL, [RefundRequestedAmount] [int] NULL, [LocalState] [varchar](30) NOT NULL, [RemoteStatus] [varchar](50) NULL, [RemoteStatusDetail] [varchar](100) NULL, [LastError] [varchar](MAX) NULL, [CreatedAt] [varchar](50) NULL, [UpdatedAt] [varchar](50) NULL)"
                    Ejecutar_Sql(Sql)
                End If
                Sql = "BEGIN IF NOT EXISTS (SELECT * FROM configCaja WHERE Parametro = 'TurnoMax') BEGIN INSERT INTO configCaja (Parametro, Variable,Caja) VALUES ('TurnoMax', '3','" & Gl_Caja & "') END END"
                Ejecutar_Sql(Sql)

                If Not ExisteTabla("UnidadMedida") Then
                    Sql = "CREATE TABLE [dbo].[UnidadMedida]([id] [int] NOT NULL,[TipoMedida] [varchar](50) NULL,[Conversion] [int] NULL, CONSTRAINT [PK_UnidadMedida] PRIMARY KEY CLUSTERED (	[id] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY]"
                    Ejecutar_Sql(Sql)
                    Sql = "BEGIN IF NOT EXISTS (SELECT * FROM UnidadMedida WHERE TipoMedida = 'UNI') BEGIN INSERT INTO UnidadMedida (id,TipoMedida, Conversion) VALUES (1,'UNI',1) END END"
                    Ejecutar_Sql(Sql)
                    Sql = "BEGIN IF NOT EXISTS (SELECT * FROM UnidadMedida WHERE TipoMedida = 'KG') BEGIN INSERT INTO UnidadMedida (id,TipoMedida, Conversion) VALUES (2,'KG',1) END END"
                    Ejecutar_Sql(Sql)
                    Sql = "BEGIN IF NOT EXISTS (SELECT * FROM UnidadMedida WHERE TipoMedida = 'GR') BEGIN INSERT INTO UnidadMedida (id,TipoMedida, Conversion) VALUES (3,'GR',1000) END END"
                    Ejecutar_Sql(Sql)
                    Sql = "BEGIN IF NOT EXISTS (SELECT * FROM UnidadMedida WHERE TipoMedida = 'LTR') BEGIN INSERT INTO UnidadMedida (id,TipoMedida, Conversion) VALUES (4,'LTR',1) END END"
                    Ejecutar_Sql(Sql)
                    Sql = "BEGIN IF NOT EXISTS (SELECT * FROM UnidadMedida WHERE TipoMedida = 'ML') BEGIN INSERT INTO UnidadMedida (id,TipoMedida, Conversion) VALUES (5,'ML',1000) END END"
                    Ejecutar_Sql(Sql)
                    Sql = "BEGIN IF NOT EXISTS (SELECT * FROM UnidadMedida WHERE TipoMedida = 'CC') BEGIN INSERT INTO UnidadMedida (id,TipoMedida, Conversion) VALUES (6,'CC',1000) END END"
                    Ejecutar_Sql(Sql)
                End If
            End If
            Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('Articulos') AND name = 'Promocion') BEGIN ALTER TABLE Articulos ADD Promocion int NULL END"
            Ejecutar_Sql(Sql)
            If Not ExisteColumna("solicitante", "tipoDoc") Then
                Sql = "DROP TABLE solicitante;"
                Ejecutar_Sql(Sql)
                Sql = "IF NOT EXISTS (SELECT 1  FROM SYS.COLUMNS WHERE OBJECT_ID = OBJECT_ID('solicitante') AND name = 'tipoDoc') BEGIN CREATE TABLE [dbo].[Solicitante](	[nroFact] [float] NOT NULL,	[Solicitante] [nvarchar](50) NULL,	[rut] [nvarchar](10) NOT NULL,	[div] [nvarchar](1) NULL,[Envase] [nvarchar](50) NULL,[tipoDoc] [nvarchar](3) NOT NULL,	[rutP] [nvarchar](10) NOT NULL,PRIMARY KEY CLUSTERED ([nroFact] ASC,[rut] ASC,[tipoDoc] ASC,[rutP] ASC)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]) ON [PRIMARY] END"
                Ejecutar_Sql(Sql)
            End If

            AsegurarTablaPagosPasarela()
            AsegurarTablaAuditoriaEliminacion()

            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function
    Public Function ExisteColumna(tabla As String, columna As String) As Boolean
        Try
            myConnection.Open()
            Dim sql = $"SELECT {columna} FROM {tabla}"
            Dim cmd As New OdbcCommand(sql, myConnection)
            Dim reader = cmd.ExecuteReader()
            myConnection.Close()
            Return True
        Catch ex As Exception
            myConnection.Close()
            Return False
        End Try
    End Function
    Public Function BuscaBasicos(campo As String, tabla As String, Optional condicion As String = "") As String
        Dim resultado As String = ""
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"SELECT {campo} FROM {tabla} {condicion}"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                While reader.Read()
                    resultado = reader(0).ToString
                End While
                mycon.Close()
            End Using
        Catch ex As Exception
            resultado = ""
        End Try
        Return resultado
    End Function
    Public Function ExisteTabla(tabla As String) As Boolean
        Try
            myConnection.Open()
            Dim sql = $"SELECT * FROM {tabla}"
            Dim cmd As New OdbcCommand(sql, myConnection)
            Dim reader = cmd.ExecuteReader()
            myConnection.Close()
            Return True
        Catch ex As Exception
            myConnection.Close()
            Return False
        End Try
    End Function
    Public Function Ejecutar_Sql(ByRef Sql As String)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim cmd As New OdbcCommand(Sql, mycon)
                cmd.ExecuteNonQuery()
                mycon.Close()
            End Using
            Return True
        Catch ex As Exception
            Return False
        End Try
    End Function



    'GlbIdTransaccionTarjeta
    Public Function BCIPagosID(ByRef ID As String)
        Dim Cadena As String
        Dim RespuestaT As New RespuestaPagosTarjeta
        Try
            Cadena = "select * from Pagos_BCIPagos where SaleResponseId='" & ID & "'"

            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = ""
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then

                    While reader.Read()
                        RespuestaT.CodFunction = reader("SaleResponseId").ToString
                        RespuestaT.Responsecode = reader("Responsecode").ToString
                        RespuestaT.Responsemessage = reader("ResponseMessage").ToString
                        RespuestaT.Success = 1
                        RespuestaT.CommerceCode = 1 ' no existe
                        RespuestaT.TerminalId = reader("TerminalId").ToString
                        RespuestaT.Ticket = reader("AuthTicket").ToString
                        RespuestaT.AuthorizationCode = reader("AuthCode").ToString
                        RespuestaT.Amount = reader("Amount").ToString
                        RespuestaT.SharesNumber = reader("Reference").ToString - 1
                        RespuestaT.SharesAmount = reader("Amount").ToString
                        RespuestaT.Last4Digits = reader("CardNumber").ToString
                        RespuestaT.OperationNumber = reader("Reference").ToString - 1
                        RespuestaT.CardType = reader("PlanDescription").ToString
                        RespuestaT.AccountingDate = reader("TransmitionDateTime").ToString
                        RespuestaT.AccountNumber = 0
                        RespuestaT.CardBrand = reader("CardDescription").ToString
                        RespuestaT.RealDate = reader("AuthDateTime").ToString
                        RespuestaT.EmployeeId = reader("POSIdentification").ToString
                        RespuestaT.Tip = 0
                    End While
                End If
            End Using

            'Obtenemos los datos para llenar el DTE
            Return RespuestaT
        Catch ex As Exception
            RegistrarLog(ex.Message, "ModuleDB", "BCIPagosID")
            Return RespuestaT
        End Try
    End Function

    Public Function BCIPagosDetalle(ByRef Nrodte As Integer,ByRef Tpdoc As Integer)
        Dim Cadena As String
        Dim RespuestaT As New RespuestaPagosTarjeta
        Try
            Cadena = "select * from Pagos_BCIPagos where Nrofact='" & Nrodte & "' and Tpdoc='" & Tpdoc & "'"
            
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = Cadena
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                If reader.HasRows Then
                    
                    While reader.Read()
                        RespuestaT.CodFunction = reader("SaleResponseId").ToString
                        RespuestaT.Responsecode = reader("Responsecode").ToString
                        RespuestaT.Responsemessage = reader("ResponseMessage").ToString
                        RespuestaT.Success = 1
                        RespuestaT.CommerceCode = 1 ' no existe
                        RespuestaT.TerminalId = reader("TerminalId").ToString
                        RespuestaT.Ticket = reader("AuthTicket").ToString
                        RespuestaT.AuthorizationCode = reader("AuthCode").ToString
                        RespuestaT.Amount = reader("Amount").ToString
                        RespuestaT.SharesNumber = reader("Reference").ToString - 1
                        RespuestaT.SharesAmount = reader("Amount").ToString
                        RespuestaT.Last4Digits = reader("CardNumber").ToString
                        RespuestaT.OperationNumber = reader("Reference").ToString - 1
                        RespuestaT.CardType = reader("PlanDescription").ToString
                        RespuestaT.AccountingDate = reader("TransmitionDateTime").ToString
                        RespuestaT.AccountNumber = 0
                        RespuestaT.CardBrand = reader("CardDescription").ToString
                        RespuestaT.RealDate = reader("AuthDateTime").ToString
                        RespuestaT.EmployeeId = reader("POSIdentification").ToString
                        RespuestaT.Tip = 0
                    End While
                End If
            End Using

            'Obtenemos los datos para llenar el DTE
            Return RespuestaT
        Catch ex As Exception
            RegistrarLog(ex.Message, "ModuleDB", "BCIPagosDetalle")
            Return RespuestaT
        End Try
    End Function

    Public Sub AsegurarTablaPagosPasarela()
        Try
            Dim sql As String =
                "IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Pagos_Pasarela') " &
                "BEGIN " &
                "CREATE TABLE [dbo].[Pagos_Pasarela](" &
                "[id] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY, " &
                "[CodFunction] [varchar](50) NULL, " &
                "[Responsecode] [varchar](50) NULL, " &
                "[Responsemessage] [varchar](50) NULL, " &
                "[Success] [varchar](50) NULL, " &
                "[CommerceCode] [varchar](50) NULL, " &
                "[TerminalId] [varchar](50) NULL, " &
                "[Ticket] [varchar](50) NULL, " &
                "[AuthorizationCode] [varchar](50) NULL, " &
                "[Amount] [varchar](50) NULL, " &
                "[SharesNumber] [varchar](50) NULL, " &
                "[SharesAmount] [varchar](50) NULL, " &
                "[Last4Digits] [varchar](50) NULL, " &
                "[OperationNumber] [varchar](50) NULL, " &
                "[CardType] [varchar](50) NULL, " &
                "[AccountingDate] [varchar](50) NULL, " &
                "[AccountNumber] [varchar](50) NULL, " &
                "[CardBrand] [varchar](50) NULL, " &
                "[RealDate] [varchar](50) NULL, " &
                "[EmployeeId] [varchar](50) NULL, " &
                "[Tip] [varchar](50) NULL, " &
                "[NroFact] [int] NULL, " &
                "[Tpdoc] [int] NULL, " &
                "[NroTransaccion] [int] NULL, " &
                "[FechaTurno] [date] NULL, " &
                "[Turno] [int] NULL, " &
                "[Caja] [int] NULL, " &
                "[Origen] [varchar](50) NULL, " &
                "[JSON] [nvarchar](max) NULL" &
                ") END"
            Ejecutar_Sql(sql)
        Catch ex As Exception
            RegistrarLog(ex.Message, "ModuleDB", "AsegurarTablaPagosPasarela")
        End Try
    End Sub

    Public Function MercadoPagoDetalle(ByRef Nrodte As Integer, ByRef Tpdoc As Integer) As RespuestaPagosTarjeta
        Dim RespuestaT As New RespuestaPagosTarjeta
        Try
            AsegurarTablaPagosPasarela()
            Dim sql As String = "SELECT TOP 1 * FROM Pagos_Pasarela WHERE NroFact = ? AND Tpdoc = ? AND Origen = 'MERCADOPAGO' ORDER BY id DESC"

            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.AddWithValue("@NroFact", Nrodte)
                    cmd.Parameters.AddWithValue("@Tpdoc", Tpdoc)
                    Using reader = cmd.ExecuteReader()
                        If reader.Read() Then
                            RespuestaT.CodFunction = If(reader("CodFunction") Is DBNull.Value, "", reader("CodFunction").ToString())
                            RespuestaT.Responsecode = If(reader("Responsecode") Is DBNull.Value, "", reader("Responsecode").ToString())
                            RespuestaT.Responsemessage = If(reader("Responsemessage") Is DBNull.Value, "", reader("Responsemessage").ToString())
                            RespuestaT.Success = If(reader("Success") Is DBNull.Value, "", reader("Success").ToString())
                            RespuestaT.CommerceCode = If(reader("CommerceCode") Is DBNull.Value, "", reader("CommerceCode").ToString())
                            RespuestaT.TerminalId = If(reader("TerminalId") Is DBNull.Value, "", reader("TerminalId").ToString())
                            RespuestaT.Ticket = If(reader("Ticket") Is DBNull.Value, "", reader("Ticket").ToString())
                            RespuestaT.AuthorizationCode = If(reader("AuthorizationCode") Is DBNull.Value, "", reader("AuthorizationCode").ToString())
                            RespuestaT.Amount = If(reader("Amount") Is DBNull.Value, "0", reader("Amount").ToString())
                            RespuestaT.SharesNumber = If(reader("SharesNumber") Is DBNull.Value, "1", reader("SharesNumber").ToString())
                            RespuestaT.SharesAmount = If(reader("SharesAmount") Is DBNull.Value, "0", reader("SharesAmount").ToString())
                            RespuestaT.Last4Digits = If(reader("Last4Digits") Is DBNull.Value, "", reader("Last4Digits").ToString())
                            RespuestaT.OperationNumber = If(reader("OperationNumber") Is DBNull.Value, "", reader("OperationNumber").ToString())
                            RespuestaT.CardType = If(reader("CardType") Is DBNull.Value, "", reader("CardType").ToString())
                            RespuestaT.AccountingDate = If(reader("AccountingDate") Is DBNull.Value, "", reader("AccountingDate").ToString())
                            RespuestaT.AccountNumber = If(reader("AccountNumber") Is DBNull.Value, "", reader("AccountNumber").ToString())
                            RespuestaT.CardBrand = If(reader("CardBrand") Is DBNull.Value, "", reader("CardBrand").ToString())
                            RespuestaT.RealDate = If(reader("RealDate") Is DBNull.Value, "", reader("RealDate").ToString())
                            RespuestaT.EmployeeId = If(reader("EmployeeId") Is DBNull.Value, "", reader("EmployeeId").ToString())
                            RespuestaT.Tip = If(reader("Tip") Is DBNull.Value, "0", reader("Tip").ToString())
                        End If
                    End Using
                End Using
            End Using

            Return RespuestaT
        Catch ex As Exception
            RegistrarLog(ex.Message, "ModuleDB", "MercadoPagoDetalle")
            Return RespuestaT
        End Try
    End Function
    Public Function ActualizarInventario(CodArticulo As String,Cantidad As Double,incrementa As Boolean,Bodega As Integer,tipo As String,Optional CostoVenta As Double = 0,Optional PrecioNeto As Double = 0) As Boolean
        Dim sql As String
        Dim Campos As String = ""
        Dim Fecha As String = ""
        Dim CodDepartamento As Integer
        Dim existeInventario As Boolean = False

        Try
            ' Obtener fecha del inventario del mes
            Using mycon As New OdbcConnection(myStringConnection)
                sql = "SELECT MesA FROM InventarioMes"
                mycon.Open()
                Using cmd As New OdbcCommand(sql, mycon)
                    Using reader As OdbcDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            Fecha = reader("MesA").ToString()
                        Else
                            MessageBox.Show("Por favor definir el inventario del mes")
                            Return False
                        End If
                    End Using
                End Using
            End Using

            ' Validar artículo
            Using mycon As New OdbcConnection(myStringConnection)
                sql = "SELECT ArtComp, CodDepto FROM Articulos WHERE CodArti = ?"
                mycon.Open()
                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.AddWithValue("@CodArti", CodArticulo)
                    Using reader As OdbcDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            If reader("ArtComp").ToString() = "S" Then
                                Return True
                            End If
                            CodDepartamento = Convert.ToInt32(reader("CodDepto"))
                        Else
                            MessageBox.Show("El producto no se encontró en la base de datos")
                            Return False
                        End If
                    End Using
                End Using
            End Using

            ' Validar tipo de movimiento
            If Not {"C", "V", "A", "T"}.Contains(tipo) Then
                MessageBox.Show("Tipo de Movimiento no reconocido")
                Return False
            End If

            ' Verificar existencia en inventario
            Using mycon As New OdbcConnection(myStringConnection)
                sql = "SELECT 1 FROM Inventario WHERE CodArti = ? AND CodBodega = ?"
                mycon.Open()
                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.AddWithValue("@CodArti", CodArticulo)
                    cmd.Parameters.AddWithValue("@Bodega", Bodega)
                    Using reader As OdbcDataReader = cmd.ExecuteReader()
                        existeInventario = reader.Read()
                    End Using
                End Using
            End Using

            ' Construcción de SQL dinámico
            If existeInventario Then
                If incrementa Then
                    Select Case tipo
                        Case "C" : Campos &= " Compra = Compra + " & Str(Cantidad)
                        Case "V" : Campos &= " Venta = Venta + " & Str(Cantidad)
                        Case "T" : Campos &= " Traspasos = Traspasos + " & Str(Cantidad)
                        Case "A" : Campos &= " Ajuste = Ajuste + " & Str(Cantidad)
                    End Select
                Else
                    Select Case tipo
                        Case "C" : Campos &= " Compra = Compra - " & Str(Cantidad)
                        Case "V" : Campos &= " Venta = Venta - " & Str(Cantidad)
                        Case "T" : Campos &= " Traspasos = Traspasos - " & Str(Cantidad)
                        Case "A" : Campos &= " Ajuste = Ajuste - " & Str(Cantidad)
                    End Select
                End If

                If PrecioNeto <> 0 Then Campos &= ", PrecioNeto=" & PrecioNeto
                If CostoVenta <> 0 Then Campos &= ", CostoVenta='" & str(CostoVenta) & "'"

                sql = "UPDATE Inventario SET " & Campos & " WHERE CodArti = ? AND CodBodega = ?"

                Using mycon As New OdbcConnection(myStringConnection)
                    mycon.Open()
                    Using cmd As New OdbcCommand(sql, mycon)
                        cmd.Parameters.AddWithValue("@CodArti", CodArticulo)
                        cmd.Parameters.AddWithValue("@Bodega", Bodega)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

            Else
                sql = "INSERT INTO Inventario(Fecha,CodDepto,CodArti,CodBarra,SInicial,Compra,Venta,Ajuste,Traspasos,CostoVenta,PrecioNeto,MermasAc,Steorico,Sfisico,Mermas,MermaCosto,MermapNeto,CodBodega) " &
                      "VALUES(?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?,?)"

                Using mycon As New OdbcConnection(myStringConnection)
                    mycon.Open()
                    Using cmd As New OdbcCommand(sql, mycon)
                        cmd.Parameters.AddWithValue("@Fecha", Fecha)
                        cmd.Parameters.AddWithValue("@CodDepto", CodDepartamento)
                        cmd.Parameters.AddWithValue("@CodArti", CodArticulo)
                        cmd.Parameters.AddWithValue("@CodBarra", 0)
                        cmd.Parameters.AddWithValue("@SInicial", 0)
                        cmd.Parameters.AddWithValue("@Compra", If(tipo = "C", Cantidad, 0))
                        cmd.Parameters.AddWithValue("@Venta", If(tipo = "V", Cantidad, 0))
                        cmd.Parameters.AddWithValue("@Ajuste", If(tipo = "A", Cantidad, 0))
                        cmd.Parameters.AddWithValue("@Traspasos", If(tipo = "T", Cantidad, 0))
                        cmd.Parameters.AddWithValue("@CostoVenta", If(tipo = "V", CostoVenta, 0))
                        cmd.Parameters.AddWithValue("@PrecioNeto", If(tipo = "V", Math.Round(PrecioNeto,0), 0))
                        cmd.Parameters.AddWithValue("@MermasAc", 0)
                        cmd.Parameters.AddWithValue("@Steorico", 0)
                        cmd.Parameters.AddWithValue("@Sfisico", 0)
                        cmd.Parameters.AddWithValue("@Mermas", 0)
                        cmd.Parameters.AddWithValue("@MermaCosto", 0)
                        cmd.Parameters.AddWithValue("@MermapNeto", 0)
                        cmd.Parameters.AddWithValue("@CodBodega", Bodega)

                        cmd.ExecuteNonQuery()
                    End Using
                End Using
            End If

            Return True


        Catch ex As Exception
            MessageBox.Show("Error " & ex.Message & " en ActualizarInventario")
            RegistrarLog(ex.Message, "ModuleDB", "ActualizarInventario")
            Return False
        End Try
    End Function
    Public Function MontoEscrito(ByRef Monto As Double) As String
        'convertir un monto numerico a su equivalente en letras
        Dim Unidades() As String = {"", "UN", "DOS", "TRES", "CUATRO", "CINCO", "SEIS", "SIETE", "OCHO", "NUEVE"}
        Dim Decenas() As String = {"", "DIEZ", "VEINTE", "TREINTA", "CUARENTA", "CINCUENTA", "SESENTA", "SETENTA", "OCHENTA", "NOVENTA"}
        Dim Centenas() As String = {"", "CIEN", "DOSCIENTOS", "TRESCIENTOS", "CUATROCIENTOS", "QUINIENTOS", "SEISCIENTOS", "SETECIENTOS", "OCHOCIENTOS", "NOVECIENTOS"}
        Dim Resultado As String = ""
        Try
            Dim Entero As Integer = Convert.ToInt32(Math.Floor(Monto))
            Dim DecimalPart As Integer = Convert.ToInt32((Monto - Entero) * 100)
            If Entero = 0 Then
                Resultado = "CERO"
            ElseIf Entero < 10 Then
                Resultado = Unidades(Entero)
            ElseIf Entero < 100 Then
                Resultado = Decenas(Entero \ 10) & If(Entero Mod 10 > 0, " Y " & Unidades(Entero Mod 10), "")
            ElseIf Entero < 1000 Then
                Resultado = Centenas(Entero \ 100) & If(Entero Mod 100 > 0, " " & MontoEscrito(Entero Mod 100), "")
            ElseIf Entero < 1000000 Then
                Resultado = MontoEscrito(Entero \ 1000) & " MIL" & If(Entero Mod 1000 > 0, " " & MontoEscrito(Entero Mod 1000), "")
            ElseIf Entero < 1000000000000 Then
                Resultado = MontoEscrito(Entero \ 1000000) & " MILLONES" & If(Entero Mod 1000000 > 0, " " & MontoEscrito(Entero Mod 1000000), "")
            End If
            If DecimalPart > 0 Then
                Resultado &= " CON " & DecimalPart.ToString("00") & "/100"
            End If
            Return Resultado
        Catch ex As Exception
            RegistrarLog(ex.Message, "ModuleDB", "MontoEscrito")
            MessageBox.Show("Error al convertir monto a letras: " & ex.Message)
            Return ""
        End Try
    End Function

    Public Sub AsegurarTablaAuditoriaEliminacion()
        Try
            Dim sql As String =
                "IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AuditoriaEliminacionItems') " &
                "BEGIN " &
                "CREATE TABLE [dbo].[AuditoriaEliminacionItems] (" &
                "[Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY, " &
                "[FechaHora] DATETIME NOT NULL DEFAULT GETDATE(), " &
                "[FechaTurno] VARCHAR(20) NULL, " &
                "[Turno] INT NULL, " &
                "[Caja] INT NULL, " &
                "[UsuarioCajero] VARCHAR(100) NULL, " &
                "[IdVendedor] INT NULL, " &
                "[NombreVendedor] VARCHAR(150) NULL, " &
                "[Accion] VARCHAR(30) NOT NULL, " &
                "[CodArticulo] VARCHAR(50) NULL, " &
                "[Descripcion] VARCHAR(255) NULL, " &
                "[Cantidad] DECIMAL(18,2) NULL, " &
                "[PrecioUnitario] DECIMAL(18,2) NULL, " &
                "[TotalLinea] DECIMAL(18,2) NULL" &
                ") END"
            Ejecutar_Sql(sql)
        Catch ex As Exception
            RegistrarLog(ex.Message, "ModuleDB", "AsegurarTablaAuditoriaEliminacion")
        End Try
    End Sub

    Public Sub RegistrarAuditoriaEliminacionItem(accion As String, codArticulo As String, descripcion As String, cantidad As Decimal, precioUnitario As Decimal, totalLinea As Decimal, idVendedor As Integer, nombreVendedor As String)
        Try
            AsegurarTablaAuditoriaEliminacion()
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim sql As String = "INSERT INTO AuditoriaEliminacionItems " &
                    "(FechaTurno, Turno, Caja, UsuarioCajero, IdVendedor, NombreVendedor, Accion, CodArticulo, Descripcion, Cantidad, PrecioUnitario, TotalLinea) " &
                    "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)"
                Using cmd As New OdbcCommand(sql, mycon)
                    cmd.Parameters.AddWithValue("@FechaTurno", If(Gl_FechaTurno, ""))
                    cmd.Parameters.AddWithValue("@Turno", Convert.ToInt32(If(IsNumeric(GL_TURNO), GL_TURNO, 1)))
                    cmd.Parameters.AddWithValue("@Caja", Convert.ToInt32(If(IsNumeric(Gl_Caja), Gl_Caja, 1)))
                    cmd.Parameters.AddWithValue("@UsuarioCajero", If(GL_USERNAME, ""))
                    cmd.Parameters.AddWithValue("@IdVendedor", idVendedor)
                    cmd.Parameters.AddWithValue("@NombreVendedor", If(nombreVendedor, ""))
                    cmd.Parameters.AddWithValue("@Accion", If(accion, "ELIMINAR_ITEM"))
                    cmd.Parameters.AddWithValue("@CodArticulo", If(codArticulo, ""))
                    cmd.Parameters.AddWithValue("@Descripcion", If(descripcion, ""))
                    cmd.Parameters.AddWithValue("@Cantidad", cantidad)
                    cmd.Parameters.AddWithValue("@PrecioUnitario", precioUnitario)
                    cmd.Parameters.AddWithValue("@TotalLinea", totalLinea)
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            RegistrarLog(ex.Message, "ModuleDB", "RegistrarAuditoriaEliminacionItem")
        End Try
    End Sub
End Module
