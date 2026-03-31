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
            ConnexionValiderJ1 = new Button();
            ConnexionJ1 = new TextBox();
            label1 = new Label();
            ConnexionJ2 = new TextBox();
            ConnexionValiderJ2 = new Button();
            SuspendLayout();
            // 
            // ConnexionValiderJ1
            // 
            ConnexionValiderJ1.Font = new Font("Gill Sans Ultra Bold", 16F, FontStyle.Italic);
            ConnexionValiderJ1.Location = new Point(100, 247);
            ConnexionValiderJ1.Margin = new Padding(3, 2, 3, 2);
            ConnexionValiderJ1.Name = "ConnexionValiderJ1";
            ConnexionValiderJ1.Size = new Size(231, 60);
            ConnexionValiderJ1.TabIndex = 0;
            ConnexionValiderJ1.Text = "Se connecter";
            ConnexionValiderJ1.UseVisualStyleBackColor = true;
            ConnexionValiderJ1.Click += ConnexionValider_Click;
            // 
            // ConnexionJ1
            // 
            ConnexionJ1.Font = new Font("Gill Sans Ultra Bold", 12F, FontStyle.Italic);
            ConnexionJ1.Location = new Point(100, 204);
            ConnexionJ1.Name = "ConnexionJ1";
            ConnexionJ1.PlaceholderText = "Ex : Victor";
            ConnexionJ1.Size = new Size(231, 27);
            ConnexionJ1.TabIndex = 1;
            // 
            // label1
            // 
            label1.Font = new Font("Gill Sans Ultra Bold", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(286, 9);
            label1.Name = "label1";
            label1.Size = new Size(231, 74);
            label1.TabIndex = 2;
            label1.Text = "Connexion";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ConnexionJ2
            // 
            ConnexionJ2.Font = new Font("Gill Sans Ultra Bold", 12F, FontStyle.Italic);
            ConnexionJ2.Location = new Point(454, 204);
            ConnexionJ2.Name = "ConnexionJ2";
            ConnexionJ2.PlaceholderText = "Ex : Victor";
            ConnexionJ2.Size = new Size(231, 27);
            ConnexionJ2.TabIndex = 4;
            // 
            // ConnexionValiderJ2
            // 
            ConnexionValiderJ2.Font = new Font("Gill Sans Ultra Bold", 16F, FontStyle.Italic);
            ConnexionValiderJ2.Location = new Point(454, 247);
            ConnexionValiderJ2.Margin = new Padding(3, 2, 3, 2);
            ConnexionValiderJ2.Name = "ConnexionValiderJ2";
            ConnexionValiderJ2.Size = new Size(231, 60);
            ConnexionValiderJ2.TabIndex = 3;
            ConnexionValiderJ2.Text = "Se connecter";
            ConnexionValiderJ2.UseVisualStyleBackColor = true;
            // 
            // Connexion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Stretch;
            CausesValidation = false;
            ClientSize = new Size(799, 424);
            Controls.Add(ConnexionJ2);
            Controls.Add(ConnexionValiderJ2);
            Controls.Add(label1);
            Controls.Add(ConnexionJ1);
            Controls.Add(ConnexionValiderJ1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Connexion";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ConnexionValiderJ1;
        private TextBox ConnexionJ1;
        private Label label1;
        private TextBox ConnexionJ2;
        private Button ConnexionValiderJ2;
    }
}
