Option Strict On
'Andrew Stein
'3/9/2023
'The purpose of this program is to allow the user to enter characterists about a car and the program will calculate the sticker price
Public Class Form1
    Friend objCarInformation As UsersCarInformation
    Friend objCarInformationConvertable As CarInformationConvertable

    Dim strCarNumber As String
    Dim strCarYear As String
    Dim strMileage As String
    Dim strAvgPrice As String
    Dim strCarMake As String
    Dim strCarModel As String
    Dim strCarColor As String
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim intCarNumber As Integer

        Dim intCarYear As Integer
        Dim intMileage As Integer
        Dim decAvgPrice As Decimal

        Dim bolConvertable As Boolean
        Try
            'gets the values from the user for their person and adds it to the class
            'additionally validates data
            strCarNumber = (txtcarnumber.Text)
            strCarYear = (txtcaryear.Text)
            strMileage = (txtcarmileage.Text)
            strAvgPrice = (txtcaravgprice.Text)

            strCarMake = (txtcarmake.Text)
            strCarModel = (txtcarmodel.Text)
            intCarYear = Convert.ToInt32(strCarYear)
            intMileage = Convert.ToInt32(strMileage)
            intCarNumber = Convert.ToInt32(strCarNumber)
            decAvgPrice = Convert.ToDecimal(strAvgPrice)
            strCarColor = cmbcarcolor.SelectedIndex.ToString
            If radconvertabletrue.Checked Then
                bolConvertable = True
            Else
                bolConvertable = False
            End If
            If radconvertabletrue.Checked Then
                objCarInformationConvertable = New CarInformationConvertable(intCarNumber, strCarMake, strCarModel, intCarYear, intMileage, decAvgPrice, strCarColor, bolConvertable)
                'Calculates the sticker price and displays it to the user
                objCarInformationConvertable.FindStickerPrice()
                MsgBox("Your Car has a sticker price of: " & objCarInformationConvertable.ReturnStickerPrice().ToString("C"))
            Else
                objCarInformation = New UsersCarInformation(intCarNumber, strCarMake, strCarModel, intCarYear, intMileage, decAvgPrice, strCarColor)
                'Calculates the sticker price and displays it to the user
                objCarInformation.FindStickerPrice()
                MsgBox("Your Car has a sticker price of: " & objCarInformation.ReturnStickerPrice().ToString("C"))
            End If


            'Assigns the location that the stream writter is writting to
            Dim currentwritter As IO.StreamWriter = IO.File.AppendText("C:\Users\AndSte127\OneDrive - Berks Career & Technology Center\a_stein\UsedCarSales\Textfile")

            'writes the data about the car depending on if convertable
            If radconvertabletrue.Checked Then
                currentwritter.WriteLine(objCarInformationConvertable.ReturnCarNumber().ToString("C") + "," + objCarInformationConvertable.ReturnCarMake() + "," + objCarInformationConvertable.ReturnCarModel() + "," + objCarInformationConvertable.ReturnCarYear().ToString("C") + "," + objCarInformationConvertable.ReturnCarMilage().ToString("C") + "," + objCarInformationConvertable.ReturnStickerPrice().ToString("C"))
            Else
                currentwritter.WriteLine(objCarInformation.ReturnCarNumber().ToString("C") + "," + objCarInformation.ReturnCarMake() + "," + objCarInformation.ReturnCarModel() + "," + objCarInformation.ReturnCarYear().ToString("C") + "," + objCarInformation.ReturnCarMilage().ToString("C") + "," + objCarInformation.ReturnStickerPrice().ToString("C"))
            End If

            currentwritter.Close()

        Catch execption As FormatException
            MsgBox("Numeric Error, please enter a corrrect value")
        Catch execption As OverflowException
            MsgBox("Overflow Error, please enter a smaller value")
        Catch execption As SystemException
            MsgBox("Unknown Error, if issues continue please contact support")
        End Try
    End Sub
    Private Sub btnTextFile_Click(sender As Object, e As EventArgs) Handles btnTextFile.Click
        Me.Hide()
        ShowSavedTextFile.Show()
        'Opens second form showing the values stored in the txt file
    End Sub
    Private Sub ClearToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClearToolStripMenuItem.Click
        'clears the values in the textboxes
        txtcarnumber.Clear()
        txtcarmake.Clear()
        txtcarmodel.Clear()
        txtcaryear.Clear()
        txtcarmileage.Clear()
        txtcaravgprice.Clear()
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        'closes the program
        Close()
    End Sub

End Class
