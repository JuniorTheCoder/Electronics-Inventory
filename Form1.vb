Imports System.IO

Public Class Form1
    Private Sub btnLoadInventory_Click(sender As Object, e As EventArgs) Handles btnLoadInventory.Click
        Try
            ' Load inventory from a file
            Dim filePath As String = "inventory.txt"
            If File.Exists(filePath) Then
                lstInventory.Items.Clear()
                Dim lines() As String = File.ReadAllLines(filePath)
                lstInventory.Items.AddRange(lines)
            Else
                MessageBox.Show("Inventory file not found.")
            End If
        Catch ex As Exception
            MessageBox.Show("Error loading inventory: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSaveInventory_Click(sender As Object, e As EventArgs) Handles btnSaveInventory.Click
        Try
            ' Save inventory to a file
            Dim filePath As String = "inventory.txt"
            Dim items As New List(Of String)
            For Each item In lstInventory.Items
                items.Add(item.ToString())
            Next
            File.WriteAllLines(filePath, items)
            MessageBox.Show("Inventory saved successfully.")
        Catch ex As Exception
            MessageBox.Show("Error saving inventory: " & ex.Message)
        End Try
    End Sub

    Private Sub btnClearInventory_Click(sender As Object, e As EventArgs) Handles btnClearInventory.Click
        ' Clear the ListBox
        lstInventory.Items.Clear()
    End Sub

    Private Sub btnAddItem_Click(sender As Object, e As EventArgs) Handles btnAddItem.Click
        ' Add new inventory item
        Dim newItem As String = txtNewItem.Text.Trim()
        If Not String.IsNullOrWhiteSpace(newItem) Then
            lstInventory.Items.Add(newItem)
            txtNewItem.Clear()
            MessageBox.Show("Item added successfully.")
        Else
            MessageBox.Show("Please enter an inventory item.")
        End If
    End Sub

    Private Sub btnAddSale_Click(sender As Object, e As EventArgs) Handles btnAddSale.Click
        ' Add sale details
        Dim saleDetails As String = txtSaleDetails.Text.Trim()
        If Not String.IsNullOrWhiteSpace(saleDetails) Then
            MessageBox.Show("Sale added: " & saleDetails)
            txtSaleDetails.Clear()
        Else
            MessageBox.Show("Please enter sale details.")
        End If
    End Sub
End Class