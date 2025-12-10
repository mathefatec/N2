' UsuarioDAO.vb
Imports MySql.Data.MySqlClient
Imports System.Data ' Necessário para usar o reader corretamente

Public Class UsuarioDAO

    Public Function Autenticar_Usuario(email As String, senha As String) As Usuario

        Dim usuario_Autenticado As Usuario = Nothing

        ' Query OTIMIZADA: Busca apenas os campos essenciais (ID e Nome)
        Dim query As String = "SELECT id_funci, nome FROM usuario WHERE email = @email AND senha = @senha"

        Using conn As MySqlConnection = Conexao.GetConnection()
            Using cmd As New MySqlCommand(query, conn)

                cmd.Parameters.AddWithValue("@email", email)
                cmd.Parameters.AddWithValue("@senha", senha)

                Try
                    conn.Open()

                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            ' Usuário encontrado: Preenche apenas o necessário
                            usuario_Autenticado = New Usuario()

                            ' Apenas ID e Nome são necessários para o login e a mensagem de boas-vindas
                            usuario_Autenticado.Id_funci = CInt(reader("id_funci"))
                            usuario_Autenticado.Nome = reader.GetString("nome")

                            ' Os demais campos (CPF, Cargo, Salário) permanecem vazios/padrão no objeto
                        End If
                    End Using

                Catch ex As Exception
                    ' Lança a exceção para que o frm_login trate o erro de conexão
                    Throw New Exception("Erro ao tentar autenticar no banco de dados: " & ex.Message)
                End Try

            End Using
        End Using

        Return usuario_Autenticado
    End Function

    ' CÓDIGO DO frm_cad_func.vb (PRESERVADO)
    Public Sub Inserir(usuario As Usuario)

        ' Obtém o objeto MySqlConnection COMPLETO do seu módulo 'conexao'
        Dim mysqlCon As MySqlConnection = Conexao.GetConnection()

        ' SQL ajustado
        Dim sql As String = "INSERT INTO usuario (nome, email, senha, cpf, cargo, salario) VALUES (@nome, @email, @senha, 0, @cargo, @salario)"

        Using cmd As New MySqlCommand(sql, mysqlCon)
            ' Parâmetros de Inserção (Preservados)
            cmd.Parameters.AddWithValue("@nome", usuario.Nome)
            cmd.Parameters.AddWithValue("@email", usuario.Email)
            cmd.Parameters.AddWithValue("@cargo", usuario.Cargo)
            cmd.Parameters.AddWithValue("@salario", usuario.Salario)
            cmd.Parameters.AddWithValue("@senha", usuario.Senha)

            Try
                mysqlCon.Open()
                cmd.ExecuteNonQuery()

            Catch ex As MySqlException
                Throw New Exception("Erro ao inserir usuário no banco de dados: " & ex.Message)

            Finally
                If mysqlCon IsNot Nothing AndAlso mysqlCon.State = ConnectionState.Open Then
                    mysqlCon.Close()
                End If
            End Try
        End Using
    End Sub
End Class