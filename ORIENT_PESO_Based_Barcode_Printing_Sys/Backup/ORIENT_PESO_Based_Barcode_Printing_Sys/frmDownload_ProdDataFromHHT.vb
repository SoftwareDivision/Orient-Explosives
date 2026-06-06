Imports System.IO
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlServerCe
Imports System.Devices

Public Class frmDownload_ProdDataFromHHT
    Dim mgr As RemoteDeviceManager
    Dim dev As RemoteDevice

    Dim ConnStr As String = "DataSource=" + Application.StartupPath + "\\Orient_PESO.sdf;"
    Dim conCE As New SqlCeConnection(ConnStr)
    Dim conCE1 As New SqlCeConnection(ConnStr)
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

                Try
                    Dim q As String = "select * from ProdToTruckBarcode  where ScanFlag='1'"
                    Dim com As SqlCeCommand = New SqlCeCommand(q, conCE)
                    conCE.Open()
                    Dim rd As SqlCeDataReader = com.ExecuteReader
                    While rd.Read

                        Dim qch As String = "select * from HHT_ProdToMAGTransfer where L1Barcode='" & rd.GetValue(2) & "'"
                        Dim cc = New SqlCommand(qch, con)
                        con.Open()
                        Dim rc = cc.ExecuteReader
                        If rc.Read Then
                            con.Close()
                            Try
                                Dim qcon = "delete from ProdToTruckBarcode where barcode='" & rd.GetValue(2) & "'"
                                Dim cd As SqlCeCommand = New SqlCeCommand(qcon, conCE1)
                                conCE1.Open()
                                cd.ExecuteNonQuery()
                                conCE1.Close()

                                qcon = "delete from transitTruck where truckno='" & rd.GetValue(1) & "'"
                                cd = New SqlCeCommand(qcon, conCE1)
                                conCE1.Open()
                                cd.ExecuteNonQuery()
                                conCE1.Close()
                            Catch ex As Exception
                                conCE1.Close()
                            End Try
                        Else
                            con.Close()
                            Dim brand, psize As String
                            Dim qf = "select brandname,productSize from L1BarcodeGeneration where L1barcode='" & rd.GetValue(2) & "'"
                            Dim cf = New SqlCommand(qf, con)
                            con.Open()
                            Dim rf = cf.ExecuteReader
                            If rf.Read Then
                                brand = rf.GetValue(0)
                                psize = rf.GetValue(1)
                            Else
                                con.Close()
                            End If
                            con.Close()

                            Try
                                Dim qcon As String = "insert into HHT_ProdToMAGTransfer(pcode,truckno,L1Barcode,LUL,transferDt,month,year,TD,brand,psize) values('" & rd.GetValue(0) & "','" & rd.GetValue(1) & "','" & rd.GetValue(2) & "','-','" & dtpTransferDt.Text & "','" & dtpTransferDt.Text.Substring(3, 2) & "','" & dtpTransferDt.Text.Substring(6, 4) & "','T','" & brand & "','" & psize & "')"
                                Dim cm As SqlCommand = New SqlCommand(qcon, con)
                                con.Open()
                                cm.ExecuteNonQuery()
                                con.Close()

                                qcon = "delete from ProdToTruckBarcode where barcode='" & rd.GetValue(2) & "'"
                                Dim cd As SqlCeCommand = New SqlCeCommand(qcon, conCE1)
                                conCE1.Open()
                                cd.ExecuteNonQuery()
                                conCE1.Close()

                                qcon = "delete from transitTruck where truckno='" & rd.GetValue(1) & "'"
                                cd = New SqlCeCommand(qcon, conCE1)
                                conCE1.Open()
                                cd.ExecuteNonQuery()
                                conCE1.Close()
                            Catch ex As Exception
                                MsgBox(ex.Message)
                                conCE1.Close()
                                con.Close()
                            End Try
                        End If
                    End While
                    conCE.Close()

                    mgr = New RemoteDeviceManager
                    dev = mgr.Devices.FirstConnectedDevice
                    If dev Is Nothing Then
                    Else
                        RemoteFile.CopyFileToDevice(dev, Application.StartupPath + "\\Orient_PESO.sdf", "Program Files\Orient_PESO_Intermac\Orient_PESO.sdf", True)
                        MsgBox("Data Downloaded Successfully!", MsgBoxStyle.Information)
                        Me.Close()
                    End If
                Catch ex As Exception
                    conCE.Close()
                End Try
            End If
        End If
    End Sub
End Class