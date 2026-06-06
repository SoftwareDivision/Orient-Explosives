<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRE11SDFGeneration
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRE11SDFGeneration))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label1 = New System.Windows.Forms.Label
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.cbocustname = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.cboIndentNo = New System.Windows.Forms.ComboBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dgvPrdDetails = New System.Windows.Forms.DataGridView
        Me.Column1 = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.btnSDFgen = New System.Windows.Forms.Button
        Me.btnclr = New System.Windows.Forms.Button
        Me.Label6 = New System.Windows.Forms.Label
        Me.pgbDLD = New System.Windows.Forms.ProgressBar
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtloadqty = New System.Windows.Forms.TextBox
        Me.btnmodify = New System.Windows.Forms.Button
        Me.btnresetLDsheet = New System.Windows.Forms.Button
        Me.gbtrans = New System.Windows.Forms.GroupBox
        Me.chkDD = New System.Windows.Forms.CheckBox
        Me.dtpvalidity = New System.Windows.Forms.DateTimePicker
        Me.Label12 = New System.Windows.Forms.Label
        Me.btnaddTrans = New System.Windows.Forms.Button
        Me.Label14 = New System.Windows.Forms.Label
        Me.cboTruck = New System.Windows.Forms.ComboBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label19 = New System.Windows.Forms.Label
        Me.cboTransporter = New System.Windows.Forms.ComboBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtTransTruckLic = New System.Windows.Forms.TextBox
        Me.Label17 = New System.Windows.Forms.Label
        Me.btnstock = New System.Windows.Forms.Button
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvPrdDetails, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbtrans.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Location = New System.Drawing.Point(-2, -4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(880, 60)
        Me.Panel1.TabIndex = 57
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(56, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(374, 19)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "RE11 INDENT LOADING SHEET GENERATION"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.d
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
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Red
        Me.Label3.Location = New System.Drawing.Point(132, 66)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(16, 16)
        Me.Label3.TabIndex = 64
        Me.Label3.Text = "*"
        '
        'cbocustname
        '
        Me.cbocustname.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbocustname.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbocustname.BackColor = System.Drawing.Color.White
        Me.cbocustname.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbocustname.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbocustname.ForeColor = System.Drawing.Color.Black
        Me.cbocustname.FormattingEnabled = True
        Me.cbocustname.Items.AddRange(New Object() {"--Select--"})
        Me.cbocustname.Location = New System.Drawing.Point(151, 63)
        Me.cbocustname.Name = "cbocustname"
        Me.cbocustname.Size = New System.Drawing.Size(419, 24)
        Me.cbocustname.TabIndex = 62
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(24, 67)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(114, 16)
        Me.Label2.TabIndex = 63
        Me.Label2.Text = "Customer Name:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(16, 99)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(122, 16)
        Me.Label4.TabIndex = 63
        Me.Label4.Text = "RE-11 Indent No.:"
        '
        'cboIndentNo
        '
        Me.cboIndentNo.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboIndentNo.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboIndentNo.BackColor = System.Drawing.Color.White
        Me.cboIndentNo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboIndentNo.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboIndentNo.ForeColor = System.Drawing.Color.Black
        Me.cboIndentNo.FormattingEnabled = True
        Me.cboIndentNo.Items.AddRange(New Object() {"--Select--"})
        Me.cboIndentNo.Location = New System.Drawing.Point(150, 95)
        Me.cboIndentNo.Name = "cboIndentNo"
        Me.cboIndentNo.Size = New System.Drawing.Size(217, 24)
        Me.cboIndentNo.TabIndex = 62
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Red
        Me.Label5.Location = New System.Drawing.Point(132, 98)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(16, 16)
        Me.Label5.TabIndex = 64
        Me.Label5.Text = "*"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvPrdDetails)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(6, 286)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(848, 157)
        Me.GroupBox1.TabIndex = 65
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Select RE-11 Indent Product to load to selected truck:"
        '
        'dgvPrdDetails
        '
        Me.dgvPrdDetails.AllowUserToAddRows = False
        Me.dgvPrdDetails.AllowUserToDeleteRows = False
        Me.dgvPrdDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvPrdDetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvPrdDetails.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvPrdDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvPrdDetails.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvPrdDetails.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvPrdDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvPrdDetails.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.dgvPrdDetails.Location = New System.Drawing.Point(3, 19)
        Me.dgvPrdDetails.Name = "dgvPrdDetails"
        Me.dgvPrdDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPrdDetails.Size = New System.Drawing.Size(842, 135)
        Me.dgvPrdDetails.TabIndex = 12
        '
        'Column1
        '
        Me.Column1.HeaderText = "Select"
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 54
        '
        'btnSDFgen
        '
        Me.btnSDFgen.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSDFgen.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSDFgen.Location = New System.Drawing.Point(627, 137)
        Me.btnSDFgen.Name = "btnSDFgen"
        Me.btnSDFgen.Size = New System.Drawing.Size(227, 40)
        Me.btnSDFgen.TabIndex = 66
        Me.btnSDFgen.Text = "Generate Loading Sheet"
        Me.btnSDFgen.UseVisualStyleBackColor = True
        '
        'btnclr
        '
        Me.btnclr.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclr.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclr.Location = New System.Drawing.Point(683, 183)
        Me.btnclr.Name = "btnclr"
        Me.btnclr.Size = New System.Drawing.Size(103, 40)
        Me.btnclr.TabIndex = 66
        Me.btnclr.Text = "Clear"
        Me.btnclr.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(194, 495)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(71, 16)
        Me.Label6.TabIndex = 68
        Me.Label6.Text = "Progress:"
        '
        'pgbDLD
        '
        Me.pgbDLD.Location = New System.Drawing.Point(268, 492)
        Me.pgbDLD.Name = "pgbDLD"
        Me.pgbDLD.Size = New System.Drawing.Size(471, 23)
        Me.pgbDLD.TabIndex = 67
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(8, 454)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(108, 18)
        Me.Label8.TabIndex = 63
        Me.Label8.Text = "Loading Qty.:"
        '
        'txtloadqty
        '
        Me.txtloadqty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtloadqty.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtloadqty.Location = New System.Drawing.Point(118, 450)
        Me.txtloadqty.Name = "txtloadqty"
        Me.txtloadqty.Size = New System.Drawing.Size(142, 26)
        Me.txtloadqty.TabIndex = 69
        '
        'btnmodify
        '
        Me.btnmodify.Enabled = False
        Me.btnmodify.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnmodify.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnmodify.Location = New System.Drawing.Point(266, 449)
        Me.btnmodify.Name = "btnmodify"
        Me.btnmodify.Size = New System.Drawing.Size(88, 30)
        Me.btnmodify.TabIndex = 66
        Me.btnmodify.Text = "Modify"
        Me.btnmodify.UseVisualStyleBackColor = True
        '
        'btnresetLDsheet
        '
        Me.btnresetLDsheet.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnresetLDsheet.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnresetLDsheet.Location = New System.Drawing.Point(627, 229)
        Me.btnresetLDsheet.Name = "btnresetLDsheet"
        Me.btnresetLDsheet.Size = New System.Drawing.Size(227, 40)
        Me.btnresetLDsheet.TabIndex = 66
        Me.btnresetLDsheet.Text = "Reset Loading Sheet"
        Me.btnresetLDsheet.UseVisualStyleBackColor = True
        '
        'gbtrans
        '
        Me.gbtrans.Controls.Add(Me.chkDD)
        Me.gbtrans.Controls.Add(Me.dtpvalidity)
        Me.gbtrans.Controls.Add(Me.Label12)
        Me.gbtrans.Controls.Add(Me.btnaddTrans)
        Me.gbtrans.Controls.Add(Me.Label14)
        Me.gbtrans.Controls.Add(Me.cboTruck)
        Me.gbtrans.Controls.Add(Me.Label13)
        Me.gbtrans.Controls.Add(Me.Label19)
        Me.gbtrans.Controls.Add(Me.cboTransporter)
        Me.gbtrans.Controls.Add(Me.Label15)
        Me.gbtrans.Controls.Add(Me.txtTransTruckLic)
        Me.gbtrans.Controls.Add(Me.Label17)
        Me.gbtrans.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbtrans.Location = New System.Drawing.Point(7, 127)
        Me.gbtrans.Name = "gbtrans"
        Me.gbtrans.Size = New System.Drawing.Size(602, 147)
        Me.gbtrans.TabIndex = 100
        Me.gbtrans.TabStop = False
        Me.gbtrans.Text = "Transport Details:"
        '
        'chkDD
        '
        Me.chkDD.AutoSize = True
        Me.chkDD.Location = New System.Drawing.Point(289, 55)
        Me.chkDD.Name = "chkDD"
        Me.chkDD.Size = New System.Drawing.Size(126, 20)
        Me.chkDD.TabIndex = 101
        Me.chkDD.Text = "Direct Dispatch"
        Me.chkDD.UseVisualStyleBackColor = True
        '
        'dtpvalidity
        '
        Me.dtpvalidity.CalendarMonthBackground = System.Drawing.SystemColors.ControlLight
        Me.dtpvalidity.Enabled = False
        Me.dtpvalidity.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpvalidity.Location = New System.Drawing.Point(149, 113)
        Me.dtpvalidity.Name = "dtpvalidity"
        Me.dtpvalidity.Size = New System.Drawing.Size(134, 23)
        Me.dtpvalidity.TabIndex = 98
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Red
        Me.Label12.Location = New System.Drawing.Point(132, 24)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(16, 16)
        Me.Label12.TabIndex = 61
        Me.Label12.Text = "*"
        '
        'btnaddTrans
        '
        Me.btnaddTrans.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.masterDt
        Me.btnaddTrans.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnaddTrans.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnaddTrans.Location = New System.Drawing.Point(567, 21)
        Me.btnaddTrans.Name = "btnaddTrans"
        Me.btnaddTrans.Size = New System.Drawing.Size(28, 25)
        Me.btnaddTrans.TabIndex = 97
        Me.btnaddTrans.UseVisualStyleBackColor = True
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.Red
        Me.Label14.Location = New System.Drawing.Point(132, 55)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(16, 16)
        Me.Label14.TabIndex = 61
        Me.Label14.Text = "*"
        '
        'cboTruck
        '
        Me.cboTruck.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboTruck.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboTruck.BackColor = System.Drawing.Color.White
        Me.cboTruck.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboTruck.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboTruck.ForeColor = System.Drawing.Color.Black
        Me.cboTruck.FormattingEnabled = True
        Me.cboTruck.Items.AddRange(New Object() {"--Select--"})
        Me.cboTruck.Location = New System.Drawing.Point(149, 51)
        Me.cboTruck.Name = "cboTruck"
        Me.cboTruck.Size = New System.Drawing.Size(134, 24)
        Me.cboTruck.TabIndex = 96
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(5, 25)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(130, 16)
        Me.Label13.TabIndex = 60
        Me.Label13.Text = "Transporter Name:"
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(74, 116)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(61, 16)
        Me.Label19.TabIndex = 60
        Me.Label19.Text = "Validity:"
        '
        'cboTransporter
        '
        Me.cboTransporter.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboTransporter.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboTransporter.BackColor = System.Drawing.Color.White
        Me.cboTransporter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboTransporter.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboTransporter.ForeColor = System.Drawing.Color.Black
        Me.cboTransporter.FormattingEnabled = True
        Me.cboTransporter.Items.AddRange(New Object() {"--Select--"})
        Me.cboTransporter.Location = New System.Drawing.Point(149, 21)
        Me.cboTransporter.Name = "cboTransporter"
        Me.cboTransporter.Size = New System.Drawing.Size(414, 24)
        Me.cboTransporter.TabIndex = 96
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(63, 54)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(72, 16)
        Me.Label15.TabIndex = 60
        Me.Label15.Text = "Truck No.:"
        '
        'txtTransTruckLic
        '
        Me.txtTransTruckLic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtTransTruckLic.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtTransTruckLic.Location = New System.Drawing.Point(149, 83)
        Me.txtTransTruckLic.Name = "txtTransTruckLic"
        Me.txtTransTruckLic.ReadOnly = True
        Me.txtTransTruckLic.Size = New System.Drawing.Size(264, 23)
        Me.txtTransTruckLic.TabIndex = 62
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(50, 85)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(85, 16)
        Me.Label17.TabIndex = 60
        Me.Label17.Text = "License No.:"
        '
        'btnstock
        '
        Me.btnstock.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.stcokcheck1
        Me.btnstock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnstock.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnstock.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnstock.Location = New System.Drawing.Point(735, 64)
        Me.btnstock.Name = "btnstock"
        Me.btnstock.Size = New System.Drawing.Size(51, 47)
        Me.btnstock.TabIndex = 66
        Me.btnstock.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.ck3r
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Location = New System.Drawing.Point(793, 63)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(61, 57)
        Me.PictureBox1.TabIndex = 58
        Me.PictureBox1.TabStop = False
        '
        'frmRE11SDFGeneration
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(863, 527)
        Me.Controls.Add(Me.gbtrans)
        Me.Controls.Add(Me.txtloadqty)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.pgbDLD)
        Me.Controls.Add(Me.btnmodify)
        Me.Controls.Add(Me.btnresetLDsheet)
        Me.Controls.Add(Me.btnstock)
        Me.Controls.Add(Me.btnclr)
        Me.Controls.Add(Me.btnSDFgen)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.cboIndentNo)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.cbocustname)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmRE11SDFGeneration"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "RE11 SDF Generation"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvPrdDetails, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbtrans.ResumeLayout(False)
        Me.gbtrans.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cbocustname As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents cboIndentNo As System.Windows.Forms.ComboBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvPrdDetails As System.Windows.Forms.DataGridView
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents btnSDFgen As System.Windows.Forms.Button
    Friend WithEvents btnclr As System.Windows.Forms.Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents pgbDLD As System.Windows.Forms.ProgressBar
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtloadqty As System.Windows.Forms.TextBox
    Friend WithEvents btnmodify As System.Windows.Forms.Button
    Friend WithEvents btnresetLDsheet As System.Windows.Forms.Button
    Friend WithEvents gbtrans As System.Windows.Forms.GroupBox
    Friend WithEvents dtpvalidity As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents btnaddTrans As System.Windows.Forms.Button
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents cboTruck As System.Windows.Forms.ComboBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents cboTransporter As System.Windows.Forms.ComboBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtTransTruckLic As System.Windows.Forms.TextBox
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents btnstock As System.Windows.Forms.Button
    Friend WithEvents chkDD As System.Windows.Forms.CheckBox
End Class
