namespace OgrenciOS
{
    partial class BahaneForm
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
            this.baslikEtiketi = new System.Windows.Forms.Label();
            this.bahaneEtiketi = new System.Windows.Forms.Label();
            this.baskaDugmesi = new System.Windows.Forms.Button();
            this.kapatDugmesi = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // baslikEtiketi
            //
            this.baslikEtiketi.Font = new System.Drawing.Font("Segoe UI Semibold", 12F);
            this.baslikEtiketi.Location = new System.Drawing.Point(20, 16);
            this.baslikEtiketi.Name = "baslikEtiketi";
            this.baslikEtiketi.Size = new System.Drawing.Size(420, 28);
            this.baslikEtiketi.TabIndex = 0;
            this.baslikEtiketi.Text = "Hocaya söyleyebileceğin bahane:";
            //
            // bahaneEtiketi
            //
            this.bahaneEtiketi.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Italic);
            this.bahaneEtiketi.Location = new System.Drawing.Point(20, 52);
            this.bahaneEtiketi.Name = "bahaneEtiketi";
            this.bahaneEtiketi.Size = new System.Drawing.Size(420, 100);
            this.bahaneEtiketi.TabIndex = 1;
            this.bahaneEtiketi.Text = "...";
            //
            // baskaDugmesi
            //
            this.baskaDugmesi.Location = new System.Drawing.Point(150, 164);
            this.baskaDugmesi.Name = "baskaDugmesi";
            this.baskaDugmesi.Size = new System.Drawing.Size(170, 36);
            this.baskaDugmesi.TabIndex = 2;
            this.baskaDugmesi.Text = "🎲 Başka bahane";
            this.baskaDugmesi.Click += new System.EventHandler(this.baskaDugmesi_Click);
            //
            // kapatDugmesi
            //
            this.kapatDugmesi.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.kapatDugmesi.Location = new System.Drawing.Point(330, 164);
            this.kapatDugmesi.Name = "kapatDugmesi";
            this.kapatDugmesi.Size = new System.Drawing.Size(110, 36);
            this.kapatDugmesi.TabIndex = 3;
            this.kapatDugmesi.Tag = "sabit";
            this.kapatDugmesi.Text = "Kapat";
            //
            // BahaneForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.kapatDugmesi;
            this.ClientSize = new System.Drawing.Size(460, 216);
            this.Controls.Add(this.kapatDugmesi);
            this.Controls.Add(this.baskaDugmesi);
            this.Controls.Add(this.bahaneEtiketi);
            this.Controls.Add(this.baslikEtiketi);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "BahaneForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "🙈 Bahane jeneratörü";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label baslikEtiketi;
        private System.Windows.Forms.Label bahaneEtiketi;
        private System.Windows.Forms.Button baskaDugmesi;
        private System.Windows.Forms.Button kapatDugmesi;
    }
}
