Imports System.Data.Odbc
Imports System.IO

Public Class Vendedores
    Dim VendedorSeleccionado As String
    Sub New(ByVal Vendedor As String)
        InitializeComponent() 'es necesario que lleve esta linea
        VendedorSeleccionado = Vendedor 
    End Sub
    Private Sub Vendedores_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        Vendedores()
    End Sub

    Private Function Vendedores()
        Try
            Dim ESP As Integer = 20 'Espacio entre CheckBoxs
            Dim Inicial As Integer = 10
            Dim I As Integer = 0
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT v.Vendedor AS id, v.Nombre AS nombre FROM AperturasCaja ac " &
                      "LEFT JOIN AperturasCajasAtendedores aca ON aca.idApertura = ac.id " &
                      "LEFT JOIN Vendedor v ON v.Vendedor = aca.idAtendedores " &
                      "WHERE ac.fecha = ? and ac.Turno= ? group by v.Vendedor,v.Nombre"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.Parameters.AddWithValue("@fecha", Gl_FechaTurno)
                cmd.Parameters.AddWithValue("@Turno", GL_TURNO)
                Dim reader = cmd.ExecuteReader
                Dim seleccionado As Boolean = False
                GrupoVendedores.Controls.Clear()
                While reader.Read
                    If (I > 4) Then
                        I = 0
                        Inicial = 10
                        ESP = ESP + 100
                    End If
                    seleccionado = False
                    If VendedorSeleccionado = reader("id") Then
                        seleccionado = True
                    End If
                    DibujarBtn(reader("id"), reader("nombre"), seleccionado,Inicial,ESP)
                    Inicial = Inicial + 195
                    I = I + 1
                End While
            End Using
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "ObtenerAtendedoresDesdeApertura")
            Return False
        End Try
    End Function
    Private Sub DibujarBtn(id As String, nombre As String,seleccionado As Boolean,x As Integer,y As Integer)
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
            Dim BackColor As Color
            If seleccionado Then
                BackColor = Color.Gray
            Else
                BackColor = Color.Teal
            End If
            Dim checK As New RadioButton
            With checK
                .Width = 140
                .Height = 130
                .Font = New Font("Arial", 9, FontStyle.Bold)
                .Text = nombre
                .ForeColor = Color.White
                .TextAlign = ContentAlignment.MiddleCenter
                .BackColor = BackColor
                .Name = id 'Ésta es la clave de la solución: le damos un nombre distintivo a cada checkbox para luego poder identificar sus propiedades
                .Location = New Point(x, y)
                .Visible = True
#Disable Warning BC42025 ' Acceso del miembro compartido, el miembro de constante, el miembro de enumeración o el tipo anidado a través de una instancia
                .BackgroundImageLayout = BackgroundImageLayout.Stretch
#Enable Warning BC42025 ' Acceso del miembro compartido, el miembro de constante, el miembro de enumeración o el tipo anidado a través de una instancia
                .Appearance = Appearance.Button
            End With
            AddHandler checK.Click, AddressOf CheckBtn_Clicked
            GrupoVendedores.Controls.Add(checK)
            checK.BringToFront() 'Indispensable para que se vea el checkbox
            I = I + 1
            Dim Tooltip2 As New ToolTip
            Tooltip2.SetToolTip(checK, nombre)
        Catch ex As Exception
            RegistrarLog(ex.Message, "Caja", "DibujarBtn")
        End Try
    End Sub
    Private Sub CheckBtn_Clicked(sender As Object, e As EventArgs)
        Dim rb As RadioButton = DirectCast(sender, RadioButton)
        LblCodVendedor.Text = rb.Name
        LblVendedor.Text = rb.Text
        rb.BackColor = Color.Gray
        DialogResult = DialogResult.OK
    End Sub
End Class