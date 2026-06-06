Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration

Public Class frmReprintL2barcode
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim printerName As String = app.GetValue("printerName", GetType(String))
    Dim ScriptSEL As String = app.GetValue("L1Printer", GetType(String))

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

    Private Sub rbtnbarcode_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtnbarcode.CheckedChanged
        If rbtnbarcode.Checked = True Then
            txtBarCode.Enabled = True
            txtBarCode.Text = ""
            cboPlantCode.Enabled = False
            cboPlantCode.Text = ""
            cboPlantName.Text = ""
            cbomcode.Enabled = False
            cbomcode.Text = ""
            cboPlantName.Enabled = False
            txtfromSrno.Enabled = False
            txtToSrno.Enabled = False
            txtfromSrno.Text = ""
            txtToSrno.Text = ""
        End If
    End Sub

    Private Sub rbtnsrno_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles rbtnsrno.CheckedChanged
        If rbtnsrno.Checked = True Then
            txtBarCode.Enabled = False
            txtBarCode.Text = ""
            cboPlantCode.Enabled = True
            cboPlantCode.Text = ""
            cbomcode.Enabled = True
            cbomcode.Text = ""
            cboPlantName.Text = ""
            cboPlantName.Enabled = True
            txtfromSrno.Enabled = True
            txtToSrno.Enabled = True
            txtfromSrno.Text = ""
            txtToSrno.Text = ""
        End If
    End Sub

    Private Sub btnFetchData_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnFetchData.Click
        Call load_data()
    End Sub

    Private Sub btnreset_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnreset.Click
        Call clear()
        Call load_data()
    End Sub

    Public Sub clear()
        txtBarCode.Enabled = True
        txtBarCode.Text = ""
        cboPlantCode.Enabled = False
        cboPlantCode.Text = ""
        cboPlantName.Text = ""
        cboPlantName.Enabled = False
        txtfromSrno.Enabled = False
        txtToSrno.Enabled = False
        txtfromSrno.Text = ""
        txtToSrno.Text = ""
        rbtnbarcode.Checked = True
    End Sub

    Dim ReprintDT As String
    Public Sub load_data()
        ReprintDT = Format(dtpReprintDt.Value, "dd/MM/yyyy")
        Try
            con.Open()
            Dim sql As String = ""
            If rbtnbarcode.Checked = True Then
                sql = "select distinct L2barcode,L1barcode,brandname,brandID,productSize,psizeCode from L2BarcodeGeneration where L2barcode='" & txtBarCode.Text & "'"
            ElseIf rbtnsrno.Checked = True Then
                sql = "select distinct L2barcode,L1barcode,brandname,brandID,productSize,psizeCode from L2BarcodeGeneration where pcode='" & cboPlantCode.Text & "' and mcode='" & cbomcode.Text & "' and srno between " & txtfromSrno.Text & " and " & txtToSrno.Text
            End If
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "L2BarcodeGeneration")
            dgvReprintData.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub btnClr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClr.Click
        Call clear()
    End Sub

    Private Sub frmReprintL2barcode_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_MFGLPlantName()
    End Sub

    Private Sub cboPlantName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantName.SelectedIndexChanged
        Call fill_MFGPlantCode()
    End Sub

    Dim L3printfile, L3filetoberead As String
    Dim L2L3_printerName As String = app.GetValue("L2L3_PrinterName", GetType(String))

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

    Private Sub btnRePrint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnRePrint.Click
        If rbtnbarcode.Checked = True Then
            If txtBarCode.Text <> "" And dgvReprintData.RowCount > 0 Then
                For i As Integer = 0 To dgvReprintData.RowCount - 1
                    If dgvReprintData.Item(0, i).Value = True Then
                        Try
                            'L2barcode,L1barcode,brandname,brandID,productSize,psizeCode
                            L2BarcodePrint(dgvReprintData.Item(1, i).Value.ToString, dgvReprintData(4, i).Value.ToString.Trim, dgvReprintData.Item(6, i).Value.ToString.Trim, dgvReprintData.Item(3, i).Value.ToString.Trim, dgvReprintData.Item(5, i).Value.ToString.Trim, dgvReprintData.Item(2, i).Value.ToString.Trim.Substring(5, 6), dgvReprintData.Item(2, i).Value.ToString.Trim.Substring(21))
                        Catch ex As Exception
                            con.Close()
                        End Try
                    End If
                Next
                MsgBox("Reprint Done!", MsgBoxStyle.Information)
                Call clear()
                Call load_data()
            End If
        ElseIf rbtnsrno.Checked = True Then
            If cboPlantCode.Text <> "" And txtfromSrno.Text <> "" And txtToSrno.Text <> "" Then
                Try
                    Dim rflag As Integer = 0
                    If Convert.ToInt32(txtfromSrno.Text) <= Convert.ToInt32(txtToSrno.Text) And dgvReprintData.RowCount > 0 Then
                        For i As Integer = 0 To dgvReprintData.RowCount - 1
                            If dgvReprintData.Item(0, i).Value = True Then
                                Try
                                    L2BarcodePrint(dgvReprintData.Item(1, i).Value.ToString, dgvReprintData(4, i).Value.ToString.Trim, dgvReprintData.Item(6, i).Value.ToString.Trim, dgvReprintData.Item(3, i).Value.ToString.Trim, dgvReprintData.Item(5, i).Value.ToString.Trim, dgvReprintData.Item(2, i).Value.ToString.Trim.Substring(5, 6), dgvReprintData.Item(2, i).Value.ToString.Trim.Substring(21))
                                    rflag = 1
                                Catch ex As Exception
                                    con.Close()
                                End Try
                            End If
                        Next
                        If rflag = 1 Then
                            MsgBox("Reprint Done!", MsgBoxStyle.Information)
                            Call clear()
                            Call load_data()
                        End If
                    Else
                        MsgBox("Range not matched! :: From~To Srno.", MsgBoxStyle.Exclamation)
                        Exit Sub
                    End If
                Catch ex As Exception

                End Try
            Else
                MsgBox("Enter data properly for selection!", MsgBoxStyle.Exclamation)
                Exit Sub
            End If
        End If
    End Sub

    Private Sub txtBarCode_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBarCode.KeyPress
        If Convert.ToInt32(e.KeyChar) = 13 And txtBarCode.Text <> "" Then
            Call load_data()
        End If
    End Sub

    Public Sub fill_MFGPlant_Machine_Code()
        Try
            Dim q As String = "select distinct mcode from MachineCodeMaster where pcode='" & cboPlantCode.Text.ToUpper.Trim & "' and pname='" & cboPlantName.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cbomcode.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cbomcode.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub cboPlantCode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantCode.SelectedIndexChanged
        fill_MFGPlant_Machine_Code()
    End Sub
End Class