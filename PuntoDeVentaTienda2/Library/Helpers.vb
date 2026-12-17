Imports System.Data.Odbc

Module Helpers
    Public Function GetDigitoRut(rut As String)
        Dim largo, mult, suma, dv, resto As Integer
        Dim dvstr As String = ""

        largo = Len(Trim(rut))
        suma = 0
        mult = 2
        For j = largo To 1 Step -1
            If mult = 8 Then mult = 2
            suma = suma + Val(Mid(rut, j, 1)) * mult
            mult = mult + 1
        Next j

        resto = suma Mod 11
        dv = 11 - resto

        If dv = 11 Then dvstr = 0
        If dv = 10 Then dvstr = "K"
        If dv <> 11 And dv <> 10 Then dvstr = CStr(dv)
        GetDigitoRut = dvstr
    End Function

    Public Sub SoloNumerico(e)
        If Char.IsDigit(e.KeyChar) Then
            e.Handled = False
        ElseIf Char.IsControl(e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If
    End Sub

    Public Function GetTasaByCod(Codigo As String)
        Using mycon As New OdbcConnection(myStringConnection)
            Try
                Dim sql = $"Select tasa FROM Impuesto WHERE Codigo='{Codigo}'"
                mycon.Open()
                Dim cmd As New OdbcCommand(sql, mycon)
                Dim reader = cmd.ExecuteReader()
                If reader.HasRows Then
                    Return reader("tasa")
                Else
                    Return False
                End If
            Catch ex As Exception
                Return False
            End Try
        End Using
    End Function
End Module
