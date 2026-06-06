Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel

Public Class frmShiftMaster
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select Top 10 * from ShiftMaster"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "ShiftMaster")
            dgvShift.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_Srch_data()
        Try
            con.Open()
            Dim sql As String = "select Top 10 * from ShiftMaster where shift like '%" & txtsrch.Text.ToUpper & "%'"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "ShiftMaster")
            dgvShift.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub clear()
        txtid.Text = ""
        txtFromT.Text = ""
        txtToT.Text = ""
        cboshift.Text = ""
        cboshift.Focus()
    End Sub

    Public Sub genID()
        Dim id As Integer = 0
        Try
            Dim q As String = "select max(id) from ShiftMaster"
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

    Private Sub frmShiftMaster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call load_data()
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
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

    Private Sub btnexcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnexcel.Click
        Try
            Dim xlApp As Excel.Application
            Dim xlWorkBook As Excel.Workbook
            Dim xlWorkSheet As Excel.Worksheet
            Dim misValue As Object = System.Reflection.Missing.Value


            xlApp = New Excel.ApplicationClass
            xlWorkBook = xlApp.Workbooks.Add(misValue)
            xlWorkSheet = xlWorkBook.Sheets("Sheet1")

            For i As Integer = 0 To dgvShift.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvShift.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvShift.RowCount - 1
                For j As Integer = 0 To dgvShift.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvShift.Item(j, i).Value.ToString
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

    Private Sub pbsrch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbsrch.Click
        If txtsrch.Text <> "" Then
            Call load_Srch_data()
        Else
            Call load_data()
        End If
    End Sub

    Private Sub txtsrch_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtsrch.KeyPress
        If txtsrch.Text <> "" And Convert.ToInt32(e.KeyChar) = 13 Then
            Call load_Srch_data()
        Else
            Call load_data()
        End If
    End Sub

    Private Sub dgvShift_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvShift.CellClick
        Try
            Dim row As DataGridViewRow = dgvShift.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cboshift.Text = row.Cells(1).Value
            txtFromT.Text = row.Cells(2).Value
            txtToT.Text = row.Cells(3).Value

            btndelete.Enabled = True
            btnupdate.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvShift_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvShift.CellContentClick

    End Sub

    Private Sub btnupdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupdate.Click
        If txtFromT.Text <> "" And txtToT.Text <> "" And txtid.Text <> "" And cboshift.Text <> "" Then
            Dim q As String = "update ShiftMaster set fromT='" & txtFromT.Text.Trim & "',toT='" & txtToT.Text.Trim & "' where id=" & txtid.Text
            Dim com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            MsgBox("Data Updated Successfully!", MsgBoxStyle.Information, "Master Data")
            Call load_data()

            btnupdate.Enabled = False
            btndelete.Enabled = False
            Call clear()
        End If
    End Sub

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        If txtFromT.Text <> "" And txtToT.Text <> "" And txtid.Text <> "" And cboshift.Text <> "" Then
            Dim q As String = "delete from ShiftMaster where id=" & txtid.Text
            Dim com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            MsgBox("Data Deleted Successfully!", MsgBoxStyle.Information, "Master Data")
            Call load_data()

            btnupdate.Enabled = False
            btndelete.Enabled = False
            Call clear()
        End If
    End Sub

    Private Sub btnadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnadd.Click
        Call genID()
        If txtFromT.Text <> "" And txtToT.Text <> "" And txtid.Text <> "" And cboshift.Text <> "" Then
            Dim q As String = "insert into ShiftMaster values(" & txtid.Text & ",'" & cboshift.Text.Trim.ToUpper & "','" & txtFromT.Text.Trim & "','" & txtToT.Text.Trim & "')"
            Dim com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            MsgBox("Data Added Successfully!", MsgBoxStyle.Information, "Master Data")
            Call load_data()

            btnupdate.Enabled = False
            btndelete.Enabled = False
            Call clear()
        End If
    End Sub
End Class