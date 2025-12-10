Imports MySql.Data.MySqlClient
Imports System.Data

Public Class PedidoDAO

    ' Obtém o objeto de conexão (usando seu módulo 'conexao.vb')
    Private Function GetConnectionObject() As MySqlConnection
        Return Conexao.GetConnection()
    End Function

    ' Método 1: Lista Produtos (Completo)
    Public Function ListarProdutos() As DataTable
        Dim sql As String = "SELECT id_produto, nome_prod, preco FROM produtos ORDER BY nome_prod"
        Dim tabela As New DataTable()

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using adapter As New MySqlDataAdapter(sql, mysqlCon)
                Try
                    mysqlCon.Open()
                    adapter.Fill(tabela)
                Catch ex As MySqlException
                    Throw New Exception("Erro ao listar produtos: " & ex.Message)
                End Try
            End Using
        End Using
        Return tabela
    End Function

    ' Método 2: Verifica se o CPF do cliente existe (Completo)
    ' ATENÇÃO: Assumimos que cpf é String (VARCHAR) no DB.
    Public Function VerificarClienteExiste(cpf As String) As Boolean
        Dim sql As String = "SELECT COUNT(*) FROM clientes WHERE cpf_cli = @cpf"

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@cpf", cpf)

                Try
                    mysqlCon.Open()
                    Dim count As Long = CLng(cmd.ExecuteScalar())
                    Return count > 0
                Catch ex As MySqlException
                    Throw New Exception("Erro ao verificar cliente: " & ex.Message)
                End Try
            End Using
        End Using
        Return False
    End Function

    ' Método 3: Registra o novo pedido (INSERÇÃO - Completo)
    Public Sub RegistrarPedido(pedido As Pedido)
        ' Insere na tabela 'pedido'
        Dim sql As String = "INSERT INTO pedido (cpf_cli, id_funci, dt_entrega, status, valor_total) VALUES (@cpf, @funci, @dt_entrega, @status, @valor_total)"

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@cpf", pedido.Cpf_cli)
                cmd.Parameters.AddWithValue("@funci", pedido.Id_funci)
                cmd.Parameters.AddWithValue("@dt_entrega", pedido.Dt_entrega)
                cmd.Parameters.AddWithValue("@status", pedido.Status)
                cmd.Parameters.AddWithValue("@valor_total", pedido.Valor_total)

                Try
                    mysqlCon.Open()
                    cmd.ExecuteNonQuery()
                Catch ex As MySqlException
                    Throw New Exception("Erro ao registrar pedido: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    ' Método 4: Lista Recheios (Completo)
    Public Function ListarRecheios() As DataTable
        Dim sql As String = "SELECT id_recheio, nome_recheio, preco_adicional FROM recheios ORDER BY nome_recheio"
        Dim tabela As New DataTable()

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using adapter As New MySqlDataAdapter(sql, mysqlCon)
                Try
                    mysqlCon.Open()
                    adapter.Fill(tabela)
                Catch ex As MySqlException
                    Throw New Exception("Erro ao listar recheios: " & ex.Message)
                End Try
            End Using
        End Using
        Return tabela
    End Function

    ' Método 5: Lista Coberturas (Completo)
    Public Function ListarCoberturas() As DataTable
        Dim sql As String = "SELECT id_cobertura, nome_cob, preco_adicional FROM coberturas ORDER BY nome_cob"
        Dim tabela As New DataTable()

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using adapter As New MySqlDataAdapter(sql, mysqlCon)
                Try
                    mysqlCon.Open()
                    adapter.Fill(tabela)
                Catch ex As MySqlException
                    Throw New Exception("Erro ao listar coberturas: " & ex.Message)
                End Try
            End Using
        End Using
        Return tabela
    End Function

    ' NOVO MÉTODO 6: Busca o preço base de um produto (Para cálculo)
    Public Function ObterPrecoProduto(id_produto As Integer) As Decimal
        Dim sql As String = "SELECT preco FROM produtos WHERE id_produto = @id"

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@id", id_produto)

                Try
                    mysqlCon.Open()
                    Dim resultado = cmd.ExecuteScalar()
                    If resultado IsNot Nothing AndAlso Not IsDBNull(resultado) Then
                        Return CDec(resultado)
                    End If
                Catch ex As MySqlException
                    Throw New Exception("Erro ao obter preço do produto: " & ex.Message)
                End Try
            End Using
        End Using
        Return 0D
    End Function

    ' NOVO MÉTODO 7: Busca o preço adicional de um recheio (Para cálculo)
    Public Function ObterPrecoRecheio(id_recheio As Integer) As Decimal
        If id_recheio = 0 Then Return 0D

        Dim sql As String = "SELECT preco_adicional FROM recheios WHERE id_recheio = @id"

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@id", id_recheio)

                Try
                    mysqlCon.Open()
                    Dim resultado = cmd.ExecuteScalar()
                    If resultado IsNot Nothing AndAlso Not IsDBNull(resultado) Then
                        Return CDec(resultado)
                    End If
                Catch ex As MySqlException
                    Throw New Exception("Erro ao obter preço do recheio: " & ex.Message)
                End Try
            End Using
        End Using
        Return 0D
    End Function

    ' NOVO MÉTODO 8: Busca o preço adicional de uma cobertura (Para cálculo)
    Public Function ObterPrecoCobertura(id_cobertura As Integer) As Decimal
        If id_cobertura = 0 Then Return 0D

        Dim sql As String = "SELECT preco_adicional FROM coberturas WHERE id_cobertura = @id"

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@id", id_cobertura)

                Try
                    mysqlCon.Open()
                    Dim resultado = cmd.ExecuteScalar()
                    If resultado IsNot Nothing AndAlso Not IsDBNull(resultado) Then
                        Return CDec(resultado)
                    End If
                Catch ex As MySqlException
                    Throw New Exception("Erro ao obter preço da cobertura: " & ex.Message)
                End Try
            End Using
        End Using
        Return 0D
    End Function

    ' Método 9: Obter Relatório de Pedidos (Completo)
    Public Function ObterRelatorioPedidos() As DataTable
        ' A query junta Pedido, Cliente e Vendedor (Usuario)
        Dim sqlSimplificado As String = "SELECT " &
                                        "p.id_pedido AS ID_Pedido, " &
                                        "c.nome_cli AS Cliente, " &
                                        "p.valor_total AS Valor_Total, " &
                                        "p.dt_entrega AS Data_Entrega, " &
                                        "p.status AS Status_ID, " &
                                        "u.nome AS Vendedor " &
                                        "FROM pedido p " &
                                        "INNER JOIN clientes c ON p.cpf_cli = c.cpf_cli " &
                                        "INNER JOIN usuario u ON p.id_funci = u.id_funci " &
                                        "ORDER BY p.id_pedido DESC"

        Dim tabela As New DataTable()

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using adapter As New MySqlDataAdapter(sqlSimplificado, mysqlCon)
                Try
                    mysqlCon.Open()
                    adapter.Fill(tabela)
                Catch ex As MySqlException
                    Throw New Exception("Erro ao obter dados do relatório de pedidos: " & ex.Message)
                End Try
            End Using
        End Using
        Return tabela
    End Function

End Class
