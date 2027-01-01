Public Class frmDashboard

    'Initializes the dashboard.
    Public Sub New()
        InitializeComponent()
    End Sub

    'Opens the Hostel Billing form.
    Private Sub btnHostelBilling_Click(sender As Object, e As EventArgs) Handles btnHostelBilling.Click

        Dim billing As New frmHostelBilling()

        'Return to the dashboard when billing closes.
        AddHandler billing.FormClosed, AddressOf Module_FormClosed

        billing.Show()
        Me.Hide()

    End Sub

    'Opens the Staff Loan Management form.
    Private Sub btnStaffLoan_Click(sender As Object, e As EventArgs) Handles btnStaffLoan.Click

        Dim staffLoan As New frmStaffLoan()

        'Return to the dashboard when staff loan closes.
        AddHandler staffLoan.FormClosed, AddressOf Module_FormClosed

        staffLoan.Show()
        Me.Hide()

    End Sub

    'Displays the dashboard when a module closes.
    Private Sub Module_FormClosed(sender As Object, e As FormClosedEventArgs)

        Me.Show()

    End Sub

    'Logs out and returns to the login form.
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click

        Me.Close()

    End Sub

    Private Sub lblWelcome_Click(sender As Object, e As EventArgs) Handles lblWelcome.Click

    End Sub
End Class