Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Configuration
Imports System.IO

Public Class frmImportUtility

    Dim app As New AppSettingsReader()
    'Dim conStr As String = app.GetValue("con1", GetType(String))
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Dim con1 As SqlConnection = New SqlConnection(conStr)
    Dim con2 As SqlConnection = New SqlConnection(conStr)
    Dim con3 As SqlConnection = New SqlConnection(conStr)

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim conn As OleDbConnection
        Dim dta As OleDbDataAdapter
        Dim dts As DataSet
        Dim excel As String
        Dim OpenFileDialog As New OpenFileDialog

        OpenFileDialog.InitialDirectory = My.Computer.FileSystem.SpecialDirectories.MyDocuments
        OpenFileDialog.Filter = "All Files (*.*)|*.*|Excel Files (*.xlsx)|*.xlsx|xls Files (*.xls)|*.xls "
        If OpenFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            Dim fi As New IO.FileInfo(OpenFileDialog.FileName)
            Dim filename() As String = OpenFileDialog.FileName.ToString.Split("\")

            excel = fi.FullName

            Dim str = fi.DirectoryName

            'Dim CnStr = "Provider=Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" & str & ";Extended Properties=""text;HDR=No;FMT=Delimited"";"
            'Dim dt As New DataTable
            'Using Adp As New OleDbDataAdapter("select * from [" & filename(filename.Length - 1) & "]", CnStr)
            '    Adp.Fill(dt)
            'End Using

            Dim data As String = My.Computer.FileSystem.ReadAllText(excel)
            Dim dt As New DataTable

            Using sr As New StringReader(data)
                ' The true indicates it has header values which can be used to access fields by their name, switch to
                ' false if the CSV doesn't have them
                Using csv As New LumenWorks.Framework.IO.Csv.CsvReader(sr, False)
                    dt.Load(csv)
                End Using

                sr.Close()

            End Using

            'Return dt

            DataGridView1.DataSource = dt
            DataGridView1.Refresh()

            'txtfilename.Text = OpenFileDialog.FileName
            Label1.Text = filename(filename.Length - 1)



            Try
                Dim q As String = "spInsertL1L2L3"
                Dim com As SqlCommand = New SqlCommand(q, con)
                com.CommandType = CommandType.StoredProcedure
                com.Parameters.AddWithValue("@data", dt)
                con.Open()
                com.CommandTimeout = 0
                com.ExecuteNonQuery()
                con.Close()
            Catch ex As Exception
                MsgBox("Insert L1 into server" & ex.Message)
                con.Close()
            End Try


            MsgBox("Import completed")

        End If
    End Sub

    Private Sub frmImportUtility_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class