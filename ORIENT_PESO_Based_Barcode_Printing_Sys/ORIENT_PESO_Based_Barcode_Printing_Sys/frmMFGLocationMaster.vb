Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel

Public Class frmMFGLocationMaster
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select Top 10 * from MFGLocationMaster"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "MFGLocationMaster")
            dgvMFGLoc.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_Srch_data()
        Try
            con.Open()
            Dim sql As String = "select Top 10 * from MFGLocationMaster where mfgloc like '%" & txtsrch.Text.ToUpper & "%'"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "MFGLocationMaster")
            dgvMFGLoc.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub clear()
        txtid.Text = ""
        txtLocCode.Text = ""
        txtMFGCode.Text = ""
        txtMfgLoc.Text = ""
        cboMFG.Text = ""
        cboMFG.Focus()
    End Sub

    Public Sub genID()
        Dim id As Integer = 0
        Try
            Dim q As String = "select max(id) from MFGLocationMaster"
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

    Public Sub fill_MFG()
        Try
            Dim q As String = "select distinct mfgname from MFGMaster"
            Dim com = New SqlCommand(q, con)
            con.Open()
            cboMFG.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboMFG.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_MFG_Code()
        Try
            Dim q As String = "select code from MFGMaster where mfgname='" & cboMFG.Text.ToUpper.Trim & "'"
            Dim com = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                txtMFGCode.Text = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmMFGLocationMaster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_MFG()
        Call load_data()
        Call clear()
    End Sub

    Private Sub cboMFG_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboMFG.SelectedIndexChanged
        If cboMFG.Text <> "" Then
            Call fill_MFG_Code()
        End If
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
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

    Private Sub dgvMFGLoc_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvMFGLoc.CellClick
        Try
            Dim row As DataGridViewRow = dgvMFGLoc.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cboMFG.Text = row.Cells(1).Value
            txtMFGCode.Text = row.Cells(2).Value
            txtMfgLoc.Text = row.Cells(3).Value
            txtLocCode.Text = row.Cells(4).Value

            btnupdate.Enabled = True
            btndelete.Enabled = True

        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvMFGLoc_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvMFGLoc.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvMFGLoc.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cboMFG.Text = row.Cells(1).Value
            txtMFGCode.Text = row.Cells(2).Value
            txtMfgLoc.Text = row.Cells(3).Value
            txtLocCode.Text = row.Cells(4).Value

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

            For i As Integer = 0 To dgvMFGLoc.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvMFGLoc.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvMFGLoc.RowCount - 1
                For j As Integer = 0 To dgvMFGLoc.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvMFGLoc.Item(j, i).Value.ToString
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

    Private Sub btnupdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupdate.Click
        If cboMFG.Text <> "" And txtMFGCode.Text <> "" And txtLocCode.Text <> "" And txtMfgLoc.Text <> "" And txtid.Text <> "" And txtLocCode.Text.Length = 1 Then
            Try
                Dim q As String = "update MFGLocationMaster set maincode='" & txtMFGCode.Text.ToUpper.Trim & txtLocCode.Text.ToUpper.Trim & "',mfgloc='" & txtMfgLoc.Text.ToUpper.Trim & "',mfgloccode='" & txtLocCode.Text.ToUpper.Trim & "' where id=" & txtid.Text
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Updated successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                btnupdate.Enabled = False
                btndelete.Enabled = False
                cboMFG.Focus()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        If cboMFG.Text <> "" And txtMFGCode.Text <> "" And txtLocCode.Text <> "" And txtMfgLoc.Text <> "" And txtid.Text <> "" And txtLocCode.Text.Length = 1 Then
            Try
                Dim q As String = "delete from MFGLocationMaster where id=" & txtid.Text
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Deleted successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                btnupdate.Enabled = False
                btndelete.Enabled = False
                cboMFG.Focus()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnadd.Click
        Call genID()
        If cboMFG.Text <> "" And txtMFGCode.Text <> "" And txtLocCode.Text <> "" And txtMfgLoc.Text <> "" And txtid.Text <> "" And txtLocCode.Text.Length = 1 Then
            Try
                Dim qc As String = "select * from MFGLocationMaster where mfgname='" & cboMFG.Text.ToUpper.Trim & "' and mfgloc='" & txtMfgLoc.Text.ToUpper.Trim & "'"
                Dim cc = New SqlCommand(qc, con)
                con.Open()
                Dim rc = cc.ExecuteReader
                If rc.Read Then
                    con.Close()
                    MsgBox("Entered MFG-Location name is already present!", MsgBoxStyle.Exclamation, "Duplicate Entry!")
                    Exit Sub
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
                Exit Sub
            End Try

            Try
                Dim q As String = "insert into MFGLocationMaster values(" & txtid.Text & ",'" & cboMFG.Text.ToUpper.Trim & "','" & txtMFGCode.Text.ToUpper.Trim & "','" & txtMfgLoc.Text.ToUpper.Trim & "','" & txtLocCode.Text.ToUpper.Trim & "','" & txtMFGCode.Text.ToUpper.Trim & txtLocCode.Text.ToUpper.Trim & "')"
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Added successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                cboMFG.Focus()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnaddMFG_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddMFG.Click
        frmMFGMaster.ShowDialog()
        cboMFG.Items.Clear()
        Call fill_MFG()
        txtMFGCode.Text = ""
    End Sub
End Class