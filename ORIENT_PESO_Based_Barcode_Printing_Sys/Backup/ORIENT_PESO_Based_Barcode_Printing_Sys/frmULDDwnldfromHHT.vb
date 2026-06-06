Imports System.IO
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlServerCe
Imports System.Devices

Public Class frmULDDwnldfromHHT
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
                    Dim qce As String = "select * from TruckToMAGBarcode where ScanFlag='1'"
                    Dim comCE As New SqlCeCommand(qce, conCE)
                    conCE.Open()
                    Dim rce As SqlCeDataReader = comCE.ExecuteReader
                    While rce.Read
                        Try
                            Dim qsel As String = "select brandname,brandID,productSize,psizeCode from L1BarcodeGeneration where L1Barcode='" & rce.GetValue(2) & "'"
                            Dim comSel As SqlCommand = New SqlCommand(qsel, con)
                            con.Open()
                            Dim rd = comSel.ExecuteReader
                            If rd.Read Then
                                Dim qch As String = "select * from Magzine_Stock where L1Barcode='" & rce.GetValue(2) & "'"
                                Dim cc = New SqlCommand(qch, con1)
                                con1.Open()
                                Dim rc = cc.ExecuteReader
                                If rc.Read Then
                                    con1.Close()
                                    Try
                                        Dim q = "delete from TruckToMAGBarcode where barcode='" & rce.GetValue(2) & "'"
                                        Dim cme = New SqlCeCommand(q, conCE1)
                                        conCE1.Open()
                                        cme.ExecuteNonQuery()
                                        conCE1.Close()
                                    Catch ex As Exception
                                        conCE1.Close()
                                    End Try
                                Else
                                    con1.Close()

                                    Try
                                        Dim q As String = "insert into Magzine_Stock values('" & rce.GetValue(2) & "','" & rce.GetValue(1) & "','" & rd.GetValue(0) & "','" & rd.GetValue(1) & "','" & rd.GetValue(2) & "','" & rd.GetValue(3) & "','1','" & dtpStkDt.Text & "','" & dtpStkDt.Text.Substring(3, 2) & "','" & dtpStkDt.Text.Substring(6, 4) & "','0','0')"
                                        Dim cin As New SqlCommand(q, con1)
                                        con1.Open()
                                        cin.ExecuteNonQuery()
                                        con1.Close()

                                        q = "delete from TruckToMAGBarcode where barcode='" & rce.GetValue(2) & "'"
                                        Dim cme = New SqlCeCommand(q, conCE1)
                                        conCE1.Open()
                                        cme.ExecuteNonQuery()
                                        conCE1.Close()

                                    Catch ex As Exception
                                        con1.Close()
                                        conCE1.Close()
                                    End Try
                                End If
                            End If
                            con.Close()
                        Catch ex As Exception
                            MsgBox(ex.Message, MsgBoxStyle.Exclamation)
                            con1.Close()
                            con.Close()
                            conCE.Close()
                            conCE1.Close()
                            Exit Sub
                        End Try
                    End While
                    con.Close()
                    con1.Close()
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
                    con.Close()
                    Exit Sub
                End Try
            End If
        End If
    End Sub
End Class