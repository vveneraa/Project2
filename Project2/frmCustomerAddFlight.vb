Imports System.Data.SQLite
Public Class frmCustomerAddFlight

    Dim intPassengerID As Integer
    Dim decReservedCost As Decimal
    Dim decDesignatedCost As Decimal
    Dim blnLoaded As Boolean = False

    Public Sub New(ByVal intReceivedValue As Integer)

        InitializeComponent()
        intPassengerID = intReceivedValue

    End Sub

    Private Sub frmCustomerAddFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim strQuery As String = "SELECT intFlightID, strFlightNumber || ' - ' || dtmFlightDate AS strFlight FROM TFlights"

        Using command As New SQLiteCommand(strQuery, conn)

            Dim adapter As New SQLiteDataAdapter(command)
            Dim dataTable As New DataTable()

            adapter.Fill(dataTable)

            cboFlights.DataSource = dataTable
            cboFlights.DisplayMember = "strFlight"
            cboFlights.ValueMember = "intFlightID"
            cboFlights.SelectedIndex = -1

        End Using

        radReservedSeat.Checked = False
        radDesignatedSeat.Checked = False

        txtSeat.Enabled = False

        blnLoaded = True

    End Sub

    Private Function IsLongFlight() As Boolean

        Dim strQuery As String = "SELECT intMilesFlown > 750 FROM TFlights WHERE intFlightID = @flight"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))

            Return Convert.ToBoolean(command.ExecuteScalar())

        End Using

    End Function

    Private Function HasMoreThanEightPassengers() As Boolean

        Dim strQuery As String = "SELECT COUNT(*) > 8 FROM TFlightPassengers " &
            "WHERE intFlightID = @flight AND strSeat <> 'Check In'"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))

            Return Convert.ToBoolean(command.ExecuteScalar())

        End Using
    End Function

    Private Function HasLessThanFourPassengers() As Boolean

        Dim strQuery As String = "SELECT COUNT(*) < 4 FROM TFlightPassengers " &
            "WHERE intFlightID = @flight AND strSeat <> 'Check In'"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))

            Return Convert.ToBoolean(command.ExecuteScalar())

        End Using
    End Function

    Private Function IsAirbusA350() As Boolean

        Dim strQuery As String = "SELECT COUNT(*) > 0 FROM TFlights " &
            "INNER JOIN TPlanes ON TFlights.intPlaneID = TPlanes.intPlaneID " &
            "INNER JOIN TPlaneTypes ON TPlanes.intPlaneTypeID = TPlaneTypes.intPlaneTypeID " &
            "WHERE TFlights.intFlightID = @flight AND TPlaneTypes.strPlaneType = 'Airbus A350'"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))

            Return Convert.ToBoolean(command.ExecuteScalar())

        End Using
    End Function

    Private Function IsBoeing747() As Boolean

        Dim strQuery As String = "SELECT COUNT(*) > 0 FROM TFlights " &
            "INNER JOIN TPlanes ON TFlights.intPlaneID = TPlanes.intPlaneID " &
            "INNER JOIN TPlaneTypes ON TPlanes.intPlaneTypeID = TPlaneTypes.intPlaneTypeID " &
            "WHERE TFlights.intFlightID = @flight AND TPlaneTypes.strPlaneType = 'Boeing 747-8'"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))

            Return Convert.ToBoolean(command.ExecuteScalar())

        End Using
    End Function

    Private Function IsMiamiFlight() As Boolean

        Dim strQuery As String = "SELECT COUNT(*) > 0 FROM TFlights " &
            "INNER JOIN TAirports ON TFlights.intToAirportID = TAirports.intAirportID " &
            "WHERE TFlights.intFlightID = @flight AND TAirports.strAirportCode = 'MIA'"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))

            Return Convert.ToBoolean(command.ExecuteScalar())

        End Using
    End Function

    Private Function HasTenPreviousFlights() As Boolean

        Dim strQuery As String = "SELECT COUNT(DISTINCT intFlightID) >= 10 FROM TFlightPassengers " &
            "WHERE intPassengerID = @passenger AND intFlightID <> @flight"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@passenger", intPassengerID)
            command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))

            Return Convert.ToBoolean(command.ExecuteScalar())

        End Using
    End Function

    Private Function HasFivePreviousFlights() As Boolean

        Dim strQuery As String = "SELECT COUNT(DISTINCT intFlightID) >= 5 FROM TFlightPassengers " &
            "WHERE intPassengerID = @passenger AND intFlightID <> @flight"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@passenger", intPassengerID)
            command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))

            Return Convert.ToBoolean(command.ExecuteScalar())

        End Using
    End Function

    Private Sub ComputePrice()

        If cboFlights.SelectedIndex = -1 Then
            Return
        End If

        Dim decBaseCost As Decimal = 250D

        If IsLongFlight() Then
            decBaseCost += 50D
        End If

        If HasMoreThanEightPassengers() Then
            decBaseCost += 100D
        End If

        If HasLessThanFourPassengers() Then
            decBaseCost -= 50D
        End If

        If IsAirbusA350() Then
            decBaseCost += 35D
        End If

        If IsBoeing747() Then
            decBaseCost -= 25D
        End If

        If IsMiamiFlight() Then
            decBaseCost += 15D
        End If

        decDesignatedCost = decBaseCost
        decReservedCost = decBaseCost + 125D

        If nudAge.Value >= 65 Then

            decReservedCost *= 0.8D
            decDesignatedCost *= 0.8D

        ElseIf nudAge.Value <= 5 Then

            decReservedCost *= 0.35D
            decDesignatedCost *= 0.35D

        End If

        If HasTenPreviousFlights() Then

            decReservedCost *= 0.8D
            decDesignatedCost *= 0.8D

        ElseIf HasFivePreviousFlights() Then

            decReservedCost *= 0.9D
            decDesignatedCost *= 0.9D

        End If

        decReservedCost = Math.Round(decReservedCost, 2)
        decDesignatedCost = Math.Round(decDesignatedCost, 2)

        radReservedSeat.Text = "Reserved Seat - " & decReservedCost.ToString("C2")
        radDesignatedSeat.Text = "Designated Seat at Check In - " & decDesignatedCost.ToString("C2")

    End Sub

    Private Sub cboFlights_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboFlights.SelectedIndexChanged

        If blnLoaded Then
            ComputePrice()
        End If

    End Sub

    Private Sub nudAge_ValueChanged(sender As Object, e As EventArgs) Handles nudAge.ValueChanged

        If blnLoaded Then
            ComputePrice()
        End If

    End Sub

    Private Sub radReservedSeat_CheckedChanged(sender As Object, e As EventArgs) Handles radReservedSeat.CheckedChanged

        txtSeat.Enabled = radReservedSeat.Checked

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If cboFlights.SelectedIndex = -1 Then

            MessageBox.Show("Please select a flight.")
            Return

        End If

        If Not radReservedSeat.Checked AndAlso Not radDesignatedSeat.Checked Then

            MessageBox.Show("Please select a seat option.")
            Return

        End If

        If radReservedSeat.Checked AndAlso
            (txtSeat.Text.Trim() = "" OrElse txtSeat.Text.Trim().ToUpper() = "CHECK IN") Then

            MessageBox.Show("Please enter a seat number.")
            Return

        End If

        Try

            ComputePrice()

            Dim strSeat As String
            Dim decFlightCost As Decimal

            If radReservedSeat.Checked Then

                strSeat = txtSeat.Text.Trim().ToUpper()
                decFlightCost = decReservedCost

            Else

                strSeat = "Check In"
                decFlightCost = decDesignatedCost

            End If

            Dim strQuery As String = "INSERT INTO TFlightPassengers " &
                "(intFlightID, intPassengerID, strSeat, dblFlightCost) " &
                "VALUES (@flight, @passenger, @seat, @cost)"

            Using command As New SQLiteCommand(strQuery, conn)

                command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))
                command.Parameters.AddWithValue("@passenger", intPassengerID)
                command.Parameters.AddWithValue("@seat", strSeat)
                command.Parameters.AddWithValue("@cost", CDbl(decFlightCost))

                command.ExecuteNonQuery()

            End Using

            MessageBox.Show("Flight added successfully! Total cost: " & decFlightCost.ToString("C2"))
            Me.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
End Class