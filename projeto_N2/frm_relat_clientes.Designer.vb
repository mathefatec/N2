<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_relat_clientes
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_relat_clientes))
        dgv_clientes = New DataGridView()
        cln_nome = New DataGridViewTextBoxColumn()
        cln_email = New DataGridViewTextBoxColumn()
        cln_cpf = New DataGridViewTextBoxColumn()
        CType(dgv_clientes, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' dgv_clientes
        ' 
        dgv_clientes.BackgroundColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        dgv_clientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        dgv_clientes.Columns.AddRange(New DataGridViewColumn() {cln_nome, cln_email, cln_cpf})
        dgv_clientes.Location = New Point(34, 46)
        dgv_clientes.Name = "dgv_clientes"
        dgv_clientes.Size = New Size(701, 351)
        dgv_clientes.TabIndex = 1
        ' 
        ' cln_nome
        ' 
        cln_nome.HeaderText = "nome"
        cln_nome.Name = "cln_nome"
        ' 
        ' cln_email
        ' 
        cln_email.HeaderText = "email"
        cln_email.Name = "cln_email"
        ' 
        ' cln_cpf
        ' 
        cln_cpf.HeaderText = "CPF"
        cln_cpf.Name = "cln_cpf"
        ' 
        ' frm_relat_clientes
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(dgv_clientes)
        DoubleBuffered = True
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frm_relat_clientes"
        Text = "RELATÓROS DE CLIENTES"
        CType(dgv_clientes, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents dgv_clientes As DataGridView
    Friend WithEvents cln_nome As DataGridViewTextBoxColumn
    Friend WithEvents cln_email As DataGridViewTextBoxColumn
    Friend WithEvents cln_cpf As DataGridViewTextBoxColumn
End Class
