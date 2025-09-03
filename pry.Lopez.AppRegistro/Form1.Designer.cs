namespace pry.Lopez.AppRegistro
{
    partial class frmLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblUsuario = new Label();
            lblContraseña = new Label();
            txtUsuraio = new TextBox();
            txtContraseña = new TextBox();
            btnAceptar = new Button();
            btnCancelar = new Button();
            frmRegistros = new Label();
            SuspendLayout();
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUsuario.Location = new Point(36, 86);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(61, 15);
            lblUsuario.TabIndex = 0;
            lblUsuario.Text = "USUARIO";
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblContraseña.Location = new Point(36, 143);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(85, 15);
            lblContraseña.TabIndex = 1;
            lblContraseña.Text = "CONTRASEÑA";
            // 
            // txtUsuraio
            // 
            txtUsuraio.Location = new Point(191, 83);
            txtUsuraio.MaxLength = 20;
            txtUsuraio.Name = "txtUsuraio";
            txtUsuraio.Size = new Size(145, 23);
            txtUsuraio.TabIndex = 2;
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(191, 135);
            txtContraseña.MaxLength = 20;
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(145, 23);
            txtContraseña.TabIndex = 3;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(417, 86);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += BtnAceptar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.ForeColor = Color.Red;
            btnCancelar.Location = new Point(417, 135);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(75, 23);
            btnCancelar.TabIndex = 5;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            // 
            // frmRegistros
            // 
            frmRegistros.AutoSize = true;
            frmRegistros.BorderStyle = BorderStyle.Fixed3D;
            frmRegistros.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            frmRegistros.Location = new Point(157, 9);
            frmRegistros.Name = "frmRegistros";
            frmRegistros.Size = new Size(233, 47);
            frmRegistros.TabIndex = 6;
            frmRegistros.Text = "App Registros";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(551, 387);
            Controls.Add(frmRegistros);
            Controls.Add(btnCancelar);
            Controls.Add(btnAceptar);
            Controls.Add(txtContraseña);
            Controls.Add(txtUsuraio);
            Controls.Add(lblContraseña);
            Controls.Add(lblUsuario);
            Name = "frmLogin";
            Text = "LOGIN";
            Load += frmLogin_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblUsuario;
        private Label lblContraseña;
        private TextBox txtUsuraio;
        private TextBox txtContraseña;
        private Button btnAceptar;
        private Button btnCancelar;
        private Label frmRegistros;
    }
}
