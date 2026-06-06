<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRegenerateRE2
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRegenerateRE2))
        Me.lstUnloadMAG = New System.Windows.Forms.ListBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtunit = New System.Windows.Forms.TextBox
        Me.txttotL1wt = New System.Windows.Forms.TextBox
        Me.txttotL3 = New System.Windows.Forms.TextBox
        Me.txttotL2 = New System.Windows.Forms.TextBox
        Me.txttotL1 = New System.Windows.Forms.TextBox
        Me.btnRE2csv = New System.Windows.Forms.Button
        Me.btnExcel = New System.Windows.Forms.Button
        Me.btnreset = New System.Windows.Forms.Button
        Me.btnFetchData = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dgvRE2Data = New System.Windows.Forms.DataGridView
        Me.cboPlantCode = New System.Windows.Forms.ComboBox
        Me.cboPlantName = New System.Windows.Forms.ComboBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.txtBrandID = New System.Windows.Forms.TextBox
        Me.txtMAGCode = New System.Windows.Forms.TextBox
        Me.cboMAG = New System.Windows.Forms.ComboBox
        Me.cboBrandName = New System.Windows.Forms.ComboBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label24 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label21 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label22 = New System.Windows.Forms.Label
        Me.Label25 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.dgvL1dt = New System.Windows.Forms.DataGridView
        Me.Label2 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.dtpmfgDt = New System.Windows.Forms.DateTimePicker
        Me.sfdiag = New System.Windows.Forms.SaveFileDialog
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.chkallbox = New System.Windows.Forms.CheckBox
        Me.lbltotcs = New System.Windows.Forms.Label
        Me.lblTcase = New System.Windows.Forms.Label
        Me.lblFcase = New System.Windows.Forms.Label
        Me.txtToCase = New System.Windows.Forms.TextBox
        Me.txtFromCase = New System.Windows.Forms.TextBox
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvRE2Data, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvL1dt, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lstUnloadMAG
        '
        Me.lstUnloadMAG.BackColor = System.Drawing.Color.Gainsboro
        Me.lstUnloadMAG.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstUnloadMAG.FormattingEnabled = True
        Me.lstUnloadMAG.HorizontalScrollbar = True
        Me.lstUnloadMAG.ItemHeight = 16
        Me.lstUnloadMAG.Location = New System.Drawing.Point(309, 441)
        Me.lstUnloadMAG.Name = "lstUnloadMAG"
        Me.lstUnloadMAG.ScrollAlwaysVisible = True
        Me.lstUnloadMAG.Size = New System.Drawing.Size(244, 132)
        Me.lstUnloadMAG.Sorted = True
        Me.lstUnloadMAG.TabIndex = 146
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Green
        Me.Label9.Location = New System.Drawing.Point(309, 422)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(289, 16)
        Me.Label9.TabIndex = 145
        Me.Label9.Text = "List of Magzines (Unloaded Selected Brand)"
        '
        'txtunit
        '
        Me.txtunit.BackColor = System.Drawing.Color.LightGray
        Me.txtunit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtunit.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtunit.Location = New System.Drawing.Point(136, 545)
        Me.txtunit.Name = "txtunit"
        Me.txtunit.ReadOnly = True
        Me.txtunit.Size = New System.Drawing.Size(70, 26)
        Me.txtunit.TabIndex = 141
        Me.txtunit.Visible = False
        '
        'txttotL1wt
        '
        Me.txttotL1wt.BackColor = System.Drawing.Color.LightGray
        Me.txttotL1wt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txttotL1wt.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttotL1wt.Location = New System.Drawing.Point(136, 515)
        Me.txttotL1wt.Name = "txttotL1wt"
        Me.txttotL1wt.ReadOnly = True
        Me.txttotL1wt.Size = New System.Drawing.Size(131, 26)
        Me.txttotL1wt.TabIndex = 140
        Me.txttotL1wt.Visible = False
        '
        'txttotL3
        '
        Me.txttotL3.BackColor = System.Drawing.Color.LightGray
        Me.txttotL3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txttotL3.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttotL3.Location = New System.Drawing.Point(136, 483)
        Me.txttotL3.Name = "txttotL3"
        Me.txttotL3.ReadOnly = True
        Me.txttotL3.Size = New System.Drawing.Size(83, 26)
        Me.txttotL3.TabIndex = 144
        Me.txttotL3.Visible = False
        '
        'txttotL2
        '
        Me.txttotL2.BackColor = System.Drawing.Color.LightGray
        Me.txttotL2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txttotL2.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttotL2.Location = New System.Drawing.Point(136, 454)
        Me.txttotL2.Name = "txttotL2"
        Me.txttotL2.ReadOnly = True
        Me.txttotL2.Size = New System.Drawing.Size(83, 26)
        Me.txttotL2.TabIndex = 143
        Me.txttotL2.Visible = False
        '
        'txttotL1
        '
        Me.txttotL1.BackColor = System.Drawing.Color.LightGray
        Me.txttotL1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txttotL1.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttotL1.Location = New System.Drawing.Point(136, 425)
        Me.txttotL1.Name = "txttotL1"
        Me.txttotL1.ReadOnly = True
        Me.txttotL1.Size = New System.Drawing.Size(83, 26)
        Me.txttotL1.TabIndex = 142
        '
        'btnRE2csv
        '
        Me.btnRE2csv.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRE2csv.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRE2csv.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRE2csv.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.CSV11
        Me.btnRE2csv.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRE2csv.Location = New System.Drawing.Point(777, 429)
        Me.btnRE2csv.Name = "btnRE2csv"
        Me.btnRE2csv.Size = New System.Drawing.Size(131, 56)
        Me.btnRE2csv.TabIndex = 135
        Me.btnRE2csv.Text = "RE2 FILE"
        Me.btnRE2csv.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRE2csv.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRE2csv.UseVisualStyleBackColor = True
        '
        'btnExcel
        '
        Me.btnExcel.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.excel
        Me.btnExcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExcel.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExcel.Location = New System.Drawing.Point(855, 137)
        Me.btnExcel.Name = "btnExcel"
        Me.btnExcel.Size = New System.Drawing.Size(53, 47)
        Me.btnExcel.TabIndex = 138
        Me.btnExcel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnExcel.UseVisualStyleBackColor = True
        '
        'btnreset
        '
        Me.btnreset.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.reset
        Me.btnreset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnreset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnreset.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnreset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreset.Location = New System.Drawing.Point(796, 137)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(53, 47)
        Me.btnreset.TabIndex = 137
        Me.btnreset.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnreset.UseVisualStyleBackColor = True
        '
        'btnFetchData
        '
        Me.btnFetchData.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.E1
        Me.btnFetchData.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFetchData.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFetchData.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFetchData.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnFetchData.Location = New System.Drawing.Point(737, 137)
        Me.btnFetchData.Name = "btnFetchData"
        Me.btnFetchData.Size = New System.Drawing.Size(53, 47)
        Me.btnFetchData.TabIndex = 139
        Me.btnFetchData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnFetchData.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvRE2Data)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(9, 187)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(902, 231)
        Me.GroupBox1.TabIndex = 134
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "RE2-Data"
        '
        'dgvRE2Data
        '
        Me.dgvRE2Data.AllowUserToAddRows = False
        Me.dgvRE2Data.AllowUserToDeleteRows = False
        Me.dgvRE2Data.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvRE2Data.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvRE2Data.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvRE2Data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRE2Data.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvRE2Data.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRE2Data.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvRE2Data.Location = New System.Drawing.Point(3, 18)
        Me.dgvRE2Data.Name = "dgvRE2Data"
        Me.dgvRE2Data.ReadOnly = True
        Me.dgvRE2Data.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRE2Data.Size = New System.Drawing.Size(896, 210)
        Me.dgvRE2Data.TabIndex = 1
        '
        'cboPlantCode
        '
        Me.cboPlantCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPlantCode.FormattingEnabled = True
        Me.cboPlantCode.Location = New System.Drawing.Point(661, 64)
        Me.cboPlantCode.Name = "cboPlantCode"
        Me.cboPlantCode.Size = New System.Drawing.Size(75, 24)
        Me.cboPlantCode.TabIndex = 128
        '
        'cboPlantName
        '
        Me.cboPlantName.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPlantName.FormattingEnabled = True
        Me.cboPlantName.Location = New System.Drawing.Point(363, 64)
        Me.cboPlantName.Name = "cboPlantName"
        Me.cboPlantName.Size = New System.Drawing.Size(196, 24)
        Me.cboPlantName.TabIndex = 127
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.Red
        Me.Label14.Location = New System.Drawing.Point(645, 71)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(16, 16)
        Me.Label14.TabIndex = 131
        Me.Label14.Text = "*"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Red
        Me.Label12.Location = New System.Drawing.Point(347, 68)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(16, 16)
        Me.Label12.TabIndex = 132
        Me.Label12.Text = "*"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(568, 66)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(82, 16)
        Me.Label13.TabIndex = 129
        Me.Label13.Text = "Plant Code:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(267, 67)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(85, 16)
        Me.Label11.TabIndex = 130
        Me.Label11.Text = "Plant Name:"
        '
        'txtBrandID
        '
        Me.txtBrandID.BackColor = System.Drawing.Color.LightGray
        Me.txtBrandID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBrandID.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBrandID.Location = New System.Drawing.Point(559, 95)
        Me.txtBrandID.Name = "txtBrandID"
        Me.txtBrandID.ReadOnly = True
        Me.txtBrandID.Size = New System.Drawing.Size(73, 23)
        Me.txtBrandID.TabIndex = 125
        '
        'txtMAGCode
        '
        Me.txtMAGCode.BackColor = System.Drawing.Color.LightGray
        Me.txtMAGCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMAGCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMAGCode.Location = New System.Drawing.Point(325, 125)
        Me.txtMAGCode.Name = "txtMAGCode"
        Me.txtMAGCode.ReadOnly = True
        Me.txtMAGCode.Size = New System.Drawing.Size(234, 23)
        Me.txtMAGCode.TabIndex = 126
        '
        'cboMAG
        '
        Me.cboMAG.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboMAG.FormattingEnabled = True
        Me.cboMAG.Location = New System.Drawing.Point(131, 122)
        Me.cboMAG.Name = "cboMAG"
        Me.cboMAG.Size = New System.Drawing.Size(88, 24)
        Me.cboMAG.TabIndex = 112
        '
        'cboBrandName
        '
        Me.cboBrandName.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBrandName.FormattingEnabled = True
        Me.cboBrandName.Location = New System.Drawing.Point(131, 94)
        Me.cboBrandName.Name = "cboBrandName"
        Me.cboBrandName.Size = New System.Drawing.Size(350, 24)
        Me.cboBrandName.TabIndex = 111
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(90, 548)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(44, 18)
        Me.Label8.TabIndex = 116
        Me.Label8.Text = "Unit:"
        Me.Label8.Visible = False
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(33, 519)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(101, 18)
        Me.Label6.TabIndex = 113
        Me.Label6.Text = "Total L1-Wt:"
        Me.Label6.Visible = False
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.ForeColor = System.Drawing.Color.Red
        Me.Label24.Location = New System.Drawing.Point(116, 126)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(16, 16)
        Me.Label24.TabIndex = 121
        Me.Label24.Text = "*"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(15, 487)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(119, 18)
        Me.Label4.TabIndex = 115
        Me.Label4.Text = "Total L3-Units:"
        Me.Label4.Visible = False
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Red
        Me.Label7.Location = New System.Drawing.Point(116, 69)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(16, 16)
        Me.Label7.TabIndex = 119
        Me.Label7.Text = "*"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(22, 457)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(111, 18)
        Me.Label3.TabIndex = 114
        Me.Label3.Text = "Total L2-Unit:"
        Me.Label3.Visible = False
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Red
        Me.Label21.Location = New System.Drawing.Point(116, 100)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(16, 16)
        Me.Label21.TabIndex = 120
        Me.Label21.Text = "*"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(9, 428)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(125, 18)
        Me.Label1.TabIndex = 118
        Me.Label1.Text = "Total L1-Boxes:"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(40, 126)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(81, 16)
        Me.Label23.TabIndex = 117
        Me.Label23.Text = "MAG Name:"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(490, 98)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(69, 16)
        Me.Label22.TabIndex = 124
        Me.Label22.Text = "Brand ID:"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(225, 126)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(94, 16)
        Me.Label25.TabIndex = 123
        Me.Label25.Text = "MAG License:"
        Me.Label25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(31, 100)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(90, 16)
        Me.Label20.TabIndex = 122
        Me.Label20.Text = "Brand Name:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(16, 70)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(105, 16)
        Me.Label5.TabIndex = 110
        Me.Label5.Text = "Select MFG Dt.:"
        '
        'dgvL1dt
        '
        Me.dgvL1dt.AllowUserToAddRows = False
        Me.dgvL1dt.AllowUserToDeleteRows = False
        Me.dgvL1dt.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvL1dt.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvL1dt.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvL1dt.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvL1dt.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvL1dt.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvL1dt.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvL1dt.Location = New System.Drawing.Point(3, 18)
        Me.dgvL1dt.Name = "dgvL1dt"
        Me.dgvL1dt.ReadOnly = True
        Me.dgvL1dt.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvL1dt.Size = New System.Drawing.Size(746, 86)
        Me.dgvL1dt.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(52, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(229, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "RE2-FILE-RE-GENERATION"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dgvL1dt)
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(78, 212)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(752, 107)
        Me.GroupBox2.TabIndex = 133
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "RE2-Data"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.CSV1
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(7, 7)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(45, 46)
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'dtpmfgDt
        '
        Me.dtpmfgDt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpmfgDt.Location = New System.Drawing.Point(131, 65)
        Me.dtpmfgDt.Name = "dtpmfgDt"
        Me.dtpmfgDt.Size = New System.Drawing.Size(123, 23)
        Me.dtpmfgDt.TabIndex = 109
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(1, -1)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(929, 60)
        Me.Panel1.TabIndex = 108
        '
        'chkallbox
        '
        Me.chkallbox.AutoSize = True
        Me.chkallbox.Checked = True
        Me.chkallbox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkallbox.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkallbox.Location = New System.Drawing.Point(13, 156)
        Me.chkallbox.Name = "chkallbox"
        Me.chkallbox.Size = New System.Drawing.Size(85, 20)
        Me.chkallbox.TabIndex = 160
        Me.chkallbox.Text = "All Cases"
        Me.chkallbox.UseVisualStyleBackColor = True
        '
        'lbltotcs
        '
        Me.lbltotcs.AutoSize = True
        Me.lbltotcs.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltotcs.Location = New System.Drawing.Point(521, 171)
        Me.lbltotcs.Name = "lbltotcs"
        Me.lbltotcs.Size = New System.Drawing.Size(159, 16)
        Me.lbltotcs.TabIndex = 158
        Me.lbltotcs.Text = "Total Selected Cases: 0"
        Me.lbltotcs.Visible = False
        '
        'lblTcase
        '
        Me.lblTcase.AutoSize = True
        Me.lblTcase.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTcase.Location = New System.Drawing.Point(272, 159)
        Me.lblTcase.Name = "lblTcase"
        Me.lblTcase.Size = New System.Drawing.Size(63, 16)
        Me.lblTcase.TabIndex = 159
        Me.lblTcase.Text = "To Case:"
        Me.lblTcase.Visible = False
        '
        'lblFcase
        '
        Me.lblFcase.AutoSize = True
        Me.lblFcase.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblFcase.Location = New System.Drawing.Point(104, 158)
        Me.lblFcase.Name = "lblFcase"
        Me.lblFcase.Size = New System.Drawing.Size(79, 16)
        Me.lblFcase.TabIndex = 157
        Me.lblFcase.Text = "From Case:"
        Me.lblFcase.Visible = False
        '
        'txtToCase
        '
        Me.txtToCase.BackColor = System.Drawing.Color.White
        Me.txtToCase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtToCase.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtToCase.Location = New System.Drawing.Point(341, 156)
        Me.txtToCase.Name = "txtToCase"
        Me.txtToCase.Size = New System.Drawing.Size(73, 23)
        Me.txtToCase.TabIndex = 155
        Me.txtToCase.Visible = False
        '
        'txtFromCase
        '
        Me.txtFromCase.BackColor = System.Drawing.Color.White
        Me.txtFromCase.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtFromCase.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtFromCase.Location = New System.Drawing.Point(189, 156)
        Me.txtFromCase.Name = "txtFromCase"
        Me.txtFromCase.Size = New System.Drawing.Size(73, 23)
        Me.txtFromCase.TabIndex = 156
        Me.txtFromCase.Visible = False
        '
        'frmRegenerateRE2
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(914, 579)
        Me.Controls.Add(Me.chkallbox)
        Me.Controls.Add(Me.lbltotcs)
        Me.Controls.Add(Me.lblTcase)
        Me.Controls.Add(Me.lblFcase)
        Me.Controls.Add(Me.txtToCase)
        Me.Controls.Add(Me.txtFromCase)
        Me.Controls.Add(Me.lstUnloadMAG)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtunit)
        Me.Controls.Add(Me.txttotL1wt)
        Me.Controls.Add(Me.txttotL3)
        Me.Controls.Add(Me.txttotL2)
        Me.Controls.Add(Me.txttotL1)
        Me.Controls.Add(Me.btnRE2csv)
        Me.Controls.Add(Me.btnExcel)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.btnFetchData)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cboPlantCode)
        Me.Controls.Add(Me.cboPlantName)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txtBrandID)
        Me.Controls.Add(Me.txtMAGCode)
        Me.Controls.Add(Me.cboMAG)
        Me.Controls.Add(Me.cboBrandName)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label24)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label21)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Label23)
        Me.Controls.Add(Me.Label22)
        Me.Controls.Add(Me.Label25)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.dtpmfgDt)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmRegenerateRE2"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmRegenerateRE2"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvRE2Data, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvL1dt, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lstUnloadMAG As System.Windows.Forms.ListBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtunit As System.Windows.Forms.TextBox
    Friend WithEvents txttotL1wt As System.Windows.Forms.TextBox
    Friend WithEvents txttotL3 As System.Windows.Forms.TextBox
    Friend WithEvents txttotL2 As System.Windows.Forms.TextBox
    Friend WithEvents txttotL1 As System.Windows.Forms.TextBox
    Friend WithEvents btnRE2csv As System.Windows.Forms.Button
    Friend WithEvents btnExcel As System.Windows.Forms.Button
    Friend WithEvents btnreset As System.Windows.Forms.Button
    Friend WithEvents btnFetchData As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvRE2Data As System.Windows.Forms.DataGridView
    Friend WithEvents cboPlantCode As System.Windows.Forms.ComboBox
    Friend WithEvents cboPlantName As System.Windows.Forms.ComboBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents txtBrandID As System.Windows.Forms.TextBox
    Friend WithEvents txtMAGCode As System.Windows.Forms.TextBox
    Friend WithEvents cboMAG As System.Windows.Forms.ComboBox
    Friend WithEvents cboBrandName As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents dgvL1dt As System.Windows.Forms.DataGridView
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents dtpmfgDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents sfdiag As System.Windows.Forms.SaveFileDialog
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents chkallbox As System.Windows.Forms.CheckBox
    Friend WithEvents lbltotcs As System.Windows.Forms.Label
    Friend WithEvents lblTcase As System.Windows.Forms.Label
    Friend WithEvents lblFcase As System.Windows.Forms.Label
    Friend WithEvents txtToCase As System.Windows.Forms.TextBox
    Friend WithEvents txtFromCase As System.Windows.Forms.TextBox
End Class
