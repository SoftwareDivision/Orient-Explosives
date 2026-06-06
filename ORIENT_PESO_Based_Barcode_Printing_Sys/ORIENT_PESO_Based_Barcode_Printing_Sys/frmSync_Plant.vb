Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Configuration


Public Class frmSync_Plant

    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con1", GetType(String))
    Dim conStr1 As String = app.GetValue("con", GetType(String))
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
        OpenFileDialog.Filter = "All Files (*.*)|*.*|Excel Files (*.xlsx)|*.xlsx|xls Files (*.xls)|*.xls"
        If OpenFileDialog.ShowDialog(Me) = System.Windows.Forms.DialogResult.OK Then
            Dim fi As New IO.FileInfo(OpenFileDialog.FileName)
            Dim filename() As String = OpenFileDialog.FileName.ToString.Split("\")

            excel = fi.FullName

            'txtfilename.Text = OpenFileDialog.FileName
            Label4.Text = filename(filename.Length - 1)

            conn = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + excel + ";Extended Properties='excel 12.0;HDR=NO;IMEX=1';")
            dta = New OleDbDataAdapter("Select * from [Sheet1$]", conn)
            dts = New DataSet
            Dim dt As New System.Data.DataTable
            dta.Fill(dts, "[Sheet1$]")
            dta.Fill(dt)
            'dts.Tables(0).AsEnumerable().Where(Function(row) row.ItemArray.All(Function(field) field Is Nothing Or field Is DBNull.Value Or field.Equals(""))).ToList().ForEach(Sub(row) row.Delete())
            dts.Tables(0).AcceptChanges()
            DataGridView1.DataSource = dts
            DataGridView1.DataMember = "[Sheet1$]"



            '2nd table'

            dta = New OleDbDataAdapter("Select * from [Sheet2$]", conn)
            dts = New DataSet
            Dim dt1 As New System.Data.DataTable
            dta.Fill(dts, "[Sheet2$]")
            dta.Fill(dt1)
            'dts.Tables(0).AsEnumerable().Where(Function(row) row.ItemArray.All(Function(field) field Is Nothing Or field Is DBNull.Value Or field.Equals(""))).ToList().ForEach(Sub(row) row.Delete())
            dts.Tables(0).AcceptChanges()
            DataGridView2.DataSource = dts
            DataGridView2.DataMember = "[Sheet2$]"


            dta = New OleDbDataAdapter("Select * from [Sheet3$]", conn)
            dts = New DataSet
            Dim dt2 As New System.Data.DataTable
            dta.Fill(dts, "[Sheet3$]")
            dta.Fill(dt2)
            'dts.Tables(0).AsEnumerable().Where(Function(row) row.ItemArray.All(Function(field) field Is Nothing Or field Is DBNull.Value Or field.Equals(""))).ToList().ForEach(Sub(row) row.Delete())
            dts.Tables(0).AcceptChanges()
            DataGridView3.DataSource = dts
            DataGridView3.DataMember = "[Sheet3$]"
            conn.Close()


            Try

                Dim q As String = "select flag from LockL3 where plantname='SLURRY'"
                Dim com1 As SqlCommand = New SqlCommand(q, con2)
                con2.Open()
                Dim rd1 = com1.ExecuteReader
                If rd1.Read Then

                    If rd1.GetValue(0) = "N" Then

                        'L1barcode Generation
                        For Each row As DataRow In dt.Rows
                            'Dim strDetail As String = row.Item(0).ToString

                            Try
                                Dim q2 As String = "insert into L1BarcodeGeneration values('-'," & row.Item(0).ToString & ",'-','-','-','-','-','-','" & row.Item(1).ToString & "','" & row.Item(2).ToString & "','-','" & row.Item(3).ToString & "','" & row.Item(4).ToString & "','" & row.Item(5).ToString & "','" & row.Item(6).ToString & "','-','-','" & Date.Now.Date & "','" & row.Item(8).ToString & "','-','-','" & row.Item(7).ToString & "'," & row.Item(9).ToString & ",'" & row.Item(10).ToString & "'," & row.Item(11).ToString & " ," & row.Item(12).ToString & ",'-','-','N')"
                                Dim com2 As SqlCommand = New SqlCommand(q2, con)
                                con.Open()
                                com2.ExecuteNonQuery()
                                con.Close()
                            Catch ex As Exception
                                con.Close()
                            End Try


                        Next row

                        'L2barcode Generation'

                        For Each row1 As DataRow In dt1.Rows
                            'Dim strDetail As String = row.Item(0).ToString

                            Try
                                Dim q1 As String = "insert into L2BarcodeGeneration values('-'," & row1.Item(0).ToString & ",'-','-','-','-','-','" & row1.Item(1).ToString & "','" & row1.Item(2).ToString & "','" & row1.Item(3).ToString & "','-','-','-','-','-','-','-','-','-','-','-','-','-')"
                                Dim com As SqlCommand = New SqlCommand(q1, con)
                                con.Open()
                                com.ExecuteNonQuery()
                                con.Close()
                            Catch ex As Exception
                                con.Close()
                            End Try


                        Next row1

                        'L3barcode Generation

                        For Each row2 As DataRow In dt2.Rows
                            'Dim strDetail As String = row.Item(0).ToString

                            Try
                                Dim q1 As String = "insert into L3BarcodeGeneration values('-'," & row2.Item(0).ToString & ",'-','-','-','-','-','" & row2.Item(1).ToString & "','" & row2.Item(2).ToString & "','" & row2.Item(3).ToString & "','-','-','-','-','-','-','-','-','-','-','-','-','-','-','1')"
                                Dim com As SqlCommand = New SqlCommand(q1, con)
                                con.Open()
                                com.ExecuteNonQuery()
                                con.Close()
                            Catch ex As Exception
                                con.Close()
                            End Try


                        Next row2



                        MsgBox("Data Loading Completed ", MsgBoxStyle.Information)

                        'Update lockL3 flag'
                        Try
                            Dim q1 As String = "Update LockL3 set flag='Y' where Plantname='SLURRY'"
                            Dim com2 As SqlCommand = New SqlCommand(q1, con3)
                            con3.Open()
                            com2.ExecuteReader()
                            con3.Close()
                        Catch ex As Exception
                            con3.Close()
                        End Try

                        'MsgBox("Files successfully ", MsgBoxStyle.Information)

                        pgbDLD.Value = 0

                    Else

                        MsgBox("Online Printing is Running ! Please Sync Data to the Server !", MsgBoxStyle.Exclamation)

                    End If

                End If
                con2.Close()
            Catch ex As Exception
                con2.Close()
            End Try

        End If

    End Sub

    Private Sub frmSync_Plant_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub releaseObject(ByVal obj As Object)
        Try
            System.Runtime.InteropServices.Marshal.ReleaseComObject(obj)
            obj = Nothing
        Catch ex As Exception
            obj = Nothing
        Finally
            GC.Collect()
        End Try
    End Sub

End Class