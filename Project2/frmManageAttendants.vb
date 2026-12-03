Public Class frmManageAttendants
    Private Sub btnAddAttendant_Click(sender As Object, e As EventArgs) Handles btnAddAttendant.Click

        Dim frm As New frmAddAttendant()
        frm.ShowDialog()

    End Sub

    Private Sub btnAddAttendantFlight_Click(sender As Object, e As EventArgs) Handles btnAddAttendantFlight.Click

        Dim frm As New frmAddAttendantFlight()
        frm.ShowDialog()

    End Sub
End Class