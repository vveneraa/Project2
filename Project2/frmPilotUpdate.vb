Imports System.Data.SQLite
Public Class frmPilotUpdate

    Dim intPilotID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)

        InitializeComponent()
        intPilotID = intReceivedValue

    End Sub

    Private Sub frmPilotUpdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim strRoleQuery As String = "SELECT intPilotRoleID, strPilotRole FROM TPilotRoles"

        Using command As New SQLiteCommand(strRoleQuery, conn)

            Dim adapter As New SQLiteDataAdapter(command)
            Dim dataTable As New DataTable()

            adapter.Fill(dataTable)

            cboPilotRoles.DataSource = dataTable
            cboPilotRoles.DisplayMember = "strPilotRole"
            cboPilotRoles.ValueMember = "intPilotRoleID"

        End Using

        Dim strQuery As String = "SELECT * FROM TPilots WHERE intPilotID = @id"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@id", intPilotID)

            Using reader As SQLiteDataReader = command.ExecuteReader()

                If reader.Read() Then

                    txtFirstName.Text = reader("strFirstName").ToString()
                    txtLastName.Text = reader("strLastName").ToString()
                    txtEmployeeID.Text = reader("strEmployeeID").ToString()
                    txtDateOfHire.Text = reader("dtmDateOfHire").ToString()
                    txtDateOfTermination.Text = reader("dtmDateOfTermination").ToString()
                    txtDateOfLicense.Text = reader("dtmDateOfLicense").ToString()
                    cboPilotRoles.SelectedValue = reader("intPilotRoleID")

                Else

                    MessageBox.Show("Pilot not found.")
                    Me.Close()
                    Return

                End If

            End Using

        End Using

        Dim strStaffQuery As String = "SELECT strEmployeeLoginID, strEmployeePassword FROM TStaff " &
            "WHERE strEmployeeRole = 'Pilot' AND intEmployeeTableKey = @id"

        Using command As New SQLiteCommand(strStaffQuery, conn)

            command.Parameters.AddWithValue("@id", intPilotID)

            Using reader As SQLiteDataReader = command.ExecuteReader()

                If reader.Read() Then

                    txtLoginID.Text = reader("strEmployeeLoginID").ToString()
                    txtPassword.Text = reader("strEmployeePassword").ToString()

                Else

                    MessageBox.Show("Pilot login account not found.")
                    Me.Close()
                    Return

                End If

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
            cboPilotRoles.SelectedIndex = -1 OrElse
            txtLoginID.Text.Trim() = "" OrElse
            txtPassword.Text.Trim() = "" Then

            MessageBox.Show("Please fill in all fields.")
            Return

        End If

        Try

            Dim strCheckQuery As String = "SELECT COUNT(*) FROM TStaff " &
                "WHERE strEmployeeLoginID = @login " &
                "AND NOT (strEmployeeRole = 'Pilot' AND intEmployeeTableKey = @id)"

            Using command As New SQLiteCommand(strCheckQuery, conn)

                command.Parameters.AddWithValue("@login", txtLoginID.Text.Trim())
                command.Parameters.AddWithValue("@id", intPilotID)

                If Convert.ToInt32(command.ExecuteScalar()) > 0 Then

                    MessageBox.Show("Login ID already exists.")
                    Return

                End If

            End Using

            Using transaction As SQLiteTransaction = conn.BeginTransaction()

                Dim strQuery As String = "UPDATE TPilots SET " &
                    "strFirstName = @first, strLastName = @last, " &
                    "strEmployeeID = @employee, dtmDateOfHire = @hire, " &
                    "dtmDateOfTermination = @termination, " &
                    "dtmDateOfLicense = @license, intPilotRoleID = @role " &
                    "WHERE intPilotID = @id"

                Using command As New SQLiteCommand(strQuery, conn, transaction)

                    command.Parameters.AddWithValue("@first", txtFirstName.Text.Trim())
                    command.Parameters.AddWithValue("@last", txtLastName.Text.Trim())
                    command.Parameters.AddWithValue("@employee", txtEmployeeID.Text.Trim())
                    command.Parameters.AddWithValue("@hire", txtDateOfHire.Text.Trim())
                    command.Parameters.AddWithValue("@termination", txtDateOfTermination.Text.Trim())
                    command.Parameters.AddWithValue("@license", txtDateOfLicense.Text.Trim())
                    command.Parameters.AddWithValue("@role", CInt(cboPilotRoles.SelectedValue))
                    command.Parameters.AddWithValue("@id", intPilotID)

                    command.ExecuteNonQuery()

                End Using

                Dim strStaffQuery As String = "UPDATE TStaff SET " &
                    "strEmployeeLoginID = @login, strEmployeePassword = @password " &
                    "WHERE strEmployeeRole = 'Pilot' AND intEmployeeTableKey = @id"

                Using command As New SQLiteCommand(strStaffQuery, conn, transaction)

                    command.Parameters.AddWithValue("@login", txtLoginID.Text.Trim())
                    command.Parameters.AddWithValue("@password", txtPassword.Text)
                    command.Parameters.AddWithValue("@id", intPilotID)

                    If command.ExecuteNonQuery() <> 1 Then

                        Throw New Exception("Could not update pilot login account.")

                    End If

                End Using

                transaction.Commit()

            End Using

            MessageBox.Show("Pilot updated successfully!")
            Me.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
End Class