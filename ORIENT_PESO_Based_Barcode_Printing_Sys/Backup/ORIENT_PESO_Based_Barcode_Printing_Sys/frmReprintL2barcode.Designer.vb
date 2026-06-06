<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmReprintL2barcode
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmReprintL2barcode))
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label2 = New System.Windows.Forms.Label
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.dtpReprintDt = New System.Windows.Forms.DateTimePicker
        Me.txtBarCode = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.cboPlantCode = New System.Windows.Forms.ComboBox
        Me.cboPlantName = New System.Windows.Forms.ComboBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtfromSrno = New System.Windows.Forms.TextBox
        Me.txtToSrno = New System.Windows.Forms.TextBox
        Me.rbtnbarcode = New System.Windows.Forms.RadioButton
        Me.rbtnsrno = New System.Windows.Forms.RadioButton
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer
        Me.LineShape1 = New Microsoft.VisualBasic.PowerPacks.LineShape
        Me.btnreset = New System.Windows.Forms.Button
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dgvReprintData = New System.Windows.Forms.DataGridView
        Me.clnsel = New System.Windows.Forms.DataGridViewCheckBoxColumn
        Me.btnClr = New System.Windows.Forms.Button
        Me.btnRePrint = New System.Windows.Forms.Button
        Me.btnFetchData = New System.Windows.Forms.Button
        Me.Label6 = New System.Windows.Forms.Label
        Me.cbomcode = New System.Windows.Forms.ComboBox
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.dtpReprintDt)
        Me.Panel1.Location = New System.Drawing.Point(-2, -3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(838, 60)
        Me.Panel1.TabIndex = 22
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(52, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(195, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "REPRINT L2-BARCODE"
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
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(611, 17)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(80, 16)
        Me.Label3.TabIndex = 40
        Me.Label3.Text = "Reprint Dt:"
        '
        'dtpReprintDt
        '
        Me.dtpReprintDt.Enabled = False
        Me.dtpReprintDt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpReprintDt.Location = New System.Drawing.Point(693, 14)
        Me.dtpReprintDt.Name = "dtpReprintDt"
        Me.dtpReprintDt.Size = New System.Drawing.Size(123, 23)
        Me.dtpReprintDt.TabIndex = 39
        '
        'txtBarCode
        '
        Me.txtBarCode.BackColor = System.Drawing.Color.White
        Me.txtBarCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtBarCode.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtBarCode.Location = New System.Drawing.Point(181, 63)
        Me.txtBarCode.MaxLength = 20
        Me.txtBarCode.Name = "txtBarCode"
        Me.txtBarCode.Size = New System.Drawing.Size(383, 30)
        Me.txtBarCode.TabIndex = 42
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(15, 69)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(165, 16)
        Me.Label1.TabIndex = 41
        Me.Label1.Text = "Scan/Enter L2-Barcode:"
        '
        'cboPlantCode
        '
        Me.cboPlantCode.Enabled = False
        Me.cboPlantCode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPlantCode.FormattingEnabled = True
        Me.cboPlantCode.Location = New System.Drawing.Point(479, 99)
        Me.cboPlantCode.Name = "cboPlantCode"
        Me.cboPlantCode.Size = New System.Drawing.Size(75, 24)
        Me.cboPlantCode.TabIndex = 60
        '
        'cboPlantName
        '
        Me.cboPlantName.Enabled = False
        Me.cboPlantName.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboPlantName.FormattingEnabled = True
        Me.cboPlantName.Location = New System.Drawing.Point(181, 99)
        Me.cboPlantName.Name = "cboPlantName"
        Me.cboPlantName.Size = New System.Drawing.Size(196, 24)
        Me.cboPlantName.TabIndex = 59
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(386, 101)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(82, 16)
        Me.Label13.TabIndex = 61
        Me.Label13.Text = "Plant Code:"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(95, 102)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(85, 16)
        Me.Label11.TabIndex = 62
        Me.Label11.Text = "Plant Name:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(98, 168)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(82, 16)
        Me.Label4.TabIndex = 62
        Me.Label4.Text = "From Srno.:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(325, 168)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(66, 16)
        Me.Label5.TabIndex = 62
        Me.Label5.Text = "To Srno.:"
        '
        'txtfromSrno
        '
        Me.txtfromSrno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtfromSrno.Enabled = False
        Me.txtfromSrno.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtfromSrno.Location = New System.Drawing.Point(181, 163)
        Me.txtfromSrno.Name = "txtfromSrno"
        Me.txtfromSrno.Size = New System.Drawing.Size(137, 26)
        Me.txtfromSrno.TabIndex = 65
        '
        'txtToSrno
        '
        Me.txtToSrno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtToSrno.Enabled = False
        Me.txtToSrno.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtToSrno.Location = New System.Drawing.Point(397, 164)
        Me.txtToSrno.Name = "txtToSrno"
        Me.txtToSrno.Size = New System.Drawing.Size(137, 26)
        Me.txtToSrno.TabIndex = 65
        '
        'rbtnbarcode
        '
        Me.rbtnbarcode.AutoSize = True
        Me.rbtnbarcode.Checked = True
        Me.rbtnbarcode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtnbarcode.ForeColor = System.Drawing.Color.DarkRed
        Me.rbtnbarcode.Location = New System.Drawing.Point(570, 69)
        Me.rbtnbarcode.Name = "rbtnbarcode"
        Me.rbtnbarcode.Size = New System.Drawing.Size(99, 20)
        Me.rbtnbarcode.TabIndex = 67
        Me.rbtnbarcode.TabStop = True
        Me.rbtnbarcode.Text = "By Barcode"
        Me.rbtnbarcode.UseVisualStyleBackColor = True
        '
        'rbtnsrno
        '
        Me.rbtnsrno.AutoSize = True
        Me.rbtnsrno.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.rbtnsrno.ForeColor = System.Drawing.Color.DarkRed
        Me.rbtnsrno.Location = New System.Drawing.Point(570, 101)
        Me.rbtnsrno.Name = "rbtnsrno"
        Me.rbtnsrno.Size = New System.Drawing.Size(80, 20)
        Me.rbtnsrno.TabIndex = 67
        Me.rbtnsrno.Text = "By Srno."
        Me.rbtnsrno.UseVisualStyleBackColor = True
        '
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.LineShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(831, 513)
        Me.ShapeContainer1.TabIndex = 68
        Me.ShapeContainer1.TabStop = False
        '
        'LineShape1
        '
        Me.LineShape1.BorderWidth = 2
        Me.LineShape1.Name = "LineShape1"
        Me.LineShape1.X1 = -1
        Me.LineShape1.X2 = 833
        Me.LineShape1.Y1 = 198
        Me.LineShape1.Y2 = 198
        '
        'btnreset
        '
        Me.btnreset.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.reset
        Me.btnreset.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnreset.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnreset.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnreset.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnreset.Location = New System.Drawing.Point(771, 111)
        Me.btnreset.Name = "btnreset"
        Me.btnreset.Size = New System.Drawing.Size(53, 47)
        Me.btnreset.TabIndex = 70
        Me.btnreset.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnreset.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvReprintData)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(4, 202)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(823, 200)
        Me.GroupBox1.TabIndex = 69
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
        Me.dgvReprintData.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.clnsel})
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
        Me.dgvReprintData.Size = New System.Drawing.Size(817, 179)
        Me.dgvReprintData.TabIndex = 1
        '
        'clnsel
        '
        Me.clnsel.HeaderText = "Select"
        Me.clnsel.Name = "clnsel"
        Me.clnsel.Width = 50
        '
        'btnClr
        '
        Me.btnClr.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClr.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnClr.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnClr.Location = New System.Drawing.Point(577, 469)
        Me.btnClr.Name = "btnClr"
        Me.btnClr.Size = New System.Drawing.Size(120, 36)
        Me.btnClr.TabIndex = 75
        Me.btnClr.Text = "CLEAR"
        Me.btnClr.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnClr.UseVisualStyleBackColor = True
        '
        'btnRePrint
        '
        Me.btnRePrint.BackColor = System.Drawing.Color.Wheat
        Me.btnRePrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRePrint.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnRePrint.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.qr
        Me.btnRePrint.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRePrint.Location = New System.Drawing.Point(577, 411)
        Me.btnRePrint.Name = "btnRePrint"
        Me.btnRePrint.Size = New System.Drawing.Size(217, 52)
        Me.btnRePrint.TabIndex = 74
        Me.btnRePrint.Text = "RE-PRINT BARCODE"
        Me.btnRePrint.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.btnRePrint.UseVisualStyleBackColor = False
        '
        'btnFetchData
        '
        Me.btnFetchData.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.E1
        Me.btnFetchData.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFetchData.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFetchData.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnFetchData.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnFetchData.Location = New System.Drawing.Point(712, 111)
        Me.btnFetchData.Name = "btnFetchData"
        Me.btnFetchData.Size = New System.Drawing.Size(53, 47)
        Me.btnFetchData.TabIndex = 71
        Me.btnFetchData.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnFetchData.UseVisualStyleBackColor = True
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(78, 134)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(102, 16)
        Me.Label6.TabIndex = 61
        Me.Label6.Text = "Machine Code:"
        '
        'cbomcode
        '
        Me.cbomcode.Enabled = False
        Me.cbomcode.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbomcode.FormattingEnabled = True
        Me.cbomcode.Location = New System.Drawing.Point(183, 130)
        Me.cbomcode.Name = "cbomcode"
        Me.cbomcode.Size = New System.Drawing.Size(75, 24)
        Me.cbomcode.TabIndex = 60
        '
        'frmReprintL2barcode
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(831, 513)
        Me.Controls.Add(Me.cbomcode)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.btnClr)
        Me.Controls.Add(Me.btnRePrint)
        Me.Controls.Add(Me.btnreset)
        Me.Controls.Add(Me.btnFetchData)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.rbtnsrno)
        Me.Controls.Add(Me.rbtnbarcode)
        Me.Controls.Add(Me.txtToSrno)
        Me.Controls.Add(Me.txtfromSrno)
        Me.Controls.Add(Me.cboPlantCode)
        Me.Controls.Add(Me.cboPlantName)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txtBarCode)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.ShapeContainer1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmReprintL2barcode"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "frmReprintL2barcode"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvReprintData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents dtpReprintDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents txtBarCode As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents cboPlantCode As System.Windows.Forms.ComboBox
    Friend WithEvents cboPlantName As System.Windows.Forms.ComboBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtfromSrno As System.Windows.Forms.TextBox
    Friend WithEvents txtToSrno As System.Windows.Forms.TextBox
    Friend WithEvents rbtnbarcode As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnsrno As System.Windows.Forms.RadioButton
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents LineShape1 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents btnreset As System.Windows.Forms.Button
    Friend WithEvents btnFetchData As System.Windows.Forms.Button
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvReprintData As System.Windows.Forms.DataGridView
    Friend WithEvents clnsel As System.Windows.Forms.DataGridViewCheckBoxColumn
    Friend WithEvents btnClr As System.Windows.Forms.Button
    Friend WithEvents btnRePrint As System.Windows.Forms.Button
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents cbomcode As System.Windows.Forms.ComboBox
End Class
