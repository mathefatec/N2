Imports System.Windows.Forms
Imports System.Data
Imports System.Globalization

Public Class frm_relat_pedidos

    Private dao As New PedidoDAO()



    Private Sub CarregarRelatorio()
        Try
            Dim dadosRelatorio As DataTable = dao.ObterRelatorioPedidos()

            dgv_pedidos.AutoGenerateColumns = False
            dgv_pedidos.ReadOnly = True


            cln_produto.DataPropertyName = "Vendedor"
            cln_qtd_peso.DataPropertyName = "Valor_Total"
            cln_qtd_peso.DefaultCellStyle.Format = "C2"


            cln_cobertura.DataPropertyName = "Cliente"


            cln_recheio.DataPropertyName = "Data_Entrega"
            cln_recheio.DefaultCellStyle.Format = "d"


            cln_observacao.DataPropertyName = "Status_ID"


            cln_data.DataPropertyName = "Data_Entrega"


            dgv_pedidos.DataSource = dadosRelatorio

            dgv_pedidos.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells)

            If dadosRelatorio.Rows.Count = 0 Then
                MessageBox.Show("Nenhum pedido encontrado. Realize um registro primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Erro ao carregar o relatório de pedidos: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub frm_relat_pedidos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CarregarRelatorio()
    End Sub

End Class