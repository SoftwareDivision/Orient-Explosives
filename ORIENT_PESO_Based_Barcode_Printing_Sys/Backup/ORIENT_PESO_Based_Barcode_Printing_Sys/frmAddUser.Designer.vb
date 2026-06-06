<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddUser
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmAddUser))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.chkactusr = New System.Windows.Forms.CheckBox
        Me.cmbDesign = New System.Windows.Forms.ComboBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtpwd = New System.Windows.Forms.TextBox
        Me.txtid = New System.Windows.Forms.TextBox
        Me.txtuname = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.PasswordLabel = New System.Windows.Forms.Label
        Me.UsernameLabel = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.btnrefresh = New System.Windows.Forms.Button
        Me.btnupd = New System.Windows.Forms.Button
        Me.btnDelete = New System.Windows.Forms.Button
        Me.btnSave = New System.Windows.Forms.Button
        Me.btnclr = New System.Windows.Forms.Button
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.dgvUser = New System.Windows.Forms.DataGridView
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label3 = New System.Windows.Forms.Label
        Me.PictureBox2 = New System.Windows.Forms.PictureBox
        Me.chkreports = New System.Windows.Forms.CheckBox
        Me.chkadmin = New System.Windows.Forms.CheckBox
        Me.chkSrch = New System.Windows.Forms.CheckBox
        Me.chkDispatch = New System.Windows.Forms.CheckBox
        Me.chkStorage = New System.Windows.Forms.CheckBox
        Me.chkBR = New System.Windows.Forms.CheckBox
        Me.chkBP = New System.Windows.Forms.CheckBox
        Me.chkMaster = New System.Windows.Forms.CheckBox
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox3.SuspendLayout()
        CType(Me.dgvUser, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.PictureBox1)
        Me.GroupBox1.Controls.Add(Me.chkactusr)
        Me.GroupBox1.Controls.Add(Me.cmbDesign)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtpwd)
        Me.GroupBox1.Controls.Add(Me.txtid)
        Me.GroupBox1.Controls.Add(Me.txtuname)
        Me.GroupBox1.Controls.Add(Me.Label4)
        Me.GroupBox1.Controls.Add(Me.PasswordLabel)
        Me.GroupBox1.Controls.Add(Me.UsernameLabel)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.ForeColor = System.Drawing.Color.Black
        Me.GroupBox1.Location = New System.Drawing.Point(5, 59)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(634, 193)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "User Management"
        '
        'PictureBox1
        '
        Me.PictureBox1.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.expl
        Me.PictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.PictureBox1.Location = New System.Drawing.Point(29, 33)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(97, 106)
        Me.PictureBox1.TabIndex = 29
        Me.PictureBox1.TabStop = False
        '
        'chkactusr
        '
        Me.chkactusr.AutoSize = True
        Me.chkactusr.BackColor = System.Drawing.Color.LimeGreen
        Me.chkactusr.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkactusr.Location = New System.Drawing.Point(393, 165)
        Me.chkactusr.Name = "chkactusr"
        Me.chkactusr.Size = New System.Drawing.Size(116, 20)
        Me.chkactusr.TabIndex = 0
        Me.chkactusr.Text = "Activate User"
        Me.chkactusr.UseVisualStyleBackColor = False
        '
        'cmbDesign
        '
        Me.cmbDesign.BackColor = System.Drawing.Color.GhostWhite
        Me.cmbDesign.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbDesign.ForeColor = System.Drawing.Color.Black
        Me.cmbDesign.FormattingEnabled = True
        Me.cmbDesign.Location = New System.Drawing.Point(160, 67)
        Me.cmbDesign.Name = "cmbDesign"
        Me.cmbDesign.Size = New System.Drawing.Size(207, 24)
        Me.cmbDesign.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label1.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.Black
        Me.Label1.Location = New System.Drawing.Point(159, 49)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(117, 16)
        Me.Label1.TabIndex = 27
        Me.Label1.Text = "User Designation"
        '
        'txtpwd
        '
        Me.txtpwd.BackColor = System.Drawing.Color.GhostWhite
        Me.txtpwd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtpwd.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtpwd.ForeColor = System.Drawing.Color.Black
        Me.txtpwd.Location = New System.Drawing.Point(159, 162)
        Me.txtpwd.Name = "txtpwd"
        Me.txtpwd.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtpwd.Size = New System.Drawing.Size(208, 23)
        Me.txtpwd.TabIndex = 4
        '
        'txtid
        '
        Me.txtid.BackColor = System.Drawing.Color.Gainsboro
        Me.txtid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtid.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtid.ForeColor = System.Drawing.Color.Black
        Me.txtid.Location = New System.Drawing.Point(216, 20)
        Me.txtid.Name = "txtid"
        Me.txtid.ReadOnly = True
        Me.txtid.Size = New System.Drawing.Size(91, 23)
        Me.txtid.TabIndex = 3
        Me.txtid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtuname
        '
        Me.txtuname.BackColor = System.Drawing.Color.GhostWhite
        Me.txtuname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtuname.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtuname.ForeColor = System.Drawing.Color.Black
        Me.txtuname.Location = New System.Drawing.Point(159, 117)
        Me.txtuname.Name = "txtuname"
        Me.txtuname.Size = New System.Drawing.Size(208, 23)
        Me.txtuname.TabIndex = 3
        '
        'Label4
        '
        Me.Label4.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.Color.Black
        Me.Label4.Location = New System.Drawing.Point(158, 20)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(92, 23)
        Me.Label4.TabIndex = 19
        Me.Label4.Text = "&User ID"
        Me.Label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'PasswordLabel
        '
        Me.PasswordLabel.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.PasswordLabel.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PasswordLabel.ForeColor = System.Drawing.Color.Black
        Me.PasswordLabel.Location = New System.Drawing.Point(157, 141)
        Me.PasswordLabel.Name = "PasswordLabel"
        Me.PasswordLabel.Size = New System.Drawing.Size(209, 23)
        Me.PasswordLabel.TabIndex = 21
        Me.PasswordLabel.Text = "&Password"
        Me.PasswordLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'UsernameLabel
        '
        Me.UsernameLabel.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.UsernameLabel.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UsernameLabel.ForeColor = System.Drawing.Color.Black
        Me.UsernameLabel.Location = New System.Drawing.Point(158, 94)
        Me.UsernameLabel.Name = "UsernameLabel"
        Me.UsernameLabel.Size = New System.Drawing.Size(209, 23)
        Me.UsernameLabel.TabIndex = 19
        Me.UsernameLabel.Text = "&User name"
        Me.UsernameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.btnrefresh)
        Me.GroupBox2.Controls.Add(Me.btnupd)
        Me.GroupBox2.Controls.Add(Me.btnDelete)
        Me.GroupBox2.Controls.Add(Me.btnSave)
        Me.GroupBox2.Controls.Add(Me.btnclr)
        Me.GroupBox2.ForeColor = System.Drawing.Color.DarkRed
        Me.GroupBox2.Location = New System.Drawing.Point(348, 307)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(290, 79)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        '
        'btnrefresh
        '
        Me.btnrefresh.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.reset
        Me.btnrefresh.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnrefresh.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnrefresh.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnrefresh.ForeColor = System.Drawing.Color.Black
        Me.btnrefresh.Location = New System.Drawing.Point(174, 15)
        Me.btnrefresh.Name = "btnrefresh"
        Me.btnrefresh.Size = New System.Drawing.Size(49, 54)
        Me.btnrefresh.TabIndex = 55
        '
        'btnupd
        '
        Me.btnupd.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.udpM
        Me.btnupd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnupd.Enabled = False
        Me.btnupd.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnupd.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnupd.ForeColor = System.Drawing.Color.Black
        Me.btnupd.Location = New System.Drawing.Point(64, 17)
        Me.btnupd.Name = "btnupd"
        Me.btnupd.Size = New System.Drawing.Size(49, 52)
        Me.btnupd.TabIndex = 7
        Me.btnupd.UseVisualStyleBackColor = True
        '
        'btnDelete
        '
        Me.btnDelete.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.delete
        Me.btnDelete.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnDelete.Enabled = False
        Me.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnDelete.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnDelete.ForeColor = System.Drawing.Color.Black
        Me.btnDelete.Location = New System.Drawing.Point(119, 16)
        Me.btnDelete.Name = "btnDelete"
        Me.btnDelete.Size = New System.Drawing.Size(49, 53)
        Me.btnDelete.TabIndex = 7
        Me.btnDelete.UseVisualStyleBackColor = True
        '
        'btnSave
        '
        Me.btnSave.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.ADDUSER1
        Me.btnSave.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnSave.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.ForeColor = System.Drawing.Color.Black
        Me.btnSave.Location = New System.Drawing.Point(9, 16)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(49, 53)
        Me.btnSave.TabIndex = 5
        '
        'btnclr
        '
        Me.btnclr.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.clr
        Me.btnclr.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclr.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnclr.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.btnclr.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnclr.ForeColor = System.Drawing.Color.Black
        Me.btnclr.Location = New System.Drawing.Point(229, 15)
        Me.btnclr.Name = "btnclr"
        Me.btnclr.Size = New System.Drawing.Size(49, 55)
        Me.btnclr.TabIndex = 6
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.dgvUser)
        Me.GroupBox3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.ForeColor = System.Drawing.Color.DarkRed
        Me.GroupBox3.Location = New System.Drawing.Point(4, 390)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(635, 120)
        Me.GroupBox3.TabIndex = 2
        Me.GroupBox3.TabStop = False
        '
        'dgvUser
        '
        Me.dgvUser.AllowUserToAddRows = False
        Me.dgvUser.AllowUserToDeleteRows = False
        Me.dgvUser.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.dgvUser.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvUser.BackgroundColor = System.Drawing.Color.Moccasin
        Me.dgvUser.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvUser.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvUser.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically
        Me.dgvUser.Location = New System.Drawing.Point(3, 19)
        Me.dgvUser.Name = "dgvUser"
        Me.dgvUser.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvUser.Size = New System.Drawing.Size(629, 98)
        Me.dgvUser.TabIndex = 9
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label3)
        Me.Panel1.Controls.Add(Me.PictureBox2)
        Me.Panel1.Location = New System.Drawing.Point(-3, -3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(678, 60)
        Me.Panel1.TabIndex = 22
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(52, 19)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(246, 19)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "USER ACCESS MANAGEMENT"
        '
        'PictureBox2
        '
        Me.PictureBox2.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.admin
        Me.PictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.PictureBox2.Location = New System.Drawing.Point(6, 8)
        Me.PictureBox2.Name = "PictureBox2"
        Me.PictureBox2.Size = New System.Drawing.Size(45, 46)
        Me.PictureBox2.TabIndex = 3
        Me.PictureBox2.TabStop = False
        '
        'chkreports
        '
        Me.chkreports.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkreports.ForeColor = System.Drawing.Color.MidnightBlue
        Me.chkreports.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.rpt1
        Me.chkreports.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkreports.Location = New System.Drawing.Point(195, 360)
        Me.chkreports.Name = "chkreports"
        Me.chkreports.Size = New System.Drawing.Size(118, 32)
        Me.chkreports.TabIndex = 3
        Me.chkreports.Text = "Reports"
        Me.chkreports.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkreports.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.chkreports.UseVisualStyleBackColor = True
        '
        'chkadmin
        '
        Me.chkadmin.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkadmin.ForeColor = System.Drawing.Color.MidnightBlue
        Me.chkadmin.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.admin1
        Me.chkadmin.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkadmin.Location = New System.Drawing.Point(195, 324)
        Me.chkadmin.Name = "chkadmin"
        Me.chkadmin.Size = New System.Drawing.Size(117, 36)
        Me.chkadmin.TabIndex = 3
        Me.chkadmin.Text = "Admin"
        Me.chkadmin.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkadmin.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.chkadmin.UseVisualStyleBackColor = True
        '
        'chkSrch
        '
        Me.chkSrch.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkSrch.ForeColor = System.Drawing.Color.MidnightBlue
        Me.chkSrch.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.srch11
        Me.chkSrch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkSrch.Location = New System.Drawing.Point(195, 290)
        Me.chkSrch.Name = "chkSrch"
        Me.chkSrch.Size = New System.Drawing.Size(148, 35)
        Me.chkSrch.TabIndex = 3
        Me.chkSrch.Text = "Search"
        Me.chkSrch.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkSrch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.chkSrch.UseVisualStyleBackColor = True
        '
        'chkDispatch
        '
        Me.chkDispatch.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDispatch.ForeColor = System.Drawing.Color.MidnightBlue
        Me.chkDispatch.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.d2
        Me.chkDispatch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkDispatch.Location = New System.Drawing.Point(195, 260)
        Me.chkDispatch.Name = "chkDispatch"
        Me.chkDispatch.Size = New System.Drawing.Size(148, 32)
        Me.chkDispatch.TabIndex = 3
        Me.chkDispatch.Text = "Dispatch"
        Me.chkDispatch.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkDispatch.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.chkDispatch.UseVisualStyleBackColor = True
        '
        'chkStorage
        '
        Me.chkStorage.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkStorage.ForeColor = System.Drawing.Color.MidnightBlue
        Me.chkStorage.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.storage1
        Me.chkStorage.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkStorage.Location = New System.Drawing.Point(20, 358)
        Me.chkStorage.Name = "chkStorage"
        Me.chkStorage.Size = New System.Drawing.Size(148, 35)
        Me.chkStorage.TabIndex = 3
        Me.chkStorage.Text = "Storage"
        Me.chkStorage.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkStorage.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.chkStorage.UseVisualStyleBackColor = True
        '
        'chkBR
        '
        Me.chkBR.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkBR.ForeColor = System.Drawing.Color.MidnightBlue
        Me.chkBR.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.oper11
        Me.chkBR.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkBR.Location = New System.Drawing.Point(20, 323)
        Me.chkBR.Name = "chkBR"
        Me.chkBR.Size = New System.Drawing.Size(172, 37)
        Me.chkBR.TabIndex = 3
        Me.chkBR.Text = "Barcode Reprint"
        Me.chkBR.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkBR.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.chkBR.UseVisualStyleBackColor = True
        '
        'chkBP
        '
        Me.chkBP.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkBP.ForeColor = System.Drawing.Color.MidnightBlue
        Me.chkBP.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.oper1
        Me.chkBP.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkBP.Location = New System.Drawing.Point(20, 291)
        Me.chkBP.Name = "chkBP"
        Me.chkBP.Size = New System.Drawing.Size(169, 34)
        Me.chkBP.TabIndex = 3
        Me.chkBP.Text = "Barcode Print"
        Me.chkBP.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkBP.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.chkBP.UseVisualStyleBackColor = True
        '
        'chkMaster
        '
        Me.chkMaster.Font = New System.Drawing.Font("Tahoma", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkMaster.ForeColor = System.Drawing.Color.MidnightBlue
        Me.chkMaster.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.mst
        Me.chkMaster.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.chkMaster.Location = New System.Drawing.Point(20, 260)
        Me.chkMaster.Name = "chkMaster"
        Me.chkMaster.Size = New System.Drawing.Size(107, 32)
        Me.chkMaster.TabIndex = 3
        Me.chkMaster.Text = "Masters"
        Me.chkMaster.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.chkMaster.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.chkMaster.UseVisualStyleBackColor = True
        '
        'frmAddUser
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(645, 516)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.chkreports)
        Me.Controls.Add(Me.chkadmin)
        Me.Controls.Add(Me.chkSrch)
        Me.Controls.Add(Me.chkDispatch)
        Me.Controls.Add(Me.chkStorage)
        Me.Controls.Add(Me.chkBR)
        Me.Controls.Add(Me.chkBP)
        Me.Controls.Add(Me.chkMaster)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "frmAddUser"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Admin"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox3.ResumeLayout(False)
        CType(Me.dgvUser, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents cmbDesign As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnclr As System.Windows.Forms.Button
    Friend WithEvents btnSave As System.Windows.Forms.Button
    Friend WithEvents txtpwd As System.Windows.Forms.TextBox
    Friend WithEvents txtuname As System.Windows.Forms.TextBox
    Friend WithEvents PasswordLabel As System.Windows.Forms.Label
    Friend WithEvents UsernameLabel As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents btnDelete As System.Windows.Forms.Button
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents dgvUser As System.Windows.Forms.DataGridView
    Friend WithEvents btnupd As System.Windows.Forms.Button
    Friend WithEvents chkMaster As System.Windows.Forms.CheckBox
    Friend WithEvents chkactusr As System.Windows.Forms.CheckBox
    Friend WithEvents btnrefresh As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents PictureBox2 As System.Windows.Forms.PictureBox
    Friend WithEvents txtid As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents chkBP As System.Windows.Forms.CheckBox
    Friend WithEvents chkBR As System.Windows.Forms.CheckBox
    Friend WithEvents chkStorage As System.Windows.Forms.CheckBox
    Friend WithEvents chkDispatch As System.Windows.Forms.CheckBox
    Friend WithEvents chkSrch As System.Windows.Forms.CheckBox
    Friend WithEvents chkadmin As System.Windows.Forms.CheckBox
    Friend WithEvents chkreports As System.Windows.Forms.CheckBox
End Class
