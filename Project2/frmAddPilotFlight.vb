Imports System.Data.SQLite
Public Class frmAddPilotFlight
    Private Sub frmAddPilotFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Using conn As New SQLiteConnection(connectionString)

            conn.Open()

            Dim strPilotQuery As String = "SELECT intPilotID, strFirstName || ' ' || strLastName AS strFullName FROM TPilots"

            Using command As New SQLiteCommand(strPilotQuery, conn)

                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)

                cboPilots.DataSource = dataTable
                cboPilots.DisplayMember = "strFullName"
                cboPilots.ValueMember = "intPilotID"
                cboPilots.SelectedIndex = -1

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
        If cboPilots.SelectedIndex = -1 OrElse cboFlights.SelectedIndex = -1 Then

            MessageBox.Show("Please select a pilot and a flight.")
            Return

        End If

        Try

            Using conn As New SQLiteConnection(connectionString)

                conn.Open()

                Dim strQuery As String = "INSERT INTO TPilotFlights " &
                    "(intPilotID, intFlightID) VALUES (@pilot, @flight)"

                Using command As New SQLiteCommand(strQuery, conn)

                    command.Parameters.AddWithValue("@pilot", CInt(cboPilots.SelectedValue))
                    command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))

                    command.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Pilot added to flight successfully!")
            Me.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
End Class