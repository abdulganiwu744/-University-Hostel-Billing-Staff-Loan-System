<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStaffLoan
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
        lblLoanTitle = New Label()
        pnLLoanSeparator = New Panel()
        grpEmployeeDetails = New GroupBox()
        txtYearsInService = New TextBox()
        lblYearsInService = New Label()
        txtMonthlySalary = New TextBox()
        lblMonthlySalary = New Label()
        txtEmployeeName = New TextBox()
        lblEmployeeName = New Label()
        grpLoanApplication = New GroupBox()
        txtLoanAmount = New TextBox()
        lblLoanAmount = New Label()
        grpLoanEligibility = New GroupBox()
        lblLoanStatusMessage = New Label()
        lblTotalRepaymentAmount = New Label()
        lblTotalRepayment = New Label()
        lblMonthlyRepaymentAmount = New Label()
        lblMonthlyRepayment = New Label()
        lblEligibilityStatus = New Label()
        btnCheckEligibility = New Button()
        btnLoanRepayment = New Button()
        btnClear = New Button()
        btnBack = New Button()
        grpEmployeeDetails.SuspendLayout()
        grpLoanApplication.SuspendLayout()
        grpLoanEligibility.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblLoanTitle
        ' 
        lblLoanTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLoanTitle.ForeColor = Color.SteelBlue
        lblLoanTitle.Location = New Point(52, 9)
        lblLoanTitle.Name = "lblLoanTitle"
        lblLoanTitle.Size = New Size(900, 55)
        lblLoanTitle.TabIndex = 0
        lblLoanTitle.Text = "STAFF LOAN MANAGEMENT"
        lblLoanTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnLLoanSeparator
        ' 
        pnLLoanSeparator.BackColor = Color.SteelBlue
        pnLLoanSeparator.Location = New Point(40, 48)
        pnLLoanSeparator.Name = "pnLLoanSeparator"
        pnLLoanSeparator.Size = New Size(900, 3)
        pnLLoanSeparator.TabIndex = 1
        ' 
        ' grpEmployeeDetails
        ' 
        grpEmployeeDetails.Controls.Add(txtYearsInService)
        grpEmployeeDetails.Controls.Add(lblYearsInService)
        grpEmployeeDetails.Controls.Add(txtMonthlySalary)
        grpEmployeeDetails.Controls.Add(lblMonthlySalary)
        grpEmployeeDetails.Controls.Add(txtEmployeeName)
        grpEmployeeDetails.Controls.Add(lblEmployeeName)
        grpEmployeeDetails.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpEmployeeDetails.ForeColor = Color.SteelBlue
        grpEmployeeDetails.Location = New Point(40, 67)
        grpEmployeeDetails.Name = "grpEmployeeDetails"
        grpEmployeeDetails.Size = New Size(900, 167)
        grpEmployeeDetails.TabIndex = 2
        grpEmployeeDetails.TabStop = False
        grpEmployeeDetails.Text = vbTab & "EMPLOYEE INFORMATION"
        ' 
        ' txtYearsInService
        ' 
        txtYearsInService.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtYearsInService.Location = New Point(139, 124)
        txtYearsInService.Name = "txtYearsInService"
        txtYearsInService.Size = New Size(200, 25)
        txtYearsInService.TabIndex = 5
        ' 
        ' lblYearsInService
        ' 
        lblYearsInService.AutoSize = True
        lblYearsInService.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblYearsInService.ForeColor = Color.DimGray
        lblYearsInService.Location = New Point(16, 124)
        lblYearsInService.Name = "lblYearsInService"
        lblYearsInService.Size = New Size(101, 17)
        lblYearsInService.TabIndex = 4
        lblYearsInService.Text = "Years in Service:"
        ' 
        ' txtMonthlySalary
        ' 
        txtMonthlySalary.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtMonthlySalary.Location = New Point(165, 82)
        txtMonthlySalary.Name = "txtMonthlySalary"
        txtMonthlySalary.Size = New Size(200, 25)
        txtMonthlySalary.TabIndex = 3
        ' 
        ' lblMonthlySalary
        ' 
        lblMonthlySalary.AutoSize = True
        lblMonthlySalary.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMonthlySalary.ForeColor = Color.DimGray
        lblMonthlySalary.Location = New Point(16, 82)
        lblMonthlySalary.Name = "lblMonthlySalary"
        lblMonthlySalary.Size = New Size(134, 17)
        lblMonthlySalary.TabIndex = 2
        lblMonthlySalary.Text = vbTab & "Monthly Salary (GH₵):"
        ' 
        ' txtEmployeeName
        ' 
        txtEmployeeName.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtEmployeeName.Location = New Point(139, 36)
        txtEmployeeName.Name = "txtEmployeeName"
        txtEmployeeName.Size = New Size(300, 25)
        txtEmployeeName.TabIndex = 1
        ' 
        ' lblEmployeeName
        ' 
        lblEmployeeName.AutoSize = True
        lblEmployeeName.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblEmployeeName.ForeColor = Color.DimGray
        lblEmployeeName.Location = New Point(16, 33)
        lblEmployeeName.Name = "lblEmployeeName"
        lblEmployeeName.Size = New Size(107, 17)
        lblEmployeeName.TabIndex = 0
        lblEmployeeName.Text = "Employee Name:"
        ' 
        ' grpLoanApplication
        ' 
        grpLoanApplication.Controls.Add(txtLoanAmount)
        grpLoanApplication.Controls.Add(lblLoanAmount)
        grpLoanApplication.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpLoanApplication.ForeColor = Color.SteelBlue
        grpLoanApplication.Location = New Point(40, 255)
        grpLoanApplication.Name = "grpLoanApplication"
        grpLoanApplication.Size = New Size(900, 74)
        grpLoanApplication.TabIndex = 3
        grpLoanApplication.TabStop = False
        grpLoanApplication.Text = vbTab & "LOAN APPLICATION DETAILS"
        ' 
        ' txtLoanAmount
        ' 
        txtLoanAmount.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtLoanAmount.Location = New Point(227, 36)
        txtLoanAmount.Name = "txtLoanAmount"
        txtLoanAmount.Size = New Size(200, 25)
        txtLoanAmount.TabIndex = 1
        ' 
        ' lblLoanAmount
        ' 
        lblLoanAmount.AutoSize = True
        lblLoanAmount.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblLoanAmount.ForeColor = Color.DimGray
        lblLoanAmount.Location = New Point(16, 36)
        lblLoanAmount.Name = "lblLoanAmount"
        lblLoanAmount.Size = New Size(191, 17)
        lblLoanAmount.TabIndex = 0
        lblLoanAmount.Text = vbTab & "Loan Amount Requested (GH₵):"
        ' 
        ' grpLoanEligibility
        ' 
        grpLoanEligibility.Controls.Add(lblLoanStatusMessage)
        grpLoanEligibility.Controls.Add(lblTotalRepaymentAmount)
        grpLoanEligibility.Controls.Add(lblTotalRepayment)
        grpLoanEligibility.Controls.Add(lblMonthlyRepaymentAmount)
        grpLoanEligibility.Controls.Add(lblMonthlyRepayment)
        grpLoanEligibility.Controls.Add(lblEligibilityStatus)
        grpLoanEligibility.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpLoanEligibility.ForeColor = Color.SteelBlue
        grpLoanEligibility.Location = New Point(40, 349)
        grpLoanEligibility.Name = "grpLoanEligibility"
        grpLoanEligibility.Size = New Size(900, 190)
        grpLoanEligibility.TabIndex = 4
        grpLoanEligibility.TabStop = False
        grpLoanEligibility.Text = "LOAN ELIGIBILITY AND REPAYMENT DETAILS"
        ' 
        ' lblLoanStatusMessage
        ' 
        lblLoanStatusMessage.ForeColor = Color.Firebrick
        lblLoanStatusMessage.Location = New Point(16, 156)
        lblLoanStatusMessage.Name = "lblLoanStatusMessage"
        lblLoanStatusMessage.Size = New Size(450, 30)
        lblLoanStatusMessage.TabIndex = 5
        lblLoanStatusMessage.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblTotalRepaymentAmount
        ' 
        lblTotalRepaymentAmount.Location = New Point(165, 116)
        lblTotalRepaymentAmount.Name = "lblTotalRepaymentAmount"
        lblTotalRepaymentAmount.Size = New Size(180, 25)
        lblTotalRepaymentAmount.TabIndex = 4
        lblTotalRepaymentAmount.Text = vbTab & "GH₵0.00"
        lblTotalRepaymentAmount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblTotalRepayment
        ' 
        lblTotalRepayment.AutoSize = True
        lblTotalRepayment.ForeColor = Color.DimGray
        lblTotalRepayment.Location = New Point(16, 116)
        lblTotalRepayment.Name = "lblTotalRepayment"
        lblTotalRepayment.Size = New Size(116, 17)
        lblTotalRepayment.TabIndex = 3
        lblTotalRepayment.Text = vbTab & "Total Repayment:"
        ' 
        ' lblMonthlyRepaymentAmount
        ' 
        lblMonthlyRepaymentAmount.Location = New Point(165, 78)
        lblMonthlyRepaymentAmount.Name = "lblMonthlyRepaymentAmount"
        lblMonthlyRepaymentAmount.Size = New Size(180, 25)
        lblMonthlyRepaymentAmount.TabIndex = 2
        lblMonthlyRepaymentAmount.Text = "GH₵0.00"
        lblMonthlyRepaymentAmount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblMonthlyRepayment
        ' 
        lblMonthlyRepayment.AutoSize = True
        lblMonthlyRepayment.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblMonthlyRepayment.ForeColor = Color.DimGray
        lblMonthlyRepayment.Location = New Point(16, 78)
        lblMonthlyRepayment.Name = "lblMonthlyRepayment"
        lblMonthlyRepayment.Size = New Size(127, 17)
        lblMonthlyRepayment.TabIndex = 1
        lblMonthlyRepayment.Text = vbTab & "Monthly Repayment:"
        ' 
        ' lblEligibilityStatus
        ' 
        lblEligibilityStatus.ForeColor = Color.DimGray
        lblEligibilityStatus.Location = New Point(16, 31)
        lblEligibilityStatus.Name = "lblEligibilityStatus"
        lblEligibilityStatus.Size = New Size(400, 30)
        lblEligibilityStatus.TabIndex = 0
        lblEligibilityStatus.Text = "Eligibility Status: Pending"
        lblEligibilityStatus.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnCheckEligibility
        ' 
        btnCheckEligibility.BackColor = Color.SteelBlue
        btnCheckEligibility.Cursor = Cursors.Hand
        btnCheckEligibility.FlatStyle = FlatStyle.Flat
        btnCheckEligibility.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCheckEligibility.ForeColor = Color.White
        btnCheckEligibility.Location = New Point(40, 558)
        btnCheckEligibility.Name = "btnCheckEligibility"
        btnCheckEligibility.Size = New Size(200, 45)
        btnCheckEligibility.TabIndex = 5
        btnCheckEligibility.Text = vbTab & "CHECK ELIGIBILITY"
        btnCheckEligibility.UseVisualStyleBackColor = False
        ' 
        ' btnLoanRepayment
        ' 
        btnLoanRepayment.BackColor = Color.SeaGreen
        btnLoanRepayment.Cursor = Cursors.Hand
        btnLoanRepayment.Enabled = False
        btnLoanRepayment.FlatStyle = FlatStyle.Flat
        btnLoanRepayment.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLoanRepayment.ForeColor = Color.White
        btnLoanRepayment.Location = New Point(267, 558)
        btnLoanRepayment.Name = "btnLoanRepayment"
        btnLoanRepayment.Size = New Size(230, 45)
        btnLoanRepayment.TabIndex = 6
        btnLoanRepayment.Text = vbTab & "CALCULATE REPAYMENT"
        btnLoanRepayment.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.DimGray
        btnClear.Cursor = Cursors.Hand
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(531, 558)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(150, 45)
        btnClear.TabIndex = 7
        btnClear.Text = "CLEAR"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.SteelBlue
        btnBack.Cursor = Cursors.Hand
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.ForeColor = Color.White
        btnBack.Location = New Point(710, 559)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(220, 45)
        btnBack.TabIndex = 8
        btnBack.Text = vbTab & "BACK TO DASHBOARD"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' frmStaffLoan
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(984, 658)
        Controls.Add(btnBack)
        Controls.Add(btnClear)
        Controls.Add(btnLoanRepayment)
        Controls.Add(btnCheckEligibility)
        Controls.Add(grpLoanEligibility)
        Controls.Add(grpLoanApplication)
        Controls.Add(grpEmployeeDetails)
        Controls.Add(pnLLoanSeparator)
        Controls.Add(lblLoanTitle)
        Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmStaffLoan"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Staff Loan Management"
        grpEmployeeDetails.ResumeLayout(False)
        grpEmployeeDetails.PerformLayout()
        grpLoanApplication.ResumeLayout(False)
        grpLoanApplication.PerformLayout()
        grpLoanEligibility.ResumeLayout(False)
        grpLoanEligibility.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblLoanTitle As Label
    Friend WithEvents pnLLoanSeparator As Panel
    Friend WithEvents grpEmployeeDetails As GroupBox
    Friend WithEvents txtEmployeeName As TextBox
    Friend WithEvents lblEmployeeName As Label
    Friend WithEvents txtMonthlySalary As TextBox
    Friend WithEvents lblMonthlySalary As Label
    Friend WithEvents lblYearsInService As Label
    Friend WithEvents txtYearsInService As TextBox
    Friend WithEvents grpLoanApplication As GroupBox
    Friend WithEvents lblLoanAmount As Label
    Friend WithEvents txtLoanAmount As TextBox
    Friend WithEvents grpLoanEligibility As GroupBox
    Friend WithEvents lblEligibilityStatus As Label
    Friend WithEvents lblMonthlyRepayment As Label
    Friend WithEvents lblTotalRepayment As Label
    Friend WithEvents lblMonthlyRepaymentAmount As Label
    Friend WithEvents lblTotalRepaymentAmount As Label
    Friend WithEvents lblLoanStatusMessage As Label
    Friend WithEvents btnCheckEligibility As Button
    Friend WithEvents btnLoanRepayment As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBack As Button
End Class
