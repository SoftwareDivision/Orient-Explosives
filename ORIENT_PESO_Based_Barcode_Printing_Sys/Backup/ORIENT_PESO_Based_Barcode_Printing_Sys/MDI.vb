Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Public Class MDI
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim master, bprint, breprint, store, dispatch, search, admin, reports, actFlag As String

    Private Sub fill_data()
        Try
            Dim q As String = "select master,bprint,breprint,store,dispatch,search,reports,admin from UserManagement where uid=" & frmlogin.UID
            Dim com = New SqlCommand(q, con)
            con.Open()
            Dim rd As SqlDataReader = com.ExecuteReader
            If rd.Read Then
                master = rd.GetValue(0)
                bprint = rd.GetValue(0)
                breprint = rd.GetValue(0)
                store = rd.GetValue(0)
                dispatch = rd.GetValue(0)
                search = rd.GetValue(0)
                admin = rd.GetValue(0)
                reports = rd.GetValue(0)
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
        End Try
    End Sub

    Private Sub submnuCustomerMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuCustomerMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmCustomerMaster.MdiParent = Me
        frmCustomerMaster.Show()
    End Sub

    Private Sub submnuCountryMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuCountryMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmCountryMaster.MdiParent = Me
        frmCountryMaster.Show()
    End Sub

    Private Sub mnuExit_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuExit.Click
        Me.Close()
        Application.Exit()
        End
    End Sub

    Private Sub submnuMfgmaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuMfgmaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmMFGMaster.MdiParent = Me
        frmMFGMaster.Show()
    End Sub

    Private Sub submnuProductMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuProductMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmProductMaster.MdiParent = Me
        frmProductMaster.Show()
    End Sub

    Private Sub submnuDesgMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuDesgMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmDesignationMaster.MdiParent = Me
        frmDesignationMaster.Show()
    End Sub

    Private Sub submnuShiftMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuShiftMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmShiftMaster.MdiParent = Me
        frmShiftMaster.Show()
    End Sub

    Private Sub submnuPlantMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuPlantMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmPlantMaster.MdiParent = Me
        frmPlantMaster.Show()
    End Sub

    Private Sub submnuStateMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuStateMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmStateMaster.MdiParent = Me
        frmStateMaster.Show()
    End Sub

    Private Sub submnuTransportMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuTransportMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmTransportMaster.MdiParent = Me
        frmTransportMaster.Show()
    End Sub

    Private Sub submnuMcCodeMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuMcCodeMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmMachineCodeMaster.MdiParent = Me
        frmMachineCodeMaster.Show()
    End Sub

    Private Sub submnuMagazineMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuMagazineMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmMagazineMaster.MdiParent = Me
        frmMagazineMaster.Show()
    End Sub

    Private Sub submnuMfgLocMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuMfgLocMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmMFGLocationMaster.MdiParent = Me
        frmMFGLocationMaster.Show()
    End Sub

    Private Sub BrandMasterToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BrandMasterToolStripMenuItem.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmBrandMaster.MdiParent = Me
        frmBrandMaster.Show()
    End Sub

    Private Sub submnuShiftManage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuShiftManage.Click
        If admin = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmShiftManager.MdiParent = Me
        frmShiftManager.Show()
    End Sub

    Private Sub submnuL1Barcode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuL1Barcode.Click
        If bprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmL1BarcodeGeneration.MdiParent = Me
        frmL1BarcodeGeneration.Show()
    End Sub

    Private Sub submnuL1Reprint_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuL1Reprint.Click
        If breprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If
        frmReprintL1Barcode.MdiParent = Me
        frmReprintL1Barcode.Show()
    End Sub

    Private Sub submnuDwnldHHT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuDwnldHHT.Click
        If store = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmULDDwnldfromHHT.MdiParent = Me
        frmULDDwnldfromHHT.Show()
    End Sub

    Private Sub ProductionDataTransferToSystemToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProductionDataTransferToSystemToolStripMenuItem.Click
        If bprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmDownload_ProdDataFromHHT.MdiParent = Me
        frmDownload_ProdDataFromHHT.Show()
    End Sub

    Private Sub submnuRE2FileGeneration_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuRE2FileGeneration.Click
        If store = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If


        frmRE2FileGeneration.MdiParent = Me
        frmRE2FileGeneration.Show()
    End Sub

    Private Sub submnuTraceBarcode_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuTraceBarcode.Click
        If search = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmSrchTraceBarcodeDetails.MdiParent = Me
        frmSrchTraceBarcodeDetails.Show()
    End Sub

    Private Sub submnuProductionSrch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuProductionSrch.Click
        If search = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmSrchProductionDetails.MdiParent = Me
        frmSrchProductionDetails.Show()
    End Sub

    Private Sub submnuStorageSrch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuStorageSrch.Click
        If search = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmSrchMagzineStock.MdiParent = Me
        frmSrchMagzineStock.Show()
    End Sub

    Private Sub DownloadPhysicalStockDataFromHHTToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DownloadPhysicalStockDataFromHHTToolStripMenuItem.Click
        If store = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If


        frmDwnldPhysicalStockData.MdiParent = Me
        frmDwnldPhysicalStockData.Show()
    End Sub

    Private Sub TransferDataToSystemToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TransferDataToSystemToolStripMenuItem.Click
        If store = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If


        frmPhyStkTFStoSys.MdiParent = Me
        frmPhyStkTFStoSys.Show()
    End Sub

    Private Sub PhysicalStockDetailsToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PhysicalStockDetailsToolStripMenuItem.Click
        If search = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmSrchPhysicalStock.MdiParent = Me
        frmSrchPhysicalStock.Show()
    End Sub

    Private Sub submnuRE11FileGeneration_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuRE11FileGeneration.Click
        If dispatch = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If


        frmRE11FileGeneration.MdiParent = Me
        frmRE11FileGeneration.Show()
    End Sub

    Private Sub submnuLoadingSheet_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuLoadingSheet.Click
        If dispatch = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmRE11SDFGeneration.MdiParent = Me
        frmRE11SDFGeneration.Show()
    End Sub

    Private Sub submnuUpldToHHT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuUpldToHHT.Click
        If dispatch = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmUploadRE11toHHT.MdiParent = Me
        frmUploadRE11toHHT.Show()
    End Sub

    Private Sub submnuDwnldFromHHT_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuDwnldFromHHT.Click
        If dispatch = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmDownload_DispatchData.MdiParent = Me
        frmDownload_DispatchData.Show()
    End Sub

    Private Sub submnuRE12FileGeneration_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuRE12FileGeneration.Click
        If dispatch = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmRE12FileGeneration.MdiParent = Me
        frmRE12FileGeneration.Show()
    End Sub

    Private Sub submnuDispatchSrch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuDispatchSrch.Click
        If search = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmSrchDispatchStatus.MdiParent = Me
        frmSrchDispatchStatus.Show()
    End Sub

    Private Sub submnuAddUser_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuAddUser.Click
        If admin = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmAddUser.MdiParent = Me
        frmAddUser.Show()
    End Sub

    Private Sub MDI_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_data()
    End Sub

    Private Sub mnuMaster_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuMaster.Click
        If master = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
        End If
    End Sub

    Private Sub mnuPrintOper_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuPrintOper.Click
        If bprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
        End If
    End Sub

    Private Sub mnuReprintOper_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReprintOper.Click
        If breprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
        End If
    End Sub

    Private Sub mnuStorage_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuStorage.Click
        If store = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
        End If
    End Sub

    Private Sub mnuDispatch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuDispatch.Click
        If dispatch = "1" Then

        Else
            MsgBox("You are not authorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
        End If
    End Sub

    Private Sub mnuSearch_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuSearch.Click
        If search = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
        End If
    End Sub

    Private Sub mnuReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuReport.Click
        If reports = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
        End If
    End Sub

    Private Sub mnuAdmin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuAdmin.Click
        If admin = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
        End If
    End Sub

    Private Sub mnuLogout_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles mnuLogout.Click
        Me.Close()
        frmlogin.Show()
    End Sub

    Private Sub submnuStorageReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuStorageReport.Click
        If reports = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmStorageReportUtility.MdiParent = Me
        frmStorageReportUtility.Show()
    End Sub

    Private Sub submnuDispatchReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuDispatchReport.Click
        If reports = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmDispatchReportUtility.MdiParent = Me
        frmDispatchReportUtility.Show()
    End Sub

    Private Sub submnuL1BarcodeReprintReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuL1BarcodeReprintReport.Click
        If reports = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmL1ReprintReportUtility.MdiParent = Me
        frmL1ReprintReportUtility.Show()
    End Sub

    Private Sub ProductionMaterialTransferReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProductionMaterialTransferReportToolStripMenuItem.Click
        If reports = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmPDTFSReportUtility.MdiParent = Me
        frmPDTFSReportUtility.Show()
    End Sub

    Private Sub ProductionReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ProductionReportToolStripMenuItem.Click
        If reports = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmProductionReportUtility.MdiParent = Me
        frmProductionReportUtility.Show()
    End Sub

    Private Sub submnuStockReport_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles submnuStockReport.Click
        If reports = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmRE11ReportUtility.MdiParent = Me
        frmRE11ReportUtility.Show()
    End Sub

    Private Sub L1BoxDeletionReportToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles L1BoxDeletionReportToolStripMenuItem.Click
        If reports = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmL1DeletionReportUtility.MdiParent = Me
        frmL1DeletionReportUtility.Show()
    End Sub

    Private Sub L1BoxEntryDeletionToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles L1BoxEntryDeletionToolStripMenuItem.Click
        If admin = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmBoxDeletion.MdiParent = Me
        frmBoxDeletion.Show()
    End Sub

    Private Sub DirectDispatchProductMagazineAllottmentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles DirectDispatchProductMagazineAllottmentToolStripMenuItem.Click
        If store = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmMagazineAllottmentDPT.MdiParent = Me
        frmMagazineAllottmentDPT.Show()
    End Sub

    Private Sub PhysicalStockTakeToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PhysicalStockTakeToolStripMenuItem.Click
        If store = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

    End Sub

    Private Sub RegenerateRE2ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegenerateRE2ToolStripMenuItem.Click
        If admin = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If
        frmRegenerateRE2.MdiParent = Me
        frmRegenerateRE2.Show()
    End Sub

    Private Sub RegenerateRE12ToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RegenerateRE12ToolStripMenuItem.Click
        If admin = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If
        frmRegenerateRE12.MdiParent = Me
        frmRegenerateRE12.Show()
    End Sub

    Private Sub ManualMagazineAllottmentToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ManualMagazineAllottmentToolStripMenuItem.Click
        If store = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmManual_MAG_Allot.MdiParent = Me
        frmManual_MAG_Allot.Show()
    End Sub

    Private Sub L3BarcodeReprintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles L3BarcodeReprintToolStripMenuItem.Click
        If breprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If
        frmReprintL3Barcode.MdiParent = Me
        frmReprintL3Barcode.Show()

    End Sub

    Private Sub L2BarcodeReprintToolStripMenuItem_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles L2BarcodeReprintToolStripMenuItem.Click
        If breprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmReprintL2barcode.MdiParent = Me
        frmReprintL2barcode.Show()
    End Sub

    Private Sub ToolStripMenuItem1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem1.Click
        If breprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmSlurryOnlinePrinting.MdiParent = Me
        frmSlurryOnlinePrinting.Show()
    End Sub

    Private Sub ToolStripMenuItem2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem2.Click

        If breprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmdown_client.MdiParent = Me
        frmdown_client.Show()

    End Sub

    Private Sub ToolStripMenuItem3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem3.Click

        If breprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmSync_Plant.MdiParent = Me
        frmSync_Plant.Show()

    End Sub

    Private Sub ToolStripMenuItem4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem4.Click

        If breprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmupload_client.MdiParent = Me
        frmupload_client.Show()

    End Sub

    Private Sub MDI_FormClosed(ByVal sender As System.Object, ByVal e As System.Windows.Forms.FormClosedEventArgs) Handles MyBase.FormClosed
        Me.Close()
        Application.Exit()
        End
    End Sub

    Private Sub ToolStripMenuItem5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem5.Click
        If breprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        FrmServer_Download.MdiParent = Me
        FrmServer_Download.Show()
    End Sub

    Private Sub ToolStripMenuItem6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem6.Click
        If bprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        frmEmuOnlinePrinting.MdiParent = Me
        frmEmuOnlinePrinting.Show()
    End Sub

    Private Sub ToolStripMenuItem7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ToolStripMenuItem7.Click
        If bprint = "1" Then
        Else
            MsgBox("You are unauthorized user!", MsgBoxStyle.Exclamation, "PERMISSION")
            Exit Sub
        End If

        FrmSyncToServer.MdiParent = Me
        FrmSyncToServer.Show()
    End Sub
End Class
