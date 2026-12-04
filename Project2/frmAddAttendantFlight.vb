Imports System.Data.SQLite
Public Class frmAddAttendantFlight
    Private Sub frmAddAttendantFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Using conn As New SQLiteConnection(connectionString)

            conn.Open()

            Dim strAttendantQuery As String = "SELECT intAttendantID, strFirstName || ' ' || strLastName AS strFullName FROM TAttendants"

            Using command As New SQLiteCommand(strAttendantQuery, conn)

                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)

                cboAttendants.DataSource = dataTable
                cboAttendants.DisplayMember = "strFullName"
                cboAttendants.ValueMember = "intAttendantID"
                cboAttendants.SelectedIndex = -1

            End Using

            Dim strFlightQuery As String = "SELECT intFlightID, strFlightNumber || ' - ' || dtmFlightDate AS strFlight FROM TFlights"

            Using command As New SQLiteCommand(strFlightQuery, conn)

                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)

                cboFlights.DataSource = dataTable
                cboFlights.DisplayMember = "strFlight"
                cboFlights.ValueMember = "intFlightID"
                cboFlights.SelectedIndex = -1

            End Using

        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        If cboAttendants.SelectedIndex = -1 OrElse cboFlights.SelectedIndex = -1 Then

            MessageBox.Show("Please select an attendant and a flight.")
            Return

        End If

        Try

            Using conn As New SQLiteConnection(connectionString)

                conn.Open()

                Dim strQuery As String = "INSERT INTO TAttendantFlights " &
                    "(intAttendantID, intFlightID) VALUES (@attendant, @flight)"

                Using command As New SQLiteCommand(strQuery, conn)

                    command.Parameters.AddWithValue("@attendant", CInt(cboAttendants.SelectedValue))
                    command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))

                    command.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Attendant added to flight successfully!")
            Me.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
End Class
'