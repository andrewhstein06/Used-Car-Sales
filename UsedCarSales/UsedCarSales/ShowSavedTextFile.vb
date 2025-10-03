'Andrew Stein
'3/10/2023
'The purpose of this form is to allow the user to veiw the cars they have saved into their text file
Option Strict On
Public Class ShowSavedTextFile
    Dim intscrollcounter As Integer = 0
    Private Sub ShowSavedTextFile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'select file and send data to second form
        'opens the file and runs the constructer
        Dim currentreader As New System.IO.StreamReader("C:\Users\AndSte127\OneDrive - Berks Career & Technology Center\a_stein\UsedCarSales\Textfile")

        Dim strcurrentrecord As String
        Dim intaccumulator As Integer

        'reads the data from the file into the structure
        strcurrentrecord = currentreader.ReadLine
        Do Until strcurrentrecord = Nothing
            lstOutput.Items.Add(strcurrentrecord)
            intaccumulator += 1
            strcurrentrecord = currentreader.ReadLine
        Loop
        currentreader.Close()
    End Sub
    Private Sub ReturnToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReturnToolStripMenuItem.Click
        Form1.Show()
        Me.Close()
    End Sub
    Private Sub CloseToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CloseToolStripMenuItem.Click
        Form1.Close()
        Close()
    End Sub
End Class