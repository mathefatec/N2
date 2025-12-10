<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_cad_fun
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_cad_fun))
        Panel1 = New Panel()
        btn_confirmar = New Button()
        btn_excluir = New Button()
        Label6 = New Label()
        Label5 = New Label()
        txt_nome = New TextBox()
        Label3 = New Label()
        txt_email = New TextBox()
        Label1 = New Label()
        txt_salario = New TextBox()
        Label2 = New Label()
        txt_cargo = New TextBox()
        Label4 = New Label()
        txt_senha = New TextBox()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(txt_senha)
        Panel1.Controls.Add(btn_confirmar)
        Panel1.Controls.Add(btn_excluir)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(txt_nome)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(txt_email)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(txt_salario)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(txt_cargo)
        Panel1.Location = New Point(200, 24)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(401, 403)
        Panel1.TabIndex = 1
        ' 
        ' btn_confirmar
        ' 
        btn_confirmar.BackColor = Color.White
        btn_confirmar.ForeColor = SystemColors.ControlText
        btn_confirmar.Location = New Point(275, 363)
        btn_confirmar.Name = "btn_confirmar"
        btn_confirmar.Size = New Size(109, 25)
        btn_confirmar.TabIndex = 18
        btn_confirmar.Text = "CONFIRMAR"
        btn_confirmar.UseVisualStyleBackColor = False
        ' 
        ' btn_excluir
        ' 
        btn_excluir.BackColor = Color.White
        btn_excluir.ForeColor = SystemColors.ControlText
        btn_excluir.Location = New Point(160, 363)
        btn_excluir.Name = "btn_excluir"
        btn_excluir.Size = New Size(109, 25)
        btn_excluir.TabIndex = 17
        btn_excluir.Text = "EXCLUIR"
        btn_excluir.UseVisualStyleBackColor = False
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
        Label5.Location = New Point(30, 200)
        Label5.Name = "Label5"
        Label5.Size = New Size(151, 18)
        Label5.TabIndex = 13
        Label5.Text = "Cargo do Funcionário:"
        ' 
        ' txt_nome
        ' 
        txt_nome.Location = New Point(29, 109)
        txt_nome.Name = "txt_nome"
        txt_nome.Size = New Size(342, 23)
        txt_nome.TabIndex = 12
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ControlLightLight
        Label3.Location = New Point(29, 144)
        Label3.Name = "Label3"
        Label3.Size = New Size(149, 18)
        Label3.TabIndex = 9
        Label3.Text = "Email do Funcionário:"
        ' 
        ' txt_email
        ' 
        txt_email.Location = New Point(29, 165)
        txt_email.Name = "txt_email"
        txt_email.Size = New Size(342, 23)
        txt_email.TabIndex = 8
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ControlLightLight
        Label1.Location = New Point(29, 256)
        Label1.Name = "Label1"
        Label1.Size = New Size(156, 18)
        Label1.TabIndex = 7
        Label1.Text = "Salário do Funcionário:"
        ' 
        ' txt_salario
        ' 
        txt_salario.Location = New Point(29, 277)
        txt_salario.Name = "txt_salario"
        txt_salario.Size = New Size(342, 23)
        txt_salario.TabIndex = 6
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ControlLightLight
        Label2.Location = New Point(29, 88)
        Label2.Name = "Label2"
        Label2.Size = New Size(152, 18)
        Label2.TabIndex = 5
        Label2.Text = "Nome do Funcionário:"
        ' 
        ' txt_cargo
        ' 
        txt_cargo.Location = New Point(29, 221)
        txt_cargo.Name = "txt_cargo"
        txt_cargo.Size = New Size(342, 23)
        txt_cargo.TabIndex = 4
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = SystemColors.ControlLightLight
        Label4.Location = New Point(30, 313)
        Label4.Name = "Label4"
        Label4.Size = New Size(152, 18)
        Label4.TabIndex = 20
        Label4.Text = "Senha do Funcionário:"
        ' 
        ' txt_senha
        ' 
        txt_senha.Location = New Point(30, 334)
        txt_senha.Name = "txt_senha"
        txt_senha.Size = New Size(342, 23)
        txt_senha.TabIndex = 19
        ' 
        ' frm_cad_fun
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        DoubleBuffered = True
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frm_cad_fun"
        Text = "CADASTRO FUNCIONÁRIOS"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btn_confirmar As Button
    Friend WithEvents btn_excluir As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txt_nome As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_email As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txt_salario As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_cargo As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txt_senha As TextBox
End Class
