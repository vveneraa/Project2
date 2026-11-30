Imports System.Data.SQLite
Public Class frmStatistics

    Private Sub frmStatistics_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Using conn As New SQLiteConnection("Data Source=..\..\..\flyme2themoon.db")

            conn.Open()

            Dim strCustomerQuery As String = "SELECT COUNT(*) FROM TPassengers"

            Using command As New SQLiteCommand(strCustomerQuery, conn)

                lblTotalCustomers.Text = "Total Customers: " & command.ExecuteScalar().ToString()

            End Using

            Dim strFlightQuery As String = "SELECT COUNT(*) FROM TFlightPassengers"

            Using command As New SQLiteCommand(strFlightQuery, conn)

                lblTotalFlights.Text = "Total Customer Flights: " & command.ExecuteScalar().ToString()

            End Using

            Dim strAverageQuery As String = "SELECT AVG(TotalMiles) FROM " &
                "(SELECT COALESCE(SUM(F.intMilesFlown), 0) AS TotalMiles " &
                "FROM TPassengers P " &
                "LEFT JOIN TFlightPassengers FP ON P.intPassengerID = FP.intPassengerID " &
                "LEFT JOIN TFlights F ON FP.intFlightID = F.intFlightID " &
                "GROUP BY P.intPassengerID)"

            Using command As New SQLiteCommand(strAverageQuery, conn)

                Dim result As Object = command.ExecuteScalar()
                Dim dblAverageMiles As Double = 0

                If Not IsDBNull(result) Then

                    dblAverageMiles = Convert.ToDouble(result)

                End If

                lblAverageMiles.Text = "Average Customer Miles: " & dblAverageMiles.ToString("F2")

            End Using

            Dim strPilotQuery As String = "SELECT P.strFirstName, P.strLastName, " &
                "SUM(F.intMilesFlown) AS TotalMiles " &
                "FROM TPilots P " &
                "LEFT JOIN TPilotFlights PF ON P.intPilotID = PF.intPilotID " &
                "LEFT JOIN TFlights F ON PF.intFlightID = F.intFlightID " &
                "GROUP BY P.intPilotID, P.strFirstName, P.strLastName"

            Using command As New SQLiteCommand(strPilotQuery, conn)

                Using reader As SQLiteDataReader = command.ExecuteReader()

                    While reader.Read()

                        Dim intMilesFlown As Integer = 0

                        If Not reader.IsDBNull(2) Then

                            intMilesFlown = Convert.ToInt32(reader("TotalMiles"))

                        End If

                        lstPilots.Items.Add(reader("strFirstName").ToString() &
                            " " & reader("strLastName").ToString() &
                            " - " & intMilesFlown.ToString() & " miles")

                    End While

                End Using

            End Using

            Dim strAttendantQuery As String = "SELECT A.strFirstName, A.strLastName, " &
                "SUM(F.intMilesFlown) AS TotalMiles " &
                "FROM TAttendants A " &
                "LEFT JOIN TAttendantFlights AF ON A.intAttendantID = AF.intAttendantID " &
                "LEFT JOIN TFlights F ON AF.intFlightID = F.intFlightID " &
                "GROUP BY A.intAttendantID, A.strFirstName, A.strLastName"

            Using command As New SQLiteCommand(strAttendantQuery, conn)

                Using reader As SQLiteDataReader = command.ExecuteReader()

                    While reader.Read()

                        Dim intMilesFlown As Integer = 0

                        If Not reader.IsDBNull(2) Then

                            intMilesFlown = Convert.ToInt32(reader("TotalMiles"))

                        End If

                        lstAttendants.Items.Add(reader("strFirstName").ToString() &
                            " " & reader("strLastName").ToString() &
                            " - " & intMilesFlown.ToString() & " miles")

                    End While

                End Using

            End Using

        End Using

    End Sub
End Class