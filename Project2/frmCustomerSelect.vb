Imports System.Data.SQLite
Public Class frmCustomerSelect

    Private Sub frmCustomerSelect_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        LoadCustomers()
    End Sub

    Private Sub LoadCustomers()

        Using conn As New SQLiteConnection("Data Source=..\..\..\flyme2themoon.db")

            conn.Open()

            Dim strQuery As String = "SELECT intPassengerID, strFirstName || ' ' || strLastName AS strFullName FROM TPassengers"

            Using command As New SQLiteCommand(strQuery, conn)

                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)

                cboCustomers.DataSource = dataTable
                cboCustomers.DisplayMember = "strFullName"
                cboCustomers.ValueMember = "intPassengerID"
                cboCustomers.SelectedIndex = -1

            End Using

        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If cboCustomers.SelectedIndex = -1 Then
            MessageBox.Show("Please select a customer.")
            Return
        End If

        Dim intPassengerID As Integer = CInt(cboCustomers.SelectedValue)

        Dim frm As New frmCustomerMain(intPassengerID)
        frm.ShowDialog()

        LoadCustomers()
    End Sub

    Private Sub btnNewCustomer_Click(sender As Object, e As EventArgs) Handles btnNewCustomer.Click

        Dim frm As New frmCustomerAdd()
        frm.ShowDialog()

        LoadCustomers()

    End Sub
End Class