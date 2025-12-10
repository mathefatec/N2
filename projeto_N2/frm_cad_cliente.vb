Imports System.Windows.Forms
Imports System.Data

Public Class frm_cad_cliente

    Private dao As New ClienteDAO()



    Private Function ValidarCampos() As Boolean

        ' Como o KeyPress só permite dígitos, aqui o CPF já é numérico, mas ainda precisamos do comprimento.
        Dim cpfLimpo As String = txt_cpf.Text.Trim()

        If String.IsNullOrWhiteSpace(txt_nome.Text) OrElse
           String.IsNullOrWhiteSpace(txt_email.Text) OrElse
           String.IsNullOrWhiteSpace(cpfLimpo) Then

            MessageBox.Show("Todos os campos são obrigatórios.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        ' VALIDAÇÃO DO COMPRIMENTO:
        If cpfLimpo.Length <> 11 Then
            MessageBox.Show("O CPF deve ter exatamente 11 dígitos.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txt_cpf.Focus()
            Return False

        End If

        ' ... (Restante da validação de email) ...

        Return True
    End Function

    Private Sub LimparCampos()
        txt_cpf.Clear()
        txt_nome.Clear()
        txt_email.Clear()
        txt_cpf.ReadOnly = False
        btn_excluir.Enabled = False ' Botão Excluir será inútil, mas o código limpa.
        txt_cpf.Focus()
    End Sub



    Private Sub btn_confirmar_Click(sender As Object, e As EventArgs) Handles btn_confirmar.Click
        If Not ValidarCampos() Then Return

        ' 1. Trata o CPF como String limpa
        Dim cpf As String = txt_cpf.Text.Trim()



        Dim clienteNovo As New Cliente()
        clienteNovo.Cpf_cli = cpf ' Salva a string
        clienteNovo.Nome_cli = txt_nome.Text
        clienteNovo.Email_cli = txt_email.Text

        clienteNovo.Email_cli = txt_email.Text


        Try
            If dao.ObterPorCpf(cpf) IsNot Nothing Then
                MessageBox.Show("Cliente com este CPF já existe.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If
            dao.Inserir(clienteNovo)
            MessageBox.Show("Cliente cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LimparCampos()
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Erro: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub

    ' O botão excluir agora apenas limpa (ou você pode removê-lo do design)
    Private Sub btn_excluir_Click(sender As Object, e As EventArgs) Handles btn_excluir.Click
        ' Pega o CPF digitado no campo (limpando a formatação, se houver)
        Dim cpfParaExcluir As String = txt_cpf.Text.Trim()

        If cpfParaExcluir.Length <> 11 Then
            MessageBox.Show("Digite o CPF completo (11 dígitos) do cliente que deseja excluir.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Deseja realmente excluir o cliente com CPF " & cpfParaExcluir & "?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Try
                ' Chama a DAO usando o CPF como String
                dao.Excluir(cpfParaExcluir)
                MessageBox.Show("Cliente excluído com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LimparCampos()
            Catch ex As Exception
                MessageBox.Show("Erro ao excluir: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub frm_cad_cliente_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        btn_excluir.Enabled = True ' Deixa o botão excluir ativo como Limpar
    End Sub
    Private Sub txt_cpf_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txt_cpf.KeyPress

        ' Permite apenas dígitos (0-9) e caracteres de controle (como Backspace, Delete)
        If Not Char.IsDigit(e.KeyChar) AndAlso Not Char.IsControl(e.KeyChar) Then
            e.Handled = True ' O caractere é ignorado e não aparece na caixa de texto
        End If

    End Sub
End Class