<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        lblWeight = New Label()
        lblHeight = New Label()
        lblBMIResult = New Label()
        lblBMIAnalysis = New Label()
        txtWeight = New TextBox()
        txtHeight = New TextBox()
        btnCalculateBMI = New Button()
        PictureBox1 = New PictureBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' lblWeight
        ' 
        lblWeight.AutoSize = True
        lblWeight.Location = New Point(164, 65)
        lblWeight.Name = "lblWeight"
        lblWeight.Size = New Size(50, 15)
        lblWeight.TabIndex = 0
        lblWeight.Text = "WEIGHT"
        ' 
        ' lblHeight
        ' 
        lblHeight.AutoSize = True
        lblHeight.Location = New Point(164, 119)
        lblHeight.Name = "lblHeight"
        lblHeight.Size = New Size(48, 15)
        lblHeight.TabIndex = 1
        lblHeight.Text = "HEIGHT"
        ' 
        ' lblBMIResult
        ' 
        lblBMIResult.AutoSize = True
        lblBMIResult.Location = New Point(502, 70)
        lblBMIResult.Name = "lblBMIResult"
        lblBMIResult.Size = New Size(69, 15)
        lblBMIResult.TabIndex = 2
        lblBMIResult.Text = "BMI RESULT"
        ' 
        ' lblBMIAnalysis
        ' 
        lblBMIAnalysis.AutoSize = True
        lblBMIAnalysis.Location = New Point(502, 106)
        lblBMIAnalysis.Name = "lblBMIAnalysis"
        lblBMIAnalysis.Size = New Size(83, 15)
        lblBMIAnalysis.TabIndex = 3
        lblBMIAnalysis.Text = "BMI ANALYSIS"
        ' 
        ' txtWeight
        ' 
        txtWeight.Location = New Point(238, 62)
        txtWeight.Name = "txtWeight"
        txtWeight.Size = New Size(100, 23)
        txtWeight.TabIndex = 4
        ' 
        ' txtHeight
        ' 
        txtHeight.Location = New Point(238, 119)
        txtHeight.Name = "txtHeight"
        txtHeight.Size = New Size(100, 23)
        txtHeight.TabIndex = 5
        ' 
        ' btnCalculateBMI
        ' 
        btnCalculateBMI.Location = New Point(357, 62)
        btnCalculateBMI.Name = "btnCalculateBMI"
        btnCalculateBMI.Size = New Size(129, 23)
        btnCalculateBMI.TabIndex = 6
        btnCalculateBMI.Text = "CALCULATE"
        btnCalculateBMI.UseVisualStyleBackColor = True
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.ButtonHighlight
        PictureBox1.Location = New Point(177, 148)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(789, 380)
        PictureBox1.TabIndex = 7
        PictureBox1.TabStop = False
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(990, 540)
        Controls.Add(PictureBox1)
        Controls.Add(btnCalculateBMI)
        Controls.Add(txtHeight)
        Controls.Add(txtWeight)
        Controls.Add(lblBMIAnalysis)
        Controls.Add(lblBMIResult)
        Controls.Add(lblHeight)
        Controls.Add(lblWeight)
        Name = "Form1"
        Text = "Form1"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblWeight As System.Windows.Forms.Label
    Friend WithEvents lblHeight As System.Windows.Forms.Label
    Friend WithEvents lblBMIResult As System.Windows.Forms.Label
    Friend WithEvents lblBMIAnalysis As System.Windows.Forms.Label
    Friend WithEvents txtWeight As System.Windows.Forms.TextBox
    Friend WithEvents txtHeight As System.Windows.Forms.TextBox
    Friend WithEvents btnCalculateBMI As System.Windows.Forms.Button
    Friend WithEvents PictureBox1 As PictureBox
End Class
