Public Class Form1
    Private Sub btnConvert_Click(sender As Object, e As EventArgs) Handles btnConvert.Click
        Try

            Dim input As String = txtInput.Text.Trim()


            Dim number As Integer = Convert.ToInt32(input)


            lblResult.Text = "Converted number: " & number
            lblResult.ForeColor = Color.Green

        Catch ex As FormatException

            lblResult.Text = "Invalid input! Please enter a valid number."
            lblResult.ForeColor = Color.Red
        End Try
    End Sub
End Class
