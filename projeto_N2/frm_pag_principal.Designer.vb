<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_pag_principal
    Inherits System.Windows.Forms.Form

    'Descartar substituições de formulário para limpar a lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Exigido pelo Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'OBSERVAÇÃO: o procedimento a seguir é exigido pelo Windows Form Designer
    'Pode ser modificado usando o Windows Form Designer.  
    'Não o modifique usando o editor de códigos.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_pag_principal))
        btn_registrar_pedido = New Button()
        btn_consultar_clientes = New Button()
        btn_controle_estoque = New Button()
        btn_consultar_estoque = New Button()
        btn_sobre_nos = New Button()
        btn_ajuda = New Button()
        btn_manter_clientes = New Button()
        btn_consultar_pedidos = New Button()
        btn_manter_funcionario = New Button()
        btn_consultar_financas = New Button()
        SuspendLayout()
        ' 
        ' btn_registrar_pedido
        ' 
        btn_registrar_pedido.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btn_registrar_pedido.Image = CType(resources.GetObject("btn_registrar_pedido.Image"), Image)
        btn_registrar_pedido.Location = New Point(55, 132)
        btn_registrar_pedido.Name = "btn_registrar_pedido"
        btn_registrar_pedido.Size = New Size(153, 113)
        btn_registrar_pedido.TabIndex = 0
        btn_registrar_pedido.Text = "Registrar Pedido "
        btn_registrar_pedido.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_registrar_pedido.UseVisualStyleBackColor = False
        ' 
        ' btn_consultar_clientes
        ' 
        btn_consultar_clientes.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btn_consultar_clientes.Image = CType(resources.GetObject("btn_consultar_clientes.Image"), Image)
        btn_consultar_clientes.Location = New Point(602, 132)
        btn_consultar_clientes.Name = "btn_consultar_clientes"
        btn_consultar_clientes.Size = New Size(153, 113)
        btn_consultar_clientes.TabIndex = 1
        btn_consultar_clientes.Text = "Consultar Clientes"
        btn_consultar_clientes.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_consultar_clientes.UseVisualStyleBackColor = False
        ' 
        ' btn_controle_estoque
        ' 
        btn_controle_estoque.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btn_controle_estoque.Image = CType(resources.GetObject("btn_controle_estoque.Image"), Image)
        btn_controle_estoque.Location = New Point(418, 132)
        btn_controle_estoque.Name = "btn_controle_estoque"
        btn_controle_estoque.Size = New Size(153, 113)
        btn_controle_estoque.TabIndex = 2
        btn_controle_estoque.Text = "Controle de Estoque"
        btn_controle_estoque.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_controle_estoque.UseVisualStyleBackColor = False
        ' 
        ' btn_consultar_estoque
        ' 
        btn_consultar_estoque.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btn_consultar_estoque.Image = CType(resources.GetObject("btn_consultar_estoque.Image"), Image)
        btn_consultar_estoque.Location = New Point(237, 132)
        btn_consultar_estoque.Name = "btn_consultar_estoque"
        btn_consultar_estoque.Size = New Size(153, 113)
        btn_consultar_estoque.TabIndex = 3
        btn_consultar_estoque.Text = "Consultar Estoque"
        btn_consultar_estoque.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_consultar_estoque.UseVisualStyleBackColor = False
        ' 
        ' btn_sobre_nos
        ' 
        btn_sobre_nos.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btn_sobre_nos.Image = CType(resources.GetObject("btn_sobre_nos.Image"), Image)
        btn_sobre_nos.Location = New Point(602, 251)
        btn_sobre_nos.Name = "btn_sobre_nos"
        btn_sobre_nos.Size = New Size(153, 113)
        btn_sobre_nos.TabIndex = 4
        btn_sobre_nos.Text = "Sobre Nós"
        btn_sobre_nos.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_sobre_nos.UseVisualStyleBackColor = False
        ' 
        ' btn_ajuda
        ' 
        btn_ajuda.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btn_ajuda.Image = CType(resources.GetObject("btn_ajuda.Image"), Image)
        btn_ajuda.Location = New Point(418, 251)
        btn_ajuda.Name = "btn_ajuda"
        btn_ajuda.Size = New Size(153, 113)
        btn_ajuda.TabIndex = 5
        btn_ajuda.Text = "Precisa de Ajuda?"
        btn_ajuda.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_ajuda.UseVisualStyleBackColor = False
        ' 
        ' btn_manter_clientes
        ' 
        btn_manter_clientes.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btn_manter_clientes.Image = CType(resources.GetObject("btn_manter_clientes.Image"), Image)
        btn_manter_clientes.Location = New Point(237, 251)
        btn_manter_clientes.Name = "btn_manter_clientes"
        btn_manter_clientes.Size = New Size(153, 113)
        btn_manter_clientes.TabIndex = 6
        btn_manter_clientes.Text = "Manter Clientes"
        btn_manter_clientes.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_manter_clientes.UseVisualStyleBackColor = False
        ' 
        ' btn_consultar_pedidos
        ' 
        btn_consultar_pedidos.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btn_consultar_pedidos.Image = CType(resources.GetObject("btn_consultar_pedidos.Image"), Image)
        btn_consultar_pedidos.Location = New Point(55, 251)
        btn_consultar_pedidos.Name = "btn_consultar_pedidos"
        btn_consultar_pedidos.Size = New Size(153, 113)
        btn_consultar_pedidos.TabIndex = 7
        btn_consultar_pedidos.Text = "Consultar Pedidos"
        btn_consultar_pedidos.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_consultar_pedidos.UseVisualStyleBackColor = False
        ' 
        ' btn_manter_funcionario
        ' 
        btn_manter_funcionario.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btn_manter_funcionario.Image = CType(resources.GetObject("btn_manter_funcionario.Image"), Image)
        btn_manter_funcionario.Location = New Point(237, 370)
        btn_manter_funcionario.Name = "btn_manter_funcionario"
        btn_manter_funcionario.Size = New Size(153, 113)
        btn_manter_funcionario.TabIndex = 8
        btn_manter_funcionario.Text = "Manter Funcionário"
        btn_manter_funcionario.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_manter_funcionario.UseVisualStyleBackColor = False
        ' 
        ' btn_consultar_financas
        ' 
        btn_consultar_financas.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btn_consultar_financas.Image = CType(resources.GetObject("btn_consultar_financas.Image"), Image)
        btn_consultar_financas.Location = New Point(418, 370)
        btn_consultar_financas.Name = "btn_consultar_financas"
        btn_consultar_financas.Size = New Size(153, 113)
        btn_consultar_financas.TabIndex = 9
        btn_consultar_financas.Text = "Consultar Finanças"
        btn_consultar_financas.TextImageRelation = TextImageRelation.ImageBeforeText
        btn_consultar_financas.UseVisualStyleBackColor = False
        ' 
        ' frm_pag_principal
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 510)
        Controls.Add(btn_consultar_financas)
        Controls.Add(btn_manter_funcionario)
        Controls.Add(btn_consultar_pedidos)
        Controls.Add(btn_manter_clientes)
        Controls.Add(btn_ajuda)
        Controls.Add(btn_sobre_nos)
        Controls.Add(btn_consultar_estoque)
        Controls.Add(btn_controle_estoque)
        Controls.Add(btn_consultar_clientes)
        Controls.Add(btn_registrar_pedido)
        DoubleBuffered = True
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frm_pag_principal"
        Text = "PAGINA PRINCIPAL"
        ResumeLayout(False)
    End Sub

    Friend WithEvents btn_registrar_pedido As Button
    Friend WithEvents btn_consultar_clientes As Button
    Friend WithEvents btn_controle_estoque As Button
    Friend WithEvents btn_consultar_estoque As Button
    Friend WithEvents btn_sobre_nos As Button
    Friend WithEvents btn_ajuda As Button
    Friend WithEvents btn_manter_clientes As Button
    Friend WithEvents btn_consultar_pedidos As Button
    Friend WithEvents btn_manter_funcionario As Button
    Friend WithEvents btn_consultar_financas As Button
End Class
