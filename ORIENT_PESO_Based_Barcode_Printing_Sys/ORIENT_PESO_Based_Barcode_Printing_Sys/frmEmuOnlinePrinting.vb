Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports System.Drawing.Printing
Imports System.Runtime.InteropServices
Imports System.IO.Ports
Imports System.Net.Sockets
Imports System.Net
Imports System.Text
Imports System.Threading


Public Class frmEmuOnlinePrinting

    Dim app As New AppSettingsReader()
    Dim irSocket As Socket
    Dim streamToPrint As StreamReader
    Dim getipadd As String = app.GetValue("Printer_Ip", GetType(String))
    Dim getport As Object = app.GetValue("Printer_Port", GetType(Object))
    Dim conStr As String = app.GetValue("con1", GetType(String))
    Dim conStr1 As String = app.GetValue("con", GetType(String))
    Dim printerName As String = app.GetValue("printerName", GetType(String))
    Dim ScriptSEL As String = app.GetValue("L1Printer", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con2 As SqlConnection = New SqlConnection(conStr1)
    Dim con3 As SqlConnection = New SqlConnection(conStr)
    Dim con4 As SqlConnection = New SqlConnection(conStr)

    Dim con5 As SqlConnection = New SqlConnection(conStr)
    Dim con6 As SqlConnection = New SqlConnection(conStr1)

    Dim con7 As SqlConnection = New SqlConnection(conStr1)

    Dim L2L3_printerName As String = app.GetValue("L2L3_PrinterName", GetType(String))
    Dim L3printfile, L3filetoberead As String
    Dim l3barcodelist As New ArrayList
    Dim ip As System.Net.IPAddress = System.Net.IPAddress.Parse(getipadd)
    Dim iPortNo As Integer = 29043
    Dim ipEnd As New IPEndPoint(ip, iPortNo)
    Public osk As Process

    Dim comport As String = app.GetValue("comport", GetType(String))
    Dim mycomport As SerialPort = New SerialPort(comport)

    Dim ip2 As String = app.GetValue("Scanner_Ip", GetType(String))
    Dim port As Integer = app.GetValue("Scanner_Port", GetType(String))
    Dim clientsocket As New TcpClient()
    Dim serverstream As NetworkStream

    Dim txtnoofstk, dtpmfgDt, country, countrycode, mfgname, mfglocation, mfgcode, plantname, plantcode, shift, prodclass, proddiv As String

    Dim L1 As Integer = 0
    Dim L3 As Integer = 0

    'timer delay
    Dim sec_time As Integer = app.GetValue("sec_time", GetType(String))
    Dim sec_interval As Integer = app.GetValue("sec_interval", GetType(String))
    Public flag As Boolean = False
    Private TargetDT As DateTime
    Private CountDownFrom As TimeSpan = TimeSpan.FromSeconds(sec_time)


    Private Sub frmEmuOnlinePrinting_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        Call fill_Country()
        Call fill_MFGname()
        Call fill_MFGLPlantName()
        Call clear()
        L1count.Text = L1
    End Sub

    Public Sub fill_Country()
        Try
            Dim q As String = "select distinct cname from CountryMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                country = rd.GetValue(0)
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        'select county code'
        Call fill_Country_Code()

    End Sub

    Public Sub fill_Country_Code()
        Try
            Dim q As String = "select distinct code from CountryMaster where cname='" & country.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                countrycode = rd.GetValue(0)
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
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                mfgname = rd.GetValue(0)
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        'select mfg location'
        Call fill_MFGLocation()

    End Sub

    Public Sub fill_MFGLocation()
        Try
            Dim q As String = "select distinct mfgloc from MFGLocationMaster where mfgname='" & mfgname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                mfglocation = rd.GetValue(0)
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        'select mfg code'
        Call fill_MFGLocation_Code()

    End Sub

    Public Sub fill_MFGLocation_Code()
        Try
            Dim q As String = "select distinct maincode from MFGLocationMaster where mfgloc='" & mfglocation.ToUpper.Trim & "' and mfgname='" & mfgname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                mfgcode = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_MFGLPlantName()
        Try
            Dim q As String = "select distinct pname from PlantMaster where pname='EMULSION'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                plantname = rd.GetValue(0)
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        'select mfgplant code'
        Call fill_MFGPlantCode()

    End Sub

    Public Sub fill_MFGPlantCode()
        Try
            Dim q As String = "select distinct pcode from PlantMaster where pname='" & plantname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboPlantCode.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        'select machine code'

    End Sub

    Public Sub fill_MFGPlant_Machine_Code()
        Try
            Dim q As String = "select distinct mcode from MachineCodeMaster where pcode='" & cboPlantCode.Text.Trim & "' and pname='" & plantname & "'"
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

        'fetch Shift'
        Call fill_Shift()

        'fetch brandname'
        Call fill_BrandName()

    End Sub

    Public Sub fill_Shift()
        'Try
        '    Dim SH As String = ""
        '    Dim q As String = "select shift from ShiftManagement WHERE pname='" & plantname & "' and pcode='" & cboPlantCode.Text & "' and activeF='1'"
        '    Dim com As SqlCommand = New SqlCommand(q, con)
        '    con.Open()
        '    Dim rd As SqlDataReader = com.ExecuteReader
        '    If rd.Read Then
        '        SH = rd.GetValue(0).ToString.Trim
        '    End If
        '    con.Close()

        '    Dim FA, TA, FB, TB, FC, TC As String

        '    Try
        '        Dim qf As String = "select fromT,toT from ShiftMaster where shift='A'"
        '        Dim c = New SqlCommand(qf, con)
        '        con.Open()
        '        Dim rc = c.ExecuteReader
        '        If rc.Read Then
        '            FA = rc.GetValue(0)
        '            TA = rc.GetValue(1)
        '        End If
        '        con.Close()
        '    Catch ex As Exception
        '        con.Close()
        '    End Try

        '    Try
        '        Dim qf As String = "select fromT,toT from ShiftMaster where shift='B'"
        '        Dim c = New SqlCommand(qf, con)
        '        con.Open()
        '        Dim rc = c.ExecuteReader
        '        If rc.Read Then
        '            FB = rc.GetValue(0)
        '            TB = rc.GetValue(1)
        '        End If
        '        con.Close()
        '    Catch ex As Exception
        '        con.Close()
        '    End Try

        '    Try
        '        Dim qf As String = "select fromT,toT from ShiftMaster where shift='C'"
        '        Dim c = New SqlCommand(qf, con)
        '        con.Open()
        '        Dim rc = c.ExecuteReader
        '        If rc.Read Then
        '            FC = rc.GetValue(0)
        '            TC = rc.GetValue(1)
        '        End If
        '        con.Close()
        '    Catch ex As Exception
        '        con.Close()
        '    End Try

        '    If SH = "A,B,C" Then
        '        'logic for shift

        '        Dim sdate As DateTime = System.DateTime.Now
        '        Dim arr() = sdate.ToString.Split(" ")
        '        Dim sysdtime As String = arr(0).ToString
        '        Dim fg As Boolean = True
        '        Dim tm As String = arr(1) & " " & arr(2)

        '        Dim shift As String = ""
        '        Dim t1 As DateTime = Convert.ToDateTime(FA)
        '        Dim t2 As DateTime = Convert.ToDateTime(TA)
        '        Dim i As Integer = DateTime.Compare(sdate, t1)
        '        Dim j As Integer = DateTime.Compare(sdate, t2)

        '        If (i = 1 Or i = 0) And (j = -1) And fg = True Then
        '            shift = "A"
        '            fg = False
        '        End If


        '        t1 = Convert.ToDateTime(FB)
        '        t2 = Convert.ToDateTime(TB)
        '        i = DateTime.Compare(sdate, t1)
        '        j = DateTime.Compare(sdate, t2)
        '        If (i = 1 Or i = 0) And (j = -1 Or j = 0) And fg = True Then
        '            shift = "B"
        '            fg = False
        '        End If

        '        t1 = Convert.ToDateTime(FC)
        '        t2 = Convert.ToDateTime(TC)
        '        i = DateTime.Compare(sdate, t1)
        '        j = DateTime.Compare(sdate, t2)
        '        If (i = 1 Or i = -1 Or i = 0) And (j = -1 Or j = 1) And fg = True Then
        '            shift = "C"
        '            fg = False
        '        End If
        '        cboShift.Text = shift
        '    ElseIf SH = "G" Then
        '        cboShift.Text = SH
        '    End If
        'Catch ex As Exception
        '    con.Close()
        'End Try

        Try
            Dim q As String = "select distinct shift from ShiftMaster"
            Dim com = New SqlCommand(q, con)
            cboShift.Items.Clear()
            con.Open()
            Dim rd = com.ExecuteReader
            While rd.Read
                cboShift.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        'MsgBox(shift)
    End Sub

    Public Sub fill_BrandName()
        Try
            Dim q As String = "select distinct bname from BrandMaster where pcode='" & cboPlantCode.Text & "' and pname='" & plantname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con2)
            cboBrandName.Items.Clear()
            'cboBrandName.Text = ""
            'txtBrandID.Text = ""
            con2.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboBrandName.Items.Add(rd.GetValue(0))
            End While
            con2.Close()
        Catch ex As Exception
            con2.Close()
        End Try
    End Sub

    Private Sub cboBrandName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboBrandName.SelectedIndexChanged
        If cboBrandName.Text <> "" Then
            Call fill_BrandID()
            Call fill_ProductSize()
        End If
    End Sub

    Public Sub fill_BrandID()
        Try
            Dim q As String = "select bid from BrandMaster where bname='" & cboBrandName.Text.ToUpper.Trim & "' and pcode='" & cboPlantCode.Text.ToUpper.Trim & "' and pname='" & plantname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con2)
            con2.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            If rd.Read Then
                txtBrandID.Text = rd.GetValue(0)
            End If
            con2.Close()
            rd.Close()
        Catch ex As Exception
            con2.Close()
        End Try
    End Sub

    Public Sub fill_ProductSize()
        Try
            Dim q As String = "select distinct psize from ProductMaster where bname='" & cboBrandName.Text.ToUpper.Trim & "' and ptypecode='" & cboPlantCode.Text.ToUpper.Trim & "' and ptype='" & plantname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con2)
            con2.Open()
            cboProductSize.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader()
            While rd.Read
                cboProductSize.Items.Add(rd.GetValue(0))
            End While
            con2.Close()
        Catch ex As Exception
            con2.Close()
        End Try
    End Sub

    Public Sub fill_ProductDetails()
        Try
            Dim q As String = "select psizecode,class,division,L1netwt,noofL2,noofL3perL2,noofL3perL1,sdcat,unnoclass,unit from ProductMaster where psize='" & cboProductSize.Text.ToUpper.Trim & "' and bname='" & cboBrandName.Text.ToUpper.Trim & "' and ptypecode='" & cboPlantCode.Text.ToUpper.Trim & "' and ptype='" & plantname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con2)
            con2.Open()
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
            con2.Close()
        Catch ex As Exception
            con2.Close()
        End Try
    End Sub

    Private Sub cboProductSize_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboProductSize.SelectedIndexChanged
        If cboProductSize.Text <> "" Then
            Call fill_ProductDetails()
        End If
    End Sub

    Public L1BARCODE As String = ""
    Public L3BARCODE As String = ""
    Public L2BARCODE As String = ""
    Public L3BARCODE1 As String = ""
    Dim mydt As String

    Public Sub gen_l1barcode()

        dtpmfgDt = Date.Now.Date
        'Call fill_Shift()
        Dim currentDate As DateTime
        currentDate = DateTime.ParseExact(dtpmfgDt, "dd/MM/yyyy", Nothing)
        Dim sdate As DateTime = System.DateTime.Now
        Dim t1 As DateTime = Convert.ToDateTime("22:00:00 PM")
        Dim t2 As DateTime = Convert.ToDateTime("23:59:00 PM")
        Dim i = DateTime.Compare(sdate, t1)
        Dim j = DateTime.Compare(sdate, t2)
        If (i = 1) And (j = -1) Then
        Else
            If shift = "C" Then
                currentDate = currentDate.AddDays(-1)
            End If
        End If
        mydt = Format(currentDate, "dd/MM/yyyy")


        If cboBrandName.Text <> "" And country <> "" And cboMachineCode.Text <> "" And mfglocation <> "" And mfgname <> "" And cboPlantCode.Text <> "" And plantname <> "" And cboProductSize.Text <> "" And cboShift.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And countrycode <> "" Then
            If txtdiv.Text <> "" And txtsdcat.Text <> "" And txtunno.Text <> "" And txtL1netwt.Text <> "" And mfgcode <> "" And txtnoofL2.Text <> "" And txtnoofL3perL1.Text <> "" And txtnoofL3perL2.Text <> "" And txtSizeCode.Text <> "" Then
                Dim mfgdate As String = mydt.Substring(0, 2) & mydt.Substring(3, 2) & mydt.Substring(8, 2)
                L1BARCODE = countrycode & mfgcode & mfgdate & cboShift.Text & txtBrandID.Text & txtSizeCode.Text & cboPlantCode.Text
                'gen L1 sr. no.
                Dim BoxNo As String = gen_L1_Serial_No()
                L1BARCODE = L1BARCODE & BoxNo
                txtl1barcode.Text = L1BARCODE
            End If
        End If
    End Sub

    Public Function gen_L1_Serial_No()
        Dim con4 As SqlConnection = New SqlConnection(conStr)
        Dim L1Sno As String = ""
        Dim Quarter As String = get_Quarter()
        Dim Sno As Integer = 0
        Dim yyyy As String = mydt.Substring(6, 4)
        Try
            Dim q As String = "select ISNULL(max(srno),0) from L1BarcodeGeneration where mfgdt='" & mydt.ToString & "' and brandID='" & txtBrandID.Text & "' and brandname='" & cboBrandName.Text.ToUpper.Trim & "' and productSize='" & cboProductSize.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con4)
            con4.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                Sno = rd.GetValue(0)
                Sno += 1
            End If
            con4.Close()
        Catch ex As Exception
            Sno = 0
            con4.Close()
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


    Public Function gen_L3_Serial_No()
        Dim L3Sno As String = ""
        Dim Sno As Integer = 0
        Try
            Dim q As String = "select isnull(max(srno)+1,1) from L3BarcodeGeneration where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "' and mcode='" & cboMachineCode.Text.Trim & "'"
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

    Private Function gen_l3barcode() As String

        Dim PRIM_NO As String = gen_L3_Serial_No()
        If Convert.ToDouble(PRIM_NO) = 0 Then
            MsgBox("Invalid L3 serial number!!", MsgBoxStyle.Exclamation)
            Return Nothing
            Exit Function
        End If

        L3BARCODE = countrycode & mfgcode & plantcode & cboMachineCode.Text.ToUpper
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
        txtl3barcode.Text = L3BARCODE

        Return PRIM_NO
    End Function

    Dim PrintFlag As Integer = 0

    Private Sub btngenBarcode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btngenBarcode.Click
        Dim outstr1 As String = ""
        Dim instr1 As String = ""

        Dim num As Integer() = New Integer(2) {}
        Dim vin As Byte
        Dim count As Integer = 0
        Dim prvcount As Integer = 0
        Dim irSocket1 As Socket
        Dim tcp As New TcpClient()
        If PrintFlag = 0 Then
            PrintFlag = 1
            If MsgBox("Are you Sure? Do you want to Start Scanning!", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.No Then
                PrintFlag = 0
                Exit Sub
            Else


                Try
                    Dim q1 As String = "select Flag,brandname,brandid,psizecode from onlineflag where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "'"
                    Dim com1 As SqlCommand = New SqlCommand(q1, con1)
                    con1.Open()
                    Dim rd1 = com1.ExecuteReader
                    If rd1.Read Then
                        If rd1.GetValue(0) = "0" Then
                            'if data is not fetched from server'
                            MsgBox("Please Fetch Data From Server!", MsgBoxStyle.Information)
                        ElseIf rd1.GetValue(0) = "1" Then

                            btngenBarcode.BackColor = Color.Red
                            btngenBarcode.Text = "Stop"
                            'if data is fetched from server'

                            If rd1.GetValue(1) = cboBrandName.Text.Trim And rd1.GetValue(2) = txtBrandID.Text.Trim And rd1.GetValue(3) = txtSizeCode.Text Then

                                'if selected product is same as sync'

                                If cboBrandName.Text <> "" And country <> "" And cboMachineCode.Text <> "" And mfglocation <> "" And mfgname <> "" And cboPlantCode.Text <> "" And plantname <> "" And cboProductSize.Text <> "" And cboShift.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And countrycode <> "" Then
                                    If txtdiv.Text <> "" And txtsdcat.Text <> "" And txtunno.Text <> "" And txtL1netwt.Text <> "" And mfgcode <> "" And txtnoofL2.Text <> "" And txtnoofL3perL1.Text <> "" And txtnoofL3perL2.Text <> "" And txtSizeCode.Text <> "" Then
                                        Try


                                            'Start(Printing) '

                                            irSocket = New Socket(Sockets.AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
                                            irSocket.Connect(ipEnd)
                                            If irSocket.Connected = True Then
                                                Call Printcmd()
                                            End If
                                            irSocket.Close()

                                            'L3 barcode fetch
                                            Dim PRIM_NO As String = gen_L3_Serial_No()

                                            l3barcodelist.Clear()
                                            Dim i As Integer = 1

                                            'comport setting'
                                            mycomport.BaudRate = 9600
                                            mycomport.StopBits = 1
                                            mycomport.Parity = Parity.None
                                            mycomport.DataBits = 8



                                            Timer2.Enabled = True
                                            Timer2.Start()

                                            While True

                                                'resetting(count) '
                                                mycomport.Open()
                                                mycomport.Write("rest1#")
                                                mycomport.Close()

                                                Dim Mainflag As Integer = 0
                                                Dim LASTL3 As String = ""

                                                'data preparing
                                                Dim Quarter As String = get_Quarter()
                                                Dim mfgTime As String = Date.Now.TimeOfDay.ToString.Substring(0, 8)
                                                Dim Month As String = dtpmfgDt.Substring(3, 2)
                                                Dim yyyy As String = dtpmfgDt.Substring(6, 4)
                                                Dim mfgdate As String = dtpmfgDt.Substring(0, 2) & dtpmfgDt.Substring(3, 2) & dtpmfgDt.Substring(8, 2)



                                                'L2 barcodes
                                                For L2 As Integer = 1 To Convert.ToInt32(txtnoofL2.Text)


                                                    'L3 barcodes scanning
                                                    While i > 0

                                                        Dim rd As SqlDataReader
                                                        Dim checkflag As Integer = 0
                                                        Dim l1check As String = ""
                                                        Dim l2check As String = ""
                                                        Dim len1 As Integer = 0

                                                        'L1barcode count visible'
                                                        Label4.Visible = True
                                                        L1count.Visible = True


                                                        'Reading(count) '
                                                        mycomport.Open()
                                                        mycomport.Write("data1#")
                                                        count = mycomport.ReadLine()
                                                        mycomport.Close()
                                                        'count = Convert.ToInt32(TextBox1.Text)


                                                        Label6.Text = count


                                                        lblL3count.Text = Mainflag
                                                        Application.DoEvents()
                                                        txtL3BarcodeSlurry.Focus()

                                                        L3BARCODE1 = txtL3BarcodeSlurry.Text

                                                        If count > prvcount Then

                                                            If Convert.ToDouble(PRIM_NO) = 0 Then
                                                                MsgBox("Invalid L3 serial number!!", MsgBoxStyle.Exclamation)
                                                                'Exit Sub
                                                            End If

                                                            L3BARCODE1 = countrycode & mfgcode & cboPlantCode.Text & cboMachineCode.Text.ToUpper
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

                                                            L3BARCODE1 = L3BARCODE1 & PRIM_NO

                                                        End If

                                                        txtL3BarcodeSlurry.Text = L3BARCODE1

                                                        If txtL3BarcodeSlurry.Text <> "" And (txtL3BarcodeSlurry.Text.Length = 23 Or txtL3BarcodeSlurry.Text.ToUpper = "EXIT") Then


                                                            If txtL3BarcodeSlurry.Text = "EXIT" Then
                                                                If Mainflag > 0 And Mainflag Mod Convert.ToInt32(txtnoofL3perL1.Text) = 0 Then
                                                                    GoTo HER1

                                                                ElseIf Mainflag = 0 And txtL3BarcodeSlurry.Text.ToUpper = "EXIT" Then
                                                                    GoTo HER1
                                                                ElseIf Mainflag > 0 And txtL3BarcodeSlurry.Text.ToUpper = "EXIT" Then

                                                                    GoTo HER1
                                                                Else
                                                                    MsgBox("Please scan L3Barcode first!", MsgBoxStyle.Exclamation)
                                                                End If
                                                            ElseIf L3BARCODE1 <> "" And L3BARCODE1.Length = 23 Then

                                                                Try
                                                                    Dim Str As String = "select L3barcode,L1barcode,L2barcode from L3BarcodeGeneration where L3barcode = @code and brandID='" & txtBrandID.Text.Trim & "' and psizeCode='" & txtSizeCode.Text.Trim.ToUpper & "'"
                                                                    Dim com As SqlCommand = New SqlCommand(Str, con)
                                                                    com.Parameters.AddWithValue("code", L3BARCODE1)
                                                                    con.Open()
                                                                    rd = com.ExecuteReader
                                                                    If rd.Read() Then
                                                                        checkflag = 0
                                                                    Else
                                                                        checkflag = 1
                                                                    End If
                                                                    rd.Close()
                                                                    con.Close()
                                                                Catch ex As Exception
                                                                    rd.Close()
                                                                    con.Close()
                                                                End Try


                                                                If checkflag = 1 Then
                                                                    'set last L3 barcode for retrival'
                                                                    txtlastlastl3.Text = L3BARCODE1

                                                                    If cboPlantCode.Text = L3BARCODE1.Substring(5, 2) Then ' plant is valid or not 

                                                                        If Mainflag > 0 And Mainflag = (Convert.ToInt32(txtnoofL3perL1.Text) - 1) Then
                                                                            If Not l3barcodelist.Contains(L3BARCODE1.Trim) Then
                                                                                l3barcodelist.Add(L3BARCODE1.Trim)

                                                                                If l3barcodelist.Count = Convert.ToInt32(txtnoofL3perL1.Text) Then


                                                                                    For p As Integer = 0 To l3barcodelist.Count - 1

                                                                                        'INSERT INTO L3 Barcode Generation
                                                                                        Dim str As String = "insert into L3BarcodeGeneration values('" & l3barcodelist(p).ToString & "'," & Convert.ToInt32(l3barcodelist(p).ToString.Substring(8, 15)) & ",'" & country.ToUpper.Trim & "','" & countrycode.ToUpper.Trim & "','" & mfgname.ToUpper.Trim & "','" & mfglocation.ToUpper.Trim & "','" & mfgcode.ToUpper.Trim & "','" & plantname.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.Trim & "','" & cboProductSize.Text.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text.Trim & "','" & txtunno.Text.Trim & "','" & dtpmfgDt.Trim & "'," & Quarter & ",'" & mfgTime & "','" & Month & "','" & yyyy & "','-','-','0')"
                                                                                        Dim com2 As SqlCommand = New SqlCommand(str, con)
                                                                                        con.Open()
                                                                                        com2.ExecuteNonQuery()
                                                                                        con.Close()
                                                                                    Next


                                                                                    Mainflag += 1
                                                                                    prvcount = 0
                                                                                    Label5.Text = prvcount
                                                                                    'mycomport.Open()
                                                                                    'mycomport.Write("rest1#")
                                                                                    'mycomport.Close()
                                                                                    PRIM_NO = Convert.ToString(Convert.ToInt32(PRIM_NO) + 1)
                                                                                End If

                                                                            Else
                                                                                'MsgBox("Already Scanned")
                                                                            End If

                                                                        Else
                                                                            If Not l3barcodelist.Contains(L3BARCODE1.Trim) Then
                                                                                l3barcodelist.Add(L3BARCODE1.Trim)
                                                                                Mainflag += 1
                                                                                prvcount = count
                                                                                Label5.Text = prvcount
                                                                                PRIM_NO = Convert.ToString(Convert.ToInt32(PRIM_NO) + 1)
                                                                            Else
                                                                                'MsgBox("Already Scanned")
                                                                            End If
                                                                        End If

                                                                        'If count Mod 9 = 0 Then

                                                                        Try
                                                                            If Mainflag Mod Convert.ToInt32(txtnoofL3perL1.Text) = 0 Then
                                                                                txtL3BarcodeSlurry.Text = ""
                                                                                L1 += 1
                                                                                L1count.Text = L1
                                                                                l3barcodelist.Clear()
                                                                                Exit While
                                                                            End If
                                                                        Catch ex As Exception
                                                                        End Try
                                                                        'End If

                                                                    Else
                                                                        MsgBox("Scanned L3 Barcode not belongs to selected plant code", MsgBoxStyle.Exclamation)
                                                                    End If
                                                                Else
                                                                    MsgBox("Invalid L3 Barcode!!", MsgBoxStyle.Exclamation)
                                                                End If
                                                            End If
                                                            txtL3BarcodeSlurry.Text = ""
                                                            L3BARCODE1 = ""
                                                        End If


                                                    End While
                                                Next

                                                If Mainflag Mod Convert.ToInt32(txtnoofL3perL1.Text) = 0 And InStr(L3BARCODE1, "EXIT") Then
                                                    Exit While
                                                Else
                                                    Continue While
                                                End If
                                            End While
                                        Catch ex As Exception
                                            MsgBox(ex.Message)

                                            'MsgBox("Printer Is Not connected !!", MsgBoxStyle.Exclamation)
                                            GoTo HER1
                                        End Try

HER1:

                                        Timer2.Enabled = False
                                        Timer2.Stop()

                                        Try
                                            'Stop Printing'

                                            irSocket = New Socket(Sockets.AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
                                            irSocket.Connect(ipEnd)
                                            If irSocket.Connected = True Then
                                                Call stopPrintcmd()
                                            End If
                                            irSocket.Close()
                                        Catch ex As Exception
                                            MsgBox("Printer Is Not connected !!", MsgBoxStyle.Exclamation)
                                        End Try

                                        'MsgBox("Press Ok To Start The SYNC!!", MsgBoxStyle.Information)

                                        'Data Is Send To Server Pc'
                                        Call SYNC()

                                        MsgBox("All Barcode Generated Successfully!", MsgBoxStyle.Information)

                                        Call clear()

                                    Else
                                        MsgBox("Please Select L1Barcode Details!", MsgBoxStyle.Information)
                                    End If
                                Else
                                    MsgBox("Please Select L1Barcode Details!", MsgBoxStyle.Information)
                                End If

                            Else
                                MsgBox("Please SYNC Previous Product Before Selecting Another Product!", MsgBoxStyle.Information)
                            End If

                        End If
                    End If
                    con1.Close()
                Catch ex As Exception
                    con1.Close()
                    PrintFlag = 0
                End Try
            End If
        ElseIf PrintFlag = 1 Then

            PrintFlag = 0
            If BackgroundWorker1.IsBusy Then
                BackgroundWorker1.CancelAsync()
            End If

            txtL3BarcodeSlurry.Text = "EXIT"

        End If
    End Sub


    Private Sub bntfetch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bntfetch.Click
        Dim con3 As SqlConnection = New SqlConnection(conStr)
        'MsgBox(txtnoofstk & "," & cboBrandName.Text & "," & country & "," & cboMachineCode.Text & "," & mfglocation & " ," & mfgname & "," & plantcode & "," & plantname & "," + cboProductSize.Text + "," + cboShift.Text + "," + txtBrandID.Text & "," & txtclass.Text & "," & countrycode)
        If txtnoofstk <> "" And cboBrandName.Text <> "" And country <> "" And cboMachineCode.Text <> "" And mfglocation <> "" And mfgname <> "" And cboPlantCode.Text <> "" And plantname <> "" And cboProductSize.Text <> "" And cboShift.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And countrycode <> "" Then

            Try
                Dim q1 As String = "select Flag from onlineflag where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "'"
                Dim com1 As SqlCommand = New SqlCommand(q1, con3)
                con3.Open()
                Dim rd1 = com1.ExecuteReader
                If rd1.Read Then
                    If rd1.GetValue(0) = "0" Then

                        'fetching data from server to local database'

                        dtpmfgDt = Date.Now.Date
                        Dim currentDate As DateTime
                        currentDate = DateTime.ParseExact(dtpmfgDt, "dd/MM/yyyy", Nothing)
                        mydt = Format(currentDate, "dd/MM/yyyy")

                        'L1 barcode Ftech'
                        Dim L1Sno As String = ""
                        Dim Quarter As String = get_Quarter()
                        Dim Sno As Integer = 0
                        Dim yyyy As String = mydt.Substring(6, 4)
                        Try
                            Dim q As String = "select ISNULL(max(srno),0) from L1BarcodeGeneration where mfgdt='" & mydt.ToString & "' and brandID='" & txtBrandID.Text & "' and brandname='" & cboBrandName.Text.ToUpper.Trim & "' and productSize='" & cboProductSize.Text.ToUpper.Trim & "'"
                            Dim com As SqlCommand = New SqlCommand(q, con2)
                            con2.Open()
                            Dim rd As SqlDataReader = com.ExecuteReader
                            If rd.Read Then
                                Sno = rd.GetValue(0)
                            End If
                            con2.Close()
                        Catch ex As Exception
                            con2.Close()
                        End Try

                        'insert into local server l1barcode'
                        Try
                            Dim q2 As String = "insert into L1BarcodeGeneration values('-'," & Sno & ",'-','-','-','-','-','-','-','-','-','" & cboBrandName.Text.Trim & "','" & txtBrandID.Text.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.Trim & "','-','-','" & mydt.ToString() & "','" & Quarter & "','-','-','" & yyyy & "'," & txtL1netwt.Text & ",'" & txtL1netunit.Text & "'," & txtnoofL2.Text & " ," & txtnoofL3perL1.Text & ",'-','-','N')"
                            Dim com2 As SqlCommand = New SqlCommand(q2, con)
                            con.Open()
                            com2.ExecuteNonQuery()
                            con.Close()
                        Catch ex As Exception
                            Sno = 0
                            con.Close()
                        End Try

                        'L3barcode fetch from central server'
                        Dim L3Sno As String = ""
                        Try
                            Dim q As String = "select isnull(max(srno),0) from L3BarcodeGeneration where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "' and mcode='" & cboMachineCode.Text.Trim & "'"
                            Dim com As SqlCommand = New SqlCommand(q, con2)
                            con2.Open()
                            Dim rd = com.ExecuteReader
                            If rd.Read Then
                                Sno = rd.GetValue(0)
                            End If
                            con2.Close()
                        Catch ex As Exception
                            Sno = 0
                            con2.Close()
                        End Try

                        'l3 barcode insert into local server'
                        Try
                            Dim q As String = "insert into L3BarcodeGeneration values('-'," & Sno & ",'-','-','-','-','-','" & plantname.Trim & "','" & cboPlantCode.Text.Trim & "','" & cboMachineCode.Text.Trim & "','-','-','-','-','-','-','-','-','-','-','-','-','-','-','1')"
                            Dim com As SqlCommand = New SqlCommand(q, con)
                            con.Open()
                            com.ExecuteNonQuery()
                            con.Close()
                        Catch ex As Exception
                            con.Close()
                        End Try

                        'L2 Barcode Fetching from server'
                        Try
                            Dim q As String = "select isnull(max(srno),0) from L2BarcodeGeneration where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "' and mcode='" & cboMachineCode.Text & "'"
                            Dim com As SqlCommand = New SqlCommand(q, con2)
                            con2.Open()
                            Dim rd = com.ExecuteReader
                            If rd.Read Then
                                Sno = rd.GetValue(0)
                            End If
                            con2.Close()
                        Catch ex As Exception

                            con2.Close()
                        End Try

                        'l2barcode insert into local server'
                        Try
                            Dim q As String = "insert into L2BarcodeGeneration values('-'," & Sno & ",'-','-','-','-','-','" & plantname.Trim & "','" & cboPlantCode.Text.Trim & "','" & cboMachineCode.Text.Trim & "','-','-','-','-','-','-','-','-','-','-','-','-','-')"
                            Dim com As SqlCommand = New SqlCommand(q, con)
                            con.Open()
                            com.ExecuteNonQuery()
                            con.Close()
                        Catch ex As Exception
                            con.Close()
                        End Try


                        'update online flag on local server'

                        Try
                            Dim q As String = "update onlineflag set flag='1',brandname='" & cboBrandName.Text.Trim & "',brandid='" & txtBrandID.Text.Trim & "',psizecode='" & txtSizeCode.Text.Trim & "' where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "'"
                            Dim com As SqlCommand = New SqlCommand(q, con)
                            con.Open()
                            com.ExecuteNonQuery()
                            con.Close()
                        Catch ex As Exception
                            con.Close()
                        End Try

                        Try
                            Dim q As String = "update LockL3 set flag='Y' where plantname='EMULSION' and pcode='" & cboPlantCode.Text.Trim & "'"
                            Dim com As SqlCommand = New SqlCommand(q, con2)
                            con2.Open()
                            com.ExecuteNonQuery()
                            con2.Close()
                        Catch ex As Exception
                            con2.Close()
                        End Try

                        'MsgBox("Data Successfully Fetched !!")

                    ElseIf rd1.GetValue(0) = "1" Then
                        'MsgBox("Details is Already Fetched please continue printing")
                    End If

                End If
                con3.Close()
            Catch ex As Exception
                con3.Close()
            End Try

        Else
            'MsgBox("Please Select L1barcode The Details", MsgBoxStyle.Exclamation)
        End If

    End Sub

    Private Sub l2barcode_gen()
        L2BARCODE = countrycode & mfgcode & plantcode & cboMachineCode.Text.ToUpper
        'gen L2 sr. no.
        Dim SECNPACK_NO As String = gen_L2_Serial_No()

        If Convert.ToInt64(SECNPACK_NO) = 999999999999 Then
            MsgBox("L2 Barcode sr. no. reached to max limit", MsgBoxStyle.Exclamation)
            con.Close()
            Exit Sub
        End If

        L2BARCODE = L2BARCODE & SECNPACK_NO

    End Sub

    Public Function gen_L2_Serial_No()
        Dim L2Sno As String = ""
        Dim Sno As Long = 0
        Try
            Dim q As String = "select isnull(max(srno)+1,1) from L2BarcodeGeneration where plantname='" & plantname.Trim & "' and pcode='" & plantcode.Trim & "' and mcode='" & cboMachineCode.Text & "'"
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


    Private Sub btnPrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnPrint.Click
        If cboBrandName.Text <> "" And country <> "" And cboMachineCode.Text <> "" And mfglocation <> "" And mfgname <> "" And cboPlantCode.Text <> "" And plantname <> "" And cboProductSize.Text <> "" And cboShift.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And countrycode <> "" Then

            Dim prodcount As Integer = checkifproduction()

            If prodcount > 0 Then

                MsgBox("Slurry Production is not closed Properly Please Closed Slurry Production Properly", MsgBoxStyle.Information)
                Exit Sub

            End If

            Call bntfetch_Click(sender, e)

                Dim con4 As SqlConnection = New SqlConnection(conStr)

                Try
                    Dim q1 As String = "select Flag,brandname,brandid,psizecode from onlineflag where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "'"
                    Dim com1 As SqlCommand = New SqlCommand(q1, con4)
                    con4.Open()
                    Dim rd1 = com1.ExecuteReader
                    If rd1.Read Then
                        If rd1.GetValue(0) = "0" Then
                            MsgBox("Please Fetch Data From Server!", MsgBoxStyle.Information)
                        ElseIf rd1.GetValue(0) = "1" Then
                            If rd1.GetValue(1) = cboBrandName.Text.Trim And rd1.GetValue(2) = txtBrandID.Text.Trim And rd1.GetValue(3) = txtSizeCode.Text Then
                                'Generate L1barcode'
                                Call gen_l1barcode()

                                'Generate L3barcode'
                                Dim L3 As String = countrycode & mfgcode & cboPlantCode.Text & cboMachineCode.Text.ToUpper & gen_l3barcode()

                            'downloadmsg(L3)

                            'Connect printer'
                            Call CommsTest(L3)


                            If L1BARCODE.Length = 27 Then
                                    btngenBarcode.BackColor = Color.LightGreen
                                    btngenBarcode.Enabled = True
                                End If

                            Else
                                MsgBox("Please SYNC Previous Product Before Selecting Another Product!", MsgBoxStyle.Information)
                            End If
                        End If
                    End If
                    con4.Close()
                Catch ex As Exception
                    con4.Close()
                End Try
            Else
                MsgBox("Please Select L1barcode Details!", MsgBoxStyle.Information)
        End If

    End Sub

    Dim printFile As String = Application.StartupPath & "\KEL_PC42T_Var_Script.txt"
    Dim fileToberead As String = Application.StartupPath & "\KEL_PC42T_Value_Script.txt"

    Private Sub BarcodePrintScript(ByVal L1Barcode As String, ByVal mfgname As String, ByVal brand As String, ByVal size As String, ByVal sizeCode As String, ByVal mfgDt As String, ByVal BoxNo As String, ByVal noofL3 As String, ByVal L1Netwt As String, ByVal L1Netunit As String, ByVal mfgCode As String, ByVal Pcode As String, ByVal CLS As String, ByVal Div As String, ByVal SD As String, ByVal UNNO As String, ByVal CountryCode As String, ByVal ddmmyy As String, ByVal BID As String, ByVal shift As String)
        Try
            If ScriptSEL = "1" Then
                printFile = Application.StartupPath & "\ORT_100x100_Var_Script.prn"
                fileToberead = Application.StartupPath & "\ORT_100x100_Value_Script.prn"
            ElseIf ScriptSEL = "2" Then
                printFile = Application.StartupPath & "\SHD_ARGOX_Var_Script.txt"
                fileToberead = Application.StartupPath & "\SHD_ARGOX_Value_Script.txt"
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
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D021>", txtnoofsticker.Text), False)
            RawPrinterHelper.SendFileToPrinter(printerName, fileToberead)
        Catch ex As Exception
        End Try
    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        dtpmfgDt = Date.Now.Date
        Call fill_Shift()
        Dim currentDate As DateTime
        currentDate = DateTime.ParseExact(dtpmfgDt, "dd/MM/yyyy", Nothing)
        Dim sdate As DateTime = System.DateTime.Now
        Dim t1 As DateTime = Convert.ToDateTime("22:00:00 PM")
        Dim t2 As DateTime = Convert.ToDateTime("23:59:59 PM")
        Dim i = DateTime.Compare(sdate, t1)
        Dim j = DateTime.Compare(sdate, t2)
        If (i = 1) And (j = -1) Then
        Else
            If shift = "C" Then
                currentDate = currentDate.AddDays(-1)
            End If
        End If
        mydt = Format(currentDate, "dd/MM/yyyy")
    End Sub

    Public Sub clear()
        PrintFlag = 0
        L1 = 0
        L3 = 0
        Label4.Visible = False
        L1count.Text = ""
        L1count.Visible = False
        lblL3count.Text = 0
        txtnoofstk = "1"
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
        txtl1barcode.Text = ""
        txtl3barcode.Text = ""
        txtL3BarcodeSlurry.Text = ""
        txtlastlastl3.Text = ""
        btngenBarcode.BackColor = Color.Wheat
        btngenBarcode.Enabled = False
        cboPlantCode.Text = ""
        cboMachineCode.Text = ""
        cboShift.Text = ""
        btngenBarcode.Text = "Start"
    End Sub

    Private Sub btnClr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClr.Click
        Call clear()
    End Sub

    Private Sub SYNC()

        Dim table As New DataTable

        Try
            Dim q1 As String = "select flag from OnlineFlag where plantname='EMULSION' and pcode='" & cboPlantCode.Text & "'"
            Dim com1 As SqlCommand = New SqlCommand(q1, con3)
            con3.Open()
            Dim rd = com1.ExecuteReader
            If rd.Read Then
                If rd.GetValue(0) = "1" Then


                    Try
                        Dim q As String = "select L1barcode,srno,country,countryCode,mfgname,mfgloc,mfgcode,plantname,pcode,mcode,shift,brandname,brandID,productSize,psizeCode,sdcat,unnoclass,mfgDt,quarter,mfgTime,month,GenYear,L1Netwt,L1Netunit,noofL2,noofL3,mflag,checkflag from L1BarcodeGeneration where L1Barcode <> '-'"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        Dim sda As New SqlDataAdapter(com)
                        sda.Fill(table)
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try

                    'L1barcode insertion to central server'
                    Try
                        Dim q As String = "InsertL1Barcode"
                        Dim com As SqlCommand = New SqlCommand(q, con7)
                        com.CommandType = CommandType.StoredProcedure
                        com.Parameters.AddWithValue("@tblL1barcode", table)
                        con7.Open()
                        com.ExecuteNonQuery()
                        con7.Close()
                    Catch ex As Exception
                        MsgBox("Insert L1 into server" & ex.Message)
                        con7.Close()
                    End Try

                    'insert into backup table'

                    Try
                        Dim q As String = "insert into l1backup select * from L1BarcodeGeneration where L1Barcode <> '-'"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        com.ExecuteNonQuery()
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try

                    table.Reset()

                    Try
                        Dim q As String = "select * from L2BarcodeGeneration where L2Barcode <> '-'"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        Dim sda As New SqlDataAdapter(com)
                        sda.Fill(table)
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try

                    'l2barcode insertion to central server'

                    Try
                        Dim q As String = "InsertL2Barcode"
                        Dim com As SqlCommand = New SqlCommand(q, con7)
                        com.CommandType = CommandType.StoredProcedure
                        com.Parameters.AddWithValue("@tblL2barcode", table)
                        con7.Open()
                        com.ExecuteNonQuery()
                        con7.Close()
                    Catch ex As Exception
                        MsgBox("Insert L2 into server" & ex.Message)
                        con7.Close()
                    End Try

                    'insert into backup table local'

                    Try
                        Dim q As String = "insert into l2backup select * from L2BarcodeGeneration where L2Barcode <> '-'"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        com.ExecuteNonQuery()
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try

                    table.Reset()

                    Try
                        Dim q As String = "select L3barcode,srno,country,countryCode,mfgname,mfgloc,mfgcode,plantname,pcode,mcode,shift,brandname,brandID,productSize,psizeCode,sdcat,unnoclass,mfgDt,quarter,mfgTime,month,GenYear,L1barcode,L2barcode from L3BarcodeGeneration where L3Barcode <> '-'"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        Dim sda As New SqlDataAdapter(com)
                        sda.Fill(table)
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try

                    'l3barcode insertion to central server'

                    Try
                        Dim q As String = "InsertL3Barcode"
                        Dim com As SqlCommand = New SqlCommand(q, con7)
                        com.CommandType = CommandType.StoredProcedure
                        com.Parameters.AddWithValue("@tblL3barcode", table)
                        con7.Open()
                        com.ExecuteNonQuery()
                        con7.Close()
                    Catch ex As Exception
                        MsgBox("Insert L3 into server" & ex.Message)
                        con7.Close()
                    End Try

                    'insert into backup table local server'

                    Try
                        Dim q As String = "insert into l3backup select * from L3BarcodeGeneration where L3Barcode <> '-'"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        com.ExecuteNonQuery()
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try

                    table.Reset()

                    Try
                        Dim q As String = "select * from BarcodeData "
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        Dim sda As New SqlDataAdapter(com)
                        sda.Fill(table)
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try

                    'barcode data insertion to central server'

                    Try
                        Dim q As String = "InsertBarcodeData"
                        Dim com As SqlCommand = New SqlCommand(q, con7)
                        com.CommandType = CommandType.StoredProcedure
                        com.Parameters.AddWithValue("@tblbarcodedata", table)
                        con7.Open()
                        com.ExecuteNonQuery()
                        con7.Close()
                    Catch ex As Exception
                        MsgBox("Insert barcodedata into server" & ex.Message)
                        con7.Close()
                    End Try

                    'insert into backup table to local server'

                    Try
                        Dim q As String = "insert into barcodedatabackup select * from BarcodeData"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        com.ExecuteNonQuery()
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try

                    'delete from l3 barcodegeneration local server'
                    Try
                        Dim q As String = "delete from L3BarcodeGeneration"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        com.ExecuteNonQuery()
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try


                    'Delete from l1barcodegeration local server'

                    Try
                        Dim q As String = "delete from L1BarcodeGeneration"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        com.ExecuteNonQuery()
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try


                    'delete from l2 barcodegeneration local'
                    Try
                        Dim q As String = "delete from L2BarcodeGeneration"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        com.ExecuteNonQuery()
                        con5.Close()
                    Catch ex As Exception
                        con.Close()
                    End Try


                    'delete from barcodedata local server'
                    Try
                        Dim q As String = "delete from BarcodeData"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        com.ExecuteNonQuery()
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try

                    'Update flag in onlineflag set flag = 0 on local server'

                    Try
                        Dim q As String = "update onlineflag set flag='0',brandname='-',brandid='-',psizecode='-' where plantname='EMULSION' and pcode='" & cboPlantCode.Text & "'"
                        Dim com As SqlCommand = New SqlCommand(q, con5)
                        con5.Open()
                        com.ExecuteNonQuery()
                        con5.Close()
                    Catch ex As Exception
                        con5.Close()
                    End Try

                    Try
                        Dim q As String = "update LockL3 set flag='N' where plantname='EMULSION' and pcode='" & cboPlantCode.Text & "'"
                        Dim com As SqlCommand = New SqlCommand(q, con7)
                        con7.Open()
                        com.ExecuteNonQuery()
                        con7.Close()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        con7.Close()
                    End Try

                    MsgBox("SYNC Successfully Completed")

                ElseIf rd.GetValue(0) = "0" Then
                    MsgBox("Please Fetch The Details From The Server")
                End If


            End If
            con3.Close()
        Catch ex As Exception
            con3.Close()
        End Try

    End Sub


    Private Function downloadmsg(ByVal L3no As Object) As String
        Dim outStr As String = Nothing
        Dim statusString As String
        Dim str As String = Nothing
        Dim outStr12 As String = Nothing
        Dim incStr As String = Nothing
        Dim str1 As String
        Dim outByte As Byte() = Nothing
        Dim outByte12 As Byte() = Nothing
        Dim inByte As Byte() = New Byte(2048) {}
        Dim sstr As String() = Nothing
        Dim endnumber As String = "999999999999999"
        Dim startnum As String
        startnum = L3no.ToString.Substring(8, 15)
        Dim currentnum As String
        currentnum = L3no.ToString.Substring(8, 15)
        Dim mfg As String
        mfg = L3no.ToString.Substring(0, 8)


        ''Barcode 18 X 18 Linx Printer'

        'outStr = Convert.ToChar(27) & Convert.ToChar(2) _
        '    & Convert.ToChar(25) & Convert.ToChar(1) & Convert.ToChar(26) & Convert.ToChar(3) & Convert.ToChar(157) & Convert.ToChar(1) & Convert.ToChar(6) _
        '    & Convert.ToChar(5) & Convert.ToChar(0) & Convert.ToChar(120) & Convert.ToChar(1) _
        '    & "SLURRY" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & "21 STD LIN" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(4) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(8) & Convert.ToChar(88) & Convert.ToChar(0) & Convert.ToChar(164) _
        '     & Convert.ToChar(0) & Convert.ToChar(12) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) & Convert.ToChar(17) & Convert.ToChar(0) _
        '    & "12 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(0) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(8) _
        ' & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(87) & Convert.ToChar(0) & Convert.ToChar(12) & Convert.ToChar(0) _
        ' & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& "12 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& mfg & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(93) & Convert.ToChar(1) & Convert.ToChar(20) & Convert.ToChar(0) _
        '& Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(3) _
        '& "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(73) & Convert.ToChar(78) & Convert.ToChar(0) & Convert.ToChar(110) _
        '& Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(4) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
        '& Convert.ToChar(17) & Convert.ToChar(2) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(8) & Convert.ToChar(1) _
        '& Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(6) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(67) & Convert.ToChar(68) & Convert.ToChar(114) & Convert.ToChar(111) _
        '& Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(7) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
        '& Convert.ToChar(17) & Convert.ToChar(5) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(8240) & Convert.ToChar(1) _
        '& Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(9) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(67) & Convert.ToChar(68) & Convert.ToChar(114) & Convert.ToChar(111) _
        '& Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(10) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
        '& Convert.ToChar(0) & Convert.ToChar(8) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(50) & Convert.ToChar(1) _
        '& Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(12) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(67) & Convert.ToChar(68) & Convert.ToChar(114) & Convert.ToChar(111) _
        '& Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(13) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
        '& Convert.ToChar(0) & Convert.ToChar(11) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        '& Convert.ToChar(27) & Convert.ToChar(3)

        'outStr = Convert.ToChar(27) & Convert.ToChar(2) _
        '    & Convert.ToChar(25) & Convert.ToChar(1) & Convert.ToChar(68) & Convert.ToChar(3) & Convert.ToChar(162) & Convert.ToChar(1) & Convert.ToChar(6) _
        '    & Convert.ToChar(4) & Convert.ToChar(0) & Convert.ToChar(188) & Convert.ToChar(1) _
        '    & "SLURRY" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & "21 STD LIN" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(4) & Convert.ToChar(42) & Convert.ToChar(0) & Convert.ToChar(8) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(10) _
        '    & Convert.ToChar(0) & Convert.ToChar(12) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(1) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & "12 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & txtnoofL3perL1.Text & Convert.ToChar(0) & "1" & Convert.ToChar(0) & "1" & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(0) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(8) _
        '    & Convert.ToChar(19) & Convert.ToChar(0) & Convert.ToChar(87) & Convert.ToChar(0) & Convert.ToChar(12) & Convert.ToChar(0) _
        '    & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & "12 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & mfg & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(4) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(8) & Convert.ToChar(107) & Convert.ToChar(0) & Convert.ToChar(164) & Convert.ToChar(0) _
        '    & Convert.ToChar(12) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & "12 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(31) & Convert.ToChar(1) _
        '    & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(4) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(85) & Convert.ToChar(110) & Convert.ToChar(107) & Convert.ToChar(110) _
        '& Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(5) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
        '    & Convert.ToChar(0) & Convert.ToChar(3) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(68) & Convert.ToChar(1) _
        '    & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(7) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) _
        '& Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(8) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
        '    & Convert.ToChar(0) & Convert.ToChar(6) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(105) & Convert.ToChar(1) _
        '    & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(10) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(82) & Convert.ToChar(83) & Convert.ToChar(0) & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(11) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
        '    & Convert.ToChar(0) & Convert.ToChar(9) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & "Ž" & Convert.ToChar(1) _
        '    & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(13) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) _
        '& Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(14) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        '& Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
        '    & Convert.ToChar(0) & Convert.ToChar(12) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        '    & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        '& Convert.ToChar(27) & Convert.ToChar(3)
        If txtnoofL3perL1.Text.Length = 1 Then

            '1 18x18 datamatrix script

            outStr = Convert.ToChar(27) & Convert.ToChar(2) _
            & Convert.ToChar(25) & Convert.ToChar(1) & Convert.ToChar(68) & Convert.ToChar(3) & Convert.ToChar(168) & Convert.ToChar(1) & Convert.ToChar(10) _
            & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(188) & Convert.ToChar(1) _
            & "SLURRY" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & "18 STD LIN" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(4) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(2) & Convert.ToChar(116) & Convert.ToChar(0) & Convert.ToChar(178) & Convert.ToChar(0) _
            & Convert.ToChar(16) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) & Convert.ToChar(0) & Convert.ToChar(0) _
            & "16 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(0) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(2) _
            & Convert.ToChar(20) & Convert.ToChar(0) & Convert.ToChar(94) & Convert.ToChar(0) & Convert.ToChar(16) & Convert.ToChar(0) _
            & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & "16 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & mfg & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(4) & Convert.ToChar(42) & Convert.ToChar(0) & Convert.ToChar(2) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(10) _
            & Convert.ToChar(0) & Convert.ToChar(16) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(1) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) _
            & "16 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & txtnoofL3perL1.Text & Convert.ToChar(0) & "1" & Convert.ToChar(0) & "1" & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & "–" & Convert.ToChar(1) _
            & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(4) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(49) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(5) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
            & Convert.ToChar(0) & Convert.ToChar(3) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(117) & Convert.ToChar(1) _
            & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(7) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) _
        & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(8) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
            & Convert.ToChar(0) & Convert.ToChar(6) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(86) & Convert.ToChar(1) _
            & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(10) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(87) & Convert.ToChar(105) & Convert.ToChar(100) & Convert.ToChar(116) _
        & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(11) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
            & Convert.ToChar(0) & Convert.ToChar(9) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(55) & Convert.ToChar(1) _
            & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(13) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) _
        & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(14) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
            & Convert.ToChar(0) & Convert.ToChar(12) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        & Convert.ToChar(27) & Convert.ToChar(3)

        ElseIf txtnoofL3perL1.Text.Length = 2 Then

            '01 18x18 datamatrix script

            outStr = Convert.ToChar(27) & Convert.ToChar(2) _
                & Convert.ToChar(25) & Convert.ToChar(1) & Convert.ToChar(71) & Convert.ToChar(3) & Convert.ToChar(186) & Convert.ToChar(1) & Convert.ToChar(10) _
                & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(188) & Convert.ToChar(1) _
                & "SLURRY" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & "18 STD LIN" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(4) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(2) & "…" & Convert.ToChar(0) & Convert.ToChar(178) & Convert.ToChar(0) _
                & Convert.ToChar(10) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) & Convert.ToChar(0) & Convert.ToChar(0) _
                & "16 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(0) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(2) _
                & Convert.ToChar(37) & Convert.ToChar(0) & Convert.ToChar(94) & Convert.ToChar(0) & Convert.ToChar(16) & Convert.ToChar(0) _
                & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & "16 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & mfg & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(4) & Convert.ToChar(45) & Convert.ToChar(0) & Convert.ToChar(2) & Convert.ToChar(2) & Convert.ToChar(0) & Convert.ToChar(22) _
                & Convert.ToChar(0) & Convert.ToChar(16) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(2) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) _
                & "16 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & txtnoofL3perL1.Text & Convert.ToChar(0) & "01" & Convert.ToChar(0) & "01" & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(168) & Convert.ToChar(1) _
                & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(4) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(48) & Convert.ToChar(57) & Convert.ToChar(0) & Convert.ToChar(2) _
            & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(5) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
                & Convert.ToChar(0) & Convert.ToChar(3) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & "‰" & Convert.ToChar(1) _
                & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(7) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) _
            & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(8) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
                & Convert.ToChar(0) & Convert.ToChar(6) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(107) & Convert.ToChar(1) _
                & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(10) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(87) & Convert.ToChar(105) & Convert.ToChar(100) & Convert.ToChar(116) _
            & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(11) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
                & Convert.ToChar(0) & Convert.ToChar(9) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(77) & Convert.ToChar(1) _
                & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(13) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) _
            & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(14) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
                & Convert.ToChar(0) & Convert.ToChar(12) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
            & Convert.ToChar(27) & Convert.ToChar(3)

        ElseIf txtnoofL3perL1.Text.Length = 3 Then

            '001 18x18 datamatrix script

            outStr = Convert.ToChar(27) & Convert.ToChar(2) _
                & Convert.ToChar(25) & Convert.ToChar(1) & Convert.ToChar(74) & Convert.ToChar(3) & Convert.ToChar(186) & Convert.ToChar(1) & Convert.ToChar(10) _
                & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(188) & Convert.ToChar(1) _
                & "SLURRY" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & "18 STD LIN" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(4) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(2) & "Œ" & Convert.ToChar(0) & Convert.ToChar(178) & Convert.ToChar(0) _
                & Convert.ToChar(10) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) & Convert.ToChar(0) & Convert.ToChar(0) _
                & "16 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(0) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(2) _
                & Convert.ToChar(44) & Convert.ToChar(0) & Convert.ToChar(94) & Convert.ToChar(0) & Convert.ToChar(16) & Convert.ToChar(0) _
                & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & "16 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & mfg & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(4) & Convert.ToChar(48) & Convert.ToChar(0) & Convert.ToChar(2) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(22) _
                & Convert.ToChar(0) & Convert.ToChar(16) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(3) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) _
                & "16 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & txtnoofL3perL1.Text & Convert.ToChar(0) & "001" & Convert.ToChar(0) & "001" & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(168) & Convert.ToChar(1) _
                & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(4) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(57) & Convert.ToChar(57) & Convert.ToChar(57) & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(5) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
                & Convert.ToChar(0) & Convert.ToChar(3) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & "‰" & Convert.ToChar(1) _
                & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(7) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) _
            & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(8) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
                & Convert.ToChar(0) & Convert.ToChar(6) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(107) & Convert.ToChar(1) _
                & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(10) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(87) & Convert.ToChar(105) & Convert.ToChar(100) & Convert.ToChar(116) _
            & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(11) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
                & Convert.ToChar(0) & Convert.ToChar(9) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(70) & Convert.ToChar(32) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(77) & Convert.ToChar(1) _
                & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(18) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(13) & "Data Matrix" & Convert.ToChar(0) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) & Convert.ToChar(48) _
            & Convert.ToChar(28) & Convert.ToChar(192) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(14) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & mfg & Convert.ToChar(0) _
            & Convert.ToChar(28) & Convert.ToChar(196) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) _
                & Convert.ToChar(0) & Convert.ToChar(12) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
            & Convert.ToChar(27) & Convert.ToChar(3)

        End If



        outByte = Encoding.Default.GetBytes(outStr) 'downoad msg into printer
        incStr = BitConverter.ToString(outByte)
        Dim i As Int32 = 0
        i = irSocket.Send(outByte)
        Dim s = BitConverter.ToString(outByte)

        Try
            irSocket.Receive(inByte, inByte.Length, 0)
            incStr = BitConverter.ToString(inByte)
            'incStr = incStr.Replace("-", "")
            'incStr = Encoding.Default.GetString(inByte)
            str1 = "number of bytes receive: " & incStr
        Catch ex As Exception
            MessageBox.Show(ex.Message + vbLf + ex.Message)
        End Try
        statusString = incStr
        statusString = statusString.Substring(9, 2)
        If Convert.ToInt32(statusString) = 54 Then
            'if message existed then delete message'
            Call Deletemsgcmd()

            'download message to the printer'
            Call downloadmsg(L3no)

        End If

        'load print msg
        outStr12 = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(30) & "SLURRY" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
             & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
             & Convert.ToChar(0) & Convert.ToChar(27) & Convert.ToChar(3)

        outByte12 = Encoding.Default.GetBytes(outStr12)
        irSocket.Send(outByte12)
        Try
            irSocket.Receive(inByte, inByte.Length, 0)
            incStr = Encoding.ASCII.GetString(inByte)
            str1 = "number of bytes receive: " & incStr
        Catch ex As Exception
            MessageBox.Show(ex.Message + vbLf + ex.Message)
        End Try

        'If MsgBox("Are you Sure? Do you want to start L3 barcodes printing", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then
        '    Call Printcmd()
        'End If

        Return Nothing
    End Function

    'start print msg function
    Private Sub Printcmd()
        Dim outStr As String = Nothing
        Dim incStr As String = Nothing
        Dim outByte As Byte() = Nothing
        Dim inByte As Byte() = New Byte(2048) {}

        outStr = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(17) & Convert.ToChar(27) & Convert.ToChar(3)
        outByte = Encoding.Default.GetBytes(outStr)
        irSocket.Send(outByte)
        irSocket.Receive(inByte, inByte.Length, 0)
    End Sub

    'stop print function
    Private Sub stopPrintcmd()
        Dim outStr As String = Nothing
        Dim incStr As String = Nothing
        Dim outByte As Byte() = Nothing
        Dim inByte As Byte() = New Byte(2048) {}

        outStr = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(18) & Convert.ToChar(27) & Convert.ToChar(3)
        outByte = Encoding.Default.GetBytes(outStr)
        irSocket.Send(outByte)
        irSocket.Receive(inByte, inByte.Length, 0)
    End Sub

    'start jet function
    Private Sub startJetcmd()
        Dim outStr As String = Nothing
        Dim incStr As String = Nothing
        Dim outByte As Byte() = Nothing
        Dim inByte As Byte() = New Byte(2048) {}

        outStr = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(15) & Convert.ToChar(27) & Convert.ToChar(3)
        outByte = Encoding.Default.GetBytes(outStr)
        irSocket.Send(outByte)
        irSocket.Receive(inByte, inByte.Length, 0)
    End Sub


    Private Sub Deletemsgcmd()
        Dim outStr As String = Nothing
        Dim incStr As String = Nothing
        Dim outByte As Byte() = Nothing
        Dim inByte As Byte() = New Byte(2048) {}

        'Delete Message command function
        outStr = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(27) & Convert.ToChar(27) & Convert.ToChar(1) & "SLURRY" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(27) & Convert.ToChar(3)
        outByte = Encoding.Default.GetBytes(outStr)
        irSocket.Send(outByte)
        irSocket.Receive(inByte, inByte.Length, 0)
    End Sub

    Private Function GetPState(ByVal L3 As String)

