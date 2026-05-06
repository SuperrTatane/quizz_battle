namespace quizz_battle
{
    partial class Accueil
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
            label1 = new Label();
            groupBoxStats = new GroupBox();
            groupBoxStatsJ2 = new GroupBox();
            nbDefaiteJ2 = new Label();
            nbVictoireJ2 = new Label();
            PseudoJ2 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            groupBoxStatsJ1 = new GroupBox();
            nbDefaiteJ1 = new Label();
            nbVictoireJ1 = new Label();
            PseudoJ1 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            BoutonMoyen = new Button();
            BoutonFacile = new Button();
            BoutonDifficile = new Button();
            button1 = new Button();
            label = new Label();
            groupBoxTheme = new GroupBox();
            comboBox1 = new ComboBox();
            groupBoxStats.SuspendLayout();
            groupBoxStatsJ2.SuspendLayout();
            groupBoxStatsJ1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBoxTheme.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Font = new Font("Gill Sans Ultra Bold", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 9);
            label1.Name = "label1";
            label1.Size = new Size(734, 74);
            label1.TabIndex = 3;
            label1.Text = "Accueil";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBoxStats
            // 
            groupBoxStats.BackColor = Color.Transparent;
            groupBoxStats.Controls.Add(groupBoxStatsJ2);
            groupBoxStats.Controls.Add(groupBoxStatsJ1);
            groupBoxStats.Font = new Font("Gill Sans Ultra Bold", 10F, FontStyle.Italic);
            groupBoxStats.ForeColor = SystemColors.ButtonHighlight;
            groupBoxStats.Location = new Point(11, 96);
            groupBoxStats.Name = "groupBoxStats";
            groupBoxStats.Size = new Size(352, 603);
            groupBoxStats.TabIndex = 4;
            groupBoxStats.TabStop = false;
            groupBoxStats.Text = "Statistiques";
            // 
            // groupBoxStatsJ2
            // 
            groupBoxStatsJ2.Controls.Add(nbDefaiteJ2);
            groupBoxStatsJ2.Controls.Add(nbVictoireJ2);
            groupBoxStatsJ2.Controls.Add(PseudoJ2);
            groupBoxStatsJ2.Controls.Add(label8);
            groupBoxStatsJ2.Controls.Add(label9);
            groupBoxStatsJ2.Controls.Add(label10);
            groupBoxStatsJ2.ForeColor = SystemColors.ButtonHighlight;
            groupBoxStatsJ2.Location = new Point(7, 299);
            groupBoxStatsJ2.Name = "groupBoxStatsJ2";
            groupBoxStatsJ2.Size = new Size(340, 298);
            groupBoxStatsJ2.TabIndex = 1;
            groupBoxStatsJ2.TabStop = false;
            groupBoxStatsJ2.Text = "Stats J2";
            // 
            // nbDefaiteJ2
            // 
            nbDefaiteJ2.AutoSize = true;
            nbDefaiteJ2.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            nbDefaiteJ2.Location = new Point(116, 238);
            nbDefaiteJ2.Name = "nbDefaiteJ2";
            nbDefaiteJ2.Size = new Size(17, 18);
            nbDefaiteJ2.TabIndex = 11;
            nbDefaiteJ2.Text = "///";
            // 
            // nbVictoireJ2
            // 
            nbVictoireJ2.AutoSize = true;
            nbVictoireJ2.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            nbVictoireJ2.Location = new Point(116, 142);
            nbVictoireJ2.Name = "nbVictoireJ2";
            nbVictoireJ2.Size = new Size(20, 18);
            nbVictoireJ2.TabIndex = 10;
            nbVictoireJ2.Text = "////";
            // 
            // PseudoJ2
            // 
            PseudoJ2.AutoSize = true;
            PseudoJ2.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            PseudoJ2.Location = new Point(116, 52);
            PseudoJ2.Name = "PseudoJ2";
            PseudoJ2.Size = new Size(17, 18);
            PseudoJ2.TabIndex = 9;
            PseudoJ2.Text = "///";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            label8.Location = new Point(9, 238);
            label8.Name = "label8";
            label8.Size = new Size(77, 18);
            label8.TabIndex = 8;
            label8.Text = "Défaite(s)";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            label9.Location = new Point(6, 142);
            label9.Name = "label9";
            label9.Size = new Size(80, 18);
            label9.TabIndex = 7;
            label9.Text = "Victoire(s)";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            label10.Location = new Point(28, 52);
            label10.Name = "label10";
            label10.Size = new Size(58, 18);
            label10.TabIndex = 6;
            label10.Text = "Pseudo";
            // 
            // groupBoxStatsJ1
            // 
            groupBoxStatsJ1.Controls.Add(nbDefaiteJ1);
            groupBoxStatsJ1.Controls.Add(nbVictoireJ1);
            groupBoxStatsJ1.Controls.Add(PseudoJ1);
            groupBoxStatsJ1.Controls.Add(label4);
            groupBoxStatsJ1.Controls.Add(label3);
            groupBoxStatsJ1.Controls.Add(label2);
            groupBoxStatsJ1.ForeColor = SystemColors.ButtonHighlight;
            groupBoxStatsJ1.Location = new Point(7, 29);
            groupBoxStatsJ1.Name = "groupBoxStatsJ1";
            groupBoxStatsJ1.Size = new Size(340, 256);
            groupBoxStatsJ1.TabIndex = 0;
            groupBoxStatsJ1.TabStop = false;
            groupBoxStatsJ1.Text = "Stats J1";
            // 
            // nbDefaiteJ1
            // 
            nbDefaiteJ1.AutoSize = true;
            nbDefaiteJ1.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            nbDefaiteJ1.Location = new Point(116, 196);
            nbDefaiteJ1.Name = "nbDefaiteJ1";
            nbDefaiteJ1.Size = new Size(17, 18);
            nbDefaiteJ1.TabIndex = 5;
            nbDefaiteJ1.Text = "///";
            // 
            // nbVictoireJ1
            // 
            nbVictoireJ1.AutoSize = true;
            nbVictoireJ1.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            nbVictoireJ1.Location = new Point(119, 122);
            nbVictoireJ1.Name = "nbVictoireJ1";
            nbVictoireJ1.Size = new Size(20, 18);
            nbVictoireJ1.TabIndex = 4;
            nbVictoireJ1.Text = "////";
            // 
            // PseudoJ1
            // 
            PseudoJ1.AutoSize = true;
            PseudoJ1.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            PseudoJ1.Location = new Point(116, 42);
            PseudoJ1.Name = "PseudoJ1";
            PseudoJ1.Size = new Size(17, 18);
            PseudoJ1.TabIndex = 3;
            PseudoJ1.Text = "///";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            label4.Location = new Point(9, 196);
            label4.Name = "label4";
            label4.Size = new Size(77, 18);
            label4.TabIndex = 2;
            label4.Text = "Défaite(s)";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            label3.Location = new Point(9, 122);
            label3.Name = "label3";
            label3.Size = new Size(80, 18);
            label3.TabIndex = 1;
            label3.Text = "Victoire(s)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Gill Sans Ultra Bold", 8F, FontStyle.Italic);
            label2.Location = new Point(28, 42);
            label2.Name = "label2";
            label2.Size = new Size(58, 18);
            label2.TabIndex = 0;
            label2.Text = "Pseudo";
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(BoutonMoyen);
            groupBox1.Controls.Add(BoutonFacile);
            groupBox1.Controls.Add(BoutonDifficile);
            groupBox1.Font = new Font("Gill Sans Ultra Bold", 10F, FontStyle.Italic);
            groupBox1.ForeColor = SystemColors.ButtonHighlight;
            groupBox1.Location = new Point(370, 184);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(352, 515);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Niveau";
            // 
            // BoutonMoyen
            // 
            BoutonMoyen.BackColor = Color.Fuchsia;
            BoutonMoyen.Font = new Font("Gill Sans Ultra Bold", 24F, FontStyle.Italic);
            BoutonMoyen.ForeColor = SystemColors.ButtonHighlight;
            BoutonMoyen.Location = new Point(6, 194);
            BoutonMoyen.Name = "BoutonMoyen";
            BoutonMoyen.Size = new Size(340, 146);
            BoutonMoyen.TabIndex = 1;
            BoutonMoyen.Text = "Pr0🛡️";
            BoutonMoyen.UseVisualStyleBackColor = false;
            BoutonMoyen.Click += BoutonMoyen_Click;
            // 
            // BoutonFacile
            // 
            BoutonFacile.BackColor = Color.FromArgb(255, 128, 255);
            BoutonFacile.Font = new Font("Gill Sans Ultra Bold", 24F, FontStyle.Italic);
            BoutonFacile.ForeColor = SystemColors.ButtonHighlight;
            BoutonFacile.Location = new Point(6, 22);
            BoutonFacile.Name = "BoutonFacile";
            BoutonFacile.Size = new Size(340, 147);
            BoutonFacile.TabIndex = 2;
            BoutonFacile.Text = "noob\U0001f921";
            BoutonFacile.UseVisualStyleBackColor = false;
            BoutonFacile.Click += BoutonFacile_Click;
            // 
            // BoutonDifficile
            // 
            BoutonDifficile.BackColor = Color.Purple;
            BoutonDifficile.Font = new Font("Gill Sans Ultra Bold", 24F, FontStyle.Italic);
            BoutonDifficile.ForeColor = SystemColors.ButtonHighlight;
            BoutonDifficile.Location = new Point(6, 362);
            BoutonDifficile.Name = "BoutonDifficile";
            BoutonDifficile.Size = new Size(340, 147);
            BoutonDifficile.TabIndex = 0;
            BoutonDifficile.Text = "🤑H@cK€rz☠️";
            BoutonDifficile.UseVisualStyleBackColor = false;
            BoutonDifficile.Click += BoutonDifficile_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = Properties.Resources.btnQuitter;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(617, -8);
            button1.Name = "button1";
            button1.Size = new Size(117, 112);
            button1.TabIndex = 1000;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label
            // 
            label.BackColor = Color.Transparent;
            label.Font = new Font("Gill Sans Ultra Bold", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label.ForeColor = SystemColors.ActiveCaptionText;
            label.Location = new Point(0, 9);
            label.Name = "label";
            label.Size = new Size(734, 74);
            label.TabIndex = 7;
            label.Text = "Selection des thèmes";
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Visible = false;
            // 
            // groupBoxTheme
            // 
            groupBoxTheme.BackColor = Color.Transparent;
            groupBoxTheme.Controls.Add(comboBox1);
            groupBoxTheme.Font = new Font("Gill Sans Ultra Bold", 10F, FontStyle.Italic);
            groupBoxTheme.ForeColor = SystemColors.ButtonHighlight;
            groupBoxTheme.Location = new Point(370, 96);
            groupBoxTheme.Name = "groupBoxTheme";
            groupBoxTheme.Size = new Size(352, 82);
            groupBoxTheme.TabIndex = 1001;
            groupBoxTheme.TabStop = false;
            groupBoxTheme.Text = "groupBox2";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(9, 30);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(332, 27);
            comboBox1.TabIndex = 0;
            // 
            // Accueil
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.oil_spill_brick_wall_surface_texture;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(734, 711);
            Controls.Add(groupBoxTheme);
            Controls.Add(button1);
            Controls.Add(label);
            Controls.Add(groupBoxStats);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            ForeColor = SystemColors.ControlText;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Accueil";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Accueil";
            groupBoxStats.ResumeLayout(false);
            groupBoxStatsJ2.ResumeLayout(false);
            groupBoxStatsJ2.PerformLayout();
            groupBoxStatsJ1.ResumeLayout(false);
            groupBoxStatsJ1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBoxTheme.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private GroupBox groupBoxStats;
        private GroupBox groupBox1;
        private Button BoutonMoyen;
        private Button BoutonFacile;
        private Button BoutonDifficile;
        private GroupBox groupBoxStatsJ1;
        private GroupBox groupBoxStatsJ2;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label nbDefaiteJ2;
        private Label nbVictoireJ2;
        private Label PseudoJ2;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label nbDefaiteJ1;
        private Label nbVictoireJ1;
        private Label PseudoJ1;
        private Button button1;
        private Label label;
        private GroupBox groupBoxTheme;
        private ComboBox comboBox1;
    }
}