Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Microsoft.Reporting.WinForms

Public Class frmStorageReportUtility
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con2 As SqlConnection = New SqlConnection(conStr)

    Dim reportPath As String = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptProductionReport.rdlc"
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
        da.Fill(ds, "Stock_Search")
        sReportDataSource.Name = "DataSet1_Stock_Search"
        sReportDataSource.Value = ds.Tables(0)
        frmPrintReport.ReportViewer1.LocalReport.DataSources.Add(sReportDataSource)
        frmPrintReport.ReportViewer1.LocalReport.EnableExternalImages = True
        frmPrintReport.ReportViewer1.RefreshReport()
        sqlQRY = ""
    End Sub

    Sub viewreports_DET()
        ds = New DataSet
        da = New SqlDataAdapter(sqlQRY, con)
        da.Fill(ds, "Magzine_Stock_Detailed")
        sReportDataSourceDET.Name = "DataSet1_Magzine_Stock_Detailed"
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
        If rbtnMagQty.Checked = True Then
            Try
                Dim q As String = "delete from Stock_Search"
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try

            If chkMAG.Checked = True Then
                If chkAllBrand.Checked = True Then
                    If chkAllPrdSize.Checked = True Then
                        Dim mag, magLic, brand, bid, psize, sizecode, unit As String
                        Dim wt, qty As Double
                        Try
                            Dim qmag As String = "select distinct mcode,licno from MagazineMaster"
                            Dim cmag As SqlCommand = New SqlCommand(qmag, con2)
                            con2.Open()
                            Dim rmag = cmag.ExecuteReader
                            While rmag.Read
                                mag = rmag.GetValue(0)
                                magLic = rmag.GetValue(1)
                                Try
                                    Dim q As String = "select distinct brandname,brandID,prdSize,psizecode from Magzine_Stock where magname='" & mag.Trim & "'"
                                    Dim com As SqlCommand = New SqlCommand(q, con)
                                    con.Open()
                                    Dim rd = com.ExecuteReader
                                    While rd.Read
                                        brand = rd.GetValue(0)
                                        bid = rd.GetValue(1)
                                        psize = rd.GetValue(2)
                                        sizecode = rd.GetValue(3)
                                        Try
                                            Dim q1 As String = "select L1netwt,unit from ProductMaster where bname='" & brand & "' and bid='" & bid & "' and psize='" & psize & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                wt = rm.GetValue(0)
                                                unit = rm.GetValue(1)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        Try
                                            Dim q1 As String = "select count(*) from Magzine_Stock where stock='1' and magname='" & mag.Trim & "' and brandname='" & brand & "' and brandID='" & bid & "' and prdSize='" & psize & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                qty = rm.GetValue(0)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        If qty <> 0 Then
                                            Try
                                                Dim q1 As String = "insert into Stock_Search values('" & mag.Trim & " : " & magLic.Trim & "','" & brand & "','" & bid & "','" & psize & "','" & sizecode & "'," & (wt * (qty * 1.0)) & ",'" & unit & "'," & qty & ")"
                                                Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                                con1.Open()
                                                cm.ExecuteNonQuery()
                                                con1.Close()
                                            Catch ex As Exception
                                                con1.Close()
                                                con.Close()
                                                con2.Close()

                                                Exit Sub
                                            End Try
                                        End If
                                    End While
                                    con.Close()
                                Catch ex As Exception
                                    con.Close()
                                    con1.Close()
                                End Try
                            End While
                            con2.Close()
                        Catch ex As Exception
                            con.Close()
                            con2.Close()
                            Exit Sub
                        End Try
                    End If
                Else
                    If chkAllPrdSize.Checked = True Then
                        Dim mag, magLic, bid, psize, sizecode, unit As String
                        Dim wt, qty As Double
                        Try
                            Dim qmag As String = "select distinct mcode,licno from MagazineMaster"
                            Dim cmag As SqlCommand = New SqlCommand(qmag, con2)
                            con2.Open()
                            Dim rmag = cmag.ExecuteReader
                            While rmag.Read
                                mag = rmag.GetValue(0)
                                magLic = rmag.GetValue(1)
                                Try
                                    Dim q As String = "select distinct prdSize,psizecode,brandID from Magzine_Stock where magname='" & mag.Trim & "' and brandname='" & cboBrand.Text & "'"
                                    Dim com As SqlCommand = New SqlCommand(q, con)
                                    con.Open()
                                    Dim rd = com.ExecuteReader
                                    While rd.Read
                                        psize = rd.GetValue(0)
                                        sizecode = rd.GetValue(1)
                                        bid = rd.GetValue(2)
                                        Try
                                            Dim q1 As String = "select L1netwt,unit from ProductMaster where bname='" & cboBrand.Text & "' and psize='" & psize & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                wt = rm.GetValue(0)
                                                unit = rm.GetValue(1)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        Try
                                            Dim q1 As String = "select count(*) from Magzine_Stock where stock='1' and magname='" & mag.Trim & "' and brandname='" & cboBrand.Text & "' and prdSize='" & psize & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                qty = rm.GetValue(0)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        If qty <> 0 Then
                                            Try
                                                Dim q1 As String = "insert into Stock_Search values('" & mag.Trim & " : " & magLic.Trim & "','" & cboBrand.Text & "','" & bid & "','" & psize & "','" & sizecode & "'," & (wt * (qty * 1.0)) & ",'" & unit & "'," & qty & ")"
                                                Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                                con1.Open()
                                                cm.ExecuteNonQuery()
                                                con1.Close()
                                            Catch ex As Exception
                                                con1.Close()
                                                con.Close()
                                                con2.Close()

                                                Exit Sub
                                            End Try
                                        End If
                                    End While
                                    con.Close()
                                Catch ex As Exception
                                    con.Close()
                                    con1.Close()
                                End Try
                            End While
                            con2.Close()
                        Catch ex As Exception
                            con.Close()
                            con2.Close()
                            Exit Sub
                        End Try
                    Else
                        Dim mag, magLic, bid, sizecode, unit As String
                        Dim wt, qty As Double
                        Try
                            Dim qmag As String = "select distinct mcode,licno from MagazineMaster"
                            Dim cmag As SqlCommand = New SqlCommand(qmag, con2)
                            con2.Open()
                            Dim rmag = cmag.ExecuteReader
                            While rmag.Read
                                mag = rmag.GetValue(0)
                                magLic = rmag.GetValue(1)
                                Try
                                    Dim q As String = "select distinct psizecode,brandID from Magzine_Stock where magname='" & mag.Trim & "' and brandname='" & cboBrand.Text & "' and prdSize='" & cbopsize.Text & "'"
                                    Dim com As SqlCommand = New SqlCommand(q, con)
                                    con.Open()
                                    Dim rd = com.ExecuteReader
                                    While rd.Read
                                        sizecode = rd.GetValue(0)
                                        bid = rd.GetValue(1)
                                        Try
                                            Dim q1 As String = "select L1netwt,unit from ProductMaster where bname='" & cboBrand.Text & "' and psize='" & cbopsize.Text & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                wt = rm.GetValue(0)
                                                unit = rm.GetValue(1)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        Try
                                            Dim q1 As String = "select count(*) from Magzine_Stock where stock='1' and magname='" & mag.Trim & "' and brandname='" & cboBrand.Text & "' and prdSize='" & cbopsize.Text & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                qty = rm.GetValue(0)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        If qty <> 0 Then
                                            Try
                                                Dim q1 As String = "insert into Stock_Search values('" & mag.Trim & " : " & magLic & "','" & cboBrand.Text & "','" & bid & "','" & cbopsize.Text & "','" & sizecode & "'," & (wt * (qty * 1.0)) & ",'" & unit & "'," & qty & ")"
                                                Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                                con1.Open()
                                                cm.ExecuteNonQuery()
                                                con1.Close()
                                            Catch ex As Exception
                                                con1.Close()
                                                con.Close()
                                                con2.Close()

                                                Exit Sub
                                            End Try
                                        End If
                                    End While
                                    con.Close()
                                Catch ex As Exception
                                    con.Close()
                                    con1.Close()
                                End Try
                            End While
                            con2.Close()
                        Catch ex As Exception
                            con.Close()
                            con2.Close()
                            Exit Sub
                        End Try
                    End If
                End If
            Else 'specific mag wise
                If chkAllBrand.Checked = True Then
                    If chkAllPrdSize.Checked = True Then
                        Dim mag, magLic, brand, bid, psize, sizecode, unit As String
                        Dim wt, qty As Double
                        Try
                            Dim qmag As String = "select distinct mcode,licno from MagazineMaster where mcode='" & cboMAG.Text & "'"
                            Dim cmag As SqlCommand = New SqlCommand(qmag, con2)
                            con2.Open()
                            Dim rmag = cmag.ExecuteReader
                            While rmag.Read
                                mag = rmag.GetValue(0)
                                magLic = rmag.GetValue(1)
                                Try
                                    Dim q As String = "select distinct brandname,brandID,prdSize,psizecode from Magzine_Stock where magname='" & mag.Trim & "'"
                                    Dim com As SqlCommand = New SqlCommand(q, con)
                                    con.Open()
                                    Dim rd = com.ExecuteReader
                                    While rd.Read
                                        brand = rd.GetValue(0)
                                        bid = rd.GetValue(1)
                                        psize = rd.GetValue(2)
                                        sizecode = rd.GetValue(3)
                                        Try
                                            Dim q1 As String = "select L1netwt,unit from ProductMaster where bname='" & brand & "' and bid='" & bid & "' and psize='" & psize & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                wt = rm.GetValue(0)
                                                unit = rm.GetValue(1)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        Try
                                            Dim q1 As String = "select count(*) from Magzine_Stock where stock='1' and magname='" & mag.Trim & "' and brandname='" & brand & "' and brandID='" & bid & "' and prdSize='" & psize & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                qty = rm.GetValue(0)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        If qty <> 0 Then
                                            Try
                                                Dim q1 As String = "insert into Stock_Search values('" & mag.Trim & " : " & magLic & "','" & brand & "','" & bid & "','" & psize & "','" & sizecode & "'," & (wt * (qty * 1.0)) & ",'" & unit & "'," & qty & ")"
                                                Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                                con1.Open()
                                                cm.ExecuteNonQuery()
                                                con1.Close()
                                            Catch ex As Exception
                                                con1.Close()
                                                con.Close()
                                                con2.Close()

                                                Exit Sub
                                            End Try
                                        End If
                                    End While
                                    con.Close()
                                Catch ex As Exception
                                    con.Close()
                                    con1.Close()
                                End Try
                            End While
                            con2.Close()
                        Catch ex As Exception
                            con.Close()
                            con2.Close()
                            Exit Sub
                        End Try
                    End If
                Else
                    If chkAllPrdSize.Checked = True Then
                        Dim mag, magLic, bid, psize, sizecode, unit As String
                        Dim wt, qty As Double
                        Try
                            Dim qmag As String = "select distinct mcode,licno from MagazineMaster where mcode='" & cboMAG.Text & "'"
                            Dim cmag As SqlCommand = New SqlCommand(qmag, con2)
                            con2.Open()
                            Dim rmag = cmag.ExecuteReader
                            While rmag.Read
                                mag = rmag.GetValue(0)
                                magLic = rmag.GetValue(1)
                                Try
                                    Dim q As String = "select distinct prdSize,psizecode,brandID from Magzine_Stock where magname='" & mag.Trim & "' and brandname='" & cboBrand.Text & "'"
                                    Dim com As SqlCommand = New SqlCommand(q, con)
                                    con.Open()
                                    Dim rd = com.ExecuteReader
                                    While rd.Read
                                        psize = rd.GetValue(0)
                                        sizecode = rd.GetValue(1)
                                        bid = rd.GetValue(2)
                                        Try
                                            Dim q1 As String = "select L1netwt,unit from ProductMaster where bname='" & cboBrand.Text & "' and psize='" & psize & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                wt = rm.GetValue(0)
                                                unit = rm.GetValue(1)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        Try
                                            Dim q1 As String = "select count(*) from Magzine_Stock where stock='1' and magname='" & mag.Trim & "' and brandname='" & cboBrand.Text & "' and prdSize='" & psize & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                qty = rm.GetValue(0)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        If qty <> 0 Then
                                            Try
                                                Dim q1 As String = "insert into Stock_Search values('" & mag.Trim & " : " & magLic & "','" & cboBrand.Text & "','" & bid & "','" & psize & "','" & sizecode & "'," & (wt * (qty * 1.0)) & ",'" & unit & "'," & qty & ")"
                                                Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                                con1.Open()
                                                cm.ExecuteNonQuery()
                                                con1.Close()
                                            Catch ex As Exception
                                                con1.Close()
                                                con.Close()
                                                con2.Close()

                                                Exit Sub
                                            End Try
                                        End If
                                    End While
                                    con.Close()
                                Catch ex As Exception
                                    con.Close()
                                    con1.Close()
                                End Try
                            End While
                            con2.Close()
                        Catch ex As Exception
                            con.Close()
                            con2.Close()
                            Exit Sub
                        End Try
                    Else
                        Dim mag, magLic, bid, sizecode, unit As String
                        Dim wt, qty As Double
                        Try
                            Dim qmag As String = "select distinct mcode,licno from MagazineMaster where mcode='" & cboMAG.Text & "'"
                            Dim cmag As SqlCommand = New SqlCommand(qmag, con2)
                            con2.Open()
                            Dim rmag = cmag.ExecuteReader
                            While rmag.Read
                                mag = rmag.GetValue(0)
                                magLic = rmag.GetValue(1)
                                Try
                                    Dim q As String = "select distinct psizecode,brandID from Magzine_Stock where magname='" & mag.Trim & "' and brandname='" & cboBrand.Text & "' and prdSize='" & cbopsize.Text & "'"
                                    Dim com As SqlCommand = New SqlCommand(q, con)
                                    con.Open()
                                    Dim rd = com.ExecuteReader
                                    While rd.Read
                                        sizecode = rd.GetValue(0)
                                        bid = rd.GetValue(1)
                                        Try
                                            Dim q1 As String = "select L1netwt,unit from ProductMaster where bname='" & cboBrand.Text & "' and psize='" & cbopsize.Text & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                wt = rm.GetValue(0)
                                                unit = rm.GetValue(1)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        Try
                                            Dim q1 As String = "select count(*) from Magzine_Stock where stock='1' and magname='" & mag.Trim & "' and brandname='" & cboBrand.Text & "' and prdSize='" & cbopsize.Text & "' and psizecode='" & sizecode & "'"
                                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                            con1.Open()
                                            Dim rm = cm.ExecuteReader()
                                            If rm.Read Then
                                                qty = rm.GetValue(0)
                                            End If
                                            con1.Close()
                                        Catch ex As Exception
                                            con1.Close()
                                            con.Close()
                                            con2.Close()
                                            Exit Sub
                                        End Try

                                        If qty <> 0 Then
                                            Try
                                                Dim q1 As String = "insert into Stock_Search values('" & mag.Trim & " : " & magLic & "','" & cboBrand.Text & "','" & bid & "','" & cbopsize.Text & "','" & sizecode & "'," & (wt * (qty * 1.0)) & ",'" & unit & "'," & qty & ")"
                                                Dim cm As SqlCommand = New SqlCommand(q1, con1)
                                                con1.Open()
                                                cm.ExecuteNonQuery()
                                                con1.Close()
                                            Catch ex As Exception
                                                con1.Close()
                                                con.Close()
                                                con2.Close()

                                                Exit Sub
                                            End Try
                                        End If
                                    End While
                                    con.Close()
                                Catch ex As Exception
                                    con.Close()
                                    con1.Close()
                                End Try
                            End While
                            con2.Close()
                        Catch ex As Exception
                            con.Close()
                            con2.Close()
                            Exit Sub
                        End Try
                    End If
                End If
            End If

            Try

                sqlQRY = "select * from Stock_Search"
                reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptMagzineSummaryReport.rdlc"
                frmPrintReport.ReportViewer1.Reset()
                frmPrintReport.ReportViewer1.LocalReport.ReportEmbeddedResource = reportPath

                Dim imgCon As New ImageConverter()
                Dim arrPic As Byte() = DirectCast(imgCon.ConvertTo(pb.BackgroundImage, GetType(Byte())), Byte())
                Dim sIMGBASE64 As String = Convert.ToBase64String(arrPic)
                params1(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_1", sIMGBASE64)
                params(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_0", dtpDt.Text)

                frmPrintReport.ReportViewer1.LocalReport.SetParameters(params)
                frmPrintReport.ReportViewer1.LocalReport.SetParameters(params1)
                Call viewreports()
                frmPrintReport.Show()
            Catch ex As Exception
            End Try
        ElseIf rbtnDetailed.Checked = True Then
            If chkMAG.Checked = True Then
                If chkAllBrand.Checked = True Then
                    If chkAllPrdSize.Checked = True Then
                        sqlQRY = "select ms.L1Barcode as L1Barcode,(ms.magname+' : '+mm.licno) as magname,ms.brandname as brandname,ms.brandID as brandID,ms.prdSize as prdSize,ms.psizecode as psizecode,bg.L1Netwt as Qty,bg.L1Netunit as unit from Magzine_Stock ms,L1BarcodeGeneration bg,MagazineMaster mm group by ms.magname,ms.brandname,ms.brandID,ms.prdSize,ms.psizecode,ms.L1Barcode,bg.L1barcode,bg.L1Netwt,bg.L1Netunit,ms.stock,mm.mcode,mm.licno having mm.mcode=ms.magname and ms.L1Barcode=bg.L1barcode and ms.stock='1' order by ms.magname"
                    End If
                Else
                    If chkAllPrdSize.Checked = True Then
                        sqlQRY = "select ms.L1Barcode as L1Barcode,(ms.magname+' : '+mm.licno) as magname,ms.brandname as brandname,ms.brandID as brandID,ms.prdSize as prdSize,ms.psizecode as psizecode,bg.L1Netwt as Qty,bg.L1Netunit as unit from Magzine_Stock ms,L1BarcodeGeneration bg,MagazineMaster mm group by ms.magname,ms.brandname,ms.brandID,ms.prdSize,ms.psizecode,ms.L1Barcode,bg.L1barcode,bg.L1Netwt,bg.L1Netunit,ms.stock,mm.mcode,mm.licno having mm.mcode=ms.magname and ms.L1Barcode=bg.L1barcode and ms.stock='1' and ms.brandname='" & cboBrand.Text & "' order by ms.magname"
                    Else
                        sqlQRY = "select ms.L1Barcode as L1Barcode,(ms.magname+' : '+mm.licno) as magname,ms.brandname as brandname,ms.brandID as brandID,ms.prdSize as prdSize,ms.psizecode as psizecode,bg.L1Netwt as Qty,bg.L1Netunit as unit from Magzine_Stock ms,L1BarcodeGeneration bg,MagazineMaster mm group by ms.magname,ms.brandname,ms.brandID,ms.prdSize,ms.psizecode,ms.L1Barcode,bg.L1barcode,bg.L1Netwt,bg.L1Netunit,ms.stock,mm.mcode,mm.licno having mm.mcode=ms.magname and ms.L1Barcode=bg.L1barcode and ms.stock='1' and ms.brandname='" & cboBrand.Text & "' and ms.prdSize='" & cbopsize.Text & "' order by ms.magname"
                    End If
                End If
            Else
                If chkAllBrand.Checked = True Then
                    If chkAllPrdSize.Checked = True Then
                        sqlQRY = "select ms.L1Barcode as L1Barcode,(ms.magname+' : '+mm.licno) as magname,ms.brandname as brandname,ms.brandID as brandID,ms.prdSize as prdSize,ms.psizecode as psizecode,bg.L1Netwt as Qty,bg.L1Netunit as unit from Magzine_Stock ms,L1BarcodeGeneration bg,MagazineMaster mm group by ms.magname,ms.brandname,ms.brandID,ms.prdSize,ms.psizecode,ms.L1Barcode,bg.L1barcode,bg.L1Netwt,bg.L1Netunit,ms.stock,mm.mcode,mm.licno having mm.mcode=ms.magname and ms.L1Barcode=bg.L1barcode and ms.stock='1' and ms.magname='" & cboMAG.Text & "' order by ms.magname"
                    End If
                Else
                    If chkAllPrdSize.Checked = True Then
                        sqlQRY = "select ms.L1Barcode as L1Barcode,(ms.magname+' : '+mm.licno) as magname,ms.brandname as brandname,ms.brandID as brandID,ms.prdSize as prdSize,ms.psizecode as psizecode,bg.L1Netwt as Qty,bg.L1Netunit as unit from Magzine_Stock ms,L1BarcodeGeneration bg,MagazineMaster mm group by ms.magname,ms.brandname,ms.brandID,ms.prdSize,ms.psizecode,ms.L1Barcode,bg.L1barcode,bg.L1Netwt,bg.L1Netunit,ms.stock,mm.mcode,mm.licno having mm.mcode=ms.magname and ms.L1Barcode=bg.L1barcode and ms.stock='1' and ms.brandname='" & cboBrand.Text & "' and ms.magname='" & cboMAG.Text & "' order by ms.magname"
                    Else
                        sqlQRY = "select ms.L1Barcode as L1Barcode,(ms.magname+' : '+mm.licno) as magname,ms.brandname as brandname,ms.brandID as brandID,ms.prdSize as prdSize,ms.psizecode as psizecode,bg.L1Netwt as Qty,bg.L1Netunit as unit from Magzine_Stock ms,L1BarcodeGeneration bg,MagazineMaster mm group by ms.magname,ms.brandname,ms.brandID,ms.prdSize,ms.psizecode,ms.L1Barcode,bg.L1barcode,bg.L1Netwt,bg.L1Netunit,ms.stock,mm.mcode,mm.licno having mm.mcode=ms.magname and ms.L1Barcode=bg.L1barcode and ms.stock='1' and ms.brandname='" & cboBrand.Text & "' and ms.prdSize='" & cbopsize.Text & "' and ms.magname='" & cboMAG.Text & "' order by ms.magname"
                    End If
                End If
            End If
            reportPath = "ORIENT_PESO_Based_Barcode_Printing_Sys.rptMagzineDetailedReport.rdlc"
            frmPrintReport.ReportViewer1.Reset()
            frmPrintReport.ReportViewer1.LocalReport.ReportEmbeddedResource = reportPath

            Dim imgCon As New ImageConverter()
            Dim arrPic As Byte() = DirectCast(imgCon.ConvertTo(pb.BackgroundImage, GetType(Byte())), Byte())
            Dim sIMGBASE64 As String = Convert.ToBase64String(arrPic)
            params1(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_1", sIMGBASE64)
            params(0) = New Microsoft.Reporting.WinForms.ReportParameter("Report_Parameter_0", dtpDt.Text)

            frmPrintReport.ReportViewer1.LocalReport.SetParameters(params)
            frmPrintReport.ReportViewer1.LocalReport.SetParameters(params1)
            Call viewreports_DET()
            frmPrintReport.Show()
        End If
    End Sub

    Public Sub fill_BRAND()
        Try
            Dim q As String = "select distinct bname from ProductMaster"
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
            Dim q As String = "select distinct psize from ProductMaster where bname='" & cboBrand.Text & "'"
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

    Private Sub frmStorageReportUtility_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_MAG()
        Call fill_BRAND()
    End Sub

    Private Sub cboBrand_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboBrand.SelectedIndexChanged
        If cboBrand.Text <> "" Then
            Call fill_PRODUCT_SIZE()
        End If
    End Sub
End Class