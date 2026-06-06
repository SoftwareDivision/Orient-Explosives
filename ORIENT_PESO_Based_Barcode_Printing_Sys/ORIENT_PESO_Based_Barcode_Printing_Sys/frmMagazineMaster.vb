Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel

Public Class frmMagazineMaster
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select Top 100 * from MagazineMaster"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "MagazineMaster")
            dgvMagazine.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_Srch_data()
        Try
            con.Open()
            Dim sql As String = "select Top 100 * from MagazineMaster where magname like '%" & txtsrch.Text.ToUpper & "%'"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "MagazineMaster")
            dgvMagazine.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub clear()
        txtid.Text = ""
        txtlicno.Text = ""
        txtloccode.Text = ""
        txtmagCode.Text = ""
        txtmagname.Text = ""
        txtwt.Text = ""
        cboMFGLoc.Text = ""
        cboMFGLoc.Focus()
    End Sub

    Public Sub genID()
        Dim id As Integer = 0
        Try
            Dim q As String = "select max(id) from MagazineMaster"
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

    Public Sub fill_MFG_Loc()
        Try
            Dim q As String = "select distinct mfgloc from MFGLocationMaster"
            Dim com = New SqlCommand(q, con)
            con.Open()
            cboMFGLoc.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboMFGLoc.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_MFG_LocCode()
        Try
            Dim q As String = "select maincode from MFGLocationMaster where mfgloc='" & cboMFGLoc.Text.ToUpper.Trim & "'"
            Dim com = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                txtloccode.Text = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmMagazineMaster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call load_data()
        Call fill_MFG_Loc()
    End Sub

    Private Sub cboMFGLoc_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboMFGLoc.SelectedIndexChanged
        If cboMFGLoc.Text <> "" Then
            Call fill_MFG_LocCode()
        End If
    End Sub

    Private Sub btnaddMFGLoc_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddMFGLoc.Click
        frmMFGLocationMaster.ShowDialog()
        cboMFGLoc.Items.Clear()
        Call fill_MFG_Loc()
        txtloccode.Text = ""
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

            For i As Integer = 0 To dgvMagazine.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvMagazine.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvMagazine.RowCount - 1
                For j As Integer = 0 To dgvMagazine.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvMagazine.Item(j, i).Value.ToString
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

    Private Sub btnadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnadd.Click
        Call genID()
        If txtid.Text <> "" And txtlicno.Text <> "" And txtloccode.Text <> "" And txtmagCode.Text <> "" And txtmagname.Text <> "" And txtwt.Text <> "" And cboMFGLoc.Text <> "" Then
            Try
                Dim qc As String = "select * from MagazineMaster where magname='" & txtmagname.Text.ToUpper.Trim & "' and mcode='" & txtmagCode.Text.ToUpper.Trim & "' and mfgloc='" & cboMFGLoc.Text.ToUpper.Trim & "'"
                Dim cc = New SqlCommand(qc, con)
                con.Open()
                Dim rc = cc.ExecuteReader
                If rc.Read Then
                    con.Close()
                    MsgBox("Entered Magazine Details is already present in Master!", MsgBoxStyle.Exclamation, "Duplicate Entry!")
                    Exit Sub
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
                Exit Sub
            End Try

            Try
                Dim q As String = "insert into MagazineMaster values(" & txtid.Text & ",'" & cboMFGLoc.Text.ToUpper.Trim & "','" & txtloccode.Text.Trim.ToUpper & "','" & txtmagname.Text.ToUpper.Trim & "','" & txtmagCode.Text.ToUpper.Trim & "','" & txtlicno.Text.ToUpper.Trim & "','" & dtpvalidity.Text & "','" & txtwt.Text & "','" & txtunit.Text & "')"
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Added successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                cboMFGLoc.Focus()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnupdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupdate.Click
        If txtid.Text <> "" And txtlicno.Text <> "" And txtloccode.Text <> "" And txtmagCode.Text <> "" And txtmagname.Text <> "" And txtwt.Text <> "" And cboMFGLoc.Text <> "" Then
            Try
                Dim q As String = "update MagazineMaster set magname='" & txtmagname.Text.ToUpper.Trim & "',wt=" & txtwt.Text & ",validitydt='" & dtpvalidity.Text & "',mcode='" & txtmagCode.Text.ToUpper & "',mfgloc='" & cboMFGLoc.Text.ToUpper.Trim & "',mfgloccode='" & txtloccode.Text.ToUpper.Trim & "' where id=" & txtid.Text
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Updated successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                btnupdate.Enabled = False
                btndelete.Enabled = False
                cboMFGLoc.Focus()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        If txtid.Text <> "" And txtlicno.Text <> "" And txtloccode.Text <> "" And txtmagCode.Text <> "" And txtmagname.Text <> "" And txtwt.Text <> "" And cboMFGLoc.Text <> "" Then
            Try
                Dim q As String = "delete from MagazineMaster where id=" & txtid.Text
                Dim com As SqlCommand = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Deleted successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call load_data()
                btnupdate.Enabled = False
                btndelete.Enabled = False
                cboMFGLoc.Focus()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub dgvMagazine_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvMagazine.CellClick
        Try
            Dim row As DataGridViewRow = dgvMagazine.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cboMFGLoc.Text = row.Cells(1).Value
            txtloccode.Text = row.Cells(2).Value
            txtmagname.Text = row.Cells(3).Value
            txtmagCode.Text = row.Cells(4).Value
            txtlicno.Text = row.Cells(5).Value
            dtpvalidity.Text = row.Cells(6).Value
            txtwt.Text = row.Cells(7).Value

            btnupdate.Enabled = True
            btndelete.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvMagazine_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvMagazine.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvMagazine.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cboMFGLoc.Text = row.Cells(1).Value
            txtloccode.Text = row.Cells(2).Value
            txtmagname.Text = row.Cells(3).Value
            txtmagCode.Text = row.Cells(4).Value
            txtlicno.Text = row.Cells(5).Value
            dtpvalidity.Text = row.Cells(6).Value
            txtwt.Text = row.Cells(7).Value

            btnupdate.Enabled = True
            btndelete.Enabled = True
        Catch ex As Exception

        End Try
    End Sub
End Class