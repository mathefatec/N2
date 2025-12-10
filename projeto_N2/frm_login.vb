' frm_login.vb

Public Class frm_login

    ' Este é o código que será executado quando o usuário clicar no botão CONFIRMAR
    Private Sub btn_confirmar_Click(sender As Object, e As EventArgs) Handles btn_confirmar.Click

        Dim email As String = txt_email.Text.Trim()
        Dim senha As String = txt_senha.Text

        ' 1. Validação simples
        If String.IsNullOrWhiteSpace(email) OrElse String.IsNullOrWhiteSpace(senha) Then
            MessageBox.Show("Por favor, preencha o e-mail e a senha.", "Campos Vazios", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' 2. Autenticação (Chama a camada de acesso a dados)
        Dim usuarioDAO As New UsuarioDAO()
        Dim usuarioLogado As Usuario = usuarioDAO.Autenticar_Usuario(email, senha)

        If usuarioLogado IsNot Nothing Then

            MessageBox.Show($"Bem-vindo, {usuarioLogado.Nome}!", "Login Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' 3. Navegação: abre a tela principal (frm_pag_principal.vb)
            Dim telaPrincipal As New frm_pag_principal()
            telaPrincipal.Show()
            Me.Hide() ' Oculta a tela de login

        Else
            MessageBox.Show("E-mail ou senha inválidos.", "Login Falhou", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txt_senha.Clear() ' Limpa o campo senha
            txt_email.Focus()
        End If

    End Sub

End Class