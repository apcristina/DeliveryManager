namespace DeliveryManager.Forms
{
    partial class FormAdaugaClient
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpDatePersonale = new System.Windows.Forms.GroupBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblPrenume = new System.Windows.Forms.Label();
            this.lblNume = new System.Windows.Forms.Label();
            this.txtNume = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtPrenume = new System.Windows.Forms.TextBox();
            this.grpAdresaCompleta = new System.Windows.Forms.GroupBox();
            this.lblCodPostal = new System.Windows.Forms.Label();
            this.lblNumar = new System.Windows.Forms.Label();
            this.lblStrada = new System.Windows.Forms.Label();
            this.lblLocalitate = new System.Windows.Forms.Label();
            this.lblJudet = new System.Windows.Forms.Label();
            this.txtNumar = new System.Windows.Forms.TextBox();
            this.txtJudet = new System.Windows.Forms.TextBox();
            this.txtCodPostal = new System.Windows.Forms.TextBox();
            this.txtStrada = new System.Windows.Forms.TextBox();
            this.txtLocalitate = new System.Windows.Forms.TextBox();
            this.erp = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnSalveazaClient = new System.Windows.Forms.Button();
            this.grpDatePersonale.SuspendLayout();
            this.grpAdresaCompleta.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erp)).BeginInit();
            this.SuspendLayout();
            // 
            // grpDatePersonale
            // 
            this.grpDatePersonale.Controls.Add(this.lblEmail);
            this.grpDatePersonale.Controls.Add(this.lblTelefon);
            this.grpDatePersonale.Controls.Add(this.lblPrenume);
            this.grpDatePersonale.Controls.Add(this.lblNume);
            this.grpDatePersonale.Controls.Add(this.txtNume);
            this.grpDatePersonale.Controls.Add(this.txtEmail);
            this.grpDatePersonale.Controls.Add(this.txtTelefon);
            this.grpDatePersonale.Controls.Add(this.txtPrenume);
            this.grpDatePersonale.Location = new System.Drawing.Point(48, 41);
            this.grpDatePersonale.Name = "grpDatePersonale";
            this.grpDatePersonale.Size = new System.Drawing.Size(311, 165);
            this.grpDatePersonale.TabIndex = 0;
            this.grpDatePersonale.TabStop = false;
            this.grpDatePersonale.Text = "Date personale";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(37, 120);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(41, 16);
            this.lblEmail.TabIndex = 7;
            this.lblEmail.Text = "Email";
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(37, 92);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(53, 16);
            this.lblTelefon.TabIndex = 6;
            this.lblTelefon.Text = "Telefon";
            // 
            // lblPrenume
            // 
            this.lblPrenume.AutoSize = true;
            this.lblPrenume.Location = new System.Drawing.Point(37, 60);
            this.lblPrenume.Name = "lblPrenume";
            this.lblPrenume.Size = new System.Drawing.Size(61, 16);
            this.lblPrenume.TabIndex = 5;
            this.lblPrenume.Text = "Prenume";
            // 
            // lblNume
            // 
            this.lblNume.AutoSize = true;
            this.lblNume.Location = new System.Drawing.Point(37, 27);
            this.lblNume.Name = "lblNume";
            this.lblNume.Size = new System.Drawing.Size(43, 16);
            this.lblNume.TabIndex = 4;
            this.lblNume.Text = "Nume";
            // 
            // txtNume
            // 
            this.txtNume.Location = new System.Drawing.Point(120, 27);
            this.txtNume.Name = "txtNume";
            this.txtNume.Size = new System.Drawing.Size(161, 22);
            this.txtNume.TabIndex = 3;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(120, 120);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(161, 22);
            this.txtEmail.TabIndex = 2;
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(120, 92);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(161, 22);
            this.txtTelefon.TabIndex = 1;
            // 
            // txtPrenume
            // 
            this.txtPrenume.Location = new System.Drawing.Point(120, 60);
            this.txtPrenume.Name = "txtPrenume";
            this.txtPrenume.Size = new System.Drawing.Size(161, 22);
            this.txtPrenume.TabIndex = 0;
            // 
            // grpAdresaCompleta
            // 
            this.grpAdresaCompleta.Controls.Add(this.lblCodPostal);
            this.grpAdresaCompleta.Controls.Add(this.lblNumar);
            this.grpAdresaCompleta.Controls.Add(this.lblStrada);
            this.grpAdresaCompleta.Controls.Add(this.lblLocalitate);
            this.grpAdresaCompleta.Controls.Add(this.lblJudet);
            this.grpAdresaCompleta.Controls.Add(this.txtNumar);
            this.grpAdresaCompleta.Controls.Add(this.txtJudet);
            this.grpAdresaCompleta.Controls.Add(this.txtCodPostal);
            this.grpAdresaCompleta.Controls.Add(this.txtStrada);
            this.grpAdresaCompleta.Controls.Add(this.txtLocalitate);
            this.grpAdresaCompleta.Location = new System.Drawing.Point(414, 41);
            this.grpAdresaCompleta.Name = "grpAdresaCompleta";
            this.grpAdresaCompleta.Size = new System.Drawing.Size(311, 202);
            this.grpAdresaCompleta.TabIndex = 1;
            this.grpAdresaCompleta.TabStop = false;
            this.grpAdresaCompleta.Text = "Adresa completa";
            // 
            // lblCodPostal
            // 
            this.lblCodPostal.AutoSize = true;
            this.lblCodPostal.Location = new System.Drawing.Point(32, 164);
            this.lblCodPostal.Name = "lblCodPostal";
            this.lblCodPostal.Size = new System.Drawing.Size(70, 16);
            this.lblCodPostal.TabIndex = 13;
            this.lblCodPostal.Text = "CodPostal";
            // 
            // lblNumar
            // 
            this.lblNumar.AutoSize = true;
            this.lblNumar.Location = new System.Drawing.Point(32, 126);
            this.lblNumar.Name = "lblNumar";
            this.lblNumar.Size = new System.Drawing.Size(47, 16);
            this.lblNumar.TabIndex = 12;
            this.lblNumar.Text = "Numar";
            // 
            // lblStrada
            // 
            this.lblStrada.AutoSize = true;
            this.lblStrada.Location = new System.Drawing.Point(32, 87);
            this.lblStrada.Name = "lblStrada";
            this.lblStrada.Size = new System.Drawing.Size(47, 16);
            this.lblStrada.TabIndex = 11;
            this.lblStrada.Text = "Strada";
            // 
            // lblLocalitate
            // 
            this.lblLocalitate.AutoSize = true;
            this.lblLocalitate.Location = new System.Drawing.Point(32, 50);
            this.lblLocalitate.Name = "lblLocalitate";
            this.lblLocalitate.Size = new System.Drawing.Size(65, 16);
            this.lblLocalitate.TabIndex = 10;
            this.lblLocalitate.Text = "Localitate";
            // 
            // lblJudet
            // 
            this.lblJudet.AutoSize = true;
            this.lblJudet.Location = new System.Drawing.Point(32, 24);
            this.lblJudet.Name = "lblJudet";
            this.lblJudet.Size = new System.Drawing.Size(40, 16);
            this.lblJudet.TabIndex = 9;
            this.lblJudet.Text = "Judet";
            // 
            // txtNumar
            // 
            this.txtNumar.Location = new System.Drawing.Point(120, 126);
            this.txtNumar.Name = "txtNumar";
            this.txtNumar.Size = new System.Drawing.Size(161, 22);
            this.txtNumar.TabIndex = 8;
            // 
            // txtJudet
            // 
            this.txtJudet.Location = new System.Drawing.Point(120, 21);
            this.txtJudet.Name = "txtJudet";
            this.txtJudet.Size = new System.Drawing.Size(161, 22);
            this.txtJudet.TabIndex = 7;
            // 
            // txtCodPostal
            // 
            this.txtCodPostal.Location = new System.Drawing.Point(120, 164);
            this.txtCodPostal.Name = "txtCodPostal";
            this.txtCodPostal.Size = new System.Drawing.Size(161, 22);
            this.txtCodPostal.TabIndex = 6;
            // 
            // txtStrada
            // 
            this.txtStrada.Location = new System.Drawing.Point(120, 84);
            this.txtStrada.Name = "txtStrada";
            this.txtStrada.Size = new System.Drawing.Size(161, 22);
            this.txtStrada.TabIndex = 5;
            // 
            // txtLocalitate
            // 
            this.txtLocalitate.Location = new System.Drawing.Point(120, 47);
            this.txtLocalitate.Name = "txtLocalitate";
            this.txtLocalitate.Size = new System.Drawing.Size(161, 22);
            this.txtLocalitate.TabIndex = 4;
            // 
            // erp
            // 
            this.erp.ContainerControl = this;
            // 
            // btnSalveazaClient
            // 
            this.btnSalveazaClient.Location = new System.Drawing.Point(53, 220);
            this.btnSalveazaClient.Name = "btnSalveazaClient";
            this.btnSalveazaClient.Size = new System.Drawing.Size(306, 23);
            this.btnSalveazaClient.TabIndex = 3;
            this.btnSalveazaClient.Text = "Salveaza";
            this.btnSalveazaClient.UseVisualStyleBackColor = true;
            this.btnSalveazaClient.Click += new System.EventHandler(this.btnSalveazaClient_Click);
            // 
            // FormAdaugaClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 294);
            this.Controls.Add(this.btnSalveazaClient);
            this.Controls.Add(this.grpAdresaCompleta);
            this.Controls.Add(this.grpDatePersonale);
            this.Name = "FormAdaugaClient";
            this.Text = "FormAdaugaClient";
            this.grpDatePersonale.ResumeLayout(false);
            this.grpDatePersonale.PerformLayout();
            this.grpAdresaCompleta.ResumeLayout(false);
            this.grpAdresaCompleta.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.erp)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpDatePersonale;
        private System.Windows.Forms.TextBox txtNume;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.TextBox txtPrenume;
        private System.Windows.Forms.GroupBox grpAdresaCompleta;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.Label lblPrenume;
        private System.Windows.Forms.Label lblNume;
        private System.Windows.Forms.Label lblCodPostal;
        private System.Windows.Forms.Label lblNumar;
        private System.Windows.Forms.Label lblStrada;
        private System.Windows.Forms.Label lblLocalitate;
        private System.Windows.Forms.Label lblJudet;
        private System.Windows.Forms.TextBox txtNumar;
        private System.Windows.Forms.TextBox txtJudet;
        private System.Windows.Forms.TextBox txtCodPostal;
        private System.Windows.Forms.TextBox txtStrada;
        private System.Windows.Forms.TextBox txtLocalitate;
        private System.Windows.Forms.ErrorProvider erp;
        private System.Windows.Forms.Button btnSalveazaClient;
    }
}