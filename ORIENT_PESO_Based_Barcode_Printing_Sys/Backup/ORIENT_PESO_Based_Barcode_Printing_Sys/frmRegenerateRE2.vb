Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel
Public Class frmRegenerateRE2
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Public Sub fill_MFGLPlantName()
        Try
            Dim q As String = "select distinct pname from PlantMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboPlantName.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboPlantName.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_MFGPlantCode()
        Try
            Dim q As String = "select distinct pcode from PlantMaster where pname='" & cboPlantName.Text.ToUpper.Trim & "'"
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

    Public Sub load_data()
        Dim DDMMYYYY = dtpmfgDt.Text.Substring(0, 2) & dtpmfgDt.Text.Substring(3, 2) & dtpmfgDt.Text.Substring(8, 2).Trim
        Try
            con.Open()
            Dim sql As String = ""
            If chkallbox.Checked = True Then
                sql = "select distinct bd.L1 as L1Barcode,bd.L2 as L2Barcode from barcodedatafinal bd,Magzine_Stock ms where ms.magname='" & cboMAG.Text & "' and ms.L1Barcode=bd.L1 and ms.L1Barcode like '%" & DDMMYYYY & "%" & txtBrandID.Text & "%" & cboPlantCode.Text & "%'  AND bd.RE2='1' and ms.RE2='1' order by bd.L1"
            Else
                sql = "select distinct bd.L1 as L1Barcode,bd.L2 as L2Barcode from barcodedatafinal bd,Magzine_Stock ms where ms.magname='" & cboMAG.Text & "' and ms.L1Barcode=bd.L1 and ms.L1Barcode like '%" & DDMMYYYY & "%" & txtBrandID.Text & "%" & cboPlantCode.Text & "%'  AND bd.RE2='1' and ms.RE2='1' and convert(int,SUBSTRING(ms.L1Barcode,22,7)) between convert(int," & txtFromCase.Text & ") and convert(int," & txtToCase.Text & ") order by bd.L1"
            End If
            Dim adp As New SqlDataAdapter(Sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "BarcodeData")
            dgvRE2Data.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        Try
            con.Open()
            Dim sql As String = ""
            If chkallbox.Checked = True Then
                sql = "select bd.L1,bd.L2,bd.L31,bd.L31srno,bd.noofL3,bd.L3200,bd.L3200srno from L1L2L3_Map bd,Magzine_Stock ms where ms.magname='" & cboMAG.Text & "' and ms.L1Barcode=bd.L1 and ms.L1Barcode like '%" & DDMMYYYY & "%" & txtBrandID.Text & "%" & cboPlantCode.Text & "%'  AND bd.RE2='1' and ms.RE2='1' order by bd.L1"
            Else
                sql = "select bd.L1,bd.L2,bd.L31,bd.L31srno,bd.noofL3,bd.L3200,bd.L3200srno from L1L2L3_Map bd,Magzine_Stock ms where ms.magname='" & cboMAG.Text & "' and ms.L1Barcode=bd.L1 and ms.L1Barcode like '%" & DDMMYYYY & "%" & txtBrandID.Text & "%" & cboPlantCode.Text & "%'  AND bd.RE2='1' and ms.RE2='1' and convert(int,SUBSTRING(ms.L1Barcode,22,7)) between convert(int," & txtFromCase.Text & ") and convert(int," & txtToCase.Text & ") order by bd.L1"
            End If
            Dim adp As New SqlDataAdapter(Sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "BarcodeData")
            dgvL1dt.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        Try
            con.Open()
            Dim sql As String = ""
            If chkallbox.Checked = True Then
                sql = "select count(distinct ms.L1Barcode) as L1Barcode from Magzine_Stock ms where ms.magname='" & cboMAG.Text & "' and ms.L1Barcode like '%" & DDMMYYYY & "%" & txtBrandID.Text & "%" & cboPlantCode.Text & "%'  AND ms.RE2='1'"
            Else
                sql = "select count(distinct ms.L1Barcode) as L1Barcode from Magzine_Stock ms where ms.magname='" & cboMAG.Text & "' and ms.L1Barcode like '%" & DDMMYYYY & "%" & txtBrandID.Text & "%" & cboPlantCode.Text & "%'  AND ms.RE2='1' and convert(int,SUBSTRING(ms.L1Barcode,22,7)) between convert(int," & txtFromCase.Text & ") and convert(int," & txtToCase.Text & ")"
            End If
            Dim cc = New SqlCommand(Sql, con)
            Dim rc = cc.ExecuteReader
            If rc.Read Then
                txttotL1.Text = rc.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        Try
            Dim sql As String = ""
            If chkallbox.Checked = True Then
                sql = "select distinct ms.magname from Magzine_Stock ms where ms.magname='" & cboMAG.Text & "' and ms.L1Barcode like '%" & DDMMYYYY & "%" & txtBrandID.Text & "%" & cboPlantCode.Text & "%'  AND ms.RE2='1'"
            Else
                sql = "select distinct ms.magname from Magzine_Stock ms where ms.magname='" & cboMAG.Text & "' and ms.L1Barcode like '%" & DDMMYYYY & "%" & txtBrandID.Text & "%" & cboPlantCode.Text & "%'  AND ms.RE2='1' and convert(int,SUBSTRING(ms.L1Barcode,22,7)) between convert(int," & txtFromCase.Text & ") and convert(int," & txtToCase.Text & ")"
            End If
            Dim com As SqlCommand = New SqlCommand(Sql, con)
            lstUnloadMAG.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            While rd.Read
                lstUnloadMAG.Items.Add(rd.GetValue(0).ToString)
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
            con.Open()
            cboMAG.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader()
            While rd.Read
                cboMAG.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_MAGLicno()
        Try
            Dim q As String = "select licno from MagazineMaster where mcode='" & cboMAG.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            If rd.Read Then
                txtMAGCode.Text = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_BrandName()
        Try
            Dim q As String = "select distinct bname from BrandMaster where pcode='" & cboPlantCode.Text.ToUpper & "' and pname='" & cboPlantName.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboBrandName.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboBrandName.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_BrandID()
        Try
            Dim q As String = "select bid from BrandMaster where bname='" & cboBrandName.Text.ToUpper.Trim & "' and pcode='" & cboPlantCode.Text.ToUpper.Trim & "' and pname='" & cboPlantName.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            If rd.Read Then
                txtBrandID.Text = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmRegenerateRE2_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call load_data()
        Call fill_MFGLPlantName()
    End Sub

    Private Sub cboPlantName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantName.SelectedIndexChanged
        If cboPlantName.Text <> "" Then
            Call fill_MFGPlantCode()
        End If
    End Sub

    Private Sub cboPlantCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantCode.SelectedIndexChanged
        If cboPlantCode.Text <> "" Then
            Call fill_BrandName()
        End If
    End Sub

    Private Sub cboBrandName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboBrandName.SelectedIndexChanged
        If cboBrandName.Text <> "" Then
            Call fill_BrandID()
            Call fill_MAG()
        End If
    End Sub

    Private Sub btnFetchData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFetchData.Click
        If cboBrandName.Text <> "" And txtBrandID.Text <> "" And cboPlantCode.Text <> "" And cboPlantName.Text <> "" And cboMAG.Text <> "" And txtMAGCode.Text <> "" Then
            Call load_data()
        End If
    End Sub
    Dim ORIG_L3_BAR As String

    Private Sub btnExcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnExcel.Click
        Try
            Dim xlApp As Excel.Application
            Dim xlWorkBook As Excel.Workbook
            Dim xlWorkSheet As Excel.Worksheet
            Dim misValue As Object = System.Reflection.Missing.Value


            xlApp = New Excel.ApplicationClass
            xlWorkBook = xlApp.Workbooks.Add(misValue)
            xlWorkSheet = xlWorkBook.Sheets("Sheet1")

            For i As Integer = 0 To dgvRE2Data.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvRE2Data.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvRE2Data.RowCount - 1
                For j As Integer = 0 To dgvRE2Data.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvRE2Data.Item(j, i).Value.ToString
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
        cboBrandName.Text = ""
        cboPlantCode.Text = ""
        cboPlantName.Text = ""
        cboMAG.Text = ""
        txtBrandID.Text = ""
        txtMAGCode.Text = ""
    End Sub

    Private Sub btnreset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnreset.Click
        Call clear()
        Call load_data()
    End Sub

    Private Sub cboMAG_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboMAG.SelectedIndexChanged
        If cboMAG.Text <> "" Then
            Call fill_MAGLicno()
        End If
    End Sub

    Private Sub btnRE2csv_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRE2csv.Click
        If dgvRE2Data.RowCount > 0 Then
            If sfdiag.ShowDialog = Windows.Forms.DialogResult.OK Then
                Try
                    Dim data As String = ""

                    For i As Integer = 0 To dgvRE2Data.RowCount - 1

                        If cboPlantCode.Text = "G2" And ((txtBrandID.Text = "1114") Or (txtBrandID.Text = "1384") Or (txtBrandID.Text = "1115")) Then
                            'FOR EMULSION SMALL CARTRIDGE CONSIDER L3 FROM ... TO BUT IN SAME FASHION AS LIVE
                            Dim fromL3 As Long
                            Dim ToL3 As Long
                            Dim L1_BAR, L2_BAR, L3_BAR As String
                            fromL3 = 0
                            ToL3 = 0
                            L1_BAR = ""
                            L2_BAR = ""
                            L3_BAR = ""
                            ORIG_L3_BAR = ""

                            Try
                                Dim q As String = "select L1,L2,L3 from BarcodeDatafinal WHERE L1='" & dgvRE2Data.Item(0, i).Value.ToString.Trim & "' ORDER BY L1,L2,L3"
                                Dim com As SqlCommand = New SqlCommand(q, con)
                                con.Open()
                                Dim rd = com.ExecuteReader
                                Dim itr As Integer = 0
                                While rd.Read
                                    L1_BAR = rd.GetValue(0)
                                    L2_BAR = rd.GetValue(1)
                                    ORIG_L3_BAR = rd.GetValue(2).ToString.Substring(0, 8)

                                    If itr = 0 Then
                                        'from
                                        fromL3 = rd.GetValue(2).ToString.Substring(8).Trim
                                    ElseIf itr = 1 Then
                                        'to
                                        ToL3 = rd.GetValue(2).ToString.Substring(8).Trim
                                    End If
                                    itr += 1
                                End While
                                con.Close()

                                'ready with from and to l3 for current L1
                                'prepare in between barcodes and write to CSV
                                For ptr As Integer = fromL3 To ToL3
                                    L3_BAR = ""

                                    If ptr.ToString.Length = 1 Then
                                        L3_BAR = "00000000000000" & ptr
                                    ElseIf ptr.ToString.Length = 2 Then
                                        L3_BAR = "0000000000000" & ptr
                                    ElseIf ptr.ToString.Length = 3 Then
                                        L3_BAR = "000000000000" & ptr
                                    ElseIf ptr.ToString.Length = 4 Then
                                        L3_BAR = "00000000000" & ptr
                                    ElseIf ptr.ToString.Length = 5 Then
                                        L3_BAR = "0000000000" & ptr
                                    ElseIf ptr.ToString.Length = 6 Then
                                        L3_BAR = "000000000" & ptr
                                    ElseIf ptr.ToString.Length = 7 Then
                                        L3_BAR = "00000000" & ptr
                                    ElseIf ptr.ToString.Length = 8 Then
                                        L3_BAR = "0000000" & ptr
                                    ElseIf ptr.ToString.Length = 9 Then
                                        L3_BAR = "000000" & ptr
                                    ElseIf ptr.ToString.Length = 10 Then
                                        L3_BAR = "00000" & ptr
                                    ElseIf ptr.ToString.Length = 11 Then
                                        L3_BAR = "0000" & ptr
                                    ElseIf ptr.ToString.Length = 12 Then
                                        L3_BAR = "000" & ptr
                                    ElseIf ptr.ToString.Length = 13 Then
                                        L3_BAR = "00" & ptr
                                    ElseIf ptr.ToString.Length = 14 Then
                                        L3_BAR = "0" & ptr
                                    ElseIf ptr.ToString.Length = 15 Then
                                        L3_BAR = ptr
                                    End If

                                    'FINAL L3 BARCODE FORMAT
                                    L3_BAR = ORIG_L3_BAR & L3_BAR

                                    data += L1_BAR & "," & L2_BAR & "," & L3_BAR & vbCrLf

                                Next

                                If i = dgvRE2Data.RowCount - 1 Then
                                    Dim otrim() As Char = {vbCr, vbLf}
                                    data = data.TrimEnd(otrim)
                                End If
                            Catch ex As Exception
                                MsgBox(ex.Message)
                                con.Close()
                                Exit Sub
                            End Try

                        ElseIf cboPlantName.Text = "DETONATING FUSE" Then


                            'FOR EMULSION SMALL CARTRIDGE CONSIDER L3 FROM ... TO BUT IN SAME FASHION AS LIVE
                            Dim fromL3 As Long
                            Dim ToL3 As Long
                            Dim L1_BAR, L2_BAR, L3_BAR As String
                            fromL3 = 0
                            ToL3 = 0
                            L1_BAR = ""
                            L2_BAR = ""
                            L3_BAR = ""
                            ORIG_L3_BAR = ""

                            Try
                                Dim q As String = "select L1,L2,L3 from BarcodeDatafinal WHERE L1='" & dgvRE2Data.Item(0, i).Value.ToString.Trim & "' ORDER BY L1,L2,L3"
                                Dim com As SqlCommand = New SqlCommand(q, con)
                                con.Open()
                                Dim rd = com.ExecuteReader
                                Dim itr As Integer = 0
                                While rd.Read
                                    L1_BAR = rd.GetValue(0)
                                    L2_BAR = rd.GetValue(1)
                                    ORIG_L3_BAR = rd.GetValue(2).ToString.Substring(0, 8)

                                    If itr = 0 Then
                                        'from
                                        fromL3 = rd.GetValue(2).ToString.Substring(8).Trim
                                    ElseIf itr = 1 Then
                                        'to
                                        ToL3 = rd.GetValue(2).ToString.Substring(8).Trim
                                    End If
                                    itr += 1

                                    If itr Mod 2 = 0 Then
                                        For ptr As Integer = fromL3 To ToL3
                                            L3_BAR = ""

                                            If ptr.ToString.Length = 1 Then
                                                L3_BAR = "00000000000000" & ptr
                                            ElseIf ptr.ToString.Length = 2 Then
                                                L3_BAR = "0000000000000" & ptr
                                            ElseIf ptr.ToString.Length = 3 Then
                                                L3_BAR = "000000000000" & ptr
                                            ElseIf ptr.ToString.Length = 4 Then
                                                L3_BAR = "00000000000" & ptr
                                            ElseIf ptr.ToString.Length = 5 Then
                                                L3_BAR = "0000000000" & ptr
                                            ElseIf ptr.ToString.Length = 6 Then
                                                L3_BAR = "000000000" & ptr
                                            ElseIf ptr.ToString.Length = 7 Then
                                                L3_BAR = "00000000" & ptr
                                            ElseIf ptr.ToString.Length = 8 Then
                                                L3_BAR = "0000000" & ptr
                                            ElseIf ptr.ToString.Length = 9 Then
                                                L3_BAR = "000000" & ptr
                                            ElseIf ptr.ToString.Length = 10 Then
                                                L3_BAR = "00000" & ptr
                                            ElseIf ptr.ToString.Length = 11 Then
                                                L3_BAR = "0000" & ptr
                                            ElseIf ptr.ToString.Length = 12 Then
                                                L3_BAR = "000" & ptr
                                            ElseIf ptr.ToString.Length = 13 Then
                                                L3_BAR = "00" & ptr
                                            ElseIf ptr.ToString.Length = 14 Then
                                                L3_BAR = "0" & ptr
                                            ElseIf ptr.ToString.Length = 15 Then
                                                L3_BAR = ptr
                                            End If

                                            'FINAL L3 BARCODE FORMAT
                                            L3_BAR = ORIG_L3_BAR & L3_BAR

                                            data += L1_BAR & "," & L2_BAR & "," & L3_BAR & vbCrLf
                                        Next

                                        itr = 0

                                    End If

                                End While
                                con.Close()

                                'ready with from and to l3 for current L1
                                'prepare in between barcodes and write to CSV




                                If i = dgvRE2Data.RowCount - 1 Then
                                    Dim otrim() As Char = {vbCr, vbLf}
                                    data = data.TrimEnd(otrim)
                                End If
                            Catch ex As Exception
                                MsgBox(ex.Message)
                                con.Close()
                                Exit Sub
                            End Try



                        Else
                            'REST

                            Dim q As String = "select bd.L1,bd.L2,bd.L3 from BarcodeDatafinal bd where bd.L1='" & dgvRE2Data.Item(0, i).Value.ToString.Trim & "' order by bd.L1,bd.L2,bd.L3"
                            Dim com As SqlCommand = New SqlCommand(q, con)
                            con.Open()
                            Dim rd = com.ExecuteReader
                            While rd.Read
                                Dim L1_BAR As String = rd.GetValue(0).ToString.Trim
                                Dim L2_BAR As String = rd.GetValue(1).ToString.Trim
                                Dim L3_BAR As String = rd.GetValue(2).ToString.Trim
                                data += L1_BAR & "," & L2_BAR & "," & L3_BAR & vbCrLf
                            End While
                            con.Close()

                            If i = dgvL1dt.RowCount - 1 Then
                                Dim otrim() As Char = {vbCr, vbLf}
                                data = data.TrimEnd(otrim)
                            End If
                        End If
                    Next
                    Try
                        Dim path As String = sfdiag.FileName.ToString
                        Dim wr As New IO.StreamWriter(path & ".csv")
                        wr.Write(data)
                        wr.Close()

                        MsgBox("RE2 CSV file generated successfuuly! at LOC: " & path & ".csv", MsgBoxStyle.Information, "RE2 File Generation")
                        Dim dt As String = Date.Now.Date
                        dt = dt.Replace("/", "")
                        If Directory.Exists(Application.StartupPath & "\RE2\" & dt & "\" & cboPlantName.Text) Then
                            wr = New IO.StreamWriter(Application.StartupPath & "\RE2\" & dt & "\" & cboPlantName.Text & "\RE2_" & cboMAG.Text.Trim & "_" & dtpmfgDt.Text.Substring(0, 2) & dtpmfgDt.Text.Substring(3, 2) & dtpmfgDt.Text.Substring(6, 4) & "_" & txtBrandID.Text & "_" & (CInt(Math.Ceiling(Rnd() * 200000)) + 1).ToString & ".csv")
                            wr.Write(data)
                            wr.Close()
                            Call load_data()
                        Else
                            Directory.CreateDirectory(Application.StartupPath & "\RE2\" & dt & "\" & cboPlantName.Text)

                            wr = New IO.StreamWriter(Application.StartupPath & "\RE2\" & dt & "\" & cboPlantName.Text & "\RE2_" & cboMAG.Text.Trim & "_" & dtpmfgDt.Text.Substring(0, 2) & dtpmfgDt.Text.Substring(3, 2) & dtpmfgDt.Text.Substring(6, 4) & "_" & txtBrandID.Text & "_" & (CInt(Math.Ceiling(Rnd() * 200000)) + 1).ToString & ".csv")
                            wr.Write(data)
                            wr.Close()
                            Call load_data()
                        End If
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        Exit Sub
                    End Try

                Catch ex As Exception
                    MsgBox(ex.Message)
                End Try
            End If
        End If
        dgvL1dt.DataSource = Nothing
        dgvRE2Data.DataSource = Nothing
        dgvL1dt.Refresh()
        dgvRE2Data.Refresh()
    End Sub

    Private Sub chkallbox_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkallbox.CheckedChanged
        If chkallbox.Checked = True Then
            lblFcase.Visible = False
            lblTcase.Visible = False
            txtFromCase.Visible = False
            txtToCase.Visible = False
            lbltotcs.Visible = False
        Else
            lblFcase.Visible = True
            lblTcase.Visible = True
            txtFromCase.Visible = True
            lbltotcs.Visible = True
            txtToCase.Visible = True
        End If
    End Sub
End Class