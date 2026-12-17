Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.UltraCombo1.DataSource = GetData()

        Me.UltraCombo1.DisplayLayout.Override.TipStyleCell = Infragistics.Win.UltraWinGrid.TipStyle.Show

    End Sub

    Function GetData() As DataTable
        Dim table As New DataTable

        table.Columns.Add("Col1", GetType(Integer))
        table.Columns.Add("Col2", GetType(String))
        table.Columns.Add("Col4", GetType(DateTime))

        table.Rows.Add(1, "text", DateTime.Now)
        table.Rows.Add(2, "text", DateTime.Now)
        table.Rows.Add(3, "text but this is long text in the cell", DateTime.Now)
        table.Rows.Add(4, "text", DateTime.Now)
        table.Rows.Add(5, "text", DateTime.Now)
        Return table
    End Function
End Class
