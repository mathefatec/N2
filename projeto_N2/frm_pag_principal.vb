Imports System.Windows.Forms

Public Class frm_pag_principal


    Private Sub AbrirFormulario(formulario As Form)


        formulario.Show()
    End Sub

    Private Sub btn_registrar_pedido_Click(sender As Object, e As EventArgs) Handles btn_registrar_pedido.Click
        AbrirFormulario(New frm_registrar_pedido())
    End Sub

    Private Sub btn_controle_estoque_Click(sender As Object, e As EventArgs) Handles btn_controle_estoque.Click
        AbrirFormulario(New frm_estoque())
    End Sub

    Private Sub btn_manter_funci_Click(sender As Object, e As EventArgs) Handles btn_manter_funcionario.Click
        AbrirFormulario(New frm_cad_fun())
    End Sub

    Private Sub btn_manter_clientes_Click(sender As Object, e As EventArgs) Handles btn_manter_clientes.Click
        AbrirFormulario(New frm_cad_cliente())
    End Sub


    Private Sub btn_consultar_estoque_Click(sender As Object, e As EventArgs) Handles btn_consultar_estoque.Click
        AbrirFormulario(New frm_relat_estoque())
    End Sub

    Private Sub btn_consultar_clientes_Click(sender As Object, e As EventArgs) Handles btn_consultar_clientes.Click
        AbrirFormulario(New frm_relat_clientes())
    End Sub

    Private Sub btn_consultar_pedidos_Click(sender As Object, e As EventArgs) Handles btn_consultar_pedidos.Click
        AbrirFormulario(New frm_relat_pedidos())
    End Sub

    Private Sub btn_consultar_financas_Click(sender As Object, e As EventArgs) Handles btn_consultar_financas.Click
        AbrirFormulario(New frm_relat_financas())
    End Sub

    Private Sub btn_ajuda_Click(sender As Object, e As EventArgs) Handles btn_ajuda.Click
        AbrirFormulario(New frm_help())
    End Sub

    Private Sub btn_sobre_nos_Click(sender As Object, e As EventArgs) Handles btn_sobre_nos.Click

        MessageBox.Show("Sistema de Gerenciamento de Confeitaria - Versão 1.0", "Sobre Nós", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

End Class