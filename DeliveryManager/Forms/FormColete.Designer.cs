namespace DeliveryManager.Forms
{
    partial class FormColete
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
            this.dgvColete = new System.Windows.Forms.DataGridView();
            this.grpColeteCautare = new System.Windows.Forms.GroupBox();
            this.txtColeteCautare = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvColete)).BeginInit();
            this.grpColeteCautare.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvColete
            // 
            this.dgvColete.AllowUserToAddRows = false;
            this.dgvColete.AllowUserToDeleteRows = false;
            this.dgvColete.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvColete.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.OrangeRed;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvColete.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvColete.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvColete.Location = new System.Drawing.Point(0, 72);
            this.dgvColete.MultiSelect = false;
            this.dgvColete.Name = "dgvColete";
            this.dgvColete.ReadOnly = true;
            this.dgvColete.RowHeadersVisible = false;
            this.dgvColete.RowHeadersWidth = 51;
            this.dgvColete.RowTemplate.Height = 24;
            this.dgvColete.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvColete.Size = new System.Drawing.Size(800, 378);
            this.dgvColete.TabIndex = 0;
            // 
            // grpColeteCautare
            // 
            this.grpColeteCautare.Controls.Add(this.txtColeteCautare);
            this.grpColeteCautare.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpColeteCautare.Location = new System.Drawing.Point(0, 0);
            this.grpColeteCautare.Name = "grpColeteCautare";
            this.grpColeteCautare.Size = new System.Drawing.Size(800, 66);
            this.grpColeteCautare.TabIndex = 1;
            this.grpColeteCautare.TabStop = false;
            this.grpColeteCautare.Text = "Cautare dupa AWB";
            // 
            // txtColeteCautare
            // 
            this.txtColeteCautare.Location = new System.Drawing.Point(12, 21);
            this.txtColeteCautare.Name = "txtColeteCautare";
            this.txtColeteCautare.Size = new System.Drawing.Size(344, 22);
            this.txtColeteCautare.TabIndex = 0;
            this.txtColeteCautare.TextChanged += new System.EventHandler(this.txtColeteCautare_TextChanged);
            // 
            // FormColete
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.grpColeteCautare);
            this.Controls.Add(this.dgvColete);
            this.Name = "FormColete";
            this.Text = "FormColete";
            this.Load += new System.EventHandler(this.FormColete_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvColete)).EndInit();
            this.grpColeteCautare.ResumeLayout(false);
            this.grpColeteCautare.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvColete;
        private System.Windows.Forms.GroupBox grpColeteCautare;
        private System.Windows.Forms.TextBox txtColeteCautare;
    }
}