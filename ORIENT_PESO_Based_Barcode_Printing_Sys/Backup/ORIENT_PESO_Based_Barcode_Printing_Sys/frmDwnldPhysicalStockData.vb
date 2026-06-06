Imports System.IO
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports OpenNETCF.Desktop.Communication
Imports System.Data.SqlServerCe
Public Class frmDwnldPhysicalStockData
    Dim rp As RAPI = New RAPI()
    Dim ConnStr As String = "DataSource=" + Application.StartupPath + "\\Orient_PESO.sdf;"
    Dim conCE As New SqlCeConnection(ConnStr)
    Dim conCE1 As New SqlCeConnection(ConnStr)
    Dim app As New AppSettingsReader()

    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)



    Private Sub pbDownloadDB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbDownloadDB.Click
        If MsgBox("Are you sure ? Do you want to Download the data from the Connected Device ???", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then
            If rp.DevicePresent Then
                rp.Connect()
                If rp.Connected Then
                    Try
                        pgbDLD.Value += 10
                        pgbDLD.Refresh()
                        rp.CopyFileFromDevice(Application.StartupPath + "\\Orient_PESO.sdf", "Program Files\Orient_PESO_Intermac\Orient_PESO.sdf", True)
                        pgbDLD.Value = 100
                        pgbDLD.Refresh()
                    Catch ex As Exception
                        MsgBox(ex.Message, MsgBoxStyle.Exclamation)
                        Exit Sub
                    End Try

                    Try
                        Dim q As String = "select * from StockTake"
                        Dim com As SqlCeCommand = New SqlCeCommand(q, conCE)
                        conCE.Open()
                        Dim rd As SqlCeDataReader = com.ExecuteReader
                        Try
                            Dim qd As String = "delete from HHT_StockTake where magname='" & rd.GetValue(0) & "'"
                            Dim cd As SqlCommand = New SqlCommand(qd, con)
                            con.Open()
                            cd.ExecuteNonQuery()
                            con.Close()
                        Catch ex As Exception
                            con.Close()
                        End Try
                        While rd.Read

                            Try
                                Dim qsel As String = "select brandname,brandID,productSize,psizeCode from L1BarcodeGeneration where L1Barcode='" & rd.GetValue(1) & "'"
                                Dim comSel As SqlCommand = New SqlCommand(qsel, con1)
                                con1.Open()
                                Dim rm = comSel.ExecuteReader
                                If rm.Read Then
                                    Dim qcon As String = "insert into HHT_StockTake(L1Barcode,magname,brandname,brandID,prdSize,psizecode,stock,stkdt,month,year,transferFlag) values('" & rd.GetValue(1) & "','" & rd.GetValue(0) & "','" & rm.GetValue(0) & "','" & rm.GetValue(1) & "','" & rm.GetValue(2) & "','" & rm.GetValue(3) & "','1','" & dtpTransferDt.Text & "','" & dtpTransferDt.Text.Substring(3, 2) & "','" & dtpTransferDt.Text.Substring(6, 4) & "','0')"
                                    Dim cm As SqlCommand = New SqlCommand(qcon, con)
                                    con.Open()
                                    cm.ExecuteNonQuery()
                                    con.Close()

                                    qcon = "delete from StockTake where barcode='" & rd.GetValue(1) & "'"
                                    Dim cd As SqlCeCommand = New SqlCeCommand(qcon, conCE1)
                                    conCE1.Open()
                                    cd.ExecuteNonQuery()
                                    conCE1.Close()

                                End If
                            Catch ex As Exception
                                conCE1.Close()
                                con.Close()
                            End Try
                        End While
                        conCE.Close()
                        rp.Disconnect()
                        rp.Dispose()

                        rp.Connect()
                        rp.CopyFileToDevice(Application.StartupPath + "\\Orient_PESO.sdf", "Program Files\Orient_PESO_Intermac\Orient_PESO.sdf", True)
                        rp.Disconnect()
                        rp.Dispose()
                        MsgBox("Data Downloaded Successfully!", MsgBoxStyle.Information)

                        Me.Close()
                    Catch ex As Exception
                        conCE.Close()
                    End Try
                End If
            End If
        End If
    End Sub
End Class