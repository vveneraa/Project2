Imports System.Data.SQLite
Public Class frmAttendantShowFlights

    Dim intAttendantID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)

        InitializeComponent()
        intAttendantID = intReceivedValue
    End Sub

    Private Sub frmAttendantShowFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Using conn As New SQLiteConnection("Data Source=..\..\..\flyme2themoon.db")

            conn.Open()

            Dim strQuery As String = "SELECT F.strFlightNumber, F.dtmFlightDate, " &
                "F.dtmTimeOfDeparture, F.dtmTimeOfLanding, " &
                "A1.strAirportCode AS strFrom, A2.strAirportCode AS strTo, " &
                "F.intMilesFlown, P.strPlaneNumber " &
                "FROM TAttendantFlights AF " &
                "INNER JOIN TFlights F ON AF.intFlightID = F.intFlightID " &
                "INNER JOIN TAirports A1 ON F.intFromAirportID = A1.intAirportID " &
                "INNER JOIN TAirports A2 ON F.intToAirportID = A2.intAirportID " &
                "INNER JOIN TPlanes P ON F.intPlaneID = P.intPlaneID " &
                "WHERE AF.intAttendantID = @id"

            Using command As New SQLiteCommand(strQuery, conn)

                command.Parameters.AddWithValue("@id", intAttendantID)

                Using reader As SQLiteDataReader = command.ExecuteReader()

                    While reader.Read()

                        lstFlights.Items.Add("Flight: " & reader("strFlightNumber").ToString() &
                            " | Date: " & reader("dtmFlightDate").ToString() &
                            " | From: " & reader("strFrom").ToString() &
                            " | To: " & reader("strTo").ToString() &
                            " | Departure: " & reader("dtmTimeOfDeparture").ToString() &
                            " | Arrival: " & reader("dtmTimeOfLanding").ToString() &
                            " | Plane: " & reader("strPlaneNumber").ToString() &
                            " | Miles: " & reader("intMilesFlown").ToString())

                    End While

                End Using

            End Using

            Dim strMilesQuery As String = "SELECT SUM(F.intMilesFlown) " &
                "FROM TAttendantFlights AF " &
                "INNER JOIN TFlights F ON AF.intFlightID = F.intFlightID " &
                "WHERE AF.intAttendantID = @id"

            Using command As New SQLiteCommand(strMilesQuery, conn)

                command.Parameters.AddWithValue("@id", intAttendantID)

                Dim result As Object = command.ExecuteScalar()
                Dim intMilesFlown As Integer = 0

                If Not IsDBNull(result) Then

                    intMilesFlown = Convert.ToInt32(result)

                End If

                lblTotalMiles.Text = "Total Miles: " & intMilesFlown.ToString()

            End Using

        End Using

    End Sub
End Class