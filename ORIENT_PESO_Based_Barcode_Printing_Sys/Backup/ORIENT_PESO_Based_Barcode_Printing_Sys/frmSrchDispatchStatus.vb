Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel
Public Class frmSrchDispatchStatus
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim Q1 As String = ""

    Public Sub load_Dispatch_data()
        Try
            con.Open()
            Dim adp As New SqlDataAdapter(Q1, con)
            Dim ds As New DataSet
            adp.Fill(ds, "Stock")
            dgvStockData.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
        txttotBox.Text = dgvStockData.RowCount
    End Sub

    Public Sub fill_IndentNo()
        Try
            Dim q As String = "select distinct indentno from RE11IndentInfo where dispDt='" & dtpDisDt.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            cboIndent.Items.Clear()
            While rd.Read
                cboIndent.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_TruckNo()
        Try
            Dim q As String = "select distinct truckno from RE11IndentInfo where indentno='" & cboIndent.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            cboTruck.Items.Clear()
            While rd.Read
                cboTruck.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmSrchDispatchStatus_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnMFGexcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMFGexcel.Click
        Try
            Dim xlApp As Excel.Application
            Dim xlWorkBook As Excel.Workbook
            Dim xlWorkSheet As Excel.Worksheet
            Dim misValue As Object = System.Reflection.Missing.Value


            xlApp = New Excel.ApplicationClass
            xlWorkBook = xlApp.Workbooks.Add(misValue)
            xlWorkSheet = xlWorkBook.Sheets("Sheet1")

            For i As Integer = 0 To dgvStockData.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvStockData.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvStockData.RowCount - 1
                For j As Integer = 0 To dgvStockData.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvStockData.Item(j, i).Value.ToString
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

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        cboIndent.Text = ""
        cboTruck.Text = ""
    End Sub

    Private Sub pbSrch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbSrch.Click
        If chkDisDt.Checked = True And chkIndentNo.Checked = False And chkTruck.Checked = False Then
            Q1 = "select * from Dispatch_Transaction where dispDt='" & dtpDisDt.Text & "' order by indentno"
        ElseIf chkDisDt.Checked = True And chkIndentNo.Checked = True And chkTruck.Checked = False Then
            Q1 = "select * from Dispatch_Transaction where dispDt='" & dtpDisDt.Text & "' and indentno='" & cboIndent.Text & "' order by indentno"
        ElseIf chkDisDt.Checked = True And chkIndentNo.Checked = True And chkTruck.Checked = True Then
            Q1 = "select * from Dispatch_Transaction where dispDt='" & dtpDisDt.Text & "' and indentno='" & cboIndent.Text & "' and truckno='" & cboTruck.Text & "' order by indentno"
        End If
        Call load_Dispatch_data()
    End Sub

    Private Sub chkIndentNo_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkIndentNo.CheckedChanged
        If chkIndentNo.Checked = True Then
            cboIndent.Enabled = True
        Else
            cboIndent.Enabled = False
        End If
    End Sub

    Private Sub chkTruck_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkTruck.CheckedChanged
        If chkTruck.Checked = True Then
            cboTruck.Enabled = True
        Else
            cboTruck.Enabled = False
        End If
    End Sub

    Private Sub chkDisDt_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkDisDt.CheckedChanged
        If chkDisDt.Checked = True Then
            dtpDisDt.Enabled = True
        Else
            dtpDisDt.Enabled = False
        End If
    End Sub
End Class