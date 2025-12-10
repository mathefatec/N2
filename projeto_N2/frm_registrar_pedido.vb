Imports System.Windows.Forms
Imports System.Data
Imports System.Globalization ' Necessário para formatação de moeda

Public Class frm_registrar_pedido

    Private dao As New PedidoDAO()
    Private ReadOnly ID_FUNCIONARIO_LOGADO As Integer = 1 ' ID simulado do funcionário logado

    Private Sub CarregarProdutosEOpcoes()
        Try
            ' 1. Carregamento de Produtos
            Dim tabelaProdutos As DataTable = dao.ListarProdutos()
            cmb_produto.DataSource = tabelaProdutos
            cmb_produto.DisplayMember = "nome_prod"
            cmb_produto.ValueMember = "id_produto"
            cmb_produto.SelectedIndex = -1

            ' 2. Carregamento de Recheios
            Dim tabelaRecheios As DataTable = dao.ListarRecheios()
            cmb_recheio.DataSource = tabelaRecheios
            cmb_recheio.DisplayMember = "nome_recheio"
            cmb_recheio.ValueMember = "id_recheio"
            cmb_recheio.SelectedIndex = -1

            ' 3. Carregamento de Coberturas
            Dim tabelaCoberturas As DataTable = dao.ListarCoberturas()
            cmb_cobertura.DataSource = tabelaCoberturas
            cmb_cobertura.DisplayMember = "nome_cob"
            cmb_cobertura.ValueMember = "id_cobertura"
            cmb_cobertura.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Erro ao carregar listas de produtos/opções: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Function ValidarCampos() As Boolean
        Dim cpfLimpo As String = txt_cpf.Text.Replace("-", "").Replace(".", "").Replace("/", "").Trim()

        If cmb_produto.SelectedValue Is Nothing OrElse
           String.IsNullOrWhiteSpace(mtxt_data_entrega.Text.Replace("/", "").Trim()) OrElse
           String.IsNullOrWhiteSpace(txt_quantidade.Text) OrElse
           String.IsNullOrWhiteSpace(cpfLimpo) Then
            MessageBox.Show("Campos essenciais (Produto, Data, Quantidade, CPF) são obrigatórios.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim dataEntrega As Date
        If Not Date.TryParse(mtxt_data_entrega.Text, dataEntrega) Then
            MessageBox.Show("Data de Entrega inválida. Use o formato DD/MM/AAAA.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            mtxt_data_entrega.Focus()
            Return False
        End If

        If cpfLimpo.Length <> 11 Then
            MessageBox.Show("CPF deve estar completo (11 dígitos).", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_cpf.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub frm_registrar_pedido_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CarregarProdutosEOpcoes()
    End Sub

    Private Sub btn_confirmar_Click(sender As Object, e As EventArgs) Handles btn_confirmar.Click
        If Not ValidarCampos() Then
            Return
        End If

        Dim quantidade As Double
        Dim dataEntrega As Date
        Date.TryParse(mtxt_data_entrega.Text, dataEntrega)


        Dim idProduto As Integer = CInt(cmb_produto.SelectedValue)

        Dim idRecheio As Integer = If(cmb_recheio.SelectedValue IsNot Nothing AndAlso CInt(cmb_recheio.SelectedValue) > 0, CInt(cmb_recheio.SelectedValue), 0)
        Dim idCobertura As Integer = If(cmb_cobertura.SelectedValue IsNot Nothing AndAlso CInt(cmb_cobertura.SelectedValue) > 0, CInt(cmb_cobertura.SelectedValue), 0)


        Dim cpfCliente As String = txt_cpf.Text.Replace("-", "").Replace(".", "").Replace("/", "").Trim()

        If Not Double.TryParse(txt_quantidade.Text, quantidade) Then
            MessageBox.Show("Quantidade/Peso inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Date.TryParse(mtxt_data_entrega.Text, dataEntrega)

        Try

            If Not dao.VerificarClienteExiste(cpfCliente) Then
                MessageBox.Show("Cliente com este CPF não encontrado. Cadastre o cliente primeiro.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If



            Dim precoBase As Decimal = dao.ObterPrecoProduto(idProduto)
            Dim precoRecheio As Decimal = dao.ObterPrecoRecheio(idRecheio)
            Dim precoCobertura As Decimal = dao.ObterPrecoCobertura(idCobertura)


            Dim valorTotalPedido As Decimal = (precoBase + precoRecheio + precoCobertura) * CDec(quantidade)


            Dim novoPedido As New Pedido()
            novoPedido.Cpf_cli = cpfCliente
            novoPedido.Id_funci = ID_FUNCIONARIO_LOGADO
            novoPedido.Dt_entrega = dataEntrega
            novoPedido.Status = 1
            novoPedido.Valor_total = valorTotalPedido


            novoPedido.ProdutoNome = cmb_produto.Text
            novoPedido.Quantidade = quantidade
            novoPedido.Cobertura = cmb_cobertura.Text
            novoPedido.Recheio = cmb_recheio.Text
            novoPedido.Observacoes = txt_observacoes.Text


            dao.RegistrarPedido(novoPedido)

            MessageBox.Show($"Pedido registrado com sucesso! Valor Total: {valorTotalPedido:C}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Dim formRelatorio As New frm_relat_pedidos()
            formRelatorio.Show()
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Erro ao registrar pedido: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Class