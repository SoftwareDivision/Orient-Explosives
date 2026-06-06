Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Microsoft.Reporting.WinForms
Public Class frmDispatchReportUtility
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

    Public Sub fill_MAG()
        Try
            Dim q As String = "select distinct mcode from MagazineMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboMAG.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboMAG.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Sub viewreports()
        ds = New DataSet
        da = New SqlDataAdapter(sqlQRY, con)
        da.Fill(ds, "DispatchSummary")
        sReportDataSource.Name = "DataSet1_DispatchSummary"
        sReportDataSource.Value = ds.Tables(0)
        frmPrintReport.ReportViewer1.LocalReport.DataSources.Add(sReportDataSource)
        frmPrintReport.ReportViewer1.LocalReport.EnableExternalImages = True
        frmPrintReport.ReportViewer1.RefreshReport()
        sqlQRY = ""
    End Sub

    Sub viewreports_DET()
        ds = New DataSet
        da = New SqlDataAdapter(sqlQRY, con)
        da.Fill(ds, "DispatchDET")
        sReportDataSourceDET.Name = "DataSet1_DispatchDET"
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
            If chkMAG.Checked = True Then
                If chkAllCust.Checked = True Then
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select indentno,truckno,brand,psize as prdSize,L1Barcode,L1Netwt as Qty,L1Netunit as unit,magname,dispDt from Dispatch_Transaction where dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and year='" & dtpFromDt.Text.Substring(6, 4) & "' order by tid"
                    End If
                Else
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select dt.indentno,dt.truckno,dt.brand,dt.psize as prdSize,dt.L1Barcode,dt.L1Netwt as Qty,dt.L1Netunit as unit,dt.magname,dt.dispDt from Dispatch_Transaction dt,RE11IndentInfo re where dt.indentno=re.indentno and re.custname='" & cboCust.Text & "' and dt.dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and dt.month='" & dtpFromDt.Text.Substring(3, 2) & "' and dt.year='" & dtpFromDt.Text.Substring(6, 4) & "' order by dt.tid"
                    Else
                        sqlQRY = "select dt.indentno,dt.truckno,dt.brand,dt.psize as prdSize,dt.L1Barcode,dt.L1Netwt as Qty,dt.L1Netunit as unit,dt.magname,dt.dispDt from Dispatch_Transaction dt,RE11IndentInfo re where dt.indentno='" & cboIndent.Text & "' and dt.indentno=re.indentno and re.custname='" & cboCust.Text & "' and dt.dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and dt.month='" & dtpFromDt.Text.Substring(3, 2) & "' and dt.year='" & dtpFromDt.Text.Substring(6, 4) & "' order by dt.tid"
                    End If
                End If
                Try
                    reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptDispatchDetailedReport.rdlc"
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
            Else
                If chkAllCust.Checked = True Then
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select indentno,truckno,brand,psize as prdSize,L1Barcode,L1Netwt as Qty,L1Netunit as unit,magname,dispDt from Dispatch_Transaction where magname='" & cboMAG.Text & "' and dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and year='" & dtpFromDt.Text.Substring(6, 4) & "' order by tid"
                    End If
                Else
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select dt.indentno,dt.truckno,dt.brand,dt.psize as prdSize,dt.L1Barcode,dt.L1Netwt as Qty,dt.L1Netunit as unit,dt.magname,dt.dispDt from Dispatch_Transaction dt,RE11IndentInfo re where dt.magname='" & cboMAG.Text & "' and dt.indentno=re.indentno and re.custname='" & cboCust.Text & "' and dt.dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and dt.month='" & dtpFromDt.Text.Substring(3, 2) & "' and dt.year='" & dtpFromDt.Text.Substring(6, 4) & "' order by dt.tid"
                    Else
                        sqlQRY = "select dt.indentno,dt.truckno,dt.brand,dt.psize as prdSize,dt.L1Barcode,dt.L1Netwt as Qty,dt.L1Netunit as unit,dt.magname,dt.dispDt from Dispatch_Transaction dt,RE11IndentInfo re where dt.magname='" & cboMAG.Text & "' and dt.indentno='" & cboIndent.Text & "' and dt.indentno=re.indentno and re.custname='" & cboCust.Text & "' and dt.dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and dt.month='" & dtpFromDt.Text.Substring(3, 2) & "' and dt.year='" & dtpFromDt.Text.Substring(6, 4) & "' order by dt.tid"
                    End If
                End If
                Try
                    reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptDispatchDetailedReport.rdlc"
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
            End If


        ElseIf rbtnSumry.Checked = True Then
            If chkMAG.Checked = True Then
                If chkAllCust.Checked = True Then
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select distinct (dt.indentno+' : '+re.custname) as indentno,dt.truckno,dt.brand,dt.psize,count(distinct dt.L1Barcode) as boxes,sum(dt.L1Netwt) as wt,dt.L1Netunit as unit,dt.dispDt from Dispatch_Transaction dt,RE11IndentInfo re group by dt.indentno,re.indentno,re.custname,dt.truckno,dt.brand,dt.psize,dt.L1Netunit,dt.dispDt,dt.month,dt.year having dt.dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and dt.month='" & dtpFromDt.Text.Substring(3, 2) & "' and dt.year='" & dtpFromDt.Text.Substring(6, 4) & "' and dt.indentno=re.indentno"
                    End If
                Else
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select distinct (dt.indentno+' : '+re.custname) as indentno,dt.truckno,dt.brand,dt.psize,count(distinct dt.L1Barcode) as boxes,sum(dt.L1Netwt) as wt,dt.L1Netunit as unit,dt.dispDt from Dispatch_Transaction dt,RE11IndentInfo re group by dt.indentno,dt.truckno,dt.brand,dt.psize,dt.L1Netunit,dt.dispDt,dt.month,dt.year,re.indentno,re.custname having dt.indentno=re.indentno and re.custname='" & cboCust.Text & "' and dt.dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and dt.month='" & dtpFromDt.Text.Substring(3, 2) & "' and dt.year='" & dtpFromDt.Text.Substring(6, 4) & "'"
                    Else
                        sqlQRY = "select distinct (dt.indentno+' : '+re.custname) as indentno,dt.truckno,dt.brand,dt.psize,count(distinct dt.L1Barcode) as boxes,sum(dt.L1Netwt) as wt,dt.L1Netunit as unit,dt.dispDt from Dispatch_Transaction dt,RE11IndentInfo re group by dt.indentno,dt.truckno,dt.brand,dt.psize,dt.L1Netunit,dt.dispDt,dt.month,dt.year,re.indentno,re.custname having dt.indentno=re.indentno and re.custname='" & cboCust.Text & "' and dt.indentno='" & cboIndent.Text & "' and dt.dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and dt.month='" & dtpFromDt.Text.Substring(3, 2) & "' and dt.year='" & dtpFromDt.Text.Substring(6, 4) & "'"
                    End If
                End If
                Try
                    reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptDispatchSummaryReport.rdlc"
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
            Else
                If chkAllCust.Checked = True Then
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select distinct (dt.indentno+' : '+re.custname) as indentno,dt.truckno,dt.brand,dt.psize,count(distinct dt.L1Barcode) as boxes,sum(dt.L1Netwt) as wt,dt.L1Netunit as unit,dt.dispDt from Dispatch_Transaction dt,RE11IndentInfo re group by dt.indentno,re.indentno,re.custname,dt.truckno,dt.brand,dt.psize,dt.L1Netunit,dt.dispDt,dt.month,dt.year,dt.magname having dt.magname='" & cboMAG.Text & "' and dt.dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and dt.month='" & dtpFromDt.Text.Substring(3, 2) & "' and dt.year='" & dtpFromDt.Text.Substring(6, 4) & "' and dt.indentno=re.indentno"
                    End If
                Else
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select distinct (dt.indentno+' : '+re.custname) as indentno,dt.truckno,dt.brand,dt.psize,count(distinct dt.L1Barcode) as boxes,sum(dt.L1Netwt) as wt,dt.L1Netunit as unit,dt.dispDt from Dispatch_Transaction dt,RE11IndentInfo re group by dt.indentno,dt.truckno,dt.brand,dt.psize,dt.L1Netunit,dt.dispDt,dt.month,dt.year,dt.magname,re.indentno,re.custname having dt.magname='" & cboMAG.Text & "' and dt.indentno=re.indentno and re.custname='" & cboCust.Text & "' and dt.dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and dt.month='" & dtpFromDt.Text.Substring(3, 2) & "' and dt.year='" & dtpFromDt.Text.Substring(6, 4) & "'"
                    Else
                        sqlQRY = "select distinct (dt.indentno+' : '+re.custname) as indentno,dt.truckno,dt.brand,dt.psize,count(distinct dt.L1Barcode) as boxes,sum(dt.L1Netwt) as wt,dt.L1Netunit as unit,dt.dispDt from Dispatch_Transaction dt,RE11IndentInfo re group by dt.indentno,dt.truckno,dt.brand,dt.psize,dt.L1Netunit,dt.dispDt,dt.month,dt.year,dt.magname,re.indentno,re.custname having dt.magname='" & cboMAG.Text & "' and dt.indentno=re.indentno and re.custname='" & cboCust.Text & "' and dt.indentno='" & cboIndent.Text & "' and dt.dispDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and dt.month='" & dtpFromDt.Text.Substring(3, 2) & "' and dt.year='" & dtpFromDt.Text.Substring(6, 4) & "'"
                    End If
                End If
                Try
                    reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptDispatchSummaryReport.rdlc"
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
        End If
    End Sub

    Public Sub fill_CUST()
        Try
            Dim q As String = "select distinct cname from CustomerMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboCust.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboCust.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_INDENTS()
        Try
            Dim q As String = "select distinct indentno from RE11IndentInfo where custname='" & cboCust.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboIndent.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboIndent.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmDispatchReportUtility_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_MAG()
        Call fill_CUST()
    End Sub

    Private Sub cboCust_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCust.SelectedIndexChanged
        If cboCust.Text <> "" Then
            Call fill_INDENTS()
        End If
    End Sub
End Class