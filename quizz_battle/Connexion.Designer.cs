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
            ConnexionJ1 = new TextBox();
            label1 = new Label();
            ConnexionJ2 = new TextBox();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // ConnexionValider
            // 
            ConnexionValider.BackColor = Color.Transparent;
            ConnexionValider.Enabled = false;
            ConnexionValider.Font = new Font("Gill Sans Ultra Bold", 16F, FontStyle.Italic);
            ConnexionValider.Location = new Point(103, 233);
            ConnexionValider.Margin = new Padding(3, 2, 3, 2);
            ConnexionValider.Name = "ConnexionValider";
            ConnexionValider.Size = new Size(585, 60);
            ConnexionValider.TabIndex = 0;
            ConnexionValider.Text = "Se connecter";
            ConnexionValider.UseVisualStyleBackColor = false;
            ConnexionValider.Click += ConnexionValider_Click;
            // 
            // ConnexionJ1
            // 
            ConnexionJ1.Font = new Font("Gill Sans Ultra Bold", 12F, FontStyle.Italic);
            ConnexionJ1.Location = new Point(103, 178);
            ConnexionJ1.Name = "ConnexionJ1";
            ConnexionJ1.PlaceholderText = "           Ex : Victor";
            ConnexionJ1.Size = new Size(231, 27);
            ConnexionJ1.TabIndex = 1;
            ConnexionJ1.TextChanged += ConnexionJ1_TextChanged;
            // 
            // label1
            // 
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Gill Sans Ultra Bold", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(-1, 9);
            label1.Name = "label1";
            label1.Size = new Size(800, 74);
            label1.TabIndex = 2;
            label1.Text = "Connexion";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ConnexionJ2
            // 
            ConnexionJ2.Font = new Font("Gill Sans Ultra Bold", 12F, FontStyle.Italic);
            ConnexionJ2.Location = new Point(457, 178);
            ConnexionJ2.Name = "ConnexionJ2";
            ConnexionJ2.PlaceholderText = "           Ex : Jean";
            ConnexionJ2.Size = new Size(231, 27);
            ConnexionJ2.TabIndex = 4;
            ConnexionJ2.TextChanged += ConnexionJ2_TextChanged;
            // 
            // label2
            // 
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Gill Sans Ultra Bold", 12F, FontStyle.Italic);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(103, 149);
            label2.Name = "label2";
            label2.Size = new Size(220, 20);
            label2.TabIndex = 5;
            label2.Text = "Joueur 1";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Gill Sans Ultra Bold", 12F, FontStyle.Italic);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(457, 149);
            label3.Name = "label3";
            label3.Size = new Size(220, 20);
            label3.TabIndex = 6;
            label3.Text = "Joueur 2";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = Properties.Resources.btnQuitter;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(670, 9);
            button1.Name = "button1";
            button1.Size = new Size(117, 112);
            button1.TabIndex = 7;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Connexion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.oil_spill_brick_wall_surface_texture;
            BackgroundImageLayout = ImageLayout.Stretch;
            CausesValidation = false;
            ClientSize = new Size(799, 424);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(ConnexionJ2);
            Controls.Add(label1);
            Controls.Add(ConnexionJ1);
            Controls.Add(ConnexionValider);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Connexion";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button ConnexionValider;
        private TextBox ConnexionJ1;
        private Label label1;
        private TextBox ConnexionJ2;
        private Label label2;
        private Label label3;
        private Button button1;
    }
}
