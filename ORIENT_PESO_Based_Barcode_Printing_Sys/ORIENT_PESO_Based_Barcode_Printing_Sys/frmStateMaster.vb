Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel

Public Class frmStateMaster

    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select Top 10 * from StateMaster"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "CountryMaster")
            dgvState.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmStateMaster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call load_data()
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

            For i As Integer = 0 To dgvState.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvState.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvState.RowCount - 1
                For j As Integer = 0 To dgvState.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvState.Item(j, i).Value.ToString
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

    Private Sub btnadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnadd.Click
        If txtDistrict.Text <> "" And txttahsil.Text <> "" And txtcity.Text <> "" And txtstate.Text <> "" Then
            Try
                Dim q As String = "insert into StateMaster values('" & txtstate.Text.ToUpper.Trim & "','" & txtDistrict.Text.ToUpper & "','" & txtcity.Text.ToUpper.Trim & "','" & txttahsil.Text.ToUpper & "')"
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Added Successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                txtstate.Focus()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Public Sub clear()
        txtcity.Text = ""
        txtDistrict.Text = ""
        txttahsil.Text = ""
        txtstate.Text = ""
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
        txtstate.Focus()
    End Sub

    Private Sub dgvState_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvState.CellClick
        Try
            Dim row As DataGridViewRow = dgvState.SelectedRows(0)
            txtstate.Text = row.Cells(0).Value
            txtDistrict.Text = row.Cells(1).Value
            txtcity.Text = row.Cells(2).Value
            txttahsil.Text = row.Cells(3).Value
            btndelete.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvState_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvState.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvState.SelectedRows(0)
            txtstate.Text = row.Cells(0).Value
            txtDistrict.Text = row.Cells(1).Value
            txtcity.Text = row.Cells(2).Value
            txttahsil.Text = row.Cells(3).Value
            btndelete.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        If txtstate.Text <> "" And txtcity.Text <> "" Then
            Try
                Dim q As String = "delete from StateMaster where state='" & txtstate.Text.ToUpper.Trim & "' and city='" & txtcity.Text.ToUpper.Trim & "'"
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Deleted Successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                btndelete.Enabled = False
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub
End Class