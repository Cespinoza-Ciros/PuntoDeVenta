Imports System.Data.Odbc
Imports System.IO
Imports System.Text
Imports System.Xml

Public Class ConfirmacionCaf
    Private Sub BtnCargarXML_Click(sender As Object, e As EventArgs) Handles BtnCargarXML.Click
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
            Dim Rut = dataSet.Tables("DA").Rows(0).Item("RE") 'tpdoc
            Dim FechaCaf = dataSet.Tables("DA").Rows(0).Item("FA") 'fechaCaf
            FechaCaf = CType(FechaCaf, Date)
            Dim xmlstring = "<?xml version=""1.0""?>" & xmlValue.ToString

            If Not RutValidate(Rut) Then 'TEMPORAL
                'Rut
                LblRut.Visible = True
                TxtRut.Visible = True
                TxtRut.Text = Rut
                'Td
                LblTipoDocumento.Visible = True
                TxtTd.Visible = True
                TxtTd.Text = getTipoDocumento(Td)
                'Buttons
                BtnCafConfirmar.Visible = True
                BtnCafCancelar.Visible = True

                If IsDuplicated(Td, Desde, Hasta) Then
                    Dim Response = MsgBox("¿Desea sobreescribir la información?", vbYesNoCancel, "Actualización CAF")
                    If Response = vbYes Then
                        UpdateCaf(Td, Desde, Hasta, FechaCaf, xmlstring, Gl_FechaActual, Gl_Sucursal, Gl_Caja)
                    End If
                Else
                    InsertCaf(Td, Desde, Hasta, FechaCaf, xmlstring)
                End If
            Else
                MsgBox("El Rut es incorrecto")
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
        Try
            Dim Sql = $"UPDATE CAF SET fechaCaf='{fechaCaf}', CafXml='{CafXml}', fechaIngreso='{fechaIngreso}', Sucursal='{Sucursal}', Caja={Caja} 
                        WHERE Tpdoc='{Tpdoc}' AND fDesde='{FDesde}' AND fHasta='{FHasta}'"
            myConnection.Open()
            myCommand.CommandText = Sql
            myCommand.ExecuteNonQuery()
            myConnection.Close()
            MsgBox("Actualizado correctamente", vbOK, "Éxito")
        Catch ex As Exception
            MsgBox("Error al intentar sobreescribir.", vbOKOnly, "Error")
        End Try
    End Sub

    Private Function RutValidate(Rut As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim Sql = $"SELECT Rut FROM ParamBasicos WHERE Rut='{Rut}'"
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
                mycon.Close()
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

    Private Sub ConfirmacionCaf_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
    End Sub

    Private Sub BtnCafCancelar_Click(sender As Object, e As EventArgs) Handles BtnCafCancelar.Click
        Close()
    End Sub

    Private Sub BtnCafConfirmar_Click(sender As Object, e As EventArgs) Handles BtnCafConfirmar.Click

    End Sub
End Class