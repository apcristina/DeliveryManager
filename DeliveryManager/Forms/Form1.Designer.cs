namespace DeliveryManager
{
    partial class Form1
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.clientiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.curieriToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.coleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.livrariToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuStrip1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clientiToolStripMenuItem,
            this.curieriToolStripMenuItem,
            this.coleteToolStripMenuItem,
            this.livrariToolStripMenuItem});
            this.menuStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.VerticalStackWithOverflow;
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.ShowItemToolTips = true;
            this.menuStrip1.Size = new System.Drawing.Size(87, 450);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // clientiToolStripMenuItem
            // 
            this.clientiToolStripMenuItem.Name = "clientiToolStripMenuItem";
            this.clientiToolStripMenuItem.Size = new System.Drawing.Size(74, 26);
            this.clientiToolStripMenuItem.Text = "Clienti";
            this.clientiToolStripMenuItem.Click += new System.EventHandler(this.clientiToolStripMenuItem_Click);
            // 
            // curieriToolStripMenuItem
            // 
            this.curieriToolStripMenuItem.Name = "curieriToolStripMenuItem";
            this.curieriToolStripMenuItem.Size = new System.Drawing.Size(74, 26);
            this.curieriToolStripMenuItem.Text = "Curieri";
            this.curieriToolStripMenuItem.Click += new System.EventHandler(this.curieriToolStripMenuItem_Click);
            // 
            // coleteToolStripMenuItem
            // 
            this.coleteToolStripMenuItem.Name = "coleteToolStripMenuItem";
            this.coleteToolStripMenuItem.Size = new System.Drawing.Size(74, 26);
            this.coleteToolStripMenuItem.Text = "Colete";
            this.coleteToolStripMenuItem.Click += new System.EventHandler(this.coleteToolStripMenuItem_Click);
            // 
            // livrariToolStripMenuItem
            // 
            this.livrariToolStripMenuItem.Name = "livrariToolStripMenuItem";
            this.livrariToolStripMenuItem.Size = new System.Drawing.Size(74, 26);
            this.livrariToolStripMenuItem.Text = "Livrari";
            this.livrariToolStripMenuItem.Click += new System.EventHandler(this.livrariToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::DeliveryManager.Properties.Resources.fundal;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(711, 450);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem clientiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem curieriToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem coleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem livrariToolStripMenuItem;
    }
}

