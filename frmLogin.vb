Public Class frmLogin

    'Initializes the login form.
    Public Sub New()
        InitializeComponent()
    End Sub

    'Checks the login credentials.
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        If txtUsername.Text.Trim() = "hosteladmin" AndAlso
           txtPassword.Text = "campus300" Then

            'Open the dashboard after successful login.
            Dim dashboard As New frmDashboard()

            'Return to the login form when the dashboard closes.
            AddHandler dashboard.FormClosed, AddressOf Dashboard_FormClosed

            dashboard.Show()
            Me.Hide()

        Else

            MessageBox.Show("Invalid Login Credentials",
                            "Login Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

            txtPassword.Clear()
            txtPassword.Focus()

        End If

    End Sub

    'Clears the username and password fields.
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtUsername.Clear()
        txtPassword.Clear()
        txtUsername.Focus()

    End Sub

    'Displays a fresh login screen when the dashboard closes.
    Private Sub Dashboard_FormClosed(sender As Object, e As FormClosedEventArgs)

        Me.Show()

        'Clear both login fields.
        txtUsername.Clear()
        txtPassword.Clear()

        'Return the cursor to the username field.
        txtUsername.Focus()

    End Sub

    Private Sub frmLogin_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub LbLFooter_Click(sender As Object, e As EventArgs) Handles LbLFooter.Click

    End Sub
End Class