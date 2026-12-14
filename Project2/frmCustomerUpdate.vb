Imports System.Data.SQLite
Public Class frmCustomerUpdate

    Dim intPassengerID As Integer

    Public Sub New(ByVal intReceivedValue As Integer)

        InitializeComponent()
        intPassengerID = intReceivedValue

    End Sub

    Private Sub frmCustomerUpdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim strStateQuery As String = "SELECT intStateID, strState FROM TStates"

        Using command As New SQLiteCommand(strStateQuery, conn)

            Dim adapter As New SQLiteDataAdapter(command)
            Dim dataTable As New DataTable()

            adapter.Fill(dataTable)

            cboStates.DataSource = dataTable
            cboStates.DisplayMember = "strState"
            cboStates.ValueMember = "intStateID"

        End Using

        Dim strQuery As String = "SELECT * FROM TPassengers WHERE intPassengerID = @id"

        Using command As New SQLiteCommand(strQuery, conn)

            command.Parameters.AddWithValue("@id", intPassengerID)

            Using reader As SQLiteDataReader = command.ExecuteReader()

                If reader.Read() Then

                    txtFirstName.Text = reader("strFirstName").ToString()
                    txtLastName.Text = reader("strLastName").ToString()
                    txtAddress.Text = reader("strAddress").ToString()
                    txtCity.Text = reader("strCity").ToString()
                    cboStates.SelectedValue = reader("intStateID")
                    txtZip.Text = reader("strZip").ToString()
                    txtPhoneNumber.Text = reader("strPhoneNumber").ToString()
                    txtEmail.Text = reader("strEmail").ToString()
                    txtLoginID.Text = reader("strLoginID").ToString()
                    txtPassword.Text = reader("strPassword").ToString()

                Else

                    MessageBox.Show("Customer not found.")
                    Me.Close()

                End If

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
            txtEmail.Text.Trim() = "" OrElse
            txtLoginID.Text.Trim() = "" OrElse
            txtPassword.Text.Trim() = "" Then

            MessageBox.Show("Please fill in all fields.")
            Return

        End If

        Try

            Dim strCheckQuery As String = "SELECT COUNT(*) FROM TPassengers WHERE strLoginID = @login AND intPassengerID <> @id"

            Using command As New SQLiteCommand(strCheckQuery, conn)

                command.Parameters.AddWithValue("@login", txtLoginID.Text.Trim())
                command.Parameters.AddWithValue("@id", intPassengerID)

                If Convert.ToInt32(command.ExecuteScalar()) > 0 Then

                    MessageBox.Show("Login ID already exists.")
                    Return

                End If

            End Using

            Dim strQuery As String = "UPDATE TPassengers SET " &
                "strFirstName = @first, strLastName = @last, " &
                "strAddress = @address, strCity = @city, " &
                "intStateID = @state, strZip = @zip, " &
                "strPhoneNumber = @phone, strEmail = @email, " &
                "strLoginID = @login, strPassword = @password " &
                "WHERE intPassengerID = @id"

            Using command As New SQLiteCommand(strQuery, conn)

                command.Parameters.AddWithValue("@first", txtFirstName.Text.Trim())
                command.Parameters.AddWithValue("@last", txtLastName.Text.Trim())
                command.Parameters.AddWithValue("@address", txtAddress.Text.Trim())
                command.Parameters.AddWithValue("@city", txtCity.Text.Trim())
                command.Parameters.AddWithValue("@state", CInt(cboStates.SelectedValue))
                command.Parameters.AddWithValue("@zip", txtZip.Text.Trim())
                command.Parameters.AddWithValue("@phone", txtPhoneNumber.Text.Trim())
                command.Parameters.AddWithValue("@email", txtEmail.Text.Trim())
                command.Parameters.AddWithValue("@login", txtLoginID.Text.Trim())
                command.Parameters.AddWithValue("@password", txtPassword.Text)
                command.Parameters.AddWithValue("@id", intPassengerID)

                command.ExecuteNonQuery()

            End Using

            MessageBox.Show("Customer updated successfully!")
            Me.Close()

        Catch ex As Exception

            MessageBox.Show("Could not update customer: " & ex.Message)

        End Try

    End Sub
End Class