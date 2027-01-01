<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmHostelBilling
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lblBillingTitle = New Label()
        pnlBillingSeparator = New Panel()
        grpStudentDetails = New GroupBox()
        txtStudentName = New TextBox()
        lblStudentName = New Label()
        grpRoomDetails = New GroupBox()
        txtWeeksStayed = New TextBox()
        lblWeeksStayed = New Label()
        cmbRoomCategory = New ComboBox()
        lblRoomCategory = New Label()
        grpFacilities = New GroupBox()
        chkCleaning = New CheckBox()
        chkInternet = New CheckBox()
        chkLaundry = New CheckBox()
        grpBillCalculation = New GroupBox()
        lblPremiumCategory = New Label()
        lblFinalBillAmount = New Label()
        lblFinalBill = New Label()
        lblVATAmount = New Label()
        lblVAT = New Label()
        lblSubtotalAmount = New Label()
        lblSubtotal = New Label()
        lblAdditionalAmount = New Label()
        lblAdditionalCharges = New Label()
        lblAccommodationAmount = New Label()
        lblAccommodationCharges = New Label()
        btnCalculateBill = New Button()
        btnClear = New Button()
        btnBack = New Button()
        grpStudentDetails.SuspendLayout()
        grpRoomDetails.SuspendLayout()
        grpFacilities.SuspendLayout()
        grpBillCalculation.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblBillingTitle
        ' 
        lblBillingTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblBillingTitle.ForeColor = Color.SteelBlue
        lblBillingTitle.Location = New Point(34, 9)
        lblBillingTitle.Name = "lblBillingTitle"
        lblBillingTitle.Size = New Size(900, 55)
        lblBillingTitle.TabIndex = 0
        lblBillingTitle.Text = "HOSTEL BILLING MANAGEMENT"
        lblBillingTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlBillingSeparator
        ' 
        pnlBillingSeparator.BackColor = Color.SlateBlue
        pnlBillingSeparator.Location = New Point(43, 48)
        pnlBillingSeparator.Name = "pnlBillingSeparator"
        pnlBillingSeparator.Size = New Size(900, 3)
        pnlBillingSeparator.TabIndex = 1
        ' 
        ' grpStudentDetails
        ' 
        grpStudentDetails.Controls.Add(txtStudentName)
        grpStudentDetails.Controls.Add(lblStudentName)
        grpStudentDetails.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpStudentDetails.ForeColor = Color.SteelBlue
        grpStudentDetails.Location = New Point(43, 67)
        grpStudentDetails.Name = "grpStudentDetails"
        grpStudentDetails.Size = New Size(900, 76)
        grpStudentDetails.TabIndex = 2
        grpStudentDetails.TabStop = False
        grpStudentDetails.Text = vbTab & "STUDENT INFORMATION"
        ' 
        ' txtStudentName
        ' 
        txtStudentName.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtStudentName.Location = New Point(131, 37)
        txtStudentName.Name = "txtStudentName"
        txtStudentName.Size = New Size(313, 25)
        txtStudentName.TabIndex = 1
        ' 
        ' lblStudentName
        ' 
        lblStudentName.AutoSize = True
        lblStudentName.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblStudentName.ForeColor = Color.DimGray
        lblStudentName.Location = New Point(15, 37)
        lblStudentName.Name = "lblStudentName"
        lblStudentName.Size = New Size(94, 17)
        lblStudentName.TabIndex = 0
        lblStudentName.Text = "Student Name:"
        ' 
        ' grpRoomDetails
        ' 
        grpRoomDetails.Controls.Add(txtWeeksStayed)
        grpRoomDetails.Controls.Add(lblWeeksStayed)
        grpRoomDetails.Controls.Add(cmbRoomCategory)
        grpRoomDetails.Controls.Add(lblRoomCategory)
        grpRoomDetails.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpRoomDetails.ForeColor = Color.SlateBlue
        grpRoomDetails.Location = New Point(43, 158)
        grpRoomDetails.Name = "grpRoomDetails"
        grpRoomDetails.Size = New Size(900, 122)
        grpRoomDetails.TabIndex = 3
        grpRoomDetails.TabStop = False
        grpRoomDetails.Text = "ROOM DETAILS"
        ' 
        ' txtWeeksStayed
        ' 
        txtWeeksStayed.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtWeeksStayed.Location = New Point(197, 80)
        txtWeeksStayed.Name = "txtWeeksStayed"
        txtWeeksStayed.Size = New Size(194, 25)
        txtWeeksStayed.TabIndex = 3
        ' 
        ' lblWeeksStayed
        ' 
        lblWeeksStayed.AutoSize = True
        lblWeeksStayed.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblWeeksStayed.ForeColor = Color.DimGray
        lblWeeksStayed.Location = New Point(15, 80)
        lblWeeksStayed.Name = "lblWeeksStayed"
        lblWeeksStayed.Size = New Size(159, 17)
        lblWeeksStayed.TabIndex = 2
        lblWeeksStayed.Text = "Number of Weeks Stayed:"
        ' 
        ' cmbRoomCategory
        ' 
        cmbRoomCategory.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRoomCategory.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        cmbRoomCategory.FormattingEnabled = True
        cmbRoomCategory.Location = New Point(131, 38)
        cmbRoomCategory.Name = "cmbRoomCategory"
        cmbRoomCategory.Size = New Size(260, 25)
        cmbRoomCategory.TabIndex = 1
        ' 
        ' lblRoomCategory
        ' 
        lblRoomCategory.AutoSize = True
        lblRoomCategory.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblRoomCategory.ForeColor = Color.DimGray
        lblRoomCategory.Location = New Point(15, 38)
        lblRoomCategory.Name = "lblRoomCategory"
        lblRoomCategory.Size = New Size(103, 17)
        lblRoomCategory.TabIndex = 0
        lblRoomCategory.Text = "Room Category:"
        ' 
        ' grpFacilities
        ' 
        grpFacilities.Controls.Add(chkCleaning)
        grpFacilities.Controls.Add(chkInternet)
        grpFacilities.Controls.Add(chkLaundry)
        grpFacilities.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpFacilities.ForeColor = Color.SteelBlue
        grpFacilities.Location = New Point(43, 296)
        grpFacilities.Name = "grpFacilities"
        grpFacilities.Size = New Size(900, 120)
        grpFacilities.TabIndex = 4
        grpFacilities.TabStop = False
        grpFacilities.Text = "ADDITIONAL FACILITIES"
        ' 
        ' chkCleaning
        ' 
        chkCleaning.AutoSize = True
        chkCleaning.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        chkCleaning.ForeColor = Color.DimGray
        chkCleaning.Location = New Point(15, 87)
        chkCleaning.Name = "chkCleaning"
        chkCleaning.Size = New Size(173, 21)
        chkCleaning.TabIndex = 2
        chkCleaning.Text = vbTab & "Cleaning Service (GH₵50)"
        chkCleaning.UseVisualStyleBackColor = True
        ' 
        ' chkInternet
        ' 
        chkInternet.AutoSize = True
        chkInternet.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        chkInternet.ForeColor = Color.DimGray
        chkInternet.Location = New Point(15, 60)
        chkInternet.Name = "chkInternet"
        chkInternet.Size = New Size(165, 21)
        chkInternet.TabIndex = 1
        chkInternet.Text = vbTab & "Internet Access (GH₵40)"
        chkInternet.UseVisualStyleBackColor = True
        ' 
        ' chkLaundry
        ' 
        chkLaundry.AutoSize = True
        chkLaundry.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        chkLaundry.ForeColor = Color.DimGray
        chkLaundry.Location = New Point(15, 33)
        chkLaundry.Name = "chkLaundry"
        chkLaundry.Size = New Size(169, 21)
        chkLaundry.TabIndex = 0
        chkLaundry.Text = "Laundry Service (GH₵60)"
        chkLaundry.UseVisualStyleBackColor = True
        ' 
        ' grpBillCalculation
        ' 
        grpBillCalculation.Controls.Add(lblPremiumCategory)
        grpBillCalculation.Controls.Add(lblFinalBillAmount)
        grpBillCalculation.Controls.Add(lblFinalBill)
        grpBillCalculation.Controls.Add(lblVATAmount)
        grpBillCalculation.Controls.Add(lblVAT)
        grpBillCalculation.Controls.Add(lblSubtotalAmount)
        grpBillCalculation.Controls.Add(lblSubtotal)
        grpBillCalculation.Controls.Add(lblAdditionalAmount)
        grpBillCalculation.Controls.Add(lblAdditionalCharges)
        grpBillCalculation.Controls.Add(lblAccommodationAmount)
        grpBillCalculation.Controls.Add(lblAccommodationCharges)
        grpBillCalculation.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpBillCalculation.ForeColor = Color.SlateBlue
        grpBillCalculation.Location = New Point(44, 433)
        grpBillCalculation.Name = "grpBillCalculation"
        grpBillCalculation.Size = New Size(900, 233)
        grpBillCalculation.TabIndex = 5
        grpBillCalculation.TabStop = False
        grpBillCalculation.Text = "BILL CALCULATION"
        ' 
        ' lblPremiumCategory
        ' 
        lblPremiumCategory.ForeColor = Color.DarkGreen
        lblPremiumCategory.Location = New Point(6, 194)
        lblPremiumCategory.Name = "lblPremiumCategory"
        lblPremiumCategory.Size = New Size(500, 25)
        lblPremiumCategory.TabIndex = 10
        lblPremiumCategory.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblFinalBillAmount
        ' 
        lblFinalBillAmount.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFinalBillAmount.ForeColor = Color.DarkGreen
        lblFinalBillAmount.Location = New Point(113, 151)
        lblFinalBillAmount.Name = "lblFinalBillAmount"
        lblFinalBillAmount.Size = New Size(180, 30)
        lblFinalBillAmount.TabIndex = 9
        lblFinalBillAmount.Text = vbTab & "GH₵0.00"
        lblFinalBillAmount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblFinalBill
        ' 
        lblFinalBill.AutoSize = True
        lblFinalBill.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFinalBill.Location = New Point(6, 157)
        lblFinalBill.Name = "lblFinalBill"
        lblFinalBill.Size = New Size(92, 20)
        lblFinalBill.TabIndex = 8
        lblFinalBill.Text = vbTab & "FINAL BILL:"
        ' 
        ' lblVATAmount
        ' 
        lblVATAmount.ForeColor = Color.DimGray
        lblVATAmount.Location = New Point(90, 116)
        lblVATAmount.Name = "lblVATAmount"
        lblVATAmount.Size = New Size(150, 25)
        lblVATAmount.TabIndex = 7
        lblVATAmount.Text = vbTab & "GH₵0.00"
        lblVATAmount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblVAT
        ' 
        lblVAT.AutoSize = True
        lblVAT.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblVAT.ForeColor = Color.DimGray
        lblVAT.Location = New Point(6, 120)
        lblVAT.Name = "lblVAT"
        lblVAT.Size = New Size(69, 17)
        lblVAT.TabIndex = 6
        lblVAT.Text = "VAT (12%):"
        ' 
        ' lblSubtotalAmount
        ' 
        lblSubtotalAmount.ForeColor = Color.SteelBlue
        lblSubtotalAmount.Location = New Point(90, 76)
        lblSubtotalAmount.Name = "lblSubtotalAmount"
        lblSubtotalAmount.Size = New Size(150, 25)
        lblSubtotalAmount.TabIndex = 5
        lblSubtotalAmount.Text = vbTab & "GH₵0.00"
        lblSubtotalAmount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblSubtotal
        ' 
        lblSubtotal.AutoSize = True
        lblSubtotal.ForeColor = Color.SteelBlue
        lblSubtotal.Location = New Point(6, 84)
        lblSubtotal.Name = "lblSubtotal"
        lblSubtotal.Size = New Size(64, 17)
        lblSubtotal.TabIndex = 4
        lblSubtotal.Text = vbTab & "Subtotal:"
        ' 
        ' lblAdditionalAmount
        ' 
        lblAdditionalAmount.ForeColor = Color.DimGray
        lblAdditionalAmount.Location = New Point(184, 48)
        lblAdditionalAmount.Name = "lblAdditionalAmount"
        lblAdditionalAmount.Size = New Size(150, 25)
        lblAdditionalAmount.TabIndex = 3
        lblAdditionalAmount.Text = vbTab & "GH₵0.00"
        lblAdditionalAmount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblAdditionalCharges
        ' 
        lblAdditionalCharges.AutoSize = True
        lblAdditionalCharges.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAdditionalCharges.ForeColor = Color.DimGray
        lblAdditionalCharges.Location = New Point(6, 52)
        lblAdditionalCharges.Name = "lblAdditionalCharges"
        lblAdditionalCharges.Size = New Size(164, 17)
        lblAdditionalCharges.TabIndex = 2
        lblAdditionalCharges.Text = "Additional Facility Charges:"
        ' 
        ' lblAccommodationAmount
        ' 
        lblAccommodationAmount.ForeColor = Color.DimGray
        lblAccommodationAmount.Location = New Point(184, 17)
        lblAccommodationAmount.Name = "lblAccommodationAmount"
        lblAccommodationAmount.Size = New Size(150, 25)
        lblAccommodationAmount.TabIndex = 1
        lblAccommodationAmount.Text = vbTab & "GH₵0.00"
        lblAccommodationAmount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblAccommodationCharges
        ' 
        lblAccommodationCharges.AutoSize = True
        lblAccommodationCharges.Font = New Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblAccommodationCharges.ForeColor = Color.DimGray
        lblAccommodationCharges.Location = New Point(6, 21)
        lblAccommodationCharges.Name = "lblAccommodationCharges"
        lblAccommodationCharges.Size = New Size(158, 17)
        lblAccommodationCharges.TabIndex = 0
        lblAccommodationCharges.Text = vbTab & "Accommodation Charges:"
        ' 
        ' btnCalculateBill
        ' 
        btnCalculateBill.BackColor = Color.SteelBlue
        btnCalculateBill.Cursor = Cursors.Hand
        btnCalculateBill.FlatStyle = FlatStyle.Flat
        btnCalculateBill.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnCalculateBill.ForeColor = Color.White
        btnCalculateBill.Location = New Point(43, 672)
        btnCalculateBill.Name = "btnCalculateBill"
        btnCalculateBill.Size = New Size(200, 45)
        btnCalculateBill.TabIndex = 6
        btnCalculateBill.Text = "CALCULATE BILL"
        btnCalculateBill.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.DimGray
        btnClear.Cursor = Cursors.Hand
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(278, 672)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(150, 45)
        btnClear.TabIndex = 7
        btnClear.Text = vbTab & "CLEAR"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.SteelBlue
        btnBack.Cursor = Cursors.Hand
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnBack.ForeColor = Color.White
        btnBack.Location = New Point(471, 672)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(220, 45)
        btnBack.TabIndex = 8
        btnBack.Text = vbTab & "BACK TO DASHBOARD"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' frmHostelBilling
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        AutoScroll = True
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(984, 729)
        Controls.Add(btnBack)
        Controls.Add(btnClear)
        Controls.Add(btnCalculateBill)
        Controls.Add(grpBillCalculation)
        Controls.Add(grpFacilities)
        Controls.Add(grpRoomDetails)
        Controls.Add(grpStudentDetails)
        Controls.Add(pnlBillingSeparator)
        Controls.Add(lblBillingTitle)
        Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmHostelBilling"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Hostel Billing Management"
        grpStudentDetails.ResumeLayout(False)
        grpStudentDetails.PerformLayout()
        grpRoomDetails.ResumeLayout(False)
        grpRoomDetails.PerformLayout()
        grpFacilities.ResumeLayout(False)
        grpFacilities.PerformLayout()
        grpBillCalculation.ResumeLayout(False)
        grpBillCalculation.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblBillingTitle As Label
    Friend WithEvents pnlBillingSeparator As Panel
    Friend WithEvents grpStudentDetails As GroupBox
    Friend WithEvents lblStudentName As Label
    Friend WithEvents txtStudentName As TextBox
    Friend WithEvents grpRoomDetails As GroupBox
    Friend WithEvents lblRoomCategory As Label
    Friend WithEvents cmbRoomCategory As ComboBox
    Friend WithEvents txtWeeksStayed As TextBox
    Friend WithEvents lblWeeksStayed As Label
    Friend WithEvents grpFacilities As GroupBox
    Friend WithEvents chkLaundry As CheckBox
    Friend WithEvents chkCleaning As CheckBox
    Friend WithEvents chkInternet As CheckBox
    Friend WithEvents grpBillCalculation As GroupBox
    Friend WithEvents lblAccommodationCharges As Label
    Friend WithEvents lblAccommodationAmount As Label
    Friend WithEvents lblAdditionalAmount As Label
    Friend WithEvents lblAdditionalCharges As Label
    Friend WithEvents lblSubtotal As Label
    Friend WithEvents lblVAT As Label
    Friend WithEvents lblSubtotalAmount As Label
    Friend WithEvents lblVATAmount As Label
    Friend WithEvents lblFinalBillAmount As Label
    Friend WithEvents lblFinalBill As Label
    Friend WithEvents lblPremiumCategory As Label
    Friend WithEvents btnCalculateBill As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnBack As Button
End Class
