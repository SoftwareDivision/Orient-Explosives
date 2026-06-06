Imports System.Data
Imports Npgsql
Imports System.IO
Imports System.Configuration
Imports System.Drawing.Printing
Imports System.Runtime.InteropServices
Imports System.IO.Ports
Imports System.Net.Sockets
Imports System.Net
Imports System.Text
Imports System.Data.SqlClient


Public Class frmDFOnline
    Dim app As New AppSettingsReader()
    Dim irSocket As Socket
    Dim streamToPrint As StreamReader
    Dim getipadd As String = app.GetValue("GetIpAddress", GetType(String))
    Dim getport As Object = app.GetValue("GetPort", GetType(Object))
    Dim pgserver As String = app.GetValue("con", GetType(String))
    Dim printerName As String = app.GetValue("L2L3_PrinterName", GetType(String))
    Dim ScriptSEL As String = app.GetValue("L1Printer", GetType(String))
    Dim DfMachine As String = app.GetValue("DfMachine", GetType(String))



    Dim conserver As SqlConnection = New SqlConnection(pgserver)

    Dim con As String = app.GetValue("con", GetType(String))
    Dim Dflocal As SqlConnection = New SqlConnection(con)

    Dim L2L3_printerName As String = app.GetValue("L2L3_PrinterName", GetType(String))


    Dim decValue As Integer = 0
    Dim L3printfile, L3filetoberead As String
    Dim l3barcodelist As New ArrayList
    Dim ip As System.Net.IPAddress = System.Net.IPAddress.Parse(getipadd)
    Dim iPortNo As Integer = 29043
    Dim ipEnd As New IPEndPoint(ip, iPortNo)
    Public Delegate Sub GUIDelegate(ByVal paramString As String)
    Dim osk As Process

    Dim L2qty As List(Of String) = New List(Of String)()
    Dim txtnoofstk, dtpmfgDt, country, countrycode, mfgname, mfglocation, mfgcode, plantname, shift, plantcode, machinecode As String
    Dim brandname, brandsizecode As String
    Dim L1 As Integer = 0
    Dim L3 As Integer = 0

    Dim L31stNo As String
    Dim L32ndNO As String


    Private Sub frmDFOnline_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_Country()
        Call fill_MFGname()
        Call fill_MFGLPlantName()
        Call clear()
        Try
            If My.Computer.Network.Ping(getipadd) Then
                Dim prnpath As String = Application.StartupPath & "\check (1).png"
                PicturePrinter.Image = New Bitmap(prnpath)
                Labelprinter.Text = "Printer Connected"
                GroupBox2.BackColor = Color.Lime
                btnPrint.Enabled = True
            Else
                Dim prnpath As String = Application.StartupPath & "\cross.png"
                PicturePrinter.Image = New Bitmap(prnpath)
                Labelprinter.Text = "Printer Not Connected"
                GroupBox2.BackColor = Color.Red
                btnPrint.Enabled = False
            End If
        Catch ex As Exception
            Dim prnpath As String = Application.StartupPath & "\cross.png"
            PicturePrinter.Image = New Bitmap(prnpath)
            Labelprinter.Text = "Printer Not Connected"
            GroupBox2.BackColor = Color.Red
            btnPrint.Enabled = False
        End Try

    End Sub

    Public Sub fill_Country()
        Try
            Dim q As String = "select distinct cname from CountryMaster"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            conserver.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                country = rd.GetValue(0)
            End While
            conserver.Close()
        Catch ex As Exception
            conserver.Close()
        End Try

        'select county code'
        Call fill_Country_Code()

    End Sub

    Public Sub fill_Country_Code()
        Try
            Dim q As String = "select distinct code from CountryMaster where cname='" & country.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            conserver.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                countrycode = rd.GetValue(0)
            End If
            conserver.Close()
        Catch ex As Exception
            conserver.Close()
        End Try
    End Sub

    Public Sub fill_MFGname()
        Try
            Dim q As String = "select distinct mfgname from MFGMaster"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            conserver.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                mfgname = rd.GetValue(0)
            End While
            conserver.Close()
        Catch ex As Exception
            conserver.Close()
        End Try

        'select mfg location'
        Call fill_MFGLocation()

    End Sub

    Public Sub fill_MFGLocation()
        Try
            Dim q As String = "select distinct mfgloc from MFGLocationMaster where mfgname='" & mfgname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            conserver.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                mfglocation = rd.GetValue(0)
            End While
            conserver.Close()
        Catch ex As Exception
            conserver.Close()
        End Try

        'select mfg code'
        Call fill_MFGLocation_Code()

    End Sub

    Public Sub fill_MFGLocation_Code()
        Try
            Dim q As String = "select distinct maincode from MFGLocationMaster where mfgloc='" & mfglocation.ToUpper.Trim & "' and mfgname='" & mfgname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            conserver.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                mfgcode = rd.GetValue(0)
            End If
            conserver.Close()
        Catch ex As Exception
            conserver.Close()
        End Try
    End Sub

    Public Sub fill_MFGLPlantName()
        Try
            Dim q As String = "select distinct pname from PlantMaster where pname='DETONATING FUSE'"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            conserver.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                plantname = rd.GetValue(0)
            End While
            conserver.Close()
        Catch ex As Exception
            conserver.Close()
        End Try

        'select mfgplant code'
        Call fill_MFGPlantCode()

    End Sub

    Public Sub fill_MFGPlantCode()
        Try
            Dim q As String = "select distinct pcode from PlantMaster where pname='" & plantname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            conserver.Open()
            cboPlantCode.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboPlantCode.Items.Add(rd.GetValue(0))
            End While
            conserver.Close()
        Catch ex As Exception
            conserver.Close()
        End Try

        'select machine code'
        'Call fill_MFGPlant_Machine_Code()

    End Sub

    Public Sub fill_MFGPlant_Machine_Code()
        If DfMachine.ToString = "DF1" Then
            Try
                Dim q As String = "select distinct mcode from MachineCodeMaster where pcode='" & cboPlantCode.Text.ToUpper.Trim & "' and pname='" & plantname.ToUpper.Trim & "' and mcode='X'"
                Dim com As SqlCommand = New SqlCommand(q, conserver)
                conserver.Open()
                cboMachineCode.Items.Clear()
                Dim rd As SqlDataReader = com.ExecuteReader
                While rd.Read
                    cboMachineCode.Items.Add(rd.GetValue(0))
                End While
                conserver.Close()
            Catch ex As Exception
                conserver.Close()
            End Try
        ElseIf DfMachine.ToString = "DF2" Then
            Try
                Dim q As String = "select distinct mcode from MachineCodeMaster where pcode='" & cboPlantCode.Text.ToUpper.Trim & "' and pname='" & plantname.ToUpper.Trim & "' and mcode='B'"
                Dim com As SqlCommand = New SqlCommand(q, conserver)
                conserver.Open()
                cboMachineCode.Items.Clear()
                Dim rd As SqlDataReader = com.ExecuteReader
                While rd.Read
                    cboMachineCode.Items.Add(rd.GetValue(0))
                End While
                conserver.Close()
            Catch ex As Exception
                conserver.Close()
            End Try
        End If


        'fetch Shift'
        Call fill_Shift()

        'fetch brandname'
        Call fill_BrandName()

    End Sub

    Public Sub fill_Shift()
        Try
            Dim SH As String = ""
            Dim q As String = "select shift from ShiftManagement WHERE pname='" & plantname & "' and pcode='" & cboPlantCode.Text & "' and activeF='1'"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            conserver.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                SH = rd.GetValue(0).ToString.Trim
            End If
            conserver.Close()

            Dim FA, TA, FB, TB, FC, TC As String

            Try
                Dim qf As String = "select fromT,toT from ShiftMaster where shift='A'"
                Dim c = New SqlCommand(qf, conserver)
                conserver.Open()
                Dim rc = c.ExecuteReader
                If rc.Read Then
                    FA = rc.GetValue(0)
                    TA = rc.GetValue(1)
                End If
                conserver.Close()
            Catch ex As Exception
                conserver.Close()
            End Try

            Try
                Dim qf As String = "select fromT,toT from ShiftMaster where shift='B'"
                Dim c = New SqlCommand(qf, conserver)
                conserver.Open()
                Dim rc = c.ExecuteReader
                If rc.Read Then
                    FB = rc.GetValue(0)
                    TB = rc.GetValue(1)
                End If
                conserver.Close()
            Catch ex As Exception
                conserver.Close()
            End Try

            Try
                Dim qf As String = "select fromT,toT from ShiftMaster where shift='C'"
                Dim c = New SqlCommand(qf, conserver)
                conserver.Open()
                Dim rc = c.ExecuteReader
                If rc.Read Then
                    FC = rc.GetValue(0)
                    TC = rc.GetValue(1)
                End If
                conserver.Close()
            Catch ex As Exception
                conserver.Close()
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
                shift = cboShift.Text
            End If
        Catch ex As Exception
            conserver.Close()
        End Try

        'MsgBox(shift)
    End Sub

    Public Sub fill_BrandName()
        Try
            Dim q As String = "select distinct bname from ProductMaster where ptypecode='" & cboPlantCode.Text.ToUpper & "' and ptype='" & plantname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            cboBrandName.Items.Clear()
            cboBrandName.Text = ""
            txtBrandID.Text = ""
            conserver.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboBrandName.Items.Add(rd.GetValue(0))
            End While
            conserver.Close()
        Catch ex As Exception
            conserver.Close()
        End Try
    End Sub

    Public Sub fill_BrandID()
        Try
            Dim q As String = "select bid from BrandMaster where bname='" & cboBrandName.Text.ToUpper.Trim & "' and pcode='" & cboPlantCode.Text.ToUpper.Trim & "' and pname='" & plantname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            conserver.Open()
            Dim rd As SqlDataReader = com.ExecuteReader()
            If rd.Read Then
                txtBrandID.Text = rd.GetValue(0)
            End If
            conserver.Close()
        Catch ex As Exception
            conserver.Close()
        End Try
    End Sub

    Public Sub fill_ProductSize()
        Try
            Dim q As String = "select distinct psize from ProductMaster where bname='" & cboBrandName.Text.ToUpper.Trim & "' and ptypecode='" & cboPlantCode.Text.ToUpper.Trim & "' and ptype='" & plantname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            conserver.Open()
            cboProductSize.Text = ""
            txtSizeCode.Text = ""
            cboProductSize.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader()
            While rd.Read
                cboProductSize.Items.Add(rd.GetValue(0))
            End While
            conserver.Close()
        Catch ex As Exception
            conserver.Close()
        End Try
    End Sub

    Public Sub fill_ProductDetails()
        Try
            Dim q As String = "select psizecode,class,division,L1netwt,noofL2,noofL3perL2,noofL3perL1,sdcat,unnoclass,unit from ProductMaster where psize='" & cboProductSize.Text.ToUpper.Trim & "' and bname='" & cboBrandName.Text.ToUpper.Trim & "' and ptypecode='" & cboPlantCode.Text.ToUpper.Trim & "' and ptype='" & plantname.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, conserver)
            conserver.Open()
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
            conserver.Close()
        Catch ex As Exception
            conserver.Close()
        End Try
    End Sub

    Public L1BARCODE As String = ""
    Public L3BARCODE As String = ""
    Public L2BARCODE As String = ""
    Public L3BARCODE1 As String = ""
    Dim mydt As String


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
            Dim q As String = "select case when max(srno) is null then 1 else max(srno)+1 end from L3BarcodeGeneration where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "' and mcode='" & cboMachineCode.Text.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, Dflocal)
            Dflocal.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                Sno = rd.GetValue(0)
            End If
            Dflocal.Close()
        Catch ex As Exception
            ' Sno = 0
            conserver.Close()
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

        L3BARCODE = countrycode & mfgcode & cboPlantCode.Text & cboMachineCode.Text.ToUpper & PRIM_NO
        txtl3barcode.Text = L3BARCODE
        Return PRIM_NO

    End Function

    Private Sub L2BarcodePrint(ByVal L2Barcode As String, ByVal bid As String, ByVal scode As String, ByVal bname As String, ByVal size As String, ByVal DOP As String, ByVal L1Box As String)
        Try

            L3printfile = Application.StartupPath & "\L2_100x25_var_script.prn"
            L3filetoberead = Application.StartupPath & "\L2_100x25_value_script.prn"

            If My.Computer.FileSystem.FileExists(L3filetoberead) = True Then
                My.Computer.FileSystem.CopyFile(L3printfile, L3filetoberead, True)
            End If

            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D001>", L2Barcode), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D002>", bid), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D003>", scode), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D004>", bname), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D005>", size), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D006>", DOP), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D007>", L1Box), False)

            Threading.Thread.Sleep(100)
            RawPrinterHelper.SendFileToPrinter(L2L3_printerName, L3filetoberead)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub BarcodePrintScript(ByVal L2Barcode As String, ByVal brand As String, ByVal brandID As String, ByVal psize As String, ByVal sizecode As String, ByVal clssdcat As String, ByVal mfgplantmac As String, ByVal unno As String)
        Try
            printFile = Application.StartupPath & "\KEG_L2_100x75_Var_Script.prn"
            fileToberead = Application.StartupPath & "\KEG_L2_100x75_Value_Script.prn"

            If My.Computer.FileSystem.FileExists(fileToberead) = True Then
                My.Computer.FileSystem.CopyFile(printFile, fileToberead, True)
            End If
            Dim L21STPART As String = L2Barcode.Substring(0, 8)
            Dim L22NDPART As String = L2Barcode.Substring(8, 12)

            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D001>", L2Barcode.Trim), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D002>", L21STPART), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D003>", L22NDPART), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D004>", brand), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D005>", brandID), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D006>", psize), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D007>", sizecode), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D008>", clssdcat), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D009>", mfgplantmac), False)
            My.Computer.FileSystem.WriteAllText(fileToberead, My.Computer.FileSystem.ReadAllText(fileToberead).Replace("<D010>", unno), False)
            RawPrinterHelper.SendFileToPrinter(printerName, fileToberead)
        Catch ex As Exception
        End Try
    End Sub


    Dim PrintFlag As Integer = 0
    Dim L3start As String = ""
    Dim L3Last As String = ""

    Private Sub btngenBarcode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btngenBarcode.Click

        If PrintFlag = 0 Then
            PrintFlag = 1
            If MsgBox("Are you Sure? Do you want to Start Printing!", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.No Then
                PrintFlag = 0
                Exit Sub
            Else

                If cboBrandName.Text <> "" And country <> "" And cboMachineCode.Text <> "" And mfglocation <> "" And mfgname <> "" And cboPlantCode.Text <> "" And plantname <> "" And cboProductSize.Text <> "" And cboShift.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And countrycode <> "" Then
                    If txtdiv.Text <> "" And txtsdcat.Text <> "" And txtunno.Text <> "" And txtL1netwt.Text <> "" And mfgcode <> "" And txtnoofL2.Text <> "" And txtnoofL3perL1.Text <> "" And txtnoofL3perL2.Text <> "" And txtSizeCode.Text <> "" Then
                        Try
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
                            'Generate L3barcode'

                            Dim str As String = gen_l3barcode()
                            Dim L3 As String = countrycode & mfgcode & cboPlantCode.Text & cboMachineCode.Text.ToUpper & str

                            'Connect printer'
                            Call CommsTest(L3)

                            Try
                                'Start Printing'
                                PrintFlag = 1
                                irSocket = New Socket(Sockets.AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp)
                                irSocket.Connect(ipEnd)
                                If irSocket.Connected = True Then
                                    Call Printcmd()
                                End If
                                If BackgroundWorker1.IsBusy = False Then
                                    BackgroundWorker1.WorkerSupportsCancellation = True
                                    BackgroundWorker1.RunWorkerAsync()
                                Else
                                    If BackgroundWorker1.CancellationPending = True Then
                                        BackgroundWorker1.CancelAsync()
                                    End If
                                End If
                                btngenBarcode.BackColor = Color.Red
                                btngenBarcode.Text = "Stop"
                            Catch ex As Exception
                                btngenBarcode.BackColor = Color.Green
                                btngenBarcode.Text = "Start"
                                PrintFlag = 0
                                MsgBox("Printer Is Not connected !!", MsgBoxStyle.Exclamation)
                            End Try
                        Catch ex As Exception
                            MsgBox(ex)
                            MsgBox("Printer Is Not connected !!", MsgBoxStyle.Exclamation)
                        End Try
                    Else
                        MsgBox("Please Select L1Barcode Details!", MsgBoxStyle.Information)
                    End If
                Else
                    MsgBox("Please Select L1Barcode Details!", MsgBoxStyle.Information)
                End If
            End If
        ElseIf PrintFlag = 1 Then
            PrintFlag = 0
            txtL3BarcodeSlurry.Text = "EXIT"
            Call DoGUIUpdate("0")
        End If
    End Sub


    Private Sub bntfetch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles bntfetch.Click


        If txtnoofstk <> "" And cboBrandName.Text <> "" And country <> "" And cboMachineCode.Text <> "" And mfglocation <> "" And mfgname <> "" And cboPlantCode.Text <> "" And plantname <> "" And cboProductSize.Text <> "" And shift <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And countrycode <> "" Then

            Try
                Dim q1 As String = "select Flag from onlineflag where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "'"
                Dim com1 As SqlCommand = New SqlCommand(q1, Dflocal)
                Dflocal.Open()
                Dim rd1 = com1.ExecuteReader
                If rd1.Read Then
                    If rd1.GetValue(0) = "0" Then
                        Dflocal.Close()
                        'fetching data from server to local database'
                        Dim Sno As Integer = 0
                        dtpmfgDt = Date.Now.Date
                        Dim currentDate As DateTime
                        currentDate = DateTime.ParseExact(dtpmfgDt, "dd/MM/yyyy", Nothing)
                        mydt = Format(currentDate, "dd/MM/yyyy")

                        ''L1 barcode Ftech'
                        'Dim L1Sno As String = ""
                        'Dim Quarter As String = get_Quarter()
                        'Dim Sno As Integer = 0
                        'Dim month As String = mydt.Substring(3, 2)
                        'Dim yyyy As String = mydt.Substring(6, 4)
                        'Try
                        '    Dim q As String = "select case when max(srno) is null then 1 else max(srno) end from L1BarcodeGeneration where GenYear='" & yyyy & "' and month='" & month & "' and brandID='" & txtBrandID.Text & "' and brandname='" & cboBrandName.Text.ToUpper.Trim & "' and productSize='" & cboProductSize.Text.Trim & "' and psizecode='" & txtSizeCode.Text.Trim & "'"
                        '    Dim com As SqlCommand = New SqlCommand(q, conserver)
                        '    conserver.Open()
                        '    Dim rd As SqlDataReader = com.ExecuteReader
                        '    If rd.Read Then
                        '        Sno = rd.GetValue(0)
                        '        Sno = Sno + 1
                        '    End If
                        '    conserver.Close()
                        'Catch ex As Exception
                        '    conserver.Close()
                        'End Try

                        ''insert into local server l1barcode'
                        'Try
                        '    Dim q2 As String = "insert into L1BarcodeGeneration values('-'," & Sno & ",'-','-','-','-','-','-','-','-','-','" & cboBrandName.Text.Trim & "','" & txtBrandID.Text.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.Trim & "','-','-','-','" & Quarter & "','-','-','" & yyyy & "'," & txtL1netwt.Text & ",'" & txtL1netunit.Text & "'," & txtnoofL2.Text & " ," & txtnoofL3perL1.Text & ",'-','-','N')"
                        '    Dim com2 As SqlCommand = New SqlCommand(q2, conserver)
                        '    conserver.Open()
                        '    com2.ExecuteNonQuery()
                        '    conserver.Close()
                        'Catch ex As Exception
                        '    Sno = 0
                        '    conserver.Close()
                        'End Try

                        'L3barcode fetch from central server'

                        'Dim L3Sno As String = ""
                        'Try
                        '    Dim q As String = "select case when max(srno) is null then 1 else max(srno) end from L3BarcodeGeneration where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "' and mcode='" & cboMachineCode.Text.Trim & "'"
                        '    Dim com As SqlCommand = New SqlCommand(q, conserver)
                        '    conserver.Open()
                        '    Dim rd = com.ExecuteReader
                        '    If rd.Read Then
                        '        Sno = rd.GetValue(0)
                        '    End If
                        '    conserver.Close()
                        'Catch ex As Exception
                        '    Sno = 0
                        '    conserver.Close()
                        'End Try

                        ''l3 barcode insert into local server'
                        'Try
                        '    Dim q As String = "insert into L3BarcodeGeneration values('-'," & Sno & ",'-','-','-','-','-','" & plantname.Trim & "','" & cboPlantCode.Text.Trim & "','" & cboMachineCode.Text.Trim & "','-','-','-','-','-','-','-','-','-','-','-','-','-','-','1')"
                        '    Dim com As SqlCommand = New SqlCommand(q, conserver)
                        '    conserver.Open()
                        '    com.ExecuteNonQuery()
                        '    conserver.Close()
                        'Catch ex As Exception
                        '    conserver.Close()
                        'End Try

                        ''L2 Barcode Fetching from server'
                        'Try
                        '    Dim q As String = "select case when max(srno) is null then 1 else max(srno) end from L2BarcodeGeneration where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "' and mcode='" & cboMachineCode.Text & "'"
                        '    Dim com As SqlCommand = New SqlCommand(q, conserver)
                        '    conserver.Open()
                        '    Dim rd = com.ExecuteReader
                        '    If rd.Read Then
                        '        Sno = rd.GetValue(0)
                        '    End If
                        '    conserver.Close()
                        'Catch ex As Exception
                        '    Sno = 0
                        '    conserver.Close()
                        'End Try

                        ''l2barcode insert into local server'
                        'Try
                        '    Dim q As String = "insert into L2BarcodeGeneration values('-'," & Sno & ",'-','-','-','-','-','" & plantname.Trim & "','" & cboPlantCode.Text.Trim & "','" & cboMachineCode.Text.Trim & "','-','-','-','-','-','-','-','-','-','-','-','-','-')"
                        '    Dim com As SqlCommand = New SqlCommand(q, conserver)
                        '    conserver.Open()
                        '    com.ExecuteNonQuery()
                        '    conserver.Close()
                        'Catch ex As Exception
                        '    conserver.Close()
                        'End Try

                        'update online flag on local server'

                        Try
                            Dim q As String = "update onlineflag set flag='1',brandname='" & cboBrandName.Text.Trim & "',brandid='" & txtBrandID.Text.Trim & "',psizecode='" & txtSizeCode.Text.Trim & "' where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "'"
                            Dim com As SqlCommand = New SqlCommand(q, Dflocal)
                            Dflocal.Open()
                            com.ExecuteNonQuery()
                            Dflocal.Close()
                        Catch ex As Exception
                            Dflocal.Close()
                        End Try


                        'MsgBox("Data Successfully Fetched !!")

                    ElseIf rd1.GetValue(0) = "1" Then
                        ' MsgBox("Details is Already Fetched please continue printing")
                    End If

                End If
                Dflocal.Close()
            Catch ex As Exception
                Dflocal.Close()
            End Try

        Else
            MsgBox("Please Select L1barcode The Details", MsgBoxStyle.Exclamation)
        End If

    End Sub

    Private Sub l2barcode_gen()
        L2BARCODE = countrycode & mfgcode & cboPlantCode.Text & cboMachineCode.Text.ToUpper
        'gen L2 sr. no.
        Dim SECNPACK_NO As String = gen_L2_Serial_No()

        If Convert.ToInt64(SECNPACK_NO) = 999999999999 Then
            MsgBox("L2 Barcode sr. no. reached to max limit", MsgBoxStyle.Exclamation)
            conserver.Close()
            Exit Sub
        End If

        L2BARCODE = L2BARCODE & SECNPACK_NO

    End Sub

    Public Function gen_L2_Serial_No()
        Dim L2Sno As String = ""
        Dim Sno As Long = 0
        Try
            Dim q As String = "select case when max(srno) is null then 1 else max(srno)+1 end from L2BarcodeGeneration where plantname='" & plantname.Trim & "' and pcode='" & cboPlantCode.Text.Trim & "' and mcode='" & cboMachineCode.Text.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, Dflocal)
            Dflocal.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                Sno = rd.GetValue(0)
            End If
            Dflocal.Close()
        Catch ex As Exception
            'Sno = 0
            Dflocal.Close()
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


            dtpmfgDt = Date.Now.Date
            Call fill_Shift()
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

            bntfetch_Click(sender, e)

            If cboBrandName.Text <> "" And country <> "" And cboMachineCode.Text <> "" And mfglocation <> "" And mfgname <> "" And cboPlantCode.Text <> "" And plantname <> "" And cboProductSize.Text <> "" And cboShift.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And countrycode <> "" Then
                If txtdiv.Text <> "" And txtsdcat.Text <> "" And txtunno.Text <> "" And txtL1netwt.Text <> "" And mfgcode <> "" And txtnoofL2.Text <> "" And txtnoofL3perL1.Text <> "" And txtnoofL3perL2.Text <> "" And txtSizeCode.Text <> "" Then
                    Dim mfgdate As String = mydt.Substring(0, 2) & mydt.Substring(3, 2) & mydt.Substring(8, 2)
                    'L1BARCODE = countrycode & mfgcode & mfgdate & cboShift.Text & txtBrandID.Text & txtSizeCode.Text & cboPlantCode.Text
                    'gen L1 sr. no.
                    'Dim BoxNo As String = gen_L1_Serial_No()
                    'L1BARCODE = L1BARCODE & BoxNo
                    'txtl1barcode.Text = L1BARCODE
                End If
            End If


            'Generate L3barcode'
            Dim str As String = gen_l3barcode()
            Dim L3 As String = countrycode & mfgcode & cboPlantCode.Text & cboMachineCode.Text.ToUpper & str


            'Connect printer'
            'Call CommsTest(L3)


            If txtl3barcode.Text.Length = 23 Then
                btngenBarcode.BackColor = Color.LightGreen
                btngenBarcode.Enabled = True
            End If
        Else
            MsgBox("Please Select L1barcode Details!", MsgBoxStyle.Information)
        End If
    End Sub

    Dim printFile As String = Application.StartupPath & "\KEL_PC42T_Var_Script.txt"
    Dim fileToberead As String = Application.StartupPath & "\KEL_PC42T_Value_Script.txt"
    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs)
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
        L3 = 0
        Label4.Visible = False
        L1count.Text = "0"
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
        btngenBarcode.Text = "Start"
        btngenBarcode.Enabled = False
        cboBrandName.Text = Nothing
        cboProductSize.Text = Nothing
    End Sub

    Private Sub btnClr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClr.Click
        Call clear()
    End Sub



    Private Function downloadmsg(ByVal L3no As Object) As String

        Dim outStr As String = Nothing
        Dim statusString As String
        Dim str As String = Nothing
        Dim outStr12 As String = Nothing
        Dim outstr13 As String = Nothing
        Dim incStr As String = Nothing
        Dim str1 As String
        Dim outByte As Byte() = Nothing
        Dim outByte12 As Byte() = Nothing
        Dim outByte13 As Byte() = Nothing
        Dim inByte As Byte() = New Byte(2048) {}
        Dim sstr As String() = Nothing
        Dim endnumber As String = "999999999999999"
        Dim startnum As String
        startnum = L3no.ToString.Substring(8, 15)
        Dim currentnum As String
        currentnum = L3no.ToString.Substring(8, 15)
        Dim mfg As String
        mfg = L3no.ToString.Substring(0, 8)


        outStr = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(25) & Convert.ToChar(1) & Convert.ToChar(216) & Convert.ToChar(0) & Convert.ToChar(249) & Convert.ToChar(0) & Convert.ToChar(5) _
            & Convert.ToChar(2) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & "DF1" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & "7 STD LIN" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(0) & Convert.ToChar(41) & Convert.ToChar(0) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(47) & Convert.ToChar(0) & Convert.ToChar(7) & Convert.ToChar(0) _
            & Convert.ToChar(1) & Convert.ToChar(8) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & "7 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & mfg & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(4) & Convert.ToChar(84) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(48) & Convert.ToChar(0) & Convert.ToChar(89) _
            & Convert.ToChar(0) & Convert.ToChar(7) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(15) & Convert.ToChar(255) & Convert.ToChar(17) & Convert.ToChar(0) _
            & "7 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(0) _
            & Convert.ToChar(0) & Convert.ToChar(0) & endnumber & Convert.ToChar(0) & startnum & Convert.ToChar(0) & currentnum & Convert.ToChar(0) _
        & Convert.ToChar(28) & Convert.ToChar(0) & Convert.ToChar(50) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(144) & Convert.ToChar(0) & Convert.ToChar(101) _
            & Convert.ToChar(0) & Convert.ToChar(7) & Convert.ToChar(0) & Convert.ToChar(1) & Convert.ToChar(17) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & "7 FH UNI" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
            & "ORIENT EXPLOSIVES" & Convert.ToChar(0) _
        & Convert.ToChar(27) & Convert.ToChar(3)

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
        outStr12 = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(30) & "DF1" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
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

        outstr13 = Convert.ToChar(27) & Convert.ToChar(2) & "Œ" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & "DF1" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
                & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(27) & Convert.ToChar(3)

        outByte13 = Encoding.Default.GetBytes(outstr13)
        irSocket.Send(outByte13)
        Dim s1 = BitConverter.ToString(outByte13)
        Try
            irSocket.Receive(inByte, inByte.Length, 0)
            incStr = Encoding.ASCII.GetString(inByte)
            str1 = "number of bytes receive: " & incStr

        Catch ex As Exception
            MessageBox.Show(ex.Message + vbLf + ex.Message)
        End Try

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
        outStr = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(27) & Convert.ToChar(27) & Convert.ToChar(1) & "DF1" & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) _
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
                'MsgBox("Printer Successfully Connected")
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
        ' Call SYNC()
    End Sub


    Private Sub txtL3BarcodeSlurry_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtL3BarcodeSlurry.TextChanged
        If txtL3BarcodeSlurry.Text <> "" Then
            lblL3count.Text = txtL3BarcodeSlurry.Text
        End If
    End Sub

    Dim count As Integer = 0


    Private Sub txtL3BarcodeSlurry_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtL3BarcodeSlurry.Click
        osk = Process.Start("C:\Windows\System32\osk.exe")
    End Sub

    Private Sub cboPlantCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantCode.SelectedIndexChanged
        Call fill_MFGPlant_Machine_Code()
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
        End If
    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs) Handles BackgroundWorker1.DoWork
