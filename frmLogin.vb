Imports System.Data.OleDb
Public Class frmLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUserName.Text
        Dim password As String = txtPassword.Text
        If username = "admin" AndAlso password = "admin123" Then
            Dim dashboard As New frmMain()
            dashboard.Show()
            Me.Hide()
        Else
            MessageBox.Show("Incorrect username or password. Please try again.",
                           "Login Failed",
                           MessageBoxButtons.OK,
                           MessageBoxIcon.Warning)
        End If


    End Sub
End Class