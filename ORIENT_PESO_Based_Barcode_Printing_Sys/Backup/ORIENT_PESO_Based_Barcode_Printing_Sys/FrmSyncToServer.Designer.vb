<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FrmSyncToServer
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmSyncToServer))
        Me.btnsync = New System.Windows.Forms.Button
        Me.SuspendLayout()
        '
        'btnsync
        '
        Me.btnsync.Location = New System.Drawing.Point(73, 64)
        Me.btnsync.Name = "btnsync"
        Me.btnsync.Size = New System.Drawing.Size(102, 48)
        Me.btnsync.TabIndex = 0
        Me.btnsync.Text = "SYNC"
        Me.btnsync.UseVisualStyleBackColor = True
        '
        'FrmSyncToServer
        '
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None
        Me.BackColor = System.Drawing.Color.Wheat
        Me.ClientSize = New System.Drawing.Size(253, 198)
        Me.Controls.Add(Me.btnsync)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "FrmSyncToServer"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Sync To Server"
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents btnsync As System.Windows.Forms.Button
End Class
