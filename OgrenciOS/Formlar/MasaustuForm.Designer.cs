namespace OgrenciOS
{
    partial class MasaustuForm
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
            this.gorevCubugu = new System.Windows.Forms.Panel();
            this.acikPencereler = new System.Windows.Forms.FlowLayoutPanel();
            this.sagPanel = new System.Windows.Forms.Panel();
            this.rozetEtiketi = new System.Windows.Forms.Label();
            this.odevDugmesi = new System.Windows.Forms.Button();
            this.seriEtiketi = new System.Windows.Forms.Label();
            this.pomodoroEtiketi = new System.Windows.Forms.Label();
            this.saatEtiketi = new System.Windows.Forms.Label();
            this.baslatDugmesi = new System.Windows.Forms.Button();
            this.baslatMenusu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tepsi = new System.Windows.Forms.NotifyIcon(this.components);
            this.tepsiMenusu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.acMenuOgesi = new System.Windows.Forms.ToolStripMenuItem();
            this.cikisMenuOgesi = new System.Windows.Forms.ToolStripMenuItem();
            this.saatZamanlayici = new System.Windows.Forms.Timer(this.components);
            this.kontrolZamanlayici = new System.Windows.Forms.Timer(this.components);
            this.balonZamanlayici = new System.Windows.Forms.Timer(this.components);
            this.gorevCubugu.SuspendLayout();
            this.sagPanel.SuspendLayout();
            this.tepsiMenusu.SuspendLayout();
            this.SuspendLayout();
            //
            // gorevCubugu
            //
            this.gorevCubugu.Controls.Add(this.acikPencereler);
            this.gorevCubugu.Controls.Add(this.sagPanel);
            this.gorevCubugu.Controls.Add(this.baslatDugmesi);
            this.gorevCubugu.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gorevCubugu.Location = new System.Drawing.Point(0, 652);
            this.gorevCubugu.Name = "gorevCubugu";
            this.gorevCubugu.Size = new System.Drawing.Size(1184, 48);
            this.gorevCubugu.TabIndex = 0;
            this.gorevCubugu.Tag = "sabit";
            //
            // acikPencereler
            //
            this.acikPencereler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.acikPencereler.Location = new System.Drawing.Point(112, 0);
            this.acikPencereler.Name = "acikPencereler";
            this.acikPencereler.Padding = new System.Windows.Forms.Padding(4, 6, 4, 0);
            this.acikPencereler.Size = new System.Drawing.Size(752, 48);
            this.acikPencereler.TabIndex = 1;
            this.acikPencereler.Tag = "sabit";
            this.acikPencereler.WrapContents = false;
            //
            // sagPanel
            //
            this.sagPanel.Controls.Add(this.rozetEtiketi);
            this.sagPanel.Controls.Add(this.odevDugmesi);
            this.sagPanel.Controls.Add(this.seriEtiketi);
            this.sagPanel.Controls.Add(this.pomodoroEtiketi);
            this.sagPanel.Controls.Add(this.saatEtiketi);
            this.sagPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.sagPanel.Location = new System.Drawing.Point(864, 0);
            this.sagPanel.Name = "sagPanel";
            this.sagPanel.Size = new System.Drawing.Size(320, 48);
            this.sagPanel.TabIndex = 2;
            this.sagPanel.Tag = "sabit";
            //
            // rozetEtiketi
            //
            this.rozetEtiketi.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.rozetEtiketi.ForeColor = System.Drawing.Color.White;
            this.rozetEtiketi.Location = new System.Drawing.Point(26, 4);
            this.rozetEtiketi.Name = "rozetEtiketi";
            this.rozetEtiketi.Size = new System.Drawing.Size(18, 18);
            this.rozetEtiketi.TabIndex = 4;
            this.rozetEtiketi.Tag = "sabit";
            this.rozetEtiketi.Text = "0";
            this.rozetEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rozetEtiketi.Visible = false;
            this.rozetEtiketi.Click += new System.EventHandler(this.odevDugmesi_Click);
            //
            // odevDugmesi
            //
            this.odevDugmesi.AccessibleName = "Ödevler";
            this.odevDugmesi.FlatAppearance.BorderSize = 0;
            this.odevDugmesi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.odevDugmesi.Location = new System.Drawing.Point(6, 6);
            this.odevDugmesi.Name = "odevDugmesi";
            this.odevDugmesi.Size = new System.Drawing.Size(36, 36);
            this.odevDugmesi.TabIndex = 0;
            this.odevDugmesi.Tag = "sabit";
            this.odevDugmesi.UseVisualStyleBackColor = false;
            this.odevDugmesi.Click += new System.EventHandler(this.odevDugmesi_Click);
            //
            // seriEtiketi
            //
            this.seriEtiketi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.seriEtiketi.Location = new System.Drawing.Point(48, 0);
            this.seriEtiketi.Name = "seriEtiketi";
            this.seriEtiketi.Size = new System.Drawing.Size(72, 48);
            this.seriEtiketi.TabIndex = 1;
            this.seriEtiketi.Tag = "sabit";
            this.seriEtiketi.Text = "Seri 0";
            this.seriEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pomodoroEtiketi
            //
            this.pomodoroEtiketi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.pomodoroEtiketi.Location = new System.Drawing.Point(122, 0);
            this.pomodoroEtiketi.Name = "pomodoroEtiketi";
            this.pomodoroEtiketi.Size = new System.Drawing.Size(80, 48);
            this.pomodoroEtiketi.TabIndex = 2;
            this.pomodoroEtiketi.Tag = "sabit";
            this.pomodoroEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // saatEtiketi
            //
            this.saatEtiketi.Dock = System.Windows.Forms.DockStyle.Right;
            this.saatEtiketi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.saatEtiketi.Location = new System.Drawing.Point(220, 0);
            this.saatEtiketi.Name = "saatEtiketi";
            this.saatEtiketi.Size = new System.Drawing.Size(100, 48);
            this.saatEtiketi.TabIndex = 3;
            this.saatEtiketi.Tag = "sabit";
            this.saatEtiketi.Text = "00:00";
            this.saatEtiketi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // baslatDugmesi
            //
            this.baslatDugmesi.Dock = System.Windows.Forms.DockStyle.Left;
            this.baslatDugmesi.FlatAppearance.BorderSize = 0;
            this.baslatDugmesi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.baslatDugmesi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.baslatDugmesi.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.baslatDugmesi.Location = new System.Drawing.Point(0, 0);
            this.baslatDugmesi.Name = "baslatDugmesi";
            this.baslatDugmesi.Padding = new System.Windows.Forms.Padding(8, 0, 4, 0);
            this.baslatDugmesi.Size = new System.Drawing.Size(112, 48);
            this.baslatDugmesi.TabIndex = 0;
            this.baslatDugmesi.Tag = "sabit";
            this.baslatDugmesi.Text = "Başlat";
            this.baslatDugmesi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.baslatDugmesi.UseVisualStyleBackColor = false;
            this.baslatDugmesi.Click += new System.EventHandler(this.baslatDugmesi_Click);
            //
            // baslatMenusu
            //
            this.baslatMenusu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.baslatMenusu.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.baslatMenusu.Name = "baslatMenusu";
            this.baslatMenusu.Size = new System.Drawing.Size(61, 4);
            //
            // tepsi
            //
            this.tepsi.ContextMenuStrip = this.tepsiMenusu;
            this.tepsi.Text = "ÖğrenciOS";
            this.tepsi.Visible = true;
            this.tepsi.DoubleClick += new System.EventHandler(this.acMenuOgesi_Click);
            //
            // tepsiMenusu
            //
            this.tepsiMenusu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.acMenuOgesi,
            this.cikisMenuOgesi});
            this.tepsiMenusu.Name = "tepsiMenusu";
            this.tepsiMenusu.Size = new System.Drawing.Size(181, 48);
            //
            // acMenuOgesi
            //
            this.acMenuOgesi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.acMenuOgesi.Name = "acMenuOgesi";
            this.acMenuOgesi.Size = new System.Drawing.Size(180, 22);
            this.acMenuOgesi.Text = "ÖğrenciOS\'u aç";
            this.acMenuOgesi.Click += new System.EventHandler(this.acMenuOgesi_Click);
            //
            // cikisMenuOgesi
            //
            this.cikisMenuOgesi.Name = "cikisMenuOgesi";
            this.cikisMenuOgesi.Size = new System.Drawing.Size(180, 22);
            this.cikisMenuOgesi.Text = "Çıkış";
            this.cikisMenuOgesi.Click += new System.EventHandler(this.cikisMenuOgesi_Click);
            //
            // saatZamanlayici
            //
            this.saatZamanlayici.Enabled = true;
            this.saatZamanlayici.Interval = 1000;
            this.saatZamanlayici.Tick += new System.EventHandler(this.saatZamanlayici_Tick);
            // 
            // kontrolZamanlayici
            // 
            this.kontrolZamanlayici.Enabled = true;
            this.kontrolZamanlayici.Interval = 3000;
            this.kontrolZamanlayici.Tick += new System.EventHandler(this.kontrolZamanlayici_Tick);
            // 
            // balonZamanlayici
            // 
            this.balonZamanlayici.Interval = 6000;
            this.balonZamanlayici.Tick += new System.EventHandler(this.balonZamanlayici_Tick);
            //
            // MasaustuForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 700);
            this.Controls.Add(this.gorevCubugu);
            this.IsMdiContainer = true;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MasaustuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ÖğrenciOS";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MasaustuForm_FormClosing);
            this.Load += new System.EventHandler(this.MasaustuForm_Load);
            this.MdiChildActivate += new System.EventHandler(this.MasaustuForm_MdiChildActivate);
            this.gorevCubugu.ResumeLayout(false);
            this.sagPanel.ResumeLayout(false);
            this.tepsiMenusu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel gorevCubugu;
        private System.Windows.Forms.FlowLayoutPanel acikPencereler;
        private System.Windows.Forms.Panel sagPanel;
        private System.Windows.Forms.Label rozetEtiketi;
        private System.Windows.Forms.Button odevDugmesi;
        private System.Windows.Forms.Label seriEtiketi;
        private System.Windows.Forms.Label pomodoroEtiketi;
        private System.Windows.Forms.Label saatEtiketi;
        private System.Windows.Forms.Button baslatDugmesi;
        private System.Windows.Forms.ContextMenuStrip baslatMenusu;
        private System.Windows.Forms.ContextMenuStrip tepsiMenusu;
        private System.Windows.Forms.ToolStripMenuItem acMenuOgesi;
        private System.Windows.Forms.ToolStripMenuItem cikisMenuOgesi;
        private System.Windows.Forms.Timer saatZamanlayici;
        private System.Windows.Forms.Timer kontrolZamanlayici;
        private System.Windows.Forms.Timer balonZamanlayici;
        public System.Windows.Forms.NotifyIcon tepsi;
    }
}
