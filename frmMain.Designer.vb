<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmMain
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
        pnlSidebar = New Panel()
        Label2 = New Label()
        Label1 = New Label()
        btnLogout = New Button()
        btnPayments = New Button()
        btnRentals = New Button()
        btnCustomers = New Button()
        btnCars = New Button()
        btnDashboard = New Button()
        lbllogosub = New Label()
        lbllogo = New Label()
        pnlMain = New Panel()
        dgvRentals = New DataGridView()
        Panel3 = New Panel()
        Label12 = New Label()
        Label8 = New Label()
        Label4 = New Label()
        Panel4 = New Panel()
        Label13 = New Label()
        Label9 = New Label()
        Label5 = New Label()
        Panel2 = New Panel()
        Label14 = New Label()
        Label10 = New Label()
        Label6 = New Label()
        Panel1 = New Panel()
        Label11 = New Label()
        Label7 = New Label()
        Label3 = New Label()
        lblPageSub = New Label()
        lblPageTitle = New Label()
        pnlSidebar.SuspendLayout()
        pnlMain.SuspendLayout()
        CType(dgvRentals, ComponentModel.ISupportInitialize).BeginInit()
        Panel3.SuspendLayout()
        Panel4.SuspendLayout()
        Panel2.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlSidebar
        ' 
        pnlSidebar.BackColor = Color.FromArgb(CByte(61), CByte(44), CByte(14))
        pnlSidebar.Controls.Add(Label2)
        pnlSidebar.Controls.Add(Label1)
        pnlSidebar.Controls.Add(btnLogout)
        pnlSidebar.Controls.Add(btnPayments)
        pnlSidebar.Controls.Add(btnRentals)
        pnlSidebar.Controls.Add(btnCustomers)
        pnlSidebar.Controls.Add(btnCars)
        pnlSidebar.Controls.Add(btnDashboard)
        pnlSidebar.Controls.Add(lbllogosub)
        pnlSidebar.Controls.Add(lbllogo)
        pnlSidebar.Dock = DockStyle.Left
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.Name = "pnlSidebar"
        pnlSidebar.Size = New Size(186, 524)
        pnlSidebar.TabIndex = 0
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.FromArgb(CByte(61), CByte(43), CByte(13))
        Label2.Font = New Font("Calibri", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.FromArgb(CByte(122), CByte(92), CByte(30))
        Label2.Location = New Point(0, 265)
        Label2.Name = "Label2"
        Label2.Size = New Size(110, 19)
        Label2.TabIndex = 9
        Label2.Text = "TRANSACTIONS"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.FromArgb(CByte(61), CByte(43), CByte(13))
        Label1.Font = New Font("Calibri", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.FromArgb(CByte(122), CByte(92), CByte(30))
        Label1.Location = New Point(0, 105)
        Label1.Name = "Label1"
        Label1.Size = New Size(45, 19)
        Label1.TabIndex = 8
        Label1.Text = "MAIN"
        ' 
        ' btnLogout
        ' 
        btnLogout.AutoSize = True
        btnLogout.Cursor = Cursors.Hand
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.Red
        btnLogout.Location = New Point(0, 440)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(175, 38)
        btnLogout.TabIndex = 7
        btnLogout.Text = "Logout"
        btnLogout.TextAlign = ContentAlignment.MiddleLeft
        btnLogout.UseVisualStyleBackColor = True
        ' 
        ' btnPayments
        ' 
        btnPayments.AutoSize = True
        btnPayments.Cursor = Cursors.Hand
        btnPayments.FlatStyle = FlatStyle.Flat
        btnPayments.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnPayments.ForeColor = Color.FromArgb(CByte(200), CByte(184), CByte(138))
        btnPayments.Location = New Point(0, 322)
        btnPayments.Name = "btnPayments"
        btnPayments.Size = New Size(175, 38)
        btnPayments.TabIndex = 6
        btnPayments.Text = "Payments"
        btnPayments.TextAlign = ContentAlignment.MiddleLeft
        btnPayments.UseVisualStyleBackColor = True
        ' 
        ' btnRentals
        ' 
        btnRentals.AutoSize = True
        btnRentals.Cursor = Cursors.Hand
        btnRentals.FlatStyle = FlatStyle.Flat
        btnRentals.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnRentals.ForeColor = Color.FromArgb(CByte(200), CByte(184), CByte(138))
        btnRentals.Location = New Point(0, 287)
        btnRentals.Name = "btnRentals"
        btnRentals.Size = New Size(175, 38)
        btnRentals.TabIndex = 5
        btnRentals.Text = "Rentals"
        btnRentals.TextAlign = ContentAlignment.MiddleLeft
        btnRentals.UseVisualStyleBackColor = True
        ' 
        ' btnCustomers
        ' 
        btnCustomers.AutoSize = True
        btnCustomers.Cursor = Cursors.Hand
        btnCustomers.FlatStyle = FlatStyle.Flat
        btnCustomers.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCustomers.ForeColor = Color.FromArgb(CByte(200), CByte(184), CByte(138))
        btnCustomers.Location = New Point(0, 196)
        btnCustomers.Name = "btnCustomers"
        btnCustomers.Size = New Size(175, 38)
        btnCustomers.TabIndex = 4
        btnCustomers.Text = "Costumers"
        btnCustomers.TextAlign = ContentAlignment.MiddleLeft
        btnCustomers.UseVisualStyleBackColor = True
        ' 
        ' btnCars
        ' 
        btnCars.AutoSize = True
        btnCars.Cursor = Cursors.Hand
        btnCars.FlatStyle = FlatStyle.Flat
        btnCars.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnCars.ForeColor = Color.FromArgb(CByte(200), CByte(184), CByte(138))
        btnCars.Location = New Point(0, 162)
        btnCars.Name = "btnCars"
        btnCars.Size = New Size(175, 38)
        btnCars.TabIndex = 3
        btnCars.Text = "Cars"
        btnCars.TextAlign = ContentAlignment.MiddleLeft
        btnCars.UseVisualStyleBackColor = True
        ' 
        ' btnDashboard
        ' 
        btnDashboard.AutoSize = True
        btnDashboard.Cursor = Cursors.Hand
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        btnDashboard.ForeColor = Color.FromArgb(CByte(200), CByte(184), CByte(138))
        btnDashboard.Location = New Point(0, 127)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(175, 38)
        btnDashboard.TabIndex = 1
        btnDashboard.Text = "Dashboard"
        btnDashboard.TextAlign = ContentAlignment.MiddleLeft
        btnDashboard.UseVisualStyleBackColor = True
        ' 
        ' lbllogosub
        ' 
        lbllogosub.AutoSize = True
        lbllogosub.BackColor = Color.FromArgb(CByte(61), CByte(43), CByte(13))
        lbllogosub.Font = New Font("Calibri", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lbllogosub.ForeColor = SystemColors.ControlLight
        lbllogosub.Location = New Point(16, 45)
        lbllogosub.Name = "lbllogosub"
        lbllogosub.Size = New Size(84, 19)
        lbllogosub.TabIndex = 2
        lbllogosub.Text = "Car Rentals"
        ' 
        ' lbllogo
        ' 
        lbllogo.AutoSize = True
        lbllogo.BackColor = Color.FromArgb(CByte(61), CByte(43), CByte(13))
        lbllogo.Font = New Font("Calibri", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lbllogo.ForeColor = Color.FromArgb(CByte(200), CByte(169), CByte(110))
        lbllogo.Location = New Point(16, 16)
        lbllogo.Name = "lbllogo"
        lbllogo.Size = New Size(129, 29)
        lbllogo.TabIndex = 1
        lbllogo.Text = "DRIVE EASY"
        ' 
        ' pnlMain
        ' 
        pnlMain.Controls.Add(dgvRentals)
        pnlMain.Controls.Add(Panel3)
        pnlMain.Controls.Add(Panel4)
        pnlMain.Controls.Add(Panel2)
        pnlMain.Controls.Add(Panel1)
        pnlMain.Controls.Add(lblPageSub)
        pnlMain.Controls.Add(lblPageTitle)
        pnlMain.Location = New Point(181, 0)
        pnlMain.Name = "pnlMain"
        pnlMain.Size = New Size(693, 524)
        pnlMain.TabIndex = 1
        ' 
        ' dgvRentals
        ' 
        dgvRentals.AllowUserToAddRows = False
        dgvRentals.AllowUserToDeleteRows = False
        dgvRentals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvRentals.BackgroundColor = Color.White
        dgvRentals.ColumnHeadersHeight = 30
        dgvRentals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        dgvRentals.Location = New Point(20, 249)
        dgvRentals.Name = "dgvRentals"
        dgvRentals.ReadOnly = True
        dgvRentals.RowHeadersWidth = 62
        dgvRentals.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRentals.Size = New Size(638, 179)
        dgvRentals.TabIndex = 4
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.White
        Panel3.BorderStyle = BorderStyle.FixedSingle
        Panel3.Controls.Add(Label12)
        Panel3.Controls.Add(Label8)
        Panel3.Controls.Add(Label4)
        Panel3.Location = New Point(181, 105)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(155, 95)
        Panel3.TabIndex = 3
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.BackColor = Color.White
        Label12.Font = New Font("Calibri", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label12.ForeColor = Color.FromArgb(CByte(200), CByte(169), CByte(110))
        Label12.Location = New Point(3, 67)
        Label12.Name = "Label12"
        Label12.Size = New Size(91, 19)
        Label12.TabIndex = 12
        Label12.Text = "+3 this week"
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.White
        Label8.Font = New Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.FromArgb(CByte(61), CByte(44), CByte(14))
        Label8.Location = New Point(3, 19)
        Label8.Name = "Label8"
        Label8.Size = New Size(55, 44)
        Label8.TabIndex = 11
        Label8.Text = "58"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.White
        Label4.Font = New Font("Calibri", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.FromArgb(CByte(160), CByte(120), CByte(64))
        Label4.Location = New Point(3, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(78, 19)
        Label4.TabIndex = 10
        Label4.Text = "Customers"
        ' 
        ' Panel4
        ' 
        Panel4.BackColor = Color.White
        Panel4.BorderStyle = BorderStyle.FixedSingle
        Panel4.Controls.Add(Label13)
        Panel4.Controls.Add(Label9)
        Panel4.Controls.Add(Label5)
        Panel4.Location = New Point(342, 105)
        Panel4.Name = "Panel4"
        Panel4.Size = New Size(155, 95)
        Panel4.TabIndex = 3
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.BackColor = Color.White
        Label13.Font = New Font("Calibri", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label13.ForeColor = Color.FromArgb(CByte(200), CByte(169), CByte(110))
        Label13.Location = New Point(3, 67)
        Label13.Name = "Label13"
        Label13.Size = New Size(89, 19)
        Label13.TabIndex = 12
        Label13.Text = "due today: 2"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.White
        Label9.Font = New Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.FromArgb(CByte(61), CByte(44), CByte(14))
        Label9.Location = New Point(3, 19)
        Label9.Name = "Label9"
        Label9.Size = New Size(55, 44)
        Label9.TabIndex = 11
        Label9.Text = "12"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.White
        Label5.Font = New Font("Calibri", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.FromArgb(CByte(160), CByte(120), CByte(64))
        Label5.Location = New Point(3, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(102, 19)
        Label5.TabIndex = 10
        Label5.Text = "Active Rentals"
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.White
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(Label14)
        Panel2.Controls.Add(Label10)
        Panel2.Controls.Add(Label6)
        Panel2.Location = New Point(503, 105)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(155, 95)
        Panel2.TabIndex = 3
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.BackColor = Color.White
        Label14.Font = New Font("Calibri", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label14.ForeColor = Color.FromArgb(CByte(200), CByte(169), CByte(110))
        Label14.Location = New Point(3, 67)
        Label14.Name = "Label14"
        Label14.Size = New Size(78, 19)
        Label14.TabIndex = 12
        Label14.Text = "this month"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.White
        Label10.Font = New Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.FromArgb(CByte(61), CByte(44), CByte(14))
        Label10.Location = New Point(3, 19)
        Label10.Name = "Label10"
        Label10.Size = New Size(93, 44)
        Label10.TabIndex = 11
        Label10.Text = "₱48k"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.White
        Label6.Font = New Font("Calibri", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.FromArgb(CByte(160), CByte(120), CByte(64))
        Label6.Location = New Point(3, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(65, 19)
        Label6.TabIndex = 10
        Label6.Text = "Revenue"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.White
        Panel1.BorderStyle = BorderStyle.FixedSingle
        Panel1.Controls.Add(Label11)
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(Label3)
        Panel1.Location = New Point(20, 105)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(155, 95)
        Panel1.TabIndex = 2
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.White
        Label11.Font = New Font("Calibri", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.FromArgb(CByte(200), CByte(169), CByte(110))
        Label11.Location = New Point(3, 67)
        Label11.Name = "Label11"
        Label11.Size = New Size(80, 19)
        Label11.TabIndex = 11
        Label11.Text = "6 available"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.White
        Label7.Font = New Font("Calibri", 18F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.FromArgb(CByte(61), CByte(44), CByte(14))
        Label7.Location = New Point(3, 19)
        Label7.Name = "Label7"
        Label7.Size = New Size(55, 44)
        Label7.TabIndex = 10
        Label7.Text = "24"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Calibri", 8F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.FromArgb(CByte(160), CByte(120), CByte(64))
        Label3.Location = New Point(-1, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(74, 19)
        Label3.TabIndex = 9
        Label3.Text = "Total Cars"
        ' 
        ' lblPageSub
        ' 
        lblPageSub.AutoSize = True
        lblPageSub.Font = New Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblPageSub.ForeColor = Color.FromArgb(CByte(160), CByte(120), CByte(64))
        lblPageSub.Location = New Point(20, 57)
        lblPageSub.Name = "lblPageSub"
        lblPageSub.Size = New Size(359, 22)
        lblPageSub.TabIndex = 1
        lblPageSub.Text = "Welcome back, Admin! Here's today's summary."
        ' 
        ' lblPageTitle
        ' 
        lblPageTitle.AutoSize = True
        lblPageTitle.Font = New Font("Calibri", 16F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPageTitle.ForeColor = Color.FromArgb(CByte(61), CByte(44), CByte(14))
        lblPageTitle.Location = New Point(20, 18)
        lblPageTitle.Name = "lblPageTitle"
        lblPageTitle.Size = New Size(161, 39)
        lblPageTitle.TabIndex = 0
        lblPageTitle.Text = "Dashboard"
        ' 
        ' frmMain
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        AutoSize = True
        BackColor = Color.FromArgb(CByte(253), CByte(246), CByte(236))
        ClientSize = New Size(860, 524)
        Controls.Add(pnlMain)
        Controls.Add(pnlSidebar)
        Name = "frmMain"
        StartPosition = FormStartPosition.CenterScreen
        Text = "frmMain"
        pnlSidebar.ResumeLayout(False)
        pnlSidebar.PerformLayout()
        pnlMain.ResumeLayout(False)
        pnlMain.PerformLayout()
        CType(dgvRentals, ComponentModel.ISupportInitialize).EndInit()
        Panel3.ResumeLayout(False)
        Panel3.PerformLayout()
        Panel4.ResumeLayout(False)
        Panel4.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents lbllogo As Label
    Friend WithEvents lbllogosub As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnCars As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnPayments As Button
    Friend WithEvents btnRentals As Button
    Friend WithEvents btnCustomers As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents pnlMain As Panel
    Friend WithEvents lblPageSub As Label
    Friend WithEvents lblPageTitle As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents dgvRentals As DataGridView
End Class
