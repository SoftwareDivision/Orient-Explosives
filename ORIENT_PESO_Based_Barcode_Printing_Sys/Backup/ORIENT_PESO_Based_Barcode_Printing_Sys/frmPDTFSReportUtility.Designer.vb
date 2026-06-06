<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmPDTFSReportUtility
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmPDTFSReportUtility))
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.txtpcode = New System.Windows.Forms.TextBox
        Me.chkAllPlant = New System.Windows.Forms.CheckBox
        Me.cboPlant = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.dtpFromDt = New System.Windows.Forms.DateTimePicker
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label2 = New System.Windows.Forms.Label
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dtpToDt = New System.Windows.Forms.DateTimePicker
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.btnFetch = New System.Windows.Forms.Button
        Me.btnclose = New System.Windows.Forms.Button
        Me.dtpDt = New System.Windows.Forms.DateTimePicker
        Me.pb = New System.Windows.Forms.PictureBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.rbtnDetailed = New System.Windows.Forms.RadioButton
        Me.rbtnSumry = New System.Windows.Forms.RadioButton
        Me.GroupBox5.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        CType(Me.pb, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.txtpcode)
        Me.GroupBox5.Controls.Add(Me.chkAllPlant)
        Me.GroupBox5.Controls.Add(Me.cboPlant)
        Me.GroupBox5.Controls.Add(Me.Label6)
        Me.GroupBox5.Controls.Add(Me.Label9)
        Me.GroupBox5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(6, 235)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(439, 82)
        Me.GroupBox5.TabIndex = 122
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Plant wise:"
        '
        'txtpcode
        '
        Me.txtpcode.BackColor = System.Drawing.Color.Gainsboro
        Me.txtpcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtpcode.Location = New System.Drawing.Point(63, 51)
        Me.txtpcode.Name = "txtpcode"
        Me.txtpcode.ReadOnly = True
        Me.txtpcode.Size = New System.Drawing.Size(58, 23)
        Me.txtpcode.TabIndex = 110
        Me.txtpcode.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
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
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(13, 57)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(45, 16)
        Me.Label6.TabIndex = 107
        Me.Label6.Text = "Code:"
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
        'dtpFromDt
        '
        Me.dtpFromDt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpFromDt.Location = New System.Drawing.Point(66, 22)
        Me.dtpFromDt.Name = "dtpFromDt"
        Me.dtpFromDt.Size = New System.Drawing.Size(115, 23)
        Me.dtpFromDt.TabIndex = 102
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(-2, -5)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(599, 60)
        Me.Panel1.TabIndex = 120
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Tahoma", 12.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(52, 19)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(379, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "PRODUCTION MATERIAL TRANSFER REPORT"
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
        Me.GroupBox1.Location = New System.Drawing.Point(6, 68)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(199, 86)
        Me.GroupBox1.TabIndex = 121
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Transfer-Date wise:"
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
        'btnFetch
        '
        Me.btnFetch.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.reports
        Me.btnFetch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFetch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFetch.Location = New System.Drawing.Point(466, 142)
        Me.btnFetch.Name = "btnFetch"
        Me.btnFetch.Size = New System.Drawing.Size(57, 50)
        Me.btnFetch.TabIndex = 124
        Me.btnFetch.UseVisualStyleBackColor = True
        '
        'btnclose
        '
        Me.btnclose.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.close
        Me.btnclose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclose.Location = New System.Drawing.Point(529, 142)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(51, 50)
        Me.btnclose.TabIndex = 125
        Me.btnclose.UseVisualStyleBackColor = True
        '
        'dtpDt
        '
        Me.dtpDt.Enabled = False
        Me.dtpDt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDt.Location = New System.Drawing.Point(464, 69)
        Me.dtpDt.Name = "dtpDt"
        Me.dtpDt.Size = New System.Drawing.Size(115, 23)
        Me.dtpDt.TabIndex = 123
        '
        'pb
        '
        Me.pb.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.exp2
        Me.pb.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None
        Me.pb.Image = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.exp2
        Me.pb.Location = New System.Drawing.Point(596, 128)
        Me.pb.Name = "pb"
        Me.pb.Size = New System.Drawing.Size(61, 74)
        Me.pb.TabIndex = 126
        Me.pb.TabStop = False
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.rbtnDetailed)
        Me.GroupBox3.Controls.Add(Me.rbtnSumry)
        Me.GroupBox3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(6, 170)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(285, 58)
        Me.GroupBox3.TabIndex = 128
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "Type of Report:"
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
        'frmPDTFSReportUtility
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(584, 323)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.btnFetch)
        Me.Controls.Add(Me.btnclose)
        Me.Controls.Add(Me.dtpDt)
        Me.Controls.Add(Me.pb)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmPDTFSReportUtility"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Production TFS Report Utility"
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.pb, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents chkAllPlant As System.Windows.Forms.CheckBox
    Friend WithEvents cboPlant As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents dtpFromDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dtpToDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btnFetch As System.Windows.Forms.Button
    Friend WithEvents btnclose As System.Windows.Forms.Button
    Friend WithEvents dtpDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents pb As System.Windows.Forms.PictureBox
    Friend WithEvents txtpcode As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents rbtnDetailed As System.Windows.Forms.RadioButton
    Friend WithEvents rbtnSumry As System.Windows.Forms.RadioButton
End Class
