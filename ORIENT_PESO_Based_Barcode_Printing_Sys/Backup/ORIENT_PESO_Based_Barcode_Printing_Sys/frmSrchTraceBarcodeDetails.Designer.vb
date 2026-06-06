<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSrchTraceBarcodeDetails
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
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSrchTraceBarcodeDetails))
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle
        Me.txtL1 = New System.Windows.Forms.TextBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label11 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtL2 = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtL3 = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dgvmfgData = New System.Windows.Forms.DataGridView
        Me.btnMFGexcel = New System.Windows.Forms.Button
        Me.btnclr = New System.Windows.Forms.Button
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.dgvL1L2L3 = New System.Windows.Forms.DataGridView
        Me.btnPCexcel = New System.Windows.Forms.Button
        Me.sfdiag = New System.Windows.Forms.SaveFileDialog
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label6 = New System.Windows.Forms.Label
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.ShapeContainer1 = New Microsoft.VisualBasic.PowerPacks.ShapeContainer
        Me.LineShape4 = New Microsoft.VisualBasic.PowerPacks.LineShape
        Me.LineShape3 = New Microsoft.VisualBasic.PowerPacks.LineShape
        Me.LineShape2 = New Microsoft.VisualBasic.PowerPacks.LineShape
        Me.LineShape1 = New Microsoft.VisualBasic.PowerPacks.LineShape
        Me.Label7 = New System.Windows.Forms.Label
        Me.txtL2int = New System.Windows.Forms.TextBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label10 = New System.Windows.Forms.Label
        Me.txtL3int = New System.Windows.Forms.TextBox
        Me.Label13 = New System.Windows.Forms.Label
        Me.txtL1netwt = New System.Windows.Forms.TextBox
        Me.Label15 = New System.Windows.Forms.Label
        Me.txtunit = New System.Windows.Forms.TextBox
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.PictureBox3 = New System.Windows.Forms.PictureBox
        Me.PictureBox4 = New System.Windows.Forms.PictureBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label12 = New System.Windows.Forms.Label
        Me.btnDISexcel = New System.Windows.Forms.Button
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.dgvDispatch = New System.Windows.Forms.DataGridView
        Me.GroupBox1.SuspendLayout()
        CType(Me.dgvmfgData, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        CType(Me.dgvL1L2L3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dgvDispatch, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'txtL1
        '
        Me.txtL1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL1.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL1.Location = New System.Drawing.Point(7, 93)
        Me.txtL1.MaxLength = 27
        Me.txtL1.Name = "txtL1"
        Me.txtL1.Size = New System.Drawing.Size(351, 27)
        Me.txtL1.TabIndex = 50
        Me.txtL1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(126, 67)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(101, 19)
        Me.Label3.TabIndex = 51
        Me.Label3.Text = "L1-Barcode"
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.ForeColor = System.Drawing.Color.Red
        Me.Label11.Location = New System.Drawing.Point(143, 126)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(69, 14)
        Me.Label11.TabIndex = 61
        Me.Label11.Text = "(27 Char.)"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(467, 67)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(101, 19)
        Me.Label1.TabIndex = 51
        Me.Label1.Text = "L2-Barcode"
        '
        'txtL2
        '
        Me.txtL2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL2.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL2.Location = New System.Drawing.Point(386, 93)
        Me.txtL2.MaxLength = 20
        Me.txtL2.Name = "txtL2"
        Me.txtL2.Size = New System.Drawing.Size(268, 27)
        Me.txtL2.TabIndex = 50
        Me.txtL2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.Red
        Me.Label2.Location = New System.Drawing.Point(483, 126)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 14)
        Me.Label2.TabIndex = 61
        Me.Label2.Text = "(20 Char.)"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(783, 67)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(101, 19)
        Me.Label4.TabIndex = 51
        Me.Label4.Text = "L3-Barcode"
        '
        'txtL3
        '
        Me.txtL3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL3.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL3.Location = New System.Drawing.Point(681, 93)
        Me.txtL3.MaxLength = 27
        Me.txtL3.Name = "txtL3"
        Me.txtL3.Size = New System.Drawing.Size(306, 27)
        Me.txtL3.TabIndex = 50
        Me.txtL3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.Red
        Me.Label5.Location = New System.Drawing.Point(800, 126)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(69, 14)
        Me.Label5.TabIndex = 61
        Me.Label5.Text = "(23 Char.)"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.dgvmfgData)
        Me.GroupBox1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(7, 162)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(980, 100)
        Me.GroupBox1.TabIndex = 62
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Manufacturing Details"
        '
        'dgvmfgData
        '
        Me.dgvmfgData.AllowUserToAddRows = False
        Me.dgvmfgData.AllowUserToDeleteRows = False
        Me.dgvmfgData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvmfgData.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvmfgData.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvmfgData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvmfgData.DefaultCellStyle = DataGridViewCellStyle1
        Me.dgvmfgData.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvmfgData.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvmfgData.Location = New System.Drawing.Point(3, 19)
        Me.dgvmfgData.Name = "dgvmfgData"
        Me.dgvmfgData.ReadOnly = True
        Me.dgvmfgData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvmfgData.Size = New System.Drawing.Size(974, 78)
        Me.dgvmfgData.TabIndex = 0
        '
        'btnMFGexcel
        '
        Me.btnMFGexcel.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.excel
        Me.btnMFGexcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnMFGexcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMFGexcel.Location = New System.Drawing.Point(954, 270)
        Me.btnMFGexcel.Name = "btnMFGexcel"
        Me.btnMFGexcel.Size = New System.Drawing.Size(33, 35)
        Me.btnMFGexcel.TabIndex = 64
        Me.btnMFGexcel.UseVisualStyleBackColor = True
        '
        'btnclr
        '
        Me.btnclr.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.clr
        Me.btnclr.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclr.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclr.Location = New System.Drawing.Point(917, 270)
        Me.btnclr.Name = "btnclr"
        Me.btnclr.Size = New System.Drawing.Size(32, 35)
        Me.btnclr.TabIndex = 63
        Me.btnclr.UseVisualStyleBackColor = True
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.dgvL1L2L3)
        Me.GroupBox2.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(7, 311)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(980, 183)
        Me.GroupBox2.TabIndex = 62
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "L1-L2-L3 Details"
        '
        'dgvL1L2L3
        '
        Me.dgvL1L2L3.AllowUserToAddRows = False
        Me.dgvL1L2L3.AllowUserToDeleteRows = False
        Me.dgvL1L2L3.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvL1L2L3.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvL1L2L3.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvL1L2L3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvL1L2L3.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvL1L2L3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvL1L2L3.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvL1L2L3.Location = New System.Drawing.Point(3, 19)
        Me.dgvL1L2L3.Name = "dgvL1L2L3"
        Me.dgvL1L2L3.ReadOnly = True
        Me.dgvL1L2L3.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvL1L2L3.Size = New System.Drawing.Size(974, 161)
        Me.dgvL1L2L3.TabIndex = 0
        '
        'btnPCexcel
        '
        Me.btnPCexcel.BackgroundImage = CType(resources.GetObject("btnPCexcel.BackgroundImage"), System.Drawing.Image)
        Me.btnPCexcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnPCexcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnPCexcel.Location = New System.Drawing.Point(954, 502)
        Me.btnPCexcel.Name = "btnPCexcel"
        Me.btnPCexcel.Size = New System.Drawing.Size(33, 35)
        Me.btnPCexcel.TabIndex = 64
        Me.btnPCexcel.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Location = New System.Drawing.Point(-3, -5)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(1288, 60)
        Me.Panel1.TabIndex = 65
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(57, 24)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(230, 19)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "TRACE-BARCODE-DETAILS"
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
        'ShapeContainer1
        '
        Me.ShapeContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ShapeContainer1.Margin = New System.Windows.Forms.Padding(0)
        Me.ShapeContainer1.Name = "ShapeContainer1"
        Me.ShapeContainer1.Shapes.AddRange(New Microsoft.VisualBasic.PowerPacks.Shape() {Me.LineShape4, Me.LineShape3, Me.LineShape2, Me.LineShape1})
        Me.ShapeContainer1.Size = New System.Drawing.Size(1277, 676)
        Me.ShapeContainer1.TabIndex = 66
        Me.ShapeContainer1.TabStop = False
        '
        'LineShape4
        '
        Me.LineShape4.BorderWidth = 2
        Me.LineShape4.Name = "LineShape4"
        Me.LineShape4.X1 = 994
        Me.LineShape4.X2 = 994
        Me.LineShape4.Y1 = 54
        Me.LineShape4.Y2 = 680
        '
        'LineShape3
        '
        Me.LineShape3.BorderWidth = 2
        Me.LineShape3.Name = "LineShape3"
        Me.LineShape3.X1 = 668
        Me.LineShape3.X2 = 668
        Me.LineShape3.Y1 = 53
        Me.LineShape3.Y2 = 150
        '
        'LineShape2
        '
        Me.LineShape2.BorderWidth = 2
        Me.LineShape2.Name = "LineShape2"
        Me.LineShape2.X1 = 373
        Me.LineShape2.X2 = 373
        Me.LineShape2.Y1 = 54
        Me.LineShape2.Y2 = 150
        '
        'LineShape1
        '
        Me.LineShape1.BorderWidth = 2
        Me.LineShape1.Name = "LineShape1"
        Me.LineShape1.X1 = 0
        Me.LineShape1.X2 = 1283
        Me.LineShape1.Y1 = 149
        Me.LineShape1.Y2 = 149
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.Green
        Me.Label7.Location = New System.Drawing.Point(1098, 94)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(85, 19)
        Me.Label7.TabIndex = 51
        Me.Label7.Text = "Summary"
        '
        'txtL2int
        '
        Me.txtL2int.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtL2int.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL2int.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL2int.Location = New System.Drawing.Point(1161, 164)
        Me.txtL2int.Name = "txtL2int"
        Me.txtL2int.Size = New System.Drawing.Size(59, 27)
        Me.txtL2int.TabIndex = 67
        Me.txtL2int.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(1002, 167)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(157, 19)
        Me.Label9.TabIndex = 68
        Me.Label9.Text = "L2-Intermediates:"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(1002, 199)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(157, 19)
        Me.Label10.TabIndex = 68
        Me.Label10.Text = "L3-Intermediates:"
        '
        'txtL3int
        '
        Me.txtL3int.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtL3int.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL3int.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL3int.Location = New System.Drawing.Point(1161, 196)
        Me.txtL3int.Name = "txtL3int"
        Me.txtL3int.Size = New System.Drawing.Size(59, 27)
        Me.txtL3int.TabIndex = 67
        Me.txtL3int.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(1008, 232)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(151, 19)
        Me.Label13.TabIndex = 68
        Me.Label13.Text = "Total L1-Net Wt.:"
        '
        'txtL1netwt
        '
        Me.txtL1netwt.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtL1netwt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtL1netwt.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtL1netwt.Location = New System.Drawing.Point(1161, 228)
        Me.txtL1netwt.Name = "txtL1netwt"
        Me.txtL1netwt.Size = New System.Drawing.Size(81, 27)
        Me.txtL1netwt.TabIndex = 67
        Me.txtL1netwt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label15
        '
        Me.Label15.AutoSize = True
        Me.Label15.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label15.Location = New System.Drawing.Point(1110, 265)
        Me.Label15.Name = "Label15"
        Me.Label15.Size = New System.Drawing.Size(49, 19)
        Me.Label15.TabIndex = 68
        Me.Label15.Text = "Unit:"
        '
        'txtunit
        '
        Me.txtunit.BackColor = System.Drawing.SystemColors.InactiveCaption
        Me.txtunit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtunit.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtunit.Location = New System.Drawing.Point(1161, 261)
        Me.txtunit.Name = "txtunit"
        Me.txtunit.Size = New System.Drawing.Size(59, 27)
        Me.txtunit.TabIndex = 67
        Me.txtunit.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = CType(resources.GetObject("PictureBox1.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.Location = New System.Drawing.Point(102, 65)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(22, 23)
        Me.PictureBox1.TabIndex = 3
        Me.PictureBox1.TabStop = False
        '
        'PictureBox3
        '
        Me.PictureBox3.BackgroundImage = CType(resources.GetObject("PictureBox3.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox3.Location = New System.Drawing.Point(443, 65)
        Me.PictureBox3.Name = "PictureBox3"
        Me.PictureBox3.Size = New System.Drawing.Size(22, 23)
        Me.PictureBox3.TabIndex = 3
        Me.PictureBox3.TabStop = False
        '
        'PictureBox4
        '
        Me.PictureBox4.BackgroundImage = CType(resources.GetObject("PictureBox4.BackgroundImage"), System.Drawing.Image)
        Me.PictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox4.Location = New System.Drawing.Point(760, 65)
        Me.PictureBox4.Name = "PictureBox4"
        Me.PictureBox4.Size = New System.Drawing.Size(22, 23)
        Me.PictureBox4.TabIndex = 3
        Me.PictureBox4.TabStop = False
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(1223, 168)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(44, 19)
        Me.Label8.TabIndex = 68
        Me.Label8.Text = "Nos."
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Tahoma", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(1223, 201)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(44, 19)
        Me.Label12.TabIndex = 68
        Me.Label12.Text = "Nos."
        '
        'btnDISexcel
        '
        Me.btnDISexcel.BackgroundImage = CType(resources.GetObject("btnDISexcel.BackgroundImage"), System.Drawing.Image)
        Me.btnDISexcel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDISexcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDISexcel.Location = New System.Drawing.Point(951, 631)
        Me.btnDISexcel.Name = "btnDISexcel"
        Me.btnDISexcel.Size = New System.Drawing.Size(33, 35)
        Me.btnDISexcel.TabIndex = 70
        Me.btnDISexcel.UseVisualStyleBackColor = True
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.dgvDispatch)
        Me.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.GroupBox3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(4, 552)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(980, 72)
        Me.GroupBox3.TabIndex = 69
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Dispatch Details:"
        '
        'dgvDispatch
        '
        Me.dgvDispatch.AllowUserToAddRows = False
        Me.dgvDispatch.AllowUserToDeleteRows = False
        Me.dgvDispatch.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvDispatch.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvDispatch.BackgroundColor = System.Drawing.Color.Bisque
        Me.dgvDispatch.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.Bisque
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.HotTrack
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.ControlLightLight
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDispatch.DefaultCellStyle = DataGridViewCellStyle3
        Me.dgvDispatch.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDispatch.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvDispatch.Location = New System.Drawing.Point(3, 19)
        Me.dgvDispatch.Name = "dgvDispatch"
        Me.dgvDispatch.ReadOnly = True
        Me.dgvDispatch.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDispatch.Size = New System.Drawing.Size(974, 50)
        Me.dgvDispatch.TabIndex = 0
        '
        'frmSrchTraceBarcodeDetails
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(1277, 676)
        Me.Controls.Add(Me.btnDISexcel)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.PictureBox4)
        Me.Controls.Add(Me.PictureBox3)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.txtunit)
        Me.Controls.Add(Me.Label15)
        Me.Controls.Add(Me.txtL1netwt)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.txtL3int)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.txtL2int)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.btnPCexcel)
        Me.Controls.Add(Me.btnMFGexcel)
        Me.Controls.Add(Me.btnclr)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.txtL3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtL2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtL1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.ShapeContainer1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmSrchTraceBarcodeDetails"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Trace Barcode Details"
        Me.GroupBox1.ResumeLayout(False)
        CType(Me.dgvmfgData, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        CType(Me.dgvL1L2L3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvDispatch, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtL1 As System.Windows.Forms.TextBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtL2 As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtL3 As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvmfgData As System.Windows.Forms.DataGridView
    Friend WithEvents btnMFGexcel As System.Windows.Forms.Button
    Friend WithEvents btnclr As System.Windows.Forms.Button
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvL1L2L3 As System.Windows.Forms.DataGridView
    Friend WithEvents btnPCexcel As System.Windows.Forms.Button
    Friend WithEvents sfdiag As System.Windows.Forms.SaveFileDialog
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents ShapeContainer1 As Microsoft.VisualBasic.PowerPacks.ShapeContainer
    Friend WithEvents LineShape1 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents LineShape3 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents LineShape2 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents LineShape4 As Microsoft.VisualBasic.PowerPacks.LineShape
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents txtL2int As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents txtL3int As System.Windows.Forms.TextBox
    Friend WithEvents Label13 As System.Windows.Forms.Label
    Friend WithEvents txtL1netwt As System.Windows.Forms.TextBox
    Friend WithEvents Label15 As System.Windows.Forms.Label
    Friend WithEvents txtunit As System.Windows.Forms.TextBox
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox3 As System.Windows.Forms.PictureBox
    Friend WithEvents PictureBox4 As System.Windows.Forms.PictureBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label12 As System.Windows.Forms.Label
    Friend WithEvents btnDISexcel As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvDispatch As System.Windows.Forms.DataGridView
End Class
