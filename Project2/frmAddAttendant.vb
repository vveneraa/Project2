Imports System.Data.SQLite
Public Class frmAddAttendant
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If txtFirstName.Text.Trim() = "" OrElse
            txtLastName.Text.Trim() = "" OrElse
            txtEmployeeID.Text.Trim() = "" OrElse
            txtDateOfHire.Text.Trim() = "" OrElse
            txtDateOfTermination.Text.Trim() = "" Then

            MessageBox.Show("Please fill in all fields.")
            Return

        End If

        Try

            Using conn As New SQLiteConnection(connectionString)

                conn.Open()

                Dim strQuery As String = "INSERT INTO TAttendants " &
                    "(strFirstName, strLastName, strEmployeeID, " &
                    "dtmDateOfHire, dtmDateOfTermination) " &
                    "VALUES (@first, @last, @employee, @hire, @termination)"

                Using command As New SQLiteCommand(strQuery, conn)

                    command.Parameters.AddWithValue("@first", txtFirstName.Text.Trim())
                    command.Parameters.AddWithValue("@last", txtLastName.Text.Trim())
                    command.Parameters.AddWithValue("@employee", txtEmployeeID.Text.Trim())
                    command.Parameters.AddWithValue("@hire", txtDateOfHire.Text.Trim())
                    command.Parameters.AddWithValue("@termination", txtDateOfTermination.Text.Trim())

                    command.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Attendant added successfully!")
            Me.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
End Class