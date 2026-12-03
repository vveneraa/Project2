Imports System.Data.SQLite
Public Class frmAddPilot
    Private Sub frmAddPilot_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Using conn As New SQLiteConnection(connectionString)

            conn.Open()

            Dim strQuery As String = "SELECT intPilotRoleID, strPilotRole FROM TPilotRoles"

            Using command As New SQLiteCommand(strQuery, conn)

                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)

                cboPilotRoles.DataSource = dataTable
                cboPilotRoles.DisplayMember = "strPilotRole"
                cboPilotRoles.ValueMember = "intPilotRoleID"
                cboPilotRoles.SelectedIndex = -1

            End Using

        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If txtFirstName.Text.Trim() = "" OrElse
            txtLastName.Text.Trim() = "" OrElse
            txtEmployeeID.Text.Trim() = "" OrElse
            txtDateOfHire.Text.Trim() = "" OrElse
            txtDateOfTermination.Text.Trim() = "" OrElse
            txtDateOfLicense.Text.Trim() = "" OrElse
            cboPilotRoles.SelectedIndex = -1 Then

            MessageBox.Show("Please fill in all fields.")
            Return

        End If

        Try

            Using conn As New SQLiteConnection(connectionString)

                conn.Open()

                Dim strQuery As String = "INSERT INTO TPilots " &
                    "(strFirstName, strLastName, strEmployeeID, dtmDateOfHire, " &
                    "dtmDateOfTermination, dtmDateOfLicense, intPilotRoleID) " &
                    "VALUES (@first, @last, @employee, @hire, @termination, @license, @role)"

                Using command As New SQLiteCommand(strQuery, conn)

                    command.Parameters.AddWithValue("@first", txtFirstName.Text.Trim())
                    command.Parameters.AddWithValue("@last", txtLastName.Text.Trim())
                    command.Parameters.AddWithValue("@employee", txtEmployeeID.Text.Trim())
                    command.Parameters.AddWithValue("@hire", txtDateOfHire.Text.Trim())
                    command.Parameters.AddWithValue("@termination", txtDateOfTermination.Text.Trim())
                    command.Parameters.AddWithValue("@license", txtDateOfLicense.Text.Trim())
                    command.Parameters.AddWithValue("@role", CInt(cboPilotRoles.SelectedValue))

                    command.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Pilot added successfully!")
            Me.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
End Class