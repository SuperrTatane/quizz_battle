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
            groupBoxStatsJ1 = new GroupBox();
            groupBox1 = new GroupBox();
            BoutonMoyen = new Button();
            BoutonFacile = new Button();
            BoutonDifficile = new Button();
            groupBoxStats.SuspendLayout();
            groupBox1.SuspendLayout();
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
            groupBoxStats.Controls.Add(groupBoxStatsJ2);
            groupBoxStats.Controls.Add(groupBoxStatsJ1);
            groupBoxStats.Font = new Font("Gill Sans Ultra Bold", 10F, FontStyle.Italic);
            groupBoxStats.Location = new Point(0, 96);
            groupBoxStats.Name = "groupBoxStats";
            groupBoxStats.Size = new Size(352, 515);
            groupBoxStats.TabIndex = 4;
            groupBoxStats.TabStop = false;
            groupBoxStats.Text = "Statistiques";
            // 
            // groupBoxStatsJ2
            // 
            groupBoxStatsJ2.Location = new Point(7, 270);
            groupBoxStatsJ2.Name = "groupBoxStatsJ2";
            groupBoxStatsJ2.Size = new Size(340, 233);
            groupBoxStatsJ2.TabIndex = 1;
            groupBoxStatsJ2.TabStop = false;
            groupBoxStatsJ2.Text = "Stats J2";
            // 
            // groupBoxStatsJ1
            // 
            groupBoxStatsJ1.Location = new Point(7, 29);
            groupBoxStatsJ1.Name = "groupBoxStatsJ1";
            groupBoxStatsJ1.Size = new Size(340, 229);
            groupBoxStatsJ1.TabIndex = 0;
            groupBoxStatsJ1.TabStop = false;
            groupBoxStatsJ1.Text = "Stats J1";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BoutonMoyen);
            groupBox1.Controls.Add(BoutonFacile);
            groupBox1.Controls.Add(BoutonDifficile);
            groupBox1.Font = new Font("Gill Sans Ultra Bold", 10F, FontStyle.Italic);
            groupBox1.Location = new Point(370, 96);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(352, 515);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Niveau";
            // 
            // BoutonMoyen
            // 
            BoutonMoyen.BackColor = Color.FromArgb(255, 180, 0);
            BoutonMoyen.Font = new Font("Gill Sans Ultra Bold", 24F, FontStyle.Italic);
            BoutonMoyen.Location = new Point(6, 194);
            BoutonMoyen.Name = "BoutonMoyen";
            BoutonMoyen.Size = new Size(340, 146);
            BoutonMoyen.TabIndex = 1;
            BoutonMoyen.Text = "Pr0🛡️";
            BoutonMoyen.UseVisualStyleBackColor = false;
            // 
            // BoutonFacile
            // 
            BoutonFacile.BackColor = Color.LightGreen;
            BoutonFacile.Font = new Font("Gill Sans Ultra Bold", 24F, FontStyle.Italic);
            BoutonFacile.Location = new Point(6, 22);
            BoutonFacile.Name = "BoutonFacile";
            BoutonFacile.Size = new Size(340, 147);
            BoutonFacile.TabIndex = 2;
            BoutonFacile.Text = "noob\U0001f921";
            BoutonFacile.UseVisualStyleBackColor = false;
            // 
            // BoutonDifficile
            // 
            BoutonDifficile.BackColor = Color.FromArgb(192, 0, 0);
            BoutonDifficile.Font = new Font("Gill Sans Ultra Bold", 24F, FontStyle.Italic);
            BoutonDifficile.Location = new Point(6, 362);
            BoutonDifficile.Name = "BoutonDifficile";
            BoutonDifficile.Size = new Size(340, 147);
            BoutonDifficile.TabIndex = 0;
            BoutonDifficile.Text = "🤑H@cK€rz☠️";
            BoutonDifficile.UseVisualStyleBackColor = false;
            // 
            // Accueil
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(734, 711);
            Controls.Add(groupBoxStats);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Accueil";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Accueil";
            groupBoxStats.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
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
    }
}