<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmProductionReportUtility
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmProductionReportUtility))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label2 = New System.Windows.Forms.Label
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dtpFromDt = New System.Windows.Forms.DateTimePicker
        Me.dtpToDt = New System.Windows.Forms.DateTimePicker
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.chkAllPrdSize = New System.Windows.Forms.CheckBox
        Me.cbopsize = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.chkAllBrand = New System.Windows.Forms.CheckBox
        Me.cboBrand = New System.Windows.Forms.ComboBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.dtpDt = New System.Windows.Forms.DateTimePicker
        Me.GroupBox4 = New System.Windows.Forms.GroupBox
        Me.chkAllShift = New System.Windows.Forms.CheckBox
        Me.cboShift = New System.Windows.Forms.ComboBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.chkAllPlant = New System.Windows.Forms.CheckBox
        Me.cboPlant = New System.Windows.Forms.ComboBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.pb = New System.Windows.Forms.PictureBox
        Me.btnclose = New System.Windows.Forms.Button
        Me.btnFetch = New System.Windows.Forms.Button
        Me.GroupBox6 = New System.Windows.Forms.GroupBox
        Me.rbtnDetailed = New System.Windows.Forms.RadioButton
        Me.rbtnSumry = New System.Windows.Forms.RadioButton
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        Me.GroupBox4.SuspendLayout()
        Me.GroupBox5.SuspendLayout()
        CType(Me.pb, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox6.SuspendLayout()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(-1, -4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(599, 60)
        Me.Panel1.TabIndex = 21
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(52, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(194, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "PRODUCTION REPORT"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.rpt
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Location = New System.Drawing.Point(4, 8)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(45, 46)
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dtpFromDt)
        Me.GroupBox1.Controls.Add(Me.dtpToDt)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(8, 62)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(199, 86)
        Me.GroupBox1.TabIndex = 109
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "MFG-Date wise:"
        '
        'dtpFromDt
        '
        Me.dtpFromDt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpFromDt.Location = New System.Drawing.Point(66, 22)
        Me.dtpFromDt.Name = "dtpFromDt"
        Me.dtpFromDt.Size = New System.Drawing.Size(115, 23)
        Me.dtpFromDt.TabIndex = 102
        '
        'dtpToDt
        '
        Me.dtpToDt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpToDt.Location = New System.Drawing.Point(66, 51)
        Me.dtpToDt.Name = "dtpToDt"
        Me.dtpToDt.Size = New System.Drawing.Size(115, 23)
        Me.dtpToDt.TabIndex = 103
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Red
        Me.Label5.Location = New System.Drawing.Point(52, 27)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(16, 16)
        Me.Label5.TabIndex = 104
        Me.Label5.Text = "*"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(28, 56)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(28, 16)
        Me.Label1.TabIndex = 106
        Me.Label1.Text = "To:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 27)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(44, 16)
        Me.Label3.TabIndex = 107
        Me.Label3.Text = "From:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Red
        Me.Label4.Location = New System.Drawing.Point(52, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(16, 16)
        Me.Label4.TabIndex = 105
        Me.Label4.Text = "*"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.GroupBox3)
        Me.GroupBox2.Controls.Add(Me.chkAllBrand)
        Me.GroupBox2.Controls.Add(Me.cboBrand)
        Me.GroupBox2.Controls.Add(Me.Label7)
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(9, 292)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(573, 130)
        Me.GroupBox2.TabIndex = 110
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Brand wise:"
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.chkAllPrdSize)
        Me.GroupBox3.Controls.Add(Me.cbopsize)
        Me.GroupBox3.Controls.Add(Me.Label6)
        Me.GroupBox3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(11, 63)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(484, 58)
        Me.GroupBox3.TabIndex = 110
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Product Size wise"
        '
        'chkAllPrdSize
        '
        Me.chkAllPrdSize.AutoSize = True
        Me.chkAllPrdSize.Checked = True
        Me.chkAllPrdSize.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllPrdSize.Location = New System.Drawing.Point(435, 24)
        Me.chkAllPrdSize.Name = "chkAllPrdSize"
        Me.chkAllPrdSize.Size = New System.Drawing.Size(43, 20)
        Me.chkAllPrdSize.TabIndex = 109
        Me.chkAllPrdSize.Text = "All"
        Me.chkAllPrdSize.UseVisualStyleBackColor = True
        '
        'cbopsize
        '
        Me.cbopsize.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbopsize.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbopsize.BackColor = System.Drawing.Color.White
        Me.cbopsize.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbopsize.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbopsize.ForeColor = System.Drawing.Color.Black
        Me.cbopsize.FormattingEnabled = True
        Me.cbopsize.Items.AddRange(New Object() {"--Select--"})
        Me.cbopsize.Location = New System.Drawing.Point(107, 22)
        Me.cbopsize.Name = "cbopsize"
        Me.cbopsize.Size = New System.Drawing.Size(321, 24)
        Me.cbopsize.TabIndex = 108
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(12, 27)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(94, 16)
        Me.Label6.TabIndex = 107
        Me.Label6.Text = "Product Size:"
        '
        'chkAllBrand
        '
        Me.chkAllBrand.AutoSize = True
        Me.chkAllBrand.Checked = True
        Me.chkAllBrand.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllBrand.Location = New System.Drawing.Point(513, 24)
        Me.chkAllBrand.Name = "chkAllBrand"
        Me.chkAllBrand.Size = New System.Drawing.Size(43, 20)
        Me.chkAllBrand.TabIndex = 109
        Me.chkAllBrand.Text = "All"
        Me.chkAllBrand.UseVisualStyleBackColor = True
        '
        'cboBrand
        '
        Me.cboBrand.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboBrand.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboBrand.BackColor = System.Drawing.Color.White
        Me.cboBrand.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboBrand.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBrand.ForeColor = System.Drawing.Color.Black
        Me.cboBrand.FormattingEnabled = True
        Me.cboBrand.Items.AddRange(New Object() {"--Select--"})
        Me.cboBrand.Location = New System.Drawing.Point(62, 22)
        Me.cboBrand.Name = "cboBrand"
        Me.cboBrand.Size = New System.Drawing.Size(444, 24)
        Me.cboBrand.TabIndex = 108
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(12, 27)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(48, 16)
        Me.Label7.TabIndex = 107
        Me.Label7.Text = "Name:"
        '
        'dtpDt
        '
        Me.dtpDt.Enabled = False
        Me.dtpDt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDt.Location = New System.Drawing.Point(466, 63)
        Me.dtpDt.Name = "dtpDt"
        Me.dtpDt.Size = New System.Drawing.Size(115, 23)
        Me.dtpDt.TabIndex = 111
        '
        'GroupBox4
        '
        Me.GroupBox4.Controls.Add(Me.chkAllShift)
        Me.GroupBox4.Controls.Add(Me.cboShift)
        Me.GroupBox4.Controls.Add(Me.Label8)
        Me.GroupBox4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox4.Location = New System.Drawing.Point(213, 63)
        Me.GroupBox4.Name = "GroupBox4"
        Me.GroupBox4.Size = New System.Drawing.Size(199, 58)
        Me.GroupBox4.TabIndex = 110
        Me.GroupBox4.TabStop = False
        Me.GroupBox4.Text = "Shift wise:"
        '
        'chkAllShift
        '
        Me.chkAllShift.AutoSize = True
        Me.chkAllShift.Checked = True
        Me.chkAllShift.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllShift.Location = New System.Drawing.Point(138, 23)
        Me.chkAllShift.Name = "chkAllShift"
        Me.chkAllShift.Size = New System.Drawing.Size(43, 20)
        Me.chkAllShift.TabIndex = 109
        Me.chkAllShift.Text = "All"
        Me.chkAllShift.UseVisualStyleBackColor = True
        '
        'cboShift
        '
        Me.cboShift.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboShift.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboShift.BackColor = System.Drawing.Color.White
        Me.cboShift.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboShift.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboShift.ForeColor = System.Drawing.Color.Black
        Me.cboShift.FormattingEnabled = True
        Me.cboShift.Items.AddRange(New Object() {"--Select--"})
        Me.cboShift.Location = New System.Drawing.Point(58, 22)
        Me.cboShift.Name = "cboShift"
        Me.cboShift.Size = New System.Drawing.Size(74, 24)
        Me.cboShift.TabIndex = 108
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(12, 27)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(43, 16)
        Me.Label8.TabIndex = 107
        Me.Label8.Text = "Shift:"
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.chkAllPlant)
        Me.GroupBox5.Controls.Add(Me.cboPlant)
        Me.GroupBox5.Controls.Add(Me.Label9)
        Me.GroupBox5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(8, 227)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(439, 58)
        Me.GroupBox5.TabIndex = 110
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Plant wise:"
        '
        'chkAllPlant
        '
        Me.chkAllPlant.AutoSize = True
        Me.chkAllPlant.Checked = True
        Me.chkAllPlant.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllPlant.Location = New System.Drawing.Point(390, 22)
        Me.chkAllPlant.Name = "chkAllPlant"
        Me.chkAllPlant.Size = New System.Drawing.Size(43, 20)
        Me.chkAllPlant.TabIndex = 109
        Me.chkAllPlant.Text = "All"
        Me.chkAllPlant.UseVisualStyleBackColor = True
        '
        'cboPlant
        '
        Me.cboPlant.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboPlant.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboPlant.BackColor = System.Drawing.Color.White
        Me.cboPlant.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboPlant.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPlant.ForeColor = System.Drawing.Color.Black
        Me.cboPlant.FormattingEnabled = True
        Me.cboPlant.Items.AddRange(New Object() {"--Select--"})
        Me.cboPlant.Location = New System.Drawing.Point(62, 21)
        Me.cboPlant.Name = "cboPlant"
        Me.cboPlant.Size = New System.Drawing.Size(322, 24)
        Me.cboPlant.TabIndex = 108
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(10, 24)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(48, 16)
        Me.Label9.TabIndex = 107
        Me.Label9.Text = "Name:"
        '
        'pb
        '
        Me.pb.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.exp2
        Me.pb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.pb.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.exp2
        Me.pb.Location = New System.Drawing.Point(608, 187)
        Me.pb.Name = "pb"
        Me.pb.Size = New System.Drawing.Size(109, 60)
        Me.pb.TabIndex = 114
        Me.pb.TabStop = False
        '
        'btnclose
        '
        Me.btnclose.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.close
        Me.btnclose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclose.Location = New System.Drawing.Point(531, 136)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(51, 50)
        Me.btnclose.TabIndex = 113
        Me.btnclose.UseVisualStyleBackColor = True
        '
        'btnFetch
        '
        Me.btnFetch.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.reports
        Me.btnFetch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFetch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFetch.Location = New System.Drawing.Point(468, 136)
        Me.btnFetch.Name = "btnFetch"
        Me.btnFetch.Size = New System.Drawing.Size(57, 50)
        Me.btnFetch.TabIndex = 112
        Me.btnFetch.UseVisualStyleBackColor = True
        '
        'GroupBox6
        '
        Me.GroupBox6.Controls.Add(Me.rbtnDetailed)
        Me.GroupBox6.Controls.Add(Me.rbtnSumry)
        Me.GroupBox6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox6.Location = New System.Drawing.Point(8, 163)
        Me.GroupBox6.Name = "GroupBox6"
        Me.GroupBox6.Size = New System.Drawing.Size(285, 58)
        Me.GroupBox6.TabIndex = 122
        Me.GroupBox6.TabStop = False
        Me.GroupBox6.Text = "Type of Report:"
        '
        'rbtnDetailed
        '
        Me.rbtnDetailed.AutoSize = True
        Me.rbtnDetailed.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtnDetailed.Location = New System.Drawing.Point(15, 27)
        Me.rbtnDetailed.Name = "rbtnDetailed"
        Me.rbtnDetailed.Size = New System.Drawing.Size(143, 20)
        Me.rbtnDetailed.TabIndex = 117
        Me.rbtnDetailed.Text = "Detailed Summary"
        Me.rbtnDetailed.UseVisualStyleBackColor = True
        '
        'rbtnSumry
        '
        Me.rbtnSumry.AutoSize = True
        Me.rbtnSumry.Checked = True
        Me.rbtnSumry.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtnSumry.Location = New System.Drawing.Point(176, 27)
        Me.rbtnSumry.Name = "rbtnSumry"
        Me.rbtnSumry.Size = New System.Drawing.Size(86, 20)
        Me.rbtnSumry.TabIndex = 118
        Me.rbtnSumry.TabStop = True
        Me.rbtnSumry.Text = "Summary"
        Me.rbtnSumry.UseVisualStyleBackColor = True
        '
        'frmProductionReportUtility
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(591, 430)
        Me.Controls.Add(Me.GroupBox6)
        Me.Controls.Add(Me.pb)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.GroupBox4)
        Me.Controls.Add(Me.dtpDt)
        Me.Controls.Add(Me.btnclose)
        Me.Controls.Add(Me.btnFetch)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmProductionReportUtility"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Production Report Utility"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.GroupBox4.ResumeLayout(False)
        Me.GroupBox4.PerformLayout()
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        CType(Me.pb, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox6.ResumeLayout(False)
        Me.GroupBox6.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dtpFromDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpToDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents chkAllBrand As System.Windows.Forms.CheckBox
    Friend WithEvents cboBrand As System.Windows.Forms.ComboBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents chkAllPrdSize As System.Windows.Forms.CheckBox
    Friend WithEvents cbopsize As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents dtpDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnclose As System.Windows.Forms.Button
    Friend WithEvents btnFetch As System.Windows.Forms.Button
    Friend WithEvents GroupBox4 As System.Windows.Forms.GroupBox
    Friend WithEvents chkAllShift As System.Windows.Forms.CheckBox
    Friend WithEvents cboShift As System.Windows.Forms.ComboBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents chkAllPlant As System.Windows.Forms.CheckBox
    Friend WithEvents cboPlant As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents pb As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox6 As System.Windows.Forms.GroupBox
    Friend WithEvents rbtnDetailed As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnSumry As System.Windows.Forms.RadioButton
End Class
