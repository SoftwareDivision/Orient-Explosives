Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Configuration

Public Class FrmServer_Download

    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con1", GetType(String))
    Dim conStr1 As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con2 As SqlConnection = New SqlConnection(conStr)
    Dim con3 As SqlConnection = New SqlConnection(conStr)

    Private Sub pbGenrateDB_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles pbGenrateDB.Click
        Dim conn As OleDbConnection
        Dim dta As OleDbDataAdapter
        Dim dts As DataSet
        Dim excel As String
        Dim OpenFileDialog As New OpenFileDialog

        OpenFileDialog.InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        OpenFileDialog.Filter = "All Files (*.*)|*.*|Excel Files (*.xlsx)|*.xlsx|xls Files (*.xls)|*.xls"
        If OpenFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            Dim fi As New IO.FileInfo(OpenFileDialog.FileName)
            Dim filename() As String = OpenFileDialog.FileName.ToString.Split("\")

            excel = fi.FullName

            'txtfilename.Text = OpenFileDialog.FileName
            'Label4.Text = filename(filename.Length - 1)
            Dim filepath As String
            


            


            Try
                Dim q1 As String = "sp_IMPORTL1L2L3Data"
                Dim com As SqlCommand = New SqlCommand(q1, con)
                com.CommandType = CommandType.StoredProcedure
                com.Parameters.AddWithValue("@file_name", excel)
                com.CommandTimeout = 0
                con.Open()
                com.ExecuteNonQuery()
                con.Close()
            Catch ex As Exception
                MsgBox("Insert L1 into server" & ex.Message)
                con.Close()
            End Try

            

            pgbDLD.Value = 100

            MsgBox("Data Loading Completed !", MsgBoxStyle.Information)

            

            'MsgBox("Files successfully ", MsgBoxStyle.Information)

            pgbDLD.Value = 0

        

        

        End If
    End Sub
End Class