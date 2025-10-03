'Andrew Stein
'3/9/2023
'The purpose of this class is to save the characteristcs of the car that the user wants
Option Strict On
Public Class UsersCarInformation
    Protected intCarNumber_ As Integer
    Protected strCarMake_ As String
    Protected strCarModel_ As String
    Protected intCarYear_ As Integer
    Protected intMileage_ As Integer
    Protected decAvgPrice_ As Decimal
    Protected strCarColor_ As String
    Protected decStickerPrice_ As Decimal

    Protected Const decBlackCar As Decimal = 0.15D
    Protected Const decDarkGreyCar As Decimal = 0.21D
    Protected Const decRedCar As Decimal = 0.09D

    Sub New(ByVal intCarNumber As Integer, ByVal strCarMake As String, ByVal strCarModel As String, ByVal intCarYear As Integer, ByVal intMileage As Integer, ByVal decAvgPrice As Decimal, ByVal strCarColor As String)
        'Constructor
        'reasigns the values in the class to the ones from the user
        intCarNumber_ = intCarNumber
        strCarMake_ = strCarMake
        strCarModel_ = strCarModel
        intCarYear_ = intCarYear
        intMileage_ = intMileage
        decAvgPrice_ = decAvgPrice
        strCarColor_ = strCarColor
    End Sub
    Public Overridable Sub FindStickerPrice()
        'finds sticker price
        decStickerPrice_ = decAvgPrice_
        'changes the value depending on the color of the car
        If strCarColor_ = "0" Then
            decStickerPrice_ -= decStickerPrice_ * decBlackCar
        ElseIf strCarColor_ = "1" Then
            decStickerPrice_ += decStickerPrice_ * decDarkGreyCar
        ElseIf strCarColor_ = "2" Then
            decStickerPrice_ += decStickerPrice_ * decRedCar
        End If
    End Sub
    Public Overridable Function ReturnStickerPrice() As Double
        Return (decStickerPrice_)
    End Function
    Public Overridable Function ReturnCarNumber() As Double
        Return (intCarNumber_)
    End Function
    Public Overridable Function ReturnCarMake() As String
        Return (strCarMake_)
    End Function
    Public Overridable Function ReturnCarModel() As String
        Return (strCarModel_)
    End Function
    Public Overridable Function ReturnCarYear() As Double
        Return (intCarYear_)
    End Function
    Public Overridable Function ReturnCarMilage() As Double
        Return (intMileage_)
    End Function
End Class

'Input:
'1723628405, Ford, F-150, 2016, 73,940, 38,999, Black, No
'
'Output:
'33,149.15
'
'Input:
'0407234089, Audi, A4, 2008, 48,463, 12,999, Red, Yes
'
'Output:
'17,852.83
'
'Input:
'0925760347, Lexus, IS 300, 2018, 128,485, 18,999, Dark Blue, No
'
'Output:
'18,999