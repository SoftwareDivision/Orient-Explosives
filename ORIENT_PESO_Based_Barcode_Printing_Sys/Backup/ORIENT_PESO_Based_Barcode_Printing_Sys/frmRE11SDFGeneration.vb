Imports System.Data.SqlServerCe
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration

Public Class frmRE11SDFGeneration
    Dim ConnStr As String = "DataSource=" + Application.StartupPath + "\\Orient_PESO.sdf;"
    Dim conCE As New SqlCeConnection(ConnStr)
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)

    Public Sub fill_CustName()
        Try
            Dim q As String = "select distinct custname from RE11IndentInfo where compFlag in('0','1')"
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

    Public Sub fill_IndentNo()
        Try
            Dim q As String = "select distinct indentno from RE11IndentInfo where custname='" & cbocustname.Text & "' and compFlag in ('0','1')"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboIndentNo.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboIndentNo.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub
    Dim bid, sizecode, indent, truck, remwt, l1netwt As String
    Public Sub load_Prddata()
        Try
            con.Open()
            Dim sql As String = "select bname,bid,psize,sizecode,L1netwt,unit,reqwt,requnit,remwt,remunit,loadwt,loadunit from RE11Indent_Prd_Info where indentno='" & cboIndentNo.Text & "' and remwt>0 and compFlag in('0','1')"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "RE11Indent_Prd_Info")
            dgvPrdDetails.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub
    Dim totScanQty As Integer = 0
    Private Sub btnSDFgen_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnSDFgen.Click
        If chkDD.Checked = False Then 'NORMAL DISPATCH
            If MsgBox("Do you want to Generate Loading sheet!", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then
                If cbocustname.Text = "" Or cboTransporter.Text = "" Or cboTruck.Text = "" Or txtTransTruckLic.Text = "" Or cboIndentNo.Text = "" Then
                    MsgBox("Don't left any blank fields!", MsgBoxStyle.Exclamation, "Data Entry Info!")
                    Exit Sub
                ElseIf Not dgvPrdDetails.RowCount > 0 Then
                    MsgBox("Load Product List which you want to load to truck!", MsgBoxStyle.Exclamation, "No product to load to Truck!")
                    Exit Sub
                Else
                    Dim SELPROD As Integer = 0
                    For i As Integer = 0 To dgvPrdDetails.RowCount - 1
                        If dgvPrdDetails.Item(0, i).Value = True Then
                            SELPROD = 1
                        End If
                    Next

                    If SELPROD = 0 Then
                        MsgBox("Select Product from list which you want to load!", MsgBoxStyle.Exclamation, "No product selected to load to Truck!")
                        Exit Sub
                    End If

                    Dim flag As Integer = 0
                    pgbDLD.Value += 10
                    For i As Integer = 0 To dgvPrdDetails.RowCount - 1
                        If dgvPrdDetails.Item(0, i).Value = True Then
                            If dgvPrdDetails.Item(11, i).Value.ToString = "0" Then
                                MsgBox("Loading wt should never be zero!", MsgBoxStyle.Exclamation, "INVALID QTY.!")
                                pgbDLD.Value = 0
                                Exit Sub
                            Else
                                Dim LWT As Double = (Convert.ToDouble(dgvPrdDetails.Item(11, i).Value))
                                Dim NETWT As Double = (Convert.ToDouble(dgvPrdDetails.Item(5, i).Value))
                                If (LWT Mod NETWT) > 0.0 Then
                                    MsgBox("Invalid Loading qty. : " & dgvPrdDetails.Item(11, i).Value.ToString & " Modify qty. and then try to generate loading sheet", MsgBoxStyle.Exclamation, "Invalid Loading Qty.")
                                    pgbDLD.Value = 0
                                    Exit Sub
                                Else
                                    Try
                                        totScanQty = (Convert.ToDouble(dgvPrdDetails.Item(11, i).Value) / (Convert.ToDouble(dgvPrdDetails.Item(5, i).Value)))
                                        Dim q As String = "insert into RE11 values('" & cboTruck.Text & "','" & cboIndentNo.Text & "','" & dgvPrdDetails.Item(1, i).Value & "','" & dgvPrdDetails.Item(2, i).Value & "','" & dgvPrdDetails.Item(3, i).Value & "','" & dgvPrdDetails.Item(4, i).Value & "'," & totScanQty & ",'0','0')"
                                        Dim com As SqlCeCommand = New SqlCeCommand(q, conCE)
                                        conCE.Open()
                                        pgbDLD.Value = 50
                                        com.ExecuteNonQuery()
                                        conCE.Close()
                                        flag = 1
                                    Catch ex As Exception
                                        conCE.Close()
                                        Exit Sub
                                    End Try
                                End If
                            End If
                        End If
                    Next

                    If flag = 1 Then
                        MsgBox("Loading Sheet Generated and ready to upload to HHT for Dispatch!", MsgBoxStyle.Information, "Info!")
                        pgbDLD.Value = 100
                        If MsgBox("Do you want to Generate Loading sheet More for Indent:" & cboIndentNo.Text, MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then
                            Call load_Prddata()
                            pgbDLD.Value = 0
                        Else
                            pgbDLD.Value = 0
                            Call clear()
                            Call load_Prddata()
                        End If
                    End If
                End If
            End If
        Else 'DIRECT DISPATCH
            If MsgBox("Do you want to Generate Loading sheet for Direct Dispatch!", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then
                If cbocustname.Text = "" Or cboTransporter.Text = "" Or cboTruck.Text = "" Or txtTransTruckLic.Text = "" Or cboIndentNo.Text = "" Then
                    MsgBox("Don't left any blank fields!", MsgBoxStyle.Exclamation, "Data Entry Info!")
                    Exit Sub
                ElseIf Not dgvPrdDetails.RowCount > 0 Then
                    MsgBox("Load Product List which you want to load to truck!", MsgBoxStyle.Exclamation, "No product to load to Truck!")
                    Exit Sub
                Else
                    Dim SELPROD As Integer = 0
                    For i As Integer = 0 To dgvPrdDetails.RowCount - 1
                        If dgvPrdDetails.Item(0, i).Value = True Then
                            SELPROD = 1
                        End If
                    Next

                    If SELPROD = 0 Then
                        MsgBox("Select Product from list which you want to load!", MsgBoxStyle.Exclamation, "No product selected to load to Truck!")
                        Exit Sub
                    End If

                    Dim flag As Integer = 0
                    pgbDLD.Value += 10
                    For i As Integer = 0 To dgvPrdDetails.RowCount - 1
                        If dgvPrdDetails.Item(0, i).Value = True Then
                            If dgvPrdDetails.Item(11, i).Value.ToString = "0" Then
                                MsgBox("Loading wt should never be zero!", MsgBoxStyle.Exclamation, "INVALID QTY.!")
                                pgbDLD.Value = 0
                                Exit Sub
                            Else
                                Dim LWT As Double = (Convert.ToDouble(dgvPrdDetails.Item(11, i).Value))
                                Dim NETWT As Double = (Convert.ToDouble(dgvPrdDetails.Item(5, i).Value))
                                If (LWT Mod NETWT) > 0.0 Then
                                    MsgBox("Invalid Loading qty. : " & dgvPrdDetails.Item(11, i).Value.ToString & " Modify qty. and then try to generate loading sheet", MsgBoxStyle.Exclamation, "Invalid Loading Qty.")
                                    pgbDLD.Value = 0
                                    Exit Sub
                                Else
                                    Try
                                        totScanQty = (Convert.ToDouble(dgvPrdDetails.Item(11, i).Value) / (Convert.ToDouble(dgvPrdDetails.Item(5, i).Value)))
                                        Dim q As String = "insert into DD11 values('" & cboTruck.Text & "','" & cboIndentNo.Text & "','" & dgvPrdDetails.Item(1, i).Value & "','" & dgvPrdDetails.Item(2, i).Value & "','" & dgvPrdDetails.Item(3, i).Value & "','" & dgvPrdDetails.Item(4, i).Value & "'," & totScanQty & ",'0','0')"
                                        Dim com As SqlCeCommand = New SqlCeCommand(q, conCE)
                                        conCE.Open()
                                        pgbDLD.Value = 50
                                        com.ExecuteNonQuery()
                                        conCE.Close()
                                        flag = 1
                                    Catch ex As Exception
                                        conCE.Close()
                                        Exit Sub
                                    End Try
                                End If
                            End If
                        End If
                    Next

                    If flag = 1 Then
                        pgbDLD.Value = 100
                        MsgBox("Loading Sheet Generated and ready to upload to HHT for Dispatch!", MsgBoxStyle.Information, "Info!")
                        pgbDLD.Value = 0
                        Call clear()
                        Call load_Prddata()
                    End If
                End If
            End If
        End If
    End Sub

    Private Sub cbocustname_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cbocustname.SelectedIndexChanged
        If cbocustname.Text <> "" Then
            Call fill_IndentNo()
        End If
    End Sub

    Public Sub clear()
        cbocustname.Text = ""
        cboIndentNo.Text = ""
        cboTransporter.Text = ""
        cboTruck.Text = ""
        txtTransTruckLic.Text = ""
        txtloadqty.Text = "0"
        Call load_Prddata()
        cbocustname.Focus()
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
    End Sub

    Private Sub cboIndentNo_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboIndentNo.SelectedIndexChanged
        If cboIndentNo.Text <> "" Then
            load_Prddata()
        End If
    End Sub

    Public Sub fill_TransportName()
        Try
            Dim q As String = "select distinct tname from TransportMaster"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboTransporter.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboTransporter.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_Transport_Truck()
        Try
            Dim q As String = "select distinct tvd.vehicleno from Trans_Vehicle_Details tvd,TransportMaster tm where tvd.tid=tm.id and tm.tname='" & cboTransporter.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            cboTruck.Items.Clear()
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            While rd.Read
                cboTruck.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Public Sub fill_Transport_Truck_LicValidity()
        Try
            Dim q As String = "select distinct tvd.licno,tvd.validitydt from Trans_Vehicle_Details tvd,TransportMaster tm where tvd.vehicleno='" & cboTruck.Text & "' and tvd.tid=tm.id and tm.tname='" & cboTransporter.Text & "'"
            Dim com As SqlCommand = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                txtTransTruckLic.Text = rd.GetValue(0)
                dtpvalidity.Text = rd.GetValue(1)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub frmRE11SDFGeneration_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call fill_TransportName()
        Call fill_CustName()
    End Sub

    Private Sub dgvPrdDetails_CellClick(ByVal sender As Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvPrdDetails.CellClick
        Try
            Dim row As DataGridViewRow = dgvPrdDetails.SelectedRows(0)
            txtloadqty.Text = row.Cells(11).Value
            bid = row.Cells(2).Value
            sizecode = row.Cells(4).Value
            l1netwt = row.Cells(5).Value
            remwt = row.Cells(9).Value
            indent = cboIndentNo.Text
            btnmodify.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub dgvPrdDetails_CellContentClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.DataGridViewCellEventArgs) Handles dgvPrdDetails.CellContentClick
        Try
            Dim row As DataGridViewRow = dgvPrdDetails.SelectedRows(0)
            txtloadqty.Text = row.Cells(11).Value
            bid = row.Cells(2).Value
            sizecode = row.Cells(4).Value
            l1netwt = row.Cells(5).Value
            remwt = row.Cells(9).Value
            indent = cboIndentNo.Text
            btnmodify.Enabled = True
        Catch ex As Exception

        End Try
    End Sub

    Private Sub btnmodify_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnmodify.Click
        Try
            If Convert.ToDouble(txtloadqty.Text) = 0.0 Then
                MsgBox("Loading Qty. should never be zero!", MsgBoxStyle.Exclamation, "INVALID QTY.")
                Exit Sub
            ElseIf Convert.ToDouble(txtloadqty.Text) > Convert.ToDouble(remwt) Then
                MsgBox("Loading Qty. exceeds the remaining qty. for Indent", MsgBoxStyle.Exclamation, "EXCEED QTY.")
                Exit Sub
            ElseIf (Convert.ToDouble(txtloadqty.Text) Mod Convert.ToDouble(l1netwt)) <> 0.0 Then
                MsgBox("Loading Qty. must be in multiples of L1-Net wt.", MsgBoxStyle.Exclamation, "INVALID QTY.")
                Exit Sub
            Else
                Try
                    Dim q As String = "update RE11Indent_Prd_Info set loadwt=" & txtloadqty.Text & " where indentno='" & indent & "' and bid='" & bid & "' and sizecode='" & sizecode & "'"
                    Dim com = New SqlCommand(q, con)
                    con.Open()
                    com.ExecuteNonQuery()
                    con.Close()
                    MsgBox("Loading Qty. updated successfully!", MsgBoxStyle.Information, "Loading Qty. Modification")
                    Call load_Prddata()
                    txtloadqty.Text = ""
                    btnmodify.Enabled = False
                Catch ex As Exception
                    con.Close()
                End Try
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub txtloadqty_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtloadqty.KeyPress
        If e.KeyChar <> ControlChars.Back Then
            e.Handled = Not (Char.IsDigit(e.KeyChar))
            If e.KeyChar = "." Then
                e.Handled = False
            End If
        End If
    End Sub

    Private Sub cboTransporter_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboTransporter.SelectedIndexChanged
        fill_Transport_Truck()
    End Sub

    Private Sub cboTruck_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cboTruck.SelectedIndexChanged
        fill_Transport_Truck_LicValidity()
    End Sub

    Private Sub btnresetLDsheet_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnresetLDsheet.Click
        Try
            Dim q As String = "delete from RE11"
            Dim com = New SqlCeCommand(q, conCE)
            conCE.Open()
            com.ExecuteNonQuery()
            conCE.Close()
        Catch ex As Exception
            conCE.Close()
            Exit Sub
        End Try
        Try
            Dim q As String = "delete from RE11Trans"
            Dim com = New SqlCeCommand(q, conCE)
            conCE.Open()
            com.ExecuteNonQuery()
            conCE.Close()
        Catch ex As Exception
            conCE.Close()
            Exit Sub
        End Try
        Try
            Dim q As String = "delete from DD11"
            Dim com = New SqlCeCommand(q, conCE)
            conCE.Open()
            com.ExecuteNonQuery()
            conCE.Close()
        Catch ex As Exception
            conCE.Close()
            Exit Sub
        End Try
        Try
            Dim q As String = "delete from DDTrans"
            Dim com = New SqlCeCommand(q, conCE)
            conCE.Open()
            com.ExecuteNonQuery()
            conCE.Close()
        Catch ex As Exception
            conCE.Close()
            Exit Sub
        End Try
        MsgBox("Loading Sheet Reset & Formatted Successfully!", MsgBoxStyle.Information, "Format Loading Sheet!")
    End Sub

    Private Sub btnstock_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnstock.Click
        frmStorageReportUtility.Show()
    End Sub

    Private Sub btnaddTrans_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnaddTrans.Click
        frmTransportMaster.ShowDialog()
        Call fill_TransportName()
        cboTruck.Text = ""
    End Sub
End Class