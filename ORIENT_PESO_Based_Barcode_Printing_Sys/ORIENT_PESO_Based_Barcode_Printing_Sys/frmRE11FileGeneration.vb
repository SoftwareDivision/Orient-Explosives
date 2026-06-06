Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Public Class frmRE11FileGeneration
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Public Sub fill_CustName()
        Try
            Dim q As String = "select distinct cname from CustomerMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cbocustname.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cbocustname.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_CustContact_Name()
        Try
            Dim q As String = "select distinct cmd.name from Cust_Member_Details cmd,CustomerMaster cm where cmd.cid=cm.id and cm.cname='" & cbocustname.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboConPerson.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboConPerson.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_CustContact_Name_No()
        Try
            Dim q As String = "select distinct cmd.contactno from Cust_Member_Details cmd,CustomerMaster cm where cmd.name='" & cboConPerson.Text & "' and cmd.cid=cm.id and cm.cname='" & cbocustname.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                txtConno.Text = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_CustLic_No()
        Try
            Dim q As String = "select distinct cmd.license from Cust_Magazine_Details cmd,CustomerMaster cm where cmd.cid=cm.id and cm.cname='" & cbocustname.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            cboCustLicense.Items.Clear()
            While rd.Read
                cboCustLicense.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub clear()
        txtIndentNo.Text = "RE-11/" & Date.Now.Year & "/"
        txtBrandID.Text = ""
        txtclass.Text = ""
        txtConno.Text = ""
        txtdiv.Text = ""
        txtL1netwt.Text = ""
        txtL1unit.Text = ""
        txtreqUnit.Text = ""
        txtreqWt.Text = ""
        txtSizeCode.Text = ""
        cboBrandName.Text = ""
        cboConPerson.Text = ""
        cboCustLicense.Text = ""
        cbocustname.Text = ""
        cboPrdType.Text = ""
        cboProductSize.Text = ""
        cboptypecode.Text = ""
        txtprdid.Text = ""
    End Sub

    Private Sub btnClr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClr.Click
        Call clear()
        gbPrd.Enabled = False
    End Sub

    Public Sub clearP()
        cboBrandName.Text = ""
        cboPrdType.Text = ""
        cboProductSize.Text = ""
        txtBrandID.Text = ""
        txtprdid.Text = ""
        txtclass.Text = ""
        txtdiv.Text = ""
        txtL1netwt.Text = ""
        txtL1unit.Text = ""
        txtreqUnit.Text = ""
        txtreqWt.Text = ""
        txtSizeCode.Text = ""
        cboptypecode.Text = ""
        cboPrdType.Focus()
    End Sub

    Private Sub btnClrP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClrP.Click
        Call clearP()
    End Sub

    Private Sub cbocustname_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbocustname.SelectedIndexChanged
        If cbocustname.Text <> "" Then
            Call fill_CustContact_Name()
            Call fill_CustLic_No()
        End If
    End Sub

    Private Sub cboConPerson_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboConPerson.SelectedIndexChanged
        If cboConPerson.Text <> "" Then
            Call fill_CustContact_Name_No()
        End If
    End Sub

    Private Sub frmRE11FileGeneration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call fill_CustName()
        Call fill_PlantName()
    End Sub

    Public Sub fill_PlantName()
        Try
            Dim q As String = "select distinct pname from PlantMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboPrdType.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboPrdType.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_BrandName()
        Try
            Dim q As String = "select distinct bname from ProductMaster where ptype='" & cboPrdType.Text & "' and ptypecode='" & cboptypecode.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboBrandName.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboBrandName.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_BrandID()
        Try
            Dim q As String = "select distinct bid from BrandMaster where bname='" & cboBrandName.Text & "' and pname='" & cboPrdType.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                txtBrandID.Text = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_ProductSize()
        Try
            Dim q As String = "select distinct psize from ProductMaster where bid='" & txtBrandID.Text & "' and bname='" & cboBrandName.Text & "' and ptype='" & cboPrdType.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            cboProductSize.Items.Clear()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboProductSize.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_PrdDetails()
        Try
            Dim q As String = "select distinct psizecode,id,class,division,L1netwt,unit from ProductMaster where bid='" & txtBrandID.Text & "' and bname='" & cboBrandName.Text & "' and ptype='" & cboPrdType.Text & "' and psize='" & cboProductSize.Text.ToUpper.Trim & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                txtSizeCode.Text = rd.GetValue(0)
                txtprdid.Text = rd.GetValue(1)
                txtclass.Text = rd.GetValue(2)
                txtdiv.Text = rd.GetValue(3)
                txtL1netwt.Text = rd.GetValue(4)
                txtL1unit.Text = rd.GetValue(5)
                txtreqUnit.Text = rd.GetValue(5)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub cboPrdType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboPrdType.SelectedIndexChanged
        If cboPrdType.Text <> "" Then

            Try
                Dim q As String = "select distinct pcode from PlantMaster where pname='" & cboPrdType.Text & "'"
                Dim com = New SqlCommand(q, con)
                con.Open()
                Dim rd As SqlDataReader = com.ExecuteReader
                cboptypecode.Items.Clear()
                While rd.Read
                    cboptypecode.Items.Add(rd.GetValue(0))
                End While
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnaddP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddP.Click
        If cboBrandName.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And txtdiv.Text <> "" And txtL1netwt.Text <> "" And txtL1unit.Text <> "" And txtreqUnit.Text <> "" And txtreqWt.Text <> "" And txtprdid.Text <> "" And cboPrdType.Text <> "" And cboProductSize.Text <> "" And txtSizeCode.Text <> "" Then
            Try
                Dim rmd As Double = Convert.ToDouble(txtreqWt.Text) Mod Convert.ToDouble(txtL1netwt.Text)
                If rmd = 0.0 Then
                Else
                    MsgBox("Enter required qty. in multiples of L1-Net wt only!", MsgBoxStyle.Exclamation, "Info!")
                    txtreqWt.Focus()
                    Exit Sub
                End If
            Catch ex As Exception
                MsgBox(ex.Message)
                Exit Sub
            End Try

            Try
                Dim q As String = "insert into RE11Indent_Prd_Info values('" & txtIndentNo.Text & "','" & dtpIndentDt.Text & "'," & txtprdid.Text & ",'" & cboPrdType.Text & "','" & cboptypecode.Text & "','" & cboBrandName.Text & "','" & txtBrandID.Text & "','" & cboProductSize.Text & "','" & txtSizeCode.Text & "'," & txtclass.Text & "," & txtdiv.Text & "," & txtL1netwt.Text & ",'" & txtL1unit.Text & "'," & txtreqWt.Text & ",'" & txtreqUnit.Text & "'," & txtreqWt.Text & ",'" & txtreqUnit.Text & "','0',0,'" & txtreqUnit.Text & "')"
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()
                MsgBox("Product Added Successfully!", MsgBoxStyle.Information)
                Call clearP()
                Call load_Prddata()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Public Sub load_Prddata()
        Try
            con.Open()
            Dim sql As String = "select pid,ptype,bname,bid,psize,sizecode,class,div,L1netwt,unit,reqwt,requnit,ptypecode from RE11Indent_Prd_Info where indentno='" & txtIndentNo.Text & "'"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "RE11Indent_Prd_Info")
            dgvPrdDetails.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub dgvPrdDetails_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvPrdDetails.CellClick
        Try
            Dim row As DataGridViewRow = dgvPrdDetails.SelectedRows(0)
            txtprdid.Text = row.Cells(0).Value
            cboPrdType.Text = row.Cells(1).Value
            cboBrandName.Text = row.Cells(2).Value
            txtBrandID.Text = row.Cells(3).Value
            cboProductSize.Text = row.Cells(4).Value
            txtSizeCode.Text = row.Cells(5).Value
            txtclass.Text = row.Cells(6).Value
            txtdiv.Text = row.Cells(7).Value
            txtL1netwt.Text = row.Cells(8).Value
            txtL1unit.Text = row.Cells(9).Value
            txtreqWt.Text = row.Cells(10).Value
            txtreqUnit.Text = row.Cells(11).Value
            cboptypecode.Text = row.Cells(12).Value
            btnremP.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvPrdDetails_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvPrdDetails.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvPrdDetails.SelectedRows(0)
            txtprdid.Text = row.Cells(0).Value
            cboPrdType.Text = row.Cells(1).Value
            cboBrandName.Text = row.Cells(2).Value
            txtBrandID.Text = row.Cells(3).Value
            cboProductSize.Text = row.Cells(4).Value
            txtSizeCode.Text = row.Cells(5).Value
            txtclass.Text = row.Cells(6).Value
            txtdiv.Text = row.Cells(7).Value
            txtL1netwt.Text = row.Cells(8).Value
            txtL1unit.Text = row.Cells(9).Value
            txtreqWt.Text = row.Cells(10).Value
            txtreqUnit.Text = row.Cells(11).Value
            cboptypecode.Text = row.Cells(12).Value
            btnremP.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnremP_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnremP.Click
        If cboBrandName.Text <> "" And txtBrandID.Text <> "" And txtclass.Text <> "" And txtdiv.Text <> "" And txtL1netwt.Text <> "" And txtL1unit.Text <> "" And txtreqUnit.Text <> "" And txtreqWt.Text <> "" And txtprdid.Text <> "" And cboPrdType.Text <> "" And cboProductSize.Text <> "" And txtSizeCode.Text <> "" Then
            Try
                Dim q As String = "delete from RE11Indent_Prd_Info where indentno='" & txtIndentNo.Text & "' and pid=" & txtprdid.Text
                Dim com = New SqlCommand(q, con)
                con.Open()
                com.ExecuteNonQuery()
                con.Close()
                MsgBox("Product Deleted Successfully!", MsgBoxStyle.Information)
                Call clearP()
                Call load_Prddata()
                btnremP.Enabled = False
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnGenRE11_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnGenRE11.Click
        If dgvPrdDetails.RowCount > 0 Then
            If cboConPerson.Text <> "" And txtConno.Text <> "" And cbocustname.Text <> "" And txtIndentNo.Text <> "" And cboCustLicense.Text <> "" Then
                Dim PRES As Integer = 0
                Try
                    Dim q As String = "select * from RE11IndentInfo where indentno='" & txtIndentNo.Text & "'"
                    Dim com = New SqlCommand(q, con)
                    con.Open()
                    Dim r = com.ExecuteReader
                    If r.Read Then
                        PRES = 1
                    Else
                        PRES = 0
                    End If
                    con.Close()
                Catch ex As Exception
                    PRES = 0
                    con.Close()
                    Exit Sub
                End Try


                If PRES = 1 Then
                    MsgBox("RE-11 Indent: " & txtIndentNo.Text & " already generated!!", MsgBoxStyle.Exclamation, "Duplication")
                    Exit Sub
                Else
                    Try
                        Dim q As String = "insert into RE11IndentInfo values('" & txtIndentNo.Text & "','" & dtpIndentDt.Text & "','" & cbocustname.Text & "','" & cboConPerson.Text & "','" & txtConno.Text & "','" & cboCustLicense.Text & "','0','" & dtpIndentDt.Text.Substring(3, 2) & "','" & dtpIndentDt.Text.Substring(6, 4) & "','" & dtpPESORE11Dt.Text & "')"
                        Dim com = New SqlCommand(q, con)
                        con.Open()
                        com.ExecuteNonQuery()
                        con.Close()

                        MsgBox("RE-11 Entry Done Successfully!", MsgBoxStyle.Information, "Info!")
                        Call clear()
                        Call load_Prddata()
                        gbPrd.Enabled = False
                    Catch ex As Exception
                        con.Close()
                    End Try
                End If
            End If
        Else
            MsgBox("Add required product data!", MsgBoxStyle.Exclamation, "Info!")
        End If
    End Sub

    Private Sub txtIndentNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtIndentNo.KeyPress
        If txtIndentNo.Text <> "" And Convert.ToInt32(e.KeyChar) = 13 Then
            Try
                Dim q As String = "select * from RE11IndentInfo where indentno='" & txtIndentNo.Text & "'"
                Dim com = New SqlCommand(q, con)
                con.Open()
                Dim rd = com.ExecuteReader
                If rd.Read Then
                    MsgBox("RE-11 Indent No: " & txtIndentNo.Text & " shipment already generated!", MsgBoxStyle.Exclamation, "Duplication!")
                    Exit Sub
                Else
                    gbPrd.Enabled = True
                    Call load_Prddata()
                End If
                con.Close()
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub btnaddCust_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddCust.Click
        frmCustomerMaster.ShowDialog()
        cbocustname.Items.Clear()
        Call fill_CustName()
        cboCustLicense.Text = ""
        cboConPerson.Text = ""
        txtConno.Text = ""
    End Sub


    Private Sub txtreqWt_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtreqWt.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar))
            If e.KeyChar = "." Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub cboptypecode_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboptypecode.SelectedIndexChanged
        Call fill_BrandName()
    End Sub

    Private Sub cboBrandName_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboBrandName.SelectedIndexChanged
        If cboBrandName.Text <> "" Then
            Call fill_BrandID()
            Call fill_ProductSize()
        End If
    End Sub

    Private Sub cboProductSize_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboProductSize.SelectedIndexChanged
        If cboProductSize.Text <> "" Then
            Call fill_PrdDetails()
            txtreqWt.Focus()
        End If
    End Sub
End Class