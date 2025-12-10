

Imports MySql.Data.MySqlClient

Public Class Conexao

    ' ATENÇÃO: Esta é a String de Conexão. 
    ' Ela informa ao VB.NET o endereço, nome do banco e credenciais.
    Private Shared ReadOnly ConnectionString As String = "Server=127.0.0.1;Database=adsva2;Uid=root;Pwd=;"

    ' Função que retorna um novo objeto de conexão com o banco de dados
    Public Shared Function GetConnection() As MySqlConnection
        Return New MySqlConnection(ConnectionString)
    End Function

End Class ' <--- ISSO ESTAVA FALTANDO!

