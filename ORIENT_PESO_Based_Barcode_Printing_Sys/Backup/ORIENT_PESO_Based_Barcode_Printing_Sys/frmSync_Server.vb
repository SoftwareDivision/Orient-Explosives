Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.IO
Imports System.Configuration
Imports Microsoft.Office.Interop.Excel
Imports Microsoft.Office.Interop


Public Class frmdown_client

    Dim app As New AppSettingsReader()
    'Dim path As String = app.GetValue("FILEGEN", GetType(String))
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim conStr1 As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)

    Private Sub pbGenrateDB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbGenrateDB.Click
        If MsgBox("Are you sure ? Do you want to Generate the data ???", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then

            Dim ds As New DataSet

            Try

                Dim q As String = "select flag from LockL3 where plantname='SLURRY'"
                Dim com1 As SqlCommand = New SqlCommand(q, con)
                con.Open()
                Dim rd1 = com1.ExecuteReader
                If rd1.Read Then

                    If rd1.GetValue(0) = "N" Then

                        Try
                            Dim q1 As String = "select max(srno),pcode,mcode,brandname,brandID,productSize,psizeCode,GenYear,quarter,L1Netwt,L1Netunit,noofL2,noofL3  from L1BarcodeGeneration where mfgdt='" & Date.Now.Date & "' and plantname='SLURRY' group by brandID,psizeCode,productSize,pcode,mcode,brandname,GenYear,quarter,L1Netwt,L1Netunit,noofL2,noofL3 order by brandid"

                            Dim com2 As SqlCommand = New SqlCommand(q1, con1)
                            con1.Open()
                            Dim da As New SqlDataAdapter(com2)
                            da.Fill(ds, "L1BarcodeGenration")
                            con1.Close()
                        Catch ex As Exception
                            con1.Close()
                        End Try



                        Try
                            Dim q1 As String = "select max(srno),plantname,pcode,mcode from L2BarcodeGeneration group by plantname,pcode,mcode"
                            Dim com2 As SqlCommand = New SqlCommand(q1, con1)
                            con1.Open()
                            Dim da As New SqlDataAdapter(com2)
                            da.Fill(ds, "L2BarcodeGenration")
                            con1.Close()
                        Catch ex As Exception
                            con1.Close()
                        End Try



                        Try
                            Dim q1 As String = "select MAX(srno),plantname,pcode,mcode from L3BarcodeGeneration group by plantname,pcode,mcode"
                            Dim com2 As SqlCommand = New SqlCommand(q1, con1)
                            con1.Open()
                            Dim da As New SqlDataAdapter(com2)
                            da.Fill(ds, "L3BarcodeGenration")
                            con1.Close()
                        Catch ex As Exception
                            con1.Close()
                        End Try


                        pgbDLD.Value = 20


                        Dim xlApp As Microsoft.Office.Interop.Excel.Application
                        Dim xlWorkBook As Microsoft.Office.Interop.Excel.Workbook
                        Dim xlWorkSheet As Microsoft.Office.Interop.Excel.Worksheet
                        Dim misValue As Object = System.Reflection.Missing.Value
                        Dim i As Integer
                        Dim j As Integer

                        'xlApp = New Microsoft.Office.Interop.Excel.Global
                        'xlApp = New Microsoft.Office.Interop.Excel.ApplicationClass()
                        xlApp = New Application()
                        xlWorkBook = xlApp.Workbooks.Add(misValue)
                        xlWorkSheet = xlWorkBook.Sheets("sheet1")

                        xlWorkSheet.Cells.NumberFormat = "@"

                        For i = 0 To ds.Tables(0).Rows.Count - 1
                            For j = 0 To ds.Tables(0).Columns.Count - 1
                                xlWorkSheet.Cells(i + 1, j + 1).NumberFormat = "@"
                                xlWorkSheet.Cells(i + 1, j + 1) = ds.Tables(0).Rows(i).Item(j)
                            Next
                        Next


                        pgbDLD.Value = 40


                        xlWorkSheet = xlWorkBook.Sheets("sheet2")

                        For i = 0 To ds.Tables(1).Rows.Count - 1
                            For j = 0 To ds.Tables(1).Columns.Count - 1
                                xlWorkSheet.Cells(i + 1, j + 1).NumberFormat = "@"
                                xlWorkSheet.Cells(i + 1, j + 1) = ds.Tables(1).Rows(i).Item(j)
                            Next
                        Next

                        pgbDLD.Value = 60

                        xlWorkSheet = xlWorkBook.Sheets("sheet3")

                        For i = 0 To ds.Tables(2).Rows.Count - 1
                            For j = 0 To ds.Tables(2).Columns.Count - 1
                                xlWorkSheet.Cells(i + 1, j + 1).NumberFormat = "@"
                                xlWorkSheet.Cells(i + 1, j + 1) = ds.Tables(2).Rows(i).Item(j)
                            Next
                        Next


                        pgbDLD.Value = 100


                        
                        xlWorkSheet.SaveAs("D:\ORIENT\SLURRY.xlsx")
                        xlWorkBook.Close()
                        xlApp.Quit()

                        releaseObject(xlApp)
                        releaseObject(xlWorkBook)
                        releaseObject(xlWorkSheet)





                        'Update lockL3 flag'
                        Try
                            Dim q1 As String = "Update LockL3 set flag='Y' where Plantname='SLURRY'"
                            Dim com2 As SqlCommand = New SqlCommand(q1, con1)
                            con1.Open()
                            com2.ExecuteReader()
                            con1.Close()
                        Catch ex As Exception
                        End Try

                        MsgBox("Files successfully Generated", MsgBoxStyle.Information)

                        pgbDLD.Value = 0

                    Else

                        MsgBox("Online Printing is Running ! Please download data from plant system !", MsgBoxStyle.Exclamation)

                    End If

                End If
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try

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

    Private Sub frmSync_Server_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Public Function get_Quarter()
        Dim Month As String = dtpTransferDt.Text.Substring(3, 2)
        If Month = "04" Or Month = "05" Or Month = "06" Then
            Return "1"
        ElseIf Month = "07" Or Month = "08" Or Month = "09" Then
            Return "2"
        ElseIf Month = "10" Or Month = "11" Or Month = "12" Then
            Return "3"
        ElseIf Month = "01" Or Month = "02" Or Month = "03" Then
            Return "4"
        Else
            Return "-1"
        End If
    End Function

    Private Sub GroupBox3_Enter(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles GroupBox3.Enter

    End Sub
End Class