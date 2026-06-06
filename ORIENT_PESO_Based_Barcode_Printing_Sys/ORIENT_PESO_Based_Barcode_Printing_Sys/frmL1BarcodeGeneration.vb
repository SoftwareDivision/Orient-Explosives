Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports System.Drawing.Printing
Imports System.Runtime.InteropServices
Public Class frmL1BarcodeGeneration
    Dim app As New AppSettingsReader()
    Dim printerName As String = app.GetValue("printerName", GetType(String))
    Dim ScriptSEL As String = app.GetValue("L1Printer", GetType(String))
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con2 As SqlConnection = New SqlConnection(conStr)

    Dim L2L3_printerName As String = app.GetValue("L2L3_PrinterName", GetType(String))
    Dim L3printfile, L3filetoberead As String

    Private Sub L3BarcodePrint_DF(ByVal fromL3 As String, ByVal toL3 As String)
        Try
            L3printfile = Application.StartupPath & "\DFL3_100x25_var_script.prn"
            L3filetoberead = Application.StartupPath & "\DFL3_100x25_value_script.prn"

            If My.Computer.FileSystem.FileExists(L3filetoberead) = True Then
                My.Computer.FileSystem.CopyFile(L3printfile, L3filetoberead, True)
            End If

            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D001>", fromL3.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D002>", toL3.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D003>", txtnoofL3perL2.Text.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D004>", cboBrandName.Text.Trim), False)
            Threading.Thread.Sleep(100)
            RawPrinterHelper.SendFileToPrinter(L2L3_printerName, L3filetoberead)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub L3BarcodePrint(ByVal CARTRIDGENO As Integer)
        Try
            Dim mfgdate As String = dtpmfgDt.Text.Substring(0, 2) & dtpmfgDt.Text.Substring(3, 2) & dtpmfgDt.Text.Substring(8, 2)

            L3printfile = Application.StartupPath & "\L3_100x25_var_script.prn"
            L3filetoberead = Application.StartupPath & "\L3_100x25_value_script.prn"

            If My.Computer.FileSystem.FileExists(L3filetoberead) = True Then
                My.Computer.FileSystem.CopyFile(L3printfile, L3filetoberead, True)
            End If

            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D001>", L3BARCODE), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D002>", txtBrandID.Text.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D003>", txtSizeCode.Text.Trim & " - " & CARTRIDGENO.ToString), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D004>", cboBrandName.Text.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D005>", cboProductSize.Text.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D006>", mfgdate), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D007>", L1BARCODE.Substring(21)), False)
            Threading.Thread.Sleep(100)
            RawPrinterHelper.SendFileToPrinter(L2L3_printerName, L3filetoberead)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub L2BarcodePrint(ByVal SPOOLNO As Integer)
        Try
            Dim mfgdate As String = dtpmfgDt.Text.Substring(0, 2) & dtpmfgDt.Text.Substring(3, 2) & dtpmfgDt.Text.Substring(8, 2)

            L3printfile = Application.StartupPath & "\L2_100x25_var_script.prn"
            L3filetoberead = Application.StartupPath & "\L2_100x25_value_script.prn"

            If My.Computer.FileSystem.FileExists(L3filetoberead) = True Then
                My.Computer.FileSystem.CopyFile(L3printfile, L3filetoberead, True)
            End If

            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D001>", L2BARCODE), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D002>", txtBrandID.Text.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D003>", txtSizeCode.Text.Trim & " - " & SPOOLNO.ToString), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D004>", cboBrandName.Text.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D005>", cboProductSize.Text.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D006>", mfgdate), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D007>", L1BARCODE.Substring(21)), False)
            Threading.Thread.Sleep(100)
            RawPrinterHelper.SendFileToPrinter(L2L3_printerName, L3filetoberead)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub fill_Country()
        Try
            Dim q As String = "select distinct cname from CountryMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboCountry.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboCountry.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_Country_Code()
        Try
            Dim q As String = "select distinct code from CountryMaster where cname='" & cboCountry.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                txtCountryCode.Text = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_MFGname()
        Try
            Dim q As String = "select distinct mfgname from MFGMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboMfgName.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboMfgName.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_MFGLocation()
        Try
            Dim q As String = "select distinct mfgloc from MFGLocationMaster where mfgname='" & cboMfgName.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboMfgLoc.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboMfgLoc.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_MFGLocation_Code()
        Try
            Dim q As String = "select distinct maincode from MFGLocationMaster where mfgloc='" & cboMfgLoc.Text.ToUpper.Trim & "' and mfgname='" & cboMfgName.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                txtMfgCode.Text = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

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

    Public Sub fill_MFGPlant_Machine_Code()
        Try
            Dim q As String = "select distinct mcode from MachineCodeMaster where pcode='" & cboPlantCode.Text.ToUpper.Trim & "' and pname='" & cboPlantName.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboMachineCode.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboMachineCode.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_Shift()
        Try
            Dim SH As String = ""
            Dim q As String = "select shift from ShiftManagement WHERE pname='" & cboPlantName.Text.ToUpper & "' and pcode='" & cboPlantCode.Text.ToUpper & "' and activeF='1'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                SH = rd.GetValue(0).ToString.Trim
            End If
            con.Close()

            Dim FA, TA, FB, TB, FC, TC As String

            Try
                Dim qf As String = "select fromT,toT from ShiftMaster where shift='A'"
                Dim c = New SqlCommand(qf, con)
                con.Open()
                Dim rc = c.ExecuteReader
                If rc.Read Then
                    FA = rc.GetValue(0)
                    TA = rc.GetValue(1)
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try

            Try
                Dim qf As String = "select fromT,toT from ShiftMaster where shift='B'"
                Dim c = New SqlCommand(qf, con)
                con.Open()
                Dim rc = c.ExecuteReader
                If rc.Read Then
                    FB = rc.GetValue(0)
                    TB = rc.GetValue(1)
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try

            Try
                Dim qf As String = "select fromT,toT from ShiftMaster where shift='C'"
                Dim c = New SqlCommand(qf, con)
                con.Open()
                Dim rc = c.ExecuteReader
                If rc.Read Then
                    FC = rc.GetValue(0)
                    TC = rc.GetValue(1)
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try

            If SH = "A,B,C" Then
                'logic for shift

                Dim sdate As DateTime = System.DateTime.Now
                Dim arr() = sdate.ToString.Split(" ")
                Dim sysdtime As String = arr(0).ToString
                Dim fg As Boolean = True
                Dim tm As String = arr(1) & " " & arr(2)

                Dim shift As String = ""
                Dim t1 As DateTime = Convert.ToDateTime(FA)
                Dim t2 As DateTime = Convert.ToDateTime(TA)
                Dim i As Integer = DateTime.Compare(sdate, t1)
                Dim j As Integer = DateTime.Compare(sdate, t2)

                If (i = 1 Or i = 0) And (j = -1) And fg = True Then
                    shift = "A"
                    fg = False
                End If


                t1 = Convert.ToDateTime(FB)
                t2 = Convert.ToDateTime(TB)
                i = DateTime.Compare(sdate, t1)
                j = DateTime.Compare(sdate, t2)
                If (i = 1 Or i = 0) And (j = -1 Or j = 0) And fg = True Then
                    shift = "B"
                    fg = False
                End If

                t1 = Convert.ToDateTime(FC)
                t2 = Convert.ToDateTime(TC)
                i = DateTime.Compare(sdate, t1)
                j = DateTime.Compare(sdate, t2)
                If (i = 1 Or i = -1 Or i = 0) And (j = -1 Or j = 1) And fg = True Then
                    shift = "C"
                    fg = False
                End If
                cboShift.Text = shift
            ElseIf SH = "G" Then
                cboShift.Text = SH
            End If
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

    Public Sub fill_ProductDetails()
        Try
            Dim q As String = "select psizecode,class,division,L1netwt,noofL2,noofL3perL2,noofL3perL1,sdcat,unnoclass,unit from ProductMaster where psize='" & cboProductSize.Text.ToUpper.Trim & "' and bname='" & cboBrandName.Text.ToUpper.Trim & "' and ptypecode='" & cboPlantCode.Text.ToUpper.Trim & "' and ptype='" & cboPlantName.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            If rd.Read Then
                txtSizeCode.Text = rd.GetValue(0)
                txtclass.Text = rd.GetValue(1)
                txtdiv.Text = rd.GetValue(2)
                txtL1netwt.Text = rd.GetValue(3)
                txtnoofL2.Text = rd.GetValue(4)
                txtnoofL3perL2.Text = rd.GetValue(5)
                txtnoofL3perL1.Text = rd.GetValue(6)
                txtsdcat.Text = rd.GetValue(7)
                txtunno.Text = rd.GetValue(8)
                txtL1netunit.Text = rd.GetValue(9)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Function get_Quarter()
        Dim Month As String = dtpmfgDt.Text.Substring(3, 2)
        If Month = "04" Or Month = "05" Or Month = "06" Then
            Return "1"
        ElseIf Month = "07" Or Month = "08" Or Month = "09" Then
            Return "2"
        ElseIf Month = "10" Or Month = "11" Or Month = "12" Then
            Return "3"
        ElseIf Month = "01" Or Month = "02" Or Month = "03" Then
            Return "4"
        Else
            Return "-1"
        End If
    End Function

    Private Sub frmL1BarcodeGeneration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_Country()
        Call fill_MFGname()
        Call fill_MFGLPlantName()
        Call clear()
    End Sub

    Private Sub cboCountry_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCountry.SelectedIndexChanged
        If cboCountry.Text <> "" Then
            Call fill_Country_Code()
        End If
    End Sub

    Public Sub clear()
        txtnoofstk.Text = "1"
        cboCountry.Text = ""
        cboBrandName.Text = ""
        cboMachineCode.Text = ""
        txtL1netunit.Text = ""
        cboMfgLoc.Text = ""
        cboMfgName.Text = ""
        cboPlantCode.Text = ""
        cboPlantName.Text = ""
        cboProductSize.Text = ""
        cboShift.Text = ""
        txtBarcode.Text = ""
        txtBrandID.Text = ""
        txtclass.Text = ""
        txtCountryCode.Text = ""
        txtdiv.Text = ""
        txtL1netwt.Text = ""
        txtMfgCode.Text = ""
        txtnoofBox.Text = ""
        txtnoofL2.Text = ""
        txtnoofL3perL1.Text = ""
        txtnoofL3perL2.Text = ""
        txtSizeCode.Text = ""
        txtBarcode.Text = ""
        txtsdcat.Text = ""
        txtunno.Text = ""
        cboCountry.Focus()
    End Sub

    Private Sub cboMfgName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboMfgName.SelectedIndexChanged
        If cboMfgName.Text <> "" Then
            Call fill_MFGLocation()
        End If
    End Sub

    Private Sub cboMfgLoc_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboMfgLoc.SelectedIndexChanged
        If cboMfgLoc.Text <> "" Then
            Call fill_MFGLocation_Code()
        End If
    End Sub

    Private Sub cboPlantName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantName.SelectedIndexChanged
        If cboPlantName.Text <> "" Then
            Call fill_MFGPlantCode()
        End If
    End Sub

    Private Sub cboPlantCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantCode.SelectedIndexChanged
        If cboPlantCode.Text <> "" Then
            Call fill_MFGPlant_Machine_Code()
            Call fill_Shift()
            Call fill_BrandName()
        End If
    End Sub

    Private Sub chkSetData_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkSetData.CheckedChanged
        If chkSetData.Checked = True Then
            gbMfgData.Enabled = False
            dtpmfgDt.Text = Date.Now.Date
            Timer1.Start()
        Else
            gbMfgData.Enabled = True
            Timer1.Stop()
        End If
    End Sub

    Private Sub cboBrandName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboBrandName.SelectedIndexChanged
        If cboBrandName.Text <> "" Then
            Call fill_BrandID()
            Call fill_ProductSize()
        End If
    End Sub

    Private Sub cboProductSize_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboProductSize.SelectedIndexChanged
        If cboProductSize.Text <> "" Then
            Call fill_ProductDetails()
            txtnoofBox.Focus()
        End If
    End Sub

    Private Sub BarcodePrintScript(ByVal L1Barcode As String, ByVal mfgname As String, ByVal brand As String, ByVal size As String, ByVal sizeCode As String, ByVal mfgDt As String, ByVal BoxNo As String, ByVal noofL3 As String, ByVal L1Netwt As String, ByVal L1Netunit As String, ByVal mfgCode As String, ByVal Pcode As String, ByVal CLS As String, ByVal Div As String, ByVal SD As String, ByVal UNNO As String, ByVal CountryCode As String, ByVal ddmmyy As String, ByVal BID As String, ByVal shift As String)
        Try
            If ScriptSEL = "1" Then
                'printFile = Application.StartupPath & "\SHD_PC42T_Var_Script.txt"
                'fileToberead = Application.StartupPath & "\ORT_PC42T_Value_Script.txt"

                'printFile = Application.StartupPath & "\ORT_100x175_Var_Script.prn"
                'fileToberead = Application.StartupPath & "\ORT_100x175_Value_Script.prn"

                printFile = Application.StartupPath & "\ORT_100x100_Var_Script.prn"
                fileToberead = Application.StartupPath & "\ORT_100x100_Value_Script.prn"
            End If

            If My.Computer.FileSystem.FileExists(fileToberead) = True Then
                My.Computer.FileSystem.CopyFile(printFile, fileToberead, True)
            End If
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D001>", L1Barcode), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D002>", mfgname), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D003>", brand), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D004>", size), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D005>", sizeCode), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D006>", mfgDt.ToString), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D007>", BoxNo), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D008>", noofL3), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D009>", L1Netwt), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D010>", L1Netunit), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D011>", mfgCode), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D012>", Pcode), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D013>", CLS), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D014>", Div), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D015>", SD), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D016>", UNNO), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D017>", CountryCode), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D018>", ddmmyy), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D019>", BID), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D020>", shift), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D021>", txtnoofstk.Text), False)
            RawPrinterHelper.SendFileToPrinter(printerName, fileToberead)
        Catch ex As Exception
        End Try
    End Sub

    Dim printFile As String = Application.StartupPath & "\ORT_PC42T_Var_Script.txt.txt"
    Dim fileToberead As String = Application.StartupPath & "\SHD_PC42T_Value_Script.txt"

    Public Function gen_L3_SRNO_DIFF()
        Dim L3Sno As String = ""
        Dim Sno As Long = 0
        Try
            Dim q As String = "select max(L3200srno) from L1L2L3_Map where pcode='" & cboPlantCode.Text.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                Sno = rd.GetValue(0)
                Sno += 1
            End If
            con.Close()
        Catch ex As Exception
            Sno = 1
            con.Close()
        End Try

        If Sno.ToString.Length = 1 Then
            L3Sno = "00000000000000" & Sno
        ElseIf Sno.ToString.Length = 2 Then
            L3Sno = "0000000000000" & Sno
        ElseIf Sno.ToString.Length = 3 Then
            L3Sno = "000000000000" & Sno
        ElseIf Sno.ToString.Length = 4 Then
            L3Sno = "00000000000" & Sno
        ElseIf Sno.ToString.Length = 5 Then
            L3Sno = "0000000000" & Sno
        ElseIf Sno.ToString.Length = 6 Then
            L3Sno = "000000000" & Sno
        ElseIf Sno.ToString.Length = 7 Then
            L3Sno = "00000000" & Sno
        ElseIf Sno.ToString.Length = 8 Then
            L3Sno = "0000000" & Sno
        ElseIf Sno.ToString.Length = 9 Then
            L3Sno = "000000" & Sno
        ElseIf Sno.ToString.Length = 10 Then
            L3Sno = "00000" & Sno
        ElseIf Sno.ToString.Length = 11 Then
            L3Sno = "0000" & Sno
        ElseIf Sno.ToString.Length = 12 Then
            L3Sno = "000" & Sno
        ElseIf Sno.ToString.Length = 13 Then
            L3Sno = "00" & Sno
        ElseIf Sno.ToString.Length = 14 Then
            L3Sno = "0" & Sno
        ElseIf Sno.ToString.Length = 15 Then
            L3Sno = Sno
        End If
        Return L3Sno
    End Function

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If MsgBox("Are you Sure? Do you want to delete the Last remaining L1-Box Entry! before proceeding!", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then
            MsgBox("Go to Admin->L1-Box Deletion, scan remaining L1-Barcodes and delete the L1-Box Entry!", MsgBoxStyle.Information, "Info")
            Exit Sub
        Else

            Dim S1 As String = "select flag from LockL3 where plantname='" & cboPlantName.Text.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "' "
            Dim com5 As SqlCommand = New SqlCommand(S1, con2)
            con2.Open()
            Dim rd5 = com5.ExecuteReader
            If rd5.Read() Then
                If rd5.GetValue(0) = "Y" Then
                    MsgBox("Online Printing Running Please Sync data Before Start Normal Printing")
                    con2.Close()
                    Exit Sub
                ElseIf rd5.GetValue(0) = "N" Then

                    If txtnoofstk.Text <> "" And cboBrandName.Text <> "" And cboCountry.Text <> "" And cboMachineCode.Text <> "" And cboMfgLoc.Text <> "" And cboMfgName.Text <> "" And cboPlantCode.Text <> "" And cboPlantName.Text <> "" And cboProductSize.Text <> "" And cboShift.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And txtCountryCode.Text <> "" Then
                        If txtL1netunit.Text <> "" And txtdiv.Text <> "" And txtsdcat.Text <> "" And txtunno.Text <> "" And txtL1netwt.Text <> "" And txtMfgCode.Text <> "" And txtnoofBox.Text <> "" And txtnoofL2.Text <> "" And txtnoofL3perL1.Text <> "" And txtnoofL3perL2.Text <> "" And txtSizeCode.Text <> "" Then
                            If txtBarcode.Text <> "" And txtBarcode.Text.Length = 27 Then
                                'insert and print
                                Try
                                    'L1 barcodes
                                    For L1 As Integer = 1 To Convert.ToInt32(txtnoofBox.Text)

                                        'data preparing
                                        Dim Quarter As String = get_Quarter()
                                        Dim mfgTime As String = Date.Now.TimeOfDay.ToString.Substring(0, 8)
                                        Dim Month As String = dtpmfgDt.Text.Substring(3, 2)
                                        Dim yyyy As String = dtpmfgDt.Text.Substring(6, 4)
                                        Dim mfgdate As String = dtpmfgDt.Text.Substring(0, 2) & dtpmfgDt.Text.Substring(3, 2) & dtpmfgDt.Text.Substring(8, 2)
                                        L1BARCODE = txtCountryCode.Text & txtMfgCode.Text & mfgdate & cboShift.Text & txtBrandID.Text & txtSizeCode.Text & cboPlantCode.Text
                                        'gen L1 sr. no.
                                        Dim BoxNo As String = gen_L1_Serial_No()
                                        L1BARCODE = L1BARCODE & BoxNo


                                        If cboPlantCode.Text = "M2" And ((txtBrandID.Text = "0252" And txtSizeCode.Text = "CAA") Or (txtBrandID.Text = "0253" And txtSizeCode.Text = "CAA") Or (txtBrandID.Text = "0254" And txtSizeCode.Text = "CAA") Or (txtBrandID.Text = "0255" And txtSizeCode.Text = "CAA") Or (txtBrandID.Text = "1020" And txtSizeCode.Text = "CAA")) Then
                                            'NEW EMULSION printing L1 n L3 for 25mmX125gm 200 L3s
                                            'lock the L3 srno
                                            Try
                                                Dim qlock = "update LockL3 set flag='Y' where pcode='" & cboPlantCode.Text & "'"
                                                Dim clock = New SqlCommand(qlock, con)
                                                con.Open()
                                                clock.ExecuteNonQuery()
                                                con.Close()
                                            Catch ex As Exception
                                                con.Close()
                                                MsgBox(ex.Message)
                                                Exit Sub
                                            End Try

                                            Dim q As String = "insert into L1BarcodeGeneration values('" & L1BARCODE & "'," & BoxNo & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & dtpmfgDt.Text & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & txtL1netwt.Text & "','" & txtL1netunit.Text & "'," & txtnoofL2.Text & "," & txtnoofL3perL1.Text & ",'0')"
                                            Dim com As SqlCommand = New SqlCommand(q, con)
                                            con.Open()
                                            com.ExecuteNonQuery()
                                            con.Close()

                                            'TRIGGER for Emulsion specific brand and sizecode only
                                            Try
                                                Dim qc = "select checkflag from L1BarcodeGeneration where L1Barcode='" & L1BARCODE & "'"
                                                Dim cc = New SqlCommand(qc, con)
                                                con.Open()
                                                Dim rc = cc.ExecuteReader
                                                If rc.Read Then
                                                    If rc.GetValue(0).ToString.Trim.Equals("1") Then
                                                        'L1 print
                                                        Call BarcodePrintScript(L1BARCODE, cboMfgName.Text, cboBrandName.Text.ToUpper, cboProductSize.Text.ToUpper, txtSizeCode.Text.ToUpper, dtpmfgDt.Text, BoxNo, txtnoofL3perL1.Text, txtL1netwt.Text, txtL1netunit.Text, txtMfgCode.Text, cboPlantCode.Text, txtclass.Text, txtdiv.Text, txtsdcat.Text, txtunno.Text, txtCountryCode.Text, mfgdate, txtBrandID.Text, cboShift.Text)
                                                        Threading.Thread.Sleep(1000)
                                                    Else
                                                        MsgBox("Failed to generate L2 L3 data!!", MsgBoxStyle.Exclamation)
                                                        con.Close()
                                                        con2.Close()
                                                        Exit Sub
                                                    End If
                                                End If
                                                con.Close()
                                            Catch ex As Exception
                                                con.Close()
                                                MsgBox(ex.Message)
                                                Exit Sub
                                            End Try

                                        ElseIf cboPlantName.Text.ToUpper = "DETONATING FUSE" Then

                                            Try
                                                'Manual
                                                Try
                                                    Dim q As String = "insert into L1BarcodeGeneration values('" & L1BARCODE & "'," & BoxNo & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & dtpmfgDt.Text & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & txtL1netwt.Text & "','" & txtL1netunit.Text & "'," & txtnoofL2.Text & "," & txtnoofL3perL1.Text & ",'0')"
                                                    Dim com As SqlCommand = New SqlCommand(q, con)
                                                    con.Open()
                                                    com.ExecuteNonQuery()
                                                    con.Close()
                                                Catch ex As Exception
                                                    con.Close()
                                                    MsgBox("L1barcode Generation")
                                                End Try


                                                ''GEN L2 SRNO.
                                                'Dim SECNPACK_NO As String = gen_L2_Serial_No()

                                                'If Convert.ToDouble(SECNPACK_NO) = 0 Then
                                                '    MsgBox("Invalid L2 serial number!!", MsgBoxStyle.Exclamation)
                                                '    Exit Sub
                                                'End If

                                                'For j As Integer = 1 To Convert.ToInt32(txtnoofL2.Text)
                                                '    L2BARCODE = txtCountryCode.Text & txtMfgCode.Text & cboPlantCode.Text & cboMachineCode.Text.ToUpper
                                                '    SECNPACK_NO = Convert.ToDouble(SECNPACK_NO)
                                                '    If SECNPACK_NO.ToString.Length = 1 Then
                                                '        SECNPACK_NO = "00000000000" & SECNPACK_NO
                                                '    ElseIf SECNPACK_NO.ToString.Length = 2 Then
                                                '        SECNPACK_NO = "0000000000" & SECNPACK_NO
                                                '    ElseIf SECNPACK_NO.ToString.Length = 3 Then
                                                '        SECNPACK_NO = "000000000" & SECNPACK_NO
                                                '    ElseIf SECNPACK_NO.ToString.Length = 4 Then
                                                '        SECNPACK_NO = "00000000" & SECNPACK_NO
                                                '    ElseIf SECNPACK_NO.ToString.Length = 5 Then
                                                '        SECNPACK_NO = "0000000" & SECNPACK_NO
                                                '    ElseIf SECNPACK_NO.ToString.Length = 6 Then
                                                '        SECNPACK_NO = "000000" & SECNPACK_NO
                                                '    ElseIf SECNPACK_NO.ToString.Length = 7 Then
                                                '        SECNPACK_NO = "00000" & SECNPACK_NO
                                                '    ElseIf SECNPACK_NO.ToString.Length = 8 Then
                                                '        SECNPACK_NO = "0000" & SECNPACK_NO
                                                '    ElseIf SECNPACK_NO.ToString.Length = 9 Then
                                                '        SECNPACK_NO = "000" & SECNPACK_NO
                                                '    ElseIf SECNPACK_NO.ToString.Length = 10 Then
                                                '        SECNPACK_NO = "00" & SECNPACK_NO
                                                '    ElseIf SECNPACK_NO.ToString.Length = 11 Then
                                                '        SECNPACK_NO = "0" & SECNPACK_NO
                                                '    ElseIf SECNPACK_NO.ToString.Length = 12 Then
                                                '        SECNPACK_NO = SECNPACK_NO
                                                '    End If

                                                '    L2BARCODE = L2BARCODE & SECNPACK_NO

                                                '    Try
                                                '        Dim q2 As String = "insert into L2BarcodeGeneration values('" & L2BARCODE & "'," & SECNPACK_NO & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & dtpmfgDt.Text & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & L1BARCODE & "')"
                                                '        Dim com2 As SqlCommand = New SqlCommand(q2, con)
                                                '        con.Open()
                                                '        com2.ExecuteNonQuery()
                                                '        con.Close()

                                                '        SECNPACK_NO = Convert.ToDouble(SECNPACK_NO) + 1
                                                '    Catch ex As Exception
                                                '        con.Close()
                                                '        MsgBox("L2barcode Generation")
                                                '        Exit Sub
                                                '    End Try

                                                '    'gen L3 sr. no.
                                                '    Dim PRIM_NO As String = gen_L3_Serial_No()

                                                '    If Convert.ToDouble(PRIM_NO) = 0 Then
                                                '        MsgBox("Invalid L3 serial number!!", MsgBoxStyle.Exclamation)
                                                '        Exit Sub
                                                '    End If

                                                '    Dim CARTRIDGE_COUNTING_NO As Integer = 1


                                                '    L3BARCODE = txtCountryCode.Text & txtMfgCode.Text & cboPlantCode.Text & cboMachineCode.Text.ToUpper
                                                '    PRIM_NO = Convert.ToDouble(PRIM_NO)
                                                '    If PRIM_NO.ToString.Length = 1 Then
                                                '        PRIM_NO = "00000000000000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 2 Then
                                                '        PRIM_NO = "0000000000000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 3 Then
                                                '        PRIM_NO = "000000000000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 4 Then
                                                '        PRIM_NO = "00000000000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 5 Then
                                                '        PRIM_NO = "0000000000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 6 Then
                                                '        PRIM_NO = "000000000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 7 Then
                                                '        PRIM_NO = "00000000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 8 Then
                                                '        PRIM_NO = "0000000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 9 Then
                                                '        PRIM_NO = "000000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 10 Then
                                                '        PRIM_NO = "00000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 11 Then
                                                '        PRIM_NO = "0000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 12 Then
                                                '        PRIM_NO = "000" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 13 Then
                                                '        PRIM_NO = "00" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 14 Then
                                                '        PRIM_NO = "0" & PRIM_NO
                                                '    ElseIf PRIM_NO.ToString.Length = 15 Then
                                                '        PRIM_NO = PRIM_NO
                                                '    End If

                                                '    L3BARCODE = L3BARCODE & PRIM_NO

                                                '    Dim L3BARCODE2 As String = txtCountryCode.Text & txtMfgCode.Text & cboPlantCode.Text & cboMachineCode.Text.ToUpper
                                                '    Dim PRIM_NO2 As String = Convert.ToDouble(PRIM_NO) + Convert.ToInt32(txtnoofL3perL2.Text) - 1
                                                '    If PRIM_NO2.ToString.Length = 1 Then
                                                '        PRIM_NO2 = "00000000000000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 2 Then
                                                '        PRIM_NO2 = "0000000000000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 3 Then
                                                '        PRIM_NO2 = "000000000000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 4 Then
                                                '        PRIM_NO2 = "00000000000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 5 Then
                                                '        PRIM_NO2 = "0000000000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 6 Then
                                                '        PRIM_NO2 = "000000000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 7 Then
                                                '        PRIM_NO2 = "00000000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 8 Then
                                                '        PRIM_NO2 = "0000000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 9 Then
                                                '        PRIM_NO2 = "000000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 10 Then
                                                '        PRIM_NO2 = "00000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 11 Then
                                                '        PRIM_NO2 = "0000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 12 Then
                                                '        PRIM_NO2 = "000" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 13 Then
                                                '        PRIM_NO2 = "00" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 14 Then
                                                '        PRIM_NO2 = "0" & PRIM_NO2
                                                '    ElseIf PRIM_NO2.ToString.Length = 15 Then
                                                '        PRIM_NO2 = PRIM_NO2
                                                '    End If

                                                '    L3BARCODE2 = L3BARCODE2 & PRIM_NO2

                                                '    Try
                                                '        Dim q2 As String
                                                '        Dim com3 As SqlCommand
                                                '        Dim com4 As SqlCommand
                                                '        Dim com7 As SqlCommand
                                                '        Dim com6 As SqlCommand
                                                '        Try
                                                '            q2 = "insert into L3BarcodeGeneration values('" & L3BARCODE & "'," & PRIM_NO & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & dtpmfgDt.Text & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & L1BARCODE & "','" & L2BARCODE & "')"
                                                '            com3 = New SqlCommand(q2, con)
                                                '            con.Open()
                                                '            com3.ExecuteNonQuery()
                                                '            con.Close()
                                                '        Catch ex As Exception
                                                '            con.Close()
                                                '            MsgBox("L3barcode Generation")
                                                '        End Try

                                                '        Try
                                                '            q2 = "insert into L3BarcodeGeneration values('" & L3BARCODE2 & "'," & PRIM_NO2 & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & dtpmfgDt.Text & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & L1BARCODE & "','" & L2BARCODE & "')"
                                                '            com4 = New SqlCommand(q2, con)
                                                '            con.Open()
                                                '            com4.ExecuteNonQuery()
                                                '            con.Close()
                                                '        Catch ex As Exception
                                                '            con.Close()
                                                '            MsgBox("L3barcode Generation")
                                                '        End Try

                                                '        Try
                                                '            q2 = "insert into BarcodeData values('" & L1BARCODE & "','" & L2BARCODE & "','" & L3BARCODE & "','" & cboBrandName.Text & "','" & txtBrandID.Text & "','" & cboPlantName.Text & "','" & cboPlantCode.Text & "','" & cboProductSize.Text & "','" & txtSizeCode.Text & "','" & dtpmfgDt.Text & "','" & mfgTime & "','" & cboShift.Text & "','" & Quarter & "','" & Month & "','" & yyyy & "','0','0')"
                                                '            com7 = New SqlCommand(q2, con)
                                                '            con.Open()
                                                '            com7.ExecuteNonQuery()
                                                '            con.Close()
                                                '        Catch ex As Exception
                                                '            con.Close()
                                                '            MsgBox("barcodedata")
                                                '        End Try

                                                '        Try
                                                '            q2 = "insert into BarcodeData values('" & L1BARCODE & "','" & L2BARCODE & "','" & L3BARCODE2 & "','" & cboBrandName.Text & "','" & txtBrandID.Text & "','" & cboPlantName.Text & "','" & cboPlantCode.Text & "','" & cboProductSize.Text & "','" & txtSizeCode.Text & "','" & dtpmfgDt.Text & "','" & mfgTime & "','" & cboShift.Text & "','" & Quarter & "','" & Month & "','" & yyyy & "','0','0')"
                                                '            com6 = New SqlCommand(q2, con)
                                                '            con.Open()
                                                '            com6.ExecuteNonQuery()
                                                '            con.Close()
                                                '        Catch ex As Exception
                                                '            con.Close()
                                                '            MsgBox("barcodedata")
                                                '        End Try

                                                '        'If chkbol2.Checked = True Then
                                                '        'L3BarcodePrint(CARTRIDGE_COUNTING_NO)
                                                '        L2BarcodePrint(Convert.ToInt32(SECNPACK_NO) - 1)
                                                '        'ElseIf chkbol2.Checked = False Then

                                                '        'End If

                                                '        PRIM_NO = Convert.ToDouble(PRIM_NO) + 1
                                                '        CARTRIDGE_COUNTING_NO += 1

                                                '        'If cboPlantCode.Text = "G1" Then
                                                '        '    L3BarcodePrint()
                                                '        'End If
                                                '    Catch ex As Exception
                                                '        con.Close()
                                                '        Exit Sub
                                                '    End Try

                                                'Next
                                                'L1 print
                                                Call BarcodePrintScript(L1BARCODE, cboMfgName.Text, cboBrandName.Text.ToUpper, cboProductSize.Text.ToUpper, txtSizeCode.Text.ToUpper, dtpmfgDt.Text, BoxNo, txtnoofL3perL1.Text, txtL1netwt.Text, txtL1netunit.Text, txtMfgCode.Text, cboPlantCode.Text, txtclass.Text, txtdiv.Text, txtsdcat.Text, txtunno.Text, txtCountryCode.Text, mfgdate, txtBrandID.Text, cboShift.Text)
                                                Threading.Thread.Sleep(1000)

                                            Catch ex As Exception
                                                con2.Close()
                                                con.Close()
                                                Exit Sub
                                            End Try
                                            
                                            

                                        Else

                                            'Normal'

                                            Try
                                                'Manual
                                                Try
                                                    Dim q As String = "insert into L1BarcodeGeneration values('" & L1BARCODE & "'," & BoxNo & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & dtpmfgDt.Text & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & txtL1netwt.Text & "','" & txtL1netunit.Text & "'," & txtnoofL2.Text & "," & txtnoofL3perL1.Text & ",'1')"
                                                    Dim com As SqlCommand = New SqlCommand(q, con)
                                                    con.Open()
                                                    com.ExecuteNonQuery()
                                                    con.Close()
                                                Catch ex As Exception
                                                    con.Close()
                                                    MsgBox("L1barcode Generation")
                                                End Try





                                                For j As Integer = 0 To Convert.ToInt32(txtnoofL2.Text) - 1

                                                    Dim SECNPACK_NO As String = gen_L2_Serial_No()

                                                    If Convert.ToDouble(SECNPACK_NO) = 0 Then
                                                        MsgBox("Invalid L2 serial number!!", MsgBoxStyle.Exclamation)
                                                        Exit Sub
                                                    End If

                                                    L2BARCODE = txtCountryCode.Text & txtMfgCode.Text & cboPlantCode.Text & cboMachineCode.Text.ToUpper
                                                    SECNPACK_NO = Convert.ToDouble(SECNPACK_NO)
                                                    If SECNPACK_NO.ToString.Length = 1 Then
                                                        SECNPACK_NO = "00000000000" & SECNPACK_NO
                                                    ElseIf SECNPACK_NO.ToString.Length = 2 Then
                                                        SECNPACK_NO = "0000000000" & SECNPACK_NO
                                                    ElseIf SECNPACK_NO.ToString.Length = 3 Then
                                                        SECNPACK_NO = "000000000" & SECNPACK_NO
                                                    ElseIf SECNPACK_NO.ToString.Length = 4 Then
                                                        SECNPACK_NO = "00000000" & SECNPACK_NO
                                                    ElseIf SECNPACK_NO.ToString.Length = 5 Then
                                                        SECNPACK_NO = "0000000" & SECNPACK_NO
                                                    ElseIf SECNPACK_NO.ToString.Length = 6 Then
                                                        SECNPACK_NO = "000000" & SECNPACK_NO
                                                    ElseIf SECNPACK_NO.ToString.Length = 7 Then
                                                        SECNPACK_NO = "00000" & SECNPACK_NO
                                                    ElseIf SECNPACK_NO.ToString.Length = 8 Then
                                                        SECNPACK_NO = "0000" & SECNPACK_NO
                                                    ElseIf SECNPACK_NO.ToString.Length = 9 Then
                                                        SECNPACK_NO = "000" & SECNPACK_NO
                                                    ElseIf SECNPACK_NO.ToString.Length = 10 Then
                                                        SECNPACK_NO = "00" & SECNPACK_NO
                                                    ElseIf SECNPACK_NO.ToString.Length = 11 Then
                                                        SECNPACK_NO = "0" & SECNPACK_NO
                                                    ElseIf SECNPACK_NO.ToString.Length = 12 Then
                                                        SECNPACK_NO = SECNPACK_NO
                                                    End If

                                                    L2BARCODE = L2BARCODE & SECNPACK_NO

                                                    Try
                                                        Dim q2 As String = "insert into L2BarcodeGeneration values('" & L2BARCODE & "'," & SECNPACK_NO & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & dtpmfgDt.Text & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & L1BARCODE & "')"
                                                        Dim com2 As SqlCommand = New SqlCommand(q2, con)
                                                        con.Open()
                                                        com2.ExecuteNonQuery()
                                                        con.Close()

                                                        SECNPACK_NO = Convert.ToDouble(SECNPACK_NO) + 1
                                                    Catch ex As Exception
                                                        con.Close()
                                                        MsgBox("L2barcode Generation")
                                                        Exit Sub
                                                    End Try



                                                    Dim CARTRIDGE_COUNTING_NO As Integer = 1

                                                    For k As Integer = 0 To Convert.ToInt32(txtnoofL3perL2.Text) - 1

                                                        'gen L3 sr. no.
                                                        Dim PRIM_NO As String = gen_L3_Serial_No()

                                                        If Convert.ToDouble(PRIM_NO) = 0 Then
                                                            MsgBox("Invalid L3 serial number!!", MsgBoxStyle.Exclamation)
                                                            Exit Sub
                                                        End If
                                                        L3BARCODE = txtCountryCode.Text & txtMfgCode.Text & cboPlantCode.Text & cboMachineCode.Text.ToUpper
                                                        PRIM_NO = Convert.ToDouble(PRIM_NO)
                                                        If PRIM_NO.ToString.Length = 1 Then
                                                            PRIM_NO = "00000000000000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 2 Then
                                                            PRIM_NO = "0000000000000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 3 Then
                                                            PRIM_NO = "000000000000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 4 Then
                                                            PRIM_NO = "00000000000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 5 Then
                                                            PRIM_NO = "0000000000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 6 Then
                                                            PRIM_NO = "000000000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 7 Then
                                                            PRIM_NO = "00000000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 8 Then
                                                            PRIM_NO = "0000000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 9 Then
                                                            PRIM_NO = "000000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 10 Then
                                                            PRIM_NO = "00000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 11 Then
                                                            PRIM_NO = "0000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 12 Then
                                                            PRIM_NO = "000" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 13 Then
                                                            PRIM_NO = "00" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 14 Then
                                                            PRIM_NO = "0" & PRIM_NO
                                                        ElseIf PRIM_NO.ToString.Length = 15 Then
                                                            PRIM_NO = PRIM_NO
                                                        End If

                                                        L3BARCODE = L3BARCODE & PRIM_NO

                                                        Try
                                                            Dim q2 As String
                                                            Dim com2 As SqlCommand
                                                            Try
                                                                q2 = "insert into L3BarcodeGeneration values('" & L3BARCODE & "'," & PRIM_NO & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & dtpmfgDt.Text & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & L1BARCODE & "','" & L2BARCODE & "')"
                                                                com2 = New SqlCommand(q2, con)
                                                                con.Open()
                                                                com2.ExecuteNonQuery()
                                                                con.Close()
                                                            Catch ex As Exception
                                                                con.Close()
                                                                MsgBox("L3barcode Generation")
                                                            End Try

                                                            Try
                                                                q2 = "insert into BarcodeData values('" & L1BARCODE & "','" & L2BARCODE & "','" & L3BARCODE & "','" & cboBrandName.Text & "','" & txtBrandID.Text & "','" & cboPlantName.Text & "','" & cboPlantCode.Text & "','" & cboProductSize.Text & "','" & txtSizeCode.Text & "','" & dtpmfgDt.Text & "','" & mfgTime & "','" & cboShift.Text & "','" & Quarter & "','" & Month & "','" & yyyy & "','0','0')"
                                                                com2 = New SqlCommand(q2, con)
                                                                con.Open()
                                                                com2.ExecuteNonQuery()
                                                                con.Close()
                                                            Catch ex As Exception
                                                                con.Close()
                                                                MsgBox("barcodedata")
                                                            End Try

                                                            If chkbol2.Checked = True Then
                                                                L3BarcodePrint(CARTRIDGE_COUNTING_NO)
                                                            ElseIf chkbol2.Checked = False Then

                                                            End If

                                                            PRIM_NO = Convert.ToDouble(PRIM_NO) + 1
                                                            CARTRIDGE_COUNTING_NO += 1

                                                            'If cboPlantCode.Text = "G1" Then
                                                            '    L3BarcodePrint()
                                                            'End If
                                                        Catch ex As Exception
                                                            con.Close()
                                                            Exit Sub
                                                        End Try
                                                    Next
                                                Next
                                                'L1 print
                                                Call BarcodePrintScript(L1BARCODE, cboMfgName.Text, cboBrandName.Text.ToUpper, cboProductSize.Text.ToUpper, txtSizeCode.Text.ToUpper, dtpmfgDt.Text, BoxNo, txtnoofL3perL1.Text, txtL1netwt.Text, txtL1netunit.Text, txtMfgCode.Text, cboPlantCode.Text, txtclass.Text, txtdiv.Text, txtsdcat.Text, txtunno.Text, txtCountryCode.Text, mfgdate, txtBrandID.Text, cboShift.Text)
                                                Threading.Thread.Sleep(1000)

                                            Catch ex As Exception
                                                con2.Close()
                                                con.Close()
                                                Exit Sub
                                            End Try

                                        End If

                                    Next