Position1:
        Dim statusString As String
        Dim str As String = Nothing
        ' Dim statusStringf As String
        Dim outStr As String = Nothing
        Dim incStr As String = Nothing
        Dim str1 As String
        Dim outByte As Byte() = Nothing
        Dim inByte As Byte() = New Byte(2048) {}
        Dim sendString As String
        Dim sstr As String() = Nothing

        'outStr = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(26) & Convert.ToChar(0) & Convert.ToChar(27) & Convert.ToChar(3) 'upload msg
        'outStr = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(16) & Convert.ToChar(27) & Convert.ToChar(3) jet stop



        outStr = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(20) & Convert.ToChar(27) & Convert.ToChar(3) 'printer status
        Dim i As Int32 = 0
        outByte = Encoding.Default.GetBytes(outStr)
        Dim s As String = BitConverter.ToString(outByte)
        i = irSocket.Send(outByte)
        If i <> 0 Then
            sendString = outStr.ToString
            str1 = "number of bytes sent: " & i.ToString()
        End If

        Try
            irSocket.Receive(inByte, inByte.Length, 0)
            incStr = BitConverter.ToString(inByte)
            'incStr = incStr.Replace("-", "")
            'incStr = Encoding.Default.GetString(inByte)
            str1 = "number of bytes receive: " & incStr
        Catch ex As Exception
            GoTo Position1
            'MessageBox.Show(ex.Message + vbLf + ex.Message)
        End Try
        statusString = incStr
        statusString = statusString.Substring(15, 5)
        sstr = statusString.Split("-")

        'GetStateNGPCL = CLng(statusString)
        If Convert.ToInt32(sstr(0)) = 0 And Convert.ToInt32(sstr(1)) = 2 Then

            'MsgBox("Starting Printer")
            'download msg in printer'
            Call downloadmsg(L3)

        ElseIf Convert.ToInt32(sstr(0)) = 3 And Convert.ToInt32(sstr(1)) = 2 Then

            'jet start
            Call startJetcmd()
            'Call GetPState(L3)
            GoTo Position1

        ElseIf Convert.ToInt32(sstr(0)) = 1 And Convert.ToInt32(sstr(1)) = 2 Then

            'Call GetPState(L3)
            GoTo Position1

        ElseIf Convert.ToInt32(sstr(0)) = 0 And Convert.ToInt32(sstr(1)) = 4 Then

            Call stopPrintcmd()
            'Call GetPState(L3)
            GoTo Position1

        End If
        Return Nothing
    End Function

    Private Sub CommsTest(ByVal L3 As String)
        Try
            irSocket = New Socket(Sockets.AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
            irSocket.Connect(ipEnd)

            If irSocket.Connected = True Then
                'SendNGPCLCommands(getport)
                MsgBox("Printer Successfully Connected")
                GetPState(L3)
                'Call downloadmsg(L3)
            Else
                'MsgBox("printer not connected")
                'GetPState(L3)
                'Exit Sub
            End If

            irSocket.Close()

        Catch ex As Exception
            MsgBox("Printer Is Not Connected")
            'Timer1.Enabled = False
            Exit Sub

        End Try
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Call SYNC()
    End Sub

    Private Sub frmSlurryOnlinePrinting_FormClosing(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosingEventArgs) Handles MyBase.FormClosing
        'Try
        '    'Stop Printing'

        '    irSocket = New Socket(Sockets.AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
        '    irSocket.Connect(ipEnd)
        '    If irSocket.Connected = True Then
        '        Call stopPrintcmd()
        '    End If
        '    irSocket.Close()
        'Catch ex As Exception
        '    MsgBox("Printer Is Not connected !!", MsgBoxStyle.Exclamation)
        'End Try
    End Sub

    Private Sub txtL3BarcodeSlurry_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtL3BarcodeSlurry.TextChanged
        If txtL3BarcodeSlurry.Text <> "" Then
            If txtL3BarcodeSlurry.Text.Length = 23 Then
                txtL3BarcodeSlurry.Text = txtL3BarcodeSlurry.Text.ToUpper.Trim
                L3BARCODE1 = txtL3BarcodeSlurry.Text
            ElseIf txtL3BarcodeSlurry.Text.ToUpper.Trim.Contains("EXIT") Then
                txtL3BarcodeSlurry.Text = txtL3BarcodeSlurry.Text.ToUpper.Trim
                L3BARCODE1 = txtL3BarcodeSlurry.Text
            End If
        End If
    End Sub

    Private Sub Timer2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer2.Tick
        If Not BackgroundWorker1.IsBusy Then
            BackgroundWorker1.RunWorkerAsync()
        End If
    End Sub

    Private Sub txtL3BarcodeSlurry_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtL3BarcodeSlurry.Click
        osk = Process.Start("C:\Windows\System32\osk.exe")
    End Sub

    Private Sub cboPlantCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantCode.SelectedIndexChanged

        Call fill_MFGPlant_Machine_Code()

    End Sub

    Dim L3count As Integer

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork

        Dim l1netwt, l1netunit, noofl2 As String


        Try
            Dim q As String = "select l1netwt,unit,noofl2,noofl3perl1 from productmaster where bid='" & txtBrandID.Text & "' and psizecode='" & txtSizeCode.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con6)
            con6.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                l1netwt = rd.GetValue(0)
                l1netunit = rd.GetValue(1)
                noofl2 = rd.GetValue(2)
                L3count = rd.GetValue(3)
            End If
            con6.Close()
        Catch ex As Exception
            con6.Close()
            MsgBox(ex.Message)
        End Try

        Dim num As Integer
        Dim mainflag As Integer = 0

        If L3count <> 0 Then
            Try
                Dim q As String = "select count(*) from (select top " & L3count & " * from L3BarcodeGeneration where mapflag='0') s"
                Dim com As SqlCommand = New SqlCommand(q, con5)
                con5.Open()
                Dim rd As SqlDataReader = com.ExecuteReader
                If rd.Read Then
                    num = rd.GetValue(0)
                    If num = L3count Then
                        mainflag = 1
                    End If
                End If
                con5.Close()
            Catch ex As Exception
                con5.Close()
                MsgBox(ex.Message)
            End Try
        End If

        If mainflag = 1 Then

            Dim table As New DataTable

            Try
                Dim q As String = "select top " & L3count & " * from L3BarcodeGeneration where mapflag='0' ORDER BY L3BARCODE "
                Dim com As SqlCommand = New SqlCommand(q, con5)
                con5.Open()
                Dim sda As New SqlDataAdapter(com)
                sda.Fill(table)
                con5.Close()
            Catch ex As Exception
                con5.Close()
                MsgBox(ex.Message)
            End Try

            Try
                Dim q As String = "select psizecode,class,division,L1netwt,noofL2,noofL3perL2,noofL3perL1,sdcat,unnoclass,unit from ProductMaster where bid='" & table.Rows.Item(0).Item(12) & "' and psizecode='" & table.Rows.Item(0).Item(14) & "'and ptypecode='" & table.Rows.Item(0).Item(8) & "'"
                Dim com As SqlCommand = New SqlCommand(q, con5)
                con5.Open()
                Dim rd As SqlDataReader = com.ExecuteReader()
                If rd.Read Then
                    prodclass = rd.GetValue(1)
                    proddiv = rd.GetValue(2)
                End If
                con5.Close()
            Catch ex As Exception
                con5.Close()
                MsgBox(ex.Message)
            End Try

            'data preparing   & table.Select("mfgcode")(0) & mfgdate & table.Select("shift") & table.Select("brandid") & table.Select("psizecode") & table.Select("pcode")

            dtpmfgDt = Date.Now.Date
            Dim currentDate As DateTime
            currentDate = DateTime.ParseExact(dtpmfgDt, "dd/MM/yyyy", Nothing)
            mydt = Format(currentDate, "dd/MM/yyyy")

            Dim Quarter As String = get_Quarter()
            Dim mfgTime As String = Date.Now.TimeOfDay.ToString.Substring(0, 8)
            Dim Month As String = dtpmfgDt.Substring(3, 2)
            Dim yyyy As String = dtpmfgDt.Substring(6, 4)
            Dim mfgdate As String = dtpmfgDt.Substring(0, 2) & dtpmfgDt.Substring(3, 2) & dtpmfgDt.Substring(8, 2)

            'country code ,mfgcode,mfgdate,shift,brandid,psizecode,plantcode
            L1BARCODE = table.Rows.Item(0).Item(3) & table.Rows.Item(0).Item(6) & mfgdate & table.Rows.Item(0).Item(10) & table.Rows.Item(0).Item(12) & table.Rows.Item(0).Item(14) & table.Rows.Item(0).Item(8)

            'gen L1 sr. no.
            Dim BoxNo As String = gen_L1_Serial_No(table.Rows.Item(0).Item(12), table.Rows.Item(0).Item(11), table.Rows.Item(0).Item(13), table.Rows.Item(0).Item(14))
            L1BARCODE = L1BARCODE & BoxNo


            'L2barcodes countrycode, plantname , plantcode,machinecode

            L2BARCODE = table.Rows.Item(0).Item(3) & table.Rows.Item(0).Item(6) & table.Rows.Item(0).Item(8) & table.Rows.Item(0).Item(9)
            'gen L2 sr. no.
            Dim SECNPACK_NO As String = gen_L2_Serial_No(table.Rows.Item(0).Item(7), table.Rows.Item(0).Item(8), table.Rows.Item(0).Item(9))

            If Convert.ToInt64(SECNPACK_NO) = 999999999999 Then
                MsgBox("L2 Barcode sr. no. reached to max limit", MsgBoxStyle.Exclamation)
                con.Close()
                Exit Sub
            End If

            L2BARCODE = L2BARCODE & SECNPACK_NO


            'insert into L1barcode

            Try
                Dim q As String = "insert into L1BarcodeGeneration values('" & L1BARCODE & "'," & BoxNo & ",'" & table.Rows.Item(0).Item(2) & "','" & table.Rows.Item(0).Item(3) & "','" & table.Rows.Item(0).Item(4) & "','" & table.Rows.Item(0).Item(5) & "','" & table.Rows.Item(0).Item(6) & "','" & table.Rows.Item(0).Item(7) & "','" & table.Rows.Item(0).Item(8) & "','" & table.Rows.Item(0).Item(9) & "','" & table.Rows.Item(0).Item(10) & "','" & table.Rows.Item(0).Item(11) & "','" & table.Rows.Item(0).Item(12) & "','" & table.Rows.Item(0).Item(13) & "','" & table.Rows.Item(0).Item(14) & "','" & table.Rows.Item(0).Item(15) & "','" & table.Rows.Item(0).Item(16) & "','" & dtpmfgDt & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & l1netwt & "','" & l1netunit & "'," & noofl2 & "," & L3count & ",'0','1','N')"
                Dim com As SqlCommand = New SqlCommand(q, con5)
                con5.Open()
                com.ExecuteNonQuery()
                con5.Close()
            Catch ex As Exception
                con5.Close()
                MsgBox(ex)
                Exit Sub
            End Try

            ''insert into l2barcode genration

            Try
                Dim q As String = "insert into L2BarcodeGeneration values('" & L2BARCODE & "'," & SECNPACK_NO & ",'" & table.Rows.Item(0).Item(2) & "','" & table.Rows.Item(0).Item(3) & "','" & table.Rows.Item(0).Item(4) & "','" & table.Rows.Item(0).Item(5) & "','" & table.Rows.Item(0).Item(6) & "','" & table.Rows.Item(0).Item(7) & "','" & table.Rows.Item(0).Item(8) & "','" & table.Rows.Item(0).Item(9) & "','" & table.Rows.Item(0).Item(10) & "','" & table.Rows.Item(0).Item(11) & "','" & table.Rows.Item(0).Item(12) & "','" & table.Rows.Item(0).Item(13) & "','" & table.Rows.Item(0).Item(14) & "','" & table.Rows.Item(0).Item(15) & "','" & table.Rows.Item(0).Item(16) & "','" & dtpmfgDt & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','" & L1BARCODE & "')"
                Dim com As SqlCommand = New SqlCommand(q, con5)
                con5.Open()
                com.ExecuteNonQuery()
                con5.Close()
            Catch ex As Exception
                con5.Close()
                MsgBox(ex)
                Exit Sub
            End Try


            For i As Integer = 0 To table.Rows.Count - 1

                'insert into barcodedata'
                Try
                    Dim q As String = "insert into BarcodeData values('" & L1BARCODE & "','" & L2BARCODE & "','" & table.Rows.Item(i).Item(0) & "','" & table.Rows.Item(i).Item(11) & "','" & table.Rows.Item(i).Item(12) & "','" & table.Rows.Item(i).Item(7) & "','" & table.Rows.Item(i).Item(8) & "','" & table.Rows.Item(i).Item(13) & "','" & table.Rows.Item(i).Item(14) & "','" & dtpmfgDt & "','" & mfgTime & "','" & table.Rows.Item(i).Item(10) & "','" & Quarter & "','" & Month & "','" & yyyy & "','0','0')"
                    Dim com3 As SqlCommand = New SqlCommand(q, con5)
                    con5.Open()
                    com3.ExecuteNonQuery()
                    con5.Close()
                Catch ex As Exception
                    con5.Close()
                    MsgBox(ex.ToString)
                    Exit Sub
                End Try

                'update L3 barcodegeneration'

                Try
                    Dim q As String = "update L3barcodeGeneration set L1barcode='" & L1BARCODE & "',L2Barcode='" & L2BARCODE & "',mapflag='1' where L3Barcode='" & table.Rows.Item(i).Item(0) & "' "
                    Dim com3 As SqlCommand = New SqlCommand(q, con5)
                    con5.Open()
                    com3.ExecuteNonQuery()
                    con5.Close()
                Catch ex As Exception
                    con5.Close()
                    MsgBox(ex.ToString)
                    Exit Sub
                End Try

            Next

            'Print L1barcode'
            Call BarcodePrintScript(L1BARCODE, table.Rows.Item(0).Item(4), table.Rows.Item(0).Item(11), table.Rows.Item(0).Item(13), table.Rows.Item(0).Item(14), dtpmfgDt, BoxNo, L3count, l1netwt, l1netunit, table.Rows.Item(0).Item(6), table.Rows.Item(0).Item(8), prodclass, proddiv, table.Rows.Item(0).Item(15), table.Rows.Item(0).Item(16), table.Rows.Item(0).Item(3), mfgdate, table.Rows.Item(0).Item(12), table.Rows.Item(0).Item(10))
            Threading.Thread.Sleep(1000)

        End If

        If BackgroundWorker1.CancellationPending Then
            e.Cancel = True
            'Label7.Text = 0
            Return
        End If

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As System.Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted

        If e.Cancelled Then
            MsgBox("Operation completed")
        ElseIf e.Error IsNot Nothing Then
            MsgBox(e.Error.Message)
        Else

        End If

    End Sub


    Public Function gen_L1_Serial_No(ByVal brandid As String, ByVal brandname As String, ByVal prodsize As String, ByVal psizecode As String)
        Dim con4 As SqlConnection = New SqlConnection(conStr)
        Dim L1Sno As String = ""
        Dim Quarter As String = get_Quarter()
        Dim Sno As Integer = 0
        Dim yyyy As String = mydt.Substring(6, 4)
        Try
            Dim q As String = "select ISNULL(max(srno),0) from L1BarcodeGeneration where mfgdt='" & mydt & "' and brandID='" & brandid & "' and brandname='" & brandname & "' and productSize='" & prodsize & "' and psizecode='" & psizecode & "'"
            Dim com As SqlCommand = New SqlCommand(q, con4)
            con4.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                Sno = rd.GetValue(0)
                Sno += 1
            End If
            con4.Close()
        Catch ex As Exception
            Sno = 0
            con4.Close()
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

    Public Function gen_L2_Serial_No(ByVal plantname As String, ByVal plantcode As String, ByVal machinecode As String)
        Dim L2Sno As String = ""
        Dim Sno As Long = 0
        Try
            Dim q As String = "select isnull(max(srno)+1,1) from L2BarcodeGeneration where plantname='" & plantname & "' and pcode='" & plantcode & "' and mcode='" & machinecode & "'"
            Dim com As SqlCommand = New SqlCommand(q, con5)
            con5.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                Sno = rd.GetValue(0)
            End If
            con5.Close()
        Catch ex As Exception
            Sno = 0
            con5.Close()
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

    Private Sub Timer3_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer3.Tick

        Dim ts As TimeSpan = TargetDT.Subtract(DateTime.Now)
        If ts.TotalMilliseconds > 0 Then
            'Label1.Text = ts.ToString("mm\:ss")
        Else
            'Label1.Text = "00:00"
            Timer3.Stop()
            flag = False
            'MessageBox.Show("Done")
        End If
    End Sub


    Public Function checkifproduction() As Integer
        Dim count As Integer = 0
        Try
            Dim q As String = "select count(*) from onlineflag where pcode='M1' and flag='1'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            If rd.Read Then
                count = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        Return count
    End Function

End Class


