Imports MySql.Data.MySqlClient
Imports System.Data

Public Class EstoqueDAO

    ' Método que obtém o objeto de conexão pronto do seu módulo 'conexao.vb'
    Private Function GetConnectionObject() As MySqlConnection
        Return Conexao.GetConnection()
    End Function

    ' Método 1: Lista produtos para preencher a ComboBox (ID e Nome)
    Public Function ListarProdutos() As DataTable
        Dim sql As String = "SELECT id_ingrediente, nome_ing FROM estoque ORDER BY nome_ing"
        Dim tabela As New DataTable()

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using adapter As New MySqlDataAdapter(sql, mysqlCon)
                Try
                    mysqlCon.Open()
                    adapter.Fill(tabela)
                Catch ex As MySqlException
                    Throw New Exception("Erro ao listar produtos do estoque: " & ex.Message)
                End Try
            End Using
        End Using
        Return tabela
    End Function

    ' Método 2: Busca a quantidade atual pelo ID
    Public Function ObterQuantidadeAtualPorId(id_ingrediente As Integer) As Double
        Dim sql As String = "SELECT quant_atual FROM estoque WHERE id_ingrediente = @id"
        Dim quantAtual As Double = -1.0

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@id", id_ingrediente)

                Try
                    mysqlCon.Open()
                    Dim resultado = cmd.ExecuteScalar()
                    If resultado IsNot Nothing AndAlso Not IsDBNull(resultado) Then
                        Double.TryParse(resultado.ToString(), quantAtual)
                    End If
                Catch ex As MySqlException
                    Throw New Exception("Erro ao buscar estoque: " & ex.Message)
                End Try
            End Using
        End Using
        Return quantAtual
    End Function

    ' Método 3: Atualiza a quantidade no banco (Tabela Estoque)
    Public Sub AtualizarQuantidadePorId(id_ingrediente As Integer, nova_quantidade As Double)
        Dim sql As String = "UPDATE estoque SET quant_atual = @nova_quantidade WHERE id_ingrediente = @id"

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@nova_quantidade", nova_quantidade)
                cmd.Parameters.AddWithValue("@id", id_ingrediente)

                Try
                    mysqlCon.Open()
                    cmd.ExecuteNonQuery()
                Catch ex As MySqlException
                    Throw New Exception("Erro ao atualizar saldo do estoque: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    ' Método 4: Registra o movimento para o Relatório (Ligação)
    Public Sub RegistrarMovimentacao(id_ingrediente As Integer, tipo As String, quantidade As Double)
        ' Assume-se que a tabela movimentacao_estoque existe para rastreabilidade
        Dim sql As String = "INSERT INTO movimentacao_estoque (id_ingrediente, tipo_movimento, quantidade, data_registro) VALUES (@id, @tipo, @quant, NOW())"

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@id", id_ingrediente)
                cmd.Parameters.AddWithValue("@tipo", tipo)
                cmd.Parameters.AddWithValue("@quant", quantidade)

                Try
                    mysqlCon.Open()
                    cmd.ExecuteNonQuery()
                Catch ex As MySqlException
                    Throw New Exception("Erro ao registrar a movimentação de estoque: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
    Public Function ObterRelatorioEstoque() As DataTable
        ' Usamos os nomes do banco de dados (nome_ing, quant_atual, valor)
        Dim sql As String = "SELECT nome_ing, quant_atual, valor FROM estoque ORDER BY nome_ing"
        Dim tabela As New DataTable()

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using adapter As New MySqlDataAdapter(sql, mysqlCon)
                Try
                    mysqlCon.Open()
                    adapter.Fill(tabela)
                Catch ex As MySqlException
                    Throw New Exception("Erro ao obter dados do relatório de estoque: " & ex.Message)
                End Try
            End Using
        End Using
        Return tabela
    End Function

End Class