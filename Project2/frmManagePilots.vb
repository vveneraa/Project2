Public Class frmManagePilots
    Private Sub btnAddPilot_Click(sender As Object, e As EventArgs) Handles btnAddPilot.Click

        Dim frm As New frmAddPilot()
        frm.ShowDialog()

    End Sub

    Private Sub btnAddPilotFlight_Click(sender As Object, e As EventArgs) Handles btnAddPilotFlight.Click

        Dim frm As New frmAddPilotFlight()
        frm.ShowDialog()

    End Sub
End Class