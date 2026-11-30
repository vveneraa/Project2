Imports System.Data.SQLite
Public Class frmCustomerAddFlight
    Dim intPassengerID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)

        InitializeComponent()
        intPassengerID = intReceivedValue
    End Sub

    Private Sub frmCustomerAddFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Using conn As New SQLiteConnection("Data Source=..\..\..\flyme2themoon.db")

            conn.Open()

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

        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If cboFlights.SelectedIndex = -1 OrElse txtSeat.Text.Trim() = "" Then

            MessageBox.Show("Please select a flight and enter a seat.")
            Return

        End If

        Try

            Using conn As New SQLiteConnection("Data Source=..\..\..\flyme2themoon.db")

                conn.Open()

                Dim strQuery As String = "INSERT INTO TFlightPassengers " &
                    "(intFlightID, intPassengerID, strSeat) " &
                    "VALUES (@flight, @passenger, @seat)"

                Using command As New SQLiteCommand(strQuery, conn)

                    command.Parameters.AddWithValue("@flight", CInt(cboFlights.SelectedValue))
                    command.Parameters.AddWithValue("@passenger", intPassengerID)
                    command.Parameters.AddWithValue("@seat", txtSeat.Text.Trim())

                    command.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Flight added successfully!")
            Me.Close()

        Catch ex As Exception

            MessageBox.Show(ex.Message)

        End Try

    End Sub
End Class