Imports System.Windows.Forms
Imports System.Data

Public Class frm_relat_clientes

    Private dao As New ClienteDAO()

    Private Sub CarregarRelatorio()
        Try

            Dim dadosRelatorio As DataTable = dao.ObterRelatorioClientes()


            dgv_clientes.DataSource = dadosRelatorio

            dgv_clientes.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)
            dgv_clientes.ReadOnly = True

            If dadosRelatorio.Rows.Count = 0 Then
                MessageBox.Show("Nenhum cliente encontrado no cadastro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Erro ao carregar o relatório de clientes: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frm_relat_clientes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CarregarRelatorio()
    End Sub

End Class