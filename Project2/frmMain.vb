Public Class frmMain
    Private Sub btnCustomer_Click(sender As Object, e As EventArgs) Handles btnCustomer.Click

        Dim frm As New frmCustomerSelect()
        frm.ShowDialog()

    End Sub

    Private Sub btnPilots_Click(sender As Object, e As EventArgs) Handles btnPilots.Click

        Dim frm As New frmPilotSelect()
        frm.ShowDialog()

    End Sub

    Private Sub btnAttendants_Click(sender As Object, e As EventArgs) Handles btnAttendants.Click

        Dim frm As New frmAttendantSelect()
        frm.ShowDialog()

    End Sub

    Private Sub btnStatistics_Click(sender As Object, e As EventArgs) Handles btnStatistics.Click

        Dim frm As New frmStatistics()
        frm.ShowDialog()

    End Sub

    Private Sub btnAdministration_Click(sender As Object, e As EventArgs) Handles btnAdministration.Click

        Dim frm As New frmAdminMain()
        frm.ShowDialog()

    End Sub

    Private Sub frmMain_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        OpenDatabaseConnection()

    End Sub

    Private Sub frmMain_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing

        CloseDatabaseConnection()

    End Sub
End Class