namespace DeliveryManager.Forms
{
    partial class FormAdaugaLivrare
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
            this.cmbExpeditor = new System.Windows.Forms.ComboBox();
            this.cmbDestinatar = new System.Windows.Forms.ComboBox();
            this.cmbCurier = new System.Windows.Forms.ComboBox();
            this.txtValoare = new System.Windows.Forms.TextBox();
            this.txtGreutate = new System.Windows.Forms.TextBox();
            this.btnSalveaza = new System.Windows.Forms.Button();
            this.btnAnuleaza = new System.Windows.Forms.Button();
            this.lblExpeditor = new System.Windows.Forms.Label();
            this.lblDestinatar = new System.Windows.Forms.Label();
            this.lblValoare = new System.Windows.Forms.Label();
            this.lblGreutate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cmbExpeditor
            // 
            this.cmbExpeditor.FormattingEnabled = true;
            this.cmbExpeditor.Location = new System.Drawing.Point(146, 24);
            this.cmbExpeditor.Name = "cmbExpeditor";
            this.cmbExpeditor.Size = new System.Drawing.Size(292, 24);
            this.cmbExpeditor.TabIndex = 0;
            // 
            // cmbDestinatar
            // 
            this.cmbDestinatar.FormattingEnabled = true;
            this.cmbDestinatar.Location = new System.Drawing.Point(146, 74);
            this.cmbDestinatar.Name = "cmbDestinatar";
            this.cmbDestinatar.Size = new System.Drawing.Size(292, 24);
            this.cmbDestinatar.TabIndex = 1;
            // 
            // cmbCurier
            // 
            this.cmbCurier.FormattingEnabled = true;
            this.cmbCurier.Location = new System.Drawing.Point(479, 226);
            this.cmbCurier.Name = "cmbCurier";
            this.cmbCurier.Size = new System.Drawing.Size(292, 24);
            this.cmbCurier.TabIndex = 2;
            this.cmbCurier.Visible = false;
            // 
            // txtValoare
            // 
            this.txtValoare.Location = new System.Drawing.Point(146, 131);
            this.txtValoare.Name = "txtValoare";
            this.txtValoare.Size = new System.Drawing.Size(100, 22);
            this.txtValoare.TabIndex = 3;
            // 
            // txtGreutate
            // 
            this.txtGreutate.Location = new System.Drawing.Point(146, 178);
            this.txtGreutate.Name = "txtGreutate";
            this.txtGreutate.Size = new System.Drawing.Size(100, 22);
            this.txtGreutate.TabIndex = 4;
            // 
            // btnSalveaza
            // 
            this.btnSalveaza.Location = new System.Drawing.Point(51, 285);
            this.btnSalveaza.Name = "btnSalveaza";
            this.btnSalveaza.Size = new System.Drawing.Size(141, 35);
            this.btnSalveaza.TabIndex = 5;
            this.btnSalveaza.Text = "Salveaza";
            this.btnSalveaza.UseVisualStyleBackColor = true;
            this.btnSalveaza.Click += new System.EventHandler(this.btnSalveaza_Click);
            // 
            // btnAnuleaza
            // 
            this.btnAnuleaza.Location = new System.Drawing.Point(217, 285);
            this.btnAnuleaza.Name = "btnAnuleaza";
            this.btnAnuleaza.Size = new System.Drawing.Size(156, 35);
            this.btnAnuleaza.TabIndex = 6;
            this.btnAnuleaza.Text = "Anuleaza";
            this.btnAnuleaza.UseVisualStyleBackColor = true;
            this.btnAnuleaza.Click += new System.EventHandler(this.btnAnuleaza_Click);
            // 
            // lblExpeditor
            // 
            this.lblExpeditor.AutoSize = true;
            this.lblExpeditor.Location = new System.Drawing.Point(48, 31);
            this.lblExpeditor.Name = "lblExpeditor";
            this.lblExpeditor.Size = new System.Drawing.Size(64, 16);
            this.lblExpeditor.TabIndex = 7;
            this.lblExpeditor.Text = "Expeditor";
            // 
            // lblDestinatar
            // 
            this.lblDestinatar.AutoSize = true;
            this.lblDestinatar.Location = new System.Drawing.Point(48, 74);
            this.lblDestinatar.Name = "lblDestinatar";
            this.lblDestinatar.Size = new System.Drawing.Size(68, 16);
            this.lblDestinatar.TabIndex = 8;
            this.lblDestinatar.Text = "Destinatar";
            // 
            // lblValoare
            // 
            this.lblValoare.AutoSize = true;
            this.lblValoare.Location = new System.Drawing.Point(48, 131);
            this.lblValoare.Name = "lblValoare";
            this.lblValoare.Size = new System.Drawing.Size(55, 16);
            this.lblValoare.TabIndex = 10;
            this.lblValoare.Text = "Valoare";
            // 
            // lblGreutate
            // 
            this.lblGreutate.AutoSize = true;
            this.lblGreutate.Location = new System.Drawing.Point(45, 178);
            this.lblGreutate.Name = "lblGreutate";
            this.lblGreutate.Size = new System.Drawing.Size(58, 16);
            this.lblGreutate.TabIndex = 11;
            this.lblGreutate.Text = "Greutate";
            // 
            // FormAdaugaLivrare
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 354);
            this.Controls.Add(this.lblGreutate);
            this.Controls.Add(this.lblValoare);
            this.Controls.Add(this.lblDestinatar);
            this.Controls.Add(this.lblExpeditor);
            this.Controls.Add(this.btnAnuleaza);
            this.Controls.Add(this.btnSalveaza);
            this.Controls.Add(this.txtGreutate);
            this.Controls.Add(this.txtValoare);
            this.Controls.Add(this.cmbCurier);
            this.Controls.Add(this.cmbDestinatar);
            this.Controls.Add(this.cmbExpeditor);
            this.Name = "FormAdaugaLivrare";
            this.Text = "FormAdaugaLivrare";
            this.Load += new System.EventHandler(this.FormAdaugaLivrare_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbExpeditor;
        private System.Windows.Forms.ComboBox cmbDestinatar;
        private System.Windows.Forms.ComboBox cmbCurier;
        private System.Windows.Forms.TextBox txtValoare;
        private System.Windows.Forms.TextBox txtGreutate;
        private System.Windows.Forms.Button btnSalveaza;
        private System.Windows.Forms.Button btnAnuleaza;
        private System.Windows.Forms.Label lblExpeditor;
        private System.Windows.Forms.Label lblDestinatar;
        private System.Windows.Forms.Label lblValoare;
        private System.Windows.Forms.Label lblGreutate;
    }
}