<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_relat_pedidos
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_relat_pedidos))
        dgv_pedidos = New DataGridView()
        cln_produto = New DataGridViewTextBoxColumn()
        cln_qtd_peso = New DataGridViewTextBoxColumn()
        cln_cobertura = New DataGridViewTextBoxColumn()
        cln_recheio = New DataGridViewTextBoxColumn()
        cln_observacao = New DataGridViewTextBoxColumn()
        cln_data = New DataGridViewTextBoxColumn()
        BackgroundWorker1 = New ComponentModel.BackgroundWorker()
        Panel1 = New Panel()
        CType(dgv_pedidos, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgv_pedidos
        ' 
        dgv_pedidos.BackgroundColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        dgv_pedidos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_pedidos.Columns.AddRange(New DataGridViewColumn() {cln_produto, cln_qtd_peso, cln_cobertura, cln_recheio, cln_observacao, cln_data})
        dgv_pedidos.Location = New Point(38, 14)
        dgv_pedidos.Name = "dgv_pedidos"
        dgv_pedidos.Size = New Size(643, 351)
        dgv_pedidos.TabIndex = 2
        ' 
        ' cln_produto
        ' 
        cln_produto.HeaderText = "produto"
        cln_produto.Name = "cln_produto"
        ' 
        ' cln_qtd_peso
        ' 
        cln_qtd_peso.HeaderText = "qtde/peso"
        cln_qtd_peso.Name = "cln_qtd_peso"
        ' 
        ' cln_cobertura
        ' 
        cln_cobertura.HeaderText = "cobertura"
        cln_cobertura.Name = "cln_cobertura"
        ' 
        ' cln_recheio
        ' 
        cln_recheio.HeaderText = "recheio"
        cln_recheio.Name = "cln_recheio"
        ' 
        ' cln_observacao
        ' 
        cln_observacao.HeaderText = "observações"
        cln_observacao.Name = "cln_observacao"
        ' 
        ' cln_data
        ' 
        cln_data.HeaderText = "data"
        cln_data.Name = "cln_data"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        Panel1.Controls.Add(dgv_pedidos)
        Panel1.Location = New Point(43, 35)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(711, 385)
        Panel1.TabIndex = 3
        ' 
        ' frm_relat_pedidos
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.ControlLightLight
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        DoubleBuffered = True
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frm_relat_pedidos"
        Text = "RELATÓRIO DE PEDIDOS"
        CType(dgv_pedidos, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgv_pedidos As DataGridView
    Friend WithEvents cln_produto As DataGridViewTextBoxColumn
    Friend WithEvents cln_qtd_peso As DataGridViewTextBoxColumn
    Friend WithEvents cln_cobertura As DataGridViewTextBoxColumn
    Friend WithEvents cln_recheio As DataGridViewTextBoxColumn
    Friend WithEvents cln_observacao As DataGridViewTextBoxColumn
    Friend WithEvents cln_data As DataGridViewTextBoxColumn
    Friend WithEvents BackgroundWorker1 As System.ComponentModel.BackgroundWorker
    Friend WithEvents Panel1 As Panel
End Class
