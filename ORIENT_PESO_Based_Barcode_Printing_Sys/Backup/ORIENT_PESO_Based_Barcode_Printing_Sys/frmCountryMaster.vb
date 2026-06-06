Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel

Public Class frmCountryMaster
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select Top 10 * from CountryMaster"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "CountryMaster")
            dgvCountry.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_Srch_data()
        Try
            con.Open()
            Dim sql As String = "select Top 10 * from CountryMaster where cname like '%" & txtsrch.Text.ToUpper & "%'"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "CountryMaster")
            dgvCountry.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub clear()
        txtcountryID.Text = ""
        txtcountrycode.Text = ""
        txtcountryname.Text = ""
        txtcountryname.Focus()
    End Sub

    Public Sub genID()
        Dim id As Integer = 0
        Try
            Dim q As String = "select max(id) from CountryMaster"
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
        txtcountryID.Text = id.ToString
    End Sub

    Private Sub frmCountryMaster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call load_data()
    End Sub

    Private Sub pbsrch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbsrch.Click
        If txtsrch.Text <> "" Then
            Call load_Srch_data()
        Else
            Call load_data()
        End If
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
    End Sub

    Private Sub btnadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnadd.Click
        If txtcountrycode.Text <> "" And txtcountryname.Text <> "" And txtcountrycode.Text.Length = 2 Then
            Try
                Dim qc As String = "select * from CountryMaster where cname='" & txtcountryname.Text.ToUpper.Trim & "'"
                Dim cc = New SqlCommand(qc, con)
                con.Open()
                Dim rc = cc.ExecuteReader
                If rc.Read Then
                    con.Close()
                    MsgBox("Entered Country name is already present!", MsgBoxStyle.Exclamation, "Duplicate Entry!")
                    Exit Sub
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
                Exit Sub
            End Try

            Try
                Call genID()
                Dim q As String = "insert into CountryMaster values(" & txtcountryID.Text & ",'" & txtcountryname.Text.ToUpper.Trim & "','" & txtcountrycode.Text.ToUpper.Trim & "')"
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Added successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                txtcountryname.Focus()
            Catch ex As Exception
                con.Close()
            End Try
        Else
            MsgBox("Incorrect Data Format Entry Prompt!", MsgBoxStyle.Exclamation, "Master Data")
        End If
    End Sub

    Private Sub txtsrch_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtsrch.KeyPress
        If txtsrch.Text <> "" And Convert.ToInt32(e.KeyChar) = 13 Then
            Call load_Srch_data()
        Else
            Call load_data()
        End If
    End Sub

    Private Sub btnupdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupdate.Click
        If txtcountrycode.Text <> "" And txtcountryname.Text <> "" And txtcountrycode.Text.Length = 2 And txtcountryID.Text <> "" Then
            Try
                Dim q As String = "update CountryMaster set cname='" & txtcountryname.Text.ToUpper.Trim & "',code='" & txtcountrycode.Text.ToUpper.Trim & "' where id=" & txtcountryID.Text
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Updated successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                btnupdate.Enabled = False
                btndelete.Enabled = False
            Catch ex As Exception
                con.Close()
            End Try
        Else
            MsgBox("Incorrect Data Format Entry Prompt!", MsgBoxStyle.Exclamation, "Master Data")
        End If
    End Sub

    Private Sub dgvCountry_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvCountry.CellClick
        Try
            Dim row As DataGridViewRow = dgvCountry.SelectedRows(0)
            txtcountryID.Text = row.Cells(0).Value
            txtcountryname.Text = row.Cells(1).Value
            txtcountrycode.Text = row.Cells(2).Value

            btnupdate.Enabled = True
            btndelete.Enabled = True
        Catch ex As Exception
        End Try
    End Sub

    Private Sub dgvCountry_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvCountry.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvCountry.SelectedRows(0)
            txtcountryID.Text = row.Cells(0).Value
            txtcountryname.Text = row.Cells(1).Value
            txtcountrycode.Text = row.Cells(2).Value

            btnupdate.Enabled = True
            btndelete.Enabled = True
        Catch ex As Exception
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

            For i As Integer = 0 To dgvCountry.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvCountry.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvCountry.RowCount - 1
                For j As Integer = 0 To dgvCountry.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvCountry.Item(j, i).Value.ToString
                    q = q + 1
                Next
                q = 1
                p = p + 1
            Next
            sfdiag.Filter = "*.xls|*.xlsx"
            If sfdiag.ShowDialog = Windows.Forms.DialogResult.OK Then
                Dim path As String = sfdiag.FileName.ToString
                xlWorkSheet.SaveAs(Path)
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

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        If txtcountryID.Text <> "" Then
            Try
                Dim q As String = "delete from CountryMaster where id=" & txtcountryID.Text
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Deleted successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                btnupdate.Enabled = False
                btndelete.Enabled = False
            Catch ex As Exception
                con.Close()
            End Try
        Else
            MsgBox("Select Data from list to delete!", MsgBoxStyle.Exclamation, "Master Data")
        End If
    End Sub
End Class