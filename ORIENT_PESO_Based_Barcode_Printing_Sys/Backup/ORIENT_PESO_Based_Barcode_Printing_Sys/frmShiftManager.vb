Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel

Public Class frmShiftManager
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select * from ShiftManagement"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "ShiftManagement")
            dgvShiftManage.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_Srch_data()
        Try
            con.Open()
            Dim sql As String = "select * from ShiftManagement where pname+pcode like '%" & txtsrch.Text.ToUpper & "%'"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "ShiftManagement")
            dgvShiftManage.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub clear()
        txtid.Text = ""
        cboPlantCode.Text = ""
        cboPlantName.Text = ""
        cboShift.Text = ""
        chkAct.Checked = False
        cboPlantName.Focus()
    End Sub

    Public Sub genID()
        Dim id As Integer = 0
        Try
            Dim q As String = "select max(id) from ShiftManagement"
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

    Private Sub frmShiftManager_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_MFGLPlantName()
        Call load_data()
        Call clear()
    End Sub

    Private Sub cboPlantName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPlantName.SelectedIndexChanged
        If cboPlantName.Text <> "" Then
            Call fill_MFGPlantCode()
        End If
    End Sub

    Private Sub btnadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnadd.Click
        Call genID()

        If txtid.Text <> "" And cboPlantCode.Text <> "" And cboPlantName.Text <> "" And cboShift.Text <> "" Then
            Try
                Dim qcheck As String = "select * from ShiftManagement where pname='" & cboPlantName.Text.ToUpper.Trim & "' and pcode='" & cboPlantCode.Text.ToUpper & "' and shift='" & cboShift.Text.ToUpper & "' and activeF='1'"
                Dim cm As SqlCommand = New SqlCommand(qcheck, con)
                con.Open()
                Dim rd = cm.ExecuteReader
                If rd.HasRows Then
                    MsgBox("Shift Activation data already entered for Selected Plant or Plant Code!", MsgBoxStyle.Exclamation, "Shift Management")
                    Exit Sub
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try

            Try
                Dim qcheck As String = "select activeF from ShiftManagement where pname='" & cboPlantName.Text.ToUpper.Trim & "' and pcode='" & cboPlantCode.Text.ToUpper & "' and shift='" & cboShift.Text.ToUpper & "' and activeF='1'"
                Dim cm As SqlCommand = New SqlCommand(qcheck, con)
                con.Open()
                Dim rd = cm.ExecuteReader
                If rd.HasRows Then
                    rd.Read()
                    If rd.GetValue(0) = "1" Then
                        MsgBox("Already Another Shift Activated for Selected Plant or Plant Code!", MsgBoxStyle.Exclamation, "Shift Mangement")
                        Exit Sub
                    End If
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try

            If chkAct.Checked = True Then
                ACT = 1
            Else
                ACT = 0
            End If

            Try
                Dim q As String = "insert ShiftManagement values(" & txtid.Text & ",'" & cboPlantName.Text.ToUpper.Trim & "','" & cboPlantCode.Text.ToUpper.Trim & "','" & cboShift.Text.ToUpper.Trim & "','" & ACT & "')"
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Shift Activated for Plant Successfully!", MsgBoxStyle.Information, "Shit Management")
                Call load_data()
                Call clear()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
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

            For i As Integer = 0 To dgvShiftManage.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvShiftManage.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvShiftManage.RowCount - 1
                For j As Integer = 0 To dgvShiftManage.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvShiftManage.Item(j, i).Value.ToString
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

    Private Sub txtsrch_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtsrch.KeyPress
        If txtsrch.Text <> "" And Convert.ToInt32(e.KeyChar) = 13 Then
            Call load_Srch_data()
        ElseIf txtsrch.Text = "" Then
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
        If txtid.Text <> "" And cboPlantCode.Text <> "" And cboPlantName.Text <> "" And cboShift.Text <> "" Then
            Try
                If chkAct.Checked = True Then
                    ACT = 1
                Else
                    ACT = 0
                End If

                Dim q As String = "update ShiftManagement set shift='" & cboShift.Text & "',activeF='" & ACT & "' where id=" & txtid.Text
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Shift Activation Updated for Plant Successfully!", MsgBoxStyle.Information, "Shit Management")
                Call load_data()
                btnupdate.Enabled = False
                btndelete.Enabled = False
                Call clear()

            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub dgvShiftManage_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvShiftManage.CellClick
        Try
            Dim row As DataGridViewRow = dgvShiftManage.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cboPlantName.Text = row.Cells(1).Value
            cboPlantCode.Text = row.Cells(2).Value
            cboShift.Text = row.Cells(3).Value
            btnupdate.Enabled = True
            btndelete.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvShiftManage_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvShiftManage.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvShiftManage.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cboPlantName.Text = row.Cells(1).Value
            cboPlantCode.Text = row.Cells(2).Value
            cboShift.Text = row.Cells(3).Value
            btnupdate.Enabled = True
            btndelete.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        If txtid.Text <> "" And cboPlantCode.Text <> "" And cboPlantName.Text <> "" And cboShift.Text <> "" Then
            Try
                Dim q As String = "delete from ShiftManagement where id=" & txtid.Text
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Shift Activation data deleted for Plant Successfully!", MsgBoxStyle.Information, "Shit Management")
                Call load_data()
                btnupdate.Enabled = False
                btndelete.Enabled = False
                Call clear()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub
    Dim ACT As Integer = 0
    Private Sub chkAct_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkAct.CheckedChanged
        If chkAct.Checked = True Then
            ACT = 1
        Else
            ACT = 0
        End If
    End Sub
End Class