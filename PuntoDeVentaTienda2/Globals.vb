Imports System.Data.Odbc

Public Module Globals
    Private _gl_Sucursal As String = ""
    
    Public xmldata = "./Conf_API.xml"
    Public Gl_Caja As String = GetConfigValues("CAJA")
    Public Gl_FechaActual = Date.Today.ToString("dd/MM/yyyy")
    Public Gl_FECHAYHORAACTUAL = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")
    Public Gl_FechaTurno As String = ""
    Public GL_Environment = "DEV"
    Private _gl_CODEMPRESA As String = ""
    Private _gl_CODSISTEMA As String = ""
    Public Gl_PRECIOBRUTO As String = GetConfigValues("PRECIOBRUTO")
    Public Gl_LISTASPRECIO As String = GetConfigValues("LISTASPRECIO")
    Public Gl_LISTASPREDEFECTO As String = GetConfigValues("LISTASPREDEFECTO")
    Public GL_ADMIN As Integer = 0
    Public GL_LOGGED As Boolean = False
    Public GL_USERNAME As String = ""
    Public GL_IDAPERTURACAJA As Integer
    Public GL_TURNO As Integer
    Public GL_APERTURACAJAAUTO
    Public GL_ARQUEOCAJA = 0
    Public GL_CAJAABIERTA = False

    Public GL_ENVIOSPORLOTEBOLETAS = GetConfigValues("ENVIOSPORLOTEBOLETAS")
    Public GL_ENVIOSPORLOTEFACTURAS = GetConfigValues("ENVIOSPORLOTEFACTURAS")
    Public INTERVALOENVIOSAPI = GetConfigValues("INTERVALOENVIOSAPI")
    Public GL_BOLFILTRONRODOC = GetConfigValues("BOLFILTRONRODOC")
    Public GL_BOLNRODOCDESDE = GetConfigValues("BOLNRODOCDESDE")
    Public GL_BOLNRODOCHASTA = GetConfigValues("BOLNRODOCHASTA")
    Public GL_FILTROFECHA = GetConfigValues("FILTROFECHA")
    Public GL_FECHADESDE = GetConfigValues("FECHADESDE")
    Public GL_FECHAHASTA = GetConfigValues("FECHAHASTA")
    Public GL_FACFILTRONRODOC = GetConfigValues("FACFILTRONRODOC")
    Public GL_FACNRODOCDESDE = GetConfigValues("FACNRODOCDESDE")
    Public GL_FACNRODOCHASTA = GetConfigValues("FACNRODOCHASTA")

    Public GL_PagosTarjeta As Integer = 0
    Public GL_TipoPagoTarjeta As Integer = 0
    Public GlbIdTransaccionTarjeta As String = ""

    Public GL_TurnoMaximo As Integer = 3 'número máximo de turnos en el día
    Public Function GetConfigValues(field As String)
        Dim Xml As String = System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, xmldata)
        Dim xRoot As XElement = XDocument.Load(Xml).Root
        Try
            For Each xEle As XElement In xRoot.Elements(field)
                Dim data = CType(xEle, String)
                Return data
            Next xEle
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Return False
    End Function

    Public Function GetConfigBD(field As String)
        Try
            Dim Data As String = BuscaBasicos("variable", "configCaja", " where parametro='" & field & "' and caja='" & Gl_Caja & "'")
            Return Data
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
        Return False
    End Function

    Public Property Gl_Sucursal As String
        Get
            Return _gl_Sucursal
        End Get
        Set(value As String)
            _gl_Sucursal = value
        End Set
    End Property

    Public Property Gl_CODEMPRESA As String
        Get
            Return _gl_CODEMPRESA
        End Get
        Set(value As String)
            _gl_CODEMPRESA = value
        End Set
    End Property

    Public Property Gl_CODSISTEMA As String
        Get
            Return _gl_CODSISTEMA
        End Get
        Set(value As String)
            _gl_CODSISTEMA = value
        End Set
    End Property

    Public Sub LoadConfig()
        Dim sql = "SELECT * FROM CONFIGUR"
        Try
            myConnection.Open()
            myCommand.CommandText = sql
            Dim reader = myCommand.ExecuteReader()
            If reader.HasRows Then
                While reader.Read()
                    Gl_Sucursal = reader("Sucursal")
                    'Gl_Caja = reader("Caja")
                    GL_ARQUEOCAJA = reader("CierreTurno")
                End While
            End If
            myConnection.Close()
        Catch ex As Exception
            myConnection.Close()
        End Try
    End Sub

    Public Sub LoadConfigCaja()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = "SELECT Variable, Parametro FROM ConfigCaja"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    While reader.Read()
                        Select Case reader("Parametro")
                            Case "cod_empresa"
                                Gl_CODEMPRESA = reader("Variable")
                            Case "cod_sistema"
                                Gl_CODSISTEMA = reader("Variable")
                            Case "PAGO_TARJETA"
                                GL_PagosTarjeta = reader("Variable")
                            Case "TIPO_TARJETA"
                                GL_TipoPagoTarjeta = reader("Variable")
                        End Select
                    End While
                Else
                    MsgBox("No se encontró información de configuración de caja", vbCritical, "Error")
                End If
            Catch ex As Exception

            End Try
        End Using
    End Sub

    Public Function NumeroEscrito(value As Double)
        Dim num2Text As String
        value = Math.Truncate(value)
        If value = 0 Then
            num2Text = "CERO"
        ElseIf value = 1 Then
            num2Text = "UNO"
        ElseIf value = 2 Then
            num2Text = "DOS"
        ElseIf value = 3 Then
            num2Text = "TRES"
        ElseIf value = 4 Then
            num2Text = "CUATRO"
        ElseIf value = 5 Then
            num2Text = "CINCO"
        ElseIf value = 6 Then
            num2Text = "SEIS"
        ElseIf value = 7 Then
            num2Text = "SIETE"
        ElseIf value = 8 Then
            num2Text = "OCHO"
        ElseIf value = 9 Then
            num2Text = "NUEVE"
        ElseIf value = 10 Then
            num2Text = "DIEZ"
        ElseIf value = 11 Then
            num2Text = "ONCE"
        ElseIf value = 12 Then
            num2Text = "DOCE"
        ElseIf value = 13 Then
            num2Text = "TRECE"
        ElseIf value = 14 Then
            num2Text = "CATORCE"
        ElseIf value = 15 Then
            num2Text = "QUINCE"
        ElseIf value < 20 Then
            num2Text = "DIECI " & NumeroEscrito(value - 10)
        ElseIf value = 20 Then
            num2Text = "VEINTE"
        ElseIf value < 30 Then
            num2Text = "VEINTI" & NumeroEscrito(value - 20)
        ElseIf value = 30 Then
            num2Text = "TREINTA"
        ElseIf value = 40 Then
            num2Text = "CUARENTA"
        ElseIf value = 50 Then
            num2Text = "CINCUENTA"
        ElseIf value = 60 Then
            num2Text = "SESENTA"
        ElseIf value = 70 Then
            num2Text = "SETENTA"
        ElseIf value = 80 Then
            num2Text = "OCHENTA"
        ElseIf value = 90 Then
            num2Text = "NOVENTA"
        ElseIf value < 100 Then
            num2Text = NumeroEscrito(Math.Truncate(value / 10) * 10) & " Y " & NumeroEscrito(value Mod 10)
        ElseIf value = 100 Then
            num2Text = "CIEN"
        ElseIf value < 200 Then
            num2Text = "CIENTO " & NumeroEscrito(value - 100)
        ElseIf value = 200 Or value = 300 Or value = 400 Or value = 600 Or value = 800 Then
            num2Text = NumeroEscrito(Math.Truncate(value / 100)) + "CIENTOS"
        ElseIf value = 500 Then
            num2Text = "QUINIENTOS"
        ElseIf value = 700 Then
            num2Text = "SETECIENTOS"
        ElseIf value = 900 Then
            num2Text = "NOVECIENTOS"
        ElseIf value < 1000 Then
            num2Text = NumeroEscrito(Math.Truncate(value / 100) * 100) + " " + NumeroEscrito(value Mod 100)
        ElseIf value = 1000 Then
            num2Text = "MIL"
        ElseIf value < 2000 Then
            num2Text = "MIL " & NumeroEscrito(value Mod 1000)
        ElseIf value < 1000000 Then
            num2Text = NumeroEscrito(Math.Truncate(value / 1000)) + " MIL"
            If ((value Mod 1000) > 0) Then
                num2Text = num2Text + " " + NumeroEscrito(value Mod 1000)
            End If
        ElseIf value = 1000000 Then
            num2Text = "UN MILLÓN"
        ElseIf value < 2000000 Then
            num2Text = "UN MILLÓN " & NumeroEscrito(value Mod 1000000)
        ElseIf value < 1000000000000 Then
            num2Text = NumeroEscrito(Math.Truncate(value / 1000000)) + " MILLONES "
            If ((value - Math.Truncate(value / 1000000) * 1000000) > 0) Then
                num2Text = num2Text + " " + NumeroEscrito(value - Math.Truncate(value / 1000000) * 1000000)
            End If
        ElseIf value = 1000000000000 Then
            num2Text = "UN BILLÓN"
        Else
            num2Text = ""
        End If
        Return num2Text
    End Function

    'obtener el último id registrado
    Public Function GetLastId(TableName As String)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"SELECT IDENT_CURRENT('{TableName}') AS ID"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    Return reader("ID")
                End While
                Return ""
            End Using
        Catch ex As Exception
            Return ""
        End Try
    End Function

    Public Sub RegistrarLog(mensaje, documento, funcion)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                mensaje = Replace(mensaje, "'", "''")
                Dim sql = ""
                sql += "INSERT INTO LogErrors(mensaje, sucursal, caja, documento, funcion) "
                sql += $"VALUES('{mensaje}', '{Gl_Sucursal}', {Gl_Caja}, '{documento}', '{funcion}') "
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            'Crear tabla
            Using mycon As New OdbcConnection(myStringConnection)
                Dim Sql As String = "CREATE TABLE [dbo].[LogErrors](
	                [id] [int] IDENTITY(1,1) NOT NULL,
	                [mensaje] [text] NULL,
	                [timestamp] [datetime] NOT NULL,
	                [sucursal] [varchar](50) NOT NULL,
	                [caja] [int] NOT NULL,
	                [documento] [varchar](30) NOT NULL,
	                [funcion] [varchar](100) NULL,
                PRIMARY KEY CLUSTERED 
                (
	                [id] ASC
                )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
                ) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Sql = "ALTER TABLE [dbo].[LogErrors] ADD  DEFAULT (getdate()) FOR [timestamp]"
                cmd = New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
            End Using
        End Try
        
    End Sub

    Public Function GetValorTurno(value)
        Select Case value
            Case "UNO"
                Return 1
            Case "DOS"
                Return 2
            Case "TRES"
                Return 3
            Case Else
                Return 0
        End Select
    End Function

    Public Function SQL_CONVERT(value) 'formatea fechas para registrarlas de forma segura a la BD
        Return $"CONVERT(datetime, '{value}', 120)"
    End Function

    Public Function Dgv(Num) 'obtiene digito verificador del rut
        ' Digito verificador
        Dim M As Integer
        Dim S As Integer
        M = 0
        S = 1
        Do While Num > 0
            Dim digit As Integer
            digit = Num Mod 10
            S = (S + digit * (9 - M Mod 6)) Mod 11
            M += 1
            Num = Int(Num / 10)
        Loop
        If S <> 0 Then
            Dgv = S - 1
        Else
            Dgv = "k"
        End If
        Return Dgv
    End Function
End Module