Public Class frmPilotMain
    Dim intPilotID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)

        InitializeComponent()
        intPilotID = intReceivedValue
    End Sub

    Private Sub btnUpdateProfile_Click(sender As Object, e As EventArgs) Handles btnUpdateProfile.Click

        Dim frm As New frmPilotUpdate(intPilotID)
        frm.ShowDialog()
    End Sub

    Private Sub btnShowFlights_Click(sender As Object, e As EventArgs) Handles btnShowFlights.Click

        Dim frm As New frmPilotShowFlights(intPilotID)
        frm.ShowDialog()

    End Sub
End Class