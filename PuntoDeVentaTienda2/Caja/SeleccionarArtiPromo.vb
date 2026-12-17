
Imports System.Data.Odbc
Imports System.IO

Public Class SeleccionarArtiPromo
    Dim path As String = Environment.CurrentDirectory()
    Public Articulos As New List(Of String)
    Sub New(ByVal ArticulosPromos As List(Of String))
        InitializeComponent() 'es necesario que lleve esta linea
        Articulos = ArticulosPromos
    End Sub

    Private Sub SeleccionarArtiPromo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        LblSeleccionado.Text = ""
        LoadPromos()
    End Sub
    Public Sub LoadPromos()
        Dim where = ""
        Dim pos = 0

        For Each obj In Articulos
            where = where & obj
            If pos < Articulos.Count - 1 Then
                where = where & ","
            End If
            pos = pos + 1
        Next

        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM articulos WHERE codarti IN ({where}) AND C10='S'"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader

            If reader.HasRows Then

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

                    DibujarRbPromociones(reader("codarti"), reader("descripcion"), margen_izq, margen_arriba)

                    If posicion_columna = productos_por_fila Then
                        margen_arriba = margen_arriba + 110
                        margen_izq = 0
                        posicion_columna = 0
                    End If
                End While
            End If
        End Using

    End Sub
    Private Sub DibujarRbPromociones(index, nombre, M_Izq, M_Arriba)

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
            Dim CodDepto As String = BuscaBasicos("CodDepto", "Articulos", " WHERE CodArti =" & index)
            Dim espromo As String = BuscaBasicos("espromo", "Articulos", " WHERE CodArti =" & index)
            Dim Img As String = BuscaBasicos("ruta_imagen", "DEPARTAMENTOS d left join iconos i on d.Imagen = i.id", "  WHERE CodDepto =" & CodDepto)
            Dim ruta As String = path & "\iconos\" & Img
            If File.Exists(ruta) Then
            Else
                If espromo Then
                    ruta = path & "\iconos\PROMOCIONES.png"
                Else
                    ruta = path & "\iconos\NO_EXISTE_ICONO.png"
                End If
            End If
            Dim checK As New RadioButton
            With checK
                .Width = 140
                .Height = 100
                .Font = New Font("Arial", 9, FontStyle.Bold)
                .Text = nombre
                .ForeColor = Color.White
                .Image = Caja.RedimensionarImagen(ruta, 70, 70)
                .ImageAlign = ContentAlignment.TopCenter
                .TextAlign = ContentAlignment.BottomCenter
                .ForeColor = Color.White
                .BackColor = Color.Teal
                .Name = index 'Ésta es la clave de la solución: le damos un nombre distintivo a cada checkbox para luego poder identificar sus propiedades
                .Location = New Point(Margen_Izq, ESP)
                .Visible = True
#Disable Warning BC42025 ' Acceso del miembro compartido, el miembro de constante, el miembro de enumeración o el tipo anidado a través de una instancia
                .BackgroundImageLayout = BackgroundImageLayout.Stretch
#Enable Warning BC42025 ' Acceso del miembro compartido, el miembro de constante, el miembro de enumeración o el tipo anidado a través de una instancia
                .Appearance = Appearance.Button
            End With
            AddHandler checK.Click, AddressOf CheckPromocion_Clicked
            Panel1.Controls.Add(checK)
            checK.BringToFront() 'Indispensable para que se vea el checkbox
            I = I + 1
            Dim Tooltip2 As New ToolTip
            Tooltip2.SetToolTip(checK, nombre)
        Catch ex As Exception
        End Try

    End Sub
    Private Sub CheckPromocion_Clicked(sender As Object, e As EventArgs)
        Dim rb As RadioButton = DirectCast(sender, RadioButton)
        LblSeleccionado.Text = rb.Name
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub
End Class