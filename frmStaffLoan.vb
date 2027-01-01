Public Class frmStaffLoan

    'Stores the employee's eligibility status.
    Private loanIsEligible As Boolean = False

    'Initializes the Staff Loan form.
    Public Sub New()
        InitializeComponent()
    End Sub

    'Checks whether the employee qualifies for a loan.
    Private Sub btnCheckEligibility_Click(sender As Object, e As EventArgs) Handles btnCheckEligibility.Click

        loanIsEligible = False
        btnLoanRepayment.Enabled = False

        'Validate employee name.
        If txtEmployeeName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the employee name.",
                            "Missing Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            txtEmployeeName.Focus()
            Return
        End If

        'Validate monthly salary.
        Dim salary As Decimal

        If Not Decimal.TryParse(txtMonthlySalary.Text, salary) OrElse salary <= 0D Then
            MessageBox.Show("Please enter a valid monthly salary.",
                            "Invalid Input",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            txtMonthlySalary.Focus()
            Return
        End If

        'Validate years in service.
        Dim years As Integer

        If Not Integer.TryParse(txtYearsInService.Text, years) OrElse years < 0 Then
            MessageBox.Show("Please enter valid years of service.",
                            "Invalid Input",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            txtYearsInService.Focus()
            Return
        End If

        'Validate requested loan amount.
        Dim loanAmount As Decimal

        If Not Decimal.TryParse(txtLoanAmount.Text, loanAmount) OrElse loanAmount <= 0D Then
            MessageBox.Show("Please enter a valid loan amount.",
                            "Invalid Input",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            txtLoanAmount.Focus()
            Return
        End If

        'Check the two loan eligibility requirements.
        If salary >= 3000D AndAlso years >= 4 Then

            loanIsEligible = True

            lblEligibilityStatus.Text = "Eligibility Status: Eligible"
            lblEligibilityStatus.ForeColor = Color.DarkGreen

            lblLoanStatusMessage.Text = "Loan Application Approved"
            lblLoanStatusMessage.ForeColor = Color.DarkGreen

            btnLoanRepayment.Enabled = True

        Else

            lblEligibilityStatus.Text = "Eligibility Status: Not Eligible"
            lblEligibilityStatus.ForeColor = Color.Firebrick

            lblLoanStatusMessage.Text = "Loan Application Rejected"
            lblLoanStatusMessage.ForeColor = Color.Firebrick

            lblMonthlyRepaymentAmount.Text = "GH₵0.00"
            lblTotalRepaymentAmount.Text = "GH₵0.00"

            btnLoanRepayment.Enabled = False

        End If

    End Sub

    'Calculates the monthly and total loan repayment.
    Private Sub btnLoanRepayment_Click(sender As Object, e As EventArgs) Handles btnLoanRepayment.Click

        If Not loanIsEligible Then
            MessageBox.Show("Please check loan eligibility first.",
                            "Eligibility Required",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        Dim loanAmount As Decimal

        If Not Decimal.TryParse(txtLoanAmount.Text, loanAmount) OrElse loanAmount <= 0D Then
            MessageBox.Show("Please enter a valid loan amount.",
                            "Invalid Input",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        'Loan repayment settings.
        Dim annualRate As Decimal = 0.13D
        Dim monthlyRate As Decimal = annualRate / 12D
        Dim numberOfPayments As Integer = 36

        'Apply the monthly repayment formula.
        Dim power As Double = Math.Pow(1 + CDbl(monthlyRate), numberOfPayments)

        Dim monthlyPayment As Decimal =
            loanAmount * CDec((CDbl(monthlyRate) * power) / (power - 1))

        'Calculate total repayment.
        Dim totalPayment As Decimal = monthlyPayment * numberOfPayments

        'Display repayment information.
        lblMonthlyRepaymentAmount.Text = "GH₵" & monthlyPayment.ToString("N2")

        lblTotalRepaymentAmount.Text = "GH₵" & totalPayment.ToString("N2")

    End Sub

    'Clears all employee and loan information.
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtEmployeeName.Clear()
        txtMonthlySalary.Clear()
        txtYearsInService.Clear()
        txtLoanAmount.Clear()

        loanIsEligible = False

        lblEligibilityStatus.Text = "Eligibility Status: Pending"
        lblEligibilityStatus.ForeColor = Color.DimGray

        lblLoanStatusMessage.Text = ""

        lblMonthlyRepaymentAmount.Text = "GH₵0.00"
        lblTotalRepaymentAmount.Text = "GH₵0.00"

        btnLoanRepayment.Enabled = False

        txtEmployeeName.Focus()

    End Sub

    'Returns to the dashboard.
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        Me.Close()

    End Sub

End Class