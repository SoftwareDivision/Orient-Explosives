Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports System.Drawing.Printing
Imports System.Runtime.InteropServices
Imports System.Net.Sockets
Imports System.Net

Public Class frmL2BarcodeGeneration
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim printerName As String = app.GetValue("printerName", GetType(String))
    Dim ScriptSEL As String = app.GetValue("L1Printer", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim getipadd_line1 As String = app.GetValue("GetIpAddress", GetType(String))
    Dim getipadd_line2 As String = app.GetValue("GetIpAddress", GetType(String))

    Dim printFile As String = Application.StartupPath & "\KEL_PC42T_Var_Script.txt"
    Dim fileToberead As String = Application.StartupPath & "\KEL_PC42T_Value_Script.txt"

    Dim L2L3_printerName As String = app.GetValue("L2L3_PrinterName", GetType(String))
    Dim L3printfile, L3filetoberead As String

    Private Sub L3BarcodePrint_DF(ByVal fromL3 As String, ByVal toL3 As String)
        Try
            Dim mfgdate As String = dtpmfgDt.Text.Substring(0, 2) & dtpmfgDt.Text.Substring(3, 2) & dtpmfgDt.Text.Substring(8, 2)

            L3printfile = Application.StartupPath & "\DFL3_100x25_var_script.prn"
            L3filetoberead = Application.StartupPath & "\DFL3_100x25_value_script.prn"

            If My.Computer.FileSystem.FileExists(L3filetoberead) = True Then
                My.Computer.FileSystem.CopyFile(L3printfile, L3filetoberead, True)
            End If

            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D001>", fromL3), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D002>", toL3), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D003>", txtnoofL3perL2.Text), False)
            Threading.Thread.Sleep(1000)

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
            Dim q As String = "select distinct pname from PlantMaster where pcode='M4'"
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
        Dim Month As String = mydt.Substring(3, 2)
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

    Private Sub frmL2BarcodeGeneration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_Country()
        Call fill_MFGname()
        Call fill_MFGLPlantName()
        Call clear()
    End Sub

    Public Sub clear()
        chkSetData.Checked = False
        txtnoofstk.Text = "1"
        cboCountry.Text = ""
        cboBrandName.Text = ""
        cboMachineCode.Text = ""
        cboMfgLoc.Text = ""
        cboMfgName.Text = ""
        cboPlantCode.Text = ""
        txtL1netunit.Text = ""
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

    Private Sub cboCountry_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboCountry.SelectedIndexChanged
        If cboCountry.Text <> "" Then
            Call fill_Country_Code()
        End If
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

    Public Function gen_L2_Serial_No()
        Dim L2Sno As String = ""
        Dim Sno As Integer = 0
        Try
            Dim q As String = "select isnull(max(srno)+1,1) from L2BarcodeGeneration where plantname='" & cboPlantName.Text.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "' and mcode='" & cboMachineCode.Text.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                Sno = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            Sno = 0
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
            Dim q As String = "select ISNULL(max(srno)+1,1) from L3BarcodeGeneration where plantname='" & cboPlantName.Text.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "' and mcode='" & cboMachineCode.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                Sno = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            Sno = 0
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

    Public Function gen_L3_SRNO_DIFF()
        Dim L3Sno As String = ""
        Dim Sno As Integer = 0
        Try
            Dim q As String = "select max(L3200srno) from L1L2L3_Map where plantname='" & cboPlantName.Text.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "' and mcode='" & cboMachineCode.Text.Trim & "'"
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

    Private Sub btnClr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClr.Click
        Call clear()
    End Sub

    Dim mydt As String
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        dtpmfgDt.Text = Date.Now.Date
        Call fill_Shift()
        Dim currentDate As DateTime
        currentDate = DateTime.ParseExact(dtpmfgDt.Text, "dd/MM/yyyy", Nothing)
        Dim sdate As DateTime = System.DateTime.Now
        Dim t1 As DateTime = Convert.ToDateTime("22:00:00 PM")
        Dim t2 As DateTime = Convert.ToDateTime("23:59:00 PM")
        Dim i = DateTime.Compare(sdate, t1)
        Dim j = DateTime.Compare(sdate, t2)
        If (i = 1) And (j = -1) Then
        Else
            If cboShift.Text = "C" Then
                currentDate = currentDate.AddDays(-1)
            End If
        End If
        mydt = Format(currentDate, "dd/MM/yyyy")
    End Sub

    Private Sub BarcodePrintScript(ByVal L2Barcode As String, ByVal brand As String, ByVal brandID As String, ByVal psize As String, ByVal sizecode As String, ByVal clssdcat As String, ByVal mfgplantmac As String, ByVal unno As String)
        Try
            Dim mfgdate As String = dtpmfgDt.Text.Substring(0, 2) & dtpmfgDt.Text.Substring(3, 2) & dtpmfgDt.Text.Substring(8, 2)

            L3printfile = Application.StartupPath & "\L2_100x25_var_script.prn"
            L3filetoberead = Application.StartupPath & "\L2_100x25_value_script.prn"

            If My.Computer.FileSystem.FileExists(L3filetoberead) = True Then
                My.Computer.FileSystem.CopyFile(L3printfile, L3filetoberead, True)
            End If

            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D001>", L2Barcode), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D002>", txtBrandID.Text.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D003>", txtSizeCode.Text.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D004>", cboBrandName.Text.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D005>", cboProductSize.Text.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D006>", mfgdate), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D007>", ""), False)
            Threading.Thread.Sleep(100)
            RawPrinterHelper.SendFileToPrinter(L2L3_printerName, L3filetoberead)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btngenBarcode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btngenBarcode.Click
        If MsgBox("Are you Sure? Do you want to generate L2 packing barcodes!", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.No Then
            Exit Sub
        Else
            dtpmfgDt.Text = Date.Now.Date
            Call fill_Shift()
            Dim currentDate As DateTime
            currentDate = DateTime.ParseExact(dtpmfgDt.Text, "dd/MM/yyyy", Nothing)
            Dim sdate As DateTime = System.DateTime.Now
            Dim t1 As DateTime = Convert.ToDateTime("22:00:00 PM")
            Dim t2 As DateTime = Convert.ToDateTime("23:59:00 PM")
            Dim i = DateTime.Compare(sdate, t1)
            Dim j = DateTime.Compare(sdate, t2)
            If (i = 1) And (j = -1) Then
            Else
                If cboShift.Text = "C" Then
                    currentDate = currentDate.AddDays(-1)
                End If
            End If
            mydt = Format(currentDate, "dd/MM/yyyy")
            If cboBrandName.Text <> "" And cboCountry.Text <> "" And cboMachineCode.Text <> "" And cboMfgLoc.Text <> "" And cboMfgName.Text <> "" And cboPlantCode.Text <> "" And cboPlantName.Text <> "" And cboProductSize.Text <> "" And cboShift.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And txtCountryCode.Text <> "" Then
                If txtdiv.Text <> "" And txtsdcat.Text <> "" And txtunno.Text <> "" And txtL1netwt.Text <> "" And txtMfgCode.Text <> "" And txtnoofBox.Text <> "" And txtnoofL2.Text <> "" And txtnoofL3perL1.Text <> "" And txtnoofL3perL2.Text <> "" And txtSizeCode.Text <> "" Then
                    'gen L2 sr. no.
                    L2BARCODE = txtCountryCode.Text & txtMfgCode.Text & cboPlantCode.Text & cboMachineCode.Text.ToUpper
                    Dim SECNPACK_NO As String = gen_L2_Serial_No()
                    L2BARCODE = L2BARCODE & SECNPACK_NO
                End If
                'INKEGG1X000000000002
                If L2BARCODE.Length = 20 Then
                    txtBarcode.Text = L2BARCODE
                    btnPrint.BackColor = Color.LightGreen
                    btnPrint.Enabled = True
                End If
            End If
        End If
    End Sub

    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If MsgBox("Are you Sure? Do you want to generate L2 packing barcodes", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.No Then
            Exit Sub
        Else
            If txtnoofstk.Text <> "" And cboBrandName.Text <> "" And cboCountry.Text <> "" And cboMachineCode.Text <> "" And cboMfgLoc.Text <> "" And cboMfgName.Text <> "" And cboPlantCode.Text <> "" And cboPlantName.Text <> "" And cboProductSize.Text <> "" And cboShift.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And txtCountryCode.Text <> "" Then
                If txtdiv.Text <> "" And txtsdcat.Text <> "" And txtunno.Text <> "" And txtL1netwt.Text <> "" And txtMfgCode.Text <> "" And txtnoofBox.Text <> "" And txtnoofL2.Text <> "" And txtnoofL3perL1.Text <> "" And txtnoofL3perL2.Text <> "" And txtSizeCode.Text <> "" Then
                    If txtBarcode.Text <> "" And txtBarcode.Text.Length = 20 Then
                        'insert and print
                        If rbtnDFManual.Checked = True Then
                            'L3 PRINT MANUALLY FROM TO RANGE
                            Try
                                Dim SECNPACK_NO As String = gen_L2_Serial_No()

                                If Convert.ToDouble(SECNPACK_NO) = 0 Then
                                    MsgBox("Invalid L2 serial number!!", MsgBoxStyle.Exclamation)
                                    Exit Sub
                                End If


                                For L2 As Integer = 1 To Convert.ToInt32(txtnoofBox.Text)
                                    dtpmfgDt.Text = Date.Now.Date
                                    Call fill_Shift()
                                    Dim currentDate As DateTime
                                    currentDate = DateTime.ParseExact(dtpmfgDt.Text, "dd/MM/yyyy", Nothing)
                                    Dim sdate As DateTime = System.DateTime.Now
                                    Dim t1 As DateTime = Convert.ToDateTime("22:00:00 PM")
                                    Dim t2 As DateTime = Convert.ToDateTime("23:59:00 PM")
                                    Dim i = DateTime.Compare(sdate, t1)
                                    Dim j = DateTime.Compare(sdate, t2)
                                    If (i = 1) And (j = -1) Then
                                    Else
                                        If cboShift.Text = "C" Then
                                            currentDate = currentDate.AddDays(-1)
                                        End If
                                    End If
                                    mydt = Format(currentDate, "dd/MM/yyyy")

                                    Dim Quarter As String = get_Quarter()
                                    Dim mfgTime As String = Date.Now.TimeOfDay.ToString.Substring(0, 8)
                                    Dim Month As String = mydt.Substring(3, 2)
                                    Dim yyyy As String = mydt.Substring(6, 4)
                                    Dim mfgdate As String = mydt.Substring(0, 2) & mydt.Substring(3, 2) & mydt.Substring(8, 2)
                                    L1BARCODE = "-"

                                    'GEN L2 SRNO.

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
                                        Dim q As String = "insert into L2BarcodeGeneration values('" & L2BARCODE & "'," & SECNPACK_NO & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & mydt & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & L1BARCODE & "')"
                                        Dim com As SqlCommand = New SqlCommand(q, con)
                                        con.Open()
                                        com.ExecuteNonQuery()
                                        con.Close()

                                        'print
                                        Call BarcodePrintScript(L2BARCODE, cboBrandName.Text.Trim, txtBrandID.Text.ToString.Trim, cboProductSize.Text.ToString.Trim, txtSizeCode.Text.Trim, txtclass.Text.Trim & "/" & txtdiv.Text.Trim & txtsdcat.Text.Trim, txtMfgCode.Text.Trim & cboPlantCode.Text.Trim & cboMachineCode.Text.Trim, txtunno.Text.Trim)
                                    Catch ex As Exception
                                        con.Close()
                                        Exit Sub
                                    End Try

                                    'gen L3 sr. no.
                                    Dim PRIM_NO As String = gen_L3_Serial_No()

                                    If Convert.ToDouble(PRIM_NO) = 0 Then
                                        MsgBox("Invalid L3 serial number!!", MsgBoxStyle.Exclamation)
                                        Exit Sub
                                    End If

                                    Dim FROML3 As String = ""
                                    Dim TOL3 As String = ""
                                    'For k As Integer = 1 To Convert.ToInt32(txtnoofL3perL2.Text)
                                    L3BARCODE = txtCountryCode.Text & txtMfgCode.Text & cboPlantCode.Text & cboMachineCode.Text.ToUpper
                                    PRIM_NO = Convert.ToDouble(PRIM_NO)
                                    'If k = 1 Then
                                    '    FROML3 = L3BARCODE
                                    'ElseIf k = Convert.ToInt32(txtnoofL3perL2.Text) Then
                                    '    TOL3 = L3BARCODE
                                    'End If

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
                                        Dim q2 As String = "insert into L3BarcodeGeneration values('" & L3BARCODE & "'," & PRIM_NO & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & mydt & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & L1BARCODE & "','" & L2BARCODE & "')"
                                        Dim com2 As SqlCommand = New SqlCommand(q2, con)
                                        con.Open()
                                        com2.ExecuteNonQuery()
                                        con.Close()

                                        q2 = "insert into BarcodeData values('" & L1BARCODE & "','" & L2BARCODE & "','" & L3BARCODE & "','" & cboBrandName.Text & "','" & txtBrandID.Text & "','" & cboPlantName.Text & "','" & cboPlantCode.Text & "','" & cboProductSize.Text & "','" & txtSizeCode.Text & "','" & mydt & "','" & mfgTime & "','" & cboShift.Text & "','" & Quarter & "','" & Month & "','" & yyyy & "','0','0')"
                                        com2 = New SqlCommand(q2, con)
                                        con.Open()
                                        com2.ExecuteNonQuery()
                                        con.Close()

                                        PRIM_NO = Convert.ToDouble(PRIM_NO) + Convert.ToDouble(txtnoofL3perL2.Text) - 1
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

                                        L3BARCODE = txtCountryCode.Text & txtMfgCode.Text & cboPlantCode.Text & cboMachineCode.Text.ToUpper
                                        L3BARCODE = L3BARCODE & PRIM_NO

                                        Dim q3 As String = "insert into L3BarcodeGeneration values('" & L3BARCODE & "'," & PRIM_NO & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & mydt & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & L1BARCODE & "','" & L2BARCODE & "')"
                                        Dim com3 As SqlCommand = New SqlCommand(q3, con)
                                        con.Open()
                                        com3.ExecuteNonQuery()
                                        con.Close()

                                        q2 = "insert into BarcodeData values('" & L1BARCODE & "','" & L2BARCODE & "','" & L3BARCODE & "','" & cboBrandName.Text & "','" & txtBrandID.Text & "','" & cboPlantName.Text & "','" & cboPlantCode.Text & "','" & cboProductSize.Text & "','" & txtSizeCode.Text & "','" & mydt & "','" & mfgTime & "','" & cboShift.Text & "','" & Quarter & "','" & Month & "','" & yyyy & "','0','0')"
                                        com2 = New SqlCommand(q2, con)
                                        con.Open()
                                        com2.ExecuteNonQuery()
                                        con.Close()

                                        'If k = Convert.ToInt32(txtnoofL3perL2.Text) Then
                                        '    'L3BarcodePrint_DF(FROML3, TOL3)
                                        'End If

                                        PRIM_NO = Convert.ToDouble(PRIM_NO) + 1
                                    Catch ex As Exception
                                        con.Close()
                                        Exit Sub
                                    End Try
                                    'Next

                                    SECNPACK_NO = Convert.ToDouble(SECNPACK_NO) + 1

                                    'ask user to continue to next L2 spool or not
                                    'If MsgBox("Do you want to print Next??", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.No Then
                                    '    'No dont wanto to continue then exit from loops and go to label HER1:
                                    '    GoTo HER2
                                    'End If
                                Next

HER2:                           MsgBox("All Barcode Generated Successfully!", MsgBoxStyle.Information)


                                Try
                                    Dim cmp = New SqlCommand("", con)
                                    con.Open()
                                    cmp.CommandText = "TFS_L3BARCODES"
                                    cmp.CommandType = CommandType.StoredProcedure
                                    cmp.CommandTimeout = 0
                                    cmp.Parameters.AddWithValue("@PCODE", cboPlantCode.Text.Trim)
                                    cmp.Parameters.AddWithValue("@MCODE", cboMachineCode.Text.Trim)
                                    cmp.Parameters.AddWithValue("@MFGDT", mydt)
                                    cmp.ExecuteNonQuery()
                                    con.Close()
                                Catch ex As Exception
                                    con.Close()
                                End Try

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
                                Else
                                    Call clear()
                                End If
                                btnPrint.BackColor = Color.Wheat
                                btnPrint.Enabled = False
                            Catch ex As Exception
                                con.Close()
                            End Try

                        ElseIf rbtnL2Scan.Checked = True Then
                            'L3 PRINTING FROM VIDEOJET
                            Try
                                Dim SECNPACK_NO As String = gen_L2_Serial_No()

                                If Convert.ToDouble(SECNPACK_NO) = 0 Then
                                    MsgBox("Invalid L2 serial number!!", MsgBoxStyle.Exclamation)
                                    Exit Sub
                                End If


                                For L2 As Integer = 1 To Convert.ToInt32(txtnoofBox.Text)
                                    dtpmfgDt.Text = Date.Now.Date
                                    Call fill_Shift()
                                    Dim currentDate As DateTime
                                    currentDate = DateTime.ParseExact(dtpmfgDt.Text, "dd/MM/yyyy", Nothing)
                                    Dim sdate As DateTime = System.DateTime.Now
                                    Dim t1 As DateTime = Convert.ToDateTime("22:00:00 PM")
                                    Dim t2 As DateTime = Convert.ToDateTime("23:59:00 PM")
                                    Dim i = DateTime.Compare(sdate, t1)
                                    Dim j = DateTime.Compare(sdate, t2)
                                    If (i = 1) And (j = -1) Then
                                    Else
                                        If cboShift.Text = "C" Then
                                            currentDate = currentDate.AddDays(-1)
                                        End If
                                    End If
                                    mydt = Format(currentDate, "dd/MM/yyyy")

                                    Dim Quarter As String = get_Quarter()
                                    Dim mfgTime As String = Date.Now.TimeOfDay.ToString.Substring(0, 8)
                                    Dim Month As String = mydt.Substring(3, 2)
                                    Dim yyyy As String = mydt.Substring(6, 4)
                                    Dim mfgdate As String = mydt.Substring(0, 2) & mydt.Substring(3, 2) & mydt.Substring(8, 2)
                                    L1BARCODE = "-"

                                    'GEN L2 SRNO.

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
                                        Dim q As String = "insert into L2BarcodeGeneration values('" & L2BARCODE & "'," & SECNPACK_NO & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & mydt & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & L1BARCODE & "')"
                                        Dim com As SqlCommand = New SqlCommand(q, con)
                                        con.Open()
                                        com.ExecuteNonQuery()
                                        con.Close()

                                        'print
                                        Call BarcodePrintScript(L2BARCODE, cboBrandName.Text.Trim, txtBrandID.Text.ToString.Trim, cboProductSize.Text.ToString.Trim, txtSizeCode.Text.Trim, txtclass.Text.Trim & "/" & txtdiv.Text.Trim & txtsdcat.Text.Trim, txtMfgCode.Text.Trim & cboPlantCode.Text.Trim & cboMachineCode.Text.Trim, txtunno.Text.Trim)
                                    Catch ex As Exception
                                        con.Close()
                                        Exit Sub
                                    End Try

                                    'gen L3 sr. no.
                                    Dim PRIM_NO As String = gen_L3_Serial_No()

                                    If Convert.ToDouble(PRIM_NO) = 0 Then
                                        MsgBox("Invalid L3 serial number!!", MsgBoxStyle.Exclamation)
                                        Exit Sub
                                    End If

                                    For k As Integer = 1 To Convert.ToInt32(txtnoofL3perL2.Text)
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
                                            Dim q2 As String = "insert into L3BarcodeGeneration values('" & L3BARCODE & "'," & PRIM_NO & ",'" & cboCountry.Text.ToUpper.Trim & "','" & txtCountryCode.Text.ToUpper & "','" & cboMfgName.Text.ToUpper.Trim & "','" & cboMfgLoc.Text.ToUpper.Trim & "','" & txtMfgCode.Text.ToUpper.Trim & "','" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & mydt & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & L1BARCODE & "','" & L2BARCODE & "')"
                                            Dim com2 As SqlCommand = New SqlCommand(q2, con)
                                            con.Open()
                                            com2.ExecuteNonQuery()
                                            con.Close()

                                            q2 = "insert into BarcodeData values('" & L1BARCODE & "','" & L2BARCODE & "','" & L3BARCODE & "','" & cboBrandName.Text & "','" & txtBrandID.Text & "','" & cboPlantName.Text & "','" & cboPlantCode.Text & "','" & cboProductSize.Text & "','" & txtSizeCode.Text & "','" & mydt & "','" & mfgTime & "','" & cboShift.Text & "','" & Quarter & "','" & Month & "','" & yyyy & "','0','0')"
                                            com2 = New SqlCommand(q2, con)
                                            con.Open()
                                            com2.ExecuteNonQuery()
                                            con.Close()

                                            PRIM_NO = Convert.ToDouble(PRIM_NO) + 1
                                        Catch ex As Exception
                                            con.Close()
                                            Exit Sub
                                        End Try
                                    Next

                                    'Send command to printer and wait for ack
                                    'if printing done then go for next L2 spool

                                    'ask user to continue to next L2 spool or not
                                    If MsgBox("Do you want to print Next??", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.No Then
                                        'No dont wanto to continue then exit from loops and go to label HER1:
                                        GoTo HER1
                                    End If
                                Next

HER1:                           MsgBox("All Barcode Generated Successfully!", MsgBoxStyle.Information)
                                'pgb.Visible = False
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
    End Sub

    'DF VIDEO JET
    'Private Sub ZipherTextCommsTest()
    '    Try
    '        Dim ip As System.Net.IPAddress
    '        Dim ipp As String = ""
    '        ip = System.Net.IPAddress.Parse(getipadd_line1)
    '        ipp = ip.ToString

    '        irSocket = New Socket(Sockets.AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)

    '        Dim iPortNo As Integer = 3100 '51236
    '        Dim ipEnd As New IPEndPoint(ip, iPortNo)
    '        irSocket.Connect(ipEnd)
    '        If irSocket.Connected Then
    '            MessageBox.Show("Ip Address : " + ip.ToString + " Printer is Connected ")
    '        Else
    '            MessageBox.Show("Ip Address : " + ip.ToString + " Printer is not Connected Please check the Connection ")
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message.ToString(), MsgBoxStyle.Information, "Error")
    '    End Try
    'End Sub
    ''Dim irSocket As Socket = Nothing

End Class
