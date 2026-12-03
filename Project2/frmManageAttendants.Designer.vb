<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManageAttendants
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
        Me.btnAddAttendant = New System.Windows.Forms.Button()
        Me.btnAddAttendantFlight = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnAddAttendant
        '
        Me.btnAddAttendant.Location = New System.Drawing.Point(284, 113)
        Me.btnAddAttendant.Name = "btnAddAttendant"
        Me.btnAddAttendant.Size = New System.Drawing.Size(154, 61)
        Me.btnAddAttendant.TabIndex = 0
        Me.btnAddAttendant.Text = "Add Attendant"
        Me.btnAddAttendant.UseVisualStyleBackColor = True
        '
        'btnAddAttendantFlight
        '
        Me.btnAddAttendantFlight.Location = New System.Drawing.Point(284, 241)
        Me.btnAddAttendantFlight.Name = "btnAddAttendantFlight"
        Me.btnAddAttendantFlight.Size = New System.Drawing.Size(154, 65)
        Me.btnAddAttendantFlight.TabIndex = 1
        Me.btnAddAttendantFlight.Text = "Add Attendants to Flights"
        Me.btnAddAttendantFlight.UseVisualStyleBackColor = True
        '
        'frmManageAttendants
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnAddAttendantFlight)
        Me.Controls.Add(Me.btnAddAttendant)
        Me.Name = "frmManageAttendants"
        Me.Text = "frmManageAttendants"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnAddAttendant As Button
    Friend WithEvents btnAddAttendantFlight As Button
End Class
