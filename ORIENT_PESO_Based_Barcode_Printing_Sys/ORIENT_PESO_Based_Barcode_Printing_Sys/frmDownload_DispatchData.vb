Imports System.IO
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlServerCe
Imports System.Devices

Public Class frmDownload_DispatchData
    Dim mgr As RemoteDeviceManager
    Dim dev As RemoteDevice

    Dim ConnStr As String = "DataSource=" + Application.StartupPath + "\\Orient_PESO.sdf;"
    Dim conCE As New SqlCeConnection(ConnStr)
    Dim conCE1 As New SqlCeConnection(ConnStr)
    Dim conCE2 As New SqlCeConnection(ConnStr)
    Dim app As New AppSettingsReader()

    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)

    Private Sub pbDownloadDB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbDownloadDB.Click
        If MsgBox("Are you sure ? Do you want to Download the data from the Connected Device ???", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then
            mgr = New RemoteDeviceManager
            dev = mgr.Devices.FirstConnectedDevice

            If dev Is Nothing Then
                MsgBox("Device not connected!", MsgBoxStyle.Exclamation)
            Else
                MsgBox("Device connected Successfully!", MsgBoxStyle.Information)
                pgbDLD.Value += 10
                pgbDLD.Refresh()
                RemoteFile.CopyFileFromDevice(dev, "Program Files\Orient_PESO_Intermac\Orient_PESO.sdf", Application.StartupPath + "\\Orient_PESO.sdf", True)
                pgbDLD.Value = 100
                pgbDLD.Refresh()


                If chkDD.Checked = False Then 'NORMAL DISPATCH
                    Try
                        Dim q As String = "select indentno,truckno from RE11 where comp='1'"
                        Dim comc As SqlCeCommand = New SqlCeCommand(q, conCE2)
                        conCE2.Open()
                        Dim rrc = comc.ExecuteReader
                        While rrc.Read
                            Try
                                Dim qrc As String = "select * from RE11Trans where scanFlag='1' and indentno='" & rrc.GetValue(0) & "' and truckno='" & rrc.GetValue(1) & "'"
                                Dim com As SqlCeCommand = New SqlCeCommand(qrc, conCE)
                                conCE.Open()
                                Dim rd As SqlCeDataReader = com.ExecuteReader
                                While rd.Read
                                    Dim bname As String
                                    Try
                                        Dim qf As String = "select bname from BrandMaster where bid='" & rd.GetString(3) & "'"
                                        Dim cf = New SqlCommand(qf, con)
                                        con.Open()
                                        Dim rf = cf.ExecuteReader
                                        If rf.Read Then
                                            bname = rf.GetString(0)
                                        End If
                                        con.Close()
                                    Catch ex As Exception
                                        MsgBox(ex.Message)
                                        con.Close()
                                    End Try

                                    Dim psize, unit As String
                                    Dim netwt As Double
                                    Try
                                        Dim qf As String = "select distinct psize,L1netwt,unit from ProductMaster where bid='" & rd.GetString(3) & "' and psizecode='" & rd.GetString(4) & "'"
                                        Dim cf = New SqlCommand(qf, con)
                                        con.Open()
                                        Dim rf = cf.ExecuteReader
                                        If rf.Read Then
                                            psize = rf.GetString(0)
                                            netwt = rf.GetValue(1)
                                            unit = rf.GetValue(2)
                                        End If
                                        con.Close()
                                    Catch ex As Exception
                                        MsgBox(ex.Message)
                                        con.Close()
                                    End Try

                                    Dim qch As String = "select * from Dispatch_Transaction where L1Barcode='" & rd.GetValue(5) & "'"
                                    Dim cc = New SqlCommand(qch, con)
                                    con.Open()
                                    Dim rc = cc.ExecuteReader
                                    If rc.Read Then
                                        con.Close()
                                        Try
                                            Dim qcon = "delete from RE11Trans where barcode='" & rd.GetValue(5) & "'"
                                            Dim cd As SqlCeCommand = New SqlCeCommand(qcon, conCE1)
                                            conCE1.Open()
                                            cd.ExecuteNonQuery()
                                            conCE1.Close()

                                            qcon = "delete from RE11 where truckno='" & rd.GetValue(0) & "' and indentno='" & rd.GetValue(1) & "'"
                                            cd = New SqlCeCommand(qcon, conCE1)
                                            conCE1.Open()
                                            cd.ExecuteNonQuery()
                                            conCE1.Close()
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                            conCE1.Close()
                                        End Try
                                    Else
                                        con.Close()
                                        Try
                                            Dim qcon As String = "insert into Dispatch_Transaction(indentno,L1Barcode,brand,psize,truckno,magname,dispDt,month,year,RE12,L1Netwt,L1Netunit) values('" & rd.GetValue(1) & "','" & rd.GetValue(5) & "','" & bname & "','" & psize & "','" & rd.GetValue(0) & "','" & rd.GetValue(2) & "','" & dtpTransferDt.Text & "','" & dtpTransferDt.Text.Substring(3, 2) & "','" & dtpTransferDt.Text.Substring(6, 4) & "','0'," & netwt & ",'" & unit & "')"
                                            Dim cm As SqlCommand = New SqlCommand(qcon, con)
                                            con.Open()
                                            cm.ExecuteNonQuery()
                                            con.Close()


                                            qcon = "delete from RE11Trans where barcode='" & rd.GetValue(5) & "'"
                                            Dim cd As SqlCeCommand = New SqlCeCommand(qcon, conCE1)
                                            conCE1.Open()
                                            cd.ExecuteNonQuery()
                                            conCE1.Close()
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                            conCE1.Close()
                                            con.Close()
                                            Exit Sub
                                        End Try
                                    End If
                                End While
                                conCE.Close()
                                conCE1.Close()
                            Catch ex As Exception
                                MsgBox(ex.Message)
                                conCE.Close()
                            End Try
                        End While
                        Dim qcon1 = "delete from RE11 where comp='1'"
                        Dim cd1 = New SqlCeCommand(qcon1, conCE1)
                        conCE1.Open()
                        cd1.ExecuteNonQuery()
                        conCE1.Close()

                        conCE2.Close()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        conCE2.Close()
                    End Try
                Else 'DIRECT DISPATCH
                    Try
                        Dim q As String = "select indentno,truckno from DD11 where comp='1'"
                        Dim comc As SqlCeCommand = New SqlCeCommand(q, conCE2)
                        conCE2.Open()
                        Dim rrc = comc.ExecuteReader
                        While rrc.Read
                            Try
                                Dim qrc As String = "select * from DDTrans where scanFlag='1' and indentno='" & rrc.GetValue(0) & "' and truckno='" & rrc.GetValue(1) & "'"
                                Dim com As SqlCeCommand = New SqlCeCommand(qrc, conCE)
                                conCE.Open()
                                Dim rd As SqlCeDataReader = com.ExecuteReader
                                While rd.Read
                                    Dim bname As String
                                    Try
                                        Dim qf As String = "select bname from BrandMaster where bid='" & rd.GetString(3) & "'"
                                        Dim cf = New SqlCommand(qf, con)
                                        con.Open()
                                        Dim rf = cf.ExecuteReader
                                        If rf.Read Then
                                            bname = rf.GetString(0)
                                        End If
                                        con.Close()
                                    Catch ex As Exception
                                        MsgBox(ex.Message)
                                        con.Close()
                                    End Try

                                    Dim psize, unit As String
                                    Dim netwt As Double
                                    Try
                                        Dim qf As String = "select distinct psize,L1netwt,unit from ProductMaster where bid='" & rd.GetString(3) & "' and psizecode='" & rd.GetString(4) & "'"
                                        Dim cf = New SqlCommand(qf, con)
                                        con.Open()
                                        Dim rf = cf.ExecuteReader
                                        If rf.Read Then
                                            psize = rf.GetString(0)
                                            netwt = rf.GetValue(1)
                                            unit = rf.GetValue(2)
                                        End If
                                        con.Close()
                                    Catch ex As Exception
                                        MsgBox(ex.Message)
                                        con.Close()
                                    End Try

                                    Dim qch As String = "select * from Dispatch_Transaction where L1Barcode='" & rd.GetValue(5) & "'"
                                    Dim cc = New SqlCommand(qch, con)
                                    con.Open()
                                    Dim rc = cc.ExecuteReader
                                    If rc.Read Then
                                        con.Close()
                                        Try
                                            Dim qcon = "delete from DDTrans where barcode='" & rd.GetValue(5) & "'"
                                            Dim cd As SqlCeCommand = New SqlCeCommand(qcon, conCE1)
                                            conCE1.Open()
                                            cd.ExecuteNonQuery()
                                            conCE1.Close()

                                            qcon = "delete from DD11 where truckno='" & rd.GetValue(0) & "' and indentno='" & rd.GetValue(1) & "'"
                                            cd = New SqlCeCommand(qcon, conCE1)
                                            conCE1.Open()
                                            cd.ExecuteNonQuery()
                                            conCE1.Close()
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                            conCE1.Close()
                                        End Try
                                    Else
                                        con.Close()
                                        Try
                                            Dim qcon As String = "insert into Dispatch_Transaction(indentno,L1Barcode,brand,psize,truckno,magname,dispDt,month,year,RE12,L1Netwt,L1Netunit) values('" & rd.GetValue(1) & "','" & rd.GetValue(5) & "','" & bname & "','" & psize & "','" & rd.GetValue(0) & "','" & rd.GetValue(2) & "','" & dtpTransferDt.Text & "','" & dtpTransferDt.Text.Substring(3, 2) & "','" & dtpTransferDt.Text.Substring(6, 4) & "','0'," & netwt & ",'" & unit & "')"
                                            Dim cm As SqlCommand = New SqlCommand(qcon, con)
                                            con.Open()
                                            cm.ExecuteNonQuery()
                                            con.Close()


                                            qcon = "delete from DDTrans where barcode='" & rd.GetValue(5) & "'"
                                            Dim cd As SqlCeCommand = New SqlCeCommand(qcon, conCE1)
                                            conCE1.Open()
                                            cd.ExecuteNonQuery()
                                            conCE1.Close()
                                        Catch ex As Exception
                                            MsgBox(ex.Message)
                                            conCE1.Close()
                                            con.Close()
                                            Exit Sub
                                        End Try
                                    End If
                                End While
                                conCE.Close()
                                conCE1.Close()
                            Catch ex As Exception
                                conCE.Close()
                            End Try
                        End While
                        Dim qcon1 = "delete from DD11 where comp='1'"
                        Dim cd1 = New SqlCeCommand(qcon1, conCE1)
                        conCE1.Open()
                        cd1.ExecuteNonQuery()
                        conCE1.Close()

                        conCE2.Close()
                    Catch ex As Exception
                        MsgBox(ex.Message)
                        conCE2.Close()
                    End Try
                End If

                mgr = New RemoteDeviceManager
                dev = mgr.Devices.FirstConnectedDevice
                If dev Is Nothing Then
                Else
                    RemoteFile.CopyFileToDevice(dev, Application.StartupPath + "\\Orient_PESO.sdf", "Program Files\Orient_PESO_Intermac\Orient_PESO.sdf", True)
                    MsgBox("Data Downloaded Successfully!", MsgBoxStyle.Information)
                    Me.Close()
                End If
            End If
        End If
    End Sub
End Class