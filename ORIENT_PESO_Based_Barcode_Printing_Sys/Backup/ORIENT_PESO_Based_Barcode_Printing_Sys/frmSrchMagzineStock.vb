Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel
Public Class frmSrchMagzineStock
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con2 As SqlConnection = New SqlConnection(conStr)
    Dim con3 As SqlConnection = New SqlConnection(conStr)
    Dim Q1 As String = ""

    Public Sub load_Stock_data()
        Try
            Q1 = "select * from Stock_Search"
            con.Open()
            Dim adp As New SqlDataAdapter(Q1, con)
            Dim ds As New DataSet
            adp.Fill(ds, "Stock")
            dgvStockData.DataSource = ds.Tables(0)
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

    Public Sub fill_BrandName()
        Try
            Dim q As String = "select distinct bname from BrandMaster"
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

    Public Sub fill_BrandID()
        Try
            Dim q As String = "select bid from BrandMaster where bname='" & cbobname.Text.ToUpper.Trim & "'"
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
            Dim q As String = "select distinct psize from ProductMaster where bname='" & cbobname.Text.ToUpper.Trim & "' and bid='" & txtbid.Text & "'"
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

    Public Sub fill_ProductDetails()
        Try
            Dim q As String = "select psizecode from ProductMaster where psize='" & cbopsize.Text.ToUpper.Trim & "' and bname='" & cbobname.Text.ToUpper.Trim & "' and bid='" & txtbid.Text & "'"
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

    Public Sub clear()
        cbobname.Text = ""
        cboMAG.Text = ""
        cbopsize.Text = ""
        cbobname.Enabled = False
        cboMAG.Enabled = False
        cbopsize.Enabled = False
        gbUnderMAG.Enabled = False
        chkAllMag.Checked = True
        chkbrand.Checked = False
        chkMAG.Checked = False
        chkpsize.Checked = False
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
    End Sub

    Private Sub chkMAG_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkMAG.CheckedChanged
        If chkMAG.Checked = True Then
            chkAllMag.Enabled = True
        Else
            chkAllMag.Checked = True
            chkAllMag.Enabled = False
            cboMAG.Enabled = False
        End If
    End Sub

    Private Sub chkAllMag_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAllMag.CheckedChanged
        If chkAllMag.Checked = True Then
            cboMAG.Text = ""
            cboMAG.Enabled = False
        Else
            cboMAG.Text = ""
            cboMAG.Enabled = True
        End If
    End Sub

    Private Sub chkbrand_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkbrand.CheckedChanged
        If chkbrand.Checked = True Then
            cbobname.Enabled = True
            cbobname.Text = ""
        Else
            cbobname.Enabled = False
            cbobname.Text = ""
        End If
    End Sub

    Private Sub chkpsize_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkpsize.CheckedChanged
        If chkpsize.Checked = True Then
            cbopsize.Text = ""
            cbopsize.Enabled = True
        Else
            cbopsize.Text = ""
            cbopsize.Enabled = False
        End If
    End Sub

    Private Sub frmSrchMagzineStock_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_BrandName()
        Call fill_MAG()
    End Sub

    Private Sub cbobname_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbobname.SelectedIndexChanged
        If cbobname.Text <> "" Then
            Call fill_BrandID()
            Call fill_ProductSize()
        End If
    End Sub

    Private Sub cbopsize_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbopsize.SelectedIndexChanged
        If cbopsize.Text <> "" Then
            Call fill_ProductDetails()
        End If
    End Sub

    Private Sub pbSrch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbSrch.Click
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
            If chkAllMag.Checked = True Then
                Dim mag, brand, bid, psize, sizecode, unit As String
                Dim wt, qty As Integer
                Try
                    Dim qmag As String = "select distinct mcode from MagazineMaster"
                    Dim cmag As SqlCommand = New SqlCommand(qmag, con2)
                    con2.Open()
                    Dim rmag = cmag.ExecuteReader
                    While rmag.Read
                        mag = rmag.GetValue(0)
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
                                        Dim q1 As String = "insert into Stock_Search values('" & mag.Trim & "','" & brand & "','" & bid & "','" & psize & "','" & sizecode & "'," & (wt * qty) & ",'" & unit & "')"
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
                Dim brand, bid, psize, sizecode, unit As String
                Dim wt, qty As Integer
                Try
                    Dim q As String = "select distinct brandname,brandID,prdSize,psizecode from Magzine_Stock where magname='" & cboMAG.Text.Trim & "'"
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
                            Exit Sub
                        End Try

                        Try
                            Dim q1 As String = "select count(*) from Magzine_Stock where stock='1' and magname='" & cboMAG.Text.ToUpper.Trim & "' and brandname='" & brand & "' and brandID='" & bid & "' and prdSize='" & psize & "' and psizecode='" & sizecode & "'"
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
                            Exit Sub
                        End Try


                        Try
                            Dim q1 As String = "insert into Stock_Search values('" & cboMAG.Text.ToUpper.Trim & "','" & brand & "','" & bid & "','" & psize & "','" & sizecode & "'," & (wt * qty) & ",'" & unit & "')"
                            Dim cm As SqlCommand = New SqlCommand(q1, con1)
                            con1.Open()
                            cm.ExecuteNonQuery()
                            con1.Close()
                        Catch ex As Exception
                            con1.Close()
                            con.Close()
                            Exit Sub
                        End Try
                    End While
                    con.Close()
                Catch ex As Exception
                    con.Close()
                    Exit Sub
                End Try
            End If
        End If
        Call load_Stock_data()
    End Sub
End Class