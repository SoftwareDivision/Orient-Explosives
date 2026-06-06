Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel
Public Class frmProductMaster
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select Top 50 * from ProductMaster"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "ProductMaster")
            dgvProduct.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_Srch_data()
        Try
            con.Open()
            Dim sql As String = "select Top 50 * from ProductMaster where bname like '%" & txtsrch.Text.ToUpper & "%'"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "ProductMaster")
            dgvProduct.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub clear()
        txtid.Text = ""
        cbonoofL2.Text = ""
        chkL1.Checked = False
        cbodunit.Text = ""
        chkL2.Checked = False
        chkL3.Checked = False
        txtbid.Text = ""
        txtclass.Text = ""
        cbobname.Text = ""
        txtdim.Text = ""
        txtdiv.Text = ""
        txtdunitwt.Text = ""
        txtL1netwt.Text = ""
        txtnoofL3perL1.Text = ""
        txtnoofL3perL2.Text = ""
        txtpsize.Text = ""
        txtpsizecode.Text = ""
        txtptype.Text = ""
        cboplantcode.Text = ""
        txtsdcat.Text = ""
        txtunno.Text = ""
        cbobname.Focus()
    End Sub

    Public Sub genID()
        Dim id As Integer = 0
        Try
            Dim q As String = "select max(id) from ProductMaster"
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

    Public Sub fill_BRAND()
        Try
            Dim q As String = "select distinct bname from BrandMaster"
            Dim com = New SqlCommand(q, con)
            con.Open()
            cbobname.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cbobname.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_BRAND_ID_PTYPE()
        Try
            Dim q As String = "select bid,pname from BrandMaster where bname='" & cbobname.Text.ToUpper.Trim & "'"
            Dim com = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                txtbid.Text = rd.GetString(0)
                txtptype.Text = rd.GetValue(1)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        Try
            Dim q As String = "select distinct pcode from BrandMaster where bname='" & cbobname.Text.ToUpper.Trim & "'"
            Dim com = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            cboplantcode.Items.Clear()
            While rd.Read
                cboplantcode.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmProductMaster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call load_data()
        Call fill_BRAND()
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

            For i As Integer = 0 To dgvProduct.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvProduct.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvProduct.RowCount - 1
                For j As Integer = 0 To dgvProduct.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvProduct.Item(j, i).Value.ToString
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

    Private Sub cbobname_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbobname.SelectedIndexChanged
        If cbobname.Text <> "" Then
            Call fill_BRAND_ID_PTYPE()
        End If
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        frmBrandMaster.ShowDialog()
        cbobname.Items.Clear()
        Call fill_BRAND()
        txtbid.Text = ""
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

    Private Sub dgvProduct_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvProduct.CellClick
        Try
            Dim row As DataGridViewRow = dgvProduct.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cbobname.Text = row.Cells(1).Value
            txtbid.Text = row.Cells(2).Value
            txtptype.Text = row.Cells(3).Value
            cboplantcode.Text = row.Cells(4).Value
            txtclass.Text = row.Cells(5).Value
            txtdiv.Text = row.Cells(6).Value
            cbodunit.Text = row.Cells(7).Value
            txtpsize.Text = row.Cells(8).Value
            txtpsizecode.Text = row.Cells(9).Value
            txtdim.Text = row.Cells(10).Value
            txtdunitwt.Text = row.Cells(11).Value
            txtL1netwt.Text = row.Cells(12).Value
            cbonoofL2.Text = row.Cells(13).Value
            txtnoofL3perL2.Text = row.Cells(14).Value
            txtnoofL3perL1.Text = row.Cells(15).Value
            chkL1.Checked = row.Cells(16).Value
            chkL2.Checked = row.Cells(17).Value
            chkL3.Checked = row.Cells(18).Value
            txtsdcat.Text = row.Cells(19).Value
            txtunno.Text = row.Cells(20).Value

            btnupdate.Enabled = True
            btndelete.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvProduct_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvProduct.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvProduct.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cbobname.Text = row.Cells(1).Value
            txtbid.Text = row.Cells(2).Value
            txtptype.Text = row.Cells(3).Value
            cboplantcode.Text = row.Cells(4).Value
            txtclass.Text = row.Cells(5).Value
            txtdiv.Text = row.Cells(6).Value
            cbodunit.Text = row.Cells(7).Value
            txtpsize.Text = row.Cells(8).Value
            txtpsizecode.Text = row.Cells(9).Value
            txtdim.Text = row.Cells(10).Value
            txtdunitwt.Text = row.Cells(11).Value
            txtL1netwt.Text = row.Cells(12).Value
            cbonoofL2.Text = row.Cells(13).Value
            txtnoofL3perL2.Text = row.Cells(14).Value
            txtnoofL3perL1.Text = row.Cells(15).Value
            chkL1.Checked = row.Cells(16).Value
            chkL2.Checked = row.Cells(17).Value
            chkL3.Checked = row.Cells(18).Value
            txtsdcat.Text = row.Cells(19).Value
            txtunno.Text = row.Cells(20).Value

            btnupdate.Enabled = True
            btndelete.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnadd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnadd.Click
        Call genID()
        If txtbid.Text <> "" And txtsdcat.Text <> "" And txtunno.Text <> "" And txtclass.Text <> "" And txtdim.Text <> "" And txtdiv.Text <> "" And txtdunitwt.Text <> "" And txtL1netwt.Text <> "" And txtnoofL3perL1.Text <> "" And txtnoofL3perL2.Text <> "" And txtpsize.Text <> "" And txtpsizecode.Text <> "" And txtptype.Text <> "" And cboplantcode.Text <> "" And cbobname.Text <> "" Then
            If chkL1.Checked = False And chkL2.Checked = False And chkL3.Checked = False Then
                MsgBox("Select Barcode Printing and Tracing Option", MsgBoxStyle.Exclamation)
            Else
                Dim L1, L2, L3 As String
                Try
                    Dim qc As String = "select * from ProductMaster where ptypecode='" & cboplantcode.Text & "' and bname='" & cbobname.Text & "' and psize='" & txtpsize.Text.Trim & "'"
                    Dim cc = New SqlCommand(qc, con)
                    con.Open()
                    Dim rc = cc.ExecuteReader
                    If rc.Read Then
                        MsgBox("Entered Product Already Present in master data!", MsgBoxStyle.Exclamation, "Duplicate Entry!")
                        rc.Close()
                        con.Close()
                        Exit Sub
                    End If
                    con.Close()

                    If chkL1.Checked = True Then
                        L1 = "1"
                    Else
                        L1 = "0"
                    End If

                    If chkL2.Checked = True Then
                        L2 = "1"
                    Else
                        L2 = "0"
                    End If

                    If chkL3.Checked = True Then
                        L3 = "1"
                    Else
                        L3 = "0"
                    End If

                    Try
                        Dim q As String = "insert into ProductMaster values(" & txtid.Text & ",'" & cbobname.Text.ToUpper.Trim & "','" & txtbid.Text & "','" & txtptype.Text.ToUpper.Trim & "','" & cboplantcode.Text.ToUpper.Trim & "'," & txtclass.Text & "," & txtdiv.Text & ",'" & cbodunit.Text & "','" & txtpsize.Text & "','" & txtpsizecode.Text.ToUpper.Trim & "'," & txtdim.Text & ",'" & txtdunitwt.Text & "'," & txtL1netwt.Text & "," & cbonoofL2.Text & "," & txtnoofL3perL2.Text & "," & txtnoofL3perL1.Text & ",'" & L1 & "','" & L2 & "','" & L3 & "','" & txtsdcat.Text & "','" & txtunno.Text & "')"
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
                Catch ex As Exception
                End Try
            End If
        End If
    End Sub

    Private Sub txtnoofL3perL2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtnoofL3perL2.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar) Or e.KeyChar = ".")
        End If
    End Sub

    Private Sub txtnoofL3perL1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtnoofL3perL1.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar) Or e.KeyChar = ".")
        End If
    End Sub

    Private Sub txtL1netwt_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtL1netwt.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar) Or e.KeyChar = ".")
        End If
    End Sub

    Private Sub txtdiv_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtdiv.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar) Or e.KeyChar = ".")
        End If
    End Sub

    Private Sub txtdim_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtdim.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar) Or e.KeyChar = ".")
        End If
    End Sub

    Private Sub txtclass_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtclass.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar) Or e.KeyChar = ".")
        End If
    End Sub

    Private Sub txtdunit_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtdunitwt.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar) Or e.KeyChar = ".")
        End If
    End Sub

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        If txtbid.Text <> "" And txtclass.Text <> "" And txtdim.Text <> "" And txtdiv.Text <> "" And txtdunitwt.Text <> "" And txtid.Text <> "" And txtL1netwt.Text <> "" And txtnoofL3perL1.Text <> "" And txtnoofL3perL2.Text <> "" And txtpsize.Text <> "" And txtpsizecode.Text <> "" And txtptype.Text <> "" And cboplantcode.Text <> "" And cbobname.Text <> "" Then
            Try
                Dim q As String = "delete from ProductMaster where id=" & txtid.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Deleted Successfully!", MsgBoxStyle.Information, "Master Data")
                Call load_data()
                Call clear()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnupdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupdate.Click
        If txtbid.Text <> "" And txtsdcat.Text <> "" And txtunno.Text <> "" And txtclass.Text <> "" And txtdim.Text <> "" And txtdiv.Text <> "" And txtdunitwt.Text <> "" And txtid.Text <> "" And txtL1netwt.Text <> "" And txtnoofL3perL1.Text <> "" And txtnoofL3perL2.Text <> "" And txtpsize.Text <> "" And txtpsizecode.Text <> "" And txtptype.Text <> "" And cboplantcode.Text <> "" And cbobname.Text <> "" Then
            Try

                Dim L1, L2, L3 As String
                If chkL1.Checked = True Then
                    L1 = "1"
                Else
                    L1 = "0"
                End If

                If chkL2.Checked = True Then
                    L2 = "1"
                Else
                    L2 = "0"
                End If

                If chkL3.Checked = True Then
                    L3 = "1"
                Else
                    L3 = "0"
                End If

                Dim q As String = "update ProductMaster set sdcat='" & txtsdcat.Text & "',unnoclass='" & txtunno.Text & "',class=" & txtclass.Text & ",division=" & txtdiv.Text & ",unit='" & cbodunit.Text & "',psize='" & txtpsize.Text & "',psizecode='" & txtpsizecode.Text & "',dimension=" & txtdim.Text & ",dimunitwt='" & txtdunitwt.Text & "',L1netwt=" & txtL1netwt.Text & ",noofL2=" & cbonoofL2.Text & ",noofL3perL2=" & txtnoofL3perL2.Text & ",noofL3perL1=" & txtnoofL3perL1.Text & ",bpL1='" & L1 & "',bpL2='" & L2 & "',bpL3='" & L3 & "' where id=" & txtid.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Updated Successfully!", MsgBoxStyle.Information, "Master Data")
                Call load_data()
                Call clear()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub
End Class