Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Microsoft.Reporting.WinForms
Public Class frmRE11ReportUtility
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con2 As SqlConnection = New SqlConnection(conStr)

    Dim reportPath As String = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptRE11Report.rdlc"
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

    Public Sub fill_CUST()
        Try
            Dim q As String = "select distinct custname from RE11IndentInfo"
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

    Private Sub frmRE11ReportUtility_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_CUST()
    End Sub

    Private Sub cboCust_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCust.SelectedIndexChanged
        If cboCust.Text <> "" Then
            Call fill_INDENTS()
        End If
    End Sub

    Private Sub btnclose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub

    Sub viewreports()
        ds = New DataSet
        da = New SqlDataAdapter(sqlQRY, con)
        da.Fill(ds, "RE11Status")
        sReportDataSource.Name = "DataSet1_RE11Status"
        sReportDataSource.Value = ds.Tables(0)
        frmPrintReport.ReportViewer1.LocalReport.DataSources.Add(sReportDataSource)
        frmPrintReport.ReportViewer1.LocalReport.EnableExternalImages = True
        frmPrintReport.ReportViewer1.RefreshReport()
        sqlQRY = ""
    End Sub

    Private Sub btnFetch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFetch.Click
        If chkAllRe11.Checked = True Then
            If chkAllCust.Checked = True Then
                If chkAllIndent.Checked = True Then
                    sqlQRY = "select ri.indentno,ri.indentDt,ri.pesoDt,ri.custname,rp.ptype,rp.bname,rp.psize,rp.reqwt,rp.requnit,rp.remwt,rp.remunit,rp.compFlag from RE11Indent_Prd_Info rp,RE11IndentInfo ri where ri.indentDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and ri.month='" & dtpFromDt.Text.Substring(3, 2) & "' and ri.year='" & dtpFromDt.Text.Substring(6, 4) & "' and ri.indentno=rp.indentno and ri.indentDt=rp.indentDt"
                End If
            Else
                If chkAllIndent.Checked = True Then
                    sqlQRY = "select ri.indentno,ri.indentDt,ri.pesoDt,ri.custname,rp.ptype,rp.bname,rp.psize,rp.reqwt,rp.requnit,rp.remwt,rp.remunit,rp.compFlag from RE11Indent_Prd_Info rp,RE11IndentInfo ri where ri.indentDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and ri.month='" & dtpFromDt.Text.Substring(3, 2) & "' and ri.year='" & dtpFromDt.Text.Substring(6, 4) & "' and ri.custname='" & cboCust.Text & "' and ri.indentno=rp.indentno and ri.indentDt=rp.indentDt"
                Else
                    sqlQRY = "select ri.indentno,ri.indentDt,ri.pesoDt,ri.custname,rp.ptype,rp.bname,rp.psize,rp.reqwt,rp.requnit,rp.remwt,rp.remunit,rp.compFlag from RE11Indent_Prd_Info rp,RE11IndentInfo ri where ri.indentDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and ri.month='" & dtpFromDt.Text.Substring(3, 2) & "' and ri.year='" & dtpFromDt.Text.Substring(6, 4) & "' and ri.custname='" & cboCust.Text & "' and ri.indentno='" & cboIndent.Text & "' and ri.indentno=rp.indentno and ri.indentDt=rp.indentDt"
                End If
            End If
        Else
            If cbore11type.Text = "Completed" Then
                If chkAllCust.Checked = True Then
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select ri.indentno,ri.indentDt,ri.pesoDt,ri.custname,rp.ptype,rp.bname,rp.psize,rp.reqwt,rp.requnit,rp.remwt,rp.remunit,rp.compFlag from RE11Indent_Prd_Info rp,RE11IndentInfo ri where ri.indentDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and ri.month='" & dtpFromDt.Text.Substring(3, 2) & "' and ri.year='" & dtpFromDt.Text.Substring(6, 4) & "' and ri.indentno=rp.indentno and ri.indentDt=rp.indentDt and rp.compFlag=ri.compFlag and ri.compFlag='2'"
                    End If
                Else
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select ri.indentno,ri.indentDt,ri.pesoDt,ri.custname,rp.ptype,rp.bname,rp.psize,rp.reqwt,rp.requnit,rp.remwt,rp.remunit,rp.compFlag from RE11Indent_Prd_Info rp,RE11IndentInfo ri where ri.indentDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and ri.month='" & dtpFromDt.Text.Substring(3, 2) & "' and ri.year='" & dtpFromDt.Text.Substring(6, 4) & "' and ri.custname='" & cboCust.Text & "' and ri.indentno=rp.indentno and ri.indentDt=rp.indentDt and rp.compFlag=ri.compFlag and ri.compFlag='2'"
                    Else
                        sqlQRY = "select ri.indentno,ri.indentDt,ri.pesoDt,ri.custname,rp.ptype,rp.bname,rp.psize,rp.reqwt,rp.requnit,rp.remwt,rp.remunit,rp.compFlag from RE11Indent_Prd_Info rp,RE11IndentInfo ri where ri.indentDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and ri.month='" & dtpFromDt.Text.Substring(3, 2) & "' and ri.year='" & dtpFromDt.Text.Substring(6, 4) & "' and ri.custname='" & cboCust.Text & "' and ri.indentno='" & cboIndent.Text & "' and ri.indentno=rp.indentno and ri.indentDt=rp.indentDt and rp.compFlag=ri.compFlag and ri.compFlag='2'"
                    End If
                End If
            ElseIf cbore11type.Text = "Pending" Then
                If chkAllCust.Checked = True Then
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select ri.indentno,ri.indentDt,ri.pesoDt,ri.custname,rp.ptype,rp.bname,rp.psize,rp.reqwt,rp.requnit,rp.remwt,rp.remunit,rp.compFlag from RE11Indent_Prd_Info rp,RE11IndentInfo ri where ri.indentDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and ri.month='" & dtpFromDt.Text.Substring(3, 2) & "' and ri.year='" & dtpFromDt.Text.Substring(6, 4) & "' and ri.indentno=rp.indentno and ri.indentDt=rp.indentDt and rp.compFlag=ri.compFlag and ri.compFlag in ('1','0')"
                    End If
                Else
                    If chkAllIndent.Checked = True Then
                        sqlQRY = "select ri.indentno,ri.indentDt,ri.pesoDt,ri.custname,rp.ptype,rp.bname,rp.psize,rp.reqwt,rp.requnit,rp.remwt,rp.remunit,rp.compFlag from RE11Indent_Prd_Info rp,RE11IndentInfo ri where ri.indentDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and ri.month='" & dtpFromDt.Text.Substring(3, 2) & "' and ri.year='" & dtpFromDt.Text.Substring(6, 4) & "' and ri.custname='" & cboCust.Text & "' and ri.indentno=rp.indentno and ri.indentDt=rp.indentDt and rp.compFlag=ri.compFlag and ri.compFlag in ('1','0')"
                    Else
                        sqlQRY = "select ri.indentno,ri.indentDt,ri.pesoDt,ri.custname,rp.ptype,rp.bname,rp.psize,rp.reqwt,rp.requnit,rp.remwt,rp.remunit,rp.compFlag from RE11Indent_Prd_Info rp,RE11IndentInfo ri where ri.indentDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and ri.month='" & dtpFromDt.Text.Substring(3, 2) & "' and ri.year='" & dtpFromDt.Text.Substring(6, 4) & "' and ri.custname='" & cboCust.Text & "' and ri.indentno='" & cboIndent.Text & "' and ri.indentno=rp.indentno and ri.indentDt=rp.indentDt and rp.compFlag=ri.compFlag and ri.compFlag in ('1','0')"
                    End If
                End If
            End If
        End If

        Try
            reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptRE11Report.rdlc"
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
    End Sub
End Class