Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.IO
Imports System.Configuration
Imports Microsoft.Office.Interop.Excel
Imports Microsoft.Office.Interop

Public Class frmupload_client

    Dim app As New AppSettingsReader()

    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim conStr1 As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)


    Dim con5 As SqlConnection = New SqlConnection(conStr)

    Private Sub pbGenrateDB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbGenrateDB.Click
        If MsgBox("Are you sure ? Do you want to Generate the data ???", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then


            Dim data As String = ""

            'Dim q As String = "select L1,L2,L3 from barcodedata where mfgdt='" & dtpTransferDt.Text & "' and L1<>'-' "
            'Dim com As SqlCommand = New SqlCommand(q, con)
            'con.Open()
            'Dim rd = com.ExecuteReader
            'While rd.Read
            '    Dim L1_BAR As String = rd.GetValue(0).ToString.Trim
            '    Dim L2_BAR As String = rd.GetValue(1).ToString.Trim
            '    Dim L3_BAR As String = rd.GetValue(2).ToString.Trim
            '    Data += L1_BAR & "," & L2_BAR & "," & L3_BAR & vbCrLf
            'End While
            'con.Close()

            Dim q As String = "select L1,L2,L3 from barcodedata where mfgdt='" & dtpTransferDt.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd = com.ExecuteReader
            While rd.Read
                Dim L1_BAR As String = rd.GetValue(0).ToString.Trim
                Dim L2_BAR As String = rd.GetValue(1).ToString.Trim
                Dim L3_BAR As String = rd.GetValue(2).ToString.Trim
                data += L1_BAR & "," & L2_BAR & "," & L3_BAR & vbCrLf
            End While
            con.Close()


            Dim otrim() As Char = {vbCr, vbLf}
            data = data.TrimEnd(otrim)

            If File.Exists("D:\data.csv") Then
                My.Computer.FileSystem.DeleteFile("D:\data.csv")
            End If


            Dim path As String = "D:/"
                Dim wr As New IO.StreamWriter(path & "data.csv")
                wr.Write(data)
                wr.Close()

                Try
                Dim q1 As String = "update L1barcodegeneration set checkflag='2' where checkflag='1'"
                Dim com2 As SqlCommand = New SqlCommand(q1, con1)
                    con1.Open()
                    com2.ExecuteNonQuery()
                    con1.Close()
                Catch ex As Exception
                    con1.Close()
                End Try


                MsgBox("Files successfully Generated", MsgBoxStyle.Information)

                pgbDLD.Value = 0

            End If
    End Sub

    Private Sub releaseObject(ByVal obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub
End Class