<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmTransportMaster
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmTransportMaster))
        Me.Label19 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.cboTahsil = New System.Windows.Forms.ComboBox
        Me.Label28 = New System.Windows.Forms.Label
        Me.Label27 = New System.Windows.Forms.Label
        Me.cboDistrict = New System.Windows.Forms.ComboBox
        Me.Label26 = New System.Windows.Forms.Label
        Me.Label25 = New System.Windows.Forms.Label
        Me.cbocity = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label18 = New System.Windows.Forms.Label
        Me.btnaddState = New System.Windows.Forms.Button
        Me.cbostate = New System.Windows.Forms.ComboBox
        Me.rtxtaddr = New System.Windows.Forms.RichTextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.btnupdM = New System.Windows.Forms.Button
        Me.btnclrM = New System.Windows.Forms.Button
        Me.btnremM = New System.Windows.Forms.Button
        Me.dgvMemberdetails = New System.Windows.Forms.DataGridView
        Me.btnaddM = New System.Windows.Forms.Button
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtmemconno = New System.Windows.Forms.TextBox
        Me.Label29 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.txtmememail = New System.Windows.Forms.TextBox
        Me.txtmemname = New System.Windows.Forms.TextBox
        Me.txttransname = New System.Windows.Forms.TextBox
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txttid = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.btnupdV = New System.Windows.Forms.Button
        Me.dgvVehicleDetails = New System.Windows.Forms.DataGridView
        Me.dtpvalidity = New System.Windows.Forms.DateTimePicker
        Me.txtvehicleno = New System.Windows.Forms.TextBox
        Me.btnclrV = New System.Windows.Forms.Button
        Me.btnremV = New System.Windows.Forms.Button
        Me.btnaddV = New System.Windows.Forms.Button
        Me.txtunit = New System.Windows.Forms.TextBox
        Me.txtwt = New System.Windows.Forms.TextBox
        Me.Label21 = New System.Windows.Forms.Label
        Me.txtlicno = New System.Windows.Forms.TextBox
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label24 = New System.Windows.Forms.Label
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label22 = New System.Windows.Forms.Label
        Me.pbsrch = New System.Windows.Forms.PictureBox
        Me.txtsrch = New System.Windows.Forms.TextBox
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.dgvTransM = New System.Windows.Forms.DataGridView
        Me.Label15 = New System.Windows.Forms.Label
        Me.btnexcel = New System.Windows.Forms.Button
        Me.btnclr = New System.Windows.Forms.Button
        Me.btndelete = New System.Windows.Forms.Button
        Me.btnupdate = New System.Windows.Forms.Button
        Me.btnadd = New System.Windows.Forms.Button
        Me.sfdiag = New System.Windows.Forms.SaveFileDialog
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvMemberdetails, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dgvVehicleDetails, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.pbsrch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox4.SuspendLayout()
        CType(Me.dgvTransM, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.ForeColor = System.Drawing.Color.Red
        Me.Label19.Location = New System.Drawing.Point(385, 53)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(16, 16)
        Me.Label19.TabIndex = 15
        Me.Label19.Text = "*"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.cboTahsil)
        Me.GroupBox2.Controls.Add(Me.Label28)
        Me.GroupBox2.Controls.Add(Me.Label27)
        Me.GroupBox2.Controls.Add(Me.cboDistrict)
        Me.GroupBox2.Controls.Add(Me.Label26)
        Me.GroupBox2.Controls.Add(Me.Label25)
        Me.GroupBox2.Controls.Add(Me.cbocity)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Controls.Add(Me.Label18)
        Me.GroupBox2.Controls.Add(Me.btnaddState)
        Me.GroupBox2.Controls.Add(Me.cbostate)
        Me.GroupBox2.Controls.Add(Me.rtxtaddr)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label17)
        Me.GroupBox2.Controls.Add(Me.Label16)
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(6, 77)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(512, 214)
        Me.GroupBox2.TabIndex = 18
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Contact Details"
        '
        'cboTahsil
        '
        Me.cboTahsil.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboTahsil.FormattingEnabled = True
        Me.cboTahsil.Location = New System.Drawing.Point(89, 183)
        Me.cboTahsil.Name = "cboTahsil"
        Me.cboTahsil.Size = New System.Drawing.Size(231, 24)
        Me.cboTahsil.TabIndex = 26
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.Location = New System.Drawing.Point(25, 186)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(49, 16)
        Me.Label28.TabIndex = 28
        Me.Label28.Text = "Tahsil:"
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.ForeColor = System.Drawing.Color.Red
        Me.Label27.Location = New System.Drawing.Point(70, 185)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(16, 16)
        Me.Label27.TabIndex = 27
        Me.Label27.Text = "*"
        '
        'cboDistrict
        '
        Me.cboDistrict.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboDistrict.FormattingEnabled = True
        Me.cboDistrict.Location = New System.Drawing.Point(90, 122)
        Me.cboDistrict.Name = "cboDistrict"
        Me.cboDistrict.Size = New System.Drawing.Size(231, 24)
        Me.cboDistrict.TabIndex = 23
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(14, 124)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(60, 16)
        Me.Label26.TabIndex = 25
        Me.Label26.Text = "District:"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.ForeColor = System.Drawing.Color.Red
        Me.Label25.Location = New System.Drawing.Point(70, 124)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(16, 16)
        Me.Label25.TabIndex = 24
        Me.Label25.Text = "*"
        '
        'cbocity
        '
        Me.cbocity.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbocity.FormattingEnabled = True
        Me.cbocity.Location = New System.Drawing.Point(90, 152)
        Me.cbocity.Name = "cbocity"
        Me.cbocity.Size = New System.Drawing.Size(231, 24)
        Me.cbocity.TabIndex = 22
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(37, 155)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(38, 16)
        Me.Label6.TabIndex = 20
        Me.Label6.Text = "City:"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.Red
        Me.Label18.Location = New System.Drawing.Point(71, 154)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(16, 16)
        Me.Label18.TabIndex = 21
        Me.Label18.Text = "*"
        '
        'btnaddState
        '
        Me.btnaddState.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.masterDt
        Me.btnaddState.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnaddState.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnaddState.Location = New System.Drawing.Point(327, 90)
        Me.btnaddState.Name = "btnaddState"
        Me.btnaddState.Size = New System.Drawing.Size(29, 26)
        Me.btnaddState.TabIndex = 13
        Me.btnaddState.UseVisualStyleBackColor = True
        '
        'cbostate
        '
        Me.cbostate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbostate.FormattingEnabled = True
        Me.cbostate.Location = New System.Drawing.Point(90, 90)
        Me.cbostate.Name = "cbostate"
        Me.cbostate.Size = New System.Drawing.Size(231, 24)
        Me.cbostate.TabIndex = 10
        '
        'rtxtaddr
        '
        Me.rtxtaddr.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.rtxtaddr.Location = New System.Drawing.Point(90, 20)
        Me.rtxtaddr.Name = "rtxtaddr"
        Me.rtxtaddr.Size = New System.Drawing.Size(408, 65)
        Me.rtxtaddr.TabIndex = 9
        Me.rtxtaddr.Text = ""
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(26, 93)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(49, 16)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "State:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(8, 22)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(67, 16)
        Me.Label3.TabIndex = 8
        Me.Label3.Text = "Address:"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.ForeColor = System.Drawing.Color.Red
        Me.Label17.Location = New System.Drawing.Point(71, 93)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(16, 16)
        Me.Label17.TabIndex = 8
        Me.Label17.Text = "*"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.Red
        Me.Label16.Location = New System.Drawing.Point(71, 21)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(16, 16)
        Me.Label16.TabIndex = 8
        Me.Label16.Text = "*"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.btnupdM)
        Me.GroupBox1.Controls.Add(Me.btnclrM)
        Me.GroupBox1.Controls.Add(Me.btnremM)
        Me.GroupBox1.Controls.Add(Me.dgvMemberdetails)
        Me.GroupBox1.Controls.Add(Me.btnaddM)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.txtmemconno)
        Me.GroupBox1.Controls.Add(Me.Label29)
        Me.GroupBox1.Controls.Add(Me.Label20)
        Me.GroupBox1.Controls.Add(Me.txtmememail)
        Me.GroupBox1.Controls.Add(Me.txtmemname)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(523, 77)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(494, 221)
        Me.GroupBox1.TabIndex = 17
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Contact Member Details"
        '
        'btnupdM
        '
        Me.btnupdM.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.udpM
        Me.btnupdM.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnupdM.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnupdM.Location = New System.Drawing.Point(415, 82)
        Me.btnupdM.Name = "btnupdM"
        Me.btnupdM.Size = New System.Drawing.Size(33, 30)
        Me.btnupdM.TabIndex = 113
        Me.btnupdM.UseVisualStyleBackColor = True
        '
        'btnclrM
        '
        Me.btnclrM.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.clr
        Me.btnclrM.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclrM.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclrM.Location = New System.Drawing.Point(453, 81)
        Me.btnclrM.Name = "btnclrM"
        Me.btnclrM.Size = New System.Drawing.Size(33, 30)
        Me.btnclrM.TabIndex = 12
        Me.btnclrM.UseVisualStyleBackColor = True
        '
        'btnremM
        '
        Me.btnremM.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.remM
        Me.btnremM.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnremM.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnremM.Location = New System.Drawing.Point(377, 82)
        Me.btnremM.Name = "btnremM"
        Me.btnremM.Size = New System.Drawing.Size(33, 30)
        Me.btnremM.TabIndex = 12
        Me.btnremM.UseVisualStyleBackColor = True
        '
        'dgvMemberdetails
        '
        Me.dgvMemberdetails.AllowUserToAddRows = False
        Me.dgvMemberdetails.AllowUserToDeleteRows = False
        Me.dgvMemberdetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvMemberdetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvMemberdetails.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvMemberdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvMemberdetails.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvMemberdetails.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvMemberdetails.Location = New System.Drawing.Point(6, 115)
        Me.dgvMemberdetails.Name = "dgvMemberdetails"
        Me.dgvMemberdetails.ReadOnly = True
        Me.dgvMemberdetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvMemberdetails.Size = New System.Drawing.Size(481, 99)
        Me.dgvMemberdetails.TabIndex = 10
        '
        'btnaddM
        '
        Me.btnaddM.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.add1
        Me.btnaddM.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnaddM.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnaddM.Location = New System.Drawing.Point(339, 81)
        Me.btnaddM.Name = "btnaddM"
        Me.btnaddM.Size = New System.Drawing.Size(33, 30)
        Me.btnaddM.TabIndex = 12
        Me.btnaddM.UseVisualStyleBackColor = True
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(11, 78)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(88, 16)
        Me.Label9.TabIndex = 8
        Me.Label9.Text = "Contact No.:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(54, 52)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(45, 16)
        Me.Label8.TabIndex = 8
        Me.Label8.Text = "Email:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(52, 25)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(48, 16)
        Me.Label7.TabIndex = 8
        Me.Label7.Text = "Name:"
        '
        'txtmemconno
        '
        Me.txtmemconno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtmemconno.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmemconno.Location = New System.Drawing.Point(115, 75)
        Me.txtmemconno.Name = "txtmemconno"
        Me.txtmemconno.Size = New System.Drawing.Size(212, 23)
        Me.txtmemconno.TabIndex = 11
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label29.ForeColor = System.Drawing.Color.Red
        Me.Label29.Location = New System.Drawing.Point(97, 79)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(16, 16)
        Me.Label29.TabIndex = 8
        Me.Label29.Text = "*"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.Red
        Me.Label20.Location = New System.Drawing.Point(97, 24)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(16, 16)
        Me.Label20.TabIndex = 8
        Me.Label20.Text = "*"
        '
        'txtmememail
        '
        Me.txtmememail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtmememail.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmememail.Location = New System.Drawing.Point(115, 48)
        Me.txtmememail.Name = "txtmememail"
        Me.txtmememail.Size = New System.Drawing.Size(363, 23)
        Me.txtmememail.TabIndex = 10
        '
        'txtmemname
        '
        Me.txtmemname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtmemname.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtmemname.Location = New System.Drawing.Point(115, 21)
        Me.txtmemname.Name = "txtmemname"
        Me.txtmemname.Size = New System.Drawing.Size(363, 23)
        Me.txtmemname.TabIndex = 9
        '
        'txttransname
        '
        Me.txttransname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txttransname.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttransname.Location = New System.Drawing.Point(403, 50)
        Me.txttransname.Name = "txttransname"
        Me.txttransname.Size = New System.Drawing.Size(611, 23)
        Me.txttransname.TabIndex = 11
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.masterDt
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(4, 5)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(36, 37)
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(274, 54)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(116, 16)
        Me.Label1.TabIndex = 16
        Me.Label1.Text = "Transport Name:"
        '
        'txttid
        '
        Me.txttid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txttid.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttid.Location = New System.Drawing.Point(97, 50)
        Me.txttid.Name = "txttid"
        Me.txttid.ReadOnly = True
        Me.txttid.Size = New System.Drawing.Size(64, 23)
        Me.txttid.TabIndex = 14
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(45, 14)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(188, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "TRANSPORT-MASTER"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(4, 54)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(95, 16)
        Me.Label4.TabIndex = 13
        Me.Label4.Text = "Transport ID:"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(-1, -2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1038, 48)
        Me.Panel1.TabIndex = 12
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.btnupdV)
        Me.GroupBox3.Controls.Add(Me.dgvVehicleDetails)
        Me.GroupBox3.Controls.Add(Me.dtpvalidity)
        Me.GroupBox3.Controls.Add(Me.txtvehicleno)
        Me.GroupBox3.Controls.Add(Me.btnclrV)
        Me.GroupBox3.Controls.Add(Me.btnremV)
        Me.GroupBox3.Controls.Add(Me.btnaddV)
        Me.GroupBox3.Controls.Add(Me.txtunit)
        Me.GroupBox3.Controls.Add(Me.txtwt)
        Me.GroupBox3.Controls.Add(Me.Label21)
        Me.GroupBox3.Controls.Add(Me.txtlicno)
        Me.GroupBox3.Controls.Add(Me.Label14)
        Me.GroupBox3.Controls.Add(Me.Label12)
        Me.GroupBox3.Controls.Add(Me.Label13)
        Me.GroupBox3.Controls.Add(Me.Label11)
        Me.GroupBox3.Controls.Add(Me.Label10)
        Me.GroupBox3.Controls.Add(Me.Label24)
        Me.GroupBox3.Controls.Add(Me.Label23)
        Me.GroupBox3.Controls.Add(Me.Label22)
        Me.GroupBox3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(7, 294)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(511, 223)
        Me.GroupBox3.TabIndex = 19
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Vehicle License Details"
        '
        'btnupdV
        '
        Me.btnupdV.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.updL
        Me.btnupdV.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnupdV.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnupdV.Location = New System.Drawing.Point(433, 107)
        Me.btnupdV.Name = "btnupdV"
        Me.btnupdV.Size = New System.Drawing.Size(33, 30)
        Me.btnupdV.TabIndex = 112
        Me.btnupdV.UseVisualStyleBackColor = True
        '
        'dgvVehicleDetails
        '
        Me.dgvVehicleDetails.AllowUserToAddRows = False
        Me.dgvVehicleDetails.AllowUserToDeleteRows = False
        Me.dgvVehicleDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvVehicleDetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvVehicleDetails.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvVehicleDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvVehicleDetails.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvVehicleDetails.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvVehicleDetails.Location = New System.Drawing.Point(7, 142)
        Me.dgvVehicleDetails.Name = "dgvVehicleDetails"
        Me.dgvVehicleDetails.ReadOnly = True
        Me.dgvVehicleDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvVehicleDetails.Size = New System.Drawing.Size(496, 77)
        Me.dgvVehicleDetails.TabIndex = 10
        '
        'dtpvalidity
        '
        Me.dtpvalidity.Location = New System.Drawing.Point(110, 84)
        Me.dtpvalidity.Name = "dtpvalidity"
        Me.dtpvalidity.Size = New System.Drawing.Size(134, 23)
        Me.dtpvalidity.TabIndex = 10
        '
        'txtvehicleno
        '
        Me.txtvehicleno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtvehicleno.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtvehicleno.Location = New System.Drawing.Point(108, 27)
        Me.txtvehicleno.Name = "txtvehicleno"
        Me.txtvehicleno.Size = New System.Drawing.Size(198, 23)
        Me.txtvehicleno.TabIndex = 9
        '
        'btnclrV
        '
        Me.btnclrV.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.clr
        Me.btnclrV.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclrV.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclrV.Location = New System.Drawing.Point(470, 107)
        Me.btnclrV.Name = "btnclrV"
        Me.btnclrV.Size = New System.Drawing.Size(33, 30)
        Me.btnclrV.TabIndex = 12
        Me.btnclrV.UseVisualStyleBackColor = True
        '
        'btnremV
        '
        Me.btnremV.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.removeL
        Me.btnremV.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnremV.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnremV.Location = New System.Drawing.Point(396, 106)
        Me.btnremV.Name = "btnremV"
        Me.btnremV.Size = New System.Drawing.Size(33, 30)
        Me.btnremV.TabIndex = 12
        Me.btnremV.UseVisualStyleBackColor = True
        '
        'btnaddV
        '
        Me.btnaddV.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.adl
        Me.btnaddV.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnaddV.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnaddV.Location = New System.Drawing.Point(359, 106)
        Me.btnaddV.Name = "btnaddV"
        Me.btnaddV.Size = New System.Drawing.Size(33, 30)
        Me.btnaddV.TabIndex = 12
        Me.btnaddV.UseVisualStyleBackColor = True
        '
        'txtunit
        '
        Me.txtunit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtunit.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtunit.Location = New System.Drawing.Point(281, 113)
        Me.txtunit.Name = "txtunit"
        Me.txtunit.ReadOnly = True
        Me.txtunit.Size = New System.Drawing.Size(43, 23)
        Me.txtunit.TabIndex = 9
        Me.txtunit.Text = "Kgs"
        '
        'txtwt
        '
        Me.txtwt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtwt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtwt.Location = New System.Drawing.Point(110, 113)
        Me.txtwt.Name = "txtwt"
        Me.txtwt.Size = New System.Drawing.Size(120, 23)
        Me.txtwt.TabIndex = 9
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Red
        Me.Label21.Location = New System.Drawing.Point(91, 30)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(16, 16)
        Me.Label21.TabIndex = 8
        Me.Label21.Text = "*"
        '
        'txtlicno
        '
        Me.txtlicno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtlicno.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtlicno.Location = New System.Drawing.Point(108, 56)
        Me.txtlicno.Name = "txtlicno"
        Me.txtlicno.Size = New System.Drawing.Size(300, 23)
        Me.txtlicno.TabIndex = 9
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(242, 118)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(38, 16)
        Me.Label14.TabIndex = 8
        Me.Label14.Text = "Unit:"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(12, 31)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(83, 16)
        Me.Label12.TabIndex = 8
        Me.Label12.Text = "Vehicle No.:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(36, 116)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(59, 16)
        Me.Label13.TabIndex = 8
        Me.Label13.Text = "Weight:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(34, 89)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(61, 16)
        Me.Label11.TabIndex = 8
        Me.Label11.Text = "Validity:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(10, 60)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(85, 16)
        Me.Label10.TabIndex = 8
        Me.Label10.Text = "License No.:"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.ForeColor = System.Drawing.Color.Red
        Me.Label24.Location = New System.Drawing.Point(91, 116)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(16, 16)
        Me.Label24.TabIndex = 8
        Me.Label24.Text = "*"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.ForeColor = System.Drawing.Color.Red
        Me.Label23.Location = New System.Drawing.Point(91, 88)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(16, 16)
        Me.Label23.TabIndex = 8
        Me.Label23.Text = "*"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.ForeColor = System.Drawing.Color.Red
        Me.Label22.Location = New System.Drawing.Point(91, 60)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(16, 16)
        Me.Label22.TabIndex = 8
        Me.Label22.Text = "*"
        '
        'pbsrch
        '
        Me.pbsrch.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.srch1
        Me.pbsrch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pbsrch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.pbsrch.Location = New System.Drawing.Point(988, 495)
        Me.pbsrch.Name = "pbsrch"
        Me.pbsrch.Size = New System.Drawing.Size(23, 23)
        Me.pbsrch.TabIndex = 24
        Me.pbsrch.TabStop = False
        '
        'txtsrch
        '
        Me.txtsrch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsrch.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsrch.Location = New System.Drawing.Point(581, 496)
        Me.txtsrch.Name = "txtsrch"
        Me.txtsrch.Size = New System.Drawing.Size(404, 23)
        Me.txtsrch.TabIndex = 23
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.dgvTransM)
        Me.GroupBox4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.Location = New System.Drawing.Point(6, 523)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(1011, 139)
        Me.GroupBox4.TabIndex = 22
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Transporter Data"
        '
        'dgvTransM
        '
        Me.dgvTransM.AllowUserToAddRows = False
        Me.dgvTransM.AllowUserToDeleteRows = False
        Me.dgvTransM.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvTransM.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvTransM.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvTransM.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvTransM.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvTransM.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvTransM.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvTransM.Location = New System.Drawing.Point(3, 19)
        Me.dgvTransM.Name = "dgvTransM"
        Me.dgvTransM.ReadOnly = True
        Me.dgvTransM.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTransM.Size = New System.Drawing.Size(1005, 117)
        Me.dgvTransM.TabIndex = 10
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(524, 499)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(58, 16)
        Me.Label15.TabIndex = 21
        Me.Label15.Text = "Search:"
        '
        'btnexcel
        '
        Me.btnexcel.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.excel
        Me.btnexcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnexcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnexcel.Location = New System.Drawing.Point(855, 396)
        Me.btnexcel.Name = "btnexcel"
        Me.btnexcel.Size = New System.Drawing.Size(43, 47)
        Me.btnexcel.TabIndex = 28
        Me.btnexcel.UseVisualStyleBackColor = True
        '
        'btnclr
        '
        Me.btnclr.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.clr
        Me.btnclr.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclr.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclr.Location = New System.Drawing.Point(806, 396)
        Me.btnclr.Name = "btnclr"
        Me.btnclr.Size = New System.Drawing.Size(42, 47)
        Me.btnclr.TabIndex = 29
        Me.btnclr.UseVisualStyleBackColor = True
        '
        'btndelete
        '
        Me.btndelete.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.delete
        Me.btndelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btndelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btndelete.Location = New System.Drawing.Point(756, 397)
        Me.btndelete.Name = "btndelete"
        Me.btndelete.Size = New System.Drawing.Size(42, 47)
        Me.btndelete.TabIndex = 25
        Me.btndelete.UseVisualStyleBackColor = True
        '
        'btnupdate
        '
        Me.btnupdate.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.upd
        Me.btnupdate.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnupdate.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnupdate.Location = New System.Drawing.Point(707, 397)
        Me.btnupdate.Name = "btnupdate"
        Me.btnupdate.Size = New System.Drawing.Size(42, 47)
        Me.btnupdate.TabIndex = 26
        Me.btnupdate.UseVisualStyleBackColor = True
        '
        'btnadd
        '
        Me.btnadd.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.add
        Me.btnadd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnadd.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnadd.Location = New System.Drawing.Point(658, 397)
        Me.btnadd.Name = "btnadd"
        Me.btnadd.Size = New System.Drawing.Size(42, 47)
        Me.btnadd.TabIndex = 27
        Me.btnadd.UseVisualStyleBackColor = True
        '
        'frmTransportMaster
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(1022, 665)
        Me.Controls.Add(Me.btnexcel)
        Me.Controls.Add(Me.btnclr)
        Me.Controls.Add(Me.btndelete)
        Me.Controls.Add(Me.btnupdate)
        Me.Controls.Add(Me.btnadd)
        Me.Controls.Add(Me.pbsrch)
        Me.Controls.Add(Me.txtsrch)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.Label19)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txttransname)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txttid)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmTransportMaster"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Transport Master"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.dgvMemberdetails, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        CType(Me.dgvVehicleDetails, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.pbsrch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.dgvTransM, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label19 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents cbostate As System.Windows.Forms.ComboBox
    Friend WithEvents rtxtaddr As System.Windows.Forms.RichTextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnclrM As System.Windows.Forms.Button
    Friend WithEvents btnremM As System.Windows.Forms.Button
    Friend WithEvents dgvMemberdetails As System.Windows.Forms.DataGridView
    Friend WithEvents btnaddM As System.Windows.Forms.Button
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtmemconno As System.Windows.Forms.TextBox
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtmememail As System.Windows.Forms.TextBox
    Friend WithEvents txtmemname As System.Windows.Forms.TextBox
    Friend WithEvents txttransname As System.Windows.Forms.TextBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txttid As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvVehicleDetails As System.Windows.Forms.DataGridView
    Friend WithEvents dtpvalidity As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtvehicleno As System.Windows.Forms.TextBox
    Friend WithEvents btnclrV As System.Windows.Forms.Button
    Friend WithEvents btnremV As System.Windows.Forms.Button
    Friend WithEvents btnaddV As System.Windows.Forms.Button
    Friend WithEvents txtunit As System.Windows.Forms.TextBox
    Friend WithEvents txtwt As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents txtlicno As System.Windows.Forms.TextBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents pbsrch As System.Windows.Forms.PictureBox
    Friend WithEvents txtsrch As System.Windows.Forms.TextBox
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvTransM As System.Windows.Forms.DataGridView
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents btnexcel As System.Windows.Forms.Button
    Friend WithEvents btnclr As System.Windows.Forms.Button
    Friend WithEvents btndelete As System.Windows.Forms.Button
    Friend WithEvents btnupdate As System.Windows.Forms.Button
    Friend WithEvents btnadd As System.Windows.Forms.Button
    Friend WithEvents btnaddState As System.Windows.Forms.Button
    Friend WithEvents btnupdV As System.Windows.Forms.Button
    Friend WithEvents btnupdM As System.Windows.Forms.Button
    Friend WithEvents sfdiag As System.Windows.Forms.SaveFileDialog
    Friend WithEvents cboTahsil As System.Windows.Forms.ComboBox
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents cboDistrict As System.Windows.Forms.ComboBox
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents cbocity As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label29 As System.Windows.Forms.Label
End Class
