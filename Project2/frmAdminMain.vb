Public Class frmAdminMain
    Private Sub btnManagePilots_Click(sender As Object, e As EventArgs) Handles btnManagePilots.Click

        Dim frm As New frmManagePilots()
        frm.ShowDialog()

    End Sub

    Private Sub btnManageAttendants_Click(sender As Object, e As EventArgs) Handles btnManageAttendants.Click

        Dim frm As New frmManageAttendants()
        frm.ShowDialog()

    End Sub

    Private Sub btnStatistics_Click(sender As Object, e As EventArgs) Handles btnStatistics.Click

        Dim frm As New frmStatistics
        frm.ShowDialog()

    End Sub

    Private Sub btnCreateFlight_Click(sender As Object, e As EventArgs) Handles btnCreateFlight.Click

        Dim frm As New frmAddFlight
        frm.ShowDialog()

    End Sub
End Class