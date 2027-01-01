Public Class frmHostelBilling

    'Initializes the Hostel Billing form.
    Public Sub New()
        InitializeComponent()

        'Enable vertical scrolling.
        Me.AutoScroll = True
        Me.AutoScrollMinSize = New Size(0, 850)

        'Add the available room categories.
        cmbRoomCategory.Items.Clear()
        cmbRoomCategory.Items.AddRange(
            New Object() {"Shared Room", "Single Room", "Premium Room"})

        cmbRoomCategory.SelectedIndex = -1
    End Sub

    'Calculates the student's hostel bill.
    Private Sub btnCalculateBill_Click(sender As Object, e As EventArgs) Handles btnCalculateBill.Click

        'Check that the student name is provided.
        If txtStudentName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the student name.",
                            "Missing Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            txtStudentName.Focus()
            Return
        End If

        'Check that a room category is selected.
        If cmbRoomCategory.SelectedIndex = -1 Then
            MessageBox.Show("Please select a room category.",
                            "Missing Information",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            Return
        End If

        'Check that the number of weeks is valid.
        Dim weeks As Integer

        If Not Integer.TryParse(txtWeeksStayed.Text, weeks) OrElse weeks <= 0 Then
            MessageBox.Show("Please enter a valid number of weeks.",
                            "Invalid Input",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning)
            txtWeeksStayed.Focus()
            Return
        End If

        'Set the weekly room rate.
        Dim roomRate As Decimal

        Select Case cmbRoomCategory.Text

            Case "Shared Room"
                roomRate = 120D

            Case "Single Room"
                roomRate = 250D

            Case "Premium Room"
                roomRate = 400D

        End Select

        'Calculate accommodation charges.
        Dim accommodationCharges As Decimal = roomRate * weeks

        'Calculate additional facility charges.
        Dim additionalCharges As Decimal = 0D

        If chkLaundry.Checked Then
            additionalCharges += 60D
        End If

        If chkInternet.Checked Then
            additionalCharges += 40D
        End If

        If chkCleaning.Checked Then
            additionalCharges += 50D
        End If

        'Calculate subtotal, VAT and final bill.
        Dim subtotal As Decimal = accommodationCharges + additionalCharges

        Dim vat As Decimal = subtotal * 0.12D

        Dim finalBill As Decimal = subtotal + vat

        'Display the calculated amounts.
        lblAccommodationAmount.Text = "GH₵" & accommodationCharges.ToString("N2")

        lblAdditionalAmount.Text = "GH₵" & additionalCharges.ToString("N2")

        lblSubtotalAmount.Text = "GH₵" & subtotal.ToString("N2")

        lblVATAmount.Text = "GH₵" & vat.ToString("N2")

        lblFinalBillAmount.Text = "GH₵" & finalBill.ToString("N2")

        'Check the premium accommodation condition.
        If finalBill > 3000D Then

            lblPremiumCategory.Text = "Premium Hostel Accommodation Category"

        Else

            lblPremiumCategory.Text = ""

        End If

    End Sub

    'Clears all hostel billing information.
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtStudentName.Clear()
        cmbRoomCategory.SelectedIndex = -1
        txtWeeksStayed.Clear()

        chkLaundry.Checked = False
        chkInternet.Checked = False
        chkCleaning.Checked = False

        lblAccommodationAmount.Text = "GH₵0.00"
        lblAdditionalAmount.Text = "GH₵0.00"
        lblSubtotalAmount.Text = "GH₵0.00"
        lblVATAmount.Text = "GH₵0.00"
        lblFinalBillAmount.Text = "GH₵0.00"

        lblPremiumCategory.Text = ""

        txtStudentName.Focus()

    End Sub

    'Returns to the dashboard.
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        Me.Close()

    End Sub

End Class