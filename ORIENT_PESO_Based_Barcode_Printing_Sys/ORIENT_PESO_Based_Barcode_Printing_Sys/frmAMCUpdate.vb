Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration

Public Class frmAMCUpdate
    ' Setup connection string from AppSettings
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Private Sub frmAMCUpdate_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call LoadCurrentAMC()
    End Sub

    ''' <summary>
    ''' Pulls the current date from the database and populates UI fields.
    ''' </summary>
    Private Sub LoadCurrentAMC()
        Try
            Dim q As String = "SELECT TOP 1 AMCExpiryDate FROM AMCSettings"
            Dim com = New SqlCommand(q, con)
            con.Open()
            Dim val = com.ExecuteScalar()
            If val IsNot Nothing AndAlso Not Convert.IsDBNull(val) Then
                lblCurrentDate.Text = Convert.ToDateTime(val).ToString("dd MMMM, yyyy")
                dtpNewDate.Value = Convert.ToDateTime(val)
            Else
                lblCurrentDate.Text = "Not Set"
                dtpNewDate.Value = DateTime.Now
            End If
            con.Close()
        Catch ex As Exception
            con.Close()
            MsgBox("Error loading AMC settings: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    ''' <summary>
    ''' Saves the newly selected date back to the database (handles both UPDATE and INSERT).
    ''' </summary>
    Private Sub btnUpdate_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            Dim newDate As DateTime = dtpNewDate.Value.Date
            Dim checkQuery As String = "SELECT COUNT(*) FROM AMCSettings"
            Dim countCom = New SqlCommand(checkQuery, con)
            con.Open()
            Dim count As Integer = Convert.ToInt32(countCom.ExecuteScalar())
            con.Close()

            Dim q As String
            If count > 0 Then
                q = "UPDATE AMCSettings SET AMCExpiryDate = @expiryDate"
            Else
                q = "INSERT INTO AMCSettings (AMCExpiryDate) VALUES (@expiryDate)"
            End If

            Dim com = New SqlCommand(q, con)
            com.Parameters.AddWithValue("@expiryDate", newDate)
            con.Open()
            com.ExecuteNonQuery()
            con.Close()

            MsgBox("AMC Expiry Date updated successfully!", MsgBoxStyle.Information, "AMC Settings")
            Call LoadCurrentAMC()
        Catch ex As Exception
            con.Close()
            MsgBox("Error updating AMC settings: " & ex.Message, MsgBoxStyle.Critical)
        End Try
    End Sub

    Private Sub btnClose_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub
End Class
