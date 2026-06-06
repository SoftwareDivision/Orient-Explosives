Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Microsoft.Reporting.WinForms

Public Class frmProductionReportUtility
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con2 As SqlConnection = New SqlConnection(conStr)
    Dim con3 As SqlConnection = New SqlConnection(conStr)

    Dim reportPath As String = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptProductionReport.rdlc"
    Dim sReportDataSource As New ReportDataSource
    Dim sReportDataSourceSummary As New ReportDataSource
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
        da.Fill(ds, "L1BarcodeGeneration")
        sReportDataSource.Name = "DataSet1_L1BarcodeGeneration"
        sReportDataSource.Value = ds.Tables(0)
        frmPrintReport.ReportViewer1.LocalReport.DataSources.Add(sReportDataSource)
        frmPrintReport.ReportViewer1.LocalReport.EnableExternalImages = True
        frmPrintReport.ReportViewer1.RefreshReport()
        sqlQRY = ""
    End Sub

    Sub viewreportsSummary()
        ds = New DataSet
        da = New SqlDataAdapter(sqlQRY, con)
        da.Fill(ds, "ProductionSummary")
        sReportDataSource.Name = "DataSet1_ProductionSummary"
        sReportDataSource.Value = ds.Tables(0)
        frmPrintReport.ReportViewer1.LocalReport.DataSources.Add(sReportDataSource)
        frmPrintReport.ReportViewer1.LocalReport.EnableExternalImages = True
        frmPrintReport.ReportViewer1.RefreshReport()
        sqlQRY = ""
    End Sub

    Private Sub btnFetch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFetch.Click
        Try
            If rbtnDetailed.Checked = True Then
                'date wise
                If chkAllPlant.Checked = True Then
                    If chkAllShift.Checked = True Then
                        If chkAllBrand.Checked = True Then
                            If chkAllPrdSize.Checked = True Then
                                sqlQRY = "select L1barcode,plantname,brandname,brandID,productSize,psizeCode,L1Netwt,L1Netunit from L1BarcodeGeneration group by brandname,brandID,productSize,psizeCode,plantname,L1barcode,L1Netwt,L1Netunit,mfgDt,month,GenYear having mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "'"
                            End If
                        End If
                    Else
                        If chkAllBrand.Checked = True Then
                            If chkAllPrdSize.Checked = True Then
                                sqlQRY = "select L1barcode,plantname,brandname,brandID,productSize,psizeCode,L1Netwt,L1Netunit from L1BarcodeGeneration group by brandname,brandID,productSize,psizeCode,plantname,L1barcode,L1Netwt,L1Netunit,mfgDt,month,GenYear,shift having mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "' and shift='" & cboShift.Text & "'"
                            End If
                        End If
                    End If
                Else
                    If chkAllShift.Checked = True Then
                        If chkAllBrand.Checked = True Then
                            If chkAllPrdSize.Checked = True Then
                                sqlQRY = "select L1barcode,plantname,brandname,brandID,productSize,psizeCode,L1Netwt,L1Netunit from L1BarcodeGeneration group by brandname,brandID,productSize,psizeCode,plantname,L1barcode,L1Netwt,L1Netunit,mfgDt,month,GenYear having mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "' and plantname='" & cboPlant.Text & "'"
                            End If
                        Else
                            If chkAllPrdSize.Checked = True Then
                                sqlQRY = "select L1barcode,plantname,brandname,brandID,productSize,psizeCode,L1Netwt,L1Netunit from L1BarcodeGeneration group by brandname,brandID,productSize,psizeCode,plantname,L1barcode,L1Netwt,L1Netunit,mfgDt,month,GenYear having mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "' and brandname='" & cboBrand.Text & "' and plantname='" & cboPlant.Text & "'"
                            Else
                                sqlQRY = "select L1barcode,plantname,brandname,brandID,productSize,psizeCode,L1Netwt,L1Netunit from L1BarcodeGeneration group by brandname,brandID,productSize,psizeCode,plantname,L1barcode,L1Netwt,L1Netunit,mfgDt,month,GenYear having mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "' and brandname='" & cboBrand.Text & "' and productSize='" & cbopsize.Text & "' and plantname='" & cboPlant.Text & "'"
                            End If
                        End If
                    Else
                        If chkAllBrand.Checked = True Then
                            If chkAllPrdSize.Checked = True Then
                                sqlQRY = "select L1barcode,plantname,brandname,brandID,productSize,psizeCode,L1Netwt,L1Netunit from L1BarcodeGeneration group by brandname,brandID,productSize,psizeCode,plantname,L1barcode,L1Netwt,L1Netunit,mfgDt,month,GenYear,shift having mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "' and shift='" & cboShift.Text & "' and plantname='" & cboPlant.Text & "'"
                            End If
                        Else
                            If chkAllPrdSize.Checked = True Then
                                sqlQRY = "select L1barcode,plantname,brandname,brandID,productSize,psizeCode,L1Netwt,L1Netunit from L1BarcodeGeneration group by brandname,brandID,productSize,psizeCode,plantname,L1barcode,L1Netwt,L1Netunit,mfgDt,month,GenYear,shift having mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "' and brandname='" & cboBrand.Text & "' and shift='" & cboShift.Text & "' and plantname='" & cboPlant.Text & "'"
                            Else
                                sqlQRY = "select L1barcode,plantname,brandname,brandID,productSize,psizeCode,L1Netwt,L1Netunit from L1BarcodeGeneration group by brandname,brandID,productSize,psizeCode,plantname,L1barcode,L1Netwt,L1Netunit,mfgDt,month,GenYear,shift having mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "' and brandname='" & cboBrand.Text & "' and productSize='" & cbopsize.Text & "' and shift='" & cboShift.Text & "' and plantname='" & cboPlant.Text & "'"
                            End If
                        End If
                    End If
                End If

                reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptProductionReport.rdlc"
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
                Dim qd = "delete from ProductionSummary"
                Dim cd = New SqlCommand(qd, con)
                con.Open()
                cd.ExecuteNonQuery()
                con.Close()

                qd = "delete from ProductionSummaryF"
                cd = New SqlCommand(qd, con)
                con.Open()
                cd.ExecuteNonQuery()
                con.Close()
                'date wise
                If chkAllPlant.Checked = True Then
                    If chkAllShift.Checked = True Then
                        If chkAllBrand.Checked = True Then
                            If chkAllPrdSize.Checked = True Then
                                Dim q = "insert into ProductionSummary select plantname,brandname as brand,productSize as psize,count(L1barcode) as boxes,sum(L1Netwt) as wt,L1Netunit as unit,shift from L1BarcodeGeneration group by brandname,productSize,plantname,shift,L1Netunit,mfgDt,month,GenYear having mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "'"
                                Dim cc = New SqlCommand(q, con1)
                                con1.Open()
                                cc.ExecuteNonQuery()
                                con1.Close()
                            End If
                        End If
                    Else
                        If chkAllBrand.Checked = True Then
                            If chkAllPrdSize.Checked = True Then
                                Dim q = "insert into ProductionSummary select plantname,brandname as brand,productSize as psize,count(L1barcode) as boxes,sum(L1Netwt) as wt,L1Netunit as unit,shift from L1BarcodeGeneration group by brandname,productSize,plantname,shift,L1Netunit,mfgDt,shift,month,GenYear having shift='" & cboShift.Text & "' and mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "' and shift='" & cboShift.Text & "'"
                                Dim cc = New SqlCommand(q, con1)
                                con1.Open()
                                cc.ExecuteNonQuery()
                                con1.Close()
                            End If
                        End If
                    End If
                Else
                    If chkAllShift.Checked = True Then
                        If chkAllBrand.Checked = True Then
                            If chkAllPrdSize.Checked = True Then
                                Dim q = "insert into ProductionSummary select plantname,brandname as brand,productSize as psize,count(L1barcode) as boxes,sum(L1Netwt) as wt,L1Netunit as unit,shift from L1BarcodeGeneration group by brandname,productSize,plantname,shift,L1Netunit,mfgDt,month,GenYear having plantname='" & cboPlant.Text & "' and mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "'"
                                Dim cc = New SqlCommand(q, con1)
                                con1.Open()
                                cc.ExecuteNonQuery()
                                con1.Close()
                            End If
                        Else
                            If chkAllPrdSize.Checked = True Then
                                Dim q = "insert into ProductionSummary select plantname,brandname as brand,productSize as psize,count(L1barcode) as boxes,sum(L1Netwt) as wt,L1Netunit as unit,shift from L1BarcodeGeneration group by brandname,productSize,plantname,shift,L1Netunit,mfgDt,month,GenYear having plantname='" & cboPlant.Text & "' and brandname='" & cboBrand.Text & "' and mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "'"
                                Dim cc = New SqlCommand(q, con1)
                                con1.Open()
                                cc.ExecuteNonQuery()
                                con1.Close()
                            Else
                                Dim q = "insert into ProductionSummary select plantname,brandname as brand,productSize as psize,count(L1barcode) as boxes,sum(L1Netwt) as wt,L1Netunit as unit,shift from L1BarcodeGeneration group by brandname,productSize,plantname,shift,L1Netunit,mfgDt,month,GenYear having plantname='" & cboPlant.Text & "' and brandname='" & cboBrand.Text & "' and productSize='" & cbopsize.Text & "' and mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "'"
                                Dim cc = New SqlCommand(q, con1)
                                con1.Open()
                                cc.ExecuteNonQuery()
                                con1.Close()
                            End If
                        End If
                    Else
                        If chkAllBrand.Checked = True Then
                            If chkAllPrdSize.Checked = True Then
                                Dim q = "insert into ProductionSummary select plantname,brandname as brand,productSize as psize,count(L1barcode) as boxes,sum(L1Netwt) as wt,L1Netunit as unit,shift from L1BarcodeGeneration group by brandname,productSize,plantname,shift,L1Netunit,mfgDt,shift,month,GenYear having shift='" & cboShift.Text & "' and plantname='" & cboPlant.Text & "' and mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "' and shift='" & cboShift.Text & "'"
                                Dim cc = New SqlCommand(q, con1)
                                con1.Open()
                                cc.ExecuteNonQuery()
                                con1.Close()
                            End If
                        Else
                            If chkAllPrdSize.Checked = True Then
                                Dim q = "insert into ProductionSummary select plantname,brandname as brand,productSize as psize,count(L1barcode) as boxes,sum(L1Netwt) as wt,L1Netunit as unit,shift from L1BarcodeGeneration group by brandname,productSize,plantname,shift,L1Netunit,mfgDt,shift,month,GenYear having shift='" & cboShift.Text & "' and plantname='" & cboPlant.Text & "' and brandname='" & cboBrand.Text & "' and mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "' and shift='" & cboShift.Text & "'"
                                Dim cc = New SqlCommand(q, con1)
                                con1.Open()
                                cc.ExecuteNonQuery()
                                con1.Close()
                            Else
                                Dim q = "insert into ProductionSummary select plantname,brandname as brand,productSize as psize,count(L1barcode) as boxes,sum(L1Netwt) as wt,L1Netunit as unit,shift from L1BarcodeGeneration group by brandname,productSize,plantname,shift,L1Netunit,mfgDt,shift,month,GenYear having shift='" & cboShift.Text & "' and plantname='" & cboPlant.Text & "' and brandname='" & cboBrand.Text & "' and productSize='" & cbopsize.Text & "' and mfgDt between '" & dtpFromDt.Text & "' and '" & dtpToDt.Text & "' and month='" & dtpFromDt.Text.Substring(3, 2) & "' and GenYear='" & dtpFromDt.Text.Substring(6, 4) & "' and shift='" & cboShift.Text & "'"
                                Dim cc = New SqlCommand(q, con1)
                                con1.Open()
                                cc.ExecuteNonQuery()
                                con1.Close()
                            End If
                        End If
                    End If
                End If
                Dim pname, sft, bd, psz, box, wt, unit As String
                Try
                    Dim q1 = "select distinct plantname,shift,unit from ProductionSummary"
                    Dim c = New SqlCommand(q1, con)
                    con.Open()
                    Dim r1 = c.ExecuteReader
                    While r1.Read
                        pname = r1.GetValue(0).ToString.Trim
                        sft = r1.GetValue(1).ToString.Trim
                        unit = r1.GetValue(2).ToString.Trim
                        Dim q2 = "select distinct brand,psize from ProductionSummary where plantname='" & pname & "' and shift='" & sft & "' and unit='" & unit & "'"
                        Dim c2 = New SqlCommand(q2, con1)
                        con1.Open()
                        Dim r2 = c2.ExecuteReader
                        While r2.Read
                            bd = r2.GetValue(0).ToString.Trim
                            psz = r2.GetValue(1).ToString.Trim
                            Dim q3 = "select sum(boxes),sum(wt) from ProductionSummary where plantname='" & pname & "' and shift='" & sft & "' and unit='" & unit & "' and brand='" & bd & "' and psize='" & psz & "'"
                            Dim c3 = New SqlCommand(q3, con2)
                            con2.Open()
                            Dim r3 = c3.ExecuteReader
                            If r3.Read Then
                                box = r3.GetValue(0).ToString.Trim
                                wt = r3.GetValue(1).ToString.Trim
                                Dim q4 = "insert into ProductionSummaryF values('" & pname & "','" & bd & "','" & psz & "'," & box & "," & wt & ",'" & unit & "','" & sft & "')"
                                Dim c4 = New SqlCommand(q4, con3)
                                con3.Open()
                                c4.ExecuteNonQuery()
                                con3.Close()
                            End If
                            con2.Close()
                        End While
                        con1.Close()
                    End While
                    con.Close()
                Catch ex As Exception
                    con.Close()
                    con1.Close()
                    con2.Close()
                    con3.Close()
                End Try

                sqlQRY = "select * from ProductionSummaryF"
                reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptProductionSummary.rdlc"
                frmPrintReport.ReportViewer1.Reset()
                frmPrintReport.ReportViewer1.LocalReport.ReportEmbeddedResource = reportPath

                Dim imgCon As New ImageConverter()
                Dim arrPic As Byte() = DirectCast(imgCon.ConvertTo(pb.BackgroundImage, GetType(Byte())), Byte())
                Dim sIMGBASE64 As String = Convert.ToBase64String(arrPic)
                params(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_0", dtpDt.Text)
                params1(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_1", dtpFromDt.Text)
                params2(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_2", dtpToDt.Text)
                params3(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_3", sIMGBASE64)
                If chkAllShift.Checked = True Then
                    params4(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_4", "All")
                Else
                    params4(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_4", cboShift.Text)
                End If

                frmPrintReport.ReportViewer1.LocalReport.SetParameters(params)
                frmPrintReport.ReportViewer1.LocalReport.SetParameters(params1)
                frmPrintReport.ReportViewer1.LocalReport.SetParameters(params2)
                frmPrintReport.ReportViewer1.LocalReport.SetParameters(params3)
                frmPrintReport.ReportViewer1.LocalReport.SetParameters(params4)
                Call viewreportsSummary()
                frmPrintReport.Show()
            End If
        Catch ex As Exception
            con.Close()
            con1.Close()
            con2.Close()
            con3.Close()
        End Try
    End Sub

    Private Sub btnclose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclose.Click
        Me.Close()
    End Sub

    Public Sub fill_SHIFT()
        Try
            Dim q As String = "select distinct shift from ShiftMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboShift.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboShift.Items.Add(rd.GetValue(0).ToString.Trim)
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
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

    Public Sub fill_BRAND()
        Try
            Dim q As String = "select distinct bname from ProductMaster where ptype='" & cboPlant.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboBrand.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboBrand.Items.Add(rd.GetValue(0).ToString.Trim)
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_PRODUCT_SIZE()
        Try
            Dim q As String = "select distinct psize from ProductMaster where bname='" & cboBrand.Text & "' and ptype='" & cboPlant.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cbopsize.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cbopsize.Items.Add(rd.GetValue(0).ToString.Trim)
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmProductionReportUtility_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_SHIFT()
        Call fill_PLANT()
    End Sub

    Private Sub cboBrand_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboBrand.SelectedIndexChanged
        If cboBrand.Text <> "" Then
            Call fill_PRODUCT_SIZE()
        End If
    End Sub

    Private Sub cboPlant_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlant.SelectedIndexChanged
        Call fill_BRAND()
    End Sub
End Class