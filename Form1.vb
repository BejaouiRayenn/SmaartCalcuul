Public Class Form1
    Dim input As String = ""
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
    Private Sub btn_click(sender As Object, e As EventArgs) Handles Btn0.Click, Btn1.Click, Btn2.Click, Btn3.Click, Btn4.Click, Btn5.Click, Btn6.Click, Btn7.Click, Btn8.Click, Btn9.Click, BtnAddition.Click, BtnDivision.Click, BtnSoustraction.Click, BtnMultiplication.Click, BtnDecimal.Click
        Dim btn As Button = CType(sender, Button)
        input &= btn.Text
        TxtRes.Text = input
    End Sub

    Private Sub BtnEgale_Click(sender As Object, e As EventArgs) Handles BtnEgale.Click
        Try
            Dim resultat = New DataTable().Compute(input.Replace("*", "*").Replace("/", "/"), Nothing)
            TxtRes.Text = resultat.ToString()
            input = resultat.ToString
        Catch ex As Exception
            TxtRes.Text = "Error"
            input = ""
        End Try
    End Sub

    Private Sub BtnEfacer_Click(sender As Object, e As EventArgs) Handles BtnEfacer.Click
        input = ""
        TxtRes.Clear()
    End Sub
End Class
