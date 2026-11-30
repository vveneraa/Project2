Imports System.Data.SQLite
Public Class frmAttendantUpdate

    Dim intAttendantID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)

        InitializeComponent()
        intAttendantID = intReceivedValue
    End Sub

    Private Sub frmAttendantUpdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Using conn As New SQLiteConnection("Data Source=..\..\..\flyme2themoon.db")

            conn.Open()

            Dim strQuery As String = "SELECT * FROM TAttendants WHERE intAttendantID = @id"

            Using command As New SQLiteCommand(strQuery, conn)

                command.Parameters.AddWithValue("@id", intAttendantID)

                Using reader As SQLiteDataReader = command.ExecuteReader()

                    If reader.Read() Then

                        txtFirstName.Text = reader("strFirstName").ToString()
                        txtLastName.Text = reader("strLastName").ToString()
                        txtEmployeeID.Text = reader("strEmployeeID").ToString()
                        txtDateOfHire.Text = reader("dtmDateOfHire").ToString()
                        txtDateOfTermination.Text = reader("dtmDateOfTermination").ToString()

                    Else

                        MessageBox.Show("Attendant not found.")
                        Me.Close()

                    End If

                End Using

            End Using

        End Using
    End Sub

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

            Using conn As New SQLiteConnection("Data Source=..\..\..\flyme2themoon.db")

                conn.Open()

                Dim strQuery As String = "UPDATE TAttendants SET " &
                    "strFirstName = @first, strLastName = @last, " &
                    "strEmployeeID = @employee, dtmDateOfHire = @hire, " &
                    "dtmDateOfTermination = @termination " &
                    "WHERE intAttendantID = @id"

                Using command As New SQLiteCommand(strQuery, conn)

                    command.Parameters.AddWithValue("@first", txtFirstName.Text.Trim())
                    command.Parameters.AddWithValue("@last", txtLastName.Text.Trim())
                    command.Parameters.AddWithValue("@employee", txtEmployeeID.Text.Trim())
                    command.Parameters.AddWithValue("@hire", txtDateOfHire.Text.Trim())
                    command.Parameters.AddWithValue("@termination", txtDateOfTermination.Text.Trim())
                    command.Parameters.AddWithValue("@id", intAttendantID)

                    command.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Attendant updated successfully!")
            Me.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
End Class