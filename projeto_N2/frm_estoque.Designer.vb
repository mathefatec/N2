<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_estoque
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
        components = New ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_estoque))
        Panel1 = New Panel()
        cmb_nome_produto = New ComboBox()
        rdo_saida = New RadioButton()
        rdo_entrada = New RadioButton()
        btn_confirmar = New Button()
        Label3 = New Label()
        Label2 = New Label()
        txt_quantidade = New TextBox()
        Label1 = New Label()
        NotifyIcon1 = New NotifyIcon(components)
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        Panel1.Controls.Add(cmb_nome_produto)
        Panel1.Controls.Add(rdo_saida)
        Panel1.Controls.Add(rdo_entrada)
        Panel1.Controls.Add(btn_confirmar)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(txt_quantidade)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(118, 88)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(565, 275)
        Panel1.TabIndex = 2
        ' 
        ' cmb_nome_produto
        ' 
        cmb_nome_produto.FormattingEnabled = True
        cmb_nome_produto.Location = New Point(113, 137)
        cmb_nome_produto.Name = "cmb_nome_produto"
        cmb_nome_produto.Size = New Size(342, 23)
        cmb_nome_produto.TabIndex = 21
        ' 
        ' rdo_saida
        ' 
        rdo_saida.AutoSize = True
        rdo_saida.Font = New Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rdo_saida.ForeColor = SystemColors.ControlLightLight
        rdo_saida.Location = New Point(289, 74)
        rdo_saida.Name = "rdo_saida"
        rdo_saida.Size = New Size(91, 34)
        rdo_saida.TabIndex = 20
        rdo_saida.TabStop = True
        rdo_saida.Text = "SAÍDA"
        rdo_saida.UseVisualStyleBackColor = True
        ' 
        ' rdo_entrada
        ' 
        rdo_entrada.AutoSize = True
        rdo_entrada.Font = New Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rdo_entrada.ForeColor = SystemColors.ControlLightLight
        rdo_entrada.Location = New Point(113, 74)
        rdo_entrada.Name = "rdo_entrada"
        rdo_entrada.Size = New Size(126, 34)
        rdo_entrada.TabIndex = 19
        rdo_entrada.TabStop = True
        rdo_entrada.Text = "ENTRADA"
        rdo_entrada.UseVisualStyleBackColor = True
        ' 
        ' btn_confirmar
        ' 
        btn_confirmar.BackColor = Color.White
        btn_confirmar.ForeColor = SystemColors.ControlText
        btn_confirmar.Location = New Point(444, 237)
        btn_confirmar.Name = "btn_confirmar"
        btn_confirmar.Size = New Size(109, 25)
        btn_confirmar.TabIndex = 5
        btn_confirmar.Text = "CONFIRMAR"
        btn_confirmar.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ControlLightLight
        Label3.Location = New Point(113, 173)
        Label3.Name = "Label3"
        Label3.Size = New Size(92, 18)
        Label3.TabIndex = 4
        Label3.Text = "Quantidade:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ControlLightLight
        Label2.Location = New Point(113, 116)
        Label2.Name = "Label2"
        Label2.Size = New Size(134, 18)
        Label2.TabIndex = 3
        Label2.Text = "Nome do Produto :"
        ' 
        ' txt_quantidade
        ' 
        txt_quantidade.Location = New Point(113, 194)
        txt_quantidade.Name = "txt_quantidade"
        txt_quantidade.Size = New Size(342, 23)
        txt_quantidade.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ControlLightLight
        Label1.Location = New Point(129, 16)
        Label1.Name = "Label1"
        Label1.Size = New Size(311, 37)
        Label1.TabIndex = 0
        Label1.Text = "CONTROLE DE ESTOQUE"
        ' 
        ' NotifyIcon1
        ' 
        NotifyIcon1.Text = "NotifyIcon1"
        NotifyIcon1.Visible = True
        ' 
        ' frm_estoque
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        DoubleBuffered = True
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frm_estoque"
        Text = "ESTOQUE"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btn_confirmar As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_quantidade As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents rdo_entrada As RadioButton
    Friend WithEvents rdo_saida As RadioButton
    Friend WithEvents cmb_nome_produto As ComboBox
    Friend WithEvents NotifyIcon1 As NotifyIcon
End Class
