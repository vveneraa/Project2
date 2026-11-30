Public Class frmCustomerMain
    Dim intPassengerID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)

        InitializeComponent()
        intPassengerID = intReceivedValue

    End Sub

    Private Sub btnUpdateProfile_Click(sender As Object, e As EventArgs) Handles btnUpdateProfile.Click

        Dim frm As New frmCustomerUpdate(intPassengerID)
        frm.ShowDialog()

    End Sub

    Private Sub btnAddFlight_Click(sender As Object, e As EventArgs) Handles btnAddFlight.Click

        Dim frm As New frmCustomerAddFlight(intPassengerID)
        frm.ShowDialog()

    End Sub

    Private Sub btnShowFlights_Click(sender As Object, e As EventArgs) Handles btnShowFlights.Click

        Dim frm As New frmCustomerShowFlights(intPassengerID)
        frm.ShowDialog()

    End Sub
End Class