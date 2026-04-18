Imports System.Data.OleDb
Module Module1
    Public connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;
    Data Source=" & Application.StartupPath & "\CarRental.accdb"

    Public Function GetConnection() As OleDbConnection
        Dim conn As New OleDbConnection(connStr)
        Return conn
    End Function

End Module
