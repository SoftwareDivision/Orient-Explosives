<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMagazineAllottmentDPT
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmMagazineAllottmentDPT))
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.cboTruck = New System.Windows.Forms.ComboBox
        Me.txtBrandID = New System.Windows.Forms.TextBox
        Me.txtSizeCode = New System.Windows.Forms.TextBox
        Me.cboProductSize = New System.Windows.Forms.ComboBox
        Me.cboBrandName = New System.Windows.Forms.ComboBox
        Me.Label24 = New System.Windows.Forms.Label
        Me.Label21 = New System.Windows.Forms.Label
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label22 = New System.Windows.Forms.Label
        Me.Label25 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label3 = New System.Windows.Forms.Label
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer
        Me.LineShape1 = New Microsoft.VisualBasic.PowerPacks.LineShape
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dgvRE2Data = New System.Windows.Forms.DataGridView
        Me.Column1 = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.cboMAG = New System.Windows.Forms.ComboBox
        Me.btnAllot = New System.Windows.Forms.Button
        Me.btnExcel = New System.Windows.Forms.Button
        Me.btnreset = New System.Windows.Forms.Button
        Me.btnFetchData = New System.Windows.Forms.Button
        Me.sfdiag = New System.Windows.Forms.SaveFileDialog
        Me.dtpallotDt = New System.Windows.Forms.DateTimePicker
        Me.chkAll = New System.Windows.Forms.CheckBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtDDtot = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtDDtotQty = New System.Windows.Forms.TextBox
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvRE2Data, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(31, 85)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(72, 16)
        Me.Label1.TabIndex = 31
        Me.Label1.Text = "Truck No.:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Red
        Me.Label2.Location = New System.Drawing.Point(98, 86)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(16, 16)
        Me.Label2.TabIndex = 33
        Me.Label2.Text = "*"
        '
        'cboTruck
        '
        Me.cboTruck.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboTruck.FormattingEnabled = True
        Me.cboTruck.Location = New System.Drawing.Point(114, 82)
        Me.cboTruck.Name = "cboTruck"
        Me.cboTruck.Size = New System.Drawing.Size(151, 24)
        Me.cboTruck.TabIndex = 30
        '
        'txtBrandID
        '
        Me.txtBrandID.BackColor = System.Drawing.Color.LightGray
        Me.txtBrandID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBrandID.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBrandID.Location = New System.Drawing.Point(545, 114)
        Me.txtBrandID.Name = "txtBrandID"
        Me.txtBrandID.ReadOnly = True
        Me.txtBrandID.Size = New System.Drawing.Size(73, 23)
        Me.txtBrandID.TabIndex = 46
        '
        'txtSizeCode
        '
        Me.txtSizeCode.BackColor = System.Drawing.Color.LightGray
        Me.txtSizeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSizeCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSizeCode.Location = New System.Drawing.Point(545, 144)
        Me.txtSizeCode.Name = "txtSizeCode"
        Me.txtSizeCode.ReadOnly = True
        Me.txtSizeCode.Size = New System.Drawing.Size(55, 23)
        Me.txtSizeCode.TabIndex = 47
        '
        'cboProductSize
        '
        Me.cboProductSize.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboProductSize.FormattingEnabled = True
        Me.cboProductSize.Location = New System.Drawing.Point(114, 142)
        Me.cboProductSize.Name = "cboProductSize"
        Me.cboProductSize.Size = New System.Drawing.Size(292, 24)
        Me.cboProductSize.TabIndex = 39
        '
        'cboBrandName
        '
        Me.cboBrandName.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBrandName.FormattingEnabled = True
        Me.cboBrandName.Location = New System.Drawing.Point(114, 112)
        Me.cboBrandName.Name = "cboBrandName"
        Me.cboBrandName.Size = New System.Drawing.Size(350, 24)
        Me.cboBrandName.TabIndex = 38
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.ForeColor = System.Drawing.Color.Red
        Me.Label24.Location = New System.Drawing.Point(99, 146)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(16, 16)
        Me.Label24.TabIndex = 42
        Me.Label24.Text = "*"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Red
        Me.Label21.Location = New System.Drawing.Point(99, 116)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(16, 16)
        Me.Label21.TabIndex = 41
        Me.Label21.Text = "*"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(10, 146)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(94, 16)
        Me.Label23.TabIndex = 40
        Me.Label23.Text = "Product Size:"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(473, 117)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(69, 16)
        Me.Label22.TabIndex = 45
        Me.Label22.Text = "Brand ID:"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(467, 148)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(75, 16)
        Me.Label25.TabIndex = 44
        Me.Label25.Text = "Size Code:"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(14, 116)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(90, 16)
        Me.Label20.TabIndex = 43
        Me.Label20.Text = "Brand Name:"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(-4, -4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(936, 60)
        Me.Panel1.TabIndex = 48
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(52, 19)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(459, 19)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "DIRECT DISPATCH PRODUCT MAGAZINE ALLOTTMENT"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.storage
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(7, 7)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(45, 46)
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.LineShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(908, 591)
        Me.ShapeContainer1.TabIndex = 49
        Me.ShapeContainer1.TabStop = False
        '
        'LineShape1
        '
        Me.LineShape1.BorderWidth = 2
        Me.LineShape1.Name = "LineShape1"
        Me.LineShape1.X1 = 0
        Me.LineShape1.X2 = 930
        Me.LineShape1.Y1 = 187
        Me.LineShape1.Y2 = 187
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvRE2Data)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(4, 239)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(892, 284)
        Me.GroupBox1.TabIndex = 81
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Select Barcode from Transit-Data List:"
        '
        'dgvRE2Data
        '
        Me.dgvRE2Data.AllowUserToAddRows = False
        Me.dgvRE2Data.AllowUserToDeleteRows = False
        Me.dgvRE2Data.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvRE2Data.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvRE2Data.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvRE2Data.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvRE2Data.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRE2Data.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvRE2Data.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRE2Data.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.dgvRE2Data.Location = New System.Drawing.Point(3, 18)
        Me.dgvRE2Data.Name = "dgvRE2Data"
        Me.dgvRE2Data.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRE2Data.Size = New System.Drawing.Size(886, 263)
        Me.dgvRE2Data.TabIndex = 1
        '
        'Column1
        '
        Me.Column1.HeaderText = "Select"
        Me.Column1.Name = "Column1"
        Me.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic
        Me.Column1.Width = 69
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(517, 68)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(135, 25)
        Me.Label4.TabIndex = 31
        Me.Label4.Text = "MAGAZINE:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Red
        Me.Label5.Location = New System.Drawing.Point(645, 68)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(25, 25)
        Me.Label5.TabIndex = 33
        Me.Label5.Text = "*"
        '
        'cboMAG
        '
        Me.cboMAG.Font = New System.Drawing.Font("Tahoma", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboMAG.FormattingEnabled = True
        Me.cboMAG.Location = New System.Drawing.Point(670, 65)
        Me.cboMAG.Name = "cboMAG"
        Me.cboMAG.Size = New System.Drawing.Size(149, 33)
        Me.cboMAG.TabIndex = 30
        '
        'btnAllot
        '
        Me.btnAllot.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnAllot.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnAllot.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnAllot.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnAllot.Location = New System.Drawing.Point(829, 61)
        Me.btnAllot.Name = "btnAllot"
        Me.btnAllot.Size = New System.Drawing.Size(67, 43)
        Me.btnAllot.TabIndex = 84
        Me.btnAllot.Text = "Allot"
        Me.btnAllot.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnAllot.UseVisualStyleBackColor = True
        '
        'btnExcel
        '
        Me.btnExcel.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.excel
        Me.btnExcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExcel.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExcel.Location = New System.Drawing.Point(843, 193)
        Me.btnExcel.Name = "btnExcel"
        Me.btnExcel.Size = New System.Drawing.Size(53, 47)
        Me.btnExcel.TabIndex = 82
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
        Me.btnreset.Location = New System.Drawing.Point(784, 193)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(53, 47)
        Me.btnreset.TabIndex = 83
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
        Me.btnFetchData.Location = New System.Drawing.Point(725, 193)
        Me.btnFetchData.Name = "btnFetchData"
        Me.btnFetchData.Size = New System.Drawing.Size(53, 47)
        Me.btnFetchData.TabIndex = 84
        Me.btnFetchData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnFetchData.UseVisualStyleBackColor = True
        '
        'dtpallotDt
        '
        Me.dtpallotDt.Enabled = False
        Me.dtpallotDt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpallotDt.Location = New System.Drawing.Point(773, 110)
        Me.dtpallotDt.Name = "dtpallotDt"
        Me.dtpallotDt.Size = New System.Drawing.Size(123, 23)
        Me.dtpallotDt.TabIndex = 85
        '
        'chkAll
        '
        Me.chkAll.AutoSize = True
        Me.chkAll.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkAll.Location = New System.Drawing.Point(7, 210)
        Me.chkAll.Name = "chkAll"
        Me.chkAll.Size = New System.Drawing.Size(87, 20)
        Me.chkAll.TabIndex = 86
        Me.chkAll.Text = "Select All"
        Me.chkAll.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(11, 544)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(112, 19)
        Me.Label6.TabIndex = 44
        Me.Label6.Text = "Total Boxes:"
        '
        'txtDDtot
        '
        Me.txtDDtot.BackColor = System.Drawing.Color.LightGray
        Me.txtDDtot.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDDtot.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDDtot.Location = New System.Drawing.Point(129, 540)
        Me.txtDDtot.Name = "txtDDtot"
        Me.txtDDtot.ReadOnly = True
        Me.txtDDtot.Size = New System.Drawing.Size(82, 27)
        Me.txtDDtot.TabIndex = 47
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(252, 545)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(91, 19)
        Me.Label7.TabIndex = 44
        Me.Label7.Text = "Total Qty:"
        '
        'txtDDtotQty
        '
        Me.txtDDtotQty.BackColor = System.Drawing.Color.LightGray
        Me.txtDDtotQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtDDtotQty.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtDDtotQty.Location = New System.Drawing.Point(351, 542)
        Me.txtDDtotQty.Name = "txtDDtotQty"
        Me.txtDDtotQty.ReadOnly = True
        Me.txtDDtotQty.Size = New System.Drawing.Size(136, 27)
        Me.txtDDtotQty.TabIndex = 47
        '
        'frmMagazineAllottmentDPT
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(908, 591)
        Me.Controls.Add(Me.txtDDtotQty)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.txtDDtot)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.chkAll)
        Me.Controls.Add(Me.dtpallotDt)
        Me.Controls.Add(Me.btnAllot)
        Me.Controls.Add(Me.cboMAG)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btnExcel)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.btnFetchData)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.txtBrandID)
        Me.Controls.Add(Me.txtSizeCode)
        Me.Controls.Add(Me.cboProductSize)
        Me.Controls.Add(Me.cboBrandName)
        Me.Controls.Add(Me.Label24)
        Me.Controls.Add(Me.Label21)
        Me.Controls.Add(Me.Label23)
        Me.Controls.Add(Me.Label22)
        Me.Controls.Add(Me.Label25)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.cboTruck)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ShapeContainer1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmMagazineAllottmentDPT"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Magazine Allottment"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvRE2Data, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cboTruck As System.Windows.Forms.ComboBox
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
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents LineShape1 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents btnExcel As System.Windows.Forms.Button
    Friend WithEvents btnreset As System.Windows.Forms.Button
    Friend WithEvents btnFetchData As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvRE2Data As System.Windows.Forms.DataGridView
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents cboMAG As System.Windows.Forms.ComboBox
    Friend WithEvents btnAllot As System.Windows.Forms.Button
    Friend WithEvents sfdiag As System.Windows.Forms.SaveFileDialog
    Friend WithEvents dtpallotDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents Column1 As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents chkAll As System.Windows.Forms.CheckBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtDDtot As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtDDtotQty As System.Windows.Forms.TextBox
End Class
