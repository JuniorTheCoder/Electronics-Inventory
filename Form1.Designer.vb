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
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtNewItem = New System.Windows.Forms.TextBox()
        Me.btnAddItem = New System.Windows.Forms.Button()
        Me.btnLoadInventory = New System.Windows.Forms.Button()
        Me.btnSaveInventory = New System.Windows.Forms.Button()
        Me.btnClearInventory = New System.Windows.Forms.Button()
        Me.btnAddSale = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtSaleDetails = New System.Windows.Forms.TextBox()
        Me.lstInventory = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(134, 311)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(246, 20)
        Me.TextBox1.TabIndex = 0
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(326, 118)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(0, 13)
        Me.Label1.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(9, 314)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(82, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Inventory Items:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(9, 351)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(102, 13)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "New Inventory Item:"
        '
        'txtNewItem
        '
        Me.txtNewItem.Location = New System.Drawing.Point(134, 348)
        Me.txtNewItem.Name = "txtNewItem"
        Me.txtNewItem.Size = New System.Drawing.Size(246, 20)
        Me.txtNewItem.TabIndex = 4
        '
        'btnAddItem
        '
        Me.btnAddItem.Location = New System.Drawing.Point(12, 261)
        Me.btnAddItem.Name = "btnAddItem"
        Me.btnAddItem.Size = New System.Drawing.Size(119, 23)
        Me.btnAddItem.TabIndex = 5
        Me.btnAddItem.Text = "Add Item"
        Me.btnAddItem.UseVisualStyleBackColor = True
        '
        'btnLoadInventory
        '
        Me.btnLoadInventory.Location = New System.Drawing.Point(152, 261)
        Me.btnLoadInventory.Name = "btnLoadInventory"
        Me.btnLoadInventory.Size = New System.Drawing.Size(121, 23)
        Me.btnLoadInventory.TabIndex = 6
        Me.btnLoadInventory.Text = "Load Inventory"
        Me.btnLoadInventory.UseVisualStyleBackColor = True
        '
        'btnSaveInventory
        '
        Me.btnSaveInventory.Location = New System.Drawing.Point(304, 261)
        Me.btnSaveInventory.Name = "btnSaveInventory"
        Me.btnSaveInventory.Size = New System.Drawing.Size(103, 23)
        Me.btnSaveInventory.TabIndex = 7
        Me.btnSaveInventory.Text = "Save Inventory"
        Me.btnSaveInventory.UseVisualStyleBackColor = True
        '
        'btnClearInventory
        '
        Me.btnClearInventory.Location = New System.Drawing.Point(450, 261)
        Me.btnClearInventory.Name = "btnClearInventory"
        Me.btnClearInventory.Size = New System.Drawing.Size(126, 23)
        Me.btnClearInventory.TabIndex = 8
        Me.btnClearInventory.Text = "Clear Inventory"
        Me.btnClearInventory.UseVisualStyleBackColor = True
        '
        'btnAddSale
        '
        Me.btnAddSale.Location = New System.Drawing.Point(621, 261)
        Me.btnAddSale.Name = "btnAddSale"
        Me.btnAddSale.Size = New System.Drawing.Size(97, 23)
        Me.btnAddSale.TabIndex = 9
        Me.btnAddSale.Text = "Add Sale"
        Me.btnAddSale.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(9, 388)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(66, 13)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Sale Details:"
        '
        'txtSaleDetails
        '
        Me.txtSaleDetails.Location = New System.Drawing.Point(134, 385)
        Me.txtSaleDetails.Name = "txtSaleDetails"
        Me.txtSaleDetails.Size = New System.Drawing.Size(246, 20)
        Me.txtSaleDetails.TabIndex = 12
        '
        'lstInventory
        '
        Me.lstInventory.Dock = System.Windows.Forms.DockStyle.Top
        Me.lstInventory.FormattingEnabled = True
        Me.lstInventory.Location = New System.Drawing.Point(0, 0)
        Me.lstInventory.Name = "lstInventory"
        Me.lstInventory.Size = New System.Drawing.Size(726, 238)
        Me.lstInventory.TabIndex = 10
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(726, 415)
        Me.Controls.Add(Me.txtSaleDetails)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lstInventory)
        Me.Controls.Add(Me.btnAddSale)
        Me.Controls.Add(Me.btnClearInventory)
        Me.Controls.Add(Me.btnSaveInventory)
        Me.Controls.Add(Me.btnLoadInventory)
        Me.Controls.Add(Me.btnAddItem)
        Me.Controls.Add(Me.txtNewItem)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.TextBox1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents TextBox1 As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtNewItem As System.Windows.Forms.TextBox
    Friend WithEvents btnAddItem As System.Windows.Forms.Button
    Friend WithEvents btnLoadInventory As System.Windows.Forms.Button
    Friend WithEvents btnSaveInventory As System.Windows.Forms.Button
    Friend WithEvents btnClearInventory As System.Windows.Forms.Button
    Friend WithEvents btnAddSale As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtSaleDetails As System.Windows.Forms.TextBox
    Friend WithEvents lstInventory As System.Windows.Forms.ListBox

End Class
