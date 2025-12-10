Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

Public Class frm_cad_fun

    Private dao As New UsuarioDAO()

    Private Sub frm_cad_func_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Nenhuma lógica especial é necessária no Load, pois não estamos carregando dados.
        ' Você pode manter o botão Excluir desabilitado, se ele existir, apenas por precaução.
        ' btn_excluir.Enabled = False 
    End Sub

    Private Sub btn_confirmar_Click(sender As Object, e As EventArgs) Handles btn_confirmar.Click
        Try
            If Not ValidarCampos() Then
                Return
            End If

            ' 1. Cria o novo objeto Usuario e preenche com os dados do formulário
            Dim usuario As New Usuario()
            usuario.Nome = txt_nome.Text
            usuario.Email = txt_email.Text
            usuario.Cargo = txt_cargo.Text
            usuario.Senha = txt_senha.Text

            ' Tenta converter o salário
            If Decimal.TryParse(txt_salario.Text.Replace(".", ","), usuario.Salario) = False Then
                MessageBox.Show("Salário inválido. Por favor, insira um valor numérico.", "Erro de Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' 2. Executa a Inserção
            dao.Inserir(usuario)
            MessageBox.Show("Funcionário cadastrado com sucesso!", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' 3. Limpa e fecha
            LimparCampos()
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Erro ao cadastrar funcionário: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' Se você quiser dar uma função ao botão EXCLUIR, pode ser apenas a de limpar
    Private Sub btn_excluir_Click(sender As Object, e As EventArgs) Handles btn_excluir.Click
        LimparCampos()
    End Sub

    Private Sub LimparCampos()
        txt_nome.Clear()
        txt_email.Clear()
        txt_cargo.Clear()
        txt_salario.Clear()
        txt_senha.Clear()
        txt_nome.Focus()
    End Sub

    Private Function ValidarCampos() As Boolean
        If String.IsNullOrWhiteSpace(txt_nome.Text) OrElse
           String.IsNullOrWhiteSpace(txt_email.Text) OrElse
           String.IsNullOrWhiteSpace(txt_cargo.Text) OrElse
           String.IsNullOrWhiteSpace(txt_salario.Text) OrElse
           String.IsNullOrWhiteSpace(txt_senha.Text) Then



            MessageBox.Show("Todos os campos (Nome, Email, Cargo, Salário) são obrigatórios.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim salario As Decimal
        If Not Decimal.TryParse(txt_salario.Text.Replace(".", ","), salario) Then
            MessageBox.Show("Salário inválido. Por favor, insira um valor numérico válido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_salario.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub txt_salario_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_salario.KeyPress
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) AndAlso e.KeyChar <> "."c AndAlso e.KeyChar <> ","c Then
            e.Handled = True
        End If
    End Sub

End Class