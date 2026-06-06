<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSrchMagzineStock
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSrchMagzineStock))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label6 = New System.Windows.Forms.Label
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.chkAllMag = New System.Windows.Forms.CheckBox
        Me.chkMAG = New System.Windows.Forms.CheckBox
        Me.pbSrch = New System.Windows.Forms.PictureBox
        Me.gbUnderMAG = New System.Windows.Forms.GroupBox
        Me.chkbrand = New System.Windows.Forms.CheckBox
        Me.chkpsize = New System.Windows.Forms.CheckBox
        Me.txtsizeCode = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.cbobname = New System.Windows.Forms.ComboBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtbid = New System.Windows.Forms.TextBox
        Me.cbopsize = New System.Windows.Forms.ComboBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.cboMAG = New System.Windows.Forms.ComboBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.btnMFGexcel = New System.Windows.Forms.Button
        Me.btnclr = New System.Windows.Forms.Button
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.dgvStockData = New System.Windows.Forms.DataGridView
        Me.sfdiag = New System.Windows.Forms.SaveFileDialog
        Me.Label8 = New System.Windows.Forms.Label
        Me.txttotBox = New System.Windows.Forms.TextBox
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.pbSrch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.gbUnderMAG.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgvStockData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Location = New System.Drawing.Point(-3, -4)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(809, 60)
        Me.Panel1.TabIndex = 67
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(57, 24)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(234, 19)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "MAGAZINE STOCK DETAILS"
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
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.chkAllMag)
        Me.GroupBox1.Controls.Add(Me.chkMAG)
        Me.GroupBox1.Controls.Add(Me.pbSrch)
        Me.GroupBox1.Controls.Add(Me.gbUnderMAG)
        Me.GroupBox1.Controls.Add(Me.Label11)
        Me.GroupBox1.Controls.Add(Me.cboMAG)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(4, 62)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(772, 258)
        Me.GroupBox1.TabIndex = 70
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Activate && Select Data Filters:"
        '
        'chkAllMag
        '
        Me.chkAllMag.AutoSize = True
        Me.chkAllMag.Checked = True
        Me.chkAllMag.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllMag.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkAllMag.ForeColor = System.Drawing.Color.Red
        Me.chkAllMag.Location = New System.Drawing.Point(223, 56)
        Me.chkAllMag.Name = "chkAllMag"
        Me.chkAllMag.Size = New System.Drawing.Size(41, 18)
        Me.chkAllMag.TabIndex = 122
        Me.chkAllMag.Text = "All"
        Me.chkAllMag.UseVisualStyleBackColor = True
        '
        'chkMAG
        '
        Me.chkMAG.AutoSize = True
        Me.chkMAG.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkMAG.ForeColor = System.Drawing.Color.Red
        Me.chkMAG.Location = New System.Drawing.Point(122, 30)
        Me.chkMAG.Name = "chkMAG"
        Me.chkMAG.Size = New System.Drawing.Size(64, 18)
        Me.chkMAG.TabIndex = 122
        Me.chkMAG.Text = "Active"
        Me.chkMAG.UseVisualStyleBackColor = True
        '
        'pbSrch
        '
        Me.pbSrch.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.srch
        Me.pbSrch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.pbSrch.Location = New System.Drawing.Point(279, 202)
        Me.pbSrch.Name = "pbSrch"
        Me.pbSrch.Size = New System.Drawing.Size(45, 46)
        Me.pbSrch.TabIndex = 3
        Me.pbSrch.TabStop = False
        '
        'gbUnderMAG
        '
        Me.gbUnderMAG.Controls.Add(Me.chkbrand)
        Me.gbUnderMAG.Controls.Add(Me.chkpsize)
        Me.gbUnderMAG.Controls.Add(Me.txtsizeCode)
        Me.gbUnderMAG.Controls.Add(Me.Label7)
        Me.gbUnderMAG.Controls.Add(Me.Label9)
        Me.gbUnderMAG.Controls.Add(Me.cbobname)
        Me.gbUnderMAG.Controls.Add(Me.Label10)
        Me.gbUnderMAG.Controls.Add(Me.txtbid)
        Me.gbUnderMAG.Controls.Add(Me.cbopsize)
        Me.gbUnderMAG.Controls.Add(Me.Label2)
        Me.gbUnderMAG.Controls.Add(Me.Label1)
        Me.gbUnderMAG.Controls.Add(Me.Label4)
        Me.gbUnderMAG.Enabled = False
        Me.gbUnderMAG.Location = New System.Drawing.Point(340, 20)
        Me.gbUnderMAG.Name = "gbUnderMAG"
        Me.gbUnderMAG.Size = New System.Drawing.Size(423, 226)
        Me.gbUnderMAG.TabIndex = 121
        Me.gbUnderMAG.TabStop = False
        Me.gbUnderMAG.Text = "Under Magazine:"
        '
        'chkbrand
        '
        Me.chkbrand.AutoSize = True
        Me.chkbrand.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkbrand.ForeColor = System.Drawing.Color.Red
        Me.chkbrand.Location = New System.Drawing.Point(97, 28)
        Me.chkbrand.Name = "chkbrand"
        Me.chkbrand.Size = New System.Drawing.Size(64, 18)
        Me.chkbrand.TabIndex = 122
        Me.chkbrand.Text = "Active"
        Me.chkbrand.UseVisualStyleBackColor = True
        '
        'chkpsize
        '
        Me.chkpsize.AutoSize = True
        Me.chkpsize.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkpsize.ForeColor = System.Drawing.Color.Red
        Me.chkpsize.Location = New System.Drawing.Point(148, 135)
        Me.chkpsize.Name = "chkpsize"
        Me.chkpsize.Size = New System.Drawing.Size(64, 18)
        Me.chkpsize.TabIndex = 122
        Me.chkpsize.Text = "Active"
        Me.chkpsize.UseVisualStyleBackColor = True
        '
        'txtsizeCode
        '
        Me.txtsizeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtsizeCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtsizeCode.Location = New System.Drawing.Point(118, 188)
        Me.txtsizeCode.Name = "txtsizeCode"
        Me.txtsizeCode.ReadOnly = True
        Me.txtsizeCode.Size = New System.Drawing.Size(81, 23)
        Me.txtsizeCode.TabIndex = 116
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(16, 133)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(130, 18)
        Me.Label7.TabIndex = 68
        Me.Label7.Text = "By Product Size:"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(15, 164)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(94, 16)
        Me.Label9.TabIndex = 115
        Me.Label9.Text = "Product Size:"
        '
        'cbobname
        '
        Me.cbobname.Enabled = False
        Me.cbobname.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbobname.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbobname.FormattingEnabled = True
        Me.cbobname.Location = New System.Drawing.Point(120, 51)
        Me.cbobname.Name = "cbobname"
        Me.cbobname.Size = New System.Drawing.Size(283, 24)
        Me.cbobname.TabIndex = 112
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(34, 192)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(75, 16)
        Me.Label10.TabIndex = 113
        Me.Label10.Text = "Size Code:"
        '
        'txtbid
        '
        Me.txtbid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtbid.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtbid.Location = New System.Drawing.Point(119, 79)
        Me.txtbid.Name = "txtbid"
        Me.txtbid.ReadOnly = True
        Me.txtbid.Size = New System.Drawing.Size(81, 23)
        Me.txtbid.TabIndex = 116
        '
        'cbopsize
        '
        Me.cbopsize.Enabled = False
        Me.cbopsize.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbopsize.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbopsize.FormattingEnabled = True
        Me.cbopsize.Location = New System.Drawing.Point(118, 160)
        Me.cbopsize.Name = "cbopsize"
        Me.cbopsize.Size = New System.Drawing.Size(283, 24)
        Me.cbopsize.TabIndex = 112
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(38, 83)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 16)
        Me.Label2.TabIndex = 113
        Me.Label2.Text = "Brand ID:"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(18, 26)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(80, 18)
        Me.Label1.TabIndex = 68
        Me.Label1.Text = "By Brand:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(17, 56)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(90, 16)
        Me.Label4.TabIndex = 115
        Me.Label4.Text = "Brand Name:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(8, 217)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(265, 18)
        Me.Label11.TabIndex = 68
        Me.Label11.Text = "Search Data with activated filters:"
        '
        'cboMAG
        '
        Me.cboMAG.Enabled = False
        Me.cboMAG.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboMAG.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboMAG.FormattingEnabled = True
        Me.cboMAG.Location = New System.Drawing.Point(133, 53)
        Me.cboMAG.Name = "cboMAG"
        Me.cboMAG.Size = New System.Drawing.Size(83, 24)
        Me.cboMAG.TabIndex = 112
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(10, 58)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(121, 16)
        Me.Label3.TabIndex = 115
        Me.Label3.Text = "MAG Name/Code:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(11, 28)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(107, 18)
        Me.Label5.TabIndex = 68
        Me.Label5.Text = "By Magazine:"
        '
        'btnMFGexcel
        '
        Me.btnMFGexcel.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.excel
        Me.btnMFGexcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnMFGexcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMFGexcel.Location = New System.Drawing.Point(743, 325)
        Me.btnMFGexcel.Name = "btnMFGexcel"
        Me.btnMFGexcel.Size = New System.Drawing.Size(33, 35)
        Me.btnMFGexcel.TabIndex = 125
        Me.btnMFGexcel.UseVisualStyleBackColor = True
        '
        'btnclr
        '
        Me.btnclr.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.clr
        Me.btnclr.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclr.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclr.Location = New System.Drawing.Point(706, 325)
        Me.btnclr.Name = "btnclr"
        Me.btnclr.Size = New System.Drawing.Size(32, 35)
        Me.btnclr.TabIndex = 124
        Me.btnclr.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dgvStockData)
        Me.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(5, 356)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(771, 186)
        Me.GroupBox2.TabIndex = 123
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
        Me.dgvStockData.Size = New System.Drawing.Size(765, 164)
        Me.dgvStockData.TabIndex = 0
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(7, 331)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(87, 16)
        Me.Label8.TabIndex = 113
        Me.Label8.Text = "Total Boxes:"
        Me.Label8.Visible = False
        '
        'txttotBox
        '
        Me.txttotBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txttotBox.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txttotBox.Location = New System.Drawing.Point(95, 327)
        Me.txttotBox.Name = "txttotBox"
        Me.txttotBox.ReadOnly = True
        Me.txttotBox.Size = New System.Drawing.Size(81, 23)
        Me.txttotBox.TabIndex = 116
        Me.txttotBox.Visible = False
        '
        'frmSrchMagzineStock
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(780, 545)
        Me.Controls.Add(Me.btnMFGexcel)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.txttotBox)
        Me.Controls.Add(Me.btnclr)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label8)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmSrchMagzineStock"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Search Magzine Stock"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.pbSrch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.gbUnderMAG.ResumeLayout(False)
        Me.gbUnderMAG.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.dgvStockData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents pbSrch As System.Windows.Forms.PictureBox
    Friend WithEvents gbUnderMAG As System.Windows.Forms.GroupBox
    Friend WithEvents chkbrand As System.Windows.Forms.CheckBox
    Friend WithEvents chkpsize As System.Windows.Forms.CheckBox
    Friend WithEvents txtsizeCode As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents cbobname As System.Windows.Forms.ComboBox
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtbid As System.Windows.Forms.TextBox
    Friend WithEvents cbopsize As System.Windows.Forms.ComboBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents chkMAG As System.Windows.Forms.CheckBox
    Friend WithEvents cboMAG As System.Windows.Forms.ComboBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents chkAllMag As System.Windows.Forms.CheckBox
    Friend WithEvents btnMFGexcel As System.Windows.Forms.Button
    Friend WithEvents btnclr As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvStockData As System.Windows.Forms.DataGridView
    Friend WithEvents sfdiag As System.Windows.Forms.SaveFileDialog
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txttotBox As System.Windows.Forms.TextBox
End Class
