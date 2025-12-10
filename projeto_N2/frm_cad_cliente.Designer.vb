<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_cad_cliente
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_cad_cliente))
        Panel1 = New Panel()
        btn_confirmar = New Button()
        btn_excluir = New Button()
        Label6 = New Label()
        Label5 = New Label()
        Label3 = New Label()
        txt_email = New TextBox()
        Label2 = New Label()
        txt_nome = New TextBox()
        txt_cpf = New TextBox()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        Panel1.Controls.Add(txt_cpf)
        Panel1.Controls.Add(btn_confirmar)
        Panel1.Controls.Add(btn_excluir)
        Panel1.Controls.Add(Label6)
        Panel1.Controls.Add(Label5)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(txt_email)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(txt_nome)
        Panel1.Location = New Point(200, 24)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(401, 403)
        Panel1.TabIndex = 2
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
        Label6.Location = New Point(49, 28)
        Label6.Name = "Label6"
        Label6.Size = New Size(296, 37)
        Label6.TabIndex = 14
        Label6.Text = "CONTROLE DE CLIENTE"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = SystemColors.ControlLightLight
        Label5.Location = New Point(30, 103)
        Label5.Name = "Label5"
        Label5.Size = New Size(109, 18)
        Label5.TabIndex = 13
        Label5.Text = "CPF do Cliente:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = SystemColors.ControlLightLight
        Label3.Location = New Point(29, 186)
        Label3.Name = "Label3"
        Label3.Size = New Size(118, 18)
        Label3.TabIndex = 9
        Label3.Text = "Email do Cliente:"
        ' 
        ' txt_email
        ' 
        txt_email.Location = New Point(29, 207)
        txt_email.Name = "txt_email"
        txt_email.Size = New Size(342, 23)
        txt_email.TabIndex = 8
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ControlLightLight
        Label2.Location = New Point(29, 264)
        Label2.Name = "Label2"
        Label2.Size = New Size(121, 18)
        Label2.TabIndex = 5
        Label2.Text = "Nome do Cliente:"
        ' 
        ' txt_nome
        ' 
        txt_nome.Location = New Point(29, 285)
        txt_nome.Name = "txt_nome"
        txt_nome.Size = New Size(342, 23)
        txt_nome.TabIndex = 4
        ' 
        ' txt_cpf
        ' 
        txt_cpf.Location = New Point(29, 135)
        txt_cpf.Name = "txt_cpf"
        txt_cpf.Size = New Size(342, 23)
        txt_cpf.TabIndex = 19
        ' 
        ' frm_cad_cliente
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        DoubleBuffered = True
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frm_cad_cliente"
        Text = "frm_cad_cliente"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btn_confirmar As Button
    Friend WithEvents btn_excluir As Button
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txt_email As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_nome As TextBox
    Friend WithEvents txt_cpf As TextBox
End Class
