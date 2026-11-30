Imports System.Data.SQLite
Public Class frmAttendantSelect

    Private Sub frmAttendantSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoadAttendants()
    End Sub

    Private Sub LoadAttendants()

        Using conn As New SQLiteConnection("Data Source=..\..\..\flyme2themoon.db")

            conn.Open()

            Dim strQuery As String = "SELECT intAttendantID, strFirstName || ' ' || strLastName AS strFullName FROM TAttendants"

            Using command As New SQLiteCommand(strQuery, conn)

                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)

                cboAttendants.DataSource = dataTable
                cboAttendants.DisplayMember = "strFullName"
                cboAttendants.ValueMember = "intAttendantID"
                cboAttendants.SelectedIndex = -1

            End Using

        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If cboAttendants.SelectedIndex = -1 Then
            MessageBox.Show("Please select an attendant.")
            Return
        End If

        Dim intAttendantID As Integer = CInt(cboAttendants.SelectedValue)

        Dim frm As New frmAttendantMain(intAttendantID)
        frm.ShowDialog()

        LoadAttendants()

    End Sub
End Class