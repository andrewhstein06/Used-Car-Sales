'Andrew Stein
'3/14/2023
'The purpose of this class is to be used whenever the car is a convertable
Option Strict On
Public Class CarInformationConvertable
    Inherits UsersCarInformation

    Private bolIfConvertable_ As Boolean

    Sub New(ByVal intCarNumber As Integer, ByVal strCarMake As String, ByVal strCarModel As String, ByVal intCarYear As Integer, ByVal intMileage As Integer, ByVal decAvgPrice As Decimal, ByVal strCarColor As String, ByVal bolConvertable As Boolean)
        MyBase.New(intCarNumber, strCarMake, strCarModel, intCarYear, intMileage, decAvgPrice, strCarColor)
        intCarNumber_ = intCarNumber
        strCarMake_ = strCarMake
        strCarModel_ = strCarModel
        intCarYear_ = intCarYear
        intMileage_ = intMileage
        decAvgPrice_ = decAvgPrice
        strCarColor_ = strCarColor
        bolIfConvertable_ = bolConvertable
    End Sub
    Public Overrides Sub FindStickerPrice()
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
        'addes %26 because it's a convertable
        decStickerPrice_ += decStickerPrice_ * 0.26D

    End Sub
    Public Overrides Function ReturnStickerPrice() As Double
        Return (decStickerPrice_)
    End Function
    Public Overrides Function ReturnCarNumber() As Double
        Return (intCarNumber_)
    End Function
    Public Overrides Function ReturnCarMake() As String
        Return (strCarMake_)
    End Function
    Public Overrides Function ReturnCarModel() As String
        Return (strCarModel_)
    End Function
    Public Overrides Function ReturnCarYear() As Double
        Return (intCarYear_)
    End Function
    Public Overrides Function ReturnCarMilage() As Double
        Return (intMileage_)
    End Function
End Class
