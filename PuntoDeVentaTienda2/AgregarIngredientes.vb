Public Class AgregarIngredientes
    Dim CodArti As String
    Dim Descripcion As String
    Dim TipoMed As String
    Dim Cantidad As Double
    Sub New(ByVal Cod As String,ByVal Desc As String,ByVal Tipo As String,ByRef Cant As Double)
        InitializeComponent() 'es necesario que lleve esta linea
        CodArti = Cod 
        Descripcion = Desc
        TipoMed = Tipo
        Cantidad = Cant
    End Sub
    Private Sub AgregarIngredientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        LblCodArti.Text = CodArti
        LblDescripcion.Text = Descripcion
        LblTipoMed.Text = TipoMed
        TxtCantidad.Text = Cantidad
    End Sub

    Private Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        DialogResult = Windows.Forms.DialogResult.OK
    End Sub
End Class