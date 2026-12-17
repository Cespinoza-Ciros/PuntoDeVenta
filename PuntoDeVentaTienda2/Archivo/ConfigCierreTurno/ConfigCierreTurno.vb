Imports System.Data.Odbc
Imports System.Windows.Forms

Public Class ConfigCierreTurno

    Private Sub ConfigCierreTurno_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme(Me)
        Label1.Text = $"Secciones a imprimir en el cierre de turno (Caja {Gl_Caja})."
        CenterToParent()
        GetConfig()
    End Sub

    Private Sub GetConfig()
        ChkInfVentasPorAtendedor.Checked = False
        ChkInfVentasDeptoPorAtendedor.Checked = False
        ChkInfVentasPorDepartamento.Checked = False
        ChkInfInfTotalPorDescuento.Checked = False
        ChkInformeVentasPorDoc.Checked = False
        ChkInformeVentasPorFormaPago.Checked = False
        ChkOmitirSinMovimiento.Checked = True

        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = "SELECT * FROM configCaja where Caja='" & Gl_Caja & "'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader
                While reader.Read
                    Dim activo As Boolean = (reader("Variable").ToString().Trim() = "1")
                    Select Case reader("parametro").ToString()
                        Case "INFORME_VENTAS_POR_ATENDEDORES"
                            ChkInfVentasPorAtendedor.Checked = activo
                        Case "INFORME_VENTAS_DEPTO_POR_ATENDEDOR"
                            ChkInfVentasDeptoPorAtendedor.Checked = activo
                        Case "INFORME_VENTAS_POR_DEPARTAMENTO"
                            ChkInfVentasPorDepartamento.Checked = activo
                        Case "INFORME_TOTAL_DESCUENTOS"
                            ChkInfInfTotalPorDescuento.Checked = activo
                        Case "INFORME_VENTAS_POR_DOCUMENTOS"
                            ChkInformeVentasPorDoc.Checked = activo
                        Case "INFORME_VENTAS_POR_FORMAPAGO"
                            ChkInformeVentasPorFormaPago.Checked = activo
                        Case "INFORME_OMITIR_SIN_MOVIMIENTO"
                            ChkOmitirSinMovimiento.Checked = activo
                    End Select
                End While
            End Using
        Catch ex As Exception
            RegistrarLog("Error al intentar ejecutar consulta SQL", "ConfigCierreTurno", "GetConfig")
        End Try
    End Sub

    Private Sub BtnCerrar_Click(sender As Object, e As EventArgs) Handles BtnCerrar.Click
        Close()
    End Sub

    Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
        SetConfig("INFORME_VENTAS_POR_ATENDEDORES", If(ChkInfVentasPorAtendedor.Checked, 1, 0))
        SetConfig("INFORME_VENTAS_DEPTO_POR_ATENDEDOR", If(ChkInfVentasDeptoPorAtendedor.Checked, 1, 0))
        SetConfig("INFORME_VENTAS_POR_DEPARTAMENTO", If(ChkInfVentasPorDepartamento.Checked, 1, 0))
        SetConfig("INFORME_TOTAL_DESCUENTOS", If(ChkInfInfTotalPorDescuento.Checked, 1, 0))
        SetConfig("INFORME_VENTAS_POR_DOCUMENTOS", If(ChkInformeVentasPorDoc.Checked, 1, 0))
        SetConfig("INFORME_VENTAS_POR_FORMAPAGO", If(ChkInformeVentasPorFormaPago.Checked, 1, 0))
        SetConfig("INFORME_OMITIR_SIN_MOVIMIENTO", If(ChkOmitirSinMovimiento.Checked, 1, 0))
        MsgBox("Configuración guardada exitosamente", vbInformation Or vbOKOnly, "Sistema Punto de Venta")
        Me.DialogResult = DialogResult.OK
        Close()
    End Sub

    Private Sub SetConfig(parametro, activo)
        Try
            Using mycon As New OdbcConnection(myStringConnection)
                Dim sql = $"IF EXISTS (SELECT 1 FROM configCaja WHERE Parametro = '{parametro}' AND Caja = '{Gl_Caja}') " &
                          $"UPDATE configCaja SET Variable = {activo} WHERE Parametro = '{parametro}' AND Caja = '{Gl_Caja}' " &
                          $"ELSE INSERT INTO configCaja (Parametro, Variable, Caja) VALUES ('{parametro}', {activo}, '{Gl_Caja}')"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            RegistrarLog("Error al intentar ejecutar consulta SQL", "configCaja", "SetConfig")
        End Try
    End Sub
End Class
