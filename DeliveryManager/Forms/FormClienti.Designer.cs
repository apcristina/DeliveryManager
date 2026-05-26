namespace DeliveryManager.Forms
{
    partial class FormClienti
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
            this.dgvClienti = new System.Windows.Forms.DataGridView();
            this.gbClienti = new System.Windows.Forms.GroupBox();
            this.btnEditeazaClient = new System.Windows.Forms.Button();
            this.btnAdaugaClient = new System.Windows.Forms.Button();
            this.btnStergeClient = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClienti)).BeginInit();
            this.gbClienti.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvClienti
            // 
            this.dgvClienti.AllowUserToAddRows = false;
            this.dgvClienti.AllowUserToDeleteRows = false;
            this.dgvClienti.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvClienti.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.Disable;
            this.dgvClienti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.OrangeRed;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvClienti.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvClienti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvClienti.Location = new System.Drawing.Point(0, 0);
            this.dgvClienti.MultiSelect = false;
            this.dgvClienti.Name = "dgvClienti";
            this.dgvClienti.ReadOnly = true;
            this.dgvClienti.RowHeadersVisible = false;
            this.dgvClienti.RowHeadersWidth = 51;
            this.dgvClienti.RowTemplate.Height = 24;
            this.dgvClienti.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClienti.Size = new System.Drawing.Size(800, 450);
            this.dgvClienti.TabIndex = 0;
            // 
            // gbClienti
            // 
            this.gbClienti.Controls.Add(this.btnEditeazaClient);
            this.gbClienti.Controls.Add(this.btnAdaugaClient);
            this.gbClienti.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbClienti.Location = new System.Drawing.Point(0, 386);
            this.gbClienti.Name = "gbClienti";
            this.gbClienti.Size = new System.Drawing.Size(800, 64);
            this.gbClienti.TabIndex = 3;
            this.gbClienti.TabStop = false;
            // 
            // btnEditeazaClient
            // 
            this.btnEditeazaClient.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnEditeazaClient.Location = new System.Drawing.Point(162, 18);
            this.btnEditeazaClient.Name = "btnEditeazaClient";
            this.btnEditeazaClient.Size = new System.Drawing.Size(181, 43);
            this.btnEditeazaClient.TabIndex = 1;
            this.btnEditeazaClient.Text = "Editeaza";
            this.btnEditeazaClient.UseVisualStyleBackColor = true;
            this.btnEditeazaClient.Click += new System.EventHandler(this.btnEditeazaClient_Click);
            // 
            // btnAdaugaClient
            // 
            this.btnAdaugaClient.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnAdaugaClient.Location = new System.Drawing.Point(3, 18);
            this.btnAdaugaClient.Name = "btnAdaugaClient";
            this.btnAdaugaClient.Size = new System.Drawing.Size(159, 43);
            this.btnAdaugaClient.TabIndex = 0;
            this.btnAdaugaClient.Text = "Adauga";
            this.btnAdaugaClient.UseVisualStyleBackColor = true;
            this.btnAdaugaClient.Click += new System.EventHandler(this.btnAdaugaClient_Click);
            // 
            // btnStergeClient
            // 
            this.btnStergeClient.Location = new System.Drawing.Point(0, 0);
            this.btnStergeClient.Name = "btnStergeClient";
            this.btnStergeClient.Size = new System.Drawing.Size(75, 23);
            this.btnStergeClient.TabIndex = 0;
            // 
            // FormClienti
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbClienti);
            this.Controls.Add(this.dgvClienti);
            this.Name = "FormClienti";
            this.Text = "FormClienti";
            this.Load += new System.EventHandler(this.FormClienti_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClienti)).EndInit();
            this.gbClienti.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvClienti;
        private System.Windows.Forms.GroupBox gbClienti;
        private System.Windows.Forms.Button btnStergeClient;
        private System.Windows.Forms.Button btnEditeazaClient;
        private System.Windows.Forms.Button btnAdaugaClient;
    }
}