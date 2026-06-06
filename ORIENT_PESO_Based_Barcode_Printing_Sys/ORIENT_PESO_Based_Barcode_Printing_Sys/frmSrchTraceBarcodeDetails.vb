Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel
Public Class frmSrchTraceBarcodeDetails
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim Q1 As String = ""
    Dim Q2 As String = ""
    Dim Q3 As String = ""
    Public Sub load_DISPATCH_data()
        Try
            con.Open()
            Dim adp As New SqlDataAdapter(Q3, con)
            Dim ds As New DataSet
            adp.Fill(ds, "DispatchData")
            dgvmfgData.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_MFG_data()
        Try
            con.Open()
            Dim adp As New SqlDataAdapter(Q1, con)
            Dim ds As New DataSet
            adp.Fill(ds, "BarcodeGeneration")
            dgvmfgData.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub
    Public Sub load_L1L2L3_data()
        Try
            con.Open()
            Dim adp As New SqlDataAdapter(Q2, con)
            Dim ds As New DataSet
            adp.Fill(ds, "BarcodeData")
            dgvL1L2L3.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
    End Sub


    Private Sub btnexcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMFGexcel.Click
        Try
            Dim xlApp As Excel.Application
            Dim xlWorkBook As Excel.Workbook
            Dim xlWorkSheet As Excel.Worksheet
            Dim misValue As Object = System.Reflection.Missing.Value


            xlApp = New Excel.ApplicationClass
            xlWorkBook = xlApp.Workbooks.Add(misValue)
            xlWorkSheet = xlWorkBook.Sheets("Sheet1")

            For i As Integer = 0 To dgvmfgData.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvmfgData.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvmfgData.RowCount - 1
                For j As Integer = 0 To dgvmfgData.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvmfgData.Item(j, i).Value.ToString
                    q = q + 1
                Next
                q = 1
                p = p + 1
            Next
            sfdiag.Filter = "*.xls|*.xlsx"
            If sfdiag.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim path As String = sfdiag.FileName.ToString
                xlWorkSheet.SaveAs(path)
                MsgBox("List Generated Successfully!", MsgBoxStyle.Information)
                xlWorkBook.Close()
                xlApp.Quit()
                releaseObject(xlApp)
                releaseObject(xlWorkBook)
                releaseObject(xlWorkSheet)
            End If

        Catch ex As Exception
        End Try
    End Sub

    Private Sub btnPCexcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPCexcel.Click
        Try
            Dim xlApp As Excel.Application
            Dim xlWorkBook As Excel.Workbook
            Dim xlWorkSheet As Excel.Worksheet
            Dim misValue As Object = System.Reflection.Missing.Value


            xlApp = New Excel.ApplicationClass
            xlWorkBook = xlApp.Workbooks.Add(misValue)
            xlWorkSheet = xlWorkBook.Sheets("Sheet1")

            For i As Integer = 0 To dgvL1L2L3.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvL1L2L3.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvL1L2L3.RowCount - 1
                For j As Integer = 0 To dgvL1L2L3.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvL1L2L3.Item(j, i).Value.ToString
                    q = q + 1
                Next
                q = 1
                p = p + 1
            Next
            sfdiag.Filter = "*.xls|*.xlsx"
            If sfdiag.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim path As String = sfdiag.FileName.ToString
                xlWorkSheet.SaveAs(path)
                MsgBox("List Generated Successfully!", MsgBoxStyle.Information)
                xlWorkBook.Close()
                xlApp.Quit()
                releaseObject(xlApp)
                releaseObject(xlWorkBook)
                releaseObject(xlWorkSheet)
            End If

        Catch ex As Exception
        End Try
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

    Public Sub clear()
        txtL1.Text = ""
        txtL1netwt.Text = ""
        txtL2.Text = ""
        txtL2int.Text = ""
        txtL3.Text = ""
        txtL3int.Text = ""
        txtunit.Text = ""
    End Sub

    Private Sub frmSrchTraceBarcodeDetails_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
    End Sub

    Private Sub txtL1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtL1.KeyPress
        If txtL1.Text <> "" And Convert.ToInt32(e.KeyChar) = 13 Then
            txtL1.Text = txtL1.Text.ToUpper
            Q1 = "select * from L1BarcodeGeneration where L1barcode='" & txtL1.Text.ToUpper & "'"
            Q2 = "select L1barcode,L2barcode,L3barcode from l3barcodegeneration where L1barcode='" & txtL1.Text.ToUpper & "'"
            Q3 = "select ri.indentno,ri.indentDt,ri.custname,ri.tname,ri.truckno,ri.TLic,di.brand,di,psize,di.magname,di.dispDt from RE11IndentInfo ri,Dispatch_Transaction di where ri.indentno=di.indentno and di.L1Barcode='" & txtL1.Text.ToUpper.Trim & "'"
            Call load_L1L2L3_data()
            Call load_MFG_data()
            Call load_Summary(txtL1.Text.ToUpper, "L1")
            Call load_DISPATCH_data()
        End If
    End Sub

    Private Sub txtL2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtL2.KeyPress
        If txtL2.Text <> "" And Convert.ToInt32(e.KeyChar) = 13 Then
            txtL2.Text = txtL2.Text.ToUpper
            Q1 = "select * from L2BarcodeGeneration where L2barcode='" & txtL2.Text.ToUpper & "'"
            Q2 = "select l1barcode,l2barcode,l3barcode from l3barcodegeneration where L2='" & txtL2.Text.ToUpper & "'"
            Q3 = "select ri.indentno,ri.indentDt,ri.custname,ri.tname,ri.truckno,ri.TLic,di.brand,di,psize,di.magname,di.dispDt from RE11IndentInfo ri,Dispatch_Transaction di,BarcodeData bd where ri.indentno=di.indentno and di.L1Barcode=bd.L1 and bd.L2='" & txtL2.Text.ToUpper.Trim & "'"
            Call load_L1L2L3_data()
            Call load_MFG_data()
            Call load_Summary(txtL2.Text.ToUpper, "L2")
            Call load_DISPATCH_data()
        End If
    End Sub

    Private Sub txtL3_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtL3.KeyPress
        If txtL3.Text <> "" And Convert.ToInt32(e.KeyChar) = 13 Then
            txtL3.Text = txtL3.Text.ToUpper
            Q1 = "select * from L3BarcodeGeneration where L3barcode='" & txtL3.Text.ToUpper & "'"
            Q2 = "select * from barcodedata where L3='" & txtL3.Text.ToUpper & "'"
            Q3 = "select ri.indentno,ri.indentDt,ri.custname,ri.tname,ri.truckno,ri.TLic,di.brand,di,psize,di.magname,di.dispDt from RE11IndentInfo ri,Dispatch_Transaction di,BarcodeData bd where ri.indentno=di.indentno and di.L1Barcode=bd.L1 and bd.L3='" & txtL3.Text.ToUpper.Trim & "'"

            Call load_L1L2L3_data()
            Call load_MFG_data()
            Call load_Summary(txtL3.Text.ToUpper, "L3")
            Call load_DISPATCH_data()
        End If
    End Sub

    Public Sub load_Summary(ByVal Barcode As String, ByVal Type As String)
        If Type = "L1" Then
            Try
                Dim q As String = "select pm.L1netwt,pm.unit,pm.noofL2,pm.noofL3perL1 from ProductMaster pm,L1BarcodeGeneration bg where bg.L1barcode='" & Barcode & "' and bg.plantname=pm.ptype and bg.pcode=pm.ptypecode and bg.brandname=pm.bname and bg.brandID=pm.bid and bg.productSize=pm.psize and bg.psizeCode=pm.psizecode"
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                Dim rd = com.ExecuteReader
                If rd.Read Then
                    txtL1netwt.Text = rd.GetValue(0)
                    txtunit.Text = rd.GetValue(1)
                    txtL2int.Text = rd.GetValue(2)
                    txtL3int.Text = rd.GetValue(3)
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try
        ElseIf Type = "L2" Then
            Try
                Dim q As String = "select pm.L1netwt,pm.unit,pm.noofL2,pm.noofL3perL1 from ProductMaster pm,L2BarcodeGeneration bg,BarcodeData bd where bd.L2=bg.L2barcode and bd.L2='" & Barcode & "' and bg.plantname=pm.ptype and bg.pcode=pm.ptypecode and bg.brandname=pm.bname and bg.brandID=pm.bid and bg.productSize=pm.psize and bg.psizeCode=pm.psizecode"
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                Dim rd = com.ExecuteReader
                If rd.Read Then
                    txtL1netwt.Text = rd.GetValue(0)
                    txtunit.Text = rd.GetValue(1)
                    txtL2int.Text = rd.GetValue(2)
                    txtL3int.Text = rd.GetValue(3)
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try
        ElseIf Type = "L3" Then
            Try
                Dim q As String = "select pm.L1netwt,pm.unit,pm.noofL2,pm.noofL3perL1 from ProductMaster pm,L3BarcodeGeneration bg,BarcodeData bd where bg.L3barcode=bd.L3 and bd.L3='" & Barcode & "' and bg.plantname=pm.ptype and bg.pcode=pm.ptypecode and bg.brandname=pm.bname and bg.brandID=pm.bid and bg.productSize=pm.psize and bg.psizeCode=pm.psizecode"
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                Dim rd = com.ExecuteReader
                If rd.Read Then
                    txtL1netwt.Text = rd.GetValue(0)
                    txtunit.Text = rd.GetValue(1)
                    txtL2int.Text = rd.GetValue(2)
                    txtL3int.Text = rd.GetValue(3)
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnDISexcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDISexcel.Click
        Try
            Dim xlApp As Excel.Application
            Dim xlWorkBook As Excel.Workbook
            Dim xlWorkSheet As Excel.Worksheet
            Dim misValue As Object = System.Reflection.Missing.Value


            xlApp = New Excel.ApplicationClass
            xlWorkBook = xlApp.Workbooks.Add(misValue)
            xlWorkSheet = xlWorkBook.Sheets("Sheet1")

            For i As Integer = 0 To dgvDispatch.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvDispatch.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvDispatch.RowCount - 1
                For j As Integer = 0 To dgvDispatch.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvDispatch.Item(j, i).Value.ToString
                    q = q + 1
                Next
                q = 1
                p = p + 1
            Next
            sfdiag.Filter = "*.xls|*.xlsx"
            If sfdiag.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim path As String = sfdiag.FileName.ToString
                xlWorkSheet.SaveAs(path)
                MsgBox("List Generated Successfully!", MsgBoxStyle.Information)
                xlWorkBook.Close()
                xlApp.Quit()
                releaseObject(xlApp)
                releaseObject(xlWorkBook)
                releaseObject(xlWorkSheet)
            End If

        Catch ex As Exception
        End Try
    End Sub
End Class