Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel

Public Class frmManual_MAG_Allot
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

    Private Sub btnAllot_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnAllot.Click
        If cboBrandName.Text <> "" And cboMAG.Text <> "" And cboProductSize.Text <> "" And txtBrandID.Text <> "" And txtSizeCode.Text <> "" Then
            If dgvRE2Data.RowCount > 0 Then
                If MsgBox("Are you sure ? Do you want to Allot MAG: " & cboMAG.Text & " to selected boxes???", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then
                    For i = 0 To dgvRE2Data.RowCount - 1
                        If dgvRE2Data.Item(0, i).Value = True Then
                            Try
                                Dim barcode As String = dgvRE2Data.Item(1, i).Value
                                Dim flag As Integer = 0
                                Dim q As String
                                Dim com As SqlCommand
                                Try
                                    q = "select * from Magzine_Stock where L1Barcode='" & barcode & "'"
                                    com = New SqlCommand(q, con)
                                    con.Open()
                                    Dim rr = com.ExecuteReader
                                    If rr.Read Then
                                        flag = 1
                                    Else
                                        flag = 0
                                    End If
                                    con.Close()
                                Catch ex As Exception
                                    MsgBox(ex.Message)
                                    con.Close()
                                    Exit Sub
                                End Try


                                If flag = 0 Then
                                    Try
                                        q = "insert into Magzine_Stock values('" & barcode & "','" & cboMAG.Text & "','" & cboBrandName.Text & "','" & txtBrandID.Text & "','" & cboProductSize.Text & "','" & txtSizeCode.Text & "','1','" & dtpallotDt.Text & "','" & dtpallotDt.Text.Substring(3, 2) & "','" & dtpallotDt.Text.Substring(6, 4) & "','0','0')"
                                        com = New SqlCommand(q, con)
                                        con.Open()
                                        com.ExecuteNonQuery()
                                        con.Close()

                                        'q = "update L1BarcodeGeneration set mflag='1' where L1barcode='" & barcode & "'"
                                        'com = New SqlCommand(q, con)
                                        'con.Open()
                                        'com.ExecuteNonQuery()
                                        'con.Close()
                                    Catch ex As Exception
                                        MsgBox(ex.Message)
                                        con.Close()
                                        Exit Sub
                                    End Try
                                End If
                            Catch ex As Exception
                                con.Close()
                                Exit Sub
                            End Try
                        End If
                    Next
                    MsgBox("Magazine Allottment Done Successfully!", MsgBoxStyle.Information)
                    Call load_data()
                End If
            End If
        End If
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

    Public Sub fill_BrandName()
        Try
            Dim q As String = "select distinct bname from ProductMaster where ptypecode='" & cboPlantCode.Text.ToUpper & "' and ptype='" & cboPlantName.Text.ToUpper.Trim & "'"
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

    Private Sub cboBrandName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboBrandName.SelectedIndexChanged
        If cboBrandName.Text <> "" Then
            Call fill_BrandID()
            Call fill_ProductSize()
        End If
    End Sub

    Public Sub fill_ProductSize()
        Try
            Dim q As String = "select distinct psize from ProductMaster where bname='" & cboBrandName.Text.ToUpper.Trim & "' and ptype='" & cboPlantName.Text & "' and ptypecode='" & cboPlantCode.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            cboProductSize.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader()
            While rd.Read
                cboProductSize.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmManual_MAG_Allot_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_MFGLPlantName()
        Call fill_MAG()
    End Sub

    Public Sub fill_MAG()
        Try
            Dim q As String = "select distinct mcode from MagazineMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            cboMAG.Items.Clear()
            While rd.Read
                cboMAG.Items.Add(rd.GetValue(0).ToString.Trim)
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub cboProductSize_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboProductSize.SelectedIndexChanged
        If cboProductSize.Text <> "" Then
            Call fill_SizeCode()
        End If
    End Sub

    Public Sub fill_SizeCode()
        Try
            Dim q As String = "select psizecode from ProductMaster where psize='" & cboProductSize.Text & "' and bname='" & cboBrandName.Text.ToUpper.Trim & "' and bid='" & txtBrandID.Text & "'"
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

    Public Sub clear()
        cboBrandName.Text = ""
        cboMAG.Text = ""
        cboPlantCode.Text = ""
        cboPlantName.Text = ""
        cboProductSize.Text = ""
        txtSelBoxes.Text = "0"
        txtSelQty.Text = "0"
        txtBrandID.Text = ""
        txtDDtot.Text = ""
        txtDDtotQty.Text = ""
        txtSizeCode.Text = ""
    End Sub

    Private Sub btnreset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnreset.Click
        Call clear()
        Call load_data()
    End Sub

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select distinct bd.L1barcode,bd.L1Netwt,bd.L1Netunit from L1BarcodeGeneration bd,Magzine_Stock ms where ms.L1Barcode<>bd.L1Barcode and bd.mfgDt='" & dtpmfgDt.Text & "' and bd.plantname='" & cboPlantName.Text & "' and bd.pcode='" & cboPlantCode.Text & "' and bd.brandname='" & cboBrandName.Text & "' and bd.brandID='" & txtBrandID.Text & "' and bd.productSize='" & cboProductSize.Text & "' and bd.psizeCode='" & txtSizeCode.Text & "'"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "BarcodeData")
            dgvRE2Data.DataSource = ds.Tables(0)
            con.Close()

            txtDDtot.Text = dgvRE2Data.RowCount
            Dim qty As Double
            For i As Integer = 0 To dgvRE2Data.RowCount - 1
                qty += Convert.ToDouble(dgvRE2Data.Item(2, i).Value)
            Next
            txtDDtotQty.Text = qty
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub btnFetchData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFetchData.Click
        Call load_data()
    End Sub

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

    Private Sub chkAll_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAll.CheckedChanged
        If chkAll.Checked = True Then
            For i As Integer = 0 To dgvRE2Data.RowCount - 1
                dgvRE2Data.Item(0, i).Value = True
            Next
            dgvRE2Data.Refresh()
        Else
            For i As Integer = 0 To dgvRE2Data.RowCount - 1
                dgvRE2Data.Item(0, i).Value = False
            Next
            dgvRE2Data.Refresh()
        End If
    End Sub

    Private Sub dgvRE2Data_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvRE2Data.CellClick
        Try
            Dim row = dgvRE2Data.SelectedRows
            Dim count As Integer = 0
            Dim qty As Double = 0.0
            For i As Integer = 0 To row.Count - 1
                row.Item(i).Cells(0).Value = True
            Next

            For i As Integer = 0 To dgvRE2Data.RowCount - 1
                If dgvRE2Data.Item(0, i).Value = True Then
                    count += 1
                    qty += Convert.ToDouble(row.Item(i).Cells(2).Value)
                End If
            Next

            txtSelBoxes.Text = count.ToString
            txtSelQty.Text = qty.ToString
        Catch ex As Exception
        End Try
    End Sub

    Private Sub dgvRE2Data_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvRE2Data.CellContentClick

    End Sub
End Class