<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmL1L2L3Map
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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmL1L2L3Map))
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.txtnoofL3perL1 = New System.Windows.Forms.TextBox()
        Me.txtnoofL2 = New System.Windows.Forms.TextBox()
        Me.Label32 = New System.Windows.Forms.Label()
        Me.Label34 = New System.Windows.Forms.Label()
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
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.dgvData = New System.Windows.Forms.DataGridView()
        Me.clnSel = New System.Windows.Forms.DataGridViewCheckBoxColumn()
        Me.txtL1BarCode = New System.Windows.Forms.TextBox()
        Me.txtL2barcode = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btndel = New System.Windows.Forms.Button()
        Me.btnMapL1L2L3 = New System.Windows.Forms.Button()
        Me.btnclr = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtnoL3perL2 = New System.Windows.Forms.TextBox()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(-4, -4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(728, 60)
        Me.Panel1.TabIndex = 8
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(52, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(164, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "L1-L2-L3 MAPPING"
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
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(254, 65)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(203, 19)
        Me.Label1.TabIndex = 39
        Me.Label1.Text = "Scan/Enter L1-Barcode:"
        '
        'txtnoofL3perL1
        '
        Me.txtnoofL3perL1.BackColor = System.Drawing.Color.LightGray
        Me.txtnoofL3perL1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtnoofL3perL1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtnoofL3perL1.Location = New System.Drawing.Point(643, 192)
        Me.txtnoofL3perL1.Name = "txtnoofL3perL1"
        Me.txtnoofL3perL1.ReadOnly = True
        Me.txtnoofL3perL1.Size = New System.Drawing.Size(55, 23)
        Me.txtnoofL3perL1.TabIndex = 80
        '
        'txtnoofL2
        '
        Me.txtnoofL2.BackColor = System.Drawing.Color.LightGray
        Me.txtnoofL2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtnoofL2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtnoofL2.Location = New System.Drawing.Point(175, 191)
        Me.txtnoofL2.Name = "txtnoofL2"
        Me.txtnoofL2.ReadOnly = True
        Me.txtnoofL2.Size = New System.Drawing.Size(55, 23)
        Me.txtnoofL2.TabIndex = 77
        '
        'Label32
        '
        Me.Label32.AutoSize = True
        Me.Label32.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label32.Location = New System.Drawing.Point(463, 196)
        Me.Label32.Name = "Label32"
        Me.Label32.Size = New System.Drawing.Size(181, 16)
        Me.Label32.TabIndex = 73
        Me.Label32.Text = "No. of L3-units per L1-Box:"
        '
        'Label34
        '
        Me.Label34.AutoSize = True
        Me.Label34.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label34.Location = New System.Drawing.Point(9, 194)
        Me.Label34.Name = "Label34"
        Me.Label34.Size = New System.Drawing.Size(167, 16)
        Me.Label34.TabIndex = 74
        Me.Label34.Text = "No. of L2-Intermediates:"
        '
        'txtBrandID
        '
        Me.txtBrandID.BackColor = System.Drawing.Color.LightGray
        Me.txtBrandID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBrandID.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBrandID.Location = New System.Drawing.Point(535, 129)
        Me.txtBrandID.Name = "txtBrandID"
        Me.txtBrandID.ReadOnly = True
        Me.txtBrandID.Size = New System.Drawing.Size(73, 23)
        Me.txtBrandID.TabIndex = 67
        '
        'txtSizeCode
        '
        Me.txtSizeCode.BackColor = System.Drawing.Color.LightGray
        Me.txtSizeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSizeCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtSizeCode.Location = New System.Drawing.Point(503, 159)
        Me.txtSizeCode.Name = "txtSizeCode"
        Me.txtSizeCode.ReadOnly = True
        Me.txtSizeCode.Size = New System.Drawing.Size(55, 23)
        Me.txtSizeCode.TabIndex = 68
        '
        'cboProductSize
        '
        Me.cboProductSize.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.cboProductSize.Enabled = False
        Me.cboProductSize.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboProductSize.FormattingEnabled = True
        Me.cboProductSize.Location = New System.Drawing.Point(111, 157)
        Me.cboProductSize.Name = "cboProductSize"
        Me.cboProductSize.Size = New System.Drawing.Size(292, 24)
        Me.cboProductSize.TabIndex = 60
        '
        'cboBrandName
        '
        Me.cboBrandName.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.cboBrandName.Enabled = False
        Me.cboBrandName.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboBrandName.FormattingEnabled = True
        Me.cboBrandName.Location = New System.Drawing.Point(107, 127)
        Me.cboBrandName.Name = "cboBrandName"
        Me.cboBrandName.Size = New System.Drawing.Size(350, 24)
        Me.cboBrandName.TabIndex = 59
        '
        'Label24
        '
        Me.Label24.AutoSize = True
        Me.Label24.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label24.ForeColor = System.Drawing.Color.Red
        Me.Label24.Location = New System.Drawing.Point(128, 256)
        Me.Label24.Name = "Label24"
        Me.Label24.Size = New System.Drawing.Size(16, 16)
        Me.Label24.TabIndex = 63
        Me.Label24.Text = "*"
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Red
        Me.Label21.Location = New System.Drawing.Point(454, 67)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(16, 16)
        Me.Label21.TabIndex = 62
        Me.Label21.Text = "*"
        '
        'Label23
        '
        Me.Label23.AutoSize = True
        Me.Label23.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label23.Location = New System.Drawing.Point(7, 161)
        Me.Label23.Name = "Label23"
        Me.Label23.Size = New System.Drawing.Size(94, 16)
        Me.Label23.TabIndex = 61
        Me.Label23.Text = "Product Size:"
        '
        'Label22
        '
        Me.Label22.AutoSize = True
        Me.Label22.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label22.Location = New System.Drawing.Point(464, 132)
        Me.Label22.Name = "Label22"
        Me.Label22.Size = New System.Drawing.Size(69, 16)
        Me.Label22.TabIndex = 66
        Me.Label22.Text = "Brand ID:"
        '
        'Label25
        '
        Me.Label25.AutoSize = True
        Me.Label25.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label25.Location = New System.Drawing.Point(418, 163)
        Me.Label25.Name = "Label25"
        Me.Label25.Size = New System.Drawing.Size(75, 16)
        Me.Label25.TabIndex = 65
        Me.Label25.Text = "Size Code:"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(7, 131)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(90, 16)
        Me.Label20.TabIndex = 64
        Me.Label20.Text = "Brand Name:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvData)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(6, 284)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(708, 166)
        Me.GroupBox1.TabIndex = 81
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Scanned L2 & L3 Data:"
        '
        'dgvData
        '
        Me.dgvData.AllowUserToAddRows = False
        Me.dgvData.AllowUserToDeleteRows = False
        Me.dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvData.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvData.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvData.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clnSel})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvData.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvData.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.dgvData.Location = New System.Drawing.Point(3, 19)
        Me.dgvData.Name = "dgvData"
        Me.dgvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvData.Size = New System.Drawing.Size(702, 144)
        Me.dgvData.TabIndex = 1
        '
        'clnSel
        '
        Me.clnSel.HeaderText = "Select"
        Me.clnSel.Name = "clnSel"
        Me.clnSel.Width = 54
        '
        'txtL1BarCode
        '
        Me.txtL1BarCode.BackColor = System.Drawing.Color.White
        Me.txtL1BarCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL1BarCode.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL1BarCode.Location = New System.Drawing.Point(156, 88)
        Me.txtL1BarCode.MaxLength = 27
        Me.txtL1BarCode.Name = "txtL1BarCode"
        Me.txtL1BarCode.Size = New System.Drawing.Size(383, 30)
        Me.txtL1BarCode.TabIndex = 1
        '
        'txtL2barcode
        '
        Me.txtL2barcode.BackColor = System.Drawing.Color.White
        Me.txtL2barcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL2barcode.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL2barcode.Location = New System.Drawing.Point(143, 252)
        Me.txtL2barcode.MaxLength = 20
        Me.txtL2barcode.Name = "txtL2barcode"
        Me.txtL2barcode.Size = New System.Drawing.Size(294, 26)
        Me.txtL2barcode.TabIndex = 2
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(12, 257)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(120, 16)
        Me.Label3.TabIndex = 73
        Me.Label3.Text = "Scan L2 barcode:"
        '
        'btndel
        '
        Me.btndel.BackColor = System.Drawing.Color.Tomato
        Me.btndel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btndel.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btndel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btndel.Location = New System.Drawing.Point(617, 457)
        Me.btndel.Name = "btndel"
        Me.btndel.Size = New System.Drawing.Size(94, 32)
        Me.btndel.TabIndex = 82
        Me.btndel.Text = "DELETE"
        Me.btndel.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btndel.UseVisualStyleBackColor = False
        '
        'btnMapL1L2L3
        '
        Me.btnMapL1L2L3.BackColor = System.Drawing.Color.MediumSpringGreen
        Me.btnMapL1L2L3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMapL1L2L3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnMapL1L2L3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMapL1L2L3.Location = New System.Drawing.Point(526, 241)
        Me.btnMapL1L2L3.Name = "btnMapL1L2L3"
        Me.btnMapL1L2L3.Size = New System.Drawing.Size(136, 44)
        Me.btnMapL1L2L3.TabIndex = 82
        Me.btnMapL1L2L3.Text = "Map:L1-L2-L3"
        Me.btnMapL1L2L3.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnMapL1L2L3.UseVisualStyleBackColor = False
        '
        'btnclr
        '
        Me.btnclr.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.clr
        Me.btnclr.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclr.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclr.Location = New System.Drawing.Point(668, 241)
        Me.btnclr.Name = "btnclr"
        Me.btnclr.Size = New System.Drawing.Size(45, 44)
        Me.btnclr.TabIndex = 83
        Me.btnclr.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(246, 195)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(152, 16)
        Me.Label4.TabIndex = 73
        Me.Label4.Text = "No. of L3-units per L2:"
        '
        'txtnoL3perL2
        '
        Me.txtnoL3perL2.BackColor = System.Drawing.Color.LightGray
        Me.txtnoL3perL2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtnoL3perL2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtnoL3perL2.Location = New System.Drawing.Point(397, 191)
        Me.txtnoL3perL2.Name = "txtnoL3perL2"
        Me.txtnoL3perL2.ReadOnly = True
        Me.txtnoL3perL2.Size = New System.Drawing.Size(55, 23)
        Me.txtnoL3perL2.TabIndex = 80
        '
        'frmL1L2L3Map
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(718, 500)
        Me.Controls.Add(Me.btnclr)
        Me.Controls.Add(Me.btnMapL1L2L3)
        Me.Controls.Add(Me.btndel)
        Me.Controls.Add(Me.txtL2barcode)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txtnoL3perL2)
        Me.Controls.Add(Me.txtnoofL3perL1)
        Me.Controls.Add(Me.txtnoofL2)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label32)
        Me.Controls.Add(Me.Label34)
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
        Me.Controls.Add(Me.txtL1BarCode)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmL1L2L3Map"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmL1L2L3Map"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtnoofL3perL1 As System.Windows.Forms.TextBox
    Friend WithEvents txtnoofL2 As System.Windows.Forms.TextBox
    Friend WithEvents Label32 As System.Windows.Forms.Label
    Friend WithEvents Label34 As System.Windows.Forms.Label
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
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtL1BarCode As System.Windows.Forms.TextBox
    Friend WithEvents txtL2barcode As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents dgvData As System.Windows.Forms.DataGridView
    Friend WithEvents btndel As System.Windows.Forms.Button
    Friend WithEvents btnMapL1L2L3 As System.Windows.Forms.Button
    Friend WithEvents btnclr As System.Windows.Forms.Button
    Friend WithEvents clnSel As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtnoL3perL2 As System.Windows.Forms.TextBox
End Class
