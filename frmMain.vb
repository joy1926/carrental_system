Imports System.Data.OleDb
Public Class frmMain
    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btnDashboard.BackColor = ColorTranslator.FromHtml("#5A3F1A")
        btnDashboard.ForeColor = Color.White

        LoadRecentRentals()
    End Sub
    Private Sub LoadRecentRentals()
        dgvRentals.Columns.Clear()

        dgvRentals.Columns.Add("RentalID", "Rental ID")
        dgvRentals.Columns.Add("Customer", "Customer")
        dgvRentals.Columns.Add("Car", "Car")
        dgvRentals.Columns.Add("ReturnDate", "Return Date")
        dgvRentals.Columns.Add("Status", "Status")

        dgvRentals.Rows.Add("#R001", "Juan dela Cruz", "Toyota Vios", "Apr 20", "Active")
        dgvRentals.Rows.Add("#R002", "Maria Santos", "Honda City", "Apr 18", "Overdue")
        dgvRentals.Rows.Add("#R003", "Pedro Reyes", "Mitsubishi", "Apr 25", "Returned")
    End Sub

    Private Sub btnCars_Click(sender As Object, e As EventArgs) Handles btnCars.Click
        Dim cars As New frmCars()
        cars.Show()
        Me.Hide()
    End Sub

End Class