HER1:                               MsgBox("Barcode Generated Successfully!", MsgBoxStyle.Information)
                                    If chkSetData.Checked = True Then
                                        cboBrandName.Text = ""
                                        txtBrandID.Text = ""
                                        cboProductSize.Text = ""
                                        txtSizeCode.Text = ""
                                        txtsdcat.Text = ""
                                        txtL1netunit.Text = ""
                                        txtL1netwt.Text = ""
                                        txtnoofL2.Text = ""
                                        txtnoofL3perL1.Text = ""
                                        txtnoofL3perL2.Text = ""
                                        txtclass.Text = ""
                                        txtdiv.Text = ""
                                        txtunno.Text = ""
                                        chkbol2.Checked = False
                                    Else
                                        Call clear()
                                    End If
                                    btnPrint.BackColor = Color.Wheat
                                    btnPrint.Enabled = False
                                Catch ex As Exception
                                    con.Close()
                                End Try
                            End If
                        End If
                    End If
                End If
            End If
        End If
        con2.Close()
    End Sub

    Private Sub btnClr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClr.Click
        Call clear()
    End Sub

    Public Function gen_L1_Serial_No()
        Dim L1Sno As String = ""
        Dim Quarter As String = get_Quarter()
        Dim Sno As Integer = 0
        Dim yyyy As String = dtpmfgDt.Text.Substring(6, 4)
        Try
            Dim q As String = "select max(srno) from L1BarcodeGeneration where mfgDt='" & dtpmfgDt.Text & "' and brandID='" & txtBrandID.Text & "' and brandname='" & cboBrandName.Text.ToUpper.Trim & "' and productSize='" & cboProductSize.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                Sno = rd.GetValue(0)
                Sno += 1
            End If
            con.Close()
        Catch ex As Exception
            Sno = 1
            con.Close()
        End Try

        If Sno.ToString.Length = 1 Then
            L1Sno = "00000" & Sno
        ElseIf Sno.ToString.Length = 2 Then
            L1Sno = "0000" & Sno
        ElseIf Sno.ToString.Length = 3 Then
            L1Sno = "000" & Sno
        ElseIf Sno.ToString.Length = 4 Then
            L1Sno = "00" & Sno
        ElseIf Sno.ToString.Length = 5 Then
            L1Sno = "0" & Sno
        ElseIf Sno.ToString.Length = 6 Then
            L1Sno = Sno
        End If
        Return L1Sno
    End Function

    Public Function gen_L2_Serial_No()
        Dim L2Sno As String = ""
        Dim Sno As Long = 0
        Try
            Dim q As String = "select max(srno) from L2BarcodeGeneration where pcode='" & cboPlantCode.Text.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                Sno = rd.GetValue(0)
                Sno += 1
            End If
            con.Close()
        Catch ex As Exception
            Sno = 1
            con.Close()
        End Try

        If Sno.ToString.Length = 1 Then
            L2Sno = "00000000000" & Sno
        ElseIf Sno.ToString.Length = 2 Then
            L2Sno = "0000000000" & Sno
        ElseIf Sno.ToString.Length = 3 Then
            L2Sno = "000000000" & Sno
        ElseIf Sno.ToString.Length = 4 Then
            L2Sno = "00000000" & Sno
        ElseIf Sno.ToString.Length = 5 Then
            L2Sno = "0000000" & Sno
        ElseIf Sno.ToString.Length = 6 Then
            L2Sno = "000000" & Sno
        ElseIf Sno.ToString.Length = 7 Then
            L2Sno = "00000" & Sno
        ElseIf Sno.ToString.Length = 8 Then
            L2Sno = "0000" & Sno
        ElseIf Sno.ToString.Length = 9 Then
            L2Sno = "000" & Sno
        ElseIf Sno.ToString.Length = 10 Then
            L2Sno = "00" & Sno
        ElseIf Sno.ToString.Length = 11 Then
            L2Sno = "0" & Sno
        ElseIf Sno.ToString.Length = 12 Then
            L2Sno = Sno
        End If
        Return L2Sno
    End Function

    Public Function gen_L3_Serial_No()
        Dim L3Sno As String = ""
        Dim Sno As Integer = 0
        Try
            Dim q As String = "select max(srno) from L3BarcodeGeneration where pcode='" & cboPlantCode.Text.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                Sno = rd.GetValue(0)
                Sno += 1
            End If
            con.Close()
        Catch ex As Exception
            Sno = 1
            con.Close()
        End Try

        If Sno.ToString.Length = 1 Then
            L3Sno = "00000000000000" & Sno
        ElseIf Sno.ToString.Length = 2 Then
            L3Sno = "0000000000000" & Sno
        ElseIf Sno.ToString.Length = 3 Then
            L3Sno = "000000000000" & Sno
        ElseIf Sno.ToString.Length = 4 Then
            L3Sno = "00000000000" & Sno
        ElseIf Sno.ToString.Length = 5 Then
            L3Sno = "0000000000" & Sno
        ElseIf Sno.ToString.Length = 6 Then
            L3Sno = "000000000" & Sno
        ElseIf Sno.ToString.Length = 7 Then
            L3Sno = "00000000" & Sno
        ElseIf Sno.ToString.Length = 8 Then
            L3Sno = "0000000" & Sno
        ElseIf Sno.ToString.Length = 9 Then
            L3Sno = "000000" & Sno
        ElseIf Sno.ToString.Length = 10 Then
            L3Sno = "00000" & Sno
        ElseIf Sno.ToString.Length = 11 Then
            L3Sno = "0000" & Sno
        ElseIf Sno.ToString.Length = 12 Then
            L3Sno = "000" & Sno
        ElseIf Sno.ToString.Length = 13 Then
            L3Sno = "00" & Sno
        ElseIf Sno.ToString.Length = 14 Then
            L3Sno = "0" & Sno
        ElseIf Sno.ToString.Length = 15 Then
            L3Sno = Sno
        End If
        Return L3Sno
    End Function

    Dim L1BARCODE As String = ""
    Dim L2BARCODE, L3BARCODE As String
    Private Sub btngenBarcode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btngenBarcode.Click
        If MsgBox("Are you Sure? Do you want to delete the Last remaining L1-Box Entry! before proceeding!", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then
            MsgBox("Go to Admin->L1-Box Deletion, scan remaining L1-Barcodes and delete the L1-Box Entry! one by one", MsgBoxStyle.Exclamation, "Info")
            Exit Sub
        Else
            If cboBrandName.Text <> "" And cboCountry.Text <> "" And cboMachineCode.Text <> "" And cboMfgLoc.Text <> "" And cboMfgName.Text <> "" And cboPlantCode.Text <> "" And cboPlantName.Text <> "" And cboProductSize.Text <> "" And cboShift.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And txtCountryCode.Text <> "" Then
                If txtdiv.Text <> "" And txtsdcat.Text <> "" And txtunno.Text <> "" And txtL1netwt.Text <> "" And txtMfgCode.Text <> "" And txtnoofBox.Text <> "" And txtnoofL2.Text <> "" And txtnoofL3perL1.Text <> "" And txtnoofL3perL2.Text <> "" And txtSizeCode.Text <> "" Then
                    Dim mfgdate As String = dtpmfgDt.Text.Substring(0, 2) & dtpmfgDt.Text.Substring(3, 2) & dtpmfgDt.Text.Substring(8, 2)
                    L1BARCODE = txtCountryCode.Text & txtMfgCode.Text & mfgdate & cboShift.Text & txtBrandID.Text & txtSizeCode.Text & cboPlantCode.Text
                    'gen L1 sr. no.
                    Dim BoxNo As String = gen_L1_Serial_No()
                    L1BARCODE = L1BARCODE & BoxNo
                End If

                If L1BARCODE.Length = 27 Then
                    txtBarcode.Text = L1BARCODE
                    btnPrint.BackColor = Color.LightGreen
                    btnPrint.Enabled = True
                End If
            End If
        End If
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        dtpmfgDt.Text = Date.Now.Date
        Call fill_Shift()
    End Sub

    Private Sub txtnoofBox_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtnoofBox.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar))
        End If
    End Sub

    Private Sub txtnoofstk_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtnoofstk.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar))
        End If
    End Sub
