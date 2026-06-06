Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Public Class frmAddUser
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim master, bprint, breprint, store, dispatch, search, admin, reports, actFlag As String

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select * from UserManagement order by uid"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "UserManagement")
            dgvUser.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_desg()
        Try
            Dim q As String = "select distinct desg from DesignationMaster"
            Dim com = New SqlCommand(q, con)
            con.Open()
            cmbDesign.Items.Clear()
            Dim rd = com.ExecuteReader
            While rd.Read
                cmbDesign.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub genID()
        Dim id As Integer = 0
        Try
            Dim q As String = "select max(uid) from UserManagement"
            Dim com = New SqlCommand(q, con)
            con.Open()
            Dim rd = com.ExecuteReader
            If rd.Read Then
                id = rd.GetValue(0)
                id += 1
            End If
            con.Close()
        Catch ex As Exception
            id = 1
            con.Close()
        End Try
        txtid.Text = id.ToString
    End Sub

    Public Sub clear()
        txtpwd.Text = ""
        txtuname.Text = ""
        cmbDesign.Text = ""
        chkactusr.Checked = False
        chkadmin.Checked = False
        chkBP.Checked = False
        chkBR.Checked = False
        chkDispatch.Checked = False
        chkMaster.Checked = False
        chkreports.Checked = False
        chkSrch.Checked = False
        chkStorage.Checked = False
    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If txtpwd.Text <> "" And txtuname.Text <> "" And txtid.Text <> "" And cmbDesign.Text <> "" Then
            Try
                Dim q As String = "delete from UserManagement where uid=" & txtid.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("User Deleted Successfully!", MsgBoxStyle.Information, "Admin")
                Call clear()
                Call load_data()
                btnupd.Enabled = False
                btnDelete.Enabled = False
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
        Call load_data()
    End Sub

    Private Sub btnrefresh_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnrefresh.Click
        Call clear()
        Call load_data()
    End Sub

    Private Sub frmAddUser_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_desg()
        Call clear()
        Call load_data()
    End Sub

    Private Sub chkMaster_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkMaster.CheckedChanged
        If chkMaster.Checked = True Then
            master = "1"
        Else
            master = "0"
        End If
    End Sub

    Private Sub chkBP_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkBP.CheckedChanged
        If chkBP.Checked = True Then
            bprint = "1"
        Else
            bprint = "0"
        End If
    End Sub

    Private Sub chkBR_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkBR.CheckedChanged
        If chkBR.Checked = True Then
            breprint = "1"
        Else
            breprint = "0"
        End If
    End Sub

    Private Sub chkStorage_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkStorage.CheckedChanged
        If chkStorage.Checked = True Then
            store = "1"
        Else
            store = "0"
        End If
    End Sub

    Private Sub chkDispatch_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkDispatch.CheckedChanged
        If chkDispatch.Checked = True Then
            dispatch = "1"
        Else
            dispatch = "0"
        End If
    End Sub

    Private Sub chkSrch_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkSrch.CheckedChanged
        If chkSrch.Checked = True Then
            search = "1"
        Else
            search = "0"
        End If
    End Sub

    Private Sub chkadmin_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkadmin.CheckedChanged
        If chkadmin.Checked = True Then
            admin = "1"
        Else
            admin = "0"
        End If
    End Sub

    Private Sub chkreports_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkreports.CheckedChanged
        If chkreports.Checked = True Then
            reports = "1"
        Else
            reports = "0"
        End If
    End Sub

    Private Sub chkactusr_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkactusr.CheckedChanged
        If chkactusr.Checked = True Then
            actFlag = "1"
        Else
            actFlag = "0"
        End If
    End Sub

    Private Sub btnSave_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Call genID()
        If cmbDesign.Text <> "" And txtid.Text <> "" And txtpwd.Text <> "" And txtuname.Text <> "" Then
            Try
                Dim q As String = "insert into UserManagement values(" & txtid.Text & ",'" & cmbDesign.Text & "','" & txtuname.Text & "','" & txtpwd.Text & "','" & master & "','" & bprint & "','" & breprint & "','" & store & "','" & dispatch & "','" & search & "','" & reports & "','" & admin & "','" & actFlag & "')"
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()

                MsgBox("User Added Successfully!", MsgBoxStyle.Information, "Admin")
                Call clear()
                Call load_data()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnupd_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnupd.Click
        Try
            Dim q As String = "update UserManagement set uname='" & txtuname.Text & "',pwd='" & txtpwd.Text & "',udesg='" & cmbDesign.Text & "',master='" & master & "',bprint='" & bprint & "',breprint='" & breprint & "',store='" & store & "',dispatch='" & dispatch & "',search='" & search & "',reports='" & reports & "',admin='" & admin & "',actFlag='" & actFlag & "' where uid=" & txtid.Text
            Dim com = New SqlCommand(q, con)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            MsgBox("User Updated Successfully!", MsgBoxStyle.Information, "Admin")
            Call clear()
            Call load_data()
            btnupd.Enabled = False
            btnDelete.Enabled = False
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub dgvUser_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvUser.CellClick
        Try
            Dim row As DataGridViewRow = dgvUser.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cmbDesign.Text = row.Cells(1).Value
            txtuname.Text = row.Cells(2).Value
            txtpwd.Text = row.Cells(3).Value
            chkMaster.Checked = row.Cells(4).Value
            chkBP.Checked = row.Cells(5).Value
            chkBR.Checked = row.Cells(6).Value
            chkStorage.Checked = row.Cells(7).Value
            chkDispatch.Checked = row.Cells(8).Value
            chkSrch.Checked = row.Cells(9).Value
            chkreports.Checked = row.Cells(10).Value
            chkadmin.Checked = row.Cells(11).Value
            chkactusr.Checked = row.Cells(12).Value
            btnupd.Enabled = True
            btnDelete.Enabled = True
        Catch ex As Exception
        End Try
    End Sub

    Private Sub dgvUser_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvUser.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvUser.SelectedRows(0)
            txtid.Text = row.Cells(0).Value
            cmbDesign.Text = row.Cells(1).Value
            txtuname.Text = row.Cells(2).Value
            txtpwd.Text = row.Cells(3).Value
            chkMaster.Checked = row.Cells(4).Value
            chkBP.Checked = row.Cells(5).Value
            chkBR.Checked = row.Cells(6).Value
            chkStorage.Checked = row.Cells(7).Value
            chkDispatch.Checked = row.Cells(8).Value
            chkSrch.Checked = row.Cells(9).Value
            chkreports.Checked = row.Cells(10).Value
            chkadmin.Checked = row.Cells(11).Value
            chkactusr.Checked = row.Cells(12).Value
            btnupd.Enabled = True
            btnDelete.Enabled = True
        Catch ex As Exception
        End Try
    End Sub
End Class