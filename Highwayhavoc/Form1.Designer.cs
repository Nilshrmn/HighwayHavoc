namespace Highwayhavoc
{
    partial class Highwayhavoc
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txttot = new System.Windows.Forms.Label();
            this.totenkopf2 = new System.Windows.Forms.PictureBox();
            this.totenkopf1 = new System.Windows.Forms.PictureBox();
            this.textmenu = new System.Windows.Forms.Label();
            this.startbtn = new System.Windows.Forms.Button();
            this.menu = new System.Windows.Forms.Label();
            this.player = new System.Windows.Forms.PictureBox();
            this.AI1 = new System.Windows.Forms.PictureBox();
            this.AI2 = new System.Windows.Forms.PictureBox();
            this.AI3 = new System.Windows.Forms.PictureBox();
            this.roadtrack2 = new System.Windows.Forms.PictureBox();
            this.roadtrack1 = new System.Windows.Forms.PictureBox();
            this.gametimer = new System.Windows.Forms.Timer(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.totenkopf2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.totenkopf1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.player)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AI1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AI2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AI3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roadtrack2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.roadtrack1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Tan;
            this.panel1.Controls.Add(this.txttot);
            this.panel1.Controls.Add(this.totenkopf2);
            this.panel1.Controls.Add(this.totenkopf1);
            this.panel1.Controls.Add(this.textmenu);
            this.panel1.Controls.Add(this.startbtn);
            this.panel1.Controls.Add(this.menu);
            this.panel1.Controls.Add(this.player);
            this.panel1.Controls.Add(this.AI1);
            this.panel1.Controls.Add(this.AI2);
            this.panel1.Controls.Add(this.AI3);
            this.panel1.Controls.Add(this.roadtrack2);
            this.panel1.Controls.Add(this.roadtrack1);
            this.panel1.Location = new System.Drawing.Point(13, 13);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(721, 494);
            this.panel1.TabIndex = 0;
            // 
            // txttot
            // 
            this.txttot.BackColor = System.Drawing.Color.SaddleBrown;
            this.txttot.Font = new System.Drawing.Font("Ravie", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttot.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.txttot.Image = global::Highwayhavoc.Properties.Resources.Screenshot_2024_06_21_135505;
            this.txttot.ImageAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.txttot.Location = new System.Drawing.Point(79, 180);
            this.txttot.Name = "txttot";
            this.txttot.Size = new System.Drawing.Size(400, 124);
            this.txttot.TabIndex = 14;
            this.txttot.Text = "Du bist TOT drücke R um neu zu starten";
            this.txttot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // totenkopf2
            // 
            this.totenkopf2.BackColor = System.Drawing.Color.Transparent;
            this.totenkopf2.BackgroundImage = global::Highwayhavoc.Properties.Resources.hintergrundplain;
            this.totenkopf2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.totenkopf2.Image = global::Highwayhavoc.Properties.Resources.totenkopf;
            this.totenkopf2.Location = new System.Drawing.Point(4, 112);
            this.totenkopf2.Name = "totenkopf2";
            this.totenkopf2.Size = new System.Drawing.Size(100, 92);
            this.totenkopf2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.totenkopf2.TabIndex = 12;
            this.totenkopf2.TabStop = false;
            // 
            // totenkopf1
            // 
            this.totenkopf1.BackColor = System.Drawing.Color.Transparent;
            this.totenkopf1.BackgroundImage = global::Highwayhavoc.Properties.Resources.hintergrundplain;
            this.totenkopf1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.totenkopf1.Image = global::Highwayhavoc.Properties.Resources.totenkopf;
            this.totenkopf1.Location = new System.Drawing.Point(439, 337);
            this.totenkopf1.Name = "totenkopf1";
            this.totenkopf1.Size = new System.Drawing.Size(100, 92);
            this.totenkopf1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.totenkopf1.TabIndex = 13;
            this.totenkopf1.TabStop = false;
            // 
            // textmenu
            // 
            this.textmenu.BackColor = System.Drawing.Color.SpringGreen;
            this.textmenu.Font = new System.Drawing.Font("Ravie", 13F);
            this.textmenu.ForeColor = System.Drawing.Color.SaddleBrown;
            this.textmenu.Image = global::Highwayhavoc.Properties.Resources.Screenshot_2024_06_21_135505;
            this.textmenu.Location = new System.Drawing.Point(79, 72);
            this.textmenu.Name = "textmenu";
            this.textmenu.Size = new System.Drawing.Size(418, 221);
            this.textmenu.TabIndex = 9;
            this.textmenu.Text = "Willkommen zu Highway Havoc\r\n\r\nDrücke den Start Knopf um das Spiel zu beginnen.\r\n" +
    "\r\n";
            this.textmenu.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // startbtn
            // 
            this.startbtn.BackgroundImage = global::Highwayhavoc.Properties.Resources.backgroundimage;
            this.startbtn.Font = new System.Drawing.Font("Ravie", 15F);
            this.startbtn.ForeColor = System.Drawing.Color.SaddleBrown;
            this.startbtn.Location = new System.Drawing.Point(178, 337);
            this.startbtn.Name = "startbtn";
            this.startbtn.Size = new System.Drawing.Size(224, 78);
            this.startbtn.TabIndex = 10;
            this.startbtn.Text = "START";
            this.startbtn.UseVisualStyleBackColor = true;
            this.startbtn.Click += new System.EventHandler(this.startbtn_Click);
            // 
            // menu
            // 
            this.menu.BackColor = System.Drawing.Color.DarkGreen;
            this.menu.Image = global::Highwayhavoc.Properties.Resources.Screenshot_2024_06_21_135505;
            this.menu.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.menu.Location = new System.Drawing.Point(-14, -15);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(602, 581);
            this.menu.TabIndex = 8;
            this.menu.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // player
            // 
            this.player.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.player.Image = global::Highwayhavoc.Properties.Resources.nissanBlau;
            this.player.Location = new System.Drawing.Point(222, 337);
            this.player.Name = "player";
            this.player.Size = new System.Drawing.Size(61, 98);
            this.player.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.player.TabIndex = 5;
            this.player.TabStop = false;
            // 
            // AI1
            // 
            this.AI1.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.AI1.Image = global::Highwayhavoc.Properties.Resources.ambulance1;
            this.AI1.Location = new System.Drawing.Point(84, 132);
            this.AI1.Name = "AI1";
            this.AI1.Size = new System.Drawing.Size(58, 95);
            this.AI1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.AI1.TabIndex = 7;
            this.AI1.TabStop = false;
            // 
            // AI2
            // 
            this.AI2.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.AI2.Image = global::Highwayhavoc.Properties.Resources.carOrange1;
            this.AI2.Location = new System.Drawing.Point(177, 132);
            this.AI2.Name = "AI2";
            this.AI2.Size = new System.Drawing.Size(64, 95);
            this.AI2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.AI2.TabIndex = 6;
            this.AI2.TabStop = false;
            // 
            // AI3
            // 
            this.AI3.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.AI3.Image = global::Highwayhavoc.Properties.Resources.CarRed1;
            this.AI3.Location = new System.Drawing.Point(353, 132);
            this.AI3.Name = "AI3";
            this.AI3.Size = new System.Drawing.Size(55, 95);
            this.AI3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.AI3.TabIndex = 2;
            this.AI3.TabStop = false;
            // 
            // roadtrack2
            // 
            this.roadtrack2.BackColor = System.Drawing.Color.Peru;
            this.roadtrack2.Image = global::Highwayhavoc.Properties.Resources.roadtrack;
            this.roadtrack2.Location = new System.Drawing.Point(0, 494);
            this.roadtrack2.Name = "roadtrack2";
            this.roadtrack2.Size = new System.Drawing.Size(617, 500);
            this.roadtrack2.TabIndex = 1;
            this.roadtrack2.TabStop = false;
            // 
            // roadtrack1
            // 
            this.roadtrack1.BackColor = System.Drawing.Color.Peru;
            this.roadtrack1.Image = global::Highwayhavoc.Properties.Resources.roadtrack;
            this.roadtrack1.Location = new System.Drawing.Point(0, 0);
            this.roadtrack1.Name = "roadtrack1";
            this.roadtrack1.Size = new System.Drawing.Size(617, 494);
            this.roadtrack1.TabIndex = 0;
            this.roadtrack1.TabStop = false;
            this.roadtrack1.Tag = "roadtrack1";
            // 
            // gametimer
            // 
            this.gametimer.Interval = 20;
            this.gametimer.Tick += new System.EventHandler(this.gameTimerevent);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label1.Image = global::Highwayhavoc.Properties.Resources.backgroundimage;
            this.label1.Location = new System.Drawing.Point(156, 531);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(265, 29);
            this.label1.TabIndex = 1;
            this.label1.Text = "Score:0";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = global::Highwayhavoc.Properties.Resources.hintergrundplain;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pictureBox1.Image = global::Highwayhavoc.Properties.Resources.totenkopf;
            this.pictureBox1.Location = new System.Drawing.Point(366, 507);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(64, 61);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // Highwayhavoc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Highwayhavoc.Properties.Resources.backgroundimage;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(599, 644);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.panel1);
            this.Name = "Highwayhavoc";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.keyisdown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.keyisup);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.totenkopf2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.totenkopf1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.player)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AI1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AI2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AI3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roadtrack2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.roadtrack1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox roadtrack1;
        private System.Windows.Forms.PictureBox roadtrack2;
        private System.Windows.Forms.PictureBox AI1;
        private System.Windows.Forms.PictureBox AI2;
        private System.Windows.Forms.PictureBox player;
        private System.Windows.Forms.PictureBox AI3;
        private System.Windows.Forms.Timer gametimer;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label menu;
        private System.Windows.Forms.Label textmenu;
        private System.Windows.Forms.Button startbtn;
        private System.Windows.Forms.PictureBox totenkopf2;
        private System.Windows.Forms.PictureBox totenkopf1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label txttot;
    }
}

