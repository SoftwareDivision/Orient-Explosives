Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Public Class frmlogin
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)
    Public user, pd, dg, UID As String

    Private Sub OK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles OK.Click

        'cmbDesign.Text = "Admin"
        'txtuname.Text = "abhay"
        'txtpwd.Text = "admin"


        If cmbDesign.Text <> "" And txtuname.Text <> "" And txtpwd.Text <> "" Then
            Try
                Dim flag As Integer = 0
                Dim q As String = "select uname,pwd,uid from UserManagement where udesg='" & cmbDesign.Text & "' and actFlag='1'"
                Dim com = New SqlCommand(q, con)
                con.Open()
                Dim rd As SqlDataReader = com.ExecuteReader
                While rd.Read
                    If rd.GetValue(0).ToString = txtuname.Text And rd.GetValue(1).ToString = txtpwd.Text Then
                        user = txtuname.Text
                        pd = txtpwd.Text
                        dg = cmbDesign.Text
                        flag = 1
                        UID = rd.GetValue(2)
                        Exit While
                    End If
                End While
                con.Close()
                If flag = 1 Then
                    flag = 0
                    MDI.Show()
                    Me.Hide()
                    Me.ShowInTaskbar = False
                    txtpwd.Text = ""
                    txtuname.Text = ""
                    cmbDesign.Text = ""
                Else
                    MsgBox("User no longer activated! or Invalid username-password entered!", MsgBoxStyle.Exclamation)
                End If
            Catch ex As Exception
                con.Close()
            End Try
        End If
    End Sub

    Private Sub LoginForm_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Call fill_desg()
        cmbDesign.Focus()
    End Sub

    Private Sub cmbDesign_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbDesign.GotFocus
        'OK.PerformClick()
    End Sub

    Public Sub fill_desg()
        Try
            Dim q As String = "select distinct desg from DesignationMaster"
            Dim com = New SqlCommand(q, con)
            con.Open()
            Dim rd = com.ExecuteReader
            cmbDesign.Items.Clear()
            While rd.Read
                cmbDesign.Items.Add(rd.GetValue(0))
            End While
            con.Close()
        Catch ex As Exception
            con.Close()
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cmbDesign_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles cmbDesign.LostFocus
        txtuname.Text = ""
        txtuname.ForeColor = Color.Black
        txtuname.Focus()
    End Sub
End Class