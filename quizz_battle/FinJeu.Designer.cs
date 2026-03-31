namespace quizz_battle
{
    partial class FinJeu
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
            VICTOIREJOUEUR = new Label();
            SuspendLayout();
            // 
            // VICTOIREJOUEUR
            // 
            VICTOIREJOUEUR.BackColor = Color.Transparent;
            VICTOIREJOUEUR.Font = new Font("Gill Sans Ultra Bold", 18F, FontStyle.Italic);
            VICTOIREJOUEUR.Location = new Point(12, 97);
            VICTOIREJOUEUR.Name = "VICTOIREJOUEUR";
            VICTOIREJOUEUR.Size = new Size(251, 84);
            VICTOIREJOUEUR.TabIndex = 0;
            VICTOIREJOUEUR.Text = "FELICITATIONS \r\n         XXX";
            // 
            // FinJeu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.main_tenant_trophee_coupe_du_vainqueur;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(581, 536);
            Controls.Add(VICTOIREJOUEUR);
            DoubleBuffered = true;
            Name = "FinJeu";
            Text = "Victoire";
            ResumeLayout(false);
        }

        #endregion

        private Label VICTOIREJOUEUR;
    }
}