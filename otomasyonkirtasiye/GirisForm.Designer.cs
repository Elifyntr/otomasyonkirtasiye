namespace otomasyonkirtasiye
{
    partial class GirisForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlKart = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.btnGiris = new System.Windows.Forms.Button();
            this.lblSurum = new System.Windows.Forms.Label();
            this.pnlKart.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlKart
            // 
            this.pnlKart.BackColor = System.Drawing.Color.White;
            this.pnlKart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKart.Controls.Add(this.lblBaslik);
            this.pnlKart.Controls.Add(this.lblAltBaslik);
            this.pnlKart.Controls.Add(this.btnGiris);
            this.pnlKart.Controls.Add(this.lblSurum);
            this.pnlKart.Location = new System.Drawing.Point(292, 158);
            this.pnlKart.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Size = new System.Drawing.Size(389, 230);
            this.pnlKart.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.lblBaslik.Location = new System.Drawing.Point(2, 46);
            this.lblBaslik.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(368, 37);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "SOLİ2 KIRTASİYE";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBaslik.Click += new System.EventHandler(this.lblBaslik_Click);
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.DimGray;
            this.lblAltBaslik.Location = new System.Drawing.Point(35, 83);
            this.lblAltBaslik.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(314, 20);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "KirtasiyeDB Yönetim Paneli";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnGiris
            // 
            this.btnGiris.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(58)))), ((int)(((byte)(138)))));
            this.btnGiris.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGiris.FlatAppearance.BorderSize = 0;
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnGiris.ForeColor = System.Drawing.Color.White;
            this.btnGiris.Location = new System.Drawing.Point(49, 119);
            this.btnGiris.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(286, 41);
            this.btnGiris.TabIndex = 2;
            this.btnGiris.Text = "Soli2 Kırtasiye\'ye Gir ➔";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // lblSurum
            // 
            this.lblSurum.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSurum.ForeColor = System.Drawing.Color.Gray;
            this.lblSurum.Location = new System.Drawing.Point(36, 162);
            this.lblSurum.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSurum.Name = "lblSurum";
            this.lblSurum.Size = new System.Drawing.Size(314, 16);
            this.lblSurum.TabIndex = 3;
            this.lblSurum.Text = "v1.0 | Giriş Yapmak İçin Tıklayın";
            this.lblSurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSurum.Click += new System.EventHandler(this.lblSurum_Click);
            // 
            // GirisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.BackgroundImage = global::otomasyonkirtasiye.Properties.Resources.WhatsApp_Image_2026_12_22_at_11_19_08;
            this.ClientSize = new System.Drawing.Size(1039, 616);
            this.Controls.Add(this.pnlKart);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.Name = "GirisForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soli2 Kırtasiye - Giriş";
            this.Load += new System.EventHandler(this.GirisForm_Load);
            this.pnlKart.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlKart;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Label lblSurum;
    }
}