Imports System.Data.Odbc
Imports System.Data.SqlClient
Imports Microsoft.ReportingServices.Rendering.ExcelRenderer

Public Class ConfigBCIPagos
    Private Sub ConfigBCIPagos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        Limpiar
    End Sub
    Public Function Limpiar()
        Try
            CargarPOS()
            CargarCaja()
            Txt_Url.Text = BuscaBasicos("Parametro","configCaja"," where variable='URL_BCIPAGOS'")
            LblID_POS.Text = ""
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "ConfigBCIPagos", "Limpiar")
            Return False
        End Try
    End Function
    Public Function CargarPOS()
        Try
            Dim Cadena As String
            Dim Valor As String = ""
            Dim Valor2 As String = ""
            Dim Valor3 As String = ""
            Dim Valor4 As String = ""
            Dim Valor5 As String = ""


            Dim dt As New ArrayList
            Dim sqlDataAdapter As New SqlDataAdapter
            Cadena = "Select * from PagosTarjeta_POS"
            myConnection.Open()
            myCommand.CommandText = cadena
            Dim registro = myCommand.ExecuteReader()
            While registro.Read
                If registro(0).ToString <> "" Then
                    Valor = IIf(registro(0).ToString Is DBNull.Value, "", Convert.ToString(registro(0).ToString))
                    Valor2 = IIf(registro(1).ToString Is DBNull.Value, "", Convert.ToString(registro(1).ToString))
                    Valor3 = IIf(registro(2).ToString Is DBNull.Value, "", Convert.ToString(registro(2).ToString))
                    Valor4 = IIf(registro(3).ToString Is DBNull.Value, "", Convert.ToString(registro(3).ToString))
                    Valor5 = IIf(registro(4).ToString Is DBNull.Value, "", Convert.ToString(registro(4).ToString))
                    DataPOS.Rows.Add(Valor, Valor2, Valor3,Valor4,Valor5)
                Else
                    Valor = ""
                End If
            End While
            myConnection.Close()
            
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "ConfigBCIPagos", "CargarPOS")
            myConnection.Close()
            Return ""
        End Try
    End Function
    Public Function CargarCaja()
        Try
            Dim sql As String = "select caja, concat('Caja ',caja) as Nombre from configCaja where caja is not null group by caja"
            myConnection.Open()
            Dim adapter As New OdbcDataAdapter(sql, myConnection)
            Dim ds As New DataSet
            adapter.Fill(ds, "ComboValues")
            Dim dt As New DataTable("Cajas")
            dt = ds.Tables(0)
            With Cajas
                Cajas.DataSource = dt
                .DisplayMember = "Nombre"
                .ValueMember = "caja"
            End With
            myConnection.Close()
            Cajas.SelectedValue = Gl_Caja
            Return True
        Catch ex As Exception
            RegistrarLog(ex.Message, "ConfigBCIPagos", "CargarCaja")
            myConnection.Close()
            Return ""
        End Try
    End Function

    Private Sub BtnEnviar_Click(sender As Object, e As EventArgs) Handles BtnEnviar.Click
        Try
            If Txt_Url.Text = "" Then
                MsgBox("Debe ingresar la URL de BCIPagos")
                Txt_Url.Focus()
                Exit Sub
            End If
            Guardar_ConfigGral("URL_BCIPAGOS",Txt_Url.Text)
            MsgBox("Datos Guardados")
            Limpiar
        Catch ex As Exception
            RegistrarLog(ex.Message, "ConfigBCIPagos", "BtnEnviar_Click")
            MsgBox("Error al guardar datos: " & ex.Message)
        End Try
    End Sub

    Private Sub GuardarPOS_Click(sender As Object, e As EventArgs) Handles GuardarPOS.Click
        Try
            If Txt_POS_ID.Text = "" Then
                MsgBox("Debe ingresar la POS ID")
                Txt_POS_ID.Focus()
                Exit Sub
            End If
            If Txt_Descripcion.Text = "" Then
                MsgBox("Debe ingresar la Descripción")
                Txt_Descripcion.Focus()
                Exit Sub
            End If
            If Cajas.Text = "" Then
                MsgBox("Debe seleccionar la Caja")
                Cajas.Focus()
                Exit Sub
            End If
            Dim Activa As Integer = 1
            If CheckActiva.Checked = False Then
                Activa = 0
            End If
            Guardar_ConfigPOS(LblID_POS.Text,Txt_POS_ID.Text,Txt_Descripcion.Text,Cajas.SelectedValue,Activa)
            MsgBox("Datos Guardados")
            Limpiar
        Catch ex As Exception
            RegistrarLog(ex.Message, "ConfigBCIPagos", "GuardarPOS_Click")
            MsgBox("Error al guardar datos: " & ex.Message)
        End Try
    End Sub
    Sub Guardar_ConfigPOS(ByRef id As String, ByRef POS_ID As String, ByRef Descripcion As String, ByRef Caja As String,ByRef Activa As Integer)
        Dim sqlDataAdapter As New SqlDataAdapter
        Dim Cadena As String = ""
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Try
                    Dim sql As String
                    If id <> "" Then
                        sql = "UPDATE PagosTarjeta_POS SET POS_ID='" & POS_ID & "', Descripcion='" & Descripcion & "', Caja='" & Caja & "', Activa='" & Activa & "' where id = '" & id & "'"
                    Else
                        id = BuscaBasicos("coalesce(MAX(ID),0) + 1 AS ID","PagosTarjeta_POS","")
                        sql = "INSERT INTO PagosTarjeta_POS (id,POS_ID, Descripcion, Caja,Activa) Values ('"
                        sql = sql & "" & id & "','"& "" & POS_ID & "','" & Descripcion & "','" & Caja & "','" & Activa & "')"
                    End If        
                    mycon.Open()
                    Dim cmd As New OdbcCommand(sql, mycon)
                    cmd.ExecuteNonQuery()
                    mycon.Close()
                Catch ex As Exception
                    RegistrarLog(ex.Message, "ConfigBCIPagos", "Guardar_ConfigPOS")
                End Try
            End Using
        Catch oExcep As Exception
            RegistrarLog(oExcep.Message, "ConfigBCIPagos 2", "Guardar_ConfigPOS")
        End Try
    End Sub
    Sub Guardar_ConfigGral(ByRef Parametro As String, ByRef variable As String)
        Dim sqlDataAdapter As New SqlDataAdapter
        Dim Cadena As String = ""
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Try
                    Dim sql As String = "SELECT * FROM configCaja where variable = '" & variable & "'"
                    mycon.Open()
                    Dim cmd As New OdbcCommand(sql, mycon)
                    Dim count = CInt(cmd.ExecuteScalar())

                    If count > 0 Then
                        'MsgBox("Update")
                        Cadena = "UPDATE configCaja SET Parametro='" & Parametro & "' where variable = '" & variable & "'"
                    Else
                        Cadena = "INSERT INTO configCaja (Parametro, variable, CAJA) Values ('"
                        Cadena = Cadena & "" & Parametro & "','" & variable & "',NULL)"
                    End If
                    Ejecutar_Sql(Cadena)
                    mycon.Close()
                Catch ex As Exception
                    RegistrarLog(ex.Message, "ConfigBCIPagos", "Guardar_ConfigPOS")
                End Try
            End Using
        Catch oExcep As Exception
            RegistrarLog(oExcep.Message, "ConfigBCIPagos 2", "Guardar_ConfigPOS")
        End Try
    End Sub
    Private Sub DataPOS_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataPOS.CellDoubleClick
        Try
            
            LblID_POS.Text = DataPOS.Item(0, DataPOS.CurrentRow.Index).Value
            Txt_POS_ID.Text = DataPOS.Item(1, DataPOS.CurrentRow.Index).Value
            Txt_Descripcion.Text = DataPOS.Item(2, DataPOS.CurrentRow.Index).Value
            Cajas.SelectedValue = DataPOS.Item(3, DataPOS.CurrentRow.Index).Value
            Dim valor = DataPOS.Item(4, DataPOS.CurrentRow.Index).Value
            If Not IsDBNull(valor) AndAlso IsNumeric(valor) Then
                CheckActiva.Checked = (Convert.ToInt32(valor) = 1)
            Else
                CheckActiva.Checked = False
            End If
        Catch ex As Exception
            RegistrarLog(ex.Message, "ConfigBCIPagos ", "DataPOS_CellContentClick")
        End Try
    End Sub
End Class