Imports System.Data.SQLite
Public Class frmEmployeeLogin
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        If txtLoginID.Text.Trim() = "" Or txtPassword.Text.Trim() = "" Then
            MessageBox.Show("Please enter your login ID and password.")
            Return
        End If

        Dim strRole As String
        Dim intEmployeeTableKey As Integer

        Dim strQuery As String = "SELECT strEmployeeRole, intEmployeeTableKey FROM TStaff WHERE strEmployeeLoginID = @LoginID AND strEmployeePassword = @Password"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@LoginID", txtLoginID.Text.Trim())
            command.Parameters.AddWithValue("@Password", txtPassword.Text)

            Using reader As SQLiteDataReader = command.ExecuteReader()

                If reader.HasRows Then

                    reader.Read()
                    strRole = reader.GetString(0)
                    intEmployeeTableKey = reader.GetInt32(1)

                Else

                    MessageBox.Show("ID and/or Password are not Valid")
                    Return

                End If

            End Using

        End Using

        If strRole = "Admin" Then

            Dim frm As New frmAdminMain
            frm.ShowDialog()

        ElseIf strRole = "Pilot" Then

            Dim frm As New frmPilotMain(intEmployeeTableKey)
            frm.ShowDialog()

        ElseIf strRole = "Attendant" Then

            Dim frm As New frmAttendantMain(intEmployeeTableKey)
            frm.ShowDialog()

        Else

            MessageBox.Show("Employee role is not supported.")

        End If

    End Sub
End Class