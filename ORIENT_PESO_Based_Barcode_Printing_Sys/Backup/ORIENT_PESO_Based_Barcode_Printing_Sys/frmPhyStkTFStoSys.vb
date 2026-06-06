Imports System.IO
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Public Class frmPhyStkTFStoSys
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con2 As SqlConnection = New SqlConnection(conStr)

    Private Sub pbDownloadDB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbDownloadDB.Click
        Try
            pgbDLD.Value += 10
            pgbDLD.Refresh()
            Try
                Dim qr As String = "select distinct magname from HHT_StockTake"
                Dim com = New SqlCommand(qr, con)
                con.Open()
                Dim rd = com.ExecuteReader
                While rd.Read
                    Try
                        Dim q As String = "update Magzine_Stock set stock='0' where magname='" & rd.GetValue(0) & "'"
                        Dim cm = New SqlCommand(q, con1)
                        con1.Open()
                        cm.ExecuteNonQuery()
                        con1.Close()

                        Dim qs As String = "select L1Barcode from HHT_StockTake where magname='" & rd.GetValue(0) & "'"
                        Dim cs = New SqlCommand(qs, con2)
                        con2.Open()
                        Dim rs = cs.ExecuteReader
                        While rs.Read
                            Dim qe = "update Magzine_Stock set stock='1' where magname='" & rd.GetValue(0) & "' and L1Barcode='" & rs.GetValue(0) & "'"
                            Dim cme = New SqlCommand(qe, con1)
                            con1.Open()
                            cme.ExecuteNonQuery()
                            con1.Close()

                            qe = "update HHT_StockTake set transferFlag='1' where magname='" & rd.GetValue(0) & "' and L1Barcode='" & rs.GetValue(0) & "'"
                            cme = New SqlCommand(qe, con1)
                            con1.Open()
                            cme.ExecuteNonQuery()
                            con1.Close()
                        End While
                        con2.Close()
                    Catch ex As Exception
                        con1.Close()
                        con2.Close()
                    End Try
                End While
                con.Close()
            Catch ex As Exception
                con.Close()
                con1.Close()
                con2.Close()
            End Try

            pgbDLD.Value = 100
            pgbDLD.Refresh()
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Exclamation)
            Exit Sub
        End Try
    End Sub
End Class