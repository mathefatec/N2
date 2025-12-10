<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frm_login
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frm_login))
        Panel1 = New Panel()
        btn_confirmar = New Button()
        Label3 = New Label()
        Label2 = New Label()
        txt_senha = New TextBox()
        txt_email = New TextBox()
        Label1 = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        Panel1.Controls.Add(btn_confirmar)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(txt_senha)
        Panel1.Controls.Add(txt_email)
        Panel1.Controls.Add(Label1)
        Panel1.Location = New Point(118, 88)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(565, 275)
        Panel1.TabIndex = 3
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
        Label3.Location = New Point(113, 142)
        Label3.Name = "Label3"
        Label3.Size = New Size(52, 18)
        Label3.TabIndex = 4
        Label3.Text = "Senha:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Berlin Sans FB", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = SystemColors.ControlLightLight
        Label2.Location = New Point(113, 63)
        Label2.Name = "Label2"
        Label2.Size = New Size(134, 18)
        Label2.TabIndex = 3
        Label2.Text = "Email para acesso :"
        ' 
        ' txt_senha
        ' 
        txt_senha.Location = New Point(113, 163)
        txt_senha.Name = "txt_senha"
        txt_senha.Size = New Size(342, 23)
        txt_senha.TabIndex = 2
        ' 
        ' txt_email
        ' 
        txt_email.Location = New Point(113, 84)
        txt_email.Name = "txt_email"
        txt_email.Size = New Size(342, 23)
        txt_email.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ControlLightLight
        Label1.Location = New Point(223, 11)
        Label1.Name = "Label1"
        Label1.Size = New Size(95, 37)
        Label1.TabIndex = 0
        Label1.Text = "LOGIN"
        ' 
        ' frm_login
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(800, 450)
        Controls.Add(Panel1)
        DoubleBuffered = True
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "frm_login"
        Text = "LOGIN"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btn_confirmar As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txt_senha As TextBox
    Friend WithEvents txt_email As TextBox
    Friend WithEvents Label1 As Label
End Class
