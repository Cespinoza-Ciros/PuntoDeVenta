Imports System.ComponentModel.Design
Imports System.Data.Odbc
Imports System.Data.SqlTypes
Imports System.IO
Imports System.Linq.Expressions
Imports System.Text
Imports System.Xml
Imports DTEBoxCliente

Public Class AsignacionFolios
    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub AsignacionFolios_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        Me.CenterToScreen()
        FillFields()
        SwitchTextBoxes(False)
    End Sub

    Private Sub BtnFoliosAut_Click(sender As Object, e As EventArgs) Handles BtnFoliosAut.Click
        AsignacionFoliosConfiguracion.ShowDialog()
    End Sub

    Private Sub SwitchTextBoxes(Enable As Boolean)
        For Each myTxtBox As Control In Me.GroupBox1.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        For Each myTxtBox As Control In Me.GroupBox2.Controls.OfType(Of TextBox)()
            myTxtBox.Enabled = Enable
        Next
        BtnGuardar.Visible = Enable
        BtnCancelar.Visible = Enable
    End Sub

    Private Sub BtnEditar_Click(sender As Object, e As EventArgs) Handles BtnEditar.Click
        SwitchTextBoxes(True)
    End Sub

    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        FillFields()
        SwitchTextBoxes(False)
    End Sub

    Private Function FillFields()
        Dim Sql = "SELECT * FROM CONFIGUR"
        Try
            myConnection.Open()
            myCommand.CommandText = Sql
            Dim Row = myCommand.ExecuteReader()
            If Row.HasRows Then
                While Row.Read()
                    'rango folios desde - hasta
                    If Not IsDBNull(Row("Folio_Factura_Hast")) Then
                        TxtRangFacturas.Text = Row("Folio_Factura_Hast")
                    End If
                    TxtRangFacturasEx.Text = Row("Folio_FacturaExenta_Hast")
                    If Not IsDBNull(Row("Folio_FacturaExenta_Hast")) Then
                        TxtRangBoletasHasta.Text = Row("Folio_FacturaExenta_Hast")
                    End If
                    If Not IsDBNull(Row("Folio_Guias_Hast")) Then
                        TxtRangGuiaDespacho.Text = Row("Folio_Guias_Hast")
                    End If
                    If Not IsDBNull(Row("Folio_ND_Hast")) Then
                        TxtRangNotasDebito.Text = Row("Folio_ND_Hast")
                    End If
                    If Not IsDBNull(Row("Folio_NC_Hast")) Then
                        TxtRangNotasCredito.Text = Row("Folio_NC_Hast")
                    End If
                    If Not IsDBNull(Row("BoletaAfectahasta")) Then
                        TxtRangBoletasHasta.Text = Row("BoletaAfectahasta")
                    End If
                    If Not IsDBNull(Row("BoletaExentahasta")) Then
                        TxtBoletasExHasta.Text = Row("BoletaExentahasta")
                    End If
                    'inicio folios
                    If Not IsDBNull(Row("NroFac")) Then
                        TxtIniFacturas.Text = Row("NroFac")
                    End If
                    If Not IsDBNull(Row("NroFacExenta")) Then
                        TxtIniFacturasEx.Text = Row("NroFacExenta")
                    End If
                    If Not IsDBNull(Row("NroGuia")) Then
                        TxtIniGDespacho.Text = Row("NroGuia")
                    End If
                    If Not IsDBNull(Row("NroNd")) Then
                        TxtIniNotasDebito.Text = Row("NroNd")
                    End If
                    If Not IsDBNull(Row("NroNc")) Then
                        TxtIniNotasCreditos.Text = Row("NroNc")
                    End If
                    If Not IsDBNull(Row("BoletaAfecta")) Then
                        TxtIniBoletasAfecta.Text = Row("BoletaAfecta")
                    End If
                    If Not IsDBNull(Row("BoletaExenta")) Then
                        TxtIniBoletasExenta.Text = Row("BoletaExenta")
                    End If
                End While
            Else
                Return False
            End If
            myConnection.Close()
            Return True
        Catch ex As Exception
            myConnection.Close()
            Return False
        End Try
    End Function

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        Dim update = UpdateConfigur()
        If update = True Then
            MsgBox("Cambios guardados exitosamente.", vbOKOnly, "Guardado")
        Else
            MsgBox("Error al intentar guardar los cambios.", vbOKOnly, "Error")
        End If
        SwitchTextBoxes(False)
        FillFields()
    End Sub

    Private Function UpdateConfigur()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = SqlUpdate
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private ReadOnly Property SqlSearch()
        Get
            Dim Sql = $"SELECT * FROM CONFIGUR"
            Return Sql
        End Get
    End Property

    Private ReadOnly Property SqlUpdate
        Get
            Return $"UPDATE CONFIGUR SET 
                Folio_Factura_Hast = '{TxtRangFacturas.Text}',
                Folio_FacturaExenta_Hast = '{TxtRangBoletasHasta.Text}',
                Folio_Guias_Hast = '{TxtRangGuiaDespacho.Text}',
                Folio_ND_Hast = '{TxtRangNotasDebito.Text}',
                Folio_NC_Hast = '{TxtRangNotasCredito.Text}',
                BoletaAfectahasta = '{TxtRangBoletasHasta.Text}',
                BoletaExentahasta = '{TxtBoletasExHasta.Text}',
                NroFac = '{TxtIniFacturas.Text}',
                NroFacExenta = '{TxtIniFacturasEx.Text}',
                NroGuia = '{TxtIniGDespacho.Text}',
                NroNd = '{TxtIniNotasDebito.Text}',
                NroNc = '{TxtIniNotasCreditos.Text}',
                BoletaAfecta = '{TxtIniBoletasAfecta.Text}',
                BoletaExenta = '{TxtIniBoletasExenta.Text}'"
        End Get
    End Property

    Private Function ValidateMandatoryFields() 'Desarrollo pendiente
        Return True
    End Function

    Private Sub BtnActualizarCAF_Click(sender As Object, e As EventArgs) Handles BtnActualizarCAF.Click
        Dim myStream As Stream = Nothing
        OfdUpdateCAF.Filter = "xml files (*.xml)|*.xml"
        OfdUpdateCAF.ShowDialog()
        Try
            myStream = OfdUpdateCAF.OpenFile()
            If (myStream IsNot Nothing) Then
                ' Insert code to read the stream here.
                LoadXML()
            End If
        Catch Ex As Exception
            MessageBox.Show("Error al intentar actualizar CAF")
        Finally
            ' Check this again, since we need to make sure we didn't throw an exception on open.
            If (myStream IsNot Nothing) Then
                myStream.Close()
            End If
        End Try
    End Sub

    Private Sub LoadXML()
        Try
            Dim xmlValue As XElement
            Using oReader = New StreamReader(OfdUpdateCAF.FileName, Encoding.GetEncoding("ISO-8859-1"))
                xmlValue = XElement.Load(oReader)
            End Using
            Dim xml As XmlReader
            xml = xmlValue.CreateReader
            Dim dataSet As New DataSet
            dataSet.ReadXml(xml)
            Dim Desde = dataSet.Tables("RNG").Rows(0).Item("D") 'fDesde
            Dim Hasta = dataSet.Tables("RNG").Rows(0).Item("H") 'fHasta
            Dim Td = dataSet.Tables("DA").Rows(0).Item("TD") 'tpdoc
            Dim Rut = dataSet.Tables("DA").Rows(0).Item("RE") 'rut
            Dim FechaCaf = dataSet.Tables("DA").Rows(0).Item("FA") 'fechaCaf
            FechaCaf = CType(FechaCaf, Date)
            Dim xmlstring = "<?xml version=""1.0""?>" & xmlValue.ToString
            Dim Exito = False

            If RutValidate(Rut) Then
                If IsDuplicated(Td, Desde, Hasta) Then
                    Dim Response = MsgBox("¿Desea sobreescribir la información?", vbYesNoCancel, "Actualización CAF")
                    If Response = vbYes Then
                        UpdateCaf(Td, Desde, Hasta, FechaCaf, xmlstring, Gl_FechaActual, Gl_Sucursal, Gl_Caja)
                        Exito = True
                    End If
                Else
                    InsertCaf(Td, Desde, Hasta, FechaCaf, xmlstring)
                    Exito = True
                End If
                If Exito Then
                    UpdateConfigur(Td, Hasta, Desde)
                    If GetProveedor() = 4 Then
                        SendAPI()
                        MsgBox("Enviando por API")
                    End If
                    FillFields()
                    MsgBox("Operación realizada exitosamente.", vbOKOnly, "Operación exitosa")
                End If
            Else
                MsgBox("El Rut es incorrecto. Debe coincidir con el RUT registrado en el sistema.")
            End If
        Catch ex As Exception
            myConnection.Close()
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Function IsDuplicated(Tpdoc As String, FDesde As String, FHasta As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT * FROM CAF WHERE tpdoc='{Tpdoc}' AND fDesde='{FDesde}' AND fHasta='{FHasta}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(Sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Return True
                End If
                Return False
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub UpdateCaf(Tpdoc As String, FDesde As String, FHasta As String, fechaCaf As String, CafXml As String, fechaIngreso As String, Sucursal As String, Caja As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"UPDATE CAF SET fechaCaf='{fechaCaf}', CafXml='{CafXml}', fechaIngreso='{fechaIngreso}', Sucursal='{Sucursal}', Caja={Caja} 
                        WHERE Tpdoc='{Tpdoc}' AND fDesde='{FDesde}' AND fHasta='{FHasta}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(Sql, mycon)
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                MsgBox("Error al intentar sobreescribir.", vbOKOnly, "Error")
            End Try
        End Using
    End Sub

    Private Function RutValidate(Rut As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT * FROM ParamBasicos WHERE CONCAT(Rut,'-',Dv) = '{Rut}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(Sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Return True
                End If
                Return False
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function

    Private Sub InsertCaf(Td As String, Desde As String, Hasta As String, FechaCaf As String, xmlstring As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"INSERT INTO CAF (tpdoc, fDesde, fHasta, fechaCaf, CafXml, fechaIngreso, Sucursal, Caja) 
                    VALUES('{Td}','{Desde}','{Hasta}','{FechaCaf}','{xmlstring}','{Gl_FechaActual}','{Gl_Sucursal}',{Gl_Caja})"
                mycon.Open()
                Dim cmd As New OdbcCommand(Sql, mycon)
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                MsgBox("Error al intentar ingresar este registro.")
            End Try
        End Using
    End Sub

    Private Function getTipoDocumento(Id As String)
        Select Case Id
            Case "33"
                Return "Factura Electrónica"
            Case "34"
                Return "Factura Exenta Electrónica"
            Case "39"
                Return "Boleta Electrónica"
            Case "41"
                Return "Boleta Exenta Electrónica"
            Case "52"
                Return "Guía Despacho Electrónica"
            Case "56"
                Return "Nota Debido Electrónica"
            Case "61"
                Return "Nota Crédito Electrónica"
        End Select
        Return ""
    End Function

    Private Sub UpdateConfigur(Td As String, ParamHasta As Integer, ParamDesde As Integer)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim StrConcat As String = ""
                Select Case Td
                    Case 33
                        StrConcat = $"Folio_Factura_Hast = {ParamHasta}"
                    Case 34
                        StrConcat = $"Folio_FacturaExenta_Hast = {ParamHasta}"
                    Case 52
                        StrConcat = $"Folio_Guias_Hast = {ParamHasta}"
                    Case 39
                        StrConcat = $"BoletaAfectahasta = {ParamHasta}"
                    Case 41
                        StrConcat = $"BoletaExentahasta = {ParamHasta}"
                    Case 56
                        StrConcat = $"Folio_ND_Hast = {ParamHasta}"
                    Case 61
                        StrConcat = $"Folio_NC_Hast = {ParamHasta}"
                    Case Else
                        Exit Select
                End Select

                Dim Sql = $"UPDATE CONFIGUR SET {StrConcat}"
                mycon.Open()
                Dim cmd As New OdbcCommand(Sql, mycon)
                cmd.ExecuteNonQuery()
            Catch ex As Exception
                MsgBox("Error al intentar sobreescribir.", vbOKOnly, "Error")
            End Try
        End Using
    End Sub

    Private Function GetProveedor()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = "SELECT Variable FROM ConfigCaja WHERE Parametro = 'proveedor' AND Caja='1'"
                mycon.Open()
                Dim cmd As New OdbcCommand(Sql, mycon)
                Dim reader = cmd.ExecuteReader()
                While reader.Read()
                    Return reader("Variable")
                End While
            Catch ex As Exception
            End Try
            Return ""
        End Using
    End Function

    Private Sub SendAPI()
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim ApiUrl As String = ""
                Dim ApiAuth As String = ""
                Dim Send As String = ""

                Dim Sql = "SELECT Variable, Parametro FROM PAM_Config WHERE Variable IN ('ApiUrl','ApiAuth')"
                mycon.Open()
                Dim cmd As New OdbcCommand(Sql, mycon)
                Dim reader = cmd.ExecuteReader()
                While reader.Read()
                    ApiUrl = If(reader("Variable") = "apiURL", reader("Parametro"), "")
                    ApiAuth = If(reader("Variable") = "apiAuth", reader("Parametro"), "")
                End While
                MsgBox(ApiUrl & " - " & ApiAuth)

                If GL_Environment = "DEV" Then
                    Send = DTEBoxCliente.Ambiente.Homologacion ' Para envios reales, cambiar a Produccion
                ElseIf GL_Environment = "PROD" Then
                    Send = DTEBoxCliente.Ambiente.Produccion ' Para envios reales, cambiar a Produccion
                End If

                Dim servicio As DTEBoxCliente.Servicio
                servicio = New DTEBoxCliente.Servicio(ApiUrl, ApiAuth)
                Dim resultado As DTEBoxCliente.ResultadoServicio
                resultado = servicio.EnviarCAF(Send, OfdUpdateCAF.FileName)
                If resultado.Estado = "0" Then
                Else
                    MsgBox("Error al enviar por API: " & resultado.Descripcion)
                End If
            Catch ex As Exception
            End Try
        End Using
    End Sub
End Class
