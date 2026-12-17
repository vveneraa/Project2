Imports System.Data.SQLite
Public Class frmAddFlight

    Private Sub frmAddFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim strAirportQuery As String = "SELECT intAirportID, strAirportCode || ' - ' || strAirportCity AS strAirport FROM TAirports"

        Using command As New SQLiteCommand(strAirportQuery, conn)

            Dim adapter As New SQLiteDataAdapter(command)
            Dim dataTable As New DataTable()

            adapter.Fill(dataTable)

            cboFromAirport.DataSource = dataTable
            cboFromAirport.DisplayMember = "strAirport"
            cboFromAirport.ValueMember = "intAirportID"
            cboFromAirport.SelectedIndex = -1

            cboToAirport.DataSource = dataTable.Copy()
            cboToAirport.DisplayMember = "strAirport"
            cboToAirport.ValueMember = "intAirportID"
            cboToAirport.SelectedIndex = -1

        End Using

        Dim strPlaneQuery As String = "SELECT TPlanes.intPlaneID, " &
            "TPlanes.strPlaneNumber || ' - ' || TPlaneTypes.strPlaneType AS strPlane " &
            "FROM TPlanes INNER JOIN TPlaneTypes " &
            "ON TPlanes.intPlaneTypeID = TPlaneTypes.intPlaneTypeID"

        Using command As New SQLiteCommand(strPlaneQuery, conn)

            Dim adapter As New SQLiteDataAdapter(command)
            Dim dataTable As New DataTable()

            adapter.Fill(dataTable)

            cboPlanes.DataSource = dataTable
            cboPlanes.DisplayMember = "strPlane"
            cboPlanes.ValueMember = "intPlaneID"
            cboPlanes.SelectedIndex = -1

        End Using

        dtpFlightDate.Format = DateTimePickerFormat.Short
        dtpFlightDate.MinDate = Date.Today

        dtpDeparture.Format = DateTimePickerFormat.Time
        dtpDeparture.ShowUpDown = True

        dtpLanding.Format = DateTimePickerFormat.Time
        dtpLanding.ShowUpDown = True

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If txtFlightNumber.Text.Trim() = "" OrElse
            txtMiles.Text.Trim() = "" OrElse
            cboFromAirport.SelectedIndex = -1 OrElse
            cboToAirport.SelectedIndex = -1 OrElse
            cboPlanes.SelectedIndex = -1 Then

            MessageBox.Show("Please fill in all fields.")
            Return

        End If

        Dim intMiles As Integer

        If Not Integer.TryParse(txtMiles.Text.Trim(), intMiles) OrElse intMiles <= 0 Then

            MessageBox.Show("Please enter a valid number of miles.")
            Return

        End If

        If CInt(cboFromAirport.SelectedValue) = CInt(cboToAirport.SelectedValue) Then

            MessageBox.Show("Departure and destination airports cannot be the same.")
            Return

        End If

        If dtpLanding.Value.TimeOfDay <= dtpDeparture.Value.TimeOfDay Then

            MessageBox.Show("Landing time must be after departure time.")
            Return

        End If

        Try

            Dim strQuery As String = "INSERT INTO TFlights " &
                "(strFlightNumber, dtmFlightDate, dtmTimeOfDeparture, " &
                "dtmTimeOfLanding, intFromAirportID, intToAirportID, " &
                "intMilesFlown, intPlaneID) " &
                "VALUES (@number, @date, @departure, @landing, " &
                "@from, @to, @miles, @plane)"

            Using command As New SQLiteCommand(strQuery, conn)

                command.Parameters.AddWithValue("@number", txtFlightNumber.Text.Trim())
                command.Parameters.AddWithValue("@date", dtpFlightDate.Value.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture))
                command.Parameters.AddWithValue("@departure", dtpDeparture.Value.ToString("HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture))
                command.Parameters.AddWithValue("@landing", dtpLanding.Value.ToString("HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture))
                command.Parameters.AddWithValue("@from", CInt(cboFromAirport.SelectedValue))
                command.Parameters.AddWithValue("@to", CInt(cboToAirport.SelectedValue))
                command.Parameters.AddWithValue("@miles", intMiles)
                command.Parameters.AddWithValue("@plane", CInt(cboPlanes.SelectedValue))

                command.ExecuteNonQuery()

            End Using

            MessageBox.Show("Flight created successfully!")
            Me.Close()

        Catch ex As Exception

            MessageBox.Show("Could not create flight: " & ex.Message)

        End Try

    End Sub
End Class