<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSrchDispatchStatus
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSrchDispatchStatus))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label6 = New System.Windows.Forms.Label
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.btnMFGexcel = New System.Windows.Forms.Button
        Me.txttotBox = New System.Windows.Forms.TextBox
        Me.btnclr = New System.Windows.Forms.Button
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.dgvStockData = New System.Windows.Forms.DataGridView
        Me.Label8 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.cboTruck = New System.Windows.Forms.ComboBox
        Me.cboIndent = New System.Windows.Forms.ComboBox
        Me.dtpDisDt = New System.Windows.Forms.DateTimePicker
        Me.chkTruck = New System.Windows.Forms.CheckBox
        Me.chkIndentNo = New System.Windows.Forms.CheckBox
        Me.chkDisDt = New System.Windows.Forms.CheckBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.pbSrch = New System.Windows.Forms.PictureBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.sfdiag = New System.Windows.Forms.SaveFileDialog
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgvStockData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.pbSrch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Location = New System.Drawing.Point(-2, -5)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(809, 60)
        Me.Panel1.TabIndex = 68
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(57, 24)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(171, 19)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "DISPATCH DETAILS"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.srch
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Location = New System.Drawing.Point(6, 8)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(45, 46)
        Me.PictureBox2.TabIndex = 3
        Me.PictureBox2.TabStop = False
        '
        'btnMFGexcel
        '
        Me.btnMFGexcel.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.excel
        Me.btnMFGexcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnMFGexcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMFGexcel.Location = New System.Drawing.Point(743, 233)
        Me.btnMFGexcel.Name = "btnMFGexcel"
        Me.btnMFGexcel.Size = New System.Drawing.Size(33, 35)
        Me.btnMFGexcel.TabIndex = 130
        Me.btnMFGexcel.UseVisualStyleBackColor = True
        '
        'txttotBox
        '
        Me.txttotBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txttotBox.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttotBox.Location = New System.Drawing.Point(95, 235)
        Me.txttotBox.Name = "txttotBox"
        Me.txttotBox.ReadOnly = True
        Me.txttotBox.Size = New System.Drawing.Size(81, 23)
        Me.txttotBox.TabIndex = 127
        '
        'btnclr
        '
        Me.btnclr.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.clr
        Me.btnclr.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclr.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclr.Location = New System.Drawing.Point(706, 233)
        Me.btnclr.Name = "btnclr"
        Me.btnclr.Size = New System.Drawing.Size(32, 35)
        Me.btnclr.TabIndex = 129
        Me.btnclr.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dgvStockData)
        Me.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(5, 273)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(771, 246)
        Me.GroupBox2.TabIndex = 128
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "Stock Details:"
        '
        'dgvStockData
        '
        Me.dgvStockData.AllowUserToAddRows = False
        Me.dgvStockData.AllowUserToDeleteRows = False
        Me.dgvStockData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvStockData.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvStockData.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvStockData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvStockData.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvStockData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvStockData.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvStockData.Location = New System.Drawing.Point(3, 19)
        Me.dgvStockData.Name = "dgvStockData"
        Me.dgvStockData.ReadOnly = True
        Me.dgvStockData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStockData.Size = New System.Drawing.Size(765, 224)
        Me.dgvStockData.TabIndex = 0
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(7, 239)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(87, 16)
        Me.Label8.TabIndex = 126
        Me.Label8.Text = "Total Boxes:"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.cboTruck)
        Me.GroupBox1.Controls.Add(Me.cboIndent)
        Me.GroupBox1.Controls.Add(Me.dtpDisDt)
        Me.GroupBox1.Controls.Add(Me.chkTruck)
        Me.GroupBox1.Controls.Add(Me.chkIndentNo)
        Me.GroupBox1.Controls.Add(Me.chkDisDt)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.pbSrch)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(4, 61)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(772, 164)
        Me.GroupBox1.TabIndex = 131
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Activate && Select Data Filters:"
        '
        'cboTruck
        '
        Me.cboTruck.Enabled = False
        Me.cboTruck.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboTruck.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboTruck.FormattingEnabled = True
        Me.cboTruck.Location = New System.Drawing.Point(14, 121)
        Me.cboTruck.Name = "cboTruck"
        Me.cboTruck.Size = New System.Drawing.Size(194, 24)
        Me.cboTruck.TabIndex = 124
        '
        'cboIndent
        '
        Me.cboIndent.Enabled = False
        Me.cboIndent.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboIndent.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboIndent.FormattingEnabled = True
        Me.cboIndent.Location = New System.Drawing.Point(293, 54)
        Me.cboIndent.Name = "cboIndent"
        Me.cboIndent.Size = New System.Drawing.Size(194, 24)
        Me.cboIndent.TabIndex = 124
        '
        'dtpDisDt
        '
        Me.dtpDisDt.Enabled = False
        Me.dtpDisDt.Location = New System.Drawing.Point(14, 55)
        Me.dtpDisDt.Name = "dtpDisDt"
        Me.dtpDisDt.Size = New System.Drawing.Size(137, 23)
        Me.dtpDisDt.TabIndex = 123
        '
        'chkTruck
        '
        Me.chkTruck.AutoSize = True
        Me.chkTruck.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkTruck.ForeColor = System.Drawing.Color.Red
        Me.chkTruck.Location = New System.Drawing.Point(124, 99)
        Me.chkTruck.Name = "chkTruck"
        Me.chkTruck.Size = New System.Drawing.Size(64, 18)
        Me.chkTruck.TabIndex = 122
        Me.chkTruck.Text = "Active"
        Me.chkTruck.UseVisualStyleBackColor = True
        '
        'chkIndentNo
        '
        Me.chkIndentNo.AutoSize = True
        Me.chkIndentNo.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkIndentNo.ForeColor = System.Drawing.Color.Red
        Me.chkIndentNo.Location = New System.Drawing.Point(455, 30)
        Me.chkIndentNo.Name = "chkIndentNo"
        Me.chkIndentNo.Size = New System.Drawing.Size(64, 18)
        Me.chkIndentNo.TabIndex = 122
        Me.chkIndentNo.Text = "Active"
        Me.chkIndentNo.UseVisualStyleBackColor = True
        '
        'chkDisDt
        '
        Me.chkDisDt.AutoSize = True
        Me.chkDisDt.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDisDt.ForeColor = System.Drawing.Color.Red
        Me.chkDisDt.Location = New System.Drawing.Point(153, 30)
        Me.chkDisDt.Name = "chkDisDt"
        Me.chkDisDt.Size = New System.Drawing.Size(64, 18)
        Me.chkDisDt.TabIndex = 122
        Me.chkDisDt.Text = "Active"
        Me.chkDisDt.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(12, 98)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(108, 18)
        Me.Label2.TabIndex = 68
        Me.Label2.Text = "By Truck No.:"
        '
        'pbSrch
        '
        Me.pbSrch.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.srch
        Me.pbSrch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pbSrch.Location = New System.Drawing.Point(514, 102)
        Me.pbSrch.Name = "pbSrch"
        Me.pbSrch.Size = New System.Drawing.Size(45, 46)
        Me.pbSrch.TabIndex = 3
        Me.pbSrch.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(290, 28)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(165, 18)
        Me.Label1.TabIndex = 68
        Me.Label1.Text = "By RE-11 Indent No.:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(243, 117)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(265, 18)
        Me.Label11.TabIndex = 68
        Me.Label11.Text = "Search Data with activated filters:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(11, 28)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(140, 18)
        Me.Label5.TabIndex = 68
        Me.Label5.Text = "By Dispatch Date:"
        '
        'frmSrchDispatchStatus
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(780, 522)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnMFGexcel)
        Me.Controls.Add(Me.txttotBox)
        Me.Controls.Add(Me.btnclr)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmSrchDispatchStatus"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Search Dispatch Status"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.dgvStockData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.pbSrch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents btnMFGexcel As System.Windows.Forms.Button
    Friend WithEvents txttotBox As System.Windows.Forms.TextBox
    Friend WithEvents btnclr As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvStockData As System.Windows.Forms.DataGridView
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents chkDisDt As System.Windows.Forms.CheckBox
    Friend WithEvents pbSrch As System.Windows.Forms.PictureBox
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents dtpDisDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents chkIndentNo As System.Windows.Forms.CheckBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cboIndent As System.Windows.Forms.ComboBox
    Friend WithEvents chkTruck As System.Windows.Forms.CheckBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents cboTruck As System.Windows.Forms.ComboBox
    Friend WithEvents sfdiag As System.Windows.Forms.SaveFileDialog
End Class
