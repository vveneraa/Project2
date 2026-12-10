Imports System.IO
Imports System.Data.SQLite

Module modShared

    Public ReadOnly databasePath As String = Path.GetFullPath(Path.Combine(Application.StartupPath, "..\..\..\flyme2themoon.db"))

    Public ReadOnly connectionString As String = "Data Source=" & databasePath & ";Version=3;"

    Public conn As SQLiteConnection

    Public Sub OpenDatabaseConnection()

        conn = New SQLiteConnection(connectionString)
        conn.Open()
    End Sub

    Public Sub CloseDatabaseConnection()

        If conn IsNot Nothing Then

            conn.Close()
            conn.Dispose()

        End If

    End Sub
End Module
