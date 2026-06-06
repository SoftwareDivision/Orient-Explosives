Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration

Public Class frmReprintL1Barcode
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim printerName As String = app.GetValue("printerName", GetType(String))
    Dim ScriptSEL As String = app.GetValue("L1Printer", GetType(String))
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
        Try
            con.Open()
            Dim sql As String = "select * from L1BarcodeGeneration where mfgDt='" & dtpmfgDt.Text & "' and brandname='" & cboBrandName.Text.ToUpper.Trim & "' and brandID='" & txtBrandID.Text & "' and plantname='" & cboPlantName.Text.ToUpper & "' and pcode='" & cboPlantCode.Text & "' and productSize='" & cboProductSize.Text & "' and psizeCode='" & txtSizeCode.Text & "' order by L1Barcode "
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "L1BarcodeGeneration")
            dgvReprintData.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_data_BARCODE()
        Try
            con.Open()
            Dim sql As String = "select * from L1BarcodeGeneration where L1Barcode='" & txtBarCode.Text.ToUpper.Trim & "'"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "L1BarcodeGeneration")
            dgvReprintData.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub btnFetchData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFetchData.Click
        If cboBrandName.Text <> "" And cboPlantCode.Text <> "" And cboPlantName.Text <> "" And cboProductSize.Text <> "" Then
            Call load_data()
        End If
    End Sub

    Private Sub frmReprintL1Barcode_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_MFGLPlantName()
    End Sub

    Private Sub cboPlantName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantName.SelectedIndexChanged
        If cboPlantName.Text <> "" Then
            Call fill_MFGPlantCode()
        End If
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

    Private Sub cboPlantCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantCode.SelectedIndexChanged
        If cboPlantCode.Text <> "" And cboPlantName.Text <> "" Then
            Call fill_BrandName()
        End If
    End Sub

    Private Sub cboBrandName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboBrandName.SelectedIndexChanged
        If cboBrandName.Text <> "" Then
            Call fill_BrandID()
            Call fill_ProductSize()
        End If
    End Sub

    Public Sub fill_ProductSize()
        Try
            Dim q As String = "select distinct psize from ProductMaster where bname='" & cboBrandName.Text.ToUpper.Trim & "' and ptypecode='" & cboPlantCode.Text.ToUpper.Trim & "' and ptype='" & cboPlantName.Text.ToUpper.Trim & "'"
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

    Private Sub txtBarCode_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBarCode.KeyPress
        If txtBarCode.Text <> "" And Convert.ToInt32(e.KeyChar) = 13 Then
            Call load_data_BARCODE()
        End If
    End Sub

    Public Sub clear()
        txtBarCode.Text = ""
        rtxtReason.Text = ""
        txtSelBarcode.Text = ""
        txtBrandID.Text = ""
        cboBrandName.Text = ""
        cboPlantCode.Text = ""
        cboPlantName.Text = ""
        cboProductSize.Text = ""
        txtSizeCode.Text = ""
        txtnoofstk.Text = "1"
    End Sub

    Private Sub btnClr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClr.Click
        Call clear()
        Call load_data()
    End Sub

    Private Sub BarcodePrintScript()
        Try
            If ScriptSEL = "1" Then
                'printFile = Application.StartupPath & "\ORT_100x175_Var_Script.prn"
                'fileToberead = Application.StartupPath & "\ORT_100x175_Value_Script.prn"
                printFile = Application.StartupPath & "\ORT_100x100_Var_Script.prn"
                fileToberead = Application.StartupPath & "\ORT_100x100_Value_Script.prn"
            Else
                Exit Sub
            End If

            If My.Computer.FileSystem.FileExists(fileToberead) = True Then
                My.Computer.FileSystem.CopyFile(printFile, fileToberead, True)
            End If
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D001>", txtSelBarcode.Text), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D002>", mfgname), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D003>", brandname), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D004>", productSize), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D005>", SizeCode), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D006>", mfgDt.ToString), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D007>", boxno), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D008>", noofL3), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D009>", L1Netwt), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D010>", unit), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D011>", mfgCode), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D012>", pcode), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D013>", CLS), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D014>", Div), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D015>", sdcat), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D016>", unno), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D017>", CountryCode), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D018>", ddmmyy), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D019>", brandID), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D020>", shift), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D021>", txtnoofstk.Text), False)
            RawPrinterHelper.SendFileToPrinter(printerName, fileToberead)
        Catch ex As Exception
        End Try
    End Sub

    Dim printFile As String = Application.StartupPath & "\ORT_PC42T_Var_Script.txt"
    Dim fileToberead As String = Application.StartupPath & "\ORT_PC42T_Value_Script.txt"
    Dim ddmmyy As String
    Dim cls, div, noofl3 As String
    Private Sub btnRePrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRePrint.Click
        If txtnoofstk.Text <> "" And txtnoofstk.Text <> "0" And dgvReprintData.RowCount > 0 And rtxtReason.Text <> "" And cboBrandName.Text <> "" And cboPlantCode.Text <> "" And cboPlantName.Text <> "" And cboProductSize.Text <> "" And txtBrandID.Text <> "" And txtSizeCode.Text <> "" Then
            Try
                Dim q As String = "insert into L1BarcodeReprint values('" & txtSelBarcode.Text & "'," & boxno & ",'" & country & "','" & CountryCode & "','" & mfgname & "','" & mfgloc & "','" & mfgcode & "','" & plantname & "','" & pcode & "','" & mcode & "','" & shift & "','" & brandname & "','" & brandID & "','" & productSize & "','" & SizeCode & "','" & sdcat & "','" & unno & "','" & mfgDt & "','" & dtpReprintDt.Text & "','" & dtpReprintDt.Text.Substring(3, 2) & "','" & dtpReprintDt.Text.Substring(6, 4) & "','" & rtxtReason.Text & "')"
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                'fetch details
                q = "select noofL3perL1,class,division from ProductMaster where bid='" & brandID & "' and ptypecode='" & pcode & "' and psizecode='" & SizeCode & "'"
                com = New SqlCommand(q, con)
                con.Open()
                Dim rd = com.ExecuteReader
                If rd.Read Then
                    noofl3 = rd.GetValue(0)
                    cls = rd.GetValue(1)
                    div = rd.GetValue(2)
                End If
                con.Close()
                ddmmyy = txtSelBarcode.Text.Substring(5, 6)
                'reprint command
                Call BarcodePrintScript()
                MsgBox("Reprint Done!", MsgBoxStyle.Information)
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Dim l1netwt, unit, boxno, country, CountryCode, mfgname, mfgloc, mfgcode, plantname, pcode, mcode, shift, brandname, brandID, productSize, SizeCode, sdcat, unno, mfgDt As String
    Private Sub dgvReprintData_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvReprintData.CellClick
        Try
            Dim row As DataGridViewRow = dgvReprintData.SelectedRows(0)
            txtSelBarcode.Text = row.Cells(0).Value
            boxno = row.Cells(1).Value

            If boxno.Length = 1 Then
                boxno = "00000" & boxno
            ElseIf boxno.Length = 2 Then
                boxno = "0000" & boxno
            ElseIf boxno.Length = 3 Then
                boxno = "000" & boxno
            ElseIf boxno.Length = 4 Then
                boxno = "00" & boxno
            ElseIf boxno.Length = 5 Then
                boxno = "0" & boxno
            ElseIf boxno.Length = 6 Then
                boxno = boxno
            End If

            country = row.Cells(2).Value
            CountryCode = row.Cells(3).Value
            mfgname = row.Cells(4).Value
            mfgloc = row.Cells(5).Value
            mfgcode = row.Cells(6).Value
            plantname = row.Cells(7).Value
            pcode = row.Cells(8).Value
            mcode = row.Cells(9).Value
            shift = row.Cells(10).Value
            brandname = row.Cells(11).Value
            brandID = row.Cells(12).Value
            productSize = row.Cells(13).Value
            SizeCode = row.Cells(14).Value
            sdcat = row.Cells(15).Value
            unno = row.Cells(16).Value
            mfgDt = row.Cells(17).Value
            l1netwt = row.Cells(22).Value
            unit = row.Cells(23).Value
            rtxtReason.Focus()
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvReprintData_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvReprintData.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvReprintData.SelectedRows(0)
            txtSelBarcode.Text = row.Cells(0).Value
            boxno = row.Cells(1).Value
            If boxno.Length = 1 Then
                boxno = "00000" & boxno
            ElseIf boxno.Length = 2 Then
                boxno = "0000" & boxno
            ElseIf boxno.Length = 3 Then
                boxno = "000" & boxno
            ElseIf boxno.Length = 4 Then
                boxno = "00" & boxno
            ElseIf boxno.Length = 5 Then
                boxno = "0" & boxno
            ElseIf boxno.Length = 6 Then
                boxno = boxno
            End If
            country = row.Cells(2).Value
            CountryCode = row.Cells(3).Value
            mfgname = row.Cells(4).Value
            mfgloc = row.Cells(5).Value
            mfgcode = row.Cells(6).Value
            plantname = row.Cells(7).Value
            cboPlantName.Text = row.Cells(7).Value
            pcode = row.Cells(8).Value
            cboPlantCode.Text = row.Cells(8).Value
            mcode = row.Cells(9).Value
            shift = row.Cells(10).Value
            brandname = row.Cells(11).Value
            cboBrandName.Text = row.Cells(11).Value
            brandID = row.Cells(12).Value
            txtBrandID.Text = row.Cells(12).Value
            productSize = row.Cells(13).Value
            cboProductSize.Text = row.Cells(13).Value
            SizeCode = row.Cells(14).Value
            txtSizeCode.Text = row.Cells(14).Value
            sdcat = row.Cells(15).Value
            unno = row.Cells(16).Value
            mfgDt = row.Cells(17).Value
            l1netwt = row.Cells(22).Value
            unit = row.Cells(23).Value
            rtxtReason.Focus()
        Catch ex As Exception

        End Try
    End Sub

    Public Sub fill_SizeCode()
        Try
            Dim q As String = "select psizecode from ProductMaster where psize='" & cboProductSize.Text.ToUpper.Trim & "' and bname='" & cboBrandName.Text.ToUpper.Trim & "' and ptypecode='" & cboPlantCode.Text.ToUpper.Trim & "' and ptype='" & cboPlantName.Text.ToUpper.Trim & "'"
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

    Private Sub cboProductSize_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboProductSize.SelectedIndexChanged
        If cboProductSize.Text <> "" Then
            Call fill_SizeCode()
        End If
    End Sub

    Private Sub btnreset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnreset.Click
        Call clear()
        Call load_data()
    End Sub

    Private Sub txtnoofstk_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtnoofstk.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar))
        End If
    End Sub
End Class