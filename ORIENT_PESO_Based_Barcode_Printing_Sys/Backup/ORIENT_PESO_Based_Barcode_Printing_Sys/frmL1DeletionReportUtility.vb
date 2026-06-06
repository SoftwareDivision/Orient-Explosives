Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Microsoft.Reporting.WinForms
Public Class frmL1DeletionReportUtility
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con2 As SqlConnection = New SqlConnection(conStr)

    Dim reportPath As String = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptDispatchDetailedReport.rdlc"
    Dim sReportDataSource As New ReportDataSource
    Dim sReportDataSourceDET As New ReportDataSource
    Dim params(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params1(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params2(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params3(0) As Microsoft.Reporting.WinForms.ReportParameter
    Dim params4(0) As Microsoft.Reporting.WinForms.ReportParameter

    Dim sqlQRY As String = ""
    Dim da As SqlDataAdapter
    Dim ds As DataSet

    Sub viewreports()
        ds = New DataSet
        da = New SqlDataAdapter(sqlQRY, con)
        da.Fill(ds, "L1DeletionSummary")
        sReportDataSource.Name = "DataSet1_L1DeletionSummary"
        sReportDataSource.Value = ds.Tables(0)
        frmPrintReport.ReportViewer1.LocalReport.DataSources.Add(sReportDataSource)
        frmPrintReport.ReportViewer1.LocalReport.EnableExternalImages = True
        frmPrintReport.ReportViewer1.RefreshReport()
        sqlQRY = ""
    End Sub

    Sub viewreports_DET()
        ds = New DataSet
        da = New SqlDataAdapter(sqlQRY, con)
        da.Fill(ds, "L1Deletion")
        sReportDataSourceDET.Name = "DataSet1_L1Deletion"
        sReportDataSourceDET.Value = ds.Tables(0)
        frmPrintReport.ReportViewer1.LocalReport.DataSources.Add(sReportDataSourceDET)
        frmPrintReport.ReportViewer1.LocalReport.EnableExternalImages = True
        frmPrintReport.ReportViewer1.RefreshReport()
        sqlQRY = ""
    End Sub

    Private Sub btnclose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub

    Private Sub btnFetch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFetch.Click
        If rbtnDetailed.Checked = True Then
            sqlQRY = "select plant,brand,psize,mfgDt,L1barcode,reason,delDt from L1BoxDeletion where delDt between '" & dtpFromDt.Text & "' and '" & dtpFromDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and year='" & dtpFromDt.Text.Substring(6, 4) & "'"
            Try
                reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptL1DeletionReport.rdlc"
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
                Call viewreports_DET()
                frmPrintReport.Show()
            Catch ex As Exception
            End Try
        ElseIf rbtnSumry.Checked = True Then
            Dim q As String = "delete from L1DeletionSummary"
            Dim com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            q = "select distinct plant,brand,psize from L1BoxDeletion where delDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and year='" & dtpFromDt.Text.Substring(6, 4) & "'"
            com = New SqlCommand(q, con)
            con.Open()
            Dim rd = com.ExecuteReader
            While rd.Read
                Dim qi As String = "select count(L1barcode) from L1BoxDeletion where plant='" & rd.GetValue(0) & "' and brand='" & rd.GetValue(1) & "' and psize='" & rd.GetValue(2) & "' and delDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and year='" & dtpFromDt.Text.Substring(6, 4) & "'"
                Dim ci = New SqlCommand(qi, con1)
                con1.Open()
                Dim rr = ci.ExecuteReader
                If rr.Read Then
                    Dim qr As String = "insert into L1DeletionSummary values('" & rd.GetValue(0) & "','" & rd.GetValue(1) & "','" & rd.GetValue(2) & "'," & rr.GetValue(0) & ")"
                    Dim cr = New SqlCommand(qr, con2)
                    con2.Open()
                    cr.ExecuteNonQuery()
                    con2.Close()
                End If
                con1.Close()
            End While
            con.Close()

            sqlQRY = "select * from L1DeletionSummary"
            Try
                reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptL1DeletionSummary.rdlc"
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
            Catch ex As Exception
            End Try
        End If
    End Sub
End Class