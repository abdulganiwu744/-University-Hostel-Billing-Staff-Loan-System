<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmDashboard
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
        lblDashboardTitle = New Label()
        lblWelcome = New Label()
        btnHostelBilling = New Button()
        btnStaffLoan = New Button()
        btnLogout = New Button()
        lblDashboardFooter = New Label()
        pnlDashboardHeader = New Panel()
        pnlDashboardHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblDashboardTitle
        ' 
        lblDashboardTitle.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblDashboardTitle.ForeColor = Color.White
        lblDashboardTitle.Location = New Point(113, 25)
        lblDashboardTitle.Name = "lblDashboardTitle"
        lblDashboardTitle.Size = New Size(703, 23)
        lblDashboardTitle.TabIndex = 0
        lblDashboardTitle.Text = vbTab & "UNIVERSITY HOSTEL AND STAFF LOAN MANAGEMENT SYSTEM"
        lblDashboardTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblWelcome
        ' 
        lblWelcome.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblWelcome.ForeColor = Color.DimGray
        lblWelcome.Location = New Point(100, 103)
        lblWelcome.Name = "lblWelcome"
        lblWelcome.Size = New Size(800, 35)
        lblWelcome.TabIndex = 1
        lblWelcome.Text = vbTab & "Welcome to the System Dashboard"
        lblWelcome.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' btnHostelBilling
        ' 
        btnHostelBilling.BackColor = Color.SteelBlue
        btnHostelBilling.Cursor = Cursors.Hand
        btnHostelBilling.FlatStyle = FlatStyle.Flat
        btnHostelBilling.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnHostelBilling.ForeColor = Color.White
        btnHostelBilling.Location = New Point(155, 159)
        btnHostelBilling.Name = "btnHostelBilling"
        btnHostelBilling.Size = New Size(300, 100)
        btnHostelBilling.TabIndex = 2
        btnHostelBilling.Text = "HOSTEL BILLING"
        btnHostelBilling.UseVisualStyleBackColor = False
        ' 
        ' btnStaffLoan
        ' 
        btnStaffLoan.BackColor = Color.SteelBlue
        btnStaffLoan.Cursor = Cursors.Hand
        btnStaffLoan.FlatStyle = FlatStyle.Flat
        btnStaffLoan.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnStaffLoan.ForeColor = Color.White
        btnStaffLoan.Location = New Point(525, 159)
        btnStaffLoan.Name = "btnStaffLoan"
        btnStaffLoan.Size = New Size(300, 100)
        btnStaffLoan.TabIndex = 3
        btnStaffLoan.Text = vbTab & "STAFF LOAN MANAGEMENT"
        btnStaffLoan.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Firebrick
        btnLogout.Cursor = Cursors.Hand
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(394, 299)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(200, 50)
        btnLogout.TabIndex = 4
        btnLogout.Text = "LOGOUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' lblDashboardFooter
        ' 
        lblDashboardFooter.Font = New Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblDashboardFooter.ForeColor = Color.DimGray
        lblDashboardFooter.Location = New Point(81, 426)
        lblDashboardFooter.Name = "lblDashboardFooter"
        lblDashboardFooter.Size = New Size(800, 25)
        lblDashboardFooter.TabIndex = 5
        lblDashboardFooter.Text = vbTab & "Integrated University Hostel Billing and Staff Loan Management System"
        lblDashboardFooter.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlDashboardHeader
        ' 
        pnlDashboardHeader.BackColor = Color.SteelBlue
        pnlDashboardHeader.Controls.Add(lblDashboardTitle)
        pnlDashboardHeader.Location = New Point(42, 12)
        pnlDashboardHeader.Name = "pnlDashboardHeader"
        pnlDashboardHeader.Size = New Size(900, 80)
        pnlDashboardHeader.TabIndex = 6
        ' 
        ' frmDashboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(984, 460)
        Controls.Add(lblDashboardFooter)
        Controls.Add(btnLogout)
        Controls.Add(btnStaffLoan)
        Controls.Add(btnHostelBilling)
        Controls.Add(lblWelcome)
        Controls.Add(pnlDashboardHeader)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmDashboard"
        Text = "University Hostel & Staff Loan Management System - Dashboard"
        pnlDashboardHeader.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents lblDashboardTitle As Label
    Friend WithEvents lblWelcome As Label
    Friend WithEvents btnHostelBilling As Button
    Friend WithEvents btnStaffLoan As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents lblDashboardFooter As Label
    Friend WithEvents pnlDashboardHeader As Panel
End Class
