Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Microsoft.Reporting.WinForms
Public Class frmL1ReprintReportUtility
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim reportPath As String = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptProductionReport.rdlc"
    Dim sReportDataSource As New ReportDataSource
    Dim params(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params1(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params2(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params3(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params4(0) As Microsoft.Reporting.WinForms.ReportParameter

    Dim sqlQRY As String = ""
    Dim da As SqlDataAdapter
    Dim ds As DataSet

    Sub viewreports_Summary()
        ds = New DataSet
        da = New SqlDataAdapter(sqlQRY, con)
        da.Fill(ds, "ReprintSummary")
        sReportDataSource.Name = "DataSet1_ReprintSummary"
        sReportDataSource.Value = ds.Tables(0)
        frmPrintReport.ReportViewer1.LocalReport.DataSources.Add(sReportDataSource)
        frmPrintReport.ReportViewer1.LocalReport.EnableExternalImages = True
        frmPrintReport.ReportViewer1.RefreshReport()
        sqlQRY = ""
    End Sub

    Sub viewreports()
        ds = New DataSet
        da = New SqlDataAdapter(sqlQRY, con)
        da.Fill(ds, "ReprintL1")
        sReportDataSource.Name = "DataSet1_ReprintL1"
        sReportDataSource.Value = ds.Tables(0)
        frmPrintReport.ReportViewer1.LocalReport.DataSources.Add(sReportDataSource)
        frmPrintReport.ReportViewer1.LocalReport.EnableExternalImages = True
        frmPrintReport.ReportViewer1.RefreshReport()
        sqlQRY = ""
    End Sub

    Public Sub fill_PLANT()
        Try
            Dim q As String = "select distinct pname from PlantMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboPlant.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboPlant.Items.Add(rd.GetValue(0).ToString.Trim)
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmL1ReprintReportUtility_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_PLANT()
    End Sub

    Private Sub btnclose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub

    Private Sub btnFetch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFetch.Click
        If rbtnDetailed.Checked = True Then
            If chkAllPlant.Checked = True Then
                sqlQRY = "select plantname,brandname as brand,productSize as psize,L1barcode as L1Barcode,RpDt,reason from L1BarcodeReprint where RpDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and Genyear='" & dtpFromDt.Text.Substring(6, 4) & "'"
            Else
                sqlQRY = "select plantname,brandname as brand,productSize as psize,L1barcode as L1Barcode,RpDt,reason from L1BarcodeReprint where RpDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and Genyear='" & dtpFromDt.Text.Substring(6, 4) & "' and plantname='" & cboPlant.Text & "'"
            End If
            reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptL1ReprintReport.rdlc"
            frmPrintReport.ReportViewer1.Reset()
            frmPrintReport.ReportViewer1.LocalReport.ReportEmbeddedResource = reportPath

            Dim imgCon As New ImageConverter()
            Dim arrPic As Byte() = DirectCast(imgCon.ConvertTo(pb.BackgroundImage, GetType(Byte())), Byte())
            Dim sIMGBASE64 As String = Convert.ToBase64String(arrPic)
            params(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_0", dtpDt.Text)
            params1(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_1", dtpFromDt.Text)
            params2(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_2", dtpToDt.Text)
            params3(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_3", sIMGBASE64)

            frmPrintReport.ReportViewer1.LocalReport.SetParameters(params)
            frmPrintReport.ReportViewer1.LocalReport.SetParameters(params1)
            frmPrintReport.ReportViewer1.LocalReport.SetParameters(params2)
            frmPrintReport.ReportViewer1.LocalReport.SetParameters(params3)
            Call viewreports()
            frmPrintReport.Show()
        ElseIf rbtnSumry.Checked = True Then
            If chkAllPlant.Checked = True Then
                sqlQRY = "select distinct plantname,brandname as brand,productSize as psize,count(L1barcode) as stks from L1BarcodeReprint group by plantname,brandname,productSize,RpDt,month,Genyear having RpDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and Genyear='" & dtpFromDt.Text.Substring(6, 4) & "'"
            Else
                sqlQRY = "select distinct plantname,brandname as brand,productSize as psize,count(L1barcode) as stks from L1BarcodeReprint group by plantname,brandname,productSize,RpDt,month,Genyear having plantname='" & cboPlant.Text & "' and RpDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and Genyear='" & dtpFromDt.Text.Substring(6, 4) & "'"
            End If
            reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptL1ReprintSummaryReport.rdlc"
            frmPrintReport.ReportViewer1.Reset()
            frmPrintReport.ReportViewer1.LocalReport.ReportEmbeddedResource = reportPath

            Dim imgCon As New ImageConverter()
            Dim arrPic As Byte() = DirectCast(imgCon.ConvertTo(pb.BackgroundImage, GetType(Byte())), Byte())
            Dim sIMGBASE64 As String = Convert.ToBase64String(arrPic)
            params(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_0", dtpDt.Text)
            params1(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_1", dtpFromDt.Text)
            params2(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_2", dtpToDt.Text)
            params3(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_3", sIMGBASE64)

            frmPrintReport.ReportViewer1.LocalReport.SetParameters(params)
            frmPrintReport.ReportViewer1.LocalReport.SetParameters(params1)
            frmPrintReport.ReportViewer1.LocalReport.SetParameters(params2)
            frmPrintReport.ReportViewer1.LocalReport.SetParameters(params3)
            Call viewreports_Summary()
            frmPrintReport.Show()
        End If
    End Sub
End Class