Public Class Pedido
    Public Property Id_pedido As Integer
    Public Property Cpf_cli As String
    Public Property Id_funci As Integer ' ID do Funcionário logado
    Public Property Dt_entrega As Date
    Public Property Status As Integer ' Ex: 1=Aberto, 2=Concluído
    Public Property Valor_total As Decimal
    ' Campos adicionais necessários para o formulário
    Public Property ProdutoNome As String
    Public Property Cobertura As String
    Public Property Recheio As String
    Public Property Quantidade As Double
    Public Property Observacoes As String
End Class
