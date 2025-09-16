Public Class Form1
    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim input As String = TextBox1.Text
            Dim age As Integer = Convert.ToInt32(input)

            If age < 0 Then
                Throw New Exception("Age cannot be negative.")
            End If

            MessageBox.Show("Your age is: " & age.ToString())

        Catch ex As FormatException
            MessageBox.Show("Invalid input. Please enter a number.")

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try


        Console.ReadLine()





    End Sub
End Class