End Class

Public Class RawPrinterHelper
    ' Structure and API declarions:
    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Ansi)> _
    Public Class DOCINFOA
        <MarshalAs(UnmanagedType.LPStr)> _
        Public pDocName As String
        <MarshalAs(UnmanagedType.LPStr)> _
        Public pOutputFile As String
        <MarshalAs(UnmanagedType.LPStr)> _
        Public pDataType As String
    End Class
    <DllImport("winspool.Drv", EntryPoint:="OpenPrinterA", SetLastError:=True, CharSet:=CharSet.Ansi, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)> _
    Public Shared Function OpenPrinter(<MarshalAs(UnmanagedType.LPStr)> ByVal szPrinter As String, ByRef hPrinter As IntPtr, ByVal pd As IntPtr) As Boolean
    End Function

    <DllImport("winspool.Drv", EntryPoint:="ClosePrinter", SetLastError:=True, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)> _
    Public Shared Function ClosePrinter(ByVal hPrinter As IntPtr) As Boolean
    End Function

    <DllImport("winspool.Drv", EntryPoint:="StartDocPrinterA", SetLastError:=True, CharSet:=CharSet.Ansi, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)> _
    Public Shared Function StartDocPrinter(ByVal hPrinter As IntPtr, ByVal level As Int32, <[In](), MarshalAs(UnmanagedType.LPStruct)> ByVal di As DOCINFOA) As Boolean
    End Function

    <DllImport("winspool.Drv", EntryPoint:="EndDocPrinter", SetLastError:=True, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)> _
    Public Shared Function EndDocPrinter(ByVal hPrinter As IntPtr) As Boolean
    End Function

    <DllImport("winspool.Drv", EntryPoint:="StartPagePrinter", SetLastError:=True, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)> _
    Public Shared Function StartPagePrinter(ByVal hPrinter As IntPtr) As Boolean
    End Function

    <DllImport("winspool.Drv", EntryPoint:="EndPagePrinter", SetLastError:=True, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)> _
    Public Shared Function EndPagePrinter(ByVal hPrinter As IntPtr) As Boolean
    End Function

    <DllImport("winspool.Drv", EntryPoint:="WritePrinter", SetLastError:=True, ExactSpelling:=True, CallingConvention:=CallingConvention.StdCall)> _
    Public Shared Function WritePrinter(ByVal hPrinter As IntPtr, ByVal pBytes As IntPtr, ByVal dwCount As Int32, ByRef dwWritten As Int32) As Boolean
    End Function

    ' SendBytesToPrinter()
    ' When the function is given a printer name and an unmanaged array
    ' of bytes, the function sends those bytes to the print queue.
    ' Returns true on success, false on failure.
    Public Shared Function SendBytesToPrinter(ByVal szPrinterName As String, ByVal pBytes As IntPtr, ByVal dwCount As Int32, Optional ByVal DocName As String = "") As Boolean
        Dim dwError As Int32 = 0
        Dim dwWritten As Int32 = 0
        Dim hPrinter As New IntPtr(0)
        Dim di As New DOCINFOA()
        Dim bSuccess As Boolean = False
        ' Assume failure unless you specifically succeed.
        di.pDocName = DocName
        di.pDataType = "RAW"

        ' Open the printer.
        If OpenPrinter(szPrinterName.Normalize(), hPrinter, IntPtr.Zero) Then
            ' Start a document.
            If StartDocPrinter(hPrinter, 1, di) Then
                ' Start a page.
                If StartPagePrinter(hPrinter) Then
                    ' Write your bytes.
                    bSuccess = WritePrinter(hPrinter, pBytes, dwCount, dwWritten)
                    EndPagePrinter(hPrinter)
                End If
                EndDocPrinter(hPrinter)
            End If
            ClosePrinter(hPrinter)
        End If
        ' If you did not succeed, GetLastError may give more information
        ' about why not.
        If bSuccess = False Then
            dwError = Marshal.GetLastWin32Error()
        End If
        Return bSuccess
    End Function

    Public Shared Function SendFileToPrinter(ByVal szPrinterName As String, ByVal szFileName As String) As Boolean
        ' Open the file.
        Dim fs As New FileStream(szFileName, FileMode.Open)
        '  Make sure we're at the beginning of the stream
        fs.Seek(0, SeekOrigin.Begin)
        Dim bSuccess As Boolean = False
        bSuccess = SendStreamToPrinter(szPrinterName, fs)
        fs.Close()
        Return bSuccess
    End Function

    Public Shared Function SendStreamToPrinter(ByVal szPrinterName As String, ByVal fs As Stream) As Boolean
        ' Create a BinaryReader on the file.
        Dim br As New BinaryReader(fs)
        ' Dim an array of bytes big enough to hold the file's contents.
        Dim bytes As [Byte]() = New [Byte](fs.Length - 1) {}
        Dim bSuccess As Boolean = False
        ' Your unmanaged pointer.
        Dim pUnmanagedBytes As New IntPtr(0)
        Dim nLength As Integer

        nLength = Convert.ToInt32(fs.Length)
        ' Read the contents of the file into the array.
        bytes = br.ReadBytes(nLength)
        ' Allocate some unmanaged memory for those bytes.
        pUnmanagedBytes = Marshal.AllocCoTaskMem(nLength)
        ' Copy the managed byte array into the unmanaged array.
        Marshal.Copy(bytes, 0, pUnmanagedBytes, nLength)
        ' Send the unmanaged bytes to the printer.
        bSuccess = SendBytesToPrinter(szPrinterName, pUnmanagedBytes, nLength)
        ' Free the unmanaged memory that you allocated earlier.
        Marshal.FreeCoTaskMem(pUnmanagedBytes)
        Return bSuccess
    End Function

    Public Shared Function SendStringToPrinter(ByVal szPrinterName As String, ByVal szString As String) As Boolean
        Dim pBytes As IntPtr

        Dim dwCount As Int32

        ' How many characters are in the string?
        dwCount = szString.Length

        ' Assume that the printer is expecting ANSI text, and then convert
        ' the string to ANSI text.
        pBytes = Marshal.StringToCoTaskMemAnsi(szString)
        ' Send the converted ANSI string to the printer.
        SendBytesToPrinter(szPrinterName, pBytes, dwCount)
        Marshal.FreeCoTaskMem(pBytes)
        Return True
    End Function
End Class