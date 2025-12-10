Imports System.Windows.Forms


Public Class frm_help

    Private Function ValidarCampos() As Boolean
        If String.IsNullOrWhiteSpace(txt_email.Text) Then
            MessageBox.Show("O campo 'Email para retorno' é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_email.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txt_duvida.Text) Then
            MessageBox.Show("O campo de 'Dúvida ou Sugestão' é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_duvida.Focus()
            Return False
        End If


        If Not txt_email.Text.Contains("@") OrElse Not txt_email.Text.Contains(".") Then
            MessageBox.Show("Insira um endereço de e-mail válido.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_email.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub LimparCampos()
        txt_email.Clear()
        txt_duvida.Clear()
        txt_email.Focus()
    End Sub

    Private Sub btn_confirmar_Click(sender As Object, e As EventArgs) Handles btn_confirmar.Click
        If Not ValidarCampos() Then
            Return
        End If

        ' 1. Coleta dos dados (para uso futuro, como envio por e-mail ou registro em log)
        Dim emailRetorno As String = txt_email.Text
        Dim mensagem As String = txt_duvida.Text

        ' 2. Processamento da Ajuda/Dúvida
        ' ATENÇÃO: Se este sistema fosse real, aqui você implementaria a lógica para:
        ' a) Chamar um serviço de e-mail (SmtpClient) para enviar a mensagem para o suporte.
        ' b) Registrar a dúvida em uma tabela de Log/Suporte no banco de dados.

        ' Por ser um formulário simples, vamos apenas simular o envio:
        MessageBox.Show("Sua dúvida/sugestão foi registrada! Entraremos em contato no e-mail: " & emailRetorno, "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)

        ' 3. Limpeza e Fechamento
        LimparCampos()
        Me.Close()

    End Sub

End Class