namespace DeliveryManager.Forms
{
    partial class FormLivrari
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvLivrari = new System.Windows.Forms.DataGridView();
            this.gbLivrari = new System.Windows.Forms.GroupBox();
            this.btnStergeLivrare = new System.Windows.Forms.Button();
            this.btnSchimbaStatus = new System.Windows.Forms.Button();
            this.btnAdaugaLivrare = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivrari)).BeginInit();
            this.gbLivrari.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvLivrari
            // 
            this.dgvLivrari.AllowUserToAddRows = false;
            this.dgvLivrari.AllowUserToDeleteRows = false;
            this.dgvLivrari.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLivrari.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.OrangeRed;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLivrari.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvLivrari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLivrari.Location = new System.Drawing.Point(0, 0);
            this.dgvLivrari.MultiSelect = false;
            this.dgvLivrari.Name = "dgvLivrari";
            this.dgvLivrari.ReadOnly = true;
            this.dgvLivrari.RowHeadersVisible = false;
            this.dgvLivrari.RowHeadersWidth = 51;
            this.dgvLivrari.RowTemplate.Height = 24;
            this.dgvLivrari.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLivrari.Size = new System.Drawing.Size(800, 450);
            this.dgvLivrari.TabIndex = 0;
            // 
            // gbLivrari
            // 
            this.gbLivrari.Controls.Add(this.btnStergeLivrare);
            this.gbLivrari.Controls.Add(this.btnSchimbaStatus);
            this.gbLivrari.Controls.Add(this.btnAdaugaLivrare);
            this.gbLivrari.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbLivrari.Location = new System.Drawing.Point(0, 350);
            this.gbLivrari.Name = "gbLivrari";
            this.gbLivrari.Size = new System.Drawing.Size(800, 100);
            this.gbLivrari.TabIndex = 1;
            this.gbLivrari.TabStop = false;
            // 
            // btnStergeLivrare
            // 
            this.btnStergeLivrare.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnStergeLivrare.Location = new System.Drawing.Point(340, 18);
            this.btnStergeLivrare.Name = "btnStergeLivrare";
            this.btnStergeLivrare.Size = new System.Drawing.Size(173, 79);
            this.btnStergeLivrare.TabIndex = 2;
            this.btnStergeLivrare.Text = "Sterge livrare";
            this.btnStergeLivrare.UseVisualStyleBackColor = true;
            this.btnStergeLivrare.Click += new System.EventHandler(this.btnStergeLivrare_Click);
            // 
            // btnSchimbaStatus
            // 
            this.btnSchimbaStatus.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnSchimbaStatus.Location = new System.Drawing.Point(162, 18);
            this.btnSchimbaStatus.Name = "btnSchimbaStatus";
            this.btnSchimbaStatus.Size = new System.Drawing.Size(178, 79);
            this.btnSchimbaStatus.TabIndex = 1;
            this.btnSchimbaStatus.Text = "Avanseaza status";
            this.btnSchimbaStatus.UseVisualStyleBackColor = true;
            this.btnSchimbaStatus.Click += new System.EventHandler(this.btnSchimbaStatus_Click);
            // 
            // btnAdaugaLivrare
            // 
            this.btnAdaugaLivrare.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnAdaugaLivrare.Location = new System.Drawing.Point(3, 18);
            this.btnAdaugaLivrare.Name = "btnAdaugaLivrare";
            this.btnAdaugaLivrare.Size = new System.Drawing.Size(159, 79);
            this.btnAdaugaLivrare.TabIndex = 0;
            this.btnAdaugaLivrare.Text = "Adauga livrare";
            this.btnAdaugaLivrare.UseVisualStyleBackColor = true;
            this.btnAdaugaLivrare.Click += new System.EventHandler(this.btnAdaugaLivrare_Click);
            // 
            // FormLivrari
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbLivrari);
            this.Controls.Add(this.dgvLivrari);
            this.Name = "FormLivrari";
            this.Text = "FormLivrari";
            this.Load += new System.EventHandler(this.FormLivrari_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLivrari)).EndInit();
            this.gbLivrari.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvLivrari;
        private System.Windows.Forms.GroupBox gbLivrari;
        private System.Windows.Forms.Button btnStergeLivrare;
        private System.Windows.Forms.Button btnSchimbaStatus;
        private System.Windows.Forms.Button btnAdaugaLivrare;
    }
}