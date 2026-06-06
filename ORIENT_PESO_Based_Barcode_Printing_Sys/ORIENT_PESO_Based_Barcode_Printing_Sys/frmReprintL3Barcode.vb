Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Public Class frmReprintL3Barcode
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim L2L3_printerName As String = app.GetValue("L2L3_PrinterName", GetType(String))
    Dim L3printfile, L3filetoberead As String

    Private Sub L3BarcodePrint(ByVal L3 As String, ByVal brandid As String, ByVal scode As String, ByVal brand As String, ByVal psize As String, ByVal mfgdt As String, ByVal L1BOX As String)
        Try
            L3printfile = Application.StartupPath & "\L3_100x25_var_script.prn"
            L3filetoberead = Application.StartupPath & "\L3_100x25_value_script.prn"

            If My.Computer.FileSystem.FileExists(L3filetoberead) = True Then
                My.Computer.FileSystem.CopyFile(L3printfile, L3filetoberead, True)
            End If

            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D001>", L3), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D002>", brandid), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D003>", scode), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D004>", brand), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D005>", psize), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D006>", mfgdt), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D007>", L1BOX), False)
            Threading.Thread.Sleep(1000)
            RawPrinterHelper.SendFileToPrinter(L2L3_printerName, L3filetoberead)
        Catch ex As Exception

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

    Private Sub frmReprintL3Barcode_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        fill_MFGLPlantName()
    End Sub

    Private Sub cboPlantName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantName.SelectedIndexChanged
        fill_MFGPlantCode()
    End Sub

    Private Sub cboPlantCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantCode.SelectedIndexChanged
        fill_MFGPlant_Machine_Code()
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

    Public Sub load_data()
        Dim ds As New DataSet

        Try
            con.Open()
            'Dim sql As String = "select L1,L31,L31srno,L3200srno from L1L2L3_Map where ((L31srno<=" & txtfromL3.Text & " and L3200srno>=" & txttoL3.Text & ")) and pcode='" & cboPlantCode.Text & "'"
            Dim sql As String = "select L1Barcode,L2Barcode,L3Barcode from L3BarcodeGeneration where pcode='" & cboPlantCode.Text.Trim & "' and srno between " & txtfromL3.Text.Trim & " and " & txttoL3.Text.Trim
            Dim adp As New SqlDataAdapter(sql, con)

            adp.Fill(ds, "L3BarcodeGeneration")
            dgvReprintData.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        If ds.Tables(0).Rows.Count = 0 Then
            Try
                con.Open()
                'Dim sql As String = "select L1,L31,L31srno,L3200srno from L1L2L3_Map where ((L31srno<=" & txtfromL3.Text & " and L3200srno>=" & txttoL3.Text & ")) and pcode='" & cboPlantCode.Text & "'"
                Dim sql As String = "select L1Barcode,L2Barcode,L3Barcode from L3BarcodeGenerationfinal where pcode='" & cboPlantCode.Text.Trim & "' and srno between " & txtfromL3.Text.Trim & " and " & txttoL3.Text.Trim
                Dim adp As New SqlDataAdapter(sql, con)

                adp.Fill(ds, "L3BarcodeGeneration")
                dgvReprintData.DataSource = ds.Tables(0)
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try
        End If


    End Sub

    Private Sub btnFetchData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFetchData.Click
        load_data()
    End Sub

    Public Function getBrandname(ByVal bid As String) As String
        Dim brandname As String = ""
        Try
            Dim q = "select distinct bname from ProductMaster where bid='" & bid & "'"
            Dim cmd = New SqlCommand(q, con)
            con.Open()
            Dim rm = cmd.ExecuteReader
            If rm.Read Then
                brandname = rm.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        Return brandname
    End Function

    Public Function getSize(ByVal scode As String) As String
        Dim size As String = ""
        Try
            Dim q = "select distinct psize from ProductMaster where psizecode='" & scode & "'"
            Dim cmd = New SqlCommand(q, con)
            con.Open()
            Dim rm = cmd.ExecuteReader
            If rm.Read Then
                size = rm.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        Return size
    End Function

    Public Function getBrand(ByVal bid As String) As String
        Dim bname As String = ""
        Try
            Dim q = "select bname from BrandMaster where bid='" & bid & "'"
            Dim cmd = New SqlCommand(q, con)
            con.Open()
            Dim rd = cmd.ExecuteReader
            If rd.Read Then
                bname = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
        Return bname
    End Function

    Private Sub L3BarcodePrint_DF(ByVal fromL3 As String, ByVal toL3 As String, ByVal totL3perL2 As String, ByVal bname As String)
        Try
            L3printfile = Application.StartupPath & "\DFL3_100x25_var_script.prn"
            L3filetoberead = Application.StartupPath & "\DFL3_100x25_value_script.prn"

            If My.Computer.FileSystem.FileExists(L3filetoberead) = True Then
                My.Computer.FileSystem.CopyFile(L3printfile, L3filetoberead, True)
            End If

            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D001>", fromL3.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D002>", toL3.Trim), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D003>", totL3perL2), False)
            My.Computer.FileSystem.WriteAllText(L3filetoberead, My.Computer.FileSystem.ReadAllText(L3filetoberead).Replace("<D004>", bname.Trim), False)
            Threading.Thread.Sleep(1000)
            RawPrinterHelper.SendFileToPrinter(L2L3_printerName, L3filetoberead)
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnreprint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnreprint.Click
        If dgvReprintData.RowCount > 0 Then
            For i As Integer = 0 To dgvReprintData.RowCount - 1
                'L1Barcode,L2Barcode,L3Barcode
                If cboPlantName.Text.Trim.Contains("DETONATING FUSE") Then
                Else
                    'SLURRY+CB+PETN+EMULSION
                    'print L3
                    Dim L1BARCODE As String = dgvReprintData.Item(0, i).Value
                    Dim L1BOX As String = L1BARCODE.Substring(21).Trim
                    Dim DOP As String = L1BARCODE.Substring(5, 6).Trim
                    Dim BRANDID As String = L1BARCODE.Substring(12, 4).Trim
                    Dim scode As String = L1BARCODE.Substring(16, 3).Trim
                    Dim bname As String = getBrandname(BRANDID)
                    Dim size As String = getSize(scode)

                    Dim L3BARCODE = dgvReprintData.Item(2, i).Value.ToString
                    L3BarcodePrint(L3BARCODE, BRANDID, scode, bname, size, DOP, L1BOX)

                End If
            Next
        End If
    End Sub
End Class