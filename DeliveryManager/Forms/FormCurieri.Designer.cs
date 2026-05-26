namespace DeliveryManager.Forms
{
    partial class FormCurieri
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
            this.dgvCurieri = new System.Windows.Forms.DataGridView();
            this.gbCurieri = new System.Windows.Forms.GroupBox();
            this.StergeCurier = new System.Windows.Forms.Button();
            this.btnEditeazaCurier = new System.Windows.Forms.Button();
            this.btnAdaugaCurier = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurieri)).BeginInit();
            this.gbCurieri.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvCurieri
            // 
            this.dgvCurieri.AllowUserToAddRows = false;
            this.dgvCurieri.AllowUserToDeleteRows = false;
            this.dgvCurieri.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCurieri.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.OrangeRed;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCurieri.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCurieri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCurieri.Location = new System.Drawing.Point(0, 0);
            this.dgvCurieri.MultiSelect = false;
            this.dgvCurieri.Name = "dgvCurieri";
            this.dgvCurieri.ReadOnly = true;
            this.dgvCurieri.RowHeadersVisible = false;
            this.dgvCurieri.RowHeadersWidth = 51;
            this.dgvCurieri.RowTemplate.Height = 24;
            this.dgvCurieri.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCurieri.Size = new System.Drawing.Size(800, 450);
            this.dgvCurieri.TabIndex = 0;
            // 
            // gbCurieri
            // 
            this.gbCurieri.Controls.Add(this.StergeCurier);
            this.gbCurieri.Controls.Add(this.btnEditeazaCurier);
            this.gbCurieri.Controls.Add(this.btnAdaugaCurier);
            this.gbCurieri.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gbCurieri.Location = new System.Drawing.Point(0, 379);
            this.gbCurieri.Name = "gbCurieri";
            this.gbCurieri.Size = new System.Drawing.Size(800, 71);
            this.gbCurieri.TabIndex = 1;
            this.gbCurieri.TabStop = false;
            // 
            // StergeCurier
            // 
            this.StergeCurier.Dock = System.Windows.Forms.DockStyle.Left;
            this.StergeCurier.Location = new System.Drawing.Point(330, 18);
            this.StergeCurier.Name = "StergeCurier";
            this.StergeCurier.Size = new System.Drawing.Size(164, 50);
            this.StergeCurier.TabIndex = 2;
            this.StergeCurier.Text = "Sterge";
            this.StergeCurier.UseVisualStyleBackColor = true;
            this.StergeCurier.Click += new System.EventHandler(this.StergeCurier_Click);
            // 
            // btnEditeazaCurier
            // 
            this.btnEditeazaCurier.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnEditeazaCurier.Location = new System.Drawing.Point(180, 18);
            this.btnEditeazaCurier.Name = "btnEditeazaCurier";
            this.btnEditeazaCurier.Size = new System.Drawing.Size(150, 50);
            this.btnEditeazaCurier.TabIndex = 1;
            this.btnEditeazaCurier.Text = "Editeaza";
            this.btnEditeazaCurier.UseVisualStyleBackColor = true;
            this.btnEditeazaCurier.Click += new System.EventHandler(this.btnEditeazaCurier_Click);
            // 
            // btnAdaugaCurier
            // 
            this.btnAdaugaCurier.Dock = System.Windows.Forms.DockStyle.Left;
            this.btnAdaugaCurier.Location = new System.Drawing.Point(3, 18);
            this.btnAdaugaCurier.Name = "btnAdaugaCurier";
            this.btnAdaugaCurier.Size = new System.Drawing.Size(177, 50);
            this.btnAdaugaCurier.TabIndex = 0;
            this.btnAdaugaCurier.Text = "Adauga";
            this.btnAdaugaCurier.UseVisualStyleBackColor = true;
            this.btnAdaugaCurier.Click += new System.EventHandler(this.btnAdaugaCurier_Click);
            // 
            // FormCurieri
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.gbCurieri);
            this.Controls.Add(this.dgvCurieri);
            this.Name = "FormCurieri";
            this.Text = "FormCurieri";
            this.Load += new System.EventHandler(this.FormCurieri_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCurieri)).EndInit();
            this.gbCurieri.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCurieri;
        private System.Windows.Forms.GroupBox gbCurieri;
        private System.Windows.Forms.Button btnAdaugaCurier;
        private System.Windows.Forms.Button StergeCurier;
        private System.Windows.Forms.Button btnEditeazaCurier;
    }
}