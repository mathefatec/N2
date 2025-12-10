<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_relat_estoque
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_relat_estoque))
        dgv_relat_estoque = New DataGridView()
        cln_produto = New DataGridViewTextBoxColumn()
        cln_quantidade = New DataGridViewTextBoxColumn()
        cln_valor = New DataGridViewTextBoxColumn()
        Panel1 = New Panel()
        CType(dgv_relat_estoque, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' dgv_relat_estoque
        ' 
        dgv_relat_estoque.BackgroundColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        dgv_relat_estoque.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_relat_estoque.Columns.AddRange(New DataGridViewColumn() {cln_produto, cln_quantidade, cln_valor})
        dgv_relat_estoque.Location = New Point(30, 10)
        dgv_relat_estoque.Name = "dgv_relat_estoque"
        dgv_relat_estoque.Size = New Size(347, 351)
        dgv_relat_estoque.TabIndex = 0
        ' 
        ' cln_produto
        ' 
        cln_produto.HeaderText = "produtos"
        cln_produto.Name = "cln_produto"
        ' 
        ' cln_quantidade
        ' 
        cln_quantidade.HeaderText = "quantidade"
        cln_quantidade.Name = "cln_quantidade"
        ' 
        ' cln_valor
        ' 
        cln_valor.HeaderText = "valor"
        cln_valor.Name = "cln_valor"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        Panel1.Controls.Add(dgv_relat_estoque)
        Panel1.Location = New Point(186, 32)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(405, 370)
        Panel1.TabIndex = 1
        ' 
        ' frm_relat_estoque
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        DoubleBuffered = True
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frm_relat_estoque"
        Text = "RELATÓRIO DE ESTOQUE"
        CType(dgv_relat_estoque, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgv_relat_estoque As DataGridView
    Friend WithEvents cln_produto As DataGridViewTextBoxColumn
    Friend WithEvents cln_quantidade As DataGridViewTextBoxColumn
    Friend WithEvents cln_valor As DataGridViewTextBoxColumn
    Friend WithEvents Panel1 As Panel
End Class
