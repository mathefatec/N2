' ClienteDAO.vb
Imports MySql.Data.MySqlClient
Imports System.Data


Public Class ClienteDAO


    Private Function GetConnectionObject() As MySqlConnection
        ' Assume que seu módulo 'conexao.vb' tem o método GetConnection()
        Return Conexao.GetConnection()
    End Function
    Public Function ObterRelatorioClientes() As DataTable
        ' Seleciona as colunas para o relatório: nome_cli, email_cli, cpf_cli
        Dim sql As String = "SELECT nome_cli AS Nome, email_cli AS Email, cpf_cli AS CPF FROM clientes ORDER BY nome_cli"
        Dim tabela As New DataTable()

        Using mysqlCon As MySqlConnection = GetConnectionObject() ' Usa a função corrigida
            Using adapter As New MySqlDataAdapter(sql, mysqlCon)
                Try
                    mysqlCon.Open()
                    adapter.Fill(tabela)
                Catch ex As MySqlException
                    Throw New Exception("Erro ao obter dados do relatório de clientes: " & ex.Message)
                End Try
            End Using
        End Using
        Return tabela
    End Function
    ' ... (O restante dos seus métodos Inserir, Atualizar, Excluir, etc., deve vir abaixo)
    Public Sub Inserir(cliente As Cliente)
        Dim sql As String = "INSERT INTO clientes (cpf_cli, nome_cli, email_cli) VALUES (@cpf, @nome, @email)"

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@cpf", cliente.Cpf_cli)
                cmd.Parameters.AddWithValue("@nome", cliente.Nome_cli)
                cmd.Parameters.AddWithValue("@email", cliente.Email_cli)

                Try
                    mysqlCon.Open()
                    cmd.ExecuteNonQuery()
                Catch ex As MySqlException
                    Throw New Exception("Erro ao cadastrar cliente: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    ' Método para obter um cliente por CPF (Usado para verificar existência antes da atualização/exclusão)
    Public Function ObterPorCpf(cpf As String) As Cliente
        Dim sql As String = "SELECT nome_cli, email_cli FROM clientes WHERE cpf_cli = @cpf"
        Dim cliente As Cliente = Nothing

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@cpf", cpf)

                Try
                    mysqlCon.Open()
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            cliente = New Cliente()
                            cliente.Cpf_cli = cpf
                            cliente.Nome_cli = reader.GetString("nome_cli")
                            cliente.Email_cli = reader.GetString("email_cli")
                        End If
                    End Using
                Catch ex As MySqlException
                    Throw New Exception("Erro ao buscar cliente: " & ex.Message)
                End Try
            End Using
        End Using
        Return cliente
    End Function

    ' Método para atualizar um cliente existente
    Public Sub Atualizar(cliente As Cliente)
        Dim sql As String = "UPDATE clientes SET nome_cli = @nome, email_cli = @email WHERE cpf_cli = @cpf"

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@nome", cliente.Nome_cli)
                cmd.Parameters.AddWithValue("@email", cliente.Email_cli)
                cmd.Parameters.AddWithValue("@cpf", cliente.Cpf_cli)

                Try
                    mysqlCon.Open()
                    cmd.ExecuteNonQuery()
                Catch ex As MySqlException
                    Throw New Exception("Erro ao atualizar cliente: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

    ' Método para excluir um cliente
    Public Sub Excluir(cpf As String)
        Dim sql As String = "DELETE FROM clientes WHERE cpf_cli = @cpf"

        Using mysqlCon As MySqlConnection = GetConnectionObject()
            Using cmd As New MySqlCommand(sql, mysqlCon)
                cmd.Parameters.AddWithValue("@cpf", cpf)

                Try
                    mysqlCon.Open()
                    cmd.ExecuteNonQuery()
                Catch ex As MySqlException
                    Throw New Exception("Erro ao excluir cliente: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub

End Class