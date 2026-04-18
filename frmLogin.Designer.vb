<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmLogin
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
        lblTitle = New Label()
        lblSub = New Label()
        Label1 = New Label()
        Label2 = New Label()
        txtUserName = New TextBox()
        txtPassword = New TextBox()
        btnLogin = New Button()
        lblError = New Label()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Cooper Black", 14F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblTitle.ForeColor = Color.FromArgb(CByte(61), CByte(44), CByte(14))
        lblTitle.Location = New Point(291, 93)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(229, 32)
        lblTitle.TabIndex = 0
        lblTitle.Text = "CAR RENTALS"
        ' 
        ' lblSub
        ' 
        lblSub.AutoSize = True
        lblSub.Font = New Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblSub.ForeColor = Color.FromArgb(CByte(160), CByte(120), CByte(64))
        lblSub.Location = New Point(333, 125)
        lblSub.Name = "lblSub"
        lblSub.Size = New Size(147, 20)
        lblSub.TabIndex = 1
        lblSub.Text = "Sign in to Continue"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(160), CByte(120), CByte(64))
        Label1.Location = New Point(266, 180)
        Label1.Name = "Label1"
        Label1.Size = New Size(88, 22)
        Label1.TabIndex = 2
        Label1.Text = "Username"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(160), CByte(120), CByte(64))
        Label2.Location = New Point(266, 259)
        Label2.Name = "Label2"
        Label2.Size = New Size(88, 22)
        Label2.TabIndex = 3
        Label2.Text = "Password"
        ' 
        ' txtUserName
        ' 
        txtUserName.BackColor = Color.FromArgb(CByte(253), CByte(246), CByte(236))
        txtUserName.BorderStyle = BorderStyle.FixedSingle
        txtUserName.Location = New Point(266, 205)
        txtUserName.Name = "txtUserName"
        txtUserName.Size = New Size(278, 31)
        txtUserName.TabIndex = 4
        ' 
        ' txtPassword
        ' 
        txtPassword.BackColor = Color.FromArgb(CByte(253), CByte(246), CByte(236))
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.Location = New Point(266, 284)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(278, 31)
        txtPassword.TabIndex = 5
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(200), CByte(169), CByte(110))
        btnLogin.Font = New Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(320, 332)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(177, 46)
        btnLogin.TabIndex = 6
        btnLogin.Text = "Log in"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' lblError
        ' 
        lblError.AutoSize = True
        lblError.Font = New Font("Times New Roman", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblError.ForeColor = Color.Red
        lblError.Location = New Point(333, 400)
        lblError.Name = "lblError"
        lblError.Size = New Size(0, 22)
        lblError.TabIndex = 7
        lblError.Visible = False
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(253), CByte(246), CByte(236))
        ClientSize = New Size(800, 450)
        Controls.Add(lblError)
        Controls.Add(btnLogin)
        Controls.Add(txtPassword)
        Controls.Add(txtUserName)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(lblSub)
        Controls.Add(lblTitle)
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "CAR RENTAL SYSTEM"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents lblSub As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtUserName As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents lblError As Label
End Class
