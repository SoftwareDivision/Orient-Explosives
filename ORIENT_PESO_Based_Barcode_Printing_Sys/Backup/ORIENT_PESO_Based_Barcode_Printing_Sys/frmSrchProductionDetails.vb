Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel
Public Class frmSrchProductionDetails
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim Q1 As String = ""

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

    Private Sub btnMFGexcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMFGexcel.Click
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
        dtpMFG.Enabled = False
        cbobname.Enabled = False
        cboplant.Enabled = False
        cboplantcode.Enabled = False
        cbopsize.Enabled = False
        txtbid.Text = ""
        txtsizeCode.Text = ""
        cbobname.Text = ""
        cboplant.Text = ""
        cboplantcode.Text = ""
        cbopsize.Text = ""
        chkbrand.Checked = False
        chkmfg.Checked = False
        chkplant.Checked = False
        chkpsize.Checked = False
        gbUnderPlant.Enabled = False
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
    End Sub

    Private Sub chkmfg_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkmfg.CheckedChanged
        If chkmfg.Checked = True Then
            dtpMFG.Enabled = True
        Else
            dtpMFG.Enabled = False
        End If
    End Sub

    Private Sub chkplant_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkplant.CheckedChanged
        If chkplant.Checked = True Then
            cboplant.Text = ""
            cboplantcode.Text = ""
            cboplant.Enabled = True
            cboplantcode.Enabled = True
            gbUnderPlant.Enabled = True
        Else
            cboplant.Text = ""
            cboplantcode.Text = ""
            cboplant.Enabled = False
            cboplantcode.Enabled = False
            gbUnderPlant.Enabled = False
        End If
    End Sub

    Private Sub chkbrand_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkbrand.CheckedChanged
        If chkbrand.Checked = True Then
            cbobname.Text = ""
            txtbid.Text = ""
            cbobname.Enabled = True
        Else
            cbobname.Text = ""
            txtbid.Text = ""
            cbobname.Enabled = False
        End If
    End Sub

    Private Sub chkpsize_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkpsize.CheckedChanged
        If chkpsize.Checked = True Then
            cbopsize.Enabled = True
            cbopsize.Text = ""
            txtsizeCode.Text = ""
        Else
            cbopsize.Enabled = False
            txtsizeCode.Text = ""
            cbopsize.Text = ""
        End If
    End Sub

    Public Sub fill_MFGLPlantName()
        Try
            Dim q As String = "select distinct pname from PlantMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboplant.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboplant.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_MFGPlantCode()
        Try
            Dim q As String = "select distinct pcode from PlantMaster where pname='" & cboplant.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboPlantCode.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboPlantCode.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmSrchProductionDetails_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_MFGLPlantName()
    End Sub

    Private Sub cboplant_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboplant.SelectedIndexChanged
        If cboplant.Text <> "" Then
            Call fill_MFGPlantCode()
        End If
    End Sub

    Public Sub fill_BrandName()
        Try
            Dim q As String = "select distinct bname from BrandMaster where pcode='" & cboplantcode.Text.ToUpper & "' and pname='" & cboplant.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cbobname.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cbobname.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub cboplantcode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboplantcode.SelectedIndexChanged
        If cboplantcode.Text <> "" Then
            fill_BrandName()
        End If
    End Sub

    Public Sub fill_BrandID()
        Try
            Dim q As String = "select bid from BrandMaster where bname='" & cbobname.Text.ToUpper.Trim & "' and pcode='" & cboplantcode.Text.ToUpper.Trim & "' and pname='" & cboplant.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            If rd.Read Then
                txtbid.Text = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_ProductSize()
        Try
            Dim q As String = "select distinct psize from ProductMaster where bname='" & cbobname.Text.ToUpper.Trim & "' and ptypecode='" & cboplantcode.Text.ToUpper.Trim & "' and ptype='" & cboplant.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            cbopsize.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader()
            While rd.Read
                cbopsize.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub cbobname_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbobname.SelectedIndexChanged
        If cbobname.Text <> "" Then
            Call fill_BrandID()
            Call fill_ProductSize()
        End If
    End Sub

    Public Sub fill_ProductDetails()
        Try
            Dim q As String = "select psizecode from ProductMaster where psize='" & cbopsize.Text.ToUpper.Trim & "' and bname='" & cbobname.Text.ToUpper.Trim & "' and ptypecode='" & cboplantcode.Text.ToUpper.Trim & "' and ptype='" & cboplant.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            If rd.Read Then
                txtSizeCode.Text = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub cbopsize_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbopsize.SelectedIndexChanged
        If cbopsize.Text <> "" Then
            Call fill_ProductDetails()
        End If
    End Sub

    Private Sub pbSrch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbSrch.Click
        If chkmfg.Checked = True Then
            If chkplant.Checked = True Then
                If chkbrand.Checked = True And chkpsize.Checked = False Then
                    Q1 = "select TOP 100 * from L1BarcodeGeneration where mfgDt='" & dtpMFG.Text & "' and plantname='" & cboplant.Text.ToUpper & "' and pcode='" & cboplantcode.Text.ToUpper & "' and brandname='" & cbobname.Text & "' and brandID='" & txtbid.Text & "' ORDER BY srno"
                ElseIf chkbrand.Checked = True And chkpsize.Checked = True Then
                    Q1 = "select TOP 100 * from L1BarcodeGeneration where mfgDt='" & dtpMFG.Text & "' and plantname='" & cboplant.Text.ToUpper & "' and pcode='" & cboplantcode.Text.ToUpper & "' and brandname='" & cbobname.Text & "' and brandID='" & txtbid.Text & "' and productSize='" & cbopsize.Text & "' and psizeCode='" & txtsizeCode.Text.ToUpper & "' ORDER BY srno"
                ElseIf chkbrand.Checked = False And chkpsize.Checked = False Then
                    Q1 = "select TOP 100 * from L1BarcodeGeneration where mfgDt='" & dtpMFG.Text & "' and plantname='" & cboplant.Text.ToUpper & "' and pcode='" & cboplantcode.Text.ToUpper & "' ORDER BY srno"
                End If
            Else
                Q1 = "select TOP 100 * from L1BarcodeGeneration where mfgDt='" & dtpMFG.Text & "' ORDER BY srno"
            End If
            Call load_MFG_data()
        End If
    End Sub
End Class