Imports System.Data
Imports System.Data.SqlClient
Imports System.Text
Imports System.IO
Imports System.Configuration
Imports Microsoft.Office.Interop.Excel
Imports Microsoft.Office.Interop

Public Class frmupload_client

    Dim app As New AppSettingsReader()

    Dim conStr As String = app.GetValue("con1", GetType(String))
    Dim conStr1 As String = app.GetValue("con1", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)


    Dim con5 As SqlConnection = New SqlConnection(conStr)

    Private Sub pbGenrateDB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbGenrateDB.Click
        If MsgBox("Are you sure ? Do you want to Generate the data ???", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then

            Dim ds As New DataSet

            'Try

            '    Dim q As String = "select flag from LockL3 where plantname in( 'SLURRY' or 'EMULSION')"
            '    Dim com1 As SqlCommand = New SqlCommand(q, con)
            '    con.Open()
            '    Dim rd1 = com1.ExecuteReader
            '    If rd1.Read Then

            '        If rd1.GetValue(0) = "Y" Then

            Try
                Dim q1 As String = "select L1barcode,srno,country,countryCode,mfgname,mfgloc,mfgcode,plantname,pcode,mcode,shift,brandname,brandID,productSize,psizeCode,sdcat,unnoclass,mfgDt,quarter,mfgTime,month,GenYear,L1Netwt,L1Netunit,noofL2,noofL3,checkflag from L1barcodeGeneration WHERE L1BARCODE <> '-' "
                Dim com2 As SqlCommand = New SqlCommand(q1, con1)
                con1.Open()
                Dim da As New SqlDataAdapter(com2)
                da.Fill(ds, "L1BarcodeGenration")
                con1.Close()
            Catch ex As Exception
                con1.Close()
            End Try



            Try
                Dim q1 As String = "select * from L2barcodegeneration where L2barcode <> '-' "
                Dim com2 As SqlCommand = New SqlCommand(q1, con1)
                con1.Open()
                Dim da As New SqlDataAdapter(com2)
                da.Fill(ds, "L2BarcodeGenration")
                con1.Close()
            Catch ex As Exception
                con1.Close()
            End Try



            Try
                Dim q1 As String = "select L3barcode,srno,country,countryCode,mfgname,mfgloc,mfgcode,plantname,pcode,mcode,shift,brandname,brandID,productSize,psizeCode,sdcat,unnoclass,mfgDt,quarter,mfgTime,month,GenYear,L1barcode,L2barcode from l3barcodegeneration where L3barcode <>'-'"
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

            xlApp = New Microsoft.Office.Interop.Excel.Global
            xlApp = New Microsoft.Office.Interop.Excel.ApplicationClass()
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

            pgbDLD.Value = 80

            pgbDLD.Value = 100


            xlWorkSheet.SaveAs("D:\data.xlsx")
            xlWorkBook.Close()
            xlApp.Quit()

            releaseObject(xlApp)
            releaseObject(xlWorkBook)
            releaseObject(xlWorkSheet)



            'Try
            '    Dim q1 As String = "insert into l1backup select * from L1BarcodeGeneration where L1Barcode <> '-'"
            '    Dim com As SqlCommand = New SqlCommand(q1, con5)
            '    con5.Open()
            '    com.ExecuteNonQuery()
            '    con5.Close()
            'Catch ex As Exception
            '    con5.Close()
            'End Try

            ''insert into backup table local'

            'Try
            '    Dim q2 As String = "insert into l2backup select * from L2BarcodeGeneration where L2Barcode <> '-'"
            '    Dim com As SqlCommand = New SqlCommand(q2, con5)
            '    con5.Open()
            '    com.ExecuteNonQuery()
            '    con5.Close()
            'Catch ex As Exception
            '    con5.Close()
            'End Try

            ''insert into backup table local server'

            'Try
            '    Dim q3 As String = "insert into l3backup select * from L3BarcodeGeneration where L3Barcode <> '-'"
            '    Dim com As SqlCommand = New SqlCommand(q3, con5)
            '    con5.Open()
            '    com.ExecuteNonQuery()
            '    con5.Close()
            'Catch ex As Exception
            '    con5.Close()
            'End Try

            ''delete from l3 barcodegeneration local server'
            'Try
            '    Dim q4 As String = "delete from L3BarcodeGeneration"
            '    Dim com As SqlCommand = New SqlCommand(q4, con5)
            '    con5.Open()
            '    com.ExecuteNonQuery()
            '    con5.Close()
            'Catch ex As Exception
            '    con5.Close()
            'End Try


            ''Delete from l1barcodegeration local server'

            'Try
            '    Dim q5 As String = "delete from L1BarcodeGeneration"
            '    Dim com As SqlCommand = New SqlCommand(q5, con5)
            '    con5.Open()
            '    com.ExecuteNonQuery()
            '    con5.Close()
            'Catch ex As Exception
            '    con5.Close()
            'End Try


            ''delete from l2 barcodegeneration local'
            'Try
            '    Dim q6 As String = "delete from L2BarcodeGeneration"
            '    Dim com As SqlCommand = New SqlCommand(q6, con5)
            '    con5.Open()
            '    com.ExecuteNonQuery()
            '    con5.Close()
            'Catch ex As Exception
            '    con.Close()
            'End Try

            ''Update lockL3 flag'
            'Try
            '    Dim q1 As String = "Update LockL3 set flag='N' where Plantname='SLURRY'"
            '    Dim com2 As SqlCommand = New SqlCommand(q1, con1)
            '    con1.Open()
            '    com2.ExecuteReader()
            '    con1.Close()
            'Catch ex As Exception
            'End Try

            MsgBox("Files successfully Generated", MsgBoxStyle.Information)

            pgbDLD.Value = 0

            'Else

            '    MsgBox("Online Printing is Running ! Please download data from plant system !", MsgBoxStyle.Exclamation)

            'End If

            '        End If
            'con.Close()
            '    Catch ex As Exception
            '    con.Close()
            'End Try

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