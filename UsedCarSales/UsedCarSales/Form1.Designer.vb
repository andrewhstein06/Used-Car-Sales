<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.txtcarnumber = New System.Windows.Forms.TextBox()
        Me.txtcarmake = New System.Windows.Forms.TextBox()
        Me.txtcarmodel = New System.Windows.Forms.TextBox()
        Me.txtcaryear = New System.Windows.Forms.TextBox()
        Me.txtcarmileage = New System.Windows.Forms.TextBox()
        Me.txtcaravgprice = New System.Windows.Forms.TextBox()
        Me.cmbcarcolor = New System.Windows.Forms.ComboBox()
        Me.radconvertabletrue = New System.Windows.Forms.RadioButton()
        Me.gbxconvertable = New System.Windows.Forms.GroupBox()
        Me.radconvertablefalse = New System.Windows.Forms.RadioButton()
        Me.lblName = New System.Windows.Forms.Label()
        Me.lblCarMake = New System.Windows.Forms.Label()
        Me.lblCarModel = New System.Windows.Forms.Label()
        Me.lblCarYear = New System.Windows.Forms.Label()
        Me.lblCarsMileage = New System.Windows.Forms.Label()
        Me.lblAveragePrice = New System.Windows.Forms.Label()
        Me.btnSave = New System.Windows.Forms.Button()
        Me.btnTextFile = New System.Windows.Forms.Button()
        Me.lblCarColor = New System.Windows.Forms.Label()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ClearToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.CloseToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.SaveFileDialog1 = New System.Windows.Forms.SaveFileDialog()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.gbxconvertable.SuspendLayout()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtcarnumber
        '
        Me.txtcarnumber.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtcarnumber.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcarnumber.Location = New System.Drawing.Point(83, 39)
        Me.txtcarnumber.Name = "txtcarnumber"
        Me.txtcarnumber.Size = New System.Drawing.Size(100, 21)
        Me.txtcarnumber.TabIndex = 0
        '
        'txtcarmake
        '
        Me.txtcarmake.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtcarmake.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcarmake.Location = New System.Drawing.Point(83, 63)
        Me.txtcarmake.Name = "txtcarmake"
        Me.txtcarmake.Size = New System.Drawing.Size(100, 21)
        Me.txtcarmake.TabIndex = 1
        '
        'txtcarmodel
        '
        Me.txtcarmodel.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtcarmodel.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcarmodel.Location = New System.Drawing.Point(83, 87)
        Me.txtcarmodel.Name = "txtcarmodel"
        Me.txtcarmodel.Size = New System.Drawing.Size(100, 21)
        Me.txtcarmodel.TabIndex = 2
        '
        'txtcaryear
        '
        Me.txtcaryear.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtcaryear.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcaryear.Location = New System.Drawing.Point(83, 111)
        Me.txtcaryear.Name = "txtcaryear"
        Me.txtcaryear.Size = New System.Drawing.Size(100, 21)
        Me.txtcaryear.TabIndex = 3
        '
        'txtcarmileage
        '
        Me.txtcarmileage.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtcarmileage.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcarmileage.Location = New System.Drawing.Point(83, 135)
        Me.txtcarmileage.Name = "txtcarmileage"
        Me.txtcarmileage.Size = New System.Drawing.Size(100, 21)
        Me.txtcarmileage.TabIndex = 4
        '
        'txtcaravgprice
        '
        Me.txtcaravgprice.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.txtcaravgprice.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtcaravgprice.Location = New System.Drawing.Point(83, 159)
        Me.txtcaravgprice.Name = "txtcaravgprice"
        Me.txtcaravgprice.Size = New System.Drawing.Size(100, 21)
        Me.txtcaravgprice.TabIndex = 5
        '
        'cmbcarcolor
        '
        Me.cmbcarcolor.BackColor = System.Drawing.Color.FromArgb(CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(224, Byte), Integer))
        Me.cmbcarcolor.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmbcarcolor.ForeColor = System.Drawing.Color.Black
        Me.cmbcarcolor.FormattingEnabled = True
        Me.cmbcarcolor.Items.AddRange(New Object() {"Black (15% discount)", "Dark Gray (21% surcharge)", "Red (9% surcharge)", "Orange", "Yellow", "Light Blue", "Dark Blue", "Brown", "White", "Gray", "Silver", "Forest Green", "Light Green", "Matte Black", "Cream", "Tan", "Blond"})
        Me.cmbcarcolor.Location = New System.Drawing.Point(202, 57)
        Me.cmbcarcolor.Name = "cmbcarcolor"
        Me.cmbcarcolor.Size = New System.Drawing.Size(156, 21)
        Me.cmbcarcolor.TabIndex = 6
        '
        'radconvertabletrue
        '
        Me.radconvertabletrue.AutoSize = True
        Me.radconvertabletrue.Location = New System.Drawing.Point(6, 18)
        Me.radconvertabletrue.Name = "radconvertabletrue"
        Me.radconvertabletrue.Size = New System.Drawing.Size(145, 17)
        Me.radconvertabletrue.TabIndex = 7
        Me.radconvertabletrue.Text = "Yes (26% surcharge)"
        Me.radconvertabletrue.UseVisualStyleBackColor = True
        '
        'gbxconvertable
        '
        Me.gbxconvertable.BackColor = System.Drawing.Color.Silver
        Me.gbxconvertable.Controls.Add(Me.radconvertablefalse)
        Me.gbxconvertable.Controls.Add(Me.radconvertabletrue)
        Me.gbxconvertable.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.gbxconvertable.Location = New System.Drawing.Point(202, 87)
        Me.gbxconvertable.Name = "gbxconvertable"
        Me.gbxconvertable.Size = New System.Drawing.Size(156, 69)
        Me.gbxconvertable.TabIndex = 8
        Me.gbxconvertable.TabStop = False
        Me.gbxconvertable.Text = "Convertable?"
        '
        'radconvertablefalse
        '
        Me.radconvertablefalse.AutoSize = True
        Me.radconvertablefalse.Checked = True
        Me.radconvertablefalse.Location = New System.Drawing.Point(6, 39)
        Me.radconvertablefalse.Name = "radconvertablefalse"
        Me.radconvertablefalse.Size = New System.Drawing.Size(42, 17)
        Me.radconvertablefalse.TabIndex = 9
        Me.radconvertablefalse.TabStop = True
        Me.radconvertablefalse.Text = "No"
        Me.radconvertablefalse.UseVisualStyleBackColor = True
        '
        'lblName
        '
        Me.lblName.AutoSize = True
        Me.lblName.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblName.Location = New System.Drawing.Point(7, 39)
        Me.lblName.Name = "lblName"
        Me.lblName.Size = New System.Drawing.Size(76, 13)
        Me.lblName.TabIndex = 9
        Me.lblName.Text = "Car Number"
        '
        'lblCarMake
        '
        Me.lblCarMake.AutoSize = True
        Me.lblCarMake.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCarMake.Location = New System.Drawing.Point(7, 63)
        Me.lblCarMake.Name = "lblCarMake"
        Me.lblCarMake.Size = New System.Drawing.Size(62, 13)
        Me.lblCarMake.TabIndex = 10
        Me.lblCarMake.Text = "Car Make"
        '
        'lblCarModel
        '
        Me.lblCarModel.AutoSize = True
        Me.lblCarModel.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCarModel.Location = New System.Drawing.Point(7, 87)
        Me.lblCarModel.Name = "lblCarModel"
        Me.lblCarModel.Size = New System.Drawing.Size(67, 13)
        Me.lblCarModel.TabIndex = 11
        Me.lblCarModel.Text = "Car Model"
        '
        'lblCarYear
        '
        Me.lblCarYear.AutoSize = True
        Me.lblCarYear.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCarYear.Location = New System.Drawing.Point(7, 111)
        Me.lblCarYear.Name = "lblCarYear"
        Me.lblCarYear.Size = New System.Drawing.Size(34, 13)
        Me.lblCarYear.TabIndex = 12
        Me.lblCarYear.Text = "Year"
        '
        'lblCarsMileage
        '
        Me.lblCarsMileage.AutoSize = True
        Me.lblCarsMileage.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCarsMileage.Location = New System.Drawing.Point(7, 135)
        Me.lblCarsMileage.Name = "lblCarsMileage"
        Me.lblCarsMileage.Size = New System.Drawing.Size(52, 13)
        Me.lblCarsMileage.TabIndex = 13
        Me.lblCarsMileage.Text = "Mileage"
        '
        'lblAveragePrice
        '
        Me.lblAveragePrice.AutoSize = True
        Me.lblAveragePrice.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAveragePrice.Location = New System.Drawing.Point(7, 159)
        Me.lblAveragePrice.Name = "lblAveragePrice"
        Me.lblAveragePrice.Size = New System.Drawing.Size(68, 13)
        Me.lblAveragePrice.TabIndex = 14
        Me.lblAveragePrice.Text = "Avg. Price"
        '
        'btnSave
        '
        Me.btnSave.BackColor = System.Drawing.Color.CornflowerBlue
        Me.btnSave.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnSave.Location = New System.Drawing.Point(41, 194)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Size = New System.Drawing.Size(122, 33)
        Me.btnSave.TabIndex = 15
        Me.btnSave.Text = "Find Sticker Price "
        Me.btnSave.UseVisualStyleBackColor = False
        '
        'btnTextFile
        '
        Me.btnTextFile.BackColor = System.Drawing.Color.OliveDrab
        Me.btnTextFile.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnTextFile.Location = New System.Drawing.Point(188, 194)
        Me.btnTextFile.Name = "btnTextFile"
        Me.btnTextFile.Size = New System.Drawing.Size(110, 33)
        Me.btnTextFile.TabIndex = 16
        Me.btnTextFile.Text = "Open Text File"
        Me.btnTextFile.UseVisualStyleBackColor = False
        '
        'lblCarColor
        '
        Me.lblCarColor.AutoSize = True
        Me.lblCarColor.Font = New System.Drawing.Font("Mongolian Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCarColor.Location = New System.Drawing.Point(201, 39)
        Me.lblCarColor.Name = "lblCarColor"
        Me.lblCarColor.Size = New System.Drawing.Size(63, 13)
        Me.lblCarColor.TabIndex = 17
        Me.lblCarColor.Text = "Car Color"
        '
        'MenuStrip1
        '
        Me.MenuStrip1.BackColor = System.Drawing.Color.Gray
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(363, 24)
        Me.MenuStrip1.TabIndex = 18
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ClearToolStripMenuItem, Me.CloseToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "File"
        '
        'ClearToolStripMenuItem
        '
        Me.ClearToolStripMenuItem.BackColor = System.Drawing.Color.Gray
        Me.ClearToolStripMenuItem.Name = "ClearToolStripMenuItem"
        Me.ClearToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.ClearToolStripMenuItem.Text = "Clear"
        '
        'CloseToolStripMenuItem
        '
        Me.CloseToolStripMenuItem.BackColor = System.Drawing.Color.Gray
        Me.CloseToolStripMenuItem.Name = "CloseToolStripMenuItem"
        Me.CloseToolStripMenuItem.Size = New System.Drawing.Size(103, 22)
        Me.CloseToolStripMenuItem.Text = "Close"
        '
        'OpenFileDialog1
        '
        Me.OpenFileDialog1.FileName = "OpenFileDialog1"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Silver
        Me.ClientSize = New System.Drawing.Size(363, 239)
        Me.Controls.Add(Me.lblCarColor)
        Me.Controls.Add(Me.btnTextFile)
        Me.Controls.Add(Me.btnSave)
        Me.Controls.Add(Me.lblAveragePrice)
        Me.Controls.Add(Me.lblCarsMileage)
        Me.Controls.Add(Me.lblCarYear)
        Me.Controls.Add(Me.lblCarModel)
        Me.Controls.Add(Me.lblCarMake)
        Me.Controls.Add(Me.lblName)
        Me.Controls.Add(Me.gbxconvertable)
        Me.Controls.Add(Me.cmbcarcolor)
        Me.Controls.Add(Me.txtcaravgprice)
        Me.Controls.Add(Me.txtcarmileage)
        Me.Controls.Add(Me.txtcaryear)
        Me.Controls.Add(Me.txtcarmodel)
        Me.Controls.Add(Me.txtcarmake)
        Me.Controls.Add(Me.txtcarnumber)
        Me.Controls.Add(Me.MenuStrip1)
        Me.Font = New System.Drawing.Font("Microsoft Yi Baiti", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "Form1"
        Me.Text = "Used Car Sales"
        Me.gbxconvertable.ResumeLayout(False)
        Me.gbxconvertable.PerformLayout()
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents txtcarnumber As TextBox
    Friend WithEvents txtcarmake As TextBox
    Friend WithEvents txtcarmodel As TextBox
    Friend WithEvents txtcaryear As TextBox
    Friend WithEvents txtcarmileage As TextBox
    Friend WithEvents txtcaravgprice As TextBox
    Friend WithEvents cmbcarcolor As ComboBox
    Friend WithEvents radconvertabletrue As RadioButton
    Friend WithEvents gbxconvertable As GroupBox
    Friend WithEvents radconvertablefalse As RadioButton
    Friend WithEvents lblName As Label
    Friend WithEvents lblCarMake As Label
    Friend WithEvents lblCarModel As Label
    Friend WithEvents lblCarYear As Label
    Friend WithEvents lblCarsMileage As Label
    Friend WithEvents lblAveragePrice As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnTextFile As Button
    Friend WithEvents lblCarColor As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ClearToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CloseToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents SaveFileDialog1 As SaveFileDialog
    Friend WithEvents OpenFileDialog1 As OpenFileDialog
End Class
