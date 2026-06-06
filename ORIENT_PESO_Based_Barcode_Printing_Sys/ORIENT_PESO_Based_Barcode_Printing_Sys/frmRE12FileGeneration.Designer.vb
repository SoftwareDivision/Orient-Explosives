<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRE12FileGeneration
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRE12FileGeneration))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label2 = New System.Windows.Forms.Label
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.btnRE12csv = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dgvRE2Data = New System.Windows.Forms.DataGridView
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.dtpDispDt = New System.Windows.Forms.DateTimePicker
        Me.sfdiag = New System.Windows.Forms.SaveFileDialog
        Me.txtindentno = New System.Windows.Forms.TextBox
        Me.lstDisSummary = New System.Windows.Forms.ListBox
        Me.btnRE12txt = New System.Windows.Forms.Button
        Me.btnExcel = New System.Windows.Forms.Button
        Me.btnreset = New System.Windows.Forms.Button
        Me.btnFetchData = New System.Windows.Forms.Button
        Me.txtMAGLicno = New System.Windows.Forms.TextBox
        Me.cboMAG = New System.Windows.Forms.ComboBox
        Me.Label24 = New System.Windows.Forms.Label
        Me.Label23 = New System.Windows.Forms.Label
        Me.Label25 = New System.Windows.Forms.Label
        Me.txtBrandID = New System.Windows.Forms.TextBox
        Me.cboBrandName = New System.Windows.Forms.ComboBox
        Me.Label21 = New System.Windows.Forms.Label
        Me.Label22 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.lstUnloadMAG = New System.Windows.Forms.ListBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvRE2Data, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(-4, -3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(988, 60)
        Me.Panel1.TabIndex = 8
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(52, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(210, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "RE12-FILE-GENERATION"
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
        'btnRE12csv
        '
        Me.btnRE12csv.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRE12csv.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRE12csv.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRE12csv.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.CSV11
        Me.btnRE12csv.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRE12csv.Location = New System.Drawing.Point(833, 371)
        Me.btnRE12csv.Name = "btnRE12csv"
        Me.btnRE12csv.Size = New System.Drawing.Size(140, 56)
        Me.btnRE12csv.TabIndex = 94
        Me.btnRE12csv.Text = "RE12 FILE"
        Me.btnRE12csv.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRE12csv.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRE12csv.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvRE2Data)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(6, 161)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(969, 203)
        Me.GroupBox1.TabIndex = 93
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "RE12-Data"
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
        Me.dgvRE2Data.Size = New System.Drawing.Size(963, 182)
        Me.dgvRE2Data.TabIndex = 1
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Red
        Me.Label12.Location = New System.Drawing.Point(420, 73)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(16, 16)
        Me.Label12.TabIndex = 92
        Me.Label12.Text = "*"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(298, 72)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(122, 16)
        Me.Label11.TabIndex = 91
        Me.Label11.Text = "RE-11 Indent No.:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Red
        Me.Label7.Location = New System.Drawing.Point(147, 74)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(16, 16)
        Me.Label7.TabIndex = 89
        Me.Label7.Text = "*"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(13, 74)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(136, 16)
        Me.Label5.TabIndex = 83
        Me.Label5.Text = "Select Dispatch Dt.:"
        '
        'dtpDispDt
        '
        Me.dtpDispDt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDispDt.Location = New System.Drawing.Point(162, 70)
        Me.dtpDispDt.Name = "dtpDispDt"
        Me.dtpDispDt.Size = New System.Drawing.Size(123, 23)
        Me.dtpDispDt.TabIndex = 82
        '
        'txtindentno
        '
        Me.txtindentno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtindentno.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtindentno.Location = New System.Drawing.Point(437, 71)
        Me.txtindentno.Name = "txtindentno"
        Me.txtindentno.Size = New System.Drawing.Size(224, 23)
        Me.txtindentno.TabIndex = 99
        Me.txtindentno.Text = "RE-11/"
        '
        'lstDisSummary
        '
        Me.lstDisSummary.BackColor = System.Drawing.Color.Gainsboro
        Me.lstDisSummary.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstDisSummary.FormattingEnabled = True
        Me.lstDisSummary.HorizontalScrollbar = True
        Me.lstDisSummary.ItemHeight = 16
        Me.lstDisSummary.Location = New System.Drawing.Point(9, 390)
        Me.lstDisSummary.Name = "lstDisSummary"
        Me.lstDisSummary.ScrollAlwaysVisible = True
        Me.lstDisSummary.Size = New System.Drawing.Size(328, 132)
        Me.lstDisSummary.Sorted = True
        Me.lstDisSummary.TabIndex = 102
        '
        'btnRE12txt
        '
        Me.btnRE12txt.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnRE12txt.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRE12txt.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRE12txt.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.TXT
        Me.btnRE12txt.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRE12txt.Location = New System.Drawing.Point(683, 370)
        Me.btnRE12txt.Name = "btnRE12txt"
        Me.btnRE12txt.Size = New System.Drawing.Size(140, 56)
        Me.btnRE12txt.TabIndex = 95
        Me.btnRE12txt.Text = "RE12 FILE"
        Me.btnRE12txt.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRE12txt.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRE12txt.UseVisualStyleBackColor = True
        '
        'btnExcel
        '
        Me.btnExcel.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.excel
        Me.btnExcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnExcel.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnExcel.Location = New System.Drawing.Point(922, 118)
        Me.btnExcel.Name = "btnExcel"
        Me.btnExcel.Size = New System.Drawing.Size(53, 47)
        Me.btnExcel.TabIndex = 96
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
        Me.btnreset.Location = New System.Drawing.Point(863, 118)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(53, 47)
        Me.btnreset.TabIndex = 97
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
        Me.btnFetchData.Location = New System.Drawing.Point(804, 118)
        Me.btnFetchData.Name = "btnFetchData"
        Me.btnFetchData.Size = New System.Drawing.Size(53, 47)
        Me.btnFetchData.TabIndex = 98
        Me.btnFetchData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnFetchData.UseVisualStyleBackColor = True
        '
        'txtMAGLicno
        '
        Me.txtMAGLicno.BackColor = System.Drawing.Color.LightGray
        Me.txtMAGLicno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtMAGLicno.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtMAGLicno.Location = New System.Drawing.Point(356, 133)
        Me.txtMAGLicno.Name = "txtMAGLicno"
        Me.txtMAGLicno.ReadOnly = True
        Me.txtMAGLicno.Size = New System.Drawing.Size(234, 23)
        Me.txtMAGLicno.TabIndex = 123
        '
        'cboMAG
        '
        Me.cboMAG.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboMAG.FormattingEnabled = True
        Me.cboMAG.Location = New System.Drawing.Point(162, 131)
        Me.cboMAG.Name = "cboMAG"
        Me.cboMAG.Size = New System.Drawing.Size(88, 24)
        Me.cboMAG.TabIndex = 119
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.ForeColor = System.Drawing.Color.Red
        Me.Label24.Location = New System.Drawing.Point(147, 135)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(16, 16)
        Me.Label24.TabIndex = 121
        Me.Label24.Text = "*"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(71, 135)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(81, 16)
        Me.Label23.TabIndex = 120
        Me.Label23.Text = "MAG Name:"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(256, 137)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(94, 16)
        Me.Label25.TabIndex = 122
        Me.Label25.Text = "MAG License:"
        '
        'txtBrandID
        '
        Me.txtBrandID.BackColor = System.Drawing.Color.LightGray
        Me.txtBrandID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBrandID.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBrandID.Location = New System.Drawing.Point(590, 101)
        Me.txtBrandID.Name = "txtBrandID"
        Me.txtBrandID.ReadOnly = True
        Me.txtBrandID.Size = New System.Drawing.Size(73, 23)
        Me.txtBrandID.TabIndex = 118
        '
        'cboBrandName
        '
        Me.cboBrandName.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBrandName.FormattingEnabled = True
        Me.cboBrandName.Location = New System.Drawing.Point(162, 100)
        Me.cboBrandName.Name = "cboBrandName"
        Me.cboBrandName.Size = New System.Drawing.Size(350, 24)
        Me.cboBrandName.TabIndex = 114
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Red
        Me.Label21.Location = New System.Drawing.Point(147, 106)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(16, 16)
        Me.Label21.TabIndex = 115
        Me.Label21.Text = "*"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(521, 104)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(69, 16)
        Me.Label22.TabIndex = 117
        Me.Label22.Text = "Brand ID:"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(62, 106)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(90, 16)
        Me.Label20.TabIndex = 116
        Me.Label20.Text = "Brand Name:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Green
        Me.Label3.Location = New System.Drawing.Point(6, 370)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(342, 16)
        Me.Label3.TabIndex = 124
        Me.Label3.Text = "Total Balanced Indent Summary- Brand:Size:Counts"
        '
        'lstUnloadMAG
        '
        Me.lstUnloadMAG.BackColor = System.Drawing.Color.Gainsboro
        Me.lstUnloadMAG.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lstUnloadMAG.FormattingEnabled = True
        Me.lstUnloadMAG.HorizontalScrollbar = True
        Me.lstUnloadMAG.ItemHeight = 16
        Me.lstUnloadMAG.Location = New System.Drawing.Point(366, 390)
        Me.lstUnloadMAG.Name = "lstUnloadMAG"
        Me.lstUnloadMAG.ScrollAlwaysVisible = True
        Me.lstUnloadMAG.Size = New System.Drawing.Size(244, 132)
        Me.lstUnloadMAG.Sorted = True
        Me.lstUnloadMAG.TabIndex = 126
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.Green
        Me.Label9.Location = New System.Drawing.Point(363, 371)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(302, 16)
        Me.Label9.TabIndex = 125
        Me.Label9.Text = "List of Magzines (Dispatched Selected Brand)"
        '
        'frmRE12FileGeneration
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(979, 529)
        Me.Controls.Add(Me.lstUnloadMAG)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtMAGLicno)
        Me.Controls.Add(Me.lstDisSummary)
        Me.Controls.Add(Me.cboMAG)
        Me.Controls.Add(Me.Label24)
        Me.Controls.Add(Me.txtindentno)
        Me.Controls.Add(Me.Label23)
        Me.Controls.Add(Me.btnRE12txt)
        Me.Controls.Add(Me.Label25)
        Me.Controls.Add(Me.btnRE12csv)
        Me.Controls.Add(Me.txtBrandID)
        Me.Controls.Add(Me.btnExcel)
        Me.Controls.Add(Me.cboBrandName)
        Me.Controls.Add(Me.Label21)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.Label22)
        Me.Controls.Add(Me.btnFetchData)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.dtpDispDt)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmRE12FileGeneration"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "RE12 File Generation"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvRE2Data, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents btnRE12txt As System.Windows.Forms.Button
    Friend WithEvents btnRE12csv As System.Windows.Forms.Button
    Friend WithEvents btnExcel As System.Windows.Forms.Button
    Friend WithEvents btnreset As System.Windows.Forms.Button
    Friend WithEvents btnFetchData As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvRE2Data As System.Windows.Forms.DataGridView
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents dtpDispDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents sfdiag As System.Windows.Forms.SaveFileDialog
    Friend WithEvents txtindentno As System.Windows.Forms.TextBox
    Friend WithEvents lstDisSummary As System.Windows.Forms.ListBox
    Friend WithEvents txtMAGLicno As System.Windows.Forms.TextBox
    Friend WithEvents cboMAG As System.Windows.Forms.ComboBox
    Friend WithEvents Label24 As System.Windows.Forms.Label
    Friend WithEvents Label23 As System.Windows.Forms.Label
    Friend WithEvents Label25 As System.Windows.Forms.Label
    Friend WithEvents txtBrandID As System.Windows.Forms.TextBox
    Friend WithEvents cboBrandName As System.Windows.Forms.ComboBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label22 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents lstUnloadMAG As System.Windows.Forms.ListBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
End Class
