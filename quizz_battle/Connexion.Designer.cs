namespace quizz_battle
{
    partial class Connexion
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ConnexionValider = new Button();
            SuspendLayout();
            // 
            // ConnexionValider
            // 
            ConnexionValider.Location = new Point(527, 299);
            ConnexionValider.Name = "ConnexionValider";
            ConnexionValider.Size = new Size(188, 108);
            ConnexionValider.TabIndex = 0;
            ConnexionValider.Text = "button1";
            ConnexionValider.UseVisualStyleBackColor = true;
            // 
            // Connexion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackgroundImage = Properties.Resources.fond_gris;
            BackgroundImageLayout = ImageLayout.Stretch;
            CausesValidation = false;
            ClientSize = new Size(938, 715);
            Controls.Add(ConnexionValider);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Connexion";
            Text = "Connexion";
            Load += this.Connexion_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button ConnexionValider;
    }
}
