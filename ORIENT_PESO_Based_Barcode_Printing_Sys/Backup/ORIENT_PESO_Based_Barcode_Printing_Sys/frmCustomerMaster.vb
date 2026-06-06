Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Imports Excel = Microsoft.Office.Interop.Excel

Public Class frmCustomerMaster
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select Top 10 * from CustomerMaster order by id desc"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "CustomerMaster")
            dgvCustM.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_Magazine_data()
        Try
            con.Open()
            Dim sql As String = "select * from Cust_Magazine_Details where cid=" & txtID.Text
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "Cust_Magazine_Details")
            dgvMagazineDetails.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_Member_data()
        Try
            con.Open()
            Dim sql As String = "select * from Cust_Member_Details where cid=" & txtID.Text
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "Cust_Member_Details")
            dgvMemberdetails.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub load_Srch_data()
        Try
            con.Open()
            Dim sql As String = "select * from CustomerMaster where cname like '%" & txtsrch.Text.ToUpper & "%' order by id desc"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "CustomerMaster")
            dgvCustM.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub clear()
        cbounit.Text = ""
        cboDistrict.Text = ""
        cboTahsil.Text = ""
        txtcname.Text = ""
        rtxtaddr.Text = ""
        cbostate.Text = ""
        cbocity.Text = ""
        txtlicense.Text = ""
        txtID.Text = ""
        txtmagazine.Text = ""
        txtmemconno.Text = ""
        txtmememail.Text = ""
        txtmemname.Text = ""
        txtwt.Text = ""
        txtcname.Focus()
    End Sub

    Public Sub genID()
        Dim id As Integer = 0
        Try
            Dim q As String = "select max(id) from CustomerMaster"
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
        txtID.Text = id.ToString
    End Sub

    Public Sub fill_State()
        Try
            Dim q As String = "select distinct state from StateMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cbostate.Items.Clear()
            con.Open()
            Dim rd = com.ExecuteReader
            While rd.Read
                cbostate.Items.Add(rd.GetValue(0))
            End While
            cbocity.Text = ""
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmCustomerMaster_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call genID()
        Call fill_State()
        Call load_data()
        Call load_Magazine_data()
        Call load_Member_data()
    End Sub

    Private Sub btnaddState_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddState.Click
        frmStateMaster.ShowDialog()
        Call fill_State()
    End Sub

    Public Sub fill_District()
        Try
            Dim q As String = "select distinct district from StateMaster where state='" & cbostate.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboDistrict.Items.Clear()
            con.Open()
            Dim rd = com.ExecuteReader
            While rd.Read
                cboDistrict.Items.Add(rd.GetValue(0))
            End While
            cbocity.Text = ""
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_City()
        Try
            Dim q As String = "select distinct city from StateMaster where state='" & cbostate.Text.ToUpper.Trim & "' and district='" & cboDistrict.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cbocity.Items.Clear()
            con.Open()
            Dim rd = com.ExecuteReader
            While rd.Read
                cbocity.Items.Add(rd.GetValue(0))
            End While
            cbocity.Text = ""
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_tahsil()
        Try
            Dim q As String = "select distinct tahsil from StateMaster where state='" & cbostate.Text.ToUpper.Trim & "' and district='" & cboDistrict.Text & "' and city='" & cbocity.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboTahsil.Items.Clear()
            con.Open()
            Dim rd = com.ExecuteReader
            While rd.Read
                cboTahsil.Items.Add(rd.GetValue(0))
            End While
            cbocity.Text = ""
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub cbostate_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbostate.SelectedIndexChanged
        If cbostate.Text <> "" Then
            Call fill_District()
        End If
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
        Call genID()
    End Sub

    Public Sub clearL()
        txtmagazine.Text = ""
        txtlicense.Text = ""
        txtwt.Text = ""
        txtmagazine.Focus()
    End Sub

    Private Sub btnaddL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddL.Click
        If txtID.Text <> "" And txtlicense.Text <> "" And txtmagazine.Text <> "" And txtwt.Text <> "" And cbounit.Text <> "" Then
            Try
                Dim q As String = "insert into Cust_Magazine_Details values(" & txtID.Text & ",'" & txtmagazine.Text & "','" & txtlicense.Text & "','" & dtpvalidity.Text & "'," & txtwt.Text & ",'" & cbounit.Text & "')"
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Added Successfully!", MsgBoxStyle.Information, "Master Data")

                Call clearL()
                Call load_Magazine_data()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub dgvMagazineDetails_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvMagazineDetails.CellClick
        Try
            Dim row As DataGridViewRow = dgvMagazineDetails.SelectedRows(0)
            txtmagazine.Text = row.Cells(1).Value
            txtlicense.Text = row.Cells(2).Value
            dtpvalidity.Text = row.Cells(3).Value
            txtwt.Text = row.Cells(4).Value
        Catch ex As Exception
        End Try
    End Sub

    Private Sub dgvMagazineDetails_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvMagazineDetails.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvMagazineDetails.SelectedRows(0)
            txtmagazine.Text = row.Cells(1).Value
            txtlicense.Text = row.Cells(2).Value
            dtpvalidity.Text = row.Cells(3).Value
            txtwt.Text = row.Cells(4).Value
        Catch ex As Exception
        End Try
    End Sub

    Private Sub btnremL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnremL.Click
        If txtID.Text <> "" And txtlicense.Text <> "" And txtmagazine.Text <> "" And txtwt.Text <> "" Then
            Try
                Dim q As String = "delete from Cust_Magazine_Details where license='" & txtlicense.Text.ToUpper.Trim & "' and cid=" & txtID.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Deleted Successfully!", MsgBoxStyle.Information, "Master Data")

                Call clearL()
                Call load_Magazine_data()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnupdL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupdL.Click
        If txtID.Text <> "" And txtlicense.Text <> "" And txtmagazine.Text <> "" And txtwt.Text <> "" Then
            Try
                Dim q As String = "update Cust_Magazine_Details set unit='" & cbounit.Text & "',magzine='" & txtmagazine.Text.ToUpper & "',validity='" & dtpvalidity.Text & "',wt=" & txtwt.Text & " where license='" & txtlicense.Text.ToUpper.Trim & "' and cid=" & txtID.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Updated Successfully!", MsgBoxStyle.Information, "Master Data")

                Call clearL()
                Call load_Magazine_data()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnclrL_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclrL.Click
        Call clearL()
    End Sub

    Public Sub clearM()
        txtmemconno.Text = ""
        txtmememail.Text = ""
        txtmemname.Text = ""
        txtmemname.Focus()
    End Sub

    Private Sub btnaddM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddM.Click
        If txtmemname.Text <> "" And txtmemconno.Text <> "" Then
            If txtmememail.Text = "" Then
                txtmememail.Text = "-"
            End If

            Try
                Dim q As String = "insert into Cust_Member_Details values(" & txtID.Text & ",'" & txtmemname.Text.ToUpper.Trim & "','" & txtmememail.Text & "','" & txtmemconno.Text & "')"
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Added Successfully!", MsgBoxStyle.Information, "Master Data")

                Call clearM()
                Call load_Member_data()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub dgvMemberdetails_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvMemberdetails.CellClick
        Try
            Dim row As DataGridViewRow = dgvMemberdetails.SelectedRows(0)
            txtmemname.Text = row.Cells(1).Value
            txtmememail.Text = row.Cells(2).Value
            txtmemconno.Text = row.Cells(3).Value
        Catch ex As Exception
        End Try
    End Sub

    Private Sub dgvMemberdetails_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvMemberdetails.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvMemberdetails.SelectedRows(0)
            txtmemname.Text = row.Cells(1).Value
            txtmememail.Text = row.Cells(2).Value
            txtmemconno.Text = row.Cells(3).Value
        Catch ex As Exception
        End Try
    End Sub

    Private Sub btnremM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnremM.Click
        If txtID.Text <> "" And txtmemname.Text <> "" Then
            Try
                Dim q As String = "delete from Cust_Member_Details where name='" & txtmemname.Text.ToUpper.Trim & "' and cid=" & txtID.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Deleted Successfully!", MsgBoxStyle.Information, "Master Data")

                Call clearM()
                Call load_Member_data()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnupdM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupdM.Click
        If txtID.Text <> "" And txtmemname.Text <> "" And txtmemconno.Text <> "" Then
            Try
                If txtmememail.Text = "" Then
                    txtmememail.Text = "-"
                End If

                Dim q As String = "update Cust_Member_Details set email='" & txtmememail.Text & "',contactno='" & txtmemconno.Text & "' where name='" & txtmemname.Text.ToUpper.Trim & "' and cid=" & txtID.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Updated Successfully!", MsgBoxStyle.Information, "Master Data")
                Call clearM()
                Call load_Member_data()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnclrM_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclrM.Click
        Call clearM()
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

    Private Sub btnexcel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnexcel.Click
        Try
            Dim xlApp As Excel.Application
            Dim xlWorkBook As Excel.Workbook
            Dim xlWorkSheet As Excel.Worksheet
            Dim misValue As Object = System.Reflection.Missing.Value


            xlApp = New Excel.ApplicationClass
            xlWorkBook = xlApp.Workbooks.Add(misValue)
            xlWorkSheet = xlWorkBook.Sheets("Sheet1")

            For i As Integer = 0 To dgvCustM.ColumnCount - 1
                xlWorkSheet.Cells(1, i + 1) = dgvCustM.Columns(i).HeaderText
            Next

            Dim p, q As Integer
            p = 1
            q = 1
            For i As Integer = 0 To dgvCustM.RowCount - 1
                For j As Integer = 0 To dgvCustM.ColumnCount - 1
                    xlWorkSheet.Cells(p + 1, q) = dgvCustM.Item(j, i).Value.ToString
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
        If cboDistrict.Text <> "" And cboTahsil.Text <> "" And dgvMagazineDetails.RowCount > 0 And dgvMemberdetails.RowCount > 0 And txtcname.Text <> "" And cbocity.Text <> "" And cbostate.Text <> "" And rtxtaddr.Text <> "" And txtID.Text <> "" Then
            Try
                Dim qc As String = "select * from CustomerMaster where cname='" & txtcname.Text.ToUpper.Trim & "'"
                Dim cc = New SqlCommand(qc, con)
                con.Open()
                Dim rc = cc.ExecuteReader
                If rc.Read Then
                    con.Close()
                    MsgBox("Entered Customer Data is already present in Master!", MsgBoxStyle.Exclamation, "Duplicate Entry!")
                    Exit Sub
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
                Exit Sub
            End Try

            Try
                Dim q As String = "insert into CustomerMaster values(" & txtID.Text & ",'" & txtcname.Text.ToUpper.Trim & "','" & rtxtaddr.Text.Trim & "','" & cbostate.Text.ToUpper.Trim & "','" & cbocity.Text.ToUpper.Trim & "','" & cboDistrict.Text.ToUpper & "','" & cboTahsil.Text.ToUpper & "')"
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Added Successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call genID()
                Call load_data()
                Call load_Magazine_data()
                Call load_Member_data()
                txtcname.Focus()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnupdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupdate.Click
        If cboDistrict.Text <> "" And cboTahsil.Text <> "" And txtcname.Text <> "" And cbocity.Text <> "" And cbostate.Text <> "" And rtxtaddr.Text <> "" And txtID.Text <> "" Then
            Try
                Dim q As String = "update CustomerMaster set district='" & cboDistrict.Text.ToUpper & "',tahsil='" & cboTahsil.Text.ToUpper & "',cname='" & txtcname.Text.ToUpper.Trim & "',addr='" & rtxtaddr.Text.Trim & "',state='" & cbostate.Text.ToUpper.Trim & "',city='" & cbocity.Text.ToUpper.Trim & "' where id=" & txtID.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Updated Successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call genID()
                Call load_data()
                Call load_Magazine_data()
                Call load_Member_data()

                btnupdate.Enabled = False
                btndelete.Enabled = False
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btndelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndelete.Click
        If txtcname.Text <> "" And cbocity.Text <> "" And cbostate.Text <> "" And rtxtaddr.Text <> "" And txtID.Text <> "" Then
            Try
                Dim q As String = "delete from CustomerMaster where id=" & txtID.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                q = "delete from Cust_Magazine_Details where cid=" & txtID.Text
                com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                q = "delete from Cust_Member_Details where cid=" & txtID.Text
                com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("Data Deleted Successfully!", MsgBoxStyle.Information, "Master Data")
                Call clear()
                Call genID()
                Call load_data()
                Call load_Magazine_data()
                Call load_Member_data()

                btnupdate.Enabled = False
                btndelete.Enabled = False
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub dgvCustM_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvCustM.CellClick
        Try
            Dim row As DataGridViewRow = dgvCustM.SelectedRows(0)
            txtID.Text = row.Cells(0).Value
            txtcname.Text = row.Cells(1).Value
            rtxtaddr.Text = row.Cells(2).Value
            cbostate.Text = row.Cells(3).Value
            cbocity.Text = row.Cells(4).Value
            cboDistrict.Text = row.Cells(5).Value
            cboTahsil.Text = row.Cells(6).Value

            btnupdate.Enabled = True
            btndelete.Enabled = True
            Call load_Magazine_data()
            Call load_Member_data()

        Catch ex As Exception
        End Try
    End Sub

    Private Sub dgvCustM_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvCustM.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvCustM.SelectedRows(0)
            txtID.Text = row.Cells(0).Value
            txtcname.Text = row.Cells(1).Value
            rtxtaddr.Text = row.Cells(2).Value
            cbostate.Text = row.Cells(3).Value
            cbocity.Text = row.Cells(4).Value
            cboDistrict.Text = row.Cells(5).Value
            cboTahsil.Text = row.Cells(6).Value

            btnupdate.Enabled = True
            btndelete.Enabled = True
            Call load_Magazine_data()
            Call load_Member_data()
        Catch ex As Exception
        End Try
    End Sub

    Private Sub txtwt_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtwt.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar) Or e.KeyChar = ".")
        End If
    End Sub

    Private Sub cboDistrict_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboDistrict.SelectedIndexChanged
        Call fill_City()
    End Sub

    Private Sub cbocity_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbocity.SelectedIndexChanged
        Call fill_tahsil()
    End Sub
End Class
