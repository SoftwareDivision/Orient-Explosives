<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmRE11ReportUtility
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRE11ReportUtility))
        Me.GroupBox5 = New System.Windows.Forms.GroupBox
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.chkAllIndent = New System.Windows.Forms.CheckBox
        Me.cboIndent = New System.Windows.Forms.ComboBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.chkAllCust = New System.Windows.Forms.CheckBox
        Me.cboCust = New System.Windows.Forms.ComboBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.pb = New System.Windows.Forms.PictureBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.dtpFromDt = New System.Windows.Forms.DateTimePicker
        Me.dtpToDt = New System.Windows.Forms.DateTimePicker
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.dtpDt = New System.Windows.Forms.DateTimePicker
        Me.btnclose = New System.Windows.Forms.Button
        Me.btnFetch = New System.Windows.Forms.Button
        Me.Panel1 = New System.Windows.Forms.Panel
        Me.Label2 = New System.Windows.Forms.Label
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.chkAllRe11 = New System.Windows.Forms.CheckBox
        Me.cbore11type = New System.Windows.Forms.ComboBox
        Me.GroupBox5.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        CType(Me.pb, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox5
        '
        Me.GroupBox5.Controls.Add(Me.GroupBox2)
        Me.GroupBox5.Controls.Add(Me.chkAllCust)
        Me.GroupBox5.Controls.Add(Me.cboCust)
        Me.GroupBox5.Controls.Add(Me.Label9)
        Me.GroupBox5.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox5.Location = New System.Drawing.Point(10, 154)
        Me.GroupBox5.Name = "GroupBox5"
        Me.GroupBox5.Size = New System.Drawing.Size(571, 133)
        Me.GroupBox5.TabIndex = 125
        Me.GroupBox5.TabStop = False
        Me.GroupBox5.Text = "Customer wise:"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.chkAllIndent)
        Me.GroupBox2.Controls.Add(Me.cboIndent)
        Me.GroupBox2.Controls.Add(Me.Label6)
        Me.GroupBox2.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox2.Location = New System.Drawing.Point(13, 62)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(449, 58)
        Me.GroupBox2.TabIndex = 121
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "RE-11 Indent wise:"
        '
        'chkAllIndent
        '
        Me.chkAllIndent.AutoSize = True
        Me.chkAllIndent.Checked = True
        Me.chkAllIndent.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllIndent.Location = New System.Drawing.Point(389, 23)
        Me.chkAllIndent.Name = "chkAllIndent"
        Me.chkAllIndent.Size = New System.Drawing.Size(43, 20)
        Me.chkAllIndent.TabIndex = 109
        Me.chkAllIndent.Text = "All"
        Me.chkAllIndent.UseVisualStyleBackColor = True
        '
        'cboIndent
        '
        Me.cboIndent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboIndent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboIndent.BackColor = System.Drawing.Color.White
        Me.cboIndent.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboIndent.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboIndent.ForeColor = System.Drawing.Color.Black
        Me.cboIndent.FormattingEnabled = True
        Me.cboIndent.Items.AddRange(New Object() {"--Select--"})
        Me.cboIndent.Location = New System.Drawing.Point(136, 21)
        Me.cboIndent.Name = "cboIndent"
        Me.cboIndent.Size = New System.Drawing.Size(247, 24)
        Me.cboIndent.TabIndex = 108
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(12, 27)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(122, 16)
        Me.Label6.TabIndex = 107
        Me.Label6.Text = "RE-11 Indent No.:"
        '
        'chkAllCust
        '
        Me.chkAllCust.AutoSize = True
        Me.chkAllCust.Checked = True
        Me.chkAllCust.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllCust.Location = New System.Drawing.Point(513, 25)
        Me.chkAllCust.Name = "chkAllCust"
        Me.chkAllCust.Size = New System.Drawing.Size(43, 20)
        Me.chkAllCust.TabIndex = 109
        Me.chkAllCust.Text = "All"
        Me.chkAllCust.UseVisualStyleBackColor = True
        '
        'cboCust
        '
        Me.cboCust.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cboCust.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cboCust.BackColor = System.Drawing.Color.White
        Me.cboCust.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cboCust.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboCust.ForeColor = System.Drawing.Color.Black
        Me.cboCust.FormattingEnabled = True
        Me.cboCust.Items.AddRange(New Object() {"--Select--"})
        Me.cboCust.Location = New System.Drawing.Point(62, 21)
        Me.cboCust.Name = "cboCust"
        Me.cboCust.Size = New System.Drawing.Size(445, 24)
        Me.cboCust.TabIndex = 108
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
        Me.pb.Location = New System.Drawing.Point(621, 154)
        Me.pb.Name = "pb"
        Me.pb.Size = New System.Drawing.Size(108, 63)
        Me.pb.TabIndex = 126
        Me.pb.TabStop = False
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
        Me.GroupBox1.Location = New System.Drawing.Point(9, 59)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(199, 86)
        Me.GroupBox1.TabIndex = 124
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "RE11-Date wise:"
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
        'dtpDt
        '
        Me.dtpDt.Enabled = False
        Me.dtpDt.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpDt.Location = New System.Drawing.Point(466, 62)
        Me.dtpDt.Name = "dtpDt"
        Me.dtpDt.Size = New System.Drawing.Size(115, 23)
        Me.dtpDt.TabIndex = 121
        '
        'btnclose
        '
        Me.btnclose.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.close
        Me.btnclose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnclose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnclose.Location = New System.Drawing.Point(530, 98)
        Me.btnclose.Name = "btnclose"
        Me.btnclose.Size = New System.Drawing.Size(51, 50)
        Me.btnclose.TabIndex = 123
        Me.btnclose.UseVisualStyleBackColor = True
        '
        'btnFetch
        '
        Me.btnFetch.BackgroundImage = Global.ORIENT_PESO_Based_Barcode_Printing_Sys.My.Resources.Resources.reports
        Me.btnFetch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btnFetch.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFetch.Location = New System.Drawing.Point(467, 98)
        Me.btnFetch.Name = "btnFetch"
        Me.btnFetch.Size = New System.Drawing.Size(57, 50)
        Me.btnFetch.TabIndex = 122
        Me.btnFetch.UseVisualStyleBackColor = True
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.Color.WhiteSmoke
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Controls.Add(Me.PictureBox1)
        Me.Panel1.Location = New System.Drawing.Point(-1, -5)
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
        Me.Label2.Size = New System.Drawing.Size(197, 19)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "RE11-STATUS REPORT"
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
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.chkAllRe11)
        Me.GroupBox3.Controls.Add(Me.cbore11type)
        Me.GroupBox3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.Location = New System.Drawing.Point(224, 59)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(170, 86)
        Me.GroupBox3.TabIndex = 124
        Me.GroupBox3.TabStop = False
        Me.GroupBox3.Text = "RE11 Type wise:"
        '
        'chkAllRe11
        '
        Me.chkAllRe11.AutoSize = True
        Me.chkAllRe11.Checked = True
        Me.chkAllRe11.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkAllRe11.Location = New System.Drawing.Point(12, 53)
        Me.chkAllRe11.Name = "chkAllRe11"
        Me.chkAllRe11.Size = New System.Drawing.Size(57, 20)
        Me.chkAllRe11.TabIndex = 109
        Me.chkAllRe11.Text = "Both"
        Me.chkAllRe11.UseVisualStyleBackColor = True
        '
        'cbore11type
        '
        Me.cbore11type.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend
        Me.cbore11type.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.cbore11type.BackColor = System.Drawing.Color.White
        Me.cbore11type.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cbore11type.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cbore11type.ForeColor = System.Drawing.Color.Black
        Me.cbore11type.FormattingEnabled = True
        Me.cbore11type.Items.AddRange(New Object() {"Completed", "Pending"})
        Me.cbore11type.Location = New System.Drawing.Point(12, 22)
        Me.cbore11type.Name = "cbore11type"
        Me.cbore11type.Size = New System.Drawing.Size(146, 24)
        Me.cbore11type.TabIndex = 108
        '
        'frmRE11ReportUtility
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(588, 296)
        Me.Controls.Add(Me.pb)
        Me.Controls.Add(Me.GroupBox5)
        Me.Controls.Add(Me.GroupBox3)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.dtpDt)
        Me.Controls.Add(Me.btnclose)
        Me.Controls.Add(Me.btnFetch)
        Me.Controls.Add(Me.Panel1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmRE11ReportUtility"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "RE11 Status Report Utility"
        Me.GroupBox5.ResumeLayout(False)
        Me.GroupBox5.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        CType(Me.pb, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox5 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents chkAllIndent As System.Windows.Forms.CheckBox
    Friend WithEvents cboIndent As System.Windows.Forms.ComboBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents chkAllCust As System.Windows.Forms.CheckBox
    Friend WithEvents cboCust As System.Windows.Forms.ComboBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents dtpFromDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents dtpToDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents dtpDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnclose As System.Windows.Forms.Button
    Friend WithEvents btnFetch As System.Windows.Forms.Button
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents cbore11type As System.Windows.Forms.ComboBox
    Friend WithEvents chkAllRe11 As System.Windows.Forms.CheckBox
    Friend WithEvents pb As System.Windows.Forms.PictureBox
End Class