Pos1:
        While PrintFlag = 1
            'read message count
            Dim outStr As String = Nothing
            Dim incStr As String = Nothing
            Dim Strdec As String = Nothing
            Dim Strhexa As String = Nothing
            Dim outByte As Byte() = Nothing
            Dim inByte As Byte() = New Byte(2048) {}

            'COUNT MESSAGE PRINT
            outStr = Convert.ToChar(27) & Convert.ToChar(2) & Convert.ToChar(141) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(0) & Convert.ToChar(27) & Convert.ToChar(3)

            outByte = Encoding.Default.GetBytes(outStr)
            incStr = BitConverter.ToString(outByte)
            irSocket.Send(outByte)
            Try
                irSocket.Receive(inByte, inByte.Length, 0)
                Strdec = Encoding.ASCII.GetString(inByte)
                Strhexa = BitConverter.ToString(inByte)
                Strhexa = Strhexa.Replace("-", "")
                Dim lstWriteBits As List(Of String) = New List(Of String)
                Dim st As String = Strhexa.Remove(Strhexa.IndexOf("1B03") + 0).Substring(Strhexa.IndexOf("8D") + 2)


                'For x = 0 To st.Length - 1 Step 2
                '    Dim k As String = st.Substring(x, 2)
                '    lstWriteBits.Add(k)
                'Next
                'Dim value As String
                'value = Nothing
                'For i = 0 To lstWriteBits.Count - 1

                '    value += lstWriteBits(i).ToString()
                'Next
                'value = value.Remove(value.IndexOf("1B03") + 0)
                'value = value.Substring(value.IndexOf("8D") + 2)
                If st.Length = 10 Then
                    st = st.Substring(2, 8)
                End If

                Dim lst As List(Of String) = New List(Of String)
                For x = 0 To st.Length - 1 Step 2
                    Dim k As String = st.Substring(x, 2)
                    lst.Add(k)
                Next
                Dim firstbyte As String
                Dim secondbyte As String
                Dim thirdbyte As String
                Dim lastbyte As String
                For i = 0 To lst.Count - 1
                    If (i = 3) Then
                        lastbyte = lst(i).ToString().ToUpper().Trim
                    ElseIf (i = 2) Then
                        thirdbyte = lst(i).ToString().ToUpper().Trim
                    ElseIf (i = 1) Then
                        secondbyte = lst(i).ToString().ToUpper().Trim
                    ElseIf (i = 0) Then
                        firstbyte = lst(i).ToString().ToUpper().Trim
                    End If
                Next

                Dim countl3 As String = lastbyte + thirdbyte + secondbyte + firstbyte

                Dim STR As String = countl3
                'convert into decimal
                decValue = CInt("&H" & STR)
            Catch ex As Exception
                MessageBox.Show(ex.Message + vbLf + ex.Message)
            End Try
            Call DoGUIUpdate(decValue.ToString)
            GoTo Pos1
        End While

        If BackgroundWorker1.CancellationPending Then
            e.Cancel = True
            Return
        End If

    End Sub

    Public Sub DoGUIUpdate(ByVal paramString As String)
        If InvokeRequired Then
            Dim delegateMethod As GUIDelegate = New GUIDelegate(AddressOf DoGUIUpdate)
            Invoke(delegateMethod, New Object() {paramString})
        Else
            If PrintFlag = 1 Then
                lblL3count.Text = paramString.ToString
                If Convert.ToInt64(paramString) = 1 Then


                ElseIf Convert.ToInt64(paramString) = Convert.ToInt64(txtnoofL3perL2.Text) Then
                    PrintFlag = 0
                    Call stopPrintcmd()
                    Call Deletemsgcmd()

                    Dim Quarter As String = get_Quarter()
                    Dim mfgTime As String = Date.Now.TimeOfDay.ToString.Substring(0, 8)
                    Dim Month As String = mydt.Substring(3, 2)
                    Dim yyyy As String = mydt.Substring(6, 4)
                    Dim mfgdate As String = mydt.Substring(0, 2) & mydt.Substring(3, 2) & mydt.Substring(8, 2)
                    Dim Str3 As String = ""

                    'GEN L2 SRNO.
                    Dim SECNPACK_NO As String = gen_L2_Serial_No()
                    L2BARCODE = countrycode & mfgcode & cboPlantCode.Text & cboMachineCode.Text.ToUpper

                    'SECNPACK_NO = Convert.ToDouble(SECNPACK_NO)
                    'If SECNPACK_NO.ToString.Length = 1 Then
                    '    SECNPACK_NO = "00000000000" & SECNPACK_NO
                    'ElseIf SECNPACK_NO.ToString.Length = 2 Then
                    '    SECNPACK_NO = "0000000000" & SECNPACK_NO
                    'ElseIf SECNPACK_NO.ToString.Length = 3 Then
                    '    SECNPACK_NO = "000000000" & SECNPACK_NO
                    'ElseIf SECNPACK_NO.ToString.Length = 4 Then
                    '    SECNPACK_NO = "00000000" & SECNPACK_NO
                    'ElseIf SECNPACK_NO.ToString.Length = 5 Then
                    '    SECNPACK_NO = "0000000" & SECNPACK_NO
                    'ElseIf SECNPACK_NO.ToString.Length = 6 Then
                    '    SECNPACK_NO = "000000" & SECNPACK_NO
                    'ElseIf SECNPACK_NO.ToString.Length = 7 Then
                    '    SECNPACK_NO = "00000" & SECNPACK_NO
                    'ElseIf SECNPACK_NO.ToString.Length = 8 Then
                    '    SECNPACK_NO = "0000" & SECNPACK_NO
                    'ElseIf SECNPACK_NO.ToString.Length = 9 Then
                    '    SECNPACK_NO = "000" & SECNPACK_NO
                    'ElseIf SECNPACK_NO.ToString.Length = 10 Then
                    '    SECNPACK_NO = "00" & SECNPACK_NO
                    'ElseIf SECNPACK_NO.ToString.Length = 11 Then
                    '    SECNPACK_NO = "0" & SECNPACK_NO
                    'ElseIf SECNPACK_NO.ToString.Length = 12 Then
                    '    SECNPACK_NO = SECNPACK_NO
                    'End If

                    L2BARCODE = L2BARCODE & SECNPACK_NO
                    Dim q2 As String = "insert into L2BarcodeGeneration values('" & L2BARCODE & "'," & SECNPACK_NO & ",'" & country.ToUpper.Trim & "','" & countrycode.ToUpper & "','" & mfgname.ToUpper.Trim & "','" & mfglocation.ToUpper.Trim & "','" & mfgcode.ToUpper.Trim & "','" & plantname.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & mydt & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','-')"
                    Dim com2 As SqlCommand = New SqlCommand(q2, Dflocal)
                    Dflocal.Open()
                    com2.ExecuteNonQuery()
                    Dflocal.Close()


                    'gen L3 sr. no.
                    Dim PRIM_NO As String = gen_L3_Serial_No()
                    L3BARCODE = countrycode & mfgcode & cboPlantCode.Text & cboMachineCode.Text.ToUpper
                    For k As Integer = 0 To 2

                        If k = 2 Then
                            PRIM_NO = Convert.ToDouble(PRIM_NO) + Convert.ToDouble(txtnoofL3perL2.Text) - 1
                            L3BARCODE = L3BARCODE.Substring(0, 8)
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
                        End If
                        If Convert.ToDouble(PRIM_NO) = 0 Then
                            MsgBox("Invalid L3 serial number!!", MsgBoxStyle.Exclamation)
                            Exit Sub
                        End If



                        L3BARCODE = L3BARCODE & PRIM_NO


                        Dim q3 As String = "insert into L3BarcodeGeneration values('" & L3BARCODE & "'," & PRIM_NO & ",'" & country.ToUpper.Trim & "','" & countrycode.ToUpper & "','" & mfgname.ToUpper.Trim & "','" & mfglocation.ToUpper.Trim & "','" & mfgcode.ToUpper.Trim & "','" & plantname.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboMachineCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & cboBrandName.Text.ToUpper.Trim & "','" & txtBrandID.Text.ToUpper.Trim & "','" & cboProductSize.Text.ToUpper.Trim & "','" & txtSizeCode.Text.ToUpper.Trim & "','" & txtsdcat.Text & "','" & txtunno.Text & "','" & mydt & "','" & Quarter & "','" & mfgTime & "','" & Month & "','" & yyyy & "','-','" & L2BARCODE & "')"
                        Dim com3 As SqlCommand = New SqlCommand(q3, Dflocal)
                        Dflocal.Open()
                        com3.ExecuteNonQuery()
                        Dflocal.Close()

                        q2 = "insert into BarcodeData values('-','" & L2BARCODE & "','" & L3BARCODE & "','" & cboBrandName.Text & "','" & txtBrandID.Text & "','" & plantname & "','" & cboPlantCode.Text & "','" & cboProductSize.Text & "','" & txtSizeCode.Text & "','" & mydt & "','" & mfgTime & "','" & cboShift.Text & "','" & Quarter & "','" & Month & "','" & yyyy & "','0','0')"
                        com2 = New SqlCommand(q2, Dflocal)
                        Dflocal.Open()
                        com2.ExecuteNonQuery()
                        Dflocal.Close()

                        k = k + 1

                    Next

                    Call L2BarcodePrint(L2BARCODE, txtBrandID.Text, txtSizeCode.Text, cboBrandName.Text, cboProductSize.Text, dtpmfgDt, "-")
                    'Call BarcodePrintScript(L2BARCODE, cboBrandName.Text.Trim, txtBrandID.Text.ToString.Trim, cboProductSize.Text.ToString.Trim, txtSizeCode.Text.Trim, txtclass.Text.Trim & "/" & txtdiv.Text.Trim & txtsdcat.Text.Trim, mfgcode & cboPlantCode.Text.Trim & cboMachineCode.Text.Trim, txtunno.Text.Trim)
                    L2qty.Add(L2BARCODE)
                    L1count.Text = L2qty.Count.ToString
                    btngenBarcode.Text = "Start"
                    L1count.Text = "0"
                    btngenBarcode.BackColor = Color.LightGreen
                    If irSocket.Connected = True Then
                        irSocket.Close()
                    End If
                    If BackgroundWorker1.CancellationPending = True Then
                        BackgroundWorker1.CancelAsync()
                    End If
                End If
            ElseIf PrintFlag = 0 Then
                If irSocket.Connected = True Then
                    irSocket.Close()
                End If
                If BackgroundWorker1.CancellationPending = True Then
                    BackgroundWorker1.CancelAsync()
                End If
                Call clear()
                'Call SYNC()
            End If

        End If

    End Sub

    Private Sub BackgroundWorker1_RunWorkerCompleted(ByVal sender As System.Object, ByVal e As System.ComponentModel.RunWorkerCompletedEventArgs) Handles BackgroundWorker1.RunWorkerCompleted
        If e.Cancelled Then
            If irSocket.Connected = True Then
                irSocket.Close()
            End If
        ElseIf e.Error IsNot Nothing Then
            ' MsgBox(e.Error.Message)
        Else

        End If
    End Sub

End Class


