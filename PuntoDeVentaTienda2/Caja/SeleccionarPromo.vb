Imports System.Data.Odbc
Imports System.IO
Imports ZXing

Public Class SeleccionarPromo
    Dim path As String = Environment.CurrentDirectory()
    Public AlPromos As New ArrayList()
    Public ProdPromos As String

    Private Sub SeleccionarPromo_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        LoadPromos()
    End Sub

    Public Sub LoadPromos()
        Dim where = ""
        Dim pos = 0

        For Each obj In AlPromos
            where = where & obj
            If pos < AlPromos.Count - 1 Then
                where = where & ","
            End If
            pos = pos + 1
        Next

        Using mycon As New OdbcConnection(myStringConnection)
            Dim sql = $"SELECT * FROM promociones WHERE id IN ({where}) AND activo=1"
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

                    DibujarRbPromociones(reader("id"), reader("nombre"), margen_izq, margen_arriba)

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
            Dim ruta As String = path & "\iconos\NO_EXISTE_ICONO.png"
            ruta = path & "\iconos\PROMOCIONES.png"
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
                .TextAlign = ContentAlignment.MiddleCenter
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
        Dim rb As RadioButton = TryCast(sender, RadioButton)
        If rb Is Nothing Then Exit Sub

        ' Obtener productos de la promo seleccionada
        Dim arrProductos As List(Of String) = ObtenerProductosDesdePromos(rb.Name)
        Dim ListaProductos As New List(Of String)

        ' Limpiar la cadena de promos y dividir
        Dim promosCadena As String = ProdPromos.TrimEnd(";"c)
        Dim promos() As String = promosCadena.Split(New Char() {";"c}, StringSplitOptions.RemoveEmptyEntries)

        ' Crear conjunto de productos ya en promos
        Dim productosEnPromos As New HashSet(Of String)(
            promos.SelectMany(Function(p) p.Split(","c))
        )

        ' Revisar productos en el carrito
        ListaProductos.Add(arrProductos(0))
        For Each idProducto In arrProductos
            If productosEnPromos.Contains(idProducto) Then
                ListaProductos.Add(idProducto)
            End If
        Next

        ' Agregar al carrito
        If ListaProductos.Any() Then
            Hide()
            Caja.PublicAgregarProductosCarrito(ListaProductos)
        End If

        Close()
    End Sub

    'Private Sub CheckPromocion_Clicked(sender As Object, e As EventArgs)
    '    Dim rb As RadioButton = DirectCast(sender, RadioButton)

    '    ' Obtener productos de la promo seleccionada
    '    Dim arrProductos As New ArrayList() 
    '    Dim ListaProductos As New List(Of String)

    '    arrProductos = ObtenerProductosDesdePromos(rb.Name)
    '    ' Limpiar la cadena de promos (quitar último ;)
    '    Dim promosCadena As String = ProdPromos.TrimEnd(";"c)
    '    Dim promos() As String = promosCadena.Split(";"c)

    '    ' Revisar productos en el carrito
    '    For Each idProducto In arrProductos
    '        Dim existeEnPromo As Boolean = False

    '        For Each promo As String In promos
    '            Dim ProductsInPromo() As String = promo.Split(","c)
    '            If ProductsInPromo.Contains(idProducto) Then
    '                existeEnPromo = True
    '                Exit For
    '            End If
    '        Next

    '        ' Si no existe en la promo, lo agregamos
    '        If Not existeEnPromo Then
    '            ListaProductos.Add(idProducto)
    '        End If
    '    Next

    '    Caja.PublicAgregarProductosCarrito(ListaProductos)
    '    Close()
    'End Sub

    'Private Sub CheckPromocion_Clicked(sender As Object, e As EventArgs)
    '    Dim rb As RadioButton = DirectCast(sender, RadioButton)
    '    Dim arrProductos As New ArrayList()
    '    Dim ListaProductos As New ArrayList()
    '    arrProductos = ObtenerProductosDesdePromos(rb.Name)
    '    Console.WriteLine("Productos en la promo seleccionada:" & ProdPromos)
    '    'Revisar en el carrito los productos que ya existen
    '    For Each idProducto In arrProductos
    '        'Revisar los productos de ProdPromos
    '        ProdPromos = ProdPromos.Remove(ProdPromos.Length - 1) ' Quitar el último ';'
    '        ' Dividir la cadena en un array
    '        Dim promos() As String = ProdPromos.Split(";"c)
    '        'Buscar la promocion seleccionada en el array
    '        For Each promo As String In promos
    '            Dim ProductsInPromo() As String = promo.Split(","c)
    '            For Each prod As String In ProductsInPromo
    '                If idProducto = prod Then
    '                    'Si el producto ya existe en el carrito, eliminarlo del array para no agregarlo nuevamente
    '                    ListaProductos.Add(idProducto)
    '                End If
    '            Next
    '        Next
    '    Next
    '    Caja.PublicAgregarProductosCarrito(ListaProductos)
    '    Close()
    'End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Me.Close()
    End Sub

    Private Function ObtenerProductosDesdePromos(idPromocion) As List(Of String)
        Using mycon As New OdbcConnection(myStringConnection)
            Dim myAL As New List(Of String)
            Dim sql = $"SELECT idProducto FROM productos_promociones WHERE idPromocion = '{idPromocion}' order by base asc, idproducto asc"
            mycon.Open()
            Dim cmd As New OdbcCommand(sql, mycon)
            Dim reader = cmd.ExecuteReader
            myAL.Add(idPromocion) 'primera posicion debe ser la promo, las demás para los productos
            While reader.Read
                myAL.Add(reader("idProducto"))
            End While
            Return myAL
        End Using
    End Function
End Class