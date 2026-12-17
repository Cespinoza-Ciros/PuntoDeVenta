Imports System.Data.Odbc
Imports System.Reflection
Imports System.Web.Routing
Imports DTEBoxCliente
Imports GenerarTed

Public Class AnulaDTE
    Private Tpdoc As String
    Private NroFact As String    
    Private Rut As String
    Private Item As String
    Private Total As String
    Private DataGrid As DataGridView
    Sub New(ByVal NroDoc As String,ByVal TDocumento As String,ByVal RutEmisor As String,ByRef Item1 As String,ByRef Total1 As String,ByRef Tabla As DataGridView)

        InitializeComponent() 'es necesario que lleve esta linea
        NroFact = NroDoc 
        Tpdoc = TDocumento
        Rut = RutEmisor
        Item = Item1
        Total = Total1
        DataGrid = Tabla
    End Sub
    Private Sub AnulaDTE_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        If Rut <> "" Then
            ObtenerDataCliente(Rut)
            TxtRut.ReadOnly = False
            TxtRazonSocial.ReadOnly = True
            TxtDv.ReadOnly = True
        Else
            TxtRut.ReadOnly = False
            TxtRazonSocial.ReadOnly = False
            TxtDv.ReadOnly = False
        End If
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If TxtRut.Text = "" Then
            MsgBox("Ingrese Rut del Cliente", MsgBoxStyle.Critical, "Validación")
            TxtRut.Focus()
            Exit Sub
        End If
        If TxtRazonSocial.Text = "" Then
            MsgBox("Ingrese Razón Social del Cliente", MsgBoxStyle.Critical, "Validación")
            TxtRazonSocial.Focus()
            Exit Sub
        End If
        If TxtDv.Text = "" Then
            MsgBox("Ingrese Dígito Verificador del Cliente", MsgBoxStyle.Critical, "Validación")
            TxtDv.Focus()
            Exit Sub
        End If
        If TxtFechaEmitida.Value > Date.Now Then
            MsgBox("La Fecha de Emisión no puede ser mayor a la fecha actual", MsgBoxStyle.Critical, "Validación")
            TxtFechaEmitida.Focus()
            Exit Sub
        End If
        'La fecha no puede ser menor a 6 meses
        If TxtFechaEmitida.Value < Date.Now.AddMonths(-6) Then
            MsgBox("La Fecha de Emisión no puede ser menor a 6 meses", MsgBoxStyle.Critical, "Validación")
            TxtFechaEmitida.Focus()
            Exit Sub
        End If

        AnularDTE()
        'Me.Close
    End Sub

    Private Sub ObtenerDataCliente(rut As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql =
                    $"Select Clientes.Rut,Clientes.Dv, UPPER(Clientes.Direccion) As direccion, UPPER(Clientes.RSocial) As rsocial, Clientes.Tipo_V, Clientes.Telefono, 
                    UPPER(Clientes.Giro) AS giro , UPPER(Comunas.nombre) AS comuna, UPPER(Provincias.nombre) AS provincia
                    FROM Clientes  
                    LEFT JOIN Comunas ON Comunas.idComuna = Clientes.id_comuna
                    LEFT JOIN Provincias ON Provincias.idProvincia = Clientes.id_provincia
                    WHERE Rut = '{rut}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                While reader.Read
                    TxtRut.Text = reader("Rut")
                    TxtDv.Text = reader("Dv")
                    TxtRazonSocial.Text = reader("RSocial")
                End While
            Catch ex As Exception
                RegistrarLog(ex.Message, "AnulaDTE", "ObtenerDataCliente")
            End Try
        End Using
    End Sub

    Private Sub TxtRut_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtRut.KeyDown
        If e.KeyCode = Keys.F1 Then
            Dim a As New FactListadoClientes() With {
                    .StartPosition = FormStartPosition.CenterScreen,
                    .TopMost = True
                }
            a.ShowDialog(Me) 
            ObtenerDataCliente(a.LblRut.Text)
        End If
        If e.KeyCode = Keys.Enter Then
             ObtenerDataCliente(TxtRut.Text)
        End If
    End Sub

    Private Function AnularDTE()
        Try
            Dim TipoDoc As String = 61 ' Nota de Credito Electronica
            Dim NroCred As String = ObtenerNroDte(TipoDoc)
            Dim NroDTE As String = NroFact
            Dim Msg As String = ""

            Select Case Tpdoc
                Case "33" ' Factura Electronica
                    Msg = "Se generara una Nota de Credito para Anular esta Factura"
                Case "39" ' Boleta Electronica
                    Msg = "Se generara una Nota de Credito para Anular esta Boleta"
            End Select

            If MsgBox(Msg & vbCrLf & "¿Desea Continuar?", MsgBoxStyle.Question + MsgBoxStyle.YesNo, "Anulación DTE") = MsgBoxResult.No Then
                Return False
            End If
            Dim Rut As String = TxtRut.Text & "-" & TxtDv.Text
            Dim Rsocial As String = TxtRazonSocial.Text

            Dim TED As String = GeneraTED(NroCred,TipoDoc,Rut,Rsocial,Item,Total)

            If TED = "" Then
                MsgBox("Error al generar el TED - No se encuentra TED para este documento", MsgBoxStyle.Critical, "Anulación DTE")
                Return False
            End If
            Dim sql As String = ""
            'Guardar NC
            Select Case Tpdoc
                Case "33" ' Factura Electronica
                    sql = "insert into Enc_Credito select '" & NroCred & "',RutCli,NroFact,Inventario,CPago,'" & TxtFechaEmitida.Text & "','" & TxtFechaEmitida.Text & "'," & IIf((CheckCierre.Checked = True), "CodCajero", "99") & ",Base,Descto,Flete,Recargo,neto,Total,Observ,MEscrito,Nula,FechaPag,isnull(Pagada,0),NroDoc,bncCodigo,Vendedor,CodImp1,MontoImp1,CodImp2,MontoImp2,CodImp3,MontoImp3,CodImp4,MontoImp4,CodImp5,MontoImp5,CodImp6,MontoImp6,61,NSucCli,FEP,IE,Turno,Patente,Tipo_V,Bodega,'" & TED & "',0,0,tpdoc,1,0,Exento,Estacion from EncFactura where NroFact = " & NroDTE & " and tpdoc = " & Tpdoc
                    EjecutarSQL(sql)
                    sql = "insert into Det_Credito select '" & NroCred & "',Item,CodArticulo,CodBarra,Cantidad,Unitario,TotCDesc,[Desc],TotImp,tp,TotBruto,PBruto,fep,IE,61,CodImp,MontoImp,MontoNeto,MontoExento,TasaIva,MontoIva,espromo,idpromo from DetFactura where NroFact = " & NroDTE & " and tpdoc = " & Tpdoc
                    EjecutarSQL(sql)
                    sql = "update configur set nronc='" & NroCred & "'"
                    EjecutarSQL(sql)

                Case "39" ' Boleta Electronica
                    sql = "insert into enc_credito select " & NroCred & ",'" & TxtRut.Text & "',Enc.NroFact,1,CASE WHEN FormaPago = 'CO' THEN 1 ELSE 2 END,'" & TxtFechaEmitida.Text & "','" & TxtFechaEmitida.Text & "'," & IIf((CheckCierre.Checked = True), "Enc.CodCajero", "99") & ", sum(Det.MontoNeto),isnull(Descuento,0),0,0,sum(Det.MontoNeto),sum(Det.TotReal), Observ,'" & MontoEscrito(Total) & "',0,null,0,null,null,Vendedor,CodImp1,sum(Det.MontoIva),CodImp2,MontoImp2,CodImp3,MontoImp3,CodImp4,MontoImp4,CodImp5,MontoImp5,CodImp6,MontoImp6,61,999,0,0,idturno,0,'VEHICULO',Bodega,'" & TED & "',1,1,Enc.tpdoc,1,Enc.CodCajero,sum(Det.MontoExento),Enc.Estacion FROM EncBoleta Enc inner join DetBoleta Det on Det.nrofact = Enc.nrofact and Det.tpdoc=Enc.tpdoc Where Enc.NroFact = " & NroDTE & " and Enc.tpdoc = " & Tpdoc & "  "
                    sql = sql & " group by Enc.Tpdoc,Enc.Nrofact,FormaPago,Enc.CodCajero,Enc.Descuento,Enc.Observ,Enc.Vendedor,Enc.CodImp1,Enc.CodImp2,Enc.CodImp3,Enc.CodImp4,Enc.CodImp5,Enc.CodImp6,Enc.MontoImp2,Enc.MontoImp3,Enc.MontoImp4,Enc.MontoImp5,Enc.MontoImp6,Enc.idturno,Enc.Bodega,Enc.Estacion"
                    EjecutarSQL(sql)
                    
                    sql = "insert into det_credito select " & NroCred & ",item,CodArticulo,D.CodBarra,Cantidad,MontoNeto/Cantidad,MontoNeto, D.[Desc], MontoIva,0,TotReal,TotReal,0,0,61,0,0,MontoNeto,MontoExento,TasaIVA,MontoIva,espromo,idpromo from DetBoleta D where NroFact = " & NroDTE & " and tpdoc = " & Tpdoc
                    EjecutarSQL(sql)
                    sql = "INSERT INTO NC_BoletaElectronica ([NroCred],[tpdoc] ,[nroBoleta],[fechaBoleta])  Values   (" & NroCred & " ,61," & NroDTE & ",'" & TxtFechaEmitida.Text & "')"
                    EjecutarSQL(sql)
                    sql = "update configur set nronc='" & NroCred & "'"
                    EjecutarSQL(sql)

            End Select
            DescontarInventario(NroFact,Tpdoc,NroCred,61)
            Dim a As New ReportFacturacion(NroCred,61) With {
                    .StartPosition = FormStartPosition.CenterScreen,
                    .TopMost = True
                }
            a.Show()
            Me.Close()
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "AnulaDTE", "ObtenerDataCliente")
            Return False
        End Try
    End Function

    Private Sub BtnAnular_Click(sender As Object, e As EventArgs) Handles BtnAnular.Click
        Me.Close
    End Sub
End Class