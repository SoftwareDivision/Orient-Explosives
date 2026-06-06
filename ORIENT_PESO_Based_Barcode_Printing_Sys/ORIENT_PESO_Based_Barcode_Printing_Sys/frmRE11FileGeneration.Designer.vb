<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRE11FileGeneration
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRE11FileGeneration))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtIndentNo = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.cbocustname = New System.Windows.Forms.ComboBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.cboConPerson = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtConno = New System.Windows.Forms.TextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.cboCustLicense = New System.Windows.Forms.ComboBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.Label34 = New System.Windows.Forms.Label
        Me.Label36 = New System.Windows.Forms.Label
        Me.dtpPESORE11Dt = New System.Windows.Forms.DateTimePicker
        Me.dtpIndentDt = New System.Windows.Forms.DateTimePicker
        Me.gbPrd = New System.Windows.Forms.GroupBox
        Me.cboProductSize = New System.Windows.Forms.ComboBox
        Me.cboBrandName = New System.Windows.Forms.ComboBox
        Me.cboptypecode = New System.Windows.Forms.ComboBox
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.btnClrP = New System.Windows.Forms.Button
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.dgvPrdDetails = New System.Windows.Forms.DataGridView
        Me.txtreqWt = New System.Windows.Forms.TextBox
        Me.Label31 = New System.Windows.Forms.Label
        Me.txtL1netwt = New System.Windows.Forms.TextBox
        Me.Label35 = New System.Windows.Forms.Label
        Me.txtreqUnit = New System.Windows.Forms.TextBox
        Me.txtdiv = New System.Windows.Forms.TextBox
        Me.txtL1unit = New System.Windows.Forms.TextBox
        Me.Label30 = New System.Windows.Forms.Label
        Me.txtclass = New System.Windows.Forms.TextBox
        Me.Label27 = New System.Windows.Forms.Label
        Me.Label28 = New System.Windows.Forms.Label
        Me.Label29 = New System.Windows.Forms.Label
        Me.txtprdid = New System.Windows.Forms.TextBox
        Me.txtBrandID = New System.Windows.Forms.TextBox
        Me.txtSizeCode = New System.Windows.Forms.TextBox
        Me.Label32 = New System.Windows.Forms.Label
        Me.Label24 = New System.Windows.Forms.Label
        Me.Label21 = New System.Windows.Forms.Label
        Me.Label33 = New System.Windows.Forms.Label
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label22 = New System.Windows.Forms.Label
        Me.Label25 = New System.Windows.Forms.Label
        Me.Label26 = New System.Windows.Forms.Label
        Me.cboPrdType = New System.Windows.Forms.ComboBox
        Me.Label18 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.btnClr = New System.Windows.Forms.Button
        Me.btnGenRE11 = New System.Windows.Forms.Button
        Me.btnremP = New System.Windows.Forms.Button
        Me.btnaddP = New System.Windows.Forms.Button
        Me.btnaddCust = New System.Windows.Forms.Button
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.Panel1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.gbPrd.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        CType(Me.dgvPrdDetails, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label1)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Location = New System.Drawing.Point(-3, -3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1110, 60)
        Me.Panel1.TabIndex = 56
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(56, 19)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(275, 19)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "RE11 INDENT FILE GENERATION"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(11, 19)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(122, 16)
        Me.Label10.TabIndex = 60
        Me.Label10.Text = "RE-11 Indent No.:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Red
        Me.Label9.Location = New System.Drawing.Point(130, 19)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(16, 16)
        Me.Label9.TabIndex = 61
        Me.Label9.Text = "*"
        '
        'txtIndentNo
        '
        Me.txtIndentNo.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtIndentNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtIndentNo.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtIndentNo.Location = New System.Drawing.Point(149, 17)
        Me.txtIndentNo.Name = "txtIndentNo"
        Me.txtIndentNo.Size = New System.Drawing.Size(205, 23)
        Me.txtIndentNo.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(19, 50)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(114, 16)
        Me.Label2.TabIndex = 60
        Me.Label2.Text = "Customer Name:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Red
        Me.Label3.Location = New System.Drawing.Point(130, 49)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(16, 16)
        Me.Label3.TabIndex = 61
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
        Me.cbocustname.Location = New System.Drawing.Point(149, 46)
        Me.cbocustname.Name = "cbocustname"
        Me.cbocustname.Size = New System.Drawing.Size(414, 24)
        Me.cbocustname.TabIndex = 2
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(20, 84)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(113, 16)
        Me.Label4.TabIndex = 60
        Me.Label4.Text = "Contact Person:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Red
        Me.Label5.Location = New System.Drawing.Point(130, 84)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(16, 16)
        Me.Label5.TabIndex = 61
        Me.Label5.Text = "*"
        '
        'cboConPerson
        '
        Me.cboConPerson.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboConPerson.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboConPerson.BackColor = System.Drawing.Color.White
        Me.cboConPerson.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboConPerson.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboConPerson.ForeColor = System.Drawing.Color.Black
        Me.cboConPerson.FormattingEnabled = True
        Me.cboConPerson.Items.AddRange(New Object() {"--Select--"})
        Me.cboConPerson.Location = New System.Drawing.Point(149, 80)
        Me.cboConPerson.Name = "cboConPerson"
        Me.cboConPerson.Size = New System.Drawing.Size(186, 24)
        Me.cboConPerson.TabIndex = 3
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(45, 115)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(88, 16)
        Me.Label6.TabIndex = 60
        Me.Label6.Text = "Contact No.:"
        '
        'txtConno
        '
        Me.txtConno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtConno.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtConno.Location = New System.Drawing.Point(149, 112)
        Me.txtConno.Name = "txtConno"
        Me.txtConno.ReadOnly = True
        Me.txtConno.Size = New System.Drawing.Size(138, 23)
        Me.txtConno.TabIndex = 62
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.Red
        Me.Label8.Location = New System.Drawing.Point(130, 145)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(16, 16)
        Me.Label8.TabIndex = 61
        Me.Label8.Text = "*"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(48, 145)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(85, 16)
        Me.Label11.TabIndex = 60
        Me.Label11.Text = "License No.:"
        '
        'cboCustLicense
        '
        Me.cboCustLicense.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCustLicense.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCustLicense.BackColor = System.Drawing.Color.White
        Me.cboCustLicense.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboCustLicense.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCustLicense.ForeColor = System.Drawing.Color.Black
        Me.cboCustLicense.FormattingEnabled = True
        Me.cboCustLicense.Items.AddRange(New Object() {"--Select--"})
        Me.cboCustLicense.Location = New System.Drawing.Point(149, 141)
        Me.cboCustLicense.Name = "cboCustLicense"
        Me.cboCustLicense.Size = New System.Drawing.Size(351, 24)
        Me.cboCustLicense.TabIndex = 4
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.Label34)
        Me.GroupBox2.Controls.Add(Me.Label36)
        Me.GroupBox2.Controls.Add(Me.dtpPESORE11Dt)
        Me.GroupBox2.Controls.Add(Me.dtpIndentDt)
        Me.GroupBox2.Controls.Add(Me.cboCustLicense)
        Me.GroupBox2.Controls.Add(Me.Label9)
        Me.GroupBox2.Controls.Add(Me.btnaddCust)
        Me.GroupBox2.Controls.Add(Me.Label3)
        Me.GroupBox2.Controls.Add(Me.Label5)
        Me.GroupBox2.Controls.Add(Me.cboConPerson)
        Me.GroupBox2.Controls.Add(Me.cbocustname)
        Me.GroupBox2.Controls.Add(Me.Label8)
        Me.GroupBox2.Controls.Add(Me.txtConno)
        Me.GroupBox2.Controls.Add(Me.Label10)
        Me.GroupBox2.Controls.Add(Me.txtIndentNo)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.Label11)
        Me.GroupBox2.Controls.Add(Me.Label4)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(6, 58)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(602, 185)
        Me.GroupBox2.TabIndex = 100
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Customer Details:"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.Location = New System.Drawing.Point(357, 82)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(110, 16)
        Me.Label34.TabIndex = 101
        Me.Label34.Text = "PESO RE-11 Dt.:"
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label36.Location = New System.Drawing.Point(357, 20)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(32, 16)
        Me.Label36.TabIndex = 101
        Me.Label36.Text = "Dt.:"
        '
        'dtpPESORE11Dt
        '
        Me.dtpPESORE11Dt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpPESORE11Dt.Location = New System.Drawing.Point(472, 78)
        Me.dtpPESORE11Dt.Name = "dtpPESORE11Dt"
        Me.dtpPESORE11Dt.Size = New System.Drawing.Size(123, 23)
        Me.dtpPESORE11Dt.TabIndex = 100
        '
        'dtpIndentDt
        '
        Me.dtpIndentDt.Enabled = False
        Me.dtpIndentDt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpIndentDt.Location = New System.Drawing.Point(393, 17)
        Me.dtpIndentDt.Name = "dtpIndentDt"
        Me.dtpIndentDt.Size = New System.Drawing.Size(123, 23)
        Me.dtpIndentDt.TabIndex = 100
        '
        'gbPrd
        '
        Me.gbPrd.Controls.Add(Me.cboProductSize)
        Me.gbPrd.Controls.Add(Me.cboBrandName)
        Me.gbPrd.Controls.Add(Me.cboptypecode)
        Me.gbPrd.Controls.Add(Me.Label16)
        Me.gbPrd.Controls.Add(Me.Label7)
        Me.gbPrd.Controls.Add(Me.btnClrP)
        Me.gbPrd.Controls.Add(Me.btnremP)
        Me.gbPrd.Controls.Add(Me.btnaddP)
        Me.gbPrd.Controls.Add(Me.GroupBox4)
        Me.gbPrd.Controls.Add(Me.txtreqWt)
        Me.gbPrd.Controls.Add(Me.Label31)
        Me.gbPrd.Controls.Add(Me.txtL1netwt)
        Me.gbPrd.Controls.Add(Me.Label35)
        Me.gbPrd.Controls.Add(Me.txtreqUnit)
        Me.gbPrd.Controls.Add(Me.txtdiv)
        Me.gbPrd.Controls.Add(Me.txtL1unit)
        Me.gbPrd.Controls.Add(Me.Label30)
        Me.gbPrd.Controls.Add(Me.txtclass)
        Me.gbPrd.Controls.Add(Me.Label27)
        Me.gbPrd.Controls.Add(Me.Label28)
        Me.gbPrd.Controls.Add(Me.Label29)
        Me.gbPrd.Controls.Add(Me.txtprdid)
        Me.gbPrd.Controls.Add(Me.txtBrandID)
        Me.gbPrd.Controls.Add(Me.txtSizeCode)
        Me.gbPrd.Controls.Add(Me.Label32)
        Me.gbPrd.Controls.Add(Me.Label24)
        Me.gbPrd.Controls.Add(Me.Label21)
        Me.gbPrd.Controls.Add(Me.Label33)
        Me.gbPrd.Controls.Add(Me.Label23)
        Me.gbPrd.Controls.Add(Me.Label22)
        Me.gbPrd.Controls.Add(Me.Label25)
        Me.gbPrd.Controls.Add(Me.Label26)
        Me.gbPrd.Controls.Add(Me.cboPrdType)
        Me.gbPrd.Controls.Add(Me.Label18)
        Me.gbPrd.Controls.Add(Me.Label20)
        Me.gbPrd.Enabled = False
        Me.gbPrd.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbPrd.Location = New System.Drawing.Point(613, 59)
        Me.gbPrd.Name = "gbPrd"
        Me.gbPrd.Size = New System.Drawing.Size(488, 410)
        Me.gbPrd.TabIndex = 101
        Me.gbPrd.TabStop = False
        Me.gbPrd.Text = " Product Details"
        '
        'cboProductSize
        '
        Me.cboProductSize.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboProductSize.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboProductSize.BackColor = System.Drawing.Color.White
        Me.cboProductSize.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboProductSize.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboProductSize.ForeColor = System.Drawing.Color.Black
        Me.cboProductSize.FormattingEnabled = True
        Me.cboProductSize.Items.AddRange(New Object() {"--Select--"})
        Me.cboProductSize.Location = New System.Drawing.Point(117, 115)
        Me.cboProductSize.Name = "cboProductSize"
        Me.cboProductSize.Size = New System.Drawing.Size(333, 24)
        Me.cboProductSize.TabIndex = 118
        '
        'cboBrandName
        '
        Me.cboBrandName.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboBrandName.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboBrandName.BackColor = System.Drawing.Color.White
        Me.cboBrandName.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboBrandName.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBrandName.ForeColor = System.Drawing.Color.Black
        Me.cboBrandName.FormattingEnabled = True
        Me.cboBrandName.Items.AddRange(New Object() {"--Select--"})
        Me.cboBrandName.Location = New System.Drawing.Point(117, 85)
        Me.cboBrandName.Name = "cboBrandName"
        Me.cboBrandName.Size = New System.Drawing.Size(333, 24)
        Me.cboBrandName.TabIndex = 117
        '
        'cboptypecode
        '
        Me.cboptypecode.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboptypecode.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboptypecode.BackColor = System.Drawing.Color.White
        Me.cboptypecode.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboptypecode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboptypecode.ForeColor = System.Drawing.Color.Black
        Me.cboptypecode.FormattingEnabled = True
        Me.cboptypecode.Items.AddRange(New Object() {"--Select--"})
        Me.cboptypecode.Location = New System.Drawing.Point(117, 55)
        Me.cboptypecode.Name = "cboptypecode"
        Me.cboptypecode.Size = New System.Drawing.Size(59, 24)
        Me.cboptypecode.TabIndex = 116
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.Location = New System.Drawing.Point(60, 57)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(45, 16)
        Me.Label16.TabIndex = 114
        Me.Label16.Text = "Code:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Red
        Me.Label7.Location = New System.Drawing.Point(101, 59)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(16, 16)
        Me.Label7.TabIndex = 115
        Me.Label7.Text = "*"
        '
        'btnClrP
        '
        Me.btnClrP.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.clr
        Me.btnClrP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnClrP.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClrP.Location = New System.Drawing.Point(445, 232)
        Me.btnClrP.Name = "btnClrP"
        Me.btnClrP.Size = New System.Drawing.Size(36, 35)
        Me.btnClrP.TabIndex = 102
        Me.btnClrP.UseVisualStyleBackColor = True
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.dgvPrdDetails)
        Me.GroupBox4.Location = New System.Drawing.Point(6, 265)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(477, 139)
        Me.GroupBox4.TabIndex = 113
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Products:"
        '
        'dgvPrdDetails
        '
        Me.dgvPrdDetails.AllowUserToAddRows = False
        Me.dgvPrdDetails.AllowUserToDeleteRows = False
        Me.dgvPrdDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvPrdDetails.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvPrdDetails.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvPrdDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvPrdDetails.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvPrdDetails.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvPrdDetails.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvPrdDetails.Location = New System.Drawing.Point(3, 19)
        Me.dgvPrdDetails.Name = "dgvPrdDetails"
        Me.dgvPrdDetails.ReadOnly = True
        Me.dgvPrdDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvPrdDetails.Size = New System.Drawing.Size(471, 117)
        Me.dgvPrdDetails.TabIndex = 11
        '
        'txtreqWt
        '
        Me.txtreqWt.BackColor = System.Drawing.SystemColors.Window
        Me.txtreqWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtreqWt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtreqWt.Location = New System.Drawing.Point(166, 202)
        Me.txtreqWt.Name = "txtreqWt"
        Me.txtreqWt.Size = New System.Drawing.Size(118, 23)
        Me.txtreqWt.TabIndex = 112
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.Location = New System.Drawing.Point(11, 205)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(141, 16)
        Me.Label31.TabIndex = 111
        Me.Label31.Text = "Required Qty. (Wt.):"
        '
        'txtL1netwt
        '
        Me.txtL1netwt.BackColor = System.Drawing.SystemColors.Control
        Me.txtL1netwt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL1netwt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL1netwt.Location = New System.Drawing.Point(98, 173)
        Me.txtL1netwt.Name = "txtL1netwt"
        Me.txtL1netwt.ReadOnly = True
        Me.txtL1netwt.Size = New System.Drawing.Size(73, 23)
        Me.txtL1netwt.TabIndex = 112
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label35.Location = New System.Drawing.Point(15, 177)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(83, 16)
        Me.Label35.TabIndex = 111
        Me.Label35.Text = "L1-Net Wt.:"
        '
        'txtreqUnit
        '
        Me.txtreqUnit.BackColor = System.Drawing.SystemColors.Control
        Me.txtreqUnit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtreqUnit.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtreqUnit.Location = New System.Drawing.Point(334, 203)
        Me.txtreqUnit.Name = "txtreqUnit"
        Me.txtreqUnit.ReadOnly = True
        Me.txtreqUnit.Size = New System.Drawing.Size(55, 23)
        Me.txtreqUnit.TabIndex = 107
        '
        'txtdiv
        '
        Me.txtdiv.BackColor = System.Drawing.SystemColors.Control
        Me.txtdiv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtdiv.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdiv.Location = New System.Drawing.Point(432, 145)
        Me.txtdiv.Name = "txtdiv"
        Me.txtdiv.ReadOnly = True
        Me.txtdiv.Size = New System.Drawing.Size(43, 23)
        Me.txtdiv.TabIndex = 108
        '
        'txtL1unit
        '
        Me.txtL1unit.BackColor = System.Drawing.SystemColors.Control
        Me.txtL1unit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL1unit.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL1unit.Location = New System.Drawing.Point(215, 174)
        Me.txtL1unit.Name = "txtL1unit"
        Me.txtL1unit.ReadOnly = True
        Me.txtL1unit.Size = New System.Drawing.Size(55, 23)
        Me.txtL1unit.TabIndex = 107
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.Location = New System.Drawing.Point(294, 206)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(38, 16)
        Me.Label30.TabIndex = 109
        Me.Label30.Text = "Unit:"
        '
        'txtclass
        '
        Me.txtclass.BackColor = System.Drawing.SystemColors.Control
        Me.txtclass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtclass.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtclass.Location = New System.Drawing.Point(324, 145)
        Me.txtclass.Name = "txtclass"
        Me.txtclass.ReadOnly = True
        Me.txtclass.Size = New System.Drawing.Size(40, 23)
        Me.txtclass.TabIndex = 107
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.Location = New System.Drawing.Point(177, 177)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(38, 16)
        Me.Label27.TabIndex = 109
        Me.Label27.Text = "Unit:"
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.Location = New System.Drawing.Point(371, 147)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(62, 16)
        Me.Label28.TabIndex = 110
        Me.Label28.Text = "Division:"
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label29.Location = New System.Drawing.Point(277, 148)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(46, 16)
        Me.Label29.TabIndex = 109
        Me.Label29.Text = "Class:"
        '
        'txtprdid
        '
        Me.txtprdid.BackColor = System.Drawing.SystemColors.Control
        Me.txtprdid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtprdid.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtprdid.Location = New System.Drawing.Point(415, 23)
        Me.txtprdid.Name = "txtprdid"
        Me.txtprdid.ReadOnly = True
        Me.txtprdid.Size = New System.Drawing.Size(55, 23)
        Me.txtprdid.TabIndex = 105
        '
        'txtBrandID
        '
        Me.txtBrandID.BackColor = System.Drawing.SystemColors.Control
        Me.txtBrandID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBrandID.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBrandID.Location = New System.Drawing.Point(81, 144)
        Me.txtBrandID.Name = "txtBrandID"
        Me.txtBrandID.ReadOnly = True
        Me.txtBrandID.Size = New System.Drawing.Size(55, 23)
        Me.txtBrandID.TabIndex = 105
        '
        'txtSizeCode
        '
        Me.txtSizeCode.BackColor = System.Drawing.SystemColors.Control
        Me.txtSizeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSizeCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSizeCode.Location = New System.Drawing.Point(215, 144)
        Me.txtSizeCode.Name = "txtSizeCode"
        Me.txtSizeCode.ReadOnly = True
        Me.txtSizeCode.Size = New System.Drawing.Size(55, 23)
        Me.txtSizeCode.TabIndex = 106
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label32.ForeColor = System.Drawing.Color.Red
        Me.Label32.Location = New System.Drawing.Point(150, 205)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(16, 16)
        Me.Label32.TabIndex = 101
        Me.Label32.Text = "*"
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.ForeColor = System.Drawing.Color.Red
        Me.Label24.Location = New System.Drawing.Point(102, 118)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(16, 16)
        Me.Label24.TabIndex = 101
        Me.Label24.Text = "*"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Red
        Me.Label21.Location = New System.Drawing.Point(101, 89)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(16, 16)
        Me.Label21.TabIndex = 100
        Me.Label21.Text = "*"
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label33.Location = New System.Drawing.Point(328, 26)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(82, 16)
        Me.Label33.TabIndex = 104
        Me.Label33.Text = "Product ID:"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(13, 118)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(94, 16)
        Me.Label23.TabIndex = 99
        Me.Label23.Text = "Product Size:"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(12, 147)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(69, 16)
        Me.Label22.TabIndex = 104
        Me.Label22.Text = "Brand ID:"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(140, 147)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(75, 16)
        Me.Label25.TabIndex = 103
        Me.Label25.Text = "Size Code:"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(16, 89)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(90, 16)
        Me.Label26.TabIndex = 102
        Me.Label26.Text = "Brand Name:"
        '
        'cboPrdType
        '
        Me.cboPrdType.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboPrdType.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboPrdType.BackColor = System.Drawing.Color.White
        Me.cboPrdType.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboPrdType.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPrdType.ForeColor = System.Drawing.Color.Black
        Me.cboPrdType.FormattingEnabled = True
        Me.cboPrdType.Items.AddRange(New Object() {"--Select--"})
        Me.cboPrdType.Location = New System.Drawing.Point(117, 22)
        Me.cboPrdType.Name = "cboPrdType"
        Me.cboPrdType.Size = New System.Drawing.Size(197, 24)
        Me.cboPrdType.TabIndex = 96
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.Location = New System.Drawing.Point(6, 26)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(99, 16)
        Me.Label18.TabIndex = 60
        Me.Label18.Text = "Product Type:"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.ForeColor = System.Drawing.Color.Red
        Me.Label20.Location = New System.Drawing.Point(101, 26)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(16, 16)
        Me.Label20.TabIndex = 61
        Me.Label20.Text = "*"
        '
        'btnClr
        '
        Me.btnClr.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClr.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClr.Location = New System.Drawing.Point(207, 355)
        Me.btnClr.Name = "btnClr"
        Me.btnClr.Size = New System.Drawing.Size(223, 62)
        Me.btnClr.TabIndex = 102
        Me.btnClr.Text = "Clear"
        Me.btnClr.UseVisualStyleBackColor = True
        '
        'btnGenRE11
        '
        Me.btnGenRE11.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.btnGenRE11.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnGenRE11.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnGenRE11.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.file
        Me.btnGenRE11.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnGenRE11.Location = New System.Drawing.Point(207, 286)
        Me.btnGenRE11.Name = "btnGenRE11"
        Me.btnGenRE11.Size = New System.Drawing.Size(223, 63)
        Me.btnGenRE11.TabIndex = 102
        Me.btnGenRE11.Text = "RE-11 Entry"
        Me.btnGenRE11.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnGenRE11.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnGenRE11.UseVisualStyleBackColor = True
        '
        'btnremP
        '
        Me.btnremP.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.remM1
        Me.btnremP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnremP.Enabled = False
        Me.btnremP.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnremP.Location = New System.Drawing.Point(403, 232)
        Me.btnremP.Name = "btnremP"
        Me.btnremP.Size = New System.Drawing.Size(36, 35)
        Me.btnremP.TabIndex = 102
        Me.btnremP.UseVisualStyleBackColor = True
        '
        'btnaddP
        '
        Me.btnaddP.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.addM
        Me.btnaddP.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnaddP.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnaddP.Location = New System.Drawing.Point(361, 232)
        Me.btnaddP.Name = "btnaddP"
        Me.btnaddP.Size = New System.Drawing.Size(36, 35)
        Me.btnaddP.TabIndex = 102
        Me.btnaddP.UseVisualStyleBackColor = True
        '
        'btnaddCust
        '
        Me.btnaddCust.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.masterDt
        Me.btnaddCust.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnaddCust.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnaddCust.Location = New System.Drawing.Point(568, 46)
        Me.btnaddCust.Name = "btnaddCust"
        Me.btnaddCust.Size = New System.Drawing.Size(28, 25)
        Me.btnaddCust.TabIndex = 97
        Me.btnaddCust.UseVisualStyleBackColor = True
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
        'frmRE11FileGeneration
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(1105, 481)
        Me.Controls.Add(Me.btnClr)
        Me.Controls.Add(Me.btnGenRE11)
        Me.Controls.Add(Me.gbPrd)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmRE11FileGeneration"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "RE11 File Generation"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.gbPrd.ResumeLayout(False)
        Me.gbPrd.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        CType(Me.dgvPrdDetails, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtIndentNo As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents cbocustname As System.Windows.Forms.ComboBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cboConPerson As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtConno As System.Windows.Forms.TextBox
    Friend WithEvents btnaddCust As System.Windows.Forms.Button
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents cboCustLicense As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents gbPrd As System.Windows.Forms.GroupBox
    Friend WithEvents cboPrdType As System.Windows.Forms.ComboBox
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtL1netwt As System.Windows.Forms.TextBox
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents txtdiv As System.Windows.Forms.TextBox
    Friend WithEvents txtclass As System.Windows.Forms.TextBox
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents txtBrandID As System.Windows.Forms.TextBox
    Friend WithEvents txtSizeCode As System.Windows.Forms.TextBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents txtL1unit As System.Windows.Forms.TextBox
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents txtreqWt As System.Windows.Forms.TextBox
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents txtreqUnit As System.Windows.Forms.TextBox
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvPrdDetails As System.Windows.Forms.DataGridView
    Friend WithEvents btnaddP As System.Windows.Forms.Button
    Friend WithEvents btnremP As System.Windows.Forms.Button
    Friend WithEvents btnClrP As System.Windows.Forms.Button
    Friend WithEvents btnGenRE11 As System.Windows.Forms.Button
    Friend WithEvents btnClr As System.Windows.Forms.Button
    Friend WithEvents txtprdid As System.Windows.Forms.TextBox
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents cboptypecode As System.Windows.Forms.ComboBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents dtpIndentDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents cboProductSize As System.Windows.Forms.ComboBox
    Friend WithEvents cboBrandName As System.Windows.Forms.ComboBox
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents dtpPESORE11Dt As System.Windows.Forms.DateTimePicker
End Class
