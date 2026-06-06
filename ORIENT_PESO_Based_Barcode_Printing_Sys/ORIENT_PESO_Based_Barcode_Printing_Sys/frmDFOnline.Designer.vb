<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDFOnline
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDFOnline))
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox()
        Me.Labelprinter = New System.Windows.Forms.Label()
        Me.PicturePrinter = New System.Windows.Forms.PictureBox()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.bntfetch = New System.Windows.Forms.Button()
        Me.btngenBarcode = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.cboPlantCode = New System.Windows.Forms.ComboBox()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.cboShift = New System.Windows.Forms.ComboBox()
        Me.cboMachineCode = New System.Windows.Forms.ComboBox()
        Me.Label15 = New System.Windows.Forms.Label()
        Me.Label17 = New System.Windows.Forms.Label()
        Me.txtl3barcode = New System.Windows.Forms.TextBox()
        Me.txtl1barcode = New System.Windows.Forms.TextBox()
        Me.Label27 = New System.Windows.Forms.Label()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.txtL1netunit = New System.Windows.Forms.TextBox()
        Me.Label38 = New System.Windows.Forms.Label()
        Me.txtunno = New System.Windows.Forms.TextBox()
        Me.Label30 = New System.Windows.Forms.Label()
        Me.Label31 = New System.Windows.Forms.Label()
        Me.txtsdcat = New System.Windows.Forms.TextBox()
        Me.Label36 = New System.Windows.Forms.Label()
        Me.Label37 = New System.Windows.Forms.Label()
        Me.txtnoofL3perL1 = New System.Windows.Forms.TextBox()
        Me.txtnoofL3perL2 = New System.Windows.Forms.TextBox()
        Me.txtnoofL2 = New System.Windows.Forms.TextBox()
        Me.txtL1netwt = New System.Windows.Forms.TextBox()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.Label33 = New System.Windows.Forms.Label()
        Me.Label34 = New System.Windows.Forms.Label()
        Me.Label35 = New System.Windows.Forms.Label()
        Me.txtdiv = New System.Windows.Forms.TextBox()
        Me.txtclass = New System.Windows.Forms.TextBox()
        Me.Label28 = New System.Windows.Forms.Label()
        Me.Label29 = New System.Windows.Forms.Label()
        Me.txtBrandID = New System.Windows.Forms.TextBox()
        Me.txtSizeCode = New System.Windows.Forms.TextBox()
        Me.cboProductSize = New System.Windows.Forms.ComboBox()
        Me.cboBrandName = New System.Windows.Forms.ComboBox()
        Me.Label24 = New System.Windows.Forms.Label()
        Me.Label21 = New System.Windows.Forms.Label()
        Me.Label23 = New System.Windows.Forms.Label()
        Me.Label22 = New System.Windows.Forms.Label()
        Me.Label25 = New System.Windows.Forms.Label()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnClr = New System.Windows.Forms.Button()
        Me.btnPrint = New System.Windows.Forms.Button()
        Me.gbMfgData = New System.Windows.Forms.GroupBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtlastlastl3 = New System.Windows.Forms.TextBox()
        Me.lblL3count = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtL3BarcodeSlurry = New System.Windows.Forms.TextBox()
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer()
        Me.LineShape3 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.LineShape2 = New Microsoft.VisualBasic.PowerPacks.LineShape()
        Me.L1count = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtnoofsticker = New System.Windows.Forms.TextBox()
        Me.Label39 = New System.Windows.Forms.Label()
        Me.BackgroundWorker1 = New System.ComponentModel.BackgroundWorker()
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        Me.Panel1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.PicturePrinter, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.gbMfgData.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(52, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(157, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "DF Online Printing"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.GroupBox2)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(-2, -2)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1042, 60)
        Me.Panel1.TabIndex = 6
        '
        'GroupBox2
        '
        Me.GroupBox2.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.GroupBox2.Controls.Add(Me.Labelprinter)
        Me.GroupBox2.Controls.Add(Me.PicturePrinter)
        Me.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.ForeColor = System.Drawing.Color.Black
        Me.GroupBox2.Location = New System.Drawing.Point(804, 6)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(200, 49)
        Me.GroupBox2.TabIndex = 5
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Status"
        '
        'Labelprinter
        '
        Me.Labelprinter.AutoSize = True
        Me.Labelprinter.Font = New System.Drawing.Font("Tahoma", 8.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Labelprinter.Location = New System.Drawing.Point(44, 22)
        Me.Labelprinter.Name = "Labelprinter"
        Me.Labelprinter.Size = New System.Drawing.Size(44, 13)
        Me.Labelprinter.TabIndex = 3
        Me.Labelprinter.Text = "Label4"
        '
        'PicturePrinter
        '
        Me.PicturePrinter.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.PicturePrinter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PicturePrinter.ErrorImage = Nothing
        Me.PicturePrinter.Location = New System.Drawing.Point(20, 22)
        Me.PicturePrinter.Name = "PicturePrinter"
        Me.PicturePrinter.Size = New System.Drawing.Size(17, 14)
        Me.PicturePrinter.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PicturePrinter.TabIndex = 0
        Me.PicturePrinter.TabStop = False
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.oper
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(7, 7)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(45, 46)
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'bntfetch
        '
        Me.bntfetch.BackColor = System.Drawing.Color.Wheat
        Me.bntfetch.Enabled = False
        Me.bntfetch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.bntfetch.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bntfetch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.bntfetch.Location = New System.Drawing.Point(107, 444)
        Me.bntfetch.Name = "bntfetch"
        Me.bntfetch.Size = New System.Drawing.Size(74, 51)
        Me.bntfetch.TabIndex = 38
        Me.bntfetch.Text = "Fetch"
        Me.bntfetch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.bntfetch.UseVisualStyleBackColor = False
        Me.bntfetch.Visible = False
        '
        'btngenBarcode
        '
        Me.btngenBarcode.Enabled = False
        Me.btngenBarcode.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btngenBarcode.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btngenBarcode.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.qr
        Me.btngenBarcode.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btngenBarcode.Location = New System.Drawing.Point(235, 500)
        Me.btngenBarcode.Name = "btngenBarcode"
        Me.btngenBarcode.Size = New System.Drawing.Size(109, 52)
        Me.btngenBarcode.TabIndex = 34
        Me.btngenBarcode.Text = "Start"
        Me.btngenBarcode.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btngenBarcode.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.White
        Me.GroupBox1.Controls.Add(Me.cboPlantCode)
        Me.GroupBox1.Controls.Add(Me.Label14)
        Me.GroupBox1.Controls.Add(Me.Label13)
        Me.GroupBox1.Controls.Add(Me.cboShift)
        Me.GroupBox1.Controls.Add(Me.cboMachineCode)
        Me.GroupBox1.Controls.Add(Me.Label15)
        Me.GroupBox1.Controls.Add(Me.Label17)
        Me.GroupBox1.Controls.Add(Me.txtl3barcode)
        Me.GroupBox1.Controls.Add(Me.txtl1barcode)
        Me.GroupBox1.Controls.Add(Me.Label27)
        Me.GroupBox1.Controls.Add(Me.Label26)
        Me.GroupBox1.Controls.Add(Me.txtL1netunit)
        Me.GroupBox1.Controls.Add(Me.Label38)
        Me.GroupBox1.Controls.Add(Me.txtunno)
        Me.GroupBox1.Controls.Add(Me.Label30)
        Me.GroupBox1.Controls.Add(Me.Label31)
        Me.GroupBox1.Controls.Add(Me.txtsdcat)
        Me.GroupBox1.Controls.Add(Me.Label36)
        Me.GroupBox1.Controls.Add(Me.Label37)
        Me.GroupBox1.Controls.Add(Me.txtnoofL3perL1)
        Me.GroupBox1.Controls.Add(Me.txtnoofL3perL2)
        Me.GroupBox1.Controls.Add(Me.txtnoofL2)
        Me.GroupBox1.Controls.Add(Me.txtL1netwt)
        Me.GroupBox1.Controls.Add(Me.Label32)
        Me.GroupBox1.Controls.Add(Me.Label33)
        Me.GroupBox1.Controls.Add(Me.Label34)
        Me.GroupBox1.Controls.Add(Me.Label35)
        Me.GroupBox1.Controls.Add(Me.txtdiv)
        Me.GroupBox1.Controls.Add(Me.txtclass)
        Me.GroupBox1.Controls.Add(Me.Label28)
        Me.GroupBox1.Controls.Add(Me.Label29)
        Me.GroupBox1.Controls.Add(Me.txtBrandID)
        Me.GroupBox1.Controls.Add(Me.txtSizeCode)
        Me.GroupBox1.Controls.Add(Me.cboProductSize)
        Me.GroupBox1.Controls.Add(Me.cboBrandName)
        Me.GroupBox1.Controls.Add(Me.Label24)
        Me.GroupBox1.Controls.Add(Me.Label21)
        Me.GroupBox1.Controls.Add(Me.Label23)
        Me.GroupBox1.Controls.Add(Me.Label22)
        Me.GroupBox1.Controls.Add(Me.Label25)
        Me.GroupBox1.Controls.Add(Me.Label20)
        Me.GroupBox1.Location = New System.Drawing.Point(6, 64)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(498, 374)
        Me.GroupBox1.TabIndex = 38
        Me.GroupBox1.TabStop = False
        '
        'cboPlantCode
        '
        Me.cboPlantCode.Cursor = System.Windows.Forms.Cursors.Default
        Me.cboPlantCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPlantCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPlantCode.Location = New System.Drawing.Point(118, 15)
        Me.cboPlantCode.Name = "cboPlantCode"
        Me.cboPlantCode.Size = New System.Drawing.Size(75, 24)
        Me.cboPlantCode.TabIndex = 108
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.Red
        Me.Label14.Location = New System.Drawing.Point(102, 19)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(16, 16)
        Me.Label14.TabIndex = 110
        Me.Label14.Text = "*"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(25, 17)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(82, 16)
        Me.Label13.TabIndex = 109
        Me.Label13.Text = "Plant Code:"
        '
        'cboShift
        '
        Me.cboShift.BackColor = System.Drawing.Color.LightGray
        Me.cboShift.Enabled = False
        Me.cboShift.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboShift.Location = New System.Drawing.Point(337, 47)
        Me.cboShift.Name = "cboShift"
        Me.cboShift.Size = New System.Drawing.Size(58, 24)
        Me.cboShift.TabIndex = 107
        '
        'cboMachineCode
        '
        Me.cboMachineCode.Cursor = System.Windows.Forms.Cursors.Default
        Me.cboMachineCode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboMachineCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboMachineCode.Location = New System.Drawing.Point(119, 46)
        Me.cboMachineCode.Name = "cboMachineCode"
        Me.cboMachineCode.Size = New System.Drawing.Size(75, 24)
        Me.cboMachineCode.TabIndex = 104
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(14, 49)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(102, 16)
        Me.Label15.TabIndex = 105
        Me.Label15.Text = "Machine Code:"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(226, 50)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(111, 16)
        Me.Label17.TabIndex = 106
        Me.Label17.Text = "Activated Shift:"
        '
        'txtl3barcode
        '
        Me.txtl3barcode.BackColor = System.Drawing.Color.LightGray
        Me.txtl3barcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtl3barcode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold)
        Me.txtl3barcode.Location = New System.Drawing.Point(113, 328)
        Me.txtl3barcode.Name = "txtl3barcode"
        Me.txtl3barcode.ReadOnly = True
        Me.txtl3barcode.Size = New System.Drawing.Size(286, 23)
        Me.txtl3barcode.TabIndex = 103
        '
        'txtl1barcode
        '
        Me.txtl1barcode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold)
        Me.txtl1barcode.Location = New System.Drawing.Point(113, 327)
        Me.txtl1barcode.Name = "txtl1barcode"
        Me.txtl1barcode.Size = New System.Drawing.Size(286, 23)
        Me.txtl1barcode.TabIndex = 102
        Me.txtl1barcode.Visible = False
        '
        'Label27
        '
        Me.Label27.AutoSize = True
        Me.Label27.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label27.Location = New System.Drawing.Point(13, 328)
        Me.Label27.Name = "Label27"
        Me.Label27.Size = New System.Drawing.Size(91, 16)
        Me.Label27.TabIndex = 101
        Me.Label27.Text = "L3-Barcode :"
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(13, 328)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(91, 16)
        Me.Label26.TabIndex = 100
        Me.Label26.Text = "L1-Barcode :"
        Me.Label26.Visible = False
        '
        'txtL1netunit
        '
        Me.txtL1netunit.BackColor = System.Drawing.Color.LightGray
        Me.txtL1netunit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL1netunit.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL1netunit.Location = New System.Drawing.Point(431, 168)
        Me.txtL1netunit.Name = "txtL1netunit"
        Me.txtL1netunit.ReadOnly = True
        Me.txtL1netunit.Size = New System.Drawing.Size(55, 23)
        Me.txtL1netunit.TabIndex = 99
        '
        'Label38
        '
        Me.Label38.AutoSize = True
        Me.Label38.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label38.Location = New System.Drawing.Point(347, 172)
        Me.Label38.Name = "Label38"
        Me.Label38.Size = New System.Drawing.Size(85, 16)
        Me.Label38.TabIndex = 98
        Me.Label38.Text = "L1-Net Unit:"
        '
        'txtunno
        '
        Me.txtunno.BackColor = System.Drawing.Color.LightGray
        Me.txtunno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtunno.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtunno.Location = New System.Drawing.Point(369, 285)
        Me.txtunno.Name = "txtunno"
        Me.txtunno.ReadOnly = True
        Me.txtunno.Size = New System.Drawing.Size(116, 23)
        Me.txtunno.TabIndex = 96
        '
        'Label30
        '
        Me.Label30.AutoSize = True
        Me.Label30.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label30.Location = New System.Drawing.Point(265, 290)
        Me.Label30.Name = "Label30"
        Me.Label30.Size = New System.Drawing.Size(94, 16)
        Me.Label30.TabIndex = 95
        Me.Label30.Text = "UN no./Class:"
        '
        'Label31
        '
        Me.Label31.AutoSize = True
        Me.Label31.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label31.ForeColor = System.Drawing.Color.Red
        Me.Label31.Location = New System.Drawing.Point(355, 289)
        Me.Label31.Name = "Label31"
        Me.Label31.Size = New System.Drawing.Size(16, 16)
        Me.Label31.TabIndex = 94
        Me.Label31.Text = "*"
        '
        'txtsdcat
        '
        Me.txtsdcat.BackColor = System.Drawing.Color.LightGray
        Me.txtsdcat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsdcat.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsdcat.Location = New System.Drawing.Point(176, 286)
        Me.txtsdcat.Name = "txtsdcat"
        Me.txtsdcat.ReadOnly = True
        Me.txtsdcat.Size = New System.Drawing.Size(62, 23)
        Me.txtsdcat.TabIndex = 97
        '
        'Label36
        '
        Me.Label36.AutoSize = True
        Me.Label36.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label36.Location = New System.Drawing.Point(18, 289)
        Me.Label36.Name = "Label36"
        Me.Label36.Size = New System.Drawing.Size(146, 16)
        Me.Label36.TabIndex = 93
        Me.Label36.Text = "Safety Distance Cat.:"
        '
        'Label37
        '
        Me.Label37.AutoSize = True
        Me.Label37.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label37.ForeColor = System.Drawing.Color.Red
        Me.Label37.Location = New System.Drawing.Point(162, 290)
        Me.Label37.Name = "Label37"
        Me.Label37.Size = New System.Drawing.Size(16, 16)
        Me.Label37.TabIndex = 92
        Me.Label37.Text = "*"
        '
        'txtnoofL3perL1
        '
        Me.txtnoofL3perL1.BackColor = System.Drawing.Color.LightGray
        Me.txtnoofL3perL1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtnoofL3perL1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtnoofL3perL1.Location = New System.Drawing.Point(431, 253)
        Me.txtnoofL3perL1.Name = "txtnoofL3perL1"
        Me.txtnoofL3perL1.ReadOnly = True
        Me.txtnoofL3perL1.Size = New System.Drawing.Size(55, 23)
        Me.txtnoofL3perL1.TabIndex = 91
        '
        'txtnoofL3perL2
        '
        Me.txtnoofL3perL2.BackColor = System.Drawing.Color.LightGray
        Me.txtnoofL3perL2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtnoofL3perL2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtnoofL3perL2.Location = New System.Drawing.Point(431, 225)
        Me.txtnoofL3perL2.Name = "txtnoofL3perL2"
        Me.txtnoofL3perL2.ReadOnly = True
        Me.txtnoofL3perL2.Size = New System.Drawing.Size(55, 23)
        Me.txtnoofL3perL2.TabIndex = 90
        '
        'txtnoofL2
        '
        Me.txtnoofL2.BackColor = System.Drawing.Color.LightGray
        Me.txtnoofL2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtnoofL2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtnoofL2.Location = New System.Drawing.Point(431, 197)
        Me.txtnoofL2.Name = "txtnoofL2"
        Me.txtnoofL2.ReadOnly = True
        Me.txtnoofL2.Size = New System.Drawing.Size(55, 23)
        Me.txtnoofL2.TabIndex = 88
        '
        'txtL1netwt
        '
        Me.txtL1netwt.BackColor = System.Drawing.Color.LightGray
        Me.txtL1netwt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL1netwt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL1netwt.Location = New System.Drawing.Point(121, 257)
        Me.txtL1netwt.Name = "txtL1netwt"
        Me.txtL1netwt.ReadOnly = True
        Me.txtL1netwt.Size = New System.Drawing.Size(55, 23)
        Me.txtL1netwt.TabIndex = 89
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label32.Location = New System.Drawing.Point(251, 257)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(181, 16)
        Me.Label32.TabIndex = 84
        Me.Label32.Text = "No. of L3-units per L1-Box:"
        '
        'Label33
        '
        Me.Label33.AutoSize = True
        Me.Label33.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label33.Location = New System.Drawing.Point(182, 229)
        Me.Label33.Name = "Label33"
        Me.Label33.Size = New System.Drawing.Size(250, 16)
        Me.Label33.TabIndex = 86
        Me.Label33.Text = "No. of L3-units per L2-Intermediates:"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.Location = New System.Drawing.Point(265, 200)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(167, 16)
        Me.Label34.TabIndex = 85
        Me.Label34.Text = "No. of L2-Intermediates:"
        '
        'Label35
        '
        Me.Label35.AutoSize = True
        Me.Label35.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label35.Location = New System.Drawing.Point(18, 261)
        Me.Label35.Name = "Label35"
        Me.Label35.Size = New System.Drawing.Size(83, 16)
        Me.Label35.TabIndex = 87
        Me.Label35.Text = "L1-Net Wt.:"
        '
        'txtdiv
        '
        Me.txtdiv.BackColor = System.Drawing.Color.LightGray
        Me.txtdiv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtdiv.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtdiv.Location = New System.Drawing.Point(121, 228)
        Me.txtdiv.Name = "txtdiv"
        Me.txtdiv.ReadOnly = True
        Me.txtdiv.Size = New System.Drawing.Size(55, 23)
        Me.txtdiv.TabIndex = 81
        '
        'txtclass
        '
        Me.txtclass.BackColor = System.Drawing.Color.LightGray
        Me.txtclass.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtclass.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtclass.Location = New System.Drawing.Point(121, 199)
        Me.txtclass.Name = "txtclass"
        Me.txtclass.ReadOnly = True
        Me.txtclass.Size = New System.Drawing.Size(55, 23)
        Me.txtclass.TabIndex = 80
        '
        'Label28
        '
        Me.Label28.AutoSize = True
        Me.Label28.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label28.Location = New System.Drawing.Point(39, 231)
        Me.Label28.Name = "Label28"
        Me.Label28.Size = New System.Drawing.Size(62, 16)
        Me.Label28.TabIndex = 83
        Me.Label28.Text = "Division:"
        '
        'Label29
        '
        Me.Label29.AutoSize = True
        Me.Label29.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label29.Location = New System.Drawing.Point(55, 202)
        Me.Label29.Name = "Label29"
        Me.Label29.Size = New System.Drawing.Size(46, 16)
        Me.Label29.TabIndex = 82
        Me.Label29.Text = "Class:"
        '
        'txtBrandID
        '
        Me.txtBrandID.BackColor = System.Drawing.Color.LightGray
        Me.txtBrandID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBrandID.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBrandID.Location = New System.Drawing.Point(120, 111)
        Me.txtBrandID.Name = "txtBrandID"
        Me.txtBrandID.ReadOnly = True
        Me.txtBrandID.Size = New System.Drawing.Size(73, 23)
        Me.txtBrandID.TabIndex = 78
        '
        'txtSizeCode
        '
        Me.txtSizeCode.BackColor = System.Drawing.Color.LightGray
        Me.txtSizeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSizeCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSizeCode.Location = New System.Drawing.Point(121, 170)
        Me.txtSizeCode.Name = "txtSizeCode"
        Me.txtSizeCode.ReadOnly = True
        Me.txtSizeCode.Size = New System.Drawing.Size(55, 23)
        Me.txtSizeCode.TabIndex = 79
        '
        'cboProductSize
        '
        Me.cboProductSize.Cursor = System.Windows.Forms.Cursors.Default
        Me.cboProductSize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboProductSize.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboProductSize.Location = New System.Drawing.Point(120, 140)
        Me.cboProductSize.Name = "cboProductSize"
        Me.cboProductSize.Size = New System.Drawing.Size(292, 24)
        Me.cboProductSize.TabIndex = 71
        '
        'cboBrandName
        '
        Me.cboBrandName.Cursor = System.Windows.Forms.Cursors.Default
        Me.cboBrandName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBrandName.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBrandName.Location = New System.Drawing.Point(120, 80)
        Me.cboBrandName.Name = "cboBrandName"
        Me.cboBrandName.Size = New System.Drawing.Size(350, 24)
        Me.cboBrandName.TabIndex = 70
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.ForeColor = System.Drawing.Color.Red
        Me.Label24.Location = New System.Drawing.Point(103, 144)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(16, 16)
        Me.Label24.TabIndex = 74
        Me.Label24.Text = "*"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Red
        Me.Label21.Location = New System.Drawing.Point(98, 84)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(16, 16)
        Me.Label21.TabIndex = 73
        Me.Label21.Text = "*"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(14, 144)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(94, 16)
        Me.Label23.TabIndex = 72
        Me.Label23.Text = "Product Size:"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(34, 114)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(69, 16)
        Me.Label22.TabIndex = 77
        Me.Label22.Text = "Brand ID:"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(28, 174)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(75, 16)
        Me.Label25.TabIndex = 76
        Me.Label25.Text = "Size Code:"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(13, 84)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(90, 16)
        Me.Label20.TabIndex = 75
        Me.Label20.Text = "Brand Name:"
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Wheat
        Me.Button1.Enabled = False
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Button1.Location = New System.Drawing.Point(23, 444)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(74, 51)
        Me.Button1.TabIndex = 42
        Me.Button1.Text = "SYNC"
        Me.Button1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.Button1.UseVisualStyleBackColor = False
        Me.Button1.Visible = False
        '
        'btnClr
        '
        Me.btnClr.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClr.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClr.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnClr.Location = New System.Drawing.Point(364, 499)
        Me.btnClr.Name = "btnClr"
        Me.btnClr.Size = New System.Drawing.Size(86, 51)
        Me.btnClr.TabIndex = 37
        Me.btnClr.Text = "CLEAR"
        Me.btnClr.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnClr.UseVisualStyleBackColor = True
        '
        'btnPrint
        '
        Me.btnPrint.BackColor = System.Drawing.Color.Wheat
        Me.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPrint.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnPrint.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.qr
        Me.btnPrint.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnPrint.Location = New System.Drawing.Point(19, 499)
        Me.btnPrint.Name = "btnPrint"
        Me.btnPrint.Size = New System.Drawing.Size(200, 52)
        Me.btnPrint.TabIndex = 33
        Me.btnPrint.Text = "Generate Barcode"
        Me.btnPrint.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnPrint.UseVisualStyleBackColor = False
        '
        'gbMfgData
        '
        Me.gbMfgData.BackColor = System.Drawing.SystemColors.ControlLightLight
        Me.gbMfgData.Controls.Add(Me.Label1)
        Me.gbMfgData.Controls.Add(Me.txtlastlastl3)
        Me.gbMfgData.Controls.Add(Me.lblL3count)
        Me.gbMfgData.Controls.Add(Me.Label3)
        Me.gbMfgData.Controls.Add(Me.txtL3BarcodeSlurry)
        Me.gbMfgData.Location = New System.Drawing.Point(526, 64)
        Me.gbMfgData.Name = "gbMfgData"
        Me.gbMfgData.Size = New System.Drawing.Size(472, 374)
        Me.gbMfgData.TabIndex = 35
        Me.gbMfgData.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(13, 293)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(176, 22)
        Me.Label1.TabIndex = 22
        Me.Label1.Text = "Last L3-BARCODE:"
        Me.Label1.Visible = False
        '
        'txtlastlastl3
        '
        Me.txtlastlastl3.BackColor = System.Drawing.Color.LightGray
        Me.txtlastlastl3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtlastlastl3.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtlastlastl3.Location = New System.Drawing.Point(17, 327)
        Me.txtlastlastl3.MaxLength = 23
        Me.txtlastlastl3.Name = "txtlastlastl3"
        Me.txtlastlastl3.ReadOnly = True
        Me.txtlastlastl3.Size = New System.Drawing.Size(436, 40)
        Me.txtlastlastl3.TabIndex = 21
        Me.txtlastlastl3.Visible = False
        '
        'lblL3count
        '
        Me.lblL3count.AutoSize = True
        Me.lblL3count.Font = New System.Drawing.Font("Tahoma", 78.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblL3count.Location = New System.Drawing.Point(115, 136)
        Me.lblL3count.Name = "lblL3count"
        Me.lblL3count.Size = New System.Drawing.Size(119, 125)
        Me.lblL3count.TabIndex = 20
        Me.lblL3count.Text = "0"
        Me.lblL3count.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(13, 33)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(86, 22)
        Me.Label3.TabIndex = 19
        Me.Label3.Text = "COUNT :"
        '
        'txtL3BarcodeSlurry
        '
        Me.txtL3BarcodeSlurry.BackColor = System.Drawing.Color.LightGray
        Me.txtL3BarcodeSlurry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL3BarcodeSlurry.Font = New System.Drawing.Font("Tahoma", 20.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL3BarcodeSlurry.Location = New System.Drawing.Point(17, 63)
        Me.txtL3BarcodeSlurry.MaxLength = 23
        Me.txtL3BarcodeSlurry.Name = "txtL3BarcodeSlurry"
        Me.txtL3BarcodeSlurry.ReadOnly = True
        Me.txtL3BarcodeSlurry.Size = New System.Drawing.Size(436, 40)
        Me.txtL3BarcodeSlurry.TabIndex = 0
        Me.txtL3BarcodeSlurry.Visible = False
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.LineShape3, Me.LineShape2})
        Me.ShapeContainer1.Size = New System.Drawing.Size(1010, 561)
        Me.ShapeContainer1.TabIndex = 39
        Me.ShapeContainer1.TabStop = False
        '
        'LineShape3
        '
        Me.LineShape3.BorderWidth = 2
        Me.LineShape3.Name = "LineShape3"
        Me.LineShape3.X1 = 1046
        Me.LineShape3.X2 = -8
        Me.LineShape3.Y1 = 478
        Me.LineShape3.Y2 = 479
        '
        'LineShape2
        '
        Me.LineShape2.BorderWidth = 2
        Me.LineShape2.Name = "LineShape2"
        Me.LineShape2.X1 = 514
        Me.LineShape2.X2 = 516
        Me.LineShape2.Y1 = 57
        Me.LineShape2.Y2 = 477
        '
        'L1count
        '
        Me.L1count.BackColor = System.Drawing.Color.LightGray
        Me.L1count.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.L1count.Font = New System.Drawing.Font("Tahoma", 25.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.L1count.Location = New System.Drawing.Point(884, 495)
        Me.L1count.MaxLength = 23
        Me.L1count.Name = "L1count"
        Me.L1count.ReadOnly = True
        Me.L1count.Size = New System.Drawing.Size(114, 48)
        Me.L1count.TabIndex = 43
        Me.L1count.Text = "0"
        Me.L1count.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        Me.L1count.Visible = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 13.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(744, 506)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(134, 22)
        Me.Label4.TabIndex = 44
        Me.Label4.Text = "L2-BARCODE:"
        Me.Label4.Visible = False
        '
        'txtnoofsticker
        '
        Me.txtnoofsticker.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtnoofsticker.Location = New System.Drawing.Point(554, 520)
        Me.txtnoofsticker.Name = "txtnoofsticker"
        Me.txtnoofsticker.Size = New System.Drawing.Size(81, 30)
        Me.txtnoofsticker.TabIndex = 46
        Me.txtnoofsticker.Text = "1"
        Me.txtnoofsticker.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label39
        '
        Me.Label39.AutoSize = True
        Me.Label39.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label39.Location = New System.Drawing.Point(538, 499)
        Me.Label39.Name = "Label39"
        Me.Label39.Size = New System.Drawing.Size(124, 18)
        Me.Label39.TabIndex = 47
        Me.Label39.Text = "No. of Stickers:"
        '
        'BackgroundWorker1
        '
        '
        'frmDFOnline
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1010, 561)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.txtnoofsticker)
        Me.Controls.Add(Me.Label39)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.L1count)
        Me.Controls.Add(Me.gbMfgData)
        Me.Controls.Add(Me.bntfetch)
        Me.Controls.Add(Me.btngenBarcode)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnClr)
        Me.Controls.Add(Me.btnPrint)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.ShapeContainer1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmDFOnline"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "L1-Barcode Generation"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.PicturePrinter, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.gbMfgData.ResumeLayout(False)
        Me.gbMfgData.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents btngenBarcode As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents btnClr As System.Windows.Forms.Button
    Friend WithEvents btnPrint As System.Windows.Forms.Button
    Friend WithEvents gbMfgData As System.Windows.Forms.GroupBox
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents LineShape2 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents LineShape3 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents bntfetch As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtlastlastl3 As System.Windows.Forms.TextBox
    Friend WithEvents lblL3count As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtL3BarcodeSlurry As System.Windows.Forms.TextBox
    Friend WithEvents L1count As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents cboPlantCode As System.Windows.Forms.ComboBox
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents cboShift As System.Windows.Forms.ComboBox
    Friend WithEvents cboMachineCode As System.Windows.Forms.ComboBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txtl3barcode As System.Windows.Forms.TextBox
    Friend WithEvents txtl1barcode As System.Windows.Forms.TextBox
    Friend WithEvents Label27 As System.Windows.Forms.Label
    Friend WithEvents Label26 As System.Windows.Forms.Label
    Friend WithEvents txtL1netunit As System.Windows.Forms.TextBox
    Friend WithEvents Label38 As System.Windows.Forms.Label
    Friend WithEvents txtunno As System.Windows.Forms.TextBox
    Friend WithEvents Label30 As System.Windows.Forms.Label
    Friend WithEvents Label31 As System.Windows.Forms.Label
    Friend WithEvents txtsdcat As System.Windows.Forms.TextBox
    Friend WithEvents Label36 As System.Windows.Forms.Label
    Friend WithEvents Label37 As System.Windows.Forms.Label
    Friend WithEvents txtnoofL3perL1 As System.Windows.Forms.TextBox
    Friend WithEvents txtnoofL3perL2 As System.Windows.Forms.TextBox
    Friend WithEvents txtnoofL2 As System.Windows.Forms.TextBox
    Friend WithEvents txtL1netwt As System.Windows.Forms.TextBox
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents Label33 As System.Windows.Forms.Label
    Friend WithEvents Label34 As System.Windows.Forms.Label
    Friend WithEvents Label35 As System.Windows.Forms.Label
    Friend WithEvents txtdiv As System.Windows.Forms.TextBox
    Friend WithEvents txtclass As System.Windows.Forms.TextBox
    Friend WithEvents Label28 As System.Windows.Forms.Label
    Friend WithEvents Label29 As System.Windows.Forms.Label
    Friend WithEvents txtBrandID As System.Windows.Forms.TextBox
    Friend WithEvents txtSizeCode As System.Windows.Forms.TextBox
    Friend WithEvents cboProductSize As System.Windows.Forms.ComboBox
    Friend WithEvents cboBrandName As System.Windows.Forms.ComboBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents txtnoofsticker As System.Windows.Forms.TextBox
    Friend WithEvents Label39 As System.Windows.Forms.Label
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Timer1 As Timer
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Labelprinter As Label
    Friend WithEvents PicturePrinter As PictureBox
End Class
