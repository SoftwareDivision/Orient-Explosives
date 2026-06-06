Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel
Public Class frmRE12FileGeneration
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con2 As SqlConnection = New SqlConnection(conStr)

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select distinct dt.L1Barcode,dt.brand,dt.psize,dt.magname,dt.indentno,dt.truckno,dt.dispDt from Magzine_Stock bd,Dispatch_Transaction dt where dt.indentno='" & txtindentno.Text.ToUpper & "' and dt.brand='" & cboBrandName.Text & "' and dt.magname='" & cboMAG.Text & "' and dt.dispDt='" & dtpDispDt.Text & "' and dt.L1Barcode=bd.L1Barcode and bd.RE2='1' and dt.RE12='0' order by dt.L1Barcode"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "BarcodeData")
            dgvRE2Data.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        'summary
        Dim brand, psize As String
        Dim count As Integer = 0
        lstDisSummary.Items.Clear()
        Try
            Dim sql As String = "select distinct dt.brand,dt.psize from Dispatch_Transaction dt where dt.indentno='" & txtindentno.Text.ToUpper & "' and dt.dispDt='" & dtpDispDt.Text & "' and dt.RE12='0'"
            Dim com = New SqlCommand(sql, con1)
            con1.Open()
            Dim rd = com.ExecuteReader
            While rd.Read
                brand = rd.GetValue(0)
                psize = rd.GetValue(1)
                Try
                    Dim q As String = "select count(distinct dt.L1Barcode) from Dispatch_Transaction dt where dt.brand='" & brand & "' and dt.psize='" & psize & "' and dt.indentno='" & txtindentno.Text.ToUpper & "' and dt.dispDt='" & dtpDispDt.Text & "' and dt.RE12='0'"
                    Dim cc = New SqlCommand(q, con2)
                    con2.Open()
                    Dim r = cc.ExecuteReader
                    If r.Read Then
                        count = r.GetValue(0)
                        lstDisSummary.Items.Add(brand & " : " & psize & " : " & count)
                    End If
                    con2.Close()
                Catch ex As Exception
                    con2.Close()
                End Try
            End While
            con1.Close()
        Catch ex As Exception
            con1.Close()
        End Try

        Try
            Dim sql As String = "select distinct dt.magname from Dispatch_Transaction dt where dt.indentno='" & txtindentno.Text.ToUpper & "' and dt.brand='" & cboBrandName.Text & "' and dt.dispDt='" & dtpDispDt.Text & "' and dt.RE12='0' order by dt.magname"
            Dim com As SqlCommand = New SqlCommand(sql, con)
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

    Public Sub clear()
        txtindentno.Text = "RE-11/"
        txtBrandID.Text = ""

    End Sub

    Private Sub frmRE12FileGeneration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call load_data()
        txtindentno.Focus()
    End Sub

    Private Sub btnreset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnreset.Click
        Call clear()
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

    Private Sub btnRE12csv_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRE12csv.Click
        If dgvRE2Data.RowCount > 0 Then
            If sfdiag.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim data As String = ""
                Dim totWtDIS As Double = 0.0

                For i As Integer = 0 To dgvRE2Data.RowCount - 1
                    If i = (dgvRE2Data.RowCount - 1) Then
                        data += dgvRE2Data.Item(0, i).Value & ",,"
                    Else
                        data += dgvRE2Data.Item(0, i).Value & ",," & vbCrLf
                    End If

                    'data += dgvRE2Data.Item(0, i).Value & ",," & vbCrLf
                    '                    data += dgvRE2Data.Item(0, i).Value & "," & dgvRE2Data.Item(1, i).Value & "," & dgvRE2Data.Item(2, i).Value & vbCrLf
                Next

                Try
                    Dim path As String = sfdiag.FileName.ToString
                    Dim wr As New IO.StreamWriter(path & ".csv")
                    wr.Write(data)
                    wr.Close()

                    MsgBox("RE12 CSV file generated successfuuly! at LOC: " & path & ".csv", MsgBoxStyle.Information, "RE12 File Generation")

                    Dim dt As String = Date.Now.Date
                    dt = dt.Replace("/", "")
                    If Directory.Exists(Application.StartupPath & "\RE12\" & dt) Then
                        wr = New IO.StreamWriter(Application.StartupPath & "\RE12\" & dt & "\RE12_" & cboMAG.Text.Trim & "_" & dtpDispDt.Text.Substring(0, 2) & dtpDispDt.Text.Substring(3, 2) & dtpDispDt.Text.Substring(6, 4) & "_" & txtindentno.Text.ToUpper.Replace("/", "") & "_" & (CInt(Math.Ceiling(Rnd() * 200000)) + 1).ToString & ".csv")
                        wr.Write(data)
                        wr.Close()
                        Call load_data()
                    Else
                        Directory.CreateDirectory(Application.StartupPath & "\RE12\" & dt)

                        wr = New IO.StreamWriter(Application.StartupPath & "\RE12\" & dt & "\RE12_" & cboMAG.Text.Trim & "_" & dtpDispDt.Text.Substring(0, 2) & dtpDispDt.Text.Substring(3, 2) & dtpDispDt.Text.Substring(6, 4) & "_" & txtindentno.Text.ToUpper.Replace("/", "") & "_" & (CInt(Math.Ceiling(Rnd() * 200000)) + 1).ToString & ".csv")
                        wr.Write(data)
                        wr.Close()
                        Call load_data()
                    End If
                Catch ex As Exception
                    MsgBox(ex.Message)
                    Exit Sub
                End Try

                totWtDIS = 0.0
                For j As Integer = 0 To dgvRE2Data.RowCount - 1
                    Try
                        Dim sql As String = "select DISTINCT dt.brand,dt.psize from Dispatch_Transaction dt where dt.indentno='" & txtindentno.Text.ToUpper & "' and dt.dispDt='" & dtpDispDt.Text & "' and dt.RE12='0' AND dt.L1Barcode='" & dgvRE2Data.Item(0, j).Value.ToString.Trim & "'"
                        Dim cu = New SqlCommand(sql, con)
                        con.Open()
                        Dim ru = cu.ExecuteReader
                        While ru.Read
                            Dim q = "select L1Netwt from L1BarcodeGeneration where L1barcode='" & dgvRE2Data.Item(0, j).Value.ToString.Trim & "'"
                            Dim com = New SqlCommand(q, con1)
                            con1.Open()
                            Dim r = com.ExecuteReader()
                            If r.Read Then
                                totWtDIS = r.GetValue(0)
                                con1.Close()

                                Dim qu As String = "update RE11Indent_Prd_Info set remwt=remwt-" & totWtDIS & ",compFlag='1' where indentno='" & txtindentno.Text.ToUpper & "' and bname='" & ru.GetValue(0) & "' and psize='" & ru.GetValue(1) & "'"
                                Dim cc = New SqlCommand(qu, con1)
                                con1.Open()
                                cc.ExecuteNonQuery()
                                con1.Close()

                                qu = "update RE11IndentInfo set compFlag='1' where indentno='" & txtindentno.Text.ToUpper & "'"
                                cc = New SqlCommand(qu, con1)
                                con1.Open()
                                cc.ExecuteNonQuery()
                                con1.Close()
                            End If
                            r.Close()
                            con1.Close()
                        End While
                        con.Close()
                    Catch ex As Exception
                        con.Close()
                        con1.Close()
                    End Try
                Next

                For i As Integer = 0 To dgvRE2Data.RowCount - 1
                    Try
                        Dim q As String = "update Dispatch_Transaction set RE12='1' where L1Barcode='" & dgvRE2Data.Item(0, i).Value & "'"
                        Dim com = New SqlCommand(q, con)
                        con.Open()
                        com.ExecuteNonQuery()
                        con.Close()

                        q = "update Magzine_Stock set stock='0',RE12='1' where L1Barcode='" & dgvRE2Data.Item(0, i).Value & "'"
                        com = New SqlCommand(q, con)
                        con.Open()
                        com.ExecuteNonQuery()
                        con.Close()

                        q = "update barcodedatafinal set RE12='1' where L1='" & dgvRE2Data.Item(0, i).Value & "'"
                        com = New SqlCommand(q, con)
                        con.Open()
                        com.ExecuteNonQuery()
                        con.Close()
                    Catch ex As Exception
                        con.Close()
                    End Try
                Next

                Dim flag As Integer = 1
                Try
                    Dim q As String = "select * from RE11Indent_Prd_Info where indentno='" & txtindentno.Text.ToUpper & "' and remwt<>0"
                    Dim com = New SqlCommand(q, con)
                    con.Open()
                    Dim rd = com.ExecuteReader
                    While rd.Read
                        flag = 0
                    End While
                    con.Close()


                    If flag = 1 Then
                        Try
                            Dim qu As String = "update RE11Indent_Prd_Info set compFlag='2' where indentno='" & txtindentno.Text.ToUpper & "'"
                            Dim cu = New SqlCommand(qu, con)
                            con.Open()
                            cu.ExecuteNonQuery()
                            con.Close()

                            qu = "update RE11IndentInfo set compFlag='2' where indentno='" & txtindentno.Text.ToUpper & "'"
                            cu = New SqlCommand(qu, con)
                            con.Open()
                            cu.ExecuteNonQuery()
                            con.Close()

                            MsgBox("RE-11 Indent No.: " & txtindentno.Text.ToUpper & " shipment completed Successfully!", MsgBoxStyle.Information, "Info")
                        Catch ex As Exception
                            con.Close()
                        End Try
                    Else
                        MsgBox("RE-11 Indent No.: " & txtindentno.Text.ToUpper & " shipment partly-completed Successfully!", MsgBoxStyle.Information, "Info")
                    End If
                Catch ex As Exception
                    con.Close()
                End Try
            End If
        Else
            MsgBox("No Data Present to generate RE-12 for selected RE-11 Indent!", MsgBoxStyle.Exclamation, "No Data!")
        End If
        Call load_data()
    End Sub

    Private Sub btnRE12txt_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRE12txt.Click
        If dgvRE2Data.RowCount > 0 Then
            sfdiag.Filter = "*.txt|All files (*.*)"
            If sfdiag.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim data As String = ""

                For i As Integer = 0 To dgvRE2Data.RowCount - 1
                    data += dgvRE2Data.Item(0, i).Value & ",," & vbCrLf
                    '                    data += dgvRE2Data.Item(0, i).Value & "," & dgvRE2Data.Item(1, i).Value & "," & dgvRE2Data.Item(2, i).Value & vbCrLf
                Next
                Dim path As String = sfdiag.FileName.ToString
                Dim wr As New IO.StreamWriter(path & ".txt")
                wr.Write(data)
                wr.Close()
                MsgBox("RE12 text file generated successfuuly! at LOC: " & path & ".txt", MsgBoxStyle.Information, "RE12 File Generation")
            End If
        End If
    End Sub

    Private Sub btnFetchData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFetchData.Click
        If txtindentno.Text.ToUpper <> "" And txtindentno.Text.ToUpper <> "RE-11/" Then
            Call load_data()
        Else
            MsgBox("Enter RE-11 Indent No.", MsgBoxStyle.Exclamation, "Indent Selection")
        End If
    End Sub

    Public Sub fill_BrandName()
        Try
            Dim q As String = "select distinct dt.brand from Dispatch_Transaction dt where dt.indentno='" & txtindentno.Text.ToUpper & "' and dt.dispDt='" & dtpDispDt.Text & "' and dt.RE12='0'"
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
            Dim q As String = "select bid from BrandMaster where bname='" & cboBrandName.Text.ToUpper.Trim & "'"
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

    Public Sub fill_MAG()
        Try
            Dim q As String = "select distinct dt.magname from Dispatch_Transaction dt where dt.indentno='" & txtindentno.Text.ToUpper & "' and dt.dispDt='" & dtpDispDt.Text & "' and dt.RE12='0' order by dt.magname"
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
                txtMAGLicno.Text = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub txtindentno_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtindentno.KeyPress
        If Convert.ToInt32(e.KeyChar) = 13 Then
            Call fill_BrandName()
        End If
    End Sub

    Private Sub cboBrandName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboBrandName.SelectedIndexChanged
        If cboBrandName.Text <> "" Then
            Call fill_BrandID()
            Call fill_MAG()
        End If
    End Sub

    Private Sub cboMAG_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboMAG.SelectedIndexChanged
        If cboMAG.Text <> "" Then
            Call fill_MAGLicno()
        End If
    End Sub
End Class