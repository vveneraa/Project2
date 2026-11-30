Imports System.Data.SQLite
Public Class frmCustomerAdd

    Private Sub frmCustomerAdd_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Using conn As New SQLiteConnection("Data Source=..\..\..\flyme2themoon.db")

            conn.Open()

            Dim strQuery As String = "SELECT intStateID, strState FROM TStates"

            Using command As New SQLiteCommand(strQuery, conn)

                Dim adapter As New SQLiteDataAdapter(command)
                Dim dataTable As New DataTable()

                adapter.Fill(dataTable)

                cboStates.DataSource = dataTable
                cboStates.DisplayMember = "strState"
                cboStates.ValueMember = "intStateID"
                cboStates.SelectedIndex = -1

            End Using

        End Using
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If txtFirstName.Text.Trim() = "" OrElse
            txtLastName.Text.Trim() = "" OrElse
            txtAddress.Text.Trim() = "" OrElse
            txtCity.Text.Trim() = "" OrElse
            cboStates.SelectedIndex = -1 OrElse
            txtZip.Text.Trim() = "" OrElse
            txtPhoneNumber.Text.Trim() = "" OrElse
            txtEmail.Text.Trim() = "" Then

            MessageBox.Show("Please fill in all fields.")
            Return

        End If

        Try

            Using conn As New SQLiteConnection("Data Source=..\..\..\flyme2themoon.db")

                conn.Open()

                Dim strKeyQuery As String = "SELECT COALESCE(MAX(intPassengerID), 0) + 1 FROM TPassengers"
                Dim intNextPrimaryKey As Integer

                Using command As New SQLiteCommand(strKeyQuery, conn)

                    intNextPrimaryKey = Convert.ToInt32(command.ExecuteScalar())

                End Using

                Dim strInsertQuery As String = "INSERT INTO TPassengers " &
                    "(intPassengerID, strFirstName, strLastName, strAddress, strCity, intStateID, strZip, strPhoneNumber, strEmail) " &
                    "VALUES (@id, @first, @last, @address, @city, @state, @zip, @phone, @email)"

                Using command As New SQLiteCommand(strInsertQuery, conn)

                    command.Parameters.AddWithValue("@id", intNextPrimaryKey)
                    command.Parameters.AddWithValue("@first", txtFirstName.Text.Trim())
                    command.Parameters.AddWithValue("@last", txtLastName.Text.Trim())
                    command.Parameters.AddWithValue("@address", txtAddress.Text.Trim())
                    command.Parameters.AddWithValue("@city", txtCity.Text.Trim())
                    command.Parameters.AddWithValue("@state", CInt(cboStates.SelectedValue))
                    command.Parameters.AddWithValue("@zip", txtZip.Text.Trim())
                    command.Parameters.AddWithValue("@phone", txtPhoneNumber.Text.Trim())
                    command.Parameters.AddWithValue("@email", txtEmail.Text.Trim())

                    command.ExecuteNonQuery()

                End Using

            End Using

            MessageBox.Show("Customer added successfully!")
            Me.Close()

        Catch ex As Exception

            MessageBox.Show("Could not add customer: " & ex.Message)

        End Try

    End Sub
End Class