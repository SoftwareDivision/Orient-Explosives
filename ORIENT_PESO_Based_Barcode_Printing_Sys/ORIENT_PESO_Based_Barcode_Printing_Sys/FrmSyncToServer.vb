Imports System.Data.SqlClient
Imports System.Configuration

Public Class FrmSyncToServer

    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con2", GetType(String))
    Dim conStr1 As String = app.GetValue("con", GetType(String))

    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr1)

    Private Sub btnsync_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnsync.Click

        btnsync.Enabled = False

        Dim table As New DataTable

        Try
            Dim q As String = "select L1barcode,srno,country,countryCode,mfgname,mfgloc,mfgcode,plantname,pcode,mcode,shift,brandname,brandID,productSize,psizeCode,sdcat,unnoclass,mfgDt,quarter,mfgTime,month,GenYear,L1Netwt,L1Netunit,noofL2,noofL3,checkflag from L1BarcodeGeneration where checkflag='1' and mfgdt='" & DateTimePicker1.Text.Trim & "' "
            Dim com As SqlCommand = New SqlCommand(q, con1)
            con1.Open()
            com.CommandTimeout = 0
            Dim sda As New SqlDataAdapter(com)
            sda.Fill(table)
            con1.Close()
        Catch ex As Exception
            MsgBox(ex.Message)

            con1.Close()
        End Try

        'L1barcode insertion to central server'
        Try
            Dim q As String = "InsertSLURRYL1barcode"
            Dim com As SqlCommand = New SqlCommand(q, con)
            com.CommandType = CommandType.StoredProcedure
            com.CommandTimeout = 0
            com.Parameters.AddWithValue("@tblL1barcode", table)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()
        Catch ex As Exception
            MsgBox("L1barcode" & ex.Message)
            con.Close()
        End Try

        table.Reset()

        Try
            Dim q As String = "select * from L2BarcodeGeneration where L1barcode in(Select L1barcode from L1barcodeGeneration where checkflag='1' and mfgdt='" & DateTimePicker1.Text.Trim & "')"
            Dim com As SqlCommand = New SqlCommand(q, con1)
            con1.Open()
            com.CommandTimeout = 0
            Dim sda As New SqlDataAdapter(com)
            sda.Fill(table)
            con1.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con1.Close()
        End Try

        'l2barcode insertion to central server'

        Try
            Dim q As String = "InsertSLURRYL2Barcode"
            Dim com As SqlCommand = New SqlCommand(q, con)
            com.CommandType = CommandType.StoredProcedure
            com.CommandTimeout = 0
            com.Parameters.AddWithValue("@tblL2barcode", table)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()
        Catch ex As Exception
            MsgBox("L2barcode" & ex.Message)
            con.Close()
        End Try

        table.Reset()

        Try
            Dim q As String = "select L3barcode,srno,country,countryCode,mfgname,mfgloc,mfgcode,plantname,pcode,mcode,shift,brandname,brandID,productSize,psizeCode,sdcat,unnoclass,mfgDt,quarter,mfgTime,month,GenYear,L1barcode,L2barcode from L3BarcodeGeneration where L1barcode in(select L1barcode from L1barcodeGeneration where checkflag='1' and mfgdt='" & DateTimePicker1.Text.Trim & "' )"
            Dim com As SqlCommand = New SqlCommand(q, con1)
            con1.Open()
            com.CommandTimeout = 0
            Dim sda As New SqlDataAdapter(com)
            sda.Fill(table)
            con1.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con1.Close()
        End Try

        'l3barcode insertion to central server'

        Try
            Dim q As String = "InsertSLURRYL3Barcode"
            Dim com As SqlCommand = New SqlCommand(q, con)
            com.CommandType = CommandType.StoredProcedure
            com.CommandTimeout = 0
            com.Parameters.AddWithValue("@tblL3barcode", table)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()
        Catch ex As Exception
            MsgBox("L3barcode" & ex.Message)
            con.Close()
        End Try

        'insert into backup table local server'
        table.Reset()

        Try
            Dim q As String = "select distinct * from BarcodeData where L1 in(select l1barcode from L1barcodeGeneration where checkflag='1' and mfgdt='" & DateTimePicker1.Text.Trim & "') "
            Dim com As SqlCommand = New SqlCommand(q, con1)
            con1.Open()
            com.CommandTimeout = 0
            Dim sda As New SqlDataAdapter(com)
            sda.Fill(table)
            con1.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con1.Close()
        End Try

        'barcode data insertion to central server'

        Try
            Dim q As String = "InsertSLURRYBarcodeData"
            Dim com As SqlCommand = New SqlCommand(q, con)
            com.CommandType = CommandType.StoredProcedure
            com.CommandTimeout = 0
            com.Parameters.AddWithValue("@tblbarcodedata", table)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
            con.Close()
        End Try

        'insert into backup table to local server'

        Try
            Dim q1 As String = "sp_SYNCDFDATASLURRY"
            Dim com As SqlCommand = New SqlCommand(q1, con)
            com.CommandType = CommandType.StoredProcedure
            com.CommandTimeout = 0
            con.Open()
            com.ExecuteNonQuery()
            con.Close()
        Catch ex As Exception
            MsgBox("Insert into server" & ex.Message)
            con.Close()
        End Try

        Try
            Dim q As String = "update L1barcodeGeneration set checkflag ='2' where checkflag='1'"
            Dim com As SqlCommand = New SqlCommand(q, con1)
            con1.Open()
            com.ExecuteNonQuery()
            con1.Close()
        Catch ex As Exception
            'MsgBox(ex.Message)
            con1.Close()
        End Try

        MsgBox("SYNC TO SERVER SUCCESSFULLY COMPLETED")

        btnsync.Enabled = True

    End Sub
End Class