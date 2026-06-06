<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSrchProductionDetails
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSrchProductionDetails))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label6 = New System.Windows.Forms.Label
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.chkmfg = New System.Windows.Forms.CheckBox
        Me.pbSrch = New System.Windows.Forms.PictureBox
        Me.chkplant = New System.Windows.Forms.CheckBox
        Me.gbUnderPlant = New System.Windows.Forms.GroupBox
        Me.chkbrand = New System.Windows.Forms.CheckBox
        Me.chkpsize = New System.Windows.Forms.CheckBox
        Me.txtsizeCode = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.cbobname = New System.Windows.Forms.ComboBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtbid = New System.Windows.Forms.TextBox
        Me.cbopsize = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.cboplantcode = New System.Windows.Forms.ComboBox
        Me.Label17 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.dtpMFG = New System.Windows.Forms.DateTimePicker
        Me.cboplant = New System.Windows.Forms.ComboBox
        Me.btnMFGexcel = New System.Windows.Forms.Button
        Me.btnclr = New System.Windows.Forms.Button
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.dgvmfgData = New System.Windows.Forms.DataGridView
        Me.sfdiag = New System.Windows.Forms.SaveFileDialog
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.pbSrch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbUnderPlant.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgvmfgData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Location = New System.Drawing.Point(-3, -4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(858, 60)
        Me.Panel1.TabIndex = 66
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(57, 24)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(309, 19)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "L1-PRODUCT PRODUCTION DETAILS"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.srch
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Location = New System.Drawing.Point(6, 8)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(45, 46)
        Me.PictureBox2.TabIndex = 3
        Me.PictureBox2.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 33)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(108, 18)
        Me.Label3.TabIndex = 68
        Me.Label3.Text = "By MFG Date:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkmfg)
        Me.GroupBox1.Controls.Add(Me.pbSrch)
        Me.GroupBox1.Controls.Add(Me.chkplant)
        Me.GroupBox1.Controls.Add(Me.gbUnderPlant)
        Me.GroupBox1.Controls.Add(Me.cboplantcode)
        Me.GroupBox1.Controls.Add(Me.Label17)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.dtpMFG)
        Me.GroupBox1.Controls.Add(Me.cboplant)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(3, 59)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(841, 258)
        Me.GroupBox1.TabIndex = 69
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Activate && Select Data Filters:"
        '
        'chkmfg
        '
        Me.chkmfg.AutoSize = True
        Me.chkmfg.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkmfg.ForeColor = System.Drawing.Color.Red
        Me.chkmfg.Location = New System.Drawing.Point(122, 34)
        Me.chkmfg.Name = "chkmfg"
        Me.chkmfg.Size = New System.Drawing.Size(64, 18)
        Me.chkmfg.TabIndex = 122
        Me.chkmfg.Text = "Active"
        Me.chkmfg.UseVisualStyleBackColor = True
        '
        'pbSrch
        '
        Me.pbSrch.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.srch
        Me.pbSrch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pbSrch.Location = New System.Drawing.Point(318, 202)
        Me.pbSrch.Name = "pbSrch"
        Me.pbSrch.Size = New System.Drawing.Size(45, 46)
        Me.pbSrch.TabIndex = 3
        Me.pbSrch.TabStop = False
        '
        'chkplant
        '
        Me.chkplant.AutoSize = True
        Me.chkplant.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkplant.ForeColor = System.Drawing.Color.Red
        Me.chkplant.Location = New System.Drawing.Point(90, 101)
        Me.chkplant.Name = "chkplant"
        Me.chkplant.Size = New System.Drawing.Size(64, 18)
        Me.chkplant.TabIndex = 122
        Me.chkplant.Text = "Active"
        Me.chkplant.UseVisualStyleBackColor = True
        '
        'gbUnderPlant
        '
        Me.gbUnderPlant.Controls.Add(Me.chkbrand)
        Me.gbUnderPlant.Controls.Add(Me.chkpsize)
        Me.gbUnderPlant.Controls.Add(Me.txtsizeCode)
        Me.gbUnderPlant.Controls.Add(Me.Label7)
        Me.gbUnderPlant.Controls.Add(Me.Label9)
        Me.gbUnderPlant.Controls.Add(Me.cbobname)
        Me.gbUnderPlant.Controls.Add(Me.Label10)
        Me.gbUnderPlant.Controls.Add(Me.txtbid)
        Me.gbUnderPlant.Controls.Add(Me.cbopsize)
        Me.gbUnderPlant.Controls.Add(Me.Label2)
        Me.gbUnderPlant.Controls.Add(Me.Label1)
        Me.gbUnderPlant.Controls.Add(Me.Label4)
        Me.gbUnderPlant.Enabled = False
        Me.gbUnderPlant.Location = New System.Drawing.Point(402, 22)
        Me.gbUnderPlant.Name = "gbUnderPlant"
        Me.gbUnderPlant.Size = New System.Drawing.Size(423, 226)
        Me.gbUnderPlant.TabIndex = 121
        Me.gbUnderPlant.TabStop = False
        Me.gbUnderPlant.Text = "Under Plant:"
        '
        'chkbrand
        '
        Me.chkbrand.AutoSize = True
        Me.chkbrand.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkbrand.ForeColor = System.Drawing.Color.Red
        Me.chkbrand.Location = New System.Drawing.Point(97, 28)
        Me.chkbrand.Name = "chkbrand"
        Me.chkbrand.Size = New System.Drawing.Size(64, 18)
        Me.chkbrand.TabIndex = 122
        Me.chkbrand.Text = "Active"
        Me.chkbrand.UseVisualStyleBackColor = True
        '
        'chkpsize
        '
        Me.chkpsize.AutoSize = True
        Me.chkpsize.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkpsize.ForeColor = System.Drawing.Color.Red
        Me.chkpsize.Location = New System.Drawing.Point(148, 135)
        Me.chkpsize.Name = "chkpsize"
        Me.chkpsize.Size = New System.Drawing.Size(64, 18)
        Me.chkpsize.TabIndex = 122
        Me.chkpsize.Text = "Active"
        Me.chkpsize.UseVisualStyleBackColor = True
        '
        'txtsizeCode
        '
        Me.txtsizeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsizeCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsizeCode.Location = New System.Drawing.Point(118, 188)
        Me.txtsizeCode.Name = "txtsizeCode"
        Me.txtsizeCode.ReadOnly = True
        Me.txtsizeCode.Size = New System.Drawing.Size(81, 23)
        Me.txtsizeCode.TabIndex = 116
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(16, 133)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(130, 18)
        Me.Label7.TabIndex = 68
        Me.Label7.Text = "By Product Size:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(15, 164)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(94, 16)
        Me.Label9.TabIndex = 115
        Me.Label9.Text = "Product Size:"
        '
        'cbobname
        '
        Me.cbobname.Enabled = False
        Me.cbobname.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbobname.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbobname.FormattingEnabled = True
        Me.cbobname.Location = New System.Drawing.Point(120, 51)
        Me.cbobname.Name = "cbobname"
        Me.cbobname.Size = New System.Drawing.Size(283, 24)
        Me.cbobname.TabIndex = 112
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(34, 192)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(75, 16)
        Me.Label10.TabIndex = 113
        Me.Label10.Text = "Size Code:"
        '
        'txtbid
        '
        Me.txtbid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtbid.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtbid.Location = New System.Drawing.Point(119, 79)
        Me.txtbid.Name = "txtbid"
        Me.txtbid.ReadOnly = True
        Me.txtbid.Size = New System.Drawing.Size(81, 23)
        Me.txtbid.TabIndex = 116
        '
        'cbopsize
        '
        Me.cbopsize.Enabled = False
        Me.cbopsize.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbopsize.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbopsize.FormattingEnabled = True
        Me.cbopsize.Location = New System.Drawing.Point(118, 160)
        Me.cbopsize.Name = "cbopsize"
        Me.cbopsize.Size = New System.Drawing.Size(283, 24)
        Me.cbopsize.TabIndex = 112
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(38, 83)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 16)
        Me.Label2.TabIndex = 113
        Me.Label2.Text = "Brand ID:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(18, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(80, 18)
        Me.Label1.TabIndex = 68
        Me.Label1.Text = "By Brand:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(17, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(90, 16)
        Me.Label4.TabIndex = 115
        Me.Label4.Text = "Brand Name:"
        '
        'cboplantcode
        '
        Me.cboplantcode.Enabled = False
        Me.cboplantcode.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboplantcode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboplantcode.FormattingEnabled = True
        Me.cboplantcode.Items.AddRange(New Object() {"Kgs", "Mtrs"})
        Me.cboplantcode.Location = New System.Drawing.Point(111, 157)
        Me.cboplantcode.Name = "cboplantcode"
        Me.cboplantcode.Size = New System.Drawing.Size(71, 24)
        Me.cboplantcode.TabIndex = 117
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(21, 162)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(82, 16)
        Me.Label17.TabIndex = 119
        Me.Label17.Text = "Plant Code:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(47, 217)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(265, 18)
        Me.Label11.TabIndex = 68
        Me.Label11.Text = "Search Data with activated filters:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(14, 100)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(75, 18)
        Me.Label5.TabIndex = 68
        Me.Label5.Text = "By Plant:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(18, 131)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(85, 16)
        Me.Label8.TabIndex = 120
        Me.Label8.Text = "Plant Name:"
        '
        'dtpMFG
        '
        Me.dtpMFG.Enabled = False
        Me.dtpMFG.Location = New System.Drawing.Point(10, 59)
        Me.dtpMFG.Name = "dtpMFG"
        Me.dtpMFG.Size = New System.Drawing.Size(125, 23)
        Me.dtpMFG.TabIndex = 69
        '
        'cboplant
        '
        Me.cboplant.Enabled = False
        Me.cboplant.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboplant.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboplant.FormattingEnabled = True
        Me.cboplant.Location = New System.Drawing.Point(111, 126)
        Me.cboplant.Name = "cboplant"
        Me.cboplant.Size = New System.Drawing.Size(170, 24)
        Me.cboplant.TabIndex = 112
        '
        'btnMFGexcel
        '
        Me.btnMFGexcel.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.excel
        Me.btnMFGexcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnMFGexcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMFGexcel.Location = New System.Drawing.Point(812, 322)
        Me.btnMFGexcel.Name = "btnMFGexcel"
        Me.btnMFGexcel.Size = New System.Drawing.Size(33, 35)
        Me.btnMFGexcel.TabIndex = 72
        Me.btnMFGexcel.UseVisualStyleBackColor = True
        '
        'btnclr
        '
        Me.btnclr.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.clr
        Me.btnclr.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclr.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclr.Location = New System.Drawing.Point(775, 322)
        Me.btnclr.Name = "btnclr"
        Me.btnclr.Size = New System.Drawing.Size(32, 35)
        Me.btnclr.TabIndex = 71
        Me.btnclr.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dgvmfgData)
        Me.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(5, 352)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(839, 226)
        Me.GroupBox2.TabIndex = 70
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Manufacturing Details"
        '
        'dgvmfgData
        '
        Me.dgvmfgData.AllowUserToAddRows = False
        Me.dgvmfgData.AllowUserToDeleteRows = False
        Me.dgvmfgData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvmfgData.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvmfgData.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvmfgData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvmfgData.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvmfgData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvmfgData.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvmfgData.Location = New System.Drawing.Point(3, 19)
        Me.dgvmfgData.Name = "dgvmfgData"
        Me.dgvmfgData.ReadOnly = True
        Me.dgvmfgData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvmfgData.Size = New System.Drawing.Size(833, 204)
        Me.dgvmfgData.TabIndex = 0
        '
        'frmSrchProductionDetails
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(850, 584)
        Me.Controls.Add(Me.btnMFGexcel)
        Me.Controls.Add(Me.btnclr)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmSrchProductionDetails"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Search Production Details"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.pbSrch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbUnderPlant.ResumeLayout(False)
        Me.gbUnderPlant.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.dgvmfgData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnMFGexcel As System.Windows.Forms.Button
    Friend WithEvents btnclr As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvmfgData As System.Windows.Forms.DataGridView
    Friend WithEvents dtpMFG As System.Windows.Forms.DateTimePicker
    Friend WithEvents cbobname As System.Windows.Forms.ComboBox
    Friend WithEvents txtbid As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cboplantcode As System.Windows.Forms.ComboBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents cboplant As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cbopsize As System.Windows.Forms.ComboBox
    Friend WithEvents txtsizeCode As System.Windows.Forms.TextBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents gbUnderPlant As System.Windows.Forms.GroupBox
    Friend WithEvents chkpsize As System.Windows.Forms.CheckBox
    Friend WithEvents chkplant As System.Windows.Forms.CheckBox
    Friend WithEvents chkbrand As System.Windows.Forms.CheckBox
    Friend WithEvents chkmfg As System.Windows.Forms.CheckBox
    Friend WithEvents sfdiag As System.Windows.Forms.SaveFileDialog
    Friend WithEvents pbSrch As System.Windows.Forms.PictureBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
End Class
