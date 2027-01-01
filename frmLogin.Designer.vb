<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmLogin
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        LbLTitle = New Label()
        LbLusername = New Label()
        txtUsername = New TextBox()
        LbLPassword = New Label()
        txtPassword = New TextBox()
        btnLogin = New Button()
        btnClear = New Button()
        LbLFooter = New Label()
        lblLoginHeading = New Label()
        LbLInstruction = New Label()
        pnLSeparator = New Panel()
        SuspendLayout()
        ' 
        ' LbLTitle
        ' 
        LbLTitle.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        LbLTitle.Location = New Point(154, 22)
        LbLTitle.Name = "LbLTitle"
        LbLTitle.Size = New Size(495, 54)
        LbLTitle.TabIndex = 0
        LbLTitle.Text = "INTEGRATED UNIVERSITY HOSTEL BILLING AND STAFF LOAN MANAGEMENT SYSTEM"
        LbLTitle.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LbLusername
        ' 
        LbLusername.AutoSize = True
        LbLusername.Location = New Point(219, 145)
        LbLusername.Name = "LbLusername"
        LbLusername.Size = New Size(63, 15)
        LbLusername.TabIndex = 1
        LbLusername.Text = "Username:"
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(288, 145)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(250, 23)
        txtUsername.TabIndex = 2
        ' 
        ' LbLPassword
        ' 
        LbLPassword.AutoSize = True
        LbLPassword.Location = New Point(222, 203)
        LbLPassword.Name = "LbLPassword"
        LbLPassword.Size = New Size(60, 15)
        LbLPassword.TabIndex = 3
        LbLPassword.Text = vbTab & "Password:"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(288, 203)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(250, 23)
        txtPassword.TabIndex = 4
        txtPassword.UseSystemPasswordChar = True
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.SteelBlue
        btnLogin.Cursor = Cursors.Hand
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(288, 259)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(250, 40)
        btnLogin.TabIndex = 5
        btnLogin.Text = "LOGIN"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.DimGray
        btnClear.Cursor = Cursors.Hand
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnClear.ForeColor = Color.White
        btnClear.Location = New Point(288, 319)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(250, 40)
        btnClear.TabIndex = 6
        btnClear.Text = "CLEAR"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' LbLFooter
        ' 
        LbLFooter.Font = New Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        LbLFooter.ForeColor = Color.DimGray
        LbLFooter.Location = New Point(50, 420)
        LbLFooter.Name = "LbLFooter"
        LbLFooter.Size = New Size(700, 25)
        LbLFooter.TabIndex = 7
        LbLFooter.Text = "Integrated University Hostel Billing and Staff Loan Management System"
        LbLFooter.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblLoginHeading
        ' 
        lblLoginHeading.Font = New Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblLoginHeading.ForeColor = Color.SteelBlue
        lblLoginHeading.Location = New Point(311, 79)
        lblLoginHeading.Name = "lblLoginHeading"
        lblLoginHeading.Size = New Size(187, 36)
        lblLoginHeading.TabIndex = 8
        lblLoginHeading.Text = "LOGIN PORTAL"
        lblLoginHeading.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' LbLInstruction
        ' 
        LbLInstruction.ForeColor = Color.DimGray
        LbLInstruction.Location = New Point(311, 115)
        LbLInstruction.Name = "LbLInstruction"
        LbLInstruction.Size = New Size(200, 23)
        LbLInstruction.TabIndex = 9
        LbLInstruction.Text = vbTab & "Please enter your login credentials"
        LbLInstruction.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnLSeparator
        ' 
        pnLSeparator.BackColor = Color.SteelBlue
        pnLSeparator.Location = New Point(200, 73)
        pnLSeparator.Name = "pnLSeparator"
        pnLSeparator.Size = New Size(400, 3)
        pnLSeparator.TabIndex = 10
        ' 
        ' frmLogin
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.WhiteSmoke
        ClientSize = New Size(784, 461)
        Controls.Add(pnLSeparator)
        Controls.Add(LbLInstruction)
        Controls.Add(lblLoginHeading)
        Controls.Add(LbLFooter)
        Controls.Add(btnClear)
        Controls.Add(btnLogin)
        Controls.Add(txtPassword)
        Controls.Add(LbLPassword)
        Controls.Add(txtUsername)
        Controls.Add(LbLusername)
        Controls.Add(LbLTitle)
        Font = New Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmLogin"
        StartPosition = FormStartPosition.CenterScreen
        Text = "University Hostel & Staff Loan System - Login"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents LbLTitle As Label
    Friend WithEvents LbLusername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents LbLPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents LbLFooter As Label
    Friend WithEvents lblLoginHeading As Label
    Friend WithEvents LbLInstruction As Label
    Friend WithEvents pnLSeparator As Panel

End Class
