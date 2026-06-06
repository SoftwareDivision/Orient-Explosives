Imports System.IO
Imports System.Configuration
Imports System.Data
Imports System.Data.SqlClient
Imports System.Data.SqlServerCe
Imports System.Devices

Public Class frmUploadRE11toHHT
    Dim mgr As RemoteDeviceManager
    Dim dev As RemoteDevice
    Private Sub pbDownloadDB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbDownloadDB.Click
        If MsgBox("Do you want to Upload the data to the Connected HHT Device ???", MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then
            mgr = New RemoteDeviceManager
            dev = mgr.Devices.FirstConnectedDevice

            If dev Is Nothing Then
                MsgBox("Device not connected!", MsgBoxStyle.Exclamation)
            Else
                MsgBox("Device connected Successfully!", MsgBoxStyle.Information)
                pgbDLD.Value += 10
                pgbDLD.Refresh()
                RemoteFile.CopyFileToDevice(dev, Application.StartupPath + "\\Orient_PESO.sdf", "Program Files\Orient_PESO_Intermac\Orient_PESO.sdf", True)
                pgbDLD.Value = 100
                pgbDLD.Refresh()
                MsgBox("Data Uploaded into HHT device Successfully!", MsgBoxStyle.Information)
                Me.Close()
            End If
        End If
    End Sub
End Class