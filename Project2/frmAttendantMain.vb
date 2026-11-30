Public Class frmAttendantMain
    Dim intAttendantID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)

        InitializeComponent()
        intAttendantID = intReceivedValue
    End Sub

    Private Sub btnUpdateProfile_Click(sender As Object, e As EventArgs) Handles btnUpdateProfile.Click

        Dim frm As New frmAttendantUpdate(intAttendantID)
        frm.ShowDialog()
    End Sub

    Private Sub btnShowFlights_Click(sender As Object, e As EventArgs) Handles btnShowFlights.Click

        Dim frm As New frmAttendantShowFlights(intAttendantID)
        frm.ShowDialog()

    End Sub
End Class