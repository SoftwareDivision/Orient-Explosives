Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel

Public Class frmMachineCodeMaster
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select Top 10 * from MachineCodeMaster"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "MachineCodeMaster")
            dgvMachineCode.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_Srch_data()
        Try
            con.Open()
            Dim sql As String = "select Top 10 * from MachineCodeMaster where pname like '%" & txtsrch.Text.ToUpper & "%'"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "MaachineCodeMaster")
            dgvMachineCode.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub clear()
        txtid.Text = ""
        cboPlantCode.Text = ""
        cboMachineCode.Text = ""
        cboPlant.Text = ""
        cboPlant.Focus()
    End Sub

    Public Sub genID()
        Dim id As Integer = 0
        Try
            Dim q As String = "select max(id) from MachineCodeMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                id = rd.GetValue(0)
                id = id + 1
            End If
            con.Close()
        Catch ex As Exception
            id = 1
            con.Close()
        End Try
        txtid.Text = id.ToString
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

    Public Sub fill_PLANT()
        Try
            Dim q As String = "select distinct pname from PlantMaster"
            Dim com = New SqlCommand(q, con)
            con.Open()
            cboPlant.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboPlant.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_PLANT_Code()
        Try
            Dim q As String = "select distinct pcode from PlantMaster where pname='" & cboPlant.Text.ToUpper.Trim & "'"
            Dim com = New SqlCommand(q, con)
            con.Open()
            cboPlantCode.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboPlantCode.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub


    Private Sub btnadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnadd.Click
        Call genID()
        If txtid.Text <> "" And cboPlantCode.Text <> "" And cboMachineCode.Text <> "" And cboPlant.Text <> "" Then
            Try
                Dim qc As String = "select * from MachineCodeMaster where pname='" & cboPlant.Text.ToUpper.Trim & "' and pcode='" & cboPlantCode.Text.ToUpper.Trim & "' and mcode='" & cboMachineCode.Text.ToUpper.Trim & "'"
                Dim cc = New SqlCommand(qc, con)
                con.Open()
                Dim rc = cc.ExecuteReader
                If rc.Read Then
                    con.Close()
                    MsgBox("Entered Machine Code is already present in Master! for selected Plant name", MsgBoxStyle.Exclamation, "Duplicate Entry!")
                    Exit Sub
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
                Exit Sub
            End Try

            Try
                Dim q As String = "insert into MachineCodeMaster values(" & txtid.Text & ",'" & cboPlant.Text.ToUpper.Trim & "','" & cboPlantCode.Text.Trim.ToUpper & "','" & cboMachineCode.Text.ToUpper.Trim & "')"
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Added Successfully!", MsgBoxStyle.Information, "Master Data")
                Call load_data()
                Call clear()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub frmMachineCodeMaster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call load_data()
        Call fill_PLANT()
    End Sub

    Private Sub btnexcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnexcel.Click
        Try
            Dim xlApp As Excel.Application
            Dim xlWorkBook As Excel.Workbook
            Dim xlWorkSheet As Excel.Worksheet
            Dim misValue As Object = System.Reflection.Missing.Value


            xlApp = New Excel.ApplicationClass
            xlWorkBook = xlApp.Workbooks.Add(misValue)
            xlWorkSheet = xlWorkBook.Sheets("Sheet1")

            For i As Integer = 0 To dgvMachineCode.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvMachineCode.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvMachineCode.RowCount - 1
                For j As Integer = 0 To dgvMachineCode.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvMachineCode.Item(j, i).Value.ToString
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

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
    End Sub

    Private Sub cboPlant_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlant.SelectedIndexChanged
        If cboPlant.Text <> "" Then
            Call fill_PLANT_Code()
        End If
    End Sub

    Private Sub dgvMachineCode_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvMachineCode.CellClick
        Try
            Dim row As DataGridViewRow = dgvMachineCode.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cboPlant.Text = row.Cells(1).Value
            cboPlantCode.Text = row.Cells(2).Value
            cboMachineCode.Text = row.Cells(3).Value

            btnupdate.Enabled = True
            btndelete.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvMachineCode_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvMachineCode.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvMachineCode.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cboPlant.Text = row.Cells(1).Value
            cboPlantCode.Text = row.Cells(2).Value
            cboMachineCode.Text = row.Cells(3).Value

            btnupdate.Enabled = True
            btndelete.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub txtsrch_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtsrch.KeyPress
        If txtsrch.Text <> "" And Convert.ToInt32(e.KeyChar) = 13 Then
            Call load_Srch_data()
        Else
            Call load_data()
        End If
    End Sub

    Private Sub pbsrch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbsrch.Click
        If txtsrch.Text <> "" Then
            Call load_Srch_data()
        Else
            Call load_data()
        End If
    End Sub

    Private Sub btnupdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupdate.Click
        If txtid.Text <> "" And cboPlantCode.Text <> "" And cboMachineCode.Text <> "" And cboPlant.Text <> "" Then
            Try
                Dim q As String = "update MachineCodeMaster set pname='" & cboPlant.Text.ToUpper.Trim & "',pcode='" & cboPlantCode.Text.ToUpper.Trim & "',mcode='" & cboMachineCode.Text.ToUpper.Trim & "' where id=" & txtid.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Updated Successfully!", MsgBoxStyle.Information, "Master Data")
                Call load_data()

                btnupdate.Enabled = False
                btndelete.Enabled = False
                Call clear()

            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        If txtid.Text <> "" And cboPlantCode.Text <> "" And cboMachineCode.Text <> "" And cboPlant.Text <> "" Then
            Try
                Dim q As String = "delete from MachineCodeMaster where id=" & txtid.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Deleted Successfully!", MsgBoxStyle.Information, "Master Data")
                Call load_data()

                btnupdate.Enabled = False
                btndelete.Enabled = False
                Call clear()

            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnaddMFGplant_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddMFGplant.Click
        frmPlantMaster.ShowDialog()
        cboPlant.Items.Clear()
        Call fill_PLANT()
        cboPlantCode.Text = ""
    End Sub
End Class