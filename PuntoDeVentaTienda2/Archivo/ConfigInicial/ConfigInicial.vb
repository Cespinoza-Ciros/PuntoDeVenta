Imports System.Data.Odbc

Public Class ConfigInicial

    Private Sub ConfigInicial_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        CenterToScreen()
        GetTipoTiendas()
        GetConfig()
        If FormMain.ConfigInicialSeteada = True Then
            BtnCancelar.Enabled = True
        Else
            BtnCancelar.Enabled = False
        End If
    End Sub
    Private Sub GetConfig()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT * FROM configCaja where Caja='" & Gl_Caja & "'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    Select Case reader("parametro")
                        Case "BOLETA"
                            ChkDocPermitidoBoleta.Checked = IIf(reader("Variable") = 1, True, False)
                        Case "FACTURA"
                            ChkDocPermitidoFactura.Checked = IIf(reader("Variable") = 1, True, False)
                        Case "GUIA"
                            ChkDocPermitidoGDespacho.Checked = IIf(reader("Variable") = 1, True, False)
                        Case "DTE_DEFECTO"
                            RdbBoleta.Checked = IIf(reader("Variable") = "B", True, False)
                            RdbFactura.Checked = IIf(reader("Variable") = "F", True, False)
                            RdbGuiaDespacho.Checked = IIf(reader("Variable") = "G", True, False)
                        Case "TIPO_TIENDA"
                            CmbTipoTienda.SelectedIndex = reader("Variable")
                        Case "CLAVE_CAJERO"
                            ChkClaveCajero.Checked = IIf(reader("Variable") = 1, True, False)
                        Case "APERTURA_CAJA"
                            ChkHabilitarAperturaCaja.Checked = IIf(reader("Variable") = 1, True, False)
                        Case "CONSULTA_PRECIO"
                            ChkHabilitarConsultaPrecio.Checked = IIf(reader("Variable") = 1, True, False)
                        Case "CONSULTA_STOCK"
                            ChkHabilitarConsultaStock.Checked = IIf(reader("Variable") = 1, True, False)
                        Case "TIPO_TARJETA"
                            If IsNumeric(reader("Variable")) Then
                                Dim idx As Integer = Convert.ToInt32(reader("Variable"))
                                If idx >= 0 AndAlso idx < CmbTipoTarjeta.Items.Count Then
                                    CmbTipoTarjeta.SelectedIndex = idx
                                End If
                            End If
                        Case "PAGO_TARJETA"
                            ChckPagoTarjeta.Checked = IIf(reader("Variable") = 1, True, False)
                    End Select
                End While
            End Using
        Catch ex As Exception
            RegistrarLog("Error al intentar ejecutar consulta SQL " & ex.Message, "ConfigInicial", "GetConfig")
        End Try
    End Sub
    Private Sub BtnCancelar_Click(sender As Object, e As EventArgs) Handles BtnCancelar.Click
        Close()
    End Sub

    Private Sub GetTipoTiendas()
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT * FROM tipoTienda WHERE Activa = 1"
                mycon.Open()
                Dim dt As New DataTable
                Dim adapter As New OdbcDataAdapter(sql, mycon)
                adapter.Fill(dt)
                CmbTipoTienda.ValueMember = "id"
                CmbTipoTienda.DisplayMember = "nombre"
                CmbTipoTienda.DataSource = dt
                CmbTipoTienda.SelectedIndex = -1
            End Using
            CmbTipoTienda.SelectedIndex = 0
        Catch ex As Exception

        End Try
    End Sub

    Private Sub BtnGuardar_Click(sender As Object, e As EventArgs) Handles BtnGuardar.Click
        If ValidarCamposObligatorios() = False Then
            MsgBox("Faltan campos obligatorios", vbOKOnly, "Configuración Inicial")
            Exit Sub
        End If
        If Not ChkDocPermitidoBoleta.Checked AndAlso Not ChkDocPermitidoFactura.Checked AndAlso Not ChkDocPermitidoGDespacho.Checked Then
            MsgBox("Debe habilitar al menos un tipo de documento (Boleta, Factura o Guía de Despacho).", vbExclamation, "Configuración Inicial")
            Exit Sub
        End If
        If (RdbBoleta.Checked AndAlso Not ChkDocPermitidoBoleta.Checked) OrElse
           (RdbFactura.Checked AndAlso Not ChkDocPermitidoFactura.Checked) OrElse
           (RdbGuiaDespacho.Checked AndAlso Not ChkDocPermitidoGDespacho.Checked) OrElse
           (Not RdbBoleta.Checked AndAlso Not RdbFactura.Checked AndAlso Not RdbGuiaDespacho.Checked) Then
            If ChkDocPermitidoBoleta.Checked Then
                RdbBoleta.Checked = True
            ElseIf ChkDocPermitidoFactura.Checked Then
                RdbFactura.Checked = True
            Else
                RdbGuiaDespacho.Checked = True
            End If
        End If
        Dim activo As Integer
        activo = IIf(ChkDocPermitidoBoleta.Checked, 1, 0)
        SetConfig("BOLETA", activo)
        activo = IIf(ChkDocPermitidoFactura.Checked, 1, 0)
        SetConfig("FACTURA", activo)
        activo = IIf(ChkDocPermitidoGDespacho.Checked, 1, 0)
        SetConfig("GUIA", activo)
        If RdbBoleta.Checked Then
            SetConfig("DTE_DEFECTO", "B")
        ElseIf RdbFactura.Checked Then
            SetConfig("DTE_DEFECTO", "F")
        ElseIf RdbGuiaDespacho.Checked Then
            SetConfig("DTE_DEFECTO", "G")
        End If
        activo = IIf(CmbTipoTienda.SelectedIndex, 1, 0)
        SetConfig("TIPO_TIENDA", activo)
        activo = IIf(ChckPagoTarjeta.Checked, 1, 0)
        SetConfig("PAGO_TARJETA", activo)
        SetConfig("TIPO_TARJETA", CmbTipoTarjeta.SelectedIndex)
        If CmbTipoTarjeta.SelectedIndex = 3 Then
            Ejecutar_Sql("UPDATE FormaPago SET activo = 1 WHERE codigo = 103; UPDATE FormaPago SET activo = 0 WHERE codigo = 102;")
        ElseIf CmbTipoTarjeta.SelectedIndex = 2 Then
            Ejecutar_Sql("UPDATE FormaPago SET activo = 1 WHERE codigo = 102; UPDATE FormaPago SET activo = 0 WHERE codigo = 103;")
        End If

        activo = IIf(ChkClaveCajero.Checked, 1, 0)
        SetConfig("CLAVE_CAJERO", activo)
        activo = IIf(ChkHabilitarAperturaCaja.Checked, 1, 0)
        SetConfig("APERTURA_CAJA", activo)
        activo = IIf(ChkHabilitarConsultaPrecio.Checked, 1, 0)
        SetConfig("CONSULTA_PRECIO", activo)
        activo = IIf(ChkHabilitarConsultaStock.Checked, 1, 0)
        SetConfig("CONSULTA_STOCK", activo)


        MsgBox("Configuración guardada con éxito", vbOKOnly, "Configuración Inicial")
        FormMain.ValidarConfigInicial()
        Close()
    End Sub

    Public Function ValidarCamposObligatorios()
        If CmbTipoTienda.SelectedIndex = -1 Then
            Return False
        Else
            Return True
        End If
    End Function
    Private Sub SetConfig(parametro, activo)
        Try
            Dim paramStr As String = Convert.ToString(parametro)
            Dim valStr As String = Convert.ToString(activo)
            Dim cajaStr As String = Convert.ToString(Gl_Caja)
            Using mycon As New OdbcConnection(myStringConnection)
                mycon.Open()
                Dim existe As Integer = 0
                Using cmdChk As New OdbcCommand("SELECT COUNT(*) FROM configCaja WHERE parametro = ? AND Caja = ?", mycon)
                    cmdChk.Parameters.AddWithValue("@p1", paramStr)
                    cmdChk.Parameters.AddWithValue("@p2", cajaStr)
                    existe = Convert.ToInt32(cmdChk.ExecuteScalar())
                End Using

                If existe > 0 Then
                    Using cmdUpd As New OdbcCommand("UPDATE configCaja SET Variable = ? WHERE parametro = ? AND Caja = ?", mycon)
                        cmdUpd.Parameters.AddWithValue("@p1", valStr)
                        cmdUpd.Parameters.AddWithValue("@p2", paramStr)
                        cmdUpd.Parameters.AddWithValue("@p3", cajaStr)
                        cmdUpd.ExecuteNonQuery()
                    End Using
                Else
                    Using cmdIns As New OdbcCommand("INSERT INTO configCaja (parametro, Variable, Caja) VALUES (?, ?, ?)", mycon)
                        cmdIns.Parameters.AddWithValue("@p1", paramStr)
                        cmdIns.Parameters.AddWithValue("@p2", valStr)
                        cmdIns.Parameters.AddWithValue("@p3", cajaStr)
                        cmdIns.ExecuteNonQuery()
                    End Using
                End If
            End Using
        Catch ex As Exception
            RegistrarLog("Error al intentar ejecutar consulta SQL: " & ex.Message, "configCaja", "SetConfig")
        End Try
    End Sub

    Private Sub ChckPagoTarjeta_CheckedChanged(sender As Object, e As EventArgs) Handles ChckPagoTarjeta.CheckedChanged
        If ChckPagoTarjeta.Checked Then
            CmbTipoTarjeta.Enabled = True
        Else
            CmbTipoTarjeta.Enabled = False
        End If
    End Sub

    Private Sub CmbTipoTarjeta_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CmbTipoTarjeta.SelectedIndexChanged
        If CmbTipoTarjeta.Text = "BCIPAGOS" Then
            BtnBCI.Visible = True
            BtnMercadoPago.Visible = False
        ElseIf CmbTipoTarjeta.Text = "MERCADOPAGO" Then
            BtnBCI.Visible = False
            BtnMercadoPago.Visible = True
        Else
            BtnBCI.Visible = False
            BtnMercadoPago.Visible = False
        End If
    End Sub

    Private Sub BtnBCI_Click(sender As Object, e As EventArgs) Handles BtnBCI.Click
        Dim result As DialogResult
        Using form = New Windows.Forms.Form() With {.TopMost = True}
            ' MessageBox.Show(form, resxSet.GetString("Titulo_009"), "Out of focus")
            Dim Nombreform As New ConfigBCIPagos()
            ' Dim Nombreform As New Alerta()
            result = Nombreform.ShowDialog(Me)
        End Using
    End Sub

    Private Sub BtnMercadoPago_Click(sender As Object, e As EventArgs) Handles BtnMercadoPago.Click
        Dim f As New ConfigMercadoPago()
        f.ShowDialog(Me)
    End Sub
End Class