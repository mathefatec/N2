Imports System.Windows.Forms
Imports System.Data
Imports System.Globalization

Public Class frm_relat_estoque

    Private dao As New EstoqueDAO()

    Private Sub CarregarRelatorio()
        Try
            Dim dadosRelatorio As DataTable = dao.ObterRelatorioEstoque()

            dgv_relat_estoque.Rows.Clear()
            dgv_relat_estoque.AutoGenerateColumns = False

            cln_produto.DataPropertyName = "nome_ing"


            cln_quantidade.DataPropertyName = "quant_atual"
            cln_quantidade.DefaultCellStyle.Format = "N2"


            cln_valor.DataPropertyName = "valor"
            cln_valor.DefaultCellStyle.Format = "C2"


            dgv_relat_estoque.DataSource = dadosRelatorio

            dgv_relat_estoque.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)
            dgv_relat_estoque.ReadOnly = True

            If dadosRelatorio.Rows.Count = 0 Then
                MessageBox.Show("Nenhum item encontrado no estoque.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Erro ao carregar o relatório: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frm_relat_estoque_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CarregarRelatorio()
    End Sub

End Class