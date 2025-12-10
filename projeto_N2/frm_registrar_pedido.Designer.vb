<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_registrar_pedido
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_registrar_pedido))
        Panel1 = New Panel()
        cmb_recheio = New ComboBox()
        cmb_cobertura = New ComboBox()
        cmb_produto = New ComboBox()
        Label8 = New Label()
        Label7 = New Label()
        Label1 = New Label()
        mtxt_data_entrega = New MaskedTextBox()
        btn_confirmar = New Button()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        txt_observacoes = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        txt_quantidade = New TextBox()
        txt_cpf = New TextBox()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        Panel1.Controls.Add(txt_cpf)
        Panel1.Controls.Add(cmb_recheio)
        Panel1.Controls.Add(cmb_cobertura)
        Panel1.Controls.Add(cmb_produto)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(Label7)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(mtxt_data_entrega)
        Panel1.Controls.Add(btn_confirmar)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(txt_observacoes)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(txt_quantidade)
        Panel1.Location = New Point(200, 24)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(401, 403)
        Panel1.TabIndex = 2
        ' 
        ' cmb_recheio
        ' 
        cmb_recheio.FormattingEnabled = True
        cmb_recheio.Location = New Point(202, 179)
        cmb_recheio.Name = "cmb_recheio"
        cmb_recheio.Size = New Size(169, 23)
        cmb_recheio.TabIndex = 27
        ' 
        ' cmb_cobertura
        ' 
        cmb_cobertura.FormattingEnabled = True
        cmb_cobertura.Location = New Point(29, 179)
        cmb_cobertura.Name = "cmb_cobertura"
        cmb_cobertura.Size = New Size(169, 23)
        cmb_cobertura.TabIndex = 26
        ' 
        ' cmb_produto
        ' 
        cmb_produto.FormattingEnabled = True
        cmb_produto.Location = New Point(29, 123)
        cmb_produto.Name = "cmb_produto"
        cmb_produto.Size = New Size(169, 23)
        cmb_produto.TabIndex = 25
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = SystemColors.ControlLightLight
        Label8.Location = New Point(204, 217)
        Label8.Name = "Label8"
        Label8.Size = New Size(109, 18)
        Label8.TabIndex = 24
        Label8.Text = "CPF do Cliente:"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = SystemColors.ControlLightLight
        Label7.Location = New Point(204, 158)
        Label7.Name = "Label7"
        Label7.Size = New Size(63, 18)
        Label7.TabIndex = 23
        Label7.Text = "Recheio:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ControlLightLight
        Label1.Location = New Point(204, 94)
        Label1.Name = "Label1"
        Label1.Size = New Size(123, 18)
        Label1.TabIndex = 22
        Label1.Text = "Data de Entrega:"
        ' 
        ' mtxt_data_entrega
        ' 
        mtxt_data_entrega.Location = New Point(204, 123)
        mtxt_data_entrega.Mask = "00/00/0000"
        mtxt_data_entrega.Name = "mtxt_data_entrega"
        mtxt_data_entrega.Size = New Size(73, 23)
        mtxt_data_entrega.TabIndex = 21
        mtxt_data_entrega.ValidatingType = GetType(Date)
        ' 
        ' btn_confirmar
        ' 
        btn_confirmar.BackColor = Color.White
        btn_confirmar.ForeColor = SystemColors.ControlText
        btn_confirmar.Location = New Point(275, 352)
        btn_confirmar.Name = "btn_confirmar"
        btn_confirmar.Size = New Size(109, 25)
        btn_confirmar.TabIndex = 18
        btn_confirmar.Text = "CONFIRMAR"
        btn_confirmar.UseVisualStyleBackColor = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = SystemColors.ControlLightLight
        Label6.Location = New Point(11, 31)
        Label6.Name = "Label6"
        Label6.Size = New Size(373, 37)
        Label6.TabIndex = 14
        Label6.Text = "CONTROLE DE FUNCIONÁRIO"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ControlLightLight
        Label5.Location = New Point(29, 217)
        Label5.Name = "Label5"
        Label5.Size = New Size(128, 18)
        Label5.TabIndex = 13
        Label5.Text = "Quantidade/Peso:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ControlLightLight
        Label4.Location = New Point(29, 276)
        Label4.Name = "Label4"
        Label4.Size = New Size(89, 18)
        Label4.TabIndex = 11
        Label4.Text = "Obervações:"
        ' 
        ' txt_observacoes
        ' 
        txt_observacoes.Location = New Point(29, 297)
        txt_observacoes.Name = "txt_observacoes"
        txt_observacoes.Size = New Size(342, 23)
        txt_observacoes.TabIndex = 10
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ControlLightLight
        Label3.Location = New Point(29, 158)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 18)
        Label3.TabIndex = 9
        Label3.Text = "Cobertura:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ControlLightLight
        Label2.Location = New Point(29, 94)
        Label2.Name = "Label2"
        Label2.Size = New Size(65, 18)
        Label2.TabIndex = 5
        Label2.Text = "Produto:"
        ' 
        ' txt_quantidade
        ' 
        txt_quantidade.Location = New Point(29, 238)
        txt_quantidade.Name = "txt_quantidade"
        txt_quantidade.Size = New Size(169, 23)
        txt_quantidade.TabIndex = 4
        ' 
        ' txt_cpf
        ' 
        txt_cpf.Location = New Point(202, 238)
        txt_cpf.Name = "txt_cpf"
        txt_cpf.Size = New Size(151, 23)
        txt_cpf.TabIndex = 28
        ' 
        ' frm_registrar_pedido
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        DoubleBuffered = True
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frm_registrar_pedido"
        Text = "REGISTRAR PEDIDOS"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btn_confirmar As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_observacoes As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_quantidade As TextBox
    Friend WithEvents mtxt_data_entrega As MaskedTextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents cmb_recheio As ComboBox
    Friend WithEvents cmb_cobertura As ComboBox
    Friend WithEvents cmb_produto As ComboBox
    Friend WithEvents txt_cpf As TextBox
End Class
