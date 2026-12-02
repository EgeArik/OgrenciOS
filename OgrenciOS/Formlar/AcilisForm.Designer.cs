namespace OgrenciOS
{
    partial class AcilisForm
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
            this.logoKutusu = new System.Windows.Forms.PictureBox();
            this.baslikEtiketi = new System.Windows.Forms.Label();
            this.yuklemeCubugu = new System.Windows.Forms.ProgressBar();
            this.durumEtiketi = new System.Windows.Forms.Label();
            this.zamanlayici = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.logoKutusu)).BeginInit();
            this.SuspendLayout();
            //
            // logoKutusu
            //
            this.logoKutusu.Location = new System.Drawing.Point(228, 40);
            this.logoKutusu.Name = "logoKutusu";
            this.logoKutusu.Size = new System.Drawing.Size(64, 64);
            this.logoKutusu.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoKutusu.TabIndex = 0;
            this.logoKutusu.TabStop = false;
            //
            // baslikEtiketi
            //
            this.baslikEtiketi.Font = new System.Drawing.Font("Segoe UI Semibold", 26F);
            this.baslikEtiketi.ForeColor = System.Drawing.Color.White;
            this.baslikEtiketi.Location = new System.Drawing.Point(0, 112);
            this.baslikEtiketi.Name = "baslikEtiketi";
            this.baslikEtiketi.Size = new System.Drawing.Size(520, 56);
            this.baslikEtiketi.TabIndex = 1;
            this.baslikEtiketi.Text = "ÖğrenciOS";
            this.baslikEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // yuklemeCubugu
            //
            this.yuklemeCubugu.Location = new System.Drawing.Point(110, 200);
            this.yuklemeCubugu.Name = "yuklemeCubugu";
            this.yuklemeCubugu.Size = new System.Drawing.Size(300, 10);
            this.yuklemeCubugu.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.yuklemeCubugu.TabIndex = 2;
            //
            // durumEtiketi
            //
            this.durumEtiketi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.durumEtiketi.ForeColor = System.Drawing.Color.Gainsboro;
            this.durumEtiketi.Location = new System.Drawing.Point(0, 220);
            this.durumEtiketi.Name = "durumEtiketi";
            this.durumEtiketi.Size = new System.Drawing.Size(520, 24);
            this.durumEtiketi.TabIndex = 3;
            this.durumEtiketi.Text = "Başlatılıyor...";
            this.durumEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // zamanlayici
            //
            this.zamanlayici.Enabled = true;
            this.zamanlayici.Interval = 50;
            this.zamanlayici.Tick += new System.EventHandler(this.zamanlayici_Tick);
            //
            // AcilisForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(520, 300);
            this.Controls.Add(this.durumEtiketi);
            this.Controls.Add(this.yuklemeCubugu);
            this.Controls.Add(this.baslikEtiketi);
            this.Controls.Add(this.logoKutusu);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "AcilisForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ÖğrenciOS";
            ((System.ComponentModel.ISupportInitialize)(this.logoKutusu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox logoKutusu;
        private System.Windows.Forms.Label baslikEtiketi;
        private System.Windows.Forms.ProgressBar yuklemeCubugu;
        private System.Windows.Forms.Label durumEtiketi;
        private System.Windows.Forms.Timer zamanlayici;
    }
}
