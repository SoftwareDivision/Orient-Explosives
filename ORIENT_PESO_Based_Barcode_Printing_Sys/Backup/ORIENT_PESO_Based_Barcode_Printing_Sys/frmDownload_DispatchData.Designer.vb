<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDownload_DispatchData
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmDownload_DispatchData))
        Me.GroupBox3 = New System.Windows.Forms.GroupBox
        Me.dtpTransferDt = New System.Windows.Forms.DateTimePicker
        Me.Label4 = New System.Windows.Forms.Label
        Me.pgbDLD = New System.Windows.Forms.ProgressBar
        Me.Label3 = New System.Windows.Forms.Label
        Me.pbDownloadDB = New System.Windows.Forms.Button
        Me.chkDD = New System.Windows.Forms.CheckBox
        Me.GroupBox3.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox3
        '
        Me.GroupBox3.Controls.Add(Me.chkDD)
        Me.GroupBox3.Controls.Add(Me.dtpTransferDt)
        Me.GroupBox3.Controls.Add(Me.Label4)
        Me.GroupBox3.Controls.Add(Me.pgbDLD)
        Me.GroupBox3.Controls.Add(Me.Label3)
        Me.GroupBox3.Controls.Add(Me.pbDownloadDB)
        Me.GroupBox3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.GroupBox3.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox3.ForeColor = System.Drawing.Color.Black
        Me.GroupBox3.Location = New System.Drawing.Point(6, 6)
        Me.GroupBox3.Name = "GroupBox3"
        Me.GroupBox3.Size = New System.Drawing.Size(390, 125)
        Me.GroupBox3.TabIndex = 9
        Me.GroupBox3.TabStop = False
        '
        'dtpTransferDt
        '
        Me.dtpTransferDt.Enabled = False
        Me.dtpTransferDt.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.dtpTransferDt.Location = New System.Drawing.Point(283, 15)
        Me.dtpTransferDt.Name = "dtpTransferDt"
        Me.dtpTransferDt.Size = New System.Drawing.Size(101, 22)
        Me.dtpTransferDt.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label4.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(22, 94)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(71, 16)
        Me.Label4.TabIndex = 4
        Me.Label4.Text = "Progress:"
        '
        'pgbDLD
        '
        Me.pgbDLD.Location = New System.Drawing.Point(96, 91)
        Me.pgbDLD.Name = "pgbDLD"
        Me.pgbDLD.Size = New System.Drawing.Size(272, 23)
        Me.pgbDLD.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(21, 50)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(108, 16)
        Me.Label3.TabIndex = 0
        Me.Label3.Text = "HHT to System:"
        '
        'pbDownloadDB
        '
        Me.pbDownloadDB.FlatStyle = System.Windows.Forms.FlatStyle.Popup
        Me.pbDownloadDB.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pbDownloadDB.Location = New System.Drawing.Point(135, 49)
        Me.pbDownloadDB.Name = "pbDownloadDB"
        Me.pbDownloadDB.Size = New System.Drawing.Size(111, 31)
        Me.pbDownloadDB.TabIndex = 2
        Me.pbDownloadDB.Text = "Download"
        Me.pbDownloadDB.UseVisualStyleBackColor = True
        '
        'chkDD
        '
        Me.chkDD.AutoSize = True
        Me.chkDD.Font = New System.Drawing.Font("Tahoma", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.chkDD.Location = New System.Drawing.Point(25, 21)
        Me.chkDD.Name = "chkDD"
        Me.chkDD.Size = New System.Drawing.Size(126, 20)
        Me.chkDD.TabIndex = 101
        Me.chkDD.Text = "Direct Dispatch"
        Me.chkDD.UseVisualStyleBackColor = True
        '
        'frmDownload_DispatchData
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(402, 139)
        Me.Controls.Add(Me.GroupBox3)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "frmDownload_DispatchData"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Download_Dispatch Data"
        Me.GroupBox3.ResumeLayout(False)
        Me.GroupBox3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox3 As System.Windows.Forms.GroupBox
    Friend WithEvents dtpTransferDt As System.Windows.Forms.DateTimePicker
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents pgbDLD As System.Windows.Forms.ProgressBar
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents pbDownloadDB As System.Windows.Forms.Button
    Friend WithEvents chkDD As System.Windows.Forms.CheckBox
End Class
