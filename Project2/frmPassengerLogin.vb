Imports System.Data.SQLite
Public Class frmPassengerLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        If txtLoginID.Text.Trim() = "" Or txtPassword.Text.Trim() = "" Then
            MessageBox.Show("Please enter your login ID and password.")
            Return
        End If

        Dim intPassengerID As Integer

        Dim strQuery As String = "SELECT intPassengerID FROM TPassengers WHERE strLoginID = @LoginID AND strPassword = @Password"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@LoginID", txtLoginID.Text.Trim())
            command.Parameters.AddWithValue("@Password", txtPassword.Text)

            Using reader As SQLiteDataReader = command.ExecuteReader()

                If reader.HasRows Then

                    reader.Read()
                    intPassengerID = reader.GetInt32(0)

                Else

                    MessageBox.Show("ID and/or Password are not Valid")
                    Return

                End If

            End Using

        End Using

        Dim frm As New frmCustomerMain(intPassengerID)
        frm.ShowDialog()

    End Sub

    Private Sub btnNewPassenger_Click(sender As Object, e As EventArgs) Handles btnNewPassenger.Click
        Dim frm As New frmCustomerAdd
        frm.ShowDialog()

    End Sub
End Class