Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration

Public Class frmL1L2L3Map

    Dim app As New AppSettingsReader()
    Dim conStr2 As String = app.GetValue("con", GetType(String))
    Dim conStr As String = app.GetValue("con1", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con3 As SqlConnection = New SqlConnection(conStr2)


    Public Sub clear()
        cboBrandName.Text = ""
        cboProductSize.Text = ""
        txtBrandID.Text = ""
        txtL1BarCode.Text = ""
        txtL2barcode.Text = ""
        txtnoofL2.Text = ""
        txtnoofL3perL1.Text = ""
        txtnoL3perL2.Text = ""
        txtSizeCode.Text = ""
    End Sub

    Private Sub btnclr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnclr.Click
        Call clear()
    End Sub

    Public Sub load_data()
        Try
            con.Open()
            Dim sql As String = "select L1,L2 from Scanned_L2L3_MapData where L1='" & txtL1BarCode.Text & "'"
            Dim adp As New SqlDataAdapter(sql, con)
            Dim ds As New DataSet
            adp.Fill(ds, "L1L2L3Map")
            dgvData.DataSource = ds.Tables(0)
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try

        If dgvData.RowCount = 4 Then
            Call btnMapL1L2L3_Click(Nothing, Nothing)
            txtL1BarCode.Focus()
        End If

    End Sub

    Private Sub txtL1BarCode_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtL1BarCode.KeyPress
        If txtL1BarCode.Text <> "" Then
            If Convert.ToInt32(e.KeyChar) = 13 Then
                Try
                    Dim qi = "select * from L2BarcodeGeneration where L1Barcode='" & txtL1BarCode.Text & "'"
                    Dim cs = New SqlCommand(qi, con)
                    con.Open()
                    Dim rr = cs.ExecuteReader
                    If rr.Read Then
                        MsgBox("L1 barcode already mapped with L2 and L3 barcodes!", MsgBoxStyle.Exclamation)
                        txtL1BarCode.Focus()
                        con.Close()
                        Exit Sub
                    End If
                    con.Close()
                Catch ex As Exception
                    con.Close()
                End Try

                Try
                    Dim q = "select bname,bID,pSize,psizeCode,noofL2,noofL3perL2 from ProductMaster where bid='" & txtL1BarCode.Text.Substring(12, 4) & "' and psizecode='" & txtL1BarCode.Text.Substring(16, 3) & "'"
                    Dim com = New SqlCommand(q, con)
                    con.Open()
                    Dim rr = com.ExecuteReader
                    If rr.Read Then
                        cboBrandName.Text = rr.GetValue(0)
                        txtBrandID.Text = rr.GetValue(1)
                        cboProductSize.Text = rr.GetValue(2)
                        txtSizeCode.Text = rr.GetValue(3)
                        txtnoofL2.Text = rr.GetValue(4)
                        txtnoL3perL2.Text = rr.GetValue(5)
                        txtnoofL3perL1.Text = Convert.ToInt32(txtnoL3perL2.Text) * Convert.ToInt32(txtnoofL2.Text)
                        txtL2barcode.Focus()
                    End If
                    con.Close()
                    Call load_data()
                Catch ex As Exception
                    con.Close()
                End Try

            End If
        End If
    End Sub

    Private Sub txtL2barcode_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtL2barcode.KeyPress

        If Convert.ToInt32(e.KeyChar) = 13 And txtL2barcode.Text <> "" Then
            If Convert.ToInt32(txtnoofL2.Text) = dgvData.RowCount Then
                MsgBox("Required number of L2 barcodes already scanned for L1 box!!", MsgBoxStyle.Exclamation)
                Exit Sub
            End If
            If txtL2barcode.Text.Length = 20 Then
                If txtL1BarCode.Text.Substring(19, 2) = txtL2barcode.Text.Substring(5, 2) Then
                Else
                    MsgBox("Plant Code Invalid in L2 barcode!", MsgBoxStyle.Exclamation, "Invalid L2 Barcode!")
                    txtL2barcode.Focus()
                    Exit Sub
                End If
                Dim L1bar As String = ""
                Dim cflag As Integer = 0
                Try
                    Dim q = "select L1barcode from L2BarcodeGeneration where L2barcode='" & txtL2barcode.Text & "'"
                    Dim com = New SqlCommand(q, con)
                    con.Open()
                    Dim rd = com.ExecuteReader()
                    If rd.Read Then
                        L1bar = rd.GetValue(0).ToString.Trim
                        If L1bar.Trim = "-" Then
                            If dgvData.RowCount > 0 Then
                                For p As Integer = 0 To dgvData.RowCount - 1
                                    If dgvData.Item(2, p).Value = txtL2barcode.Text Then
                                        MsgBox("L2 barcode already scanned in below list!", MsgBoxStyle.Exclamation)
                                        con.Close()
                                        Exit Sub
                                    End If
                                Next
                                cflag = 1
                            Else
                                cflag = 1
                            End If
                        Else
                            cflag = 0
                            MsgBox("Scanned L2 barcode already mapped wih another L1 barcode: " & L1bar, MsgBoxStyle.Exclamation)
                            con.Close()
                            con1.Close()
                            Exit Sub
                        End If
                    Else
                        cflag = 0
                    End If
                    con.Close()
                Catch ex As Exception
                    con.Close()
                    con1.Close()
                    Exit Sub
                End Try


                Try
                    Dim q = "select L1 from Scanned_L2L3_MapData where L2='" & txtL2barcode.Text & "'"
                    Dim com = New SqlCommand(q, con)
                    con.Open()
                    Dim rd = com.ExecuteReader()
                    If rd.Read Then
                        'MsgBox("entry found in production for scanned L2 barcode", MsgBoxStyle.Exclamation)
                        con.Close()
                        txtL2barcode.Text = ""
                        txtL2barcode.Focus()
                        Exit Sub
                    Else
                        cflag = 1
                    End If
                    con.Close()
                Catch ex As Exception
                    con.Close()
                    con1.Close()
                    Exit Sub
                End Try



                If cflag = 1 Then
                    If Convert.ToInt32(txtnoofL2.Text) >= dgvData.RowCount Then
                        Try
                            Dim q = "select L2 from BarcodeData where L2='" & txtL2barcode.Text & "' and L1='-'"
                            Dim com = New SqlCommand(q, con)
                            con.Open()
                            Dim rd = com.ExecuteReader()
                            If rd.Read Then
                                Try
                                    Dim qs = "insert into Scanned_L2L3_MapData values('" & txtL2barcode.Text & "','" & txtL1BarCode.Text & "')"
                                    Dim cms = New SqlCommand(qs, con1)
                                    con1.Open()
                                    cms.ExecuteNonQuery()
                                    con1.Close()
                                    'MsgBox("L2 barcode added to mapping list with L1: " & txtL1BarCode.Text, MsgBoxStyle.Information)
                                    txtL2barcode.Text = ""
                                    txtL2barcode.Focus()
                                Catch ex As Exception
                                    con1.Close()
                                    Exit Sub
                                End Try
                            End If
                            con.Close()
                            Call load_data()
                        Catch ex As Exception
                            con.Close()
                            con1.Close()
                            Exit Sub
                        End Try
                    Else
                        cflag = 0
                        MsgBox("No. of L2 units per L1 box not matched with actual L2 qty.", MsgBoxStyle.Exclamation)
                        con.Close()
                        con1.Close()
                        Exit Sub
                    End If
                Else
                    MsgBox("No entry found in production for scanned L2 barcode", MsgBoxStyle.Exclamation)
                    txtL2barcode.Text = ""
                    txtL2barcode.Focus()
                    Exit Sub
                End If
            Else
                MsgBox("Invalid L2 barcode!", MsgBoxStyle.Exclamation, "Barcode Length Mismatch!")
                txtL2barcode.Text = ""
                txtL2barcode.Focus()
            End If

        End If
    End Sub

    Private Sub btnMapL1L2L3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnMapL1L2L3.Click
        'If MsgBox("Are you Sure? Do you want to map L2-L3 barcodes with L1!", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.No Then
        '    Exit Sub
        'Else
        If Convert.ToInt32(txtnoofL2.Text) = dgvData.RowCount Then

            If txtL1BarCode.Text.Length = 27 And dgvData.RowCount > 0 Then
                If dgvData.RowCount = Convert.ToInt32(txtnoofL2.Text) Then
                    Dim flag As Integer = 0
                    Try
                        Dim q = "select * from L2BarcodeGeneration where L1Barcode='" & txtL1BarCode.Text & "'"
                        Dim com = New SqlCommand(q, con)
                        con.Open()
                        Dim rd = com.ExecuteReader
                        If rd.Read Then
                            flag = 1
                        Else
                            flag = 0
                        End If
                        con.Close()
                    Catch ex As Exception
                        con.Close()
                        Exit Sub
                    End Try

                    Try
                        Dim q = "select * from BarcodeData where L1='" & txtL1BarCode.Text & "'"
                        Dim com = New SqlCommand(q, con)
                        con.Open()
                        Dim rd = com.ExecuteReader
                        If rd.Read Then
                            flag = 1
                        Else
                            flag = 0
                        End If
                        con.Close()
                    Catch ex As Exception
                        con.Close()
                        Exit Sub
                    End Try


                    If flag = 1 Then
                        MsgBox("L1 barcode : " & txtL1BarCode.Text & " already mapped!", MsgBoxStyle.Exclamation, "Duplicate Barcode scanned!")
                        txtL1BarCode.Focus()
                    Else
step1:                  'MAP
                        Dim MFLAG As Integer = 0
                        For j As Integer = 0 To dgvData.RowCount - 1
                            Try
                                Dim q = "update BarcodeData set L1='" & txtL1BarCode.Text & "' where L2='" & dgvData.Item(2, j).Value.ToString() & "'"
                                Dim com = New SqlCommand(q, con)
                                con.Open()
                                com.CommandTimeout = 0
                                com.ExecuteNonQuery()
                                con.Close()

                                q = "update L2BarcodeGeneration set L1Barcode='" & txtL1BarCode.Text & "' where L2Barcode='" & dgvData.Item(2, j).Value.ToString() & "'"
                                com = New SqlCommand(q, con)
                                con.Open()
                                com.CommandTimeout = 0
                                com.ExecuteNonQuery()
                                con.Close()

                                q = "update L3BarcodeGeneration set L1Barcode='" & txtL1BarCode.Text & "' where L2Barcode='" & dgvData.Item(2, j).Value.ToString() & "'"
                                com = New SqlCommand(q, con)
                                con.Open()
                                com.CommandTimeout = 0
                                com.ExecuteNonQuery()
                                con.Close()

                                q = "delete from Scanned_L2L3_MapData where L2='" & dgvData.Item(2, j).Value.ToString() & "'"
                                com = New SqlCommand(q, con)
                                con.Open()
                                com.ExecuteNonQuery()
                                con.Close()

                                'q = "update L1barcodeGeneration set checkflag='1' where L1barcode='" & txtL1BarCode.Text & "'"
                                'com = New SqlCommand(q, con)
                                'con.Open()
                                'com.ExecuteNonQuery()
                                'con.Close()

                                MFLAG = 1
                            Catch ex As Exception
                                con.Close()
                                MFLAG = 0
                            End Try
                        Next

                        Try
                            Dim q = "select count(L2Barcode) as cn from L2barcodeGeneration where L1barcode='" & txtL1BarCode.Text & "'"
                            Dim com = New SqlCommand(q, con)
                            con.Open()
                            Dim rd = com.ExecuteReader
                            If rd.Read Then
                                If Convert.ToInt32(txtnoofL2.Text) = Convert.ToInt32(rd.GetValue(0)) Then

                                Else
                                    GoTo step1
                                End If
                            Else
                                'flag = 0
                            End If
                            con.Close()
                        Catch ex As Exception
                            con.Close()
                            Exit Sub
                        End Try

                        If MFLAG = 1 Then
                            'MsgBox("L1 barcode: " & txtL1BarCode.Text & " mapped to L2 and L3 barcodes!", MsgBoxStyle.Information)
                            Call clear()
                            Call load_data()
                        End If
                    End If
                Else
                    MsgBox("No. of scanned L2 qty. not matched as per L1 box qty.!", MsgBoxStyle.Exclamation, "L2 qty not matched!")
                    Exit Sub
                End If
            Else
                MsgBox("Invalid L1 Barcode!", MsgBoxStyle.Exclamation, "Barcode Length Mismatch!")
                txtL1BarCode.Text = ""
                txtL1BarCode.Focus()
            End If

        Else

            MsgBox("Required number of L2 barcodes already scanned for L1 box!!", MsgBoxStyle.Exclamation)
            Exit Sub
        End If


        'End If

    End Sub

    Private Sub frmL1L2L3Map_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call clear()
        Call load_data()
    End Sub

    Private Sub btndel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btndel.Click
        If dgvData.RowCount > 0 Then
            For i As Integer = 0 To dgvData.RowCount - 1
                If dgvData.Item(0, i).Value = True Then
                    Try
                        Dim q = "delete from Scanned_L2L3_MapData WHERE L2='" & dgvData.Item(2, i).Value.ToString.Trim & "'"
                        Dim cmd = New SqlCommand(q, con)
                        con.Open()
                        cmd.ExecuteNonQuery()
                        con.Close()
                    Catch ex As Exception
                        con.Open()
                    End Try
                End If
            Next

            Call load_data()
        End If
    End Sub



    Private Sub txtL1BarCode_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtL1BarCode.TextChanged

    End Sub




End Class