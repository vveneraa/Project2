Imports System.Data.SQLite
Public Class frmPilotSelect

    Private Sub frmPilotSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoadPilots()
    End Sub

    Private Sub LoadPilots()

        Using conn As New SQLiteConnection("Data Source=..\..\..\flyme2themoon.db")

            conn.Open()

            Dim strQuery As String = "SELECT intPilotID, strFirstName || ' ' || strLastName AS strFullName FROM TPilots"

            Using command As New SQLiteCommand(strQuery, conn)

                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)

                cboPilots.DataSource = dataTable
                cboPilots.DisplayMember = "strFullName"
                cboPilots.ValueMember = "intPilotID"
                cboPilots.SelectedIndex = -1

            End Using

        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If cboPilots.SelectedIndex = -1 Then
            MessageBox.Show("Please select a pilot.")
            Return
        End If

        Dim intPilotID As Integer = CInt(cboPilots.SelectedValue)

        Dim frm As New frmPilotMain(intPilotID)
        frm.ShowDialog()

        LoadPilots()

    End Sub
End Class