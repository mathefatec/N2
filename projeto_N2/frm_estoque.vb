Imports System.Windows.Forms
Imports System.Data
Imports MySql.Data.MySqlClient ' Necessário para o DAO

Public Class frm_estoque


    Private dao As New EstoqueDAO()




    Private Sub CarregarProdutos()
        Try
            Dim tabelaProdutos As DataTable = dao.ListarProdutos()


            cmb_nome_produto.DataSource = tabelaProdutos
            cmb_nome_produto.DisplayMember = "nome_ing"
            cmb_nome_produto.ValueMember = "id_ingrediente"
            cmb_nome_produto.SelectedIndex = -1

            If tabelaProdutos.Rows.Count = 0 Then
                MessageBox.Show("Nenhum produto cadastrado no estoque. Cadastre itens na tabela 'produtos' primeiro.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If

        Catch ex As Exception
            MessageBox.Show("Erro ao carregar lista de produtos: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub


    Private Sub frm_estoque_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CarregarProdutos()
    End Sub

    Private Sub txt_quantidade_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_quantidade.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso e.KeyChar <> ","c Then
            e.Handled = True
        End If
    End Sub



    Private Sub btn_confirmar_Click(sender As Object, e As EventArgs) Handles btn_confirmar.Click

        Dim quantMovimento As Double

        ' 1. Validação de campos
        If cmb_nome_produto.SelectedValue Is Nothing Then
            MessageBox.Show("Selecione um produto da lista.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not Double.TryParse(txt_quantidade.Text.Replace(".", ","), quantMovimento) OrElse quantMovimento <= 0 Then
            MessageBox.Show("Quantidade inválida. Insira um número positivo e numérico.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not rdo_entrada.Checked AndAlso Not rdo_saida.Checked Then
            MessageBox.Show("Selecione se é ENTRADA ou SAÍDA.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            ' Variáveis de transação
            Dim idProduto As Integer = CInt(cmb_nome_produto.SelectedValue)
            Dim nomeProduto As String = cmb_nome_produto.Text
            Dim tipoMovimento As String = String.Empty

            ' 2. Busca e Cálculo
            Dim quantAtual As Double = dao.ObterQuantidadeAtualPorId(idProduto)
            Dim novaQuant As Double

            If quantAtual < 0 Then
                MessageBox.Show("Erro interno: Produto não encontrado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            If rdo_entrada.Checked Then
                novaQuant = quantAtual + quantMovimento
                tipoMovimento = "ENTRADA"
            ElseIf rdo_saida.Checked Then
                If quantMovimento > quantAtual Then
                    MessageBox.Show("Não há estoque suficiente. Quantidade atual: " & quantAtual.ToString("N2"), "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Return
                End If
                novaQuant = quantAtual - quantMovimento
                tipoMovimento = "SAIDA"
            End If


            dao.AtualizarQuantidadePorId(idProduto, novaQuant)


            dao.RegistrarMovimentacao(idProduto, tipoMovimento, quantMovimento)

            MessageBox.Show("Estoque de " & nomeProduto & " atualizado para: " & novaQuant.ToString("N2"), "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)


            Dim formRelatorio As New frm_relat_estoque()
            formRelatorio.Show()

            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Ocorreu um erro na operação de estoque: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub



End Class