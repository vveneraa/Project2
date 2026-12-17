<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAddFlight
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.txtFlightNumber = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.dtpFlightDate = New System.Windows.Forms.DateTimePicker()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.dtpDeparture = New System.Windows.Forms.DateTimePicker()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.dtpLanding = New System.Windows.Forms.DateTimePicker()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.cboFromAirport = New System.Windows.Forms.ComboBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.cboToAirport = New System.Windows.Forms.ComboBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.txtMiles = New System.Windows.Forms.TextBox()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.cboPlanes = New System.Windows.Forms.ComboBox()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtFlightNumber
        '
        Me.txtFlightNumber.Location = New System.Drawing.Point(123, 20)
        Me.txtFlightNumber.Name = "txtFlightNumber"
        Me.txtFlightNumber.Size = New System.Drawing.Size(165, 22)
        Me.txtFlightNumber.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(24, 20)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(93, 16)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Flight Number:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(24, 67)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(74, 16)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Flight Date:"
        '
        'dtpFlightDate
        '
        Me.dtpFlightDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpFlightDate.Location = New System.Drawing.Point(104, 67)
        Me.dtpFlightDate.Name = "dtpFlightDate"
        Me.dtpFlightDate.Size = New System.Drawing.Size(200, 22)
        Me.dtpFlightDate.TabIndex = 3
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(24, 119)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(104, 16)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "Departure Time:"
        '
        'dtpDeparture
        '
        Me.dtpDeparture.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpDeparture.Location = New System.Drawing.Point(134, 113)
        Me.dtpDeparture.Name = "dtpDeparture"
        Me.dtpDeparture.ShowUpDown = True
        Me.dtpDeparture.Size = New System.Drawing.Size(200, 22)
        Me.dtpDeparture.TabIndex = 5
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(36, 159)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(92, 16)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "Landing Time:"
        '
        'dtpLanding
        '
        Me.dtpLanding.Format = System.Windows.Forms.DateTimePickerFormat.Time
        Me.dtpLanding.Location = New System.Drawing.Point(134, 159)
        Me.dtpLanding.Name = "dtpLanding"
        Me.dtpLanding.ShowUpDown = True
        Me.dtpLanding.Size = New System.Drawing.Size(200, 22)
        Me.dtpLanding.TabIndex = 7
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(36, 207)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(112, 16)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Departure Airport:"
        '
        'cboFromAirport
        '
        Me.cboFromAirport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboFromAirport.FormattingEnabled = True
        Me.cboFromAirport.Location = New System.Drawing.Point(154, 204)
        Me.cboFromAirport.Name = "cboFromAirport"
        Me.cboFromAirport.Size = New System.Drawing.Size(399, 24)
        Me.cboFromAirport.TabIndex = 9
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(36, 252)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(119, 16)
        Me.Label6.TabIndex = 10
        Me.Label6.Text = "Destination Airport:"
        '
        'cboToAirport
        '
        Me.cboToAirport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboToAirport.FormattingEnabled = True
        Me.cboToAirport.Location = New System.Drawing.Point(154, 244)
        Me.cboToAirport.Name = "cboToAirport"
        Me.cboToAirport.Size = New System.Drawing.Size(399, 24)
        Me.cboToAirport.TabIndex = 11
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(36, 292)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(42, 16)
        Me.Label7.TabIndex = 12
        Me.Label7.Text = "Miles:"
        '
        'txtMiles
        '
        Me.txtMiles.Location = New System.Drawing.Point(84, 289)
        Me.txtMiles.Name = "txtMiles"
        Me.txtMiles.Size = New System.Drawing.Size(116, 22)
        Me.txtMiles.TabIndex = 13
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(36, 328)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(60, 16)
        Me.Label8.TabIndex = 14
        Me.Label8.Text = "Airplane:"
        '
        'cboPlanes
        '
        Me.cboPlanes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboPlanes.FormattingEnabled = True
        Me.cboPlanes.Location = New System.Drawing.Point(102, 325)
        Me.cboPlanes.Name = "cboPlanes"
        Me.cboPlanes.Size = New System.Drawing.Size(262, 24)
        Me.cboPlanes.TabIndex = 15
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(343, 379)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(112, 31)
        Me.btnSubmit.TabIndex = 16
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.UseVisualStyleBackColor = True
        '
        'frmAddFlight
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.cboPlanes)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtMiles)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.cboToAirport)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.cboFromAirport)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.dtpLanding)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.dtpDeparture)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.dtpFlightDate)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.txtFlightNumber)
        Me.Name = "frmAddFlight"
        Me.Text = "frmAddFlight"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtFlightNumber As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents dtpFlightDate As DateTimePicker
    Friend WithEvents Label3 As Label
    Friend WithEvents dtpDeparture As DateTimePicker
    Friend WithEvents Label4 As Label
    Friend WithEvents dtpLanding As DateTimePicker
    Friend WithEvents Label5 As Label
    Friend WithEvents cboFromAirport As ComboBox
    Friend WithEvents Label6 As Label
    Friend WithEvents cboToAirport As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtMiles As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents cboPlanes As ComboBox
    Friend WithEvents btnSubmit As Button
End Class
