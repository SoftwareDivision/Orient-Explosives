<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReprintL3Barcode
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReprintL3Barcode))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label2 = New System.Windows.Forms.Label
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.gbMfgData = New System.Windows.Forms.GroupBox
        Me.txttoL3 = New System.Windows.Forms.TextBox
        Me.txtfromL3 = New System.Windows.Forms.TextBox
        Me.cboMachineCode = New System.Windows.Forms.ComboBox
        Me.cboPlantCode = New System.Windows.Forms.ComboBox
        Me.cboPlantName = New System.Windows.Forms.ComboBox
        Me.Label21 = New System.Windows.Forms.Label
        Me.Label18 = New System.Windows.Forms.Label
        Me.Label16 = New System.Windows.Forms.Label
        Me.Label14 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.Label20 = New System.Windows.Forms.Label
        Me.Label17 = New System.Windows.Forms.Label
        Me.Label15 = New System.Windows.Forms.Label
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.btnreset = New System.Windows.Forms.Button
        Me.btnFetchData = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dgvReprintData = New System.Windows.Forms.DataGridView
        Me.btnreprint = New System.Windows.Forms.Button
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbMfgData.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvReprintData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(-3, -4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(684, 60)
        Me.Panel1.TabIndex = 52
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(52, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(195, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "REPRINT L3-BARCODE"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.oper
        Me.PictureBox1.Location = New System.Drawing.Point(7, 7)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(45, 46)
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'gbMfgData
        '
        Me.gbMfgData.Controls.Add(Me.txttoL3)
        Me.gbMfgData.Controls.Add(Me.txtfromL3)
        Me.gbMfgData.Controls.Add(Me.cboMachineCode)
        Me.gbMfgData.Controls.Add(Me.cboPlantCode)
        Me.gbMfgData.Controls.Add(Me.cboPlantName)
        Me.gbMfgData.Controls.Add(Me.Label21)
        Me.gbMfgData.Controls.Add(Me.Label18)
        Me.gbMfgData.Controls.Add(Me.Label16)
        Me.gbMfgData.Controls.Add(Me.Label14)
        Me.gbMfgData.Controls.Add(Me.Label12)
        Me.gbMfgData.Controls.Add(Me.Label20)
        Me.gbMfgData.Controls.Add(Me.Label17)
        Me.gbMfgData.Controls.Add(Me.Label15)
        Me.gbMfgData.Controls.Add(Me.Label13)
        Me.gbMfgData.Controls.Add(Me.Label11)
        Me.gbMfgData.Location = New System.Drawing.Point(5, 62)
        Me.gbMfgData.Name = "gbMfgData"
        Me.gbMfgData.Size = New System.Drawing.Size(504, 149)
        Me.gbMfgData.TabIndex = 55
        Me.gbMfgData.TabStop = False
        '
        'txttoL3
        '
        Me.txttoL3.BackColor = System.Drawing.Color.White
        Me.txttoL3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txttoL3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttoL3.Location = New System.Drawing.Point(122, 105)
        Me.txttoL3.Name = "txttoL3"
        Me.txttoL3.Size = New System.Drawing.Size(143, 23)
        Me.txttoL3.TabIndex = 37
        '
        'txtfromL3
        '
        Me.txtfromL3.BackColor = System.Drawing.Color.White
        Me.txtfromL3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtfromL3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtfromL3.Location = New System.Drawing.Point(122, 76)
        Me.txtfromL3.Name = "txtfromL3"
        Me.txtfromL3.Size = New System.Drawing.Size(143, 23)
        Me.txtfromL3.TabIndex = 37
        '
        'cboMachineCode
        '
        Me.cboMachineCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboMachineCode.FormattingEnabled = True
        Me.cboMachineCode.Location = New System.Drawing.Point(123, 46)
        Me.cboMachineCode.Name = "cboMachineCode"
        Me.cboMachineCode.Size = New System.Drawing.Size(75, 24)
        Me.cboMachineCode.TabIndex = 6
        '
        'cboPlantCode
        '
        Me.cboPlantCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPlantCode.FormattingEnabled = True
        Me.cboPlantCode.Location = New System.Drawing.Point(421, 18)
        Me.cboPlantCode.Name = "cboPlantCode"
        Me.cboPlantCode.Size = New System.Drawing.Size(75, 24)
        Me.cboPlantCode.TabIndex = 5
        '
        'cboPlantName
        '
        Me.cboPlantName.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPlantName.FormattingEnabled = True
        Me.cboPlantName.Location = New System.Drawing.Point(122, 16)
        Me.cboPlantName.Name = "cboPlantName"
        Me.cboPlantName.Size = New System.Drawing.Size(196, 24)
        Me.cboPlantName.TabIndex = 4
        '
        'Label21
        '
        Me.Label21.AutoSize = True
        Me.Label21.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label21.ForeColor = System.Drawing.Color.Red
        Me.Label21.Location = New System.Drawing.Point(109, 109)
        Me.Label21.Name = "Label21"
        Me.Label21.Size = New System.Drawing.Size(16, 16)
        Me.Label21.TabIndex = 26
        Me.Label21.Text = "*"
        '
        'Label18
        '
        Me.Label18.AutoSize = True
        Me.Label18.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label18.ForeColor = System.Drawing.Color.Red
        Me.Label18.Location = New System.Drawing.Point(105, 79)
        Me.Label18.Name = "Label18"
        Me.Label18.Size = New System.Drawing.Size(16, 16)
        Me.Label18.TabIndex = 26
        Me.Label18.Text = "*"
        '
        'Label16
        '
        Me.Label16.AutoSize = True
        Me.Label16.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label16.ForeColor = System.Drawing.Color.Red
        Me.Label16.Location = New System.Drawing.Point(107, 50)
        Me.Label16.Name = "Label16"
        Me.Label16.Size = New System.Drawing.Size(16, 16)
        Me.Label16.TabIndex = 26
        Me.Label16.Text = "*"
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.ForeColor = System.Drawing.Color.Red
        Me.Label14.Location = New System.Drawing.Point(405, 22)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(16, 16)
        Me.Label14.TabIndex = 25
        Me.Label14.Text = "*"
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.ForeColor = System.Drawing.Color.Red
        Me.Label12.Location = New System.Drawing.Point(106, 20)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(16, 16)
        Me.Label12.TabIndex = 28
        Me.Label12.Text = "*"
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(84, 109)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(28, 16)
        Me.Label20.TabIndex = 16
        Me.Label20.Text = "To:"
        '
        'Label17
        '
        Me.Label17.AutoSize = True
        Me.Label17.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label17.Location = New System.Drawing.Point(66, 79)
        Me.Label17.Name = "Label17"
        Me.Label17.Size = New System.Drawing.Size(44, 16)
        Me.Label17.TabIndex = 16
        Me.Label17.Text = "From:"
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(11, 49)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(102, 16)
        Me.Label15.TabIndex = 16
        Me.Label15.Text = "Machine Code:"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(328, 20)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(82, 16)
        Me.Label13.TabIndex = 13
        Me.Label13.Text = "Plant Code:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(26, 19)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(85, 16)
        Me.Label11.TabIndex = 22
        Me.Label11.Text = "Plant Name:"
        '
        'btnreset
        '
        Me.btnreset.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.clr
        Me.btnreset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnreset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnreset.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnreset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreset.Location = New System.Drawing.Point(577, 169)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(53, 47)
        Me.btnreset.TabIndex = 57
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
        Me.btnFetchData.Location = New System.Drawing.Point(518, 169)
        Me.btnFetchData.Name = "btnFetchData"
        Me.btnFetchData.Size = New System.Drawing.Size(53, 47)
        Me.btnFetchData.TabIndex = 58
        Me.btnFetchData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnFetchData.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvReprintData)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(5, 222)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(667, 162)
        Me.GroupBox1.TabIndex = 56
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Data"
        '
        'dgvReprintData
        '
        Me.dgvReprintData.AllowUserToAddRows = False
        Me.dgvReprintData.AllowUserToDeleteRows = False
        Me.dgvReprintData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvReprintData.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvReprintData.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvReprintData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvReprintData.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvReprintData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvReprintData.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnKeystroke
        Me.dgvReprintData.Location = New System.Drawing.Point(3, 18)
        Me.dgvReprintData.Name = "dgvReprintData"
        Me.dgvReprintData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvReprintData.Size = New System.Drawing.Size(661, 141)
        Me.dgvReprintData.TabIndex = 1
        '
        'btnreprint
        '
        Me.btnreprint.BackColor = System.Drawing.Color.Wheat
        Me.btnreprint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnreprint.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnreprint.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.qr
        Me.btnreprint.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreprint.Location = New System.Drawing.Point(458, 391)
        Me.btnreprint.Name = "btnreprint"
        Me.btnreprint.Size = New System.Drawing.Size(214, 52)
        Me.btnreprint.TabIndex = 59
        Me.btnreprint.Text = "RE-PRINT BARCODE"
        Me.btnreprint.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnreprint.UseVisualStyleBackColor = False
        '
        'frmReprintL3Barcode
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(676, 451)
        Me.Controls.Add(Me.btnreprint)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.btnFetchData)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.gbMfgData)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmReprintL3Barcode"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmReprintL3Barcode"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbMfgData.ResumeLayout(False)
        Me.gbMfgData.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvReprintData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents gbMfgData As System.Windows.Forms.GroupBox
    Friend WithEvents cboMachineCode As System.Windows.Forms.ComboBox
    Friend WithEvents cboPlantCode As System.Windows.Forms.ComboBox
    Friend WithEvents cboPlantName As System.Windows.Forms.ComboBox
    Friend WithEvents Label16 As System.Windows.Forms.Label
    Friend WithEvents Label14 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents btnreset As System.Windows.Forms.Button
    Friend WithEvents btnFetchData As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvReprintData As System.Windows.Forms.DataGridView
    Friend WithEvents txtfromL3 As System.Windows.Forms.TextBox
    Friend WithEvents Label21 As System.Windows.Forms.Label
    Friend WithEvents Label18 As System.Windows.Forms.Label
    Friend WithEvents Label20 As System.Windows.Forms.Label
    Friend WithEvents Label17 As System.Windows.Forms.Label
    Friend WithEvents txttoL3 As System.Windows.Forms.TextBox
    Friend WithEvents btnreprint As System.Windows.Forms.Button
End Class
