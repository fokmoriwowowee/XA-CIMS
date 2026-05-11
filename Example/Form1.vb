Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnCalculateBMI_Click(sender As Object, e As EventArgs) Handles btnCalculateBMI.Click
        Dim weight As Double
        Dim height As Double
        Dim bmi As Double

        If Double.TryParse(txtWeight.Text, weight) AndAlso Double.TryParse(txtHeight.Text, height) Then
            bmi = weight / (height * height)

            lblBMIResult.Text = $"BMI Result: {bmi:F2}"

            If bmi < 18.5 Then
                lblBMIAnalysis.Text = "BMI Analysis: Underweight"
            ElseIf bmi >= 18.5 AndAlso bmi < 24.9 Then
                lblBMIAnalysis.Text = "BMI Analysis: Normal weight"
            ElseIf bmi >= 25 AndAlso bmi < 29.9 Then
                lblBMIAnalysis.Text = "BMI Analysis: Overweight"
            Else
                lblBMIAnalysis.Text = "BMI Analysis: Obesity"
            End If
        Else
            MessageBox.Show("Please enter valid numeric values for weight and height.")
        End If
    End Sub


    Private Sub PictureBox1_Paint(ByVal sender As Object, ByVal e As PaintEventArgs) Handles PictureBox1.Paint
        ' Sample data (replace with your actual data)
        Dim malePopulation() As Integer = {30, 25, 28, 35, 33, 29, 31} ' Male population for years 2024-2030
        Dim femalePopulation() As Integer = {28, 32, 30, 31, 29, 27, 30} ' Female population for years 2024-2030
        Dim yearLabels() As String = {"2024", "2025", "2026", "2027", "2028", "2029", "2030"} ' Year labels 2024-2030

        ' Define bar width, spacing, and margin
        Dim barWidth As Integer = 15 ' Reduced bar width for smaller bars
        Dim barSpacing As Integer = 15 ' Adjusted spacing between bars for a closer arrangement
        Dim marginX As Single = 25 ' Increased margin for better visibility
        Dim marginY As Single = 25 ' Increased margin for better visibility

        ' Calculate total width for both bars considering spacing
        Dim totalBarWidth As Single = CSng(barWidth * 2 + barSpacing)

        ' Calculate maximum population for bar height scaling
        Dim maxPopulation As Integer = Math.Max(malePopulation.Max(), femalePopulation.Max())

        ' Calculate chart area height based on maximum population and desired bar height
        Dim chartHeight As Single = CSng(PictureBox1.Height - marginY - 50) ' Adjusted for larger margins and labels

        ' Define colors for bars and text
        Dim maleBarColor As Color = Color.FromArgb(65, 105, 225) ' RoyalBlue
        Dim femaleBarColor As Color = Color.FromArgb(255, 105, 180) ' HotPink
        Dim textColor As Color = Color.Black
        Dim legendFont As New Font("Arial", 8)

        ' Loop through years (assuming same length for male and female data)
        For i As Integer = 0 To malePopulation.Length - 1
            Dim xPosition As Single = CSng(marginX + i * totalBarWidth) ' Calculate X position for each bar pair
            Dim maleBarHeight As Single = CSng((malePopulation(i) / maxPopulation) * chartHeight) ' Calculate bar height based on population
            Dim femaleBarHeight As Single = CSng((femalePopulation(i) / maxPopulation) * chartHeight) ' Calculate bar height based on population

            ' Draw male bar
            e.Graphics.FillRectangle(New SolidBrush(maleBarColor), xPosition, CSng(PictureBox1.Height - marginY - maleBarHeight), barWidth, maleBarHeight)
            ' Draw male count text
            e.Graphics.DrawString(malePopulation(i).ToString(), legendFont, New SolidBrush(textColor), CSng(xPosition + (barWidth / 2) - 8), CSng(PictureBox1.Height - marginY - maleBarHeight - 20))

            ' Draw female bar with adjusted spacing
            e.Graphics.FillRectangle(New SolidBrush(femaleBarColor), CSng(xPosition + barSpacing), CSng(PictureBox1.Height - marginY - femaleBarHeight), barWidth, femaleBarHeight)
            ' Draw female count text
            e.Graphics.DrawString(femalePopulation(i).ToString(), legendFont, New SolidBrush(textColor), CSng(xPosition + barSpacing + (barWidth / 2) - 8), CSng(PictureBox1.Height - marginY - femaleBarHeight - 20))

            ' Draw year label centered below the bars
            Dim labelX As Single = CSng(xPosition + (totalBarWidth / 2) - (e.Graphics.MeasureString(yearLabels(i), legendFont).Width / 2))
            Dim labelY As Single = CSng(PictureBox1.Height - marginY + 10)
            e.Graphics.DrawString(yearLabels(i), legendFont, New SolidBrush(textColor), labelX, labelY)
        Next
    End Sub



























End Class
