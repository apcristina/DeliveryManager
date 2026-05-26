namespace DeliveryManager.Forms
{
    partial class FormAdaugaCurier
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
            this.lblNumeCurier = new System.Windows.Forms.Label();
            this.lblTelefonCurier = new System.Windows.Forms.Label();
            this.lblZonaCurier = new System.Windows.Forms.Label();
            this.txtNumeCurier = new System.Windows.Forms.TextBox();
            this.txtTelefonCurier = new System.Windows.Forms.TextBox();
            this.txtZonaCurier = new System.Windows.Forms.TextBox();
            this.btnSalveazaCurier = new System.Windows.Forms.Button();
            this.epCurier = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.epCurier)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNumeCurier
            // 
            this.lblNumeCurier.AutoSize = true;
            this.lblNumeCurier.Location = new System.Drawing.Point(29, 12);
            this.lblNumeCurier.Name = "lblNumeCurier";
            this.lblNumeCurier.Size = new System.Drawing.Size(94, 16);
            this.lblNumeCurier.TabIndex = 0;
            this.lblNumeCurier.Text = "Nume complet";
            // 
            // lblTelefonCurier
            // 
            this.lblTelefonCurier.AutoSize = true;
            this.lblTelefonCurier.Location = new System.Drawing.Point(29, 51);
            this.lblTelefonCurier.Name = "lblTelefonCurier";
            this.lblTelefonCurier.Size = new System.Drawing.Size(53, 16);
            this.lblTelefonCurier.TabIndex = 1;
            this.lblTelefonCurier.Text = "Telefon";
            // 
            // lblZonaCurier
            // 
            this.lblZonaCurier.AutoSize = true;
            this.lblZonaCurier.Location = new System.Drawing.Point(29, 95);
            this.lblZonaCurier.Name = "lblZonaCurier";
            this.lblZonaCurier.Size = new System.Drawing.Size(38, 16);
            this.lblZonaCurier.TabIndex = 2;
            this.lblZonaCurier.Text = "Zona";
            // 
            // txtNumeCurier
            // 
            this.txtNumeCurier.Location = new System.Drawing.Point(141, 6);
            this.txtNumeCurier.Name = "txtNumeCurier";
            this.txtNumeCurier.Size = new System.Drawing.Size(197, 22);
            this.txtNumeCurier.TabIndex = 3;
            // 
            // txtTelefonCurier
            // 
            this.txtTelefonCurier.Location = new System.Drawing.Point(141, 48);
            this.txtTelefonCurier.Name = "txtTelefonCurier";
            this.txtTelefonCurier.Size = new System.Drawing.Size(174, 22);
            this.txtTelefonCurier.TabIndex = 4;
            // 
            // txtZonaCurier
            // 
            this.txtZonaCurier.Location = new System.Drawing.Point(141, 92);
            this.txtZonaCurier.Name = "txtZonaCurier";
            this.txtZonaCurier.Size = new System.Drawing.Size(100, 22);
            this.txtZonaCurier.TabIndex = 5;
            // 
            // btnSalveazaCurier
            // 
            this.btnSalveazaCurier.Location = new System.Drawing.Point(32, 145);
            this.btnSalveazaCurier.Name = "btnSalveazaCurier";
            this.btnSalveazaCurier.Size = new System.Drawing.Size(113, 39);
            this.btnSalveazaCurier.TabIndex = 6;
            this.btnSalveazaCurier.Text = "Salveaza";
            this.btnSalveazaCurier.UseVisualStyleBackColor = true;
            this.btnSalveazaCurier.Click += new System.EventHandler(this.btnSalveazaCurier_Click);
            // 
            // epCurier
            // 
            this.epCurier.ContainerControl = this;
            // 
            // FormAdaugaCurier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 266);
            this.Controls.Add(this.btnSalveazaCurier);
            this.Controls.Add(this.txtZonaCurier);
            this.Controls.Add(this.txtTelefonCurier);
            this.Controls.Add(this.txtNumeCurier);
            this.Controls.Add(this.lblZonaCurier);
            this.Controls.Add(this.lblTelefonCurier);
            this.Controls.Add(this.lblNumeCurier);
            this.Name = "FormAdaugaCurier";
            this.Text = "FormAdaugaCurier";
            ((System.ComponentModel.ISupportInitialize)(this.epCurier)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNumeCurier;
        private System.Windows.Forms.Label lblTelefonCurier;
        private System.Windows.Forms.Label lblZonaCurier;
        private System.Windows.Forms.TextBox txtNumeCurier;
        private System.Windows.Forms.TextBox txtTelefonCurier;
        private System.Windows.Forms.TextBox txtZonaCurier;
        private System.Windows.Forms.Button btnSalveazaCurier;
        private System.Windows.Forms.ErrorProvider epCurier;
    }
}