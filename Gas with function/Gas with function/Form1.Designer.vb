<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Gas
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
        Me.txtMPG1 = New System.Windows.Forms.TextBox()
        Me.txtMPG2 = New System.Windows.Forms.TextBox()
        Me.txtGasCost = New System.Windows.Forms.TextBox()
        Me.txtYearlyMiles = New System.Windows.Forms.TextBox()
        Me.txtYearsofdriving = New System.Windows.Forms.TextBox()
        Me.lblMPG1 = New System.Windows.Forms.Label()
        Me.lblMPG2 = New System.Windows.Forms.Label()
        Me.lblCostofGas = New System.Windows.Forms.Label()
        Me.lblyearlymiles = New System.Windows.Forms.Label()
        Me.lblYearsofdriving = New System.Windows.Forms.Label()
        Me.btnGO = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'txtMPG1
        '
        Me.txtMPG1.Location = New System.Drawing.Point(15, 41)
        Me.txtMPG1.Name = "txtMPG1"
        Me.txtMPG1.Size = New System.Drawing.Size(100, 20)
        Me.txtMPG1.TabIndex = 0
        '
        'txtMPG2
        '
        Me.txtMPG2.Location = New System.Drawing.Point(15, 88)
        Me.txtMPG2.Name = "txtMPG2"
        Me.txtMPG2.Size = New System.Drawing.Size(100, 20)
        Me.txtMPG2.TabIndex = 1
        '
        'txtGasCost
        '
        Me.txtGasCost.Location = New System.Drawing.Point(15, 134)
        Me.txtGasCost.Name = "txtGasCost"
        Me.txtGasCost.Size = New System.Drawing.Size(100, 20)
        Me.txtGasCost.TabIndex = 2
        '
        'txtYearlyMiles
        '
        Me.txtYearlyMiles.Location = New System.Drawing.Point(229, 54)
        Me.txtYearlyMiles.Name = "txtYearlyMiles"
        Me.txtYearlyMiles.Size = New System.Drawing.Size(100, 20)
        Me.txtYearlyMiles.TabIndex = 3
        '
        'txtYearsofdriving
        '
        Me.txtYearsofdriving.Location = New System.Drawing.Point(229, 118)
        Me.txtYearsofdriving.Name = "txtYearsofdriving"
        Me.txtYearsofdriving.Size = New System.Drawing.Size(100, 20)
        Me.txtYearsofdriving.TabIndex = 4
        '
        'lblMPG1
        '
        Me.lblMPG1.AutoSize = True
        Me.lblMPG1.Location = New System.Drawing.Point(12, 25)
        Me.lblMPG1.Name = "lblMPG1"
        Me.lblMPG1.Size = New System.Drawing.Size(178, 13)
        Me.lblMPG1.TabIndex = 7
        Me.lblMPG1.Text = "Please enter the MPG of the first car"
        '
        'lblMPG2
        '
        Me.lblMPG2.AutoSize = True
        Me.lblMPG2.Location = New System.Drawing.Point(12, 72)
        Me.lblMPG2.Name = "lblMPG2"
        Me.lblMPG2.Size = New System.Drawing.Size(197, 13)
        Me.lblMPG2.TabIndex = 12
        Me.lblMPG2.Text = "Please enter the MPG of the second car"
        '
        'lblCostofGas
        '
        Me.lblCostofGas.AutoSize = True
        Me.lblCostofGas.Location = New System.Drawing.Point(12, 118)
        Me.lblCostofGas.Name = "lblCostofGas"
        Me.lblCostofGas.Size = New System.Drawing.Size(139, 13)
        Me.lblCostofGas.TabIndex = 13
        Me.lblCostofGas.Text = "Please enter the cost of gas"
        '
        'lblyearlymiles
        '
        Me.lblyearlymiles.AutoSize = True
        Me.lblyearlymiles.Location = New System.Drawing.Point(226, 25)
        Me.lblyearlymiles.Name = "lblyearlymiles"
        Me.lblyearlymiles.Size = New System.Drawing.Size(137, 26)
        Me.lblyearlymiles.TabIndex = 14
        Me.lblyearlymiles.Text = "Please enter the amount of " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "miles you drive in a year"
        '
        'lblYearsofdriving
        '
        Me.lblYearsofdriving.AutoSize = True
        Me.lblYearsofdriving.Location = New System.Drawing.Point(226, 88)
        Me.lblYearsofdriving.Name = "lblYearsofdriving"
        Me.lblYearsofdriving.Size = New System.Drawing.Size(182, 26)
        Me.lblYearsofdriving.TabIndex = 15
        Me.lblYearsofdriving.Text = "Please enter the amount of " & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "years you plan to use the car 1 (1-10)"
        '
        'btnGO
        '
        Me.btnGO.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnGO.ForeColor = System.Drawing.Color.Black
        Me.btnGO.Location = New System.Drawing.Point(229, 159)
        Me.btnGO.Name = "btnGO"
        Me.btnGO.Size = New System.Drawing.Size(100, 41)
        Me.btnGO.TabIndex = 16
        Me.btnGO.Text = "GO"
        Me.btnGO.UseVisualStyleBackColor = False
        '
        'Gas
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Gray
        Me.ClientSize = New System.Drawing.Size(426, 226)
        Me.Controls.Add(Me.btnGO)
        Me.Controls.Add(Me.lblYearsofdriving)
        Me.Controls.Add(Me.lblyearlymiles)
        Me.Controls.Add(Me.lblCostofGas)
        Me.Controls.Add(Me.lblMPG2)
        Me.Controls.Add(Me.lblMPG1)
        Me.Controls.Add(Me.txtYearsofdriving)
        Me.Controls.Add(Me.txtYearlyMiles)
        Me.Controls.Add(Me.txtGasCost)
        Me.Controls.Add(Me.txtMPG2)
        Me.Controls.Add(Me.txtMPG1)
        Me.Name = "Gas"
        Me.Text = "Gas"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtMPG1 As TextBox
    Friend WithEvents txtMPG2 As TextBox
    Friend WithEvents txtGasCost As TextBox
    Friend WithEvents txtYearlyMiles As TextBox
    Friend WithEvents txtYearsofdriving As TextBox
    Friend WithEvents lblMPG1 As Label
    Friend WithEvents lblMPG2 As Label
    Friend WithEvents lblCostofGas As Label
    Friend WithEvents lblyearlymiles As Label
    Friend WithEvents lblYearsofdriving As Label
    Friend WithEvents btnGO As Button
End Class
