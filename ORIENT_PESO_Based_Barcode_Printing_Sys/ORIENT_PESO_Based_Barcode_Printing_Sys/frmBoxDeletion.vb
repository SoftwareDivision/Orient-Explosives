Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Configuration
Public Class frmBoxDeletion
    Dim app As New AppSettingsReader()
    Dim conStr As String = app.GetValue("con", GetType(String))
    Dim con As SqlConnection = New SqlConnection(conStr)

    Private Sub btnClr_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnClr.Click
        txtBarCode.Text = ""
        rtxtReason.Text = ""
    End Sub
    Dim brand, psize, plant, mfgDt As String

    Private Sub frmBoxDeletion_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnDelete_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        If MsgBox("Are you sure ? Do you want to Delete the Box: " & txtBarCode.Text.ToUpper, MsgBoxStyle.YesNo, "System Administrator") = MsgBoxResult.Yes Then
            If txtBarCode.Text.Length = 27 And rtxtReason.Text <> "" Then
                Try
                    Dim qf As String = "select plantname,brandname,productSize,mfgDt from L1BarcodeGeneration where L1barcode='" & txtBarCode.Text & "'"
                    Dim cf = New SqlCommand(qf, con)
                    con.Open()
                    Dim rf = cf.ExecuteReader
                    If rf.Read Then
                        plant = rf.GetValue(0)
                        brand = rf.GetValue(1)
                        psize = rf.GetValue(2)
                        mfgDt = rf.GetValue(3)
                    End If
                    con.Close()

                    If plant <> "" And brand <> "" And psize <> "" And mfgDt <> "" And rtxtReason.Text <> "" Then
                        Dim qi = "insert into L1BoxDeletion values('" & plant & "','" & brand & "','" & psize & "','" & mfgDt & "','" & txtBarCode.Text & "','" & rtxtReason.Text.ToUpper & "','" & dtpDelDt.Text & "','" & dtpDelDt.Text.Substring(3, 2) & "','" & dtpDelDt.Text.Substring(6, 4) & "')"
                        Dim comi = New SqlCommand(qi, con)
                        con.Open()
                        comi.ExecuteNonQuery()
                        con.Close()

                        Dim q As String = "delete from L1BarcodeGeneration where L1barcode='" & txtBarCode.Text & "'"
                        Dim com = New SqlCommand(q, con)
                        con.Open()
                        com.ExecuteNonQuery()
                        con.Close()

                        q = "delete from L2BarcodeGeneration where L1barcode='" & txtBarCode.Text.ToUpper & "'"
                        com = New SqlCommand(q, con)
                        con.Open()
                        com.ExecuteNonQuery()
                        con.Close()

                        q = "delete from L1L2L3_Map where L1='" & txtBarCode.Text.ToUpper & "'"
                        com = New SqlCommand(q, con)
                        con.Open()
                        com.ExecuteNonQuery()
                        con.Close()

                        q = "delete from L1BarcodeReprint where L1barcode='" & txtBarCode.Text.ToUpper & "'"
                        com = New SqlCommand(q, con)
                        con.Open()
                        com.ExecuteNonQuery()
                        con.Close()

                        q = "delete from Magzine_Stock where L1barcode='" & txtBarCode.Text.ToUpper & "'"
                        com = New SqlCommand(q, con)
                        con.Open()
                        com.ExecuteNonQuery()
                        con.Close()

                        MsgBox("Box No: " & txtBarCode.Text.ToUpper & " delete successfully! from Production Entry", MsgBoxStyle.Information)
                        txtBarCode.Text = ""
                        rtxtReason.Text = ""
                        txtBarCode.Focus()
                    End If
                Catch ex As Exception
                    con.Close()
                End Try
            End If
        End If
    End Sub

    Private Sub txtBarCode_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBarCode.KeyPress
        If txtBarCode.Text <> "" And Convert.ToInt32(e.KeyChar) = 13 Then
            rtxtReason.Text = ""
            rtxtReason.Focus()
        End If
    End Sub
End Class