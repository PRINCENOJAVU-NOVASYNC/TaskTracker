Public Class Form1

    ' Add task to the list
    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Dim txtTask As Object = Nothing

        If txtTask.Text.Trim() <> "" Then
            lstTasks.Items.Add(txtTask.Text.Trim())
            txtTask.Clear()
        Else
            MessageBox.Show("Please enter a task before adding.", "Input Required")
        End If
    End Sub

    ' Remove selected task
    Private Sub btnRemove_Click(sender As Object, e As EventArgs) Handles btnRemove.Click
        If lstTasks.SelectedIndex >= 0 Then
            lstTasks.Items.RemoveAt(lstTasks.SelectedIndex)
        Else
            MessageBox.Show("Select a task to remove.", "No Selection")
        End If
    End Sub

End Class