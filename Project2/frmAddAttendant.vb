Imports System.Data.SQLite
Public Class frmAddAttendant

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If txtFirstName.Text.Trim() = "" OrElse
            txtLastName.Text.Trim() = "" OrElse
            txtEmployeeID.Text.Trim() = "" OrElse
            txtDateOfHire.Text.Trim() = "" OrElse
            txtDateOfTermination.Text.Trim() = "" OrElse
            txtLoginID.Text.Trim() = "" OrElse
            txtPassword.Text.Trim() = "" Then

            MessageBox.Show("Please fill in all fields.")
            Return

        End If

        Try

            Dim strCheckQuery As String = "SELECT COUNT(*) FROM TStaff WHERE strEmployeeLoginID = @login"

            Using command As New SQLiteCommand(strCheckQuery, conn)

                command.Parameters.AddWithValue("@login", txtLoginID.Text.Trim())

                If Convert.ToInt32(command.ExecuteScalar()) > 0 Then

                    MessageBox.Show("Login ID already exists.")
                    Return

                End If

            End Using

            Using transaction As SQLiteTransaction = conn.BeginTransaction()

                Dim strQuery As String = "INSERT INTO TAttendants " &
                    "(strFirstName, strLastName, strEmployeeID, " &
                    "dtmDateOfHire, dtmDateOfTermination) " &
                    "VALUES (@first, @last, @employee, @hire, @termination)"

                Using command As New SQLiteCommand(strQuery, conn, transaction)

                    command.Parameters.AddWithValue("@first", txtFirstName.Text.Trim())
                    command.Parameters.AddWithValue("@last", txtLastName.Text.Trim())
                    command.Parameters.AddWithValue("@employee", txtEmployeeID.Text.Trim())
                    command.Parameters.AddWithValue("@hire", txtDateOfHire.Text.Trim())
                    command.Parameters.AddWithValue("@termination", txtDateOfTermination.Text.Trim())

                    command.ExecuteNonQuery()

                End Using

                Dim intAttendantID As Integer

                Using command As New SQLiteCommand("SELECT last_insert_rowid()", conn, transaction)

                    intAttendantID = Convert.ToInt32(command.ExecuteScalar())

                End Using

                Dim strStaffQuery As String = "INSERT INTO TStaff " &
                    "(strEmployeeLoginID, strEmployeePassword, strEmployeeRole, intEmployeeTableKey) " &
                    "VALUES (@login, @password, @role, @key)"

                Using command As New SQLiteCommand(strStaffQuery, conn, transaction)

                    command.Parameters.AddWithValue("@login", txtLoginID.Text.Trim())
                    command.Parameters.AddWithValue("@password", txtPassword.Text)
                    command.Parameters.AddWithValue("@role", "Attendant")
                    command.Parameters.AddWithValue("@key", intAttendantID)

                    command.ExecuteNonQuery()

                End Using

                transaction.Commit()

            End Using

            MessageBox.Show("Attendant added successfully!")
            Me.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
End Class