namespace quizz_battle
{
    partial class Questions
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
            components = new System.ComponentModel.Container();
            errorProvider1 = new ErrorProvider(components);
            label = new Label();
            lblQuestion = new Label();
            groupBoxQuestions = new GroupBox();
            lbl_resultat = new Label();
            nbquestion = new Label();
            ReponseD = new Label();
            ReponseC = new Label();
            ReponseB = new Label();
            ReponseA = new Label();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            groupBoxRepJ1 = new GroupBox();
            BoutonDRepJ1 = new Button();
            BoutonCRepJ1 = new Button();
            BoutonBRepJ1 = new Button();
            BoutonARepJ1 = new Button();
            groupBoxRepJ2 = new GroupBox();
            BoutonDRepJ2 = new Button();
            BoutonCRepJ2 = new Button();
            BoutonBRepJ2 = new Button();
            BoutonARepJ2 = new Button();
            lbl_rep_j2 = new Label();
            lbl_rep_j1 = new Label();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            groupBoxQuestions.SuspendLayout();
            groupBoxRepJ1.SuspendLayout();
            groupBoxRepJ2.SuspendLayout();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label
            // 
            label.BackColor = Color.Transparent;
            label.Font = new Font("Microsoft Sans Serif", 22F, FontStyle.Italic);
            label.Location = new Point(0, 8);
            label.Name = "label";
            label.Size = new Size(734, 74);
            label.TabIndex = 8;
            label.Text = "Quizz";
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Visible = false;
            // 
            // lblQuestion
            // 
            lblQuestion.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblQuestion.Location = new Point(0, -12);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(734, 85);
            lblQuestion.TabIndex = 12;
            lblQuestion.Text = "\"inserer question\"";
            lblQuestion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBoxQuestions
            // 
            groupBoxQuestions.BackColor = Color.Transparent;
            groupBoxQuestions.Controls.Add(lbl_resultat);
            groupBoxQuestions.Controls.Add(nbquestion);
            groupBoxQuestions.Controls.Add(ReponseD);
            groupBoxQuestions.Controls.Add(ReponseC);
            groupBoxQuestions.Controls.Add(ReponseB);
            groupBoxQuestions.Controls.Add(ReponseA);
            groupBoxQuestions.Controls.Add(lblQuestion);
            groupBoxQuestions.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBoxQuestions.Location = new Point(0, 64);
            groupBoxQuestions.Margin = new Padding(0);
            groupBoxQuestions.Name = "groupBoxQuestions";
            groupBoxQuestions.Size = new Size(734, 345);
            groupBoxQuestions.TabIndex = 13;
            groupBoxQuestions.TabStop = false;
            // 
            // lbl_resultat
            // 
            lbl_resultat.BackColor = Color.Transparent;
            lbl_resultat.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Italic);
            lbl_resultat.ForeColor = Color.Lime;
            lbl_resultat.Location = new Point(225, 311);
            lbl_resultat.Name = "lbl_resultat";
            lbl_resultat.Size = new Size(263, 34);
            lbl_resultat.TabIndex = 20;
            lbl_resultat.Text = "✅ Bonne réponse";
            lbl_resultat.TextAlign = ContentAlignment.MiddleCenter;
            lbl_resultat.Visible = false;
            // 
            // nbquestion
            // 
            nbquestion.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Italic);
            nbquestion.ForeColor = Color.White;
            nbquestion.Location = new Point(158, 311);
            nbquestion.Name = "nbquestion";
            nbquestion.Size = new Size(415, 34);
            nbquestion.TabIndex = 17;
            nbquestion.Text = "Questions : 0/5";
            nbquestion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ReponseD
            // 
            ReponseD.BackColor = Color.Purple;
            ReponseD.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            ReponseD.Location = new Point(375, 191);
            ReponseD.Name = "ReponseD";
            ReponseD.Size = new Size(347, 120);
            ReponseD.TabIndex = 16;
            ReponseD.Text = "\"inserer reponse D\"";
            ReponseD.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ReponseC
            // 
            ReponseC.BackColor = Color.Fuchsia;
            ReponseC.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            ReponseC.Location = new Point(11, 191);
            ReponseC.Name = "ReponseC";
            ReponseC.Size = new Size(347, 120);
            ReponseC.TabIndex = 15;
            ReponseC.Text = "\"inserer reponse C\"";
            ReponseC.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ReponseB
            // 
            ReponseB.BackColor = Color.FromArgb(255, 128, 255);
            ReponseB.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            ReponseB.Location = new Point(375, 60);
            ReponseB.Name = "ReponseB";
            ReponseB.Size = new Size(347, 120);
            ReponseB.TabIndex = 14;
            ReponseB.Text = "\"inserer reponse B\"";
            ReponseB.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ReponseA
            // 
            ReponseA.BackColor = Color.FromArgb(255, 192, 255);
            ReponseA.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            ReponseA.ForeColor = Color.Black;
            ReponseA.Location = new Point(11, 60);
            ReponseA.Name = "ReponseA";
            ReponseA.Size = new Size(347, 120);
            ReponseA.TabIndex = 13;
            ReponseA.Text = "\"inserer reponse A\"";
            ReponseA.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // groupBoxRepJ1
            // 
            groupBoxRepJ1.BackColor = Color.Transparent;
            groupBoxRepJ1.Controls.Add(BoutonDRepJ1);
            groupBoxRepJ1.Controls.Add(BoutonCRepJ1);
            groupBoxRepJ1.Controls.Add(BoutonBRepJ1);
            groupBoxRepJ1.Controls.Add(BoutonARepJ1);
            groupBoxRepJ1.ForeColor = Color.White;
            groupBoxRepJ1.Location = new Point(10, 431);
            groupBoxRepJ1.Name = "groupBoxRepJ1";
            groupBoxRepJ1.Size = new Size(359, 243);
            groupBoxRepJ1.TabIndex = 14;
            groupBoxRepJ1.TabStop = false;
            groupBoxRepJ1.Text = "Réponses Joueur 1";
            // 
            // BoutonDRepJ1
            // 
            BoutonDRepJ1.BackColor = Color.Purple;
            BoutonDRepJ1.ForeColor = Color.Black;
            BoutonDRepJ1.Location = new Point(181, 130);
            BoutonDRepJ1.Name = "BoutonDRepJ1";
            BoutonDRepJ1.Size = new Size(172, 107);
            BoutonDRepJ1.TabIndex = 3;
            BoutonDRepJ1.Text = "D";
            BoutonDRepJ1.UseVisualStyleBackColor = false;
            BoutonDRepJ1.Click += BoutonDRepJ1_Click;
            // 
            // BoutonCRepJ1
            // 
            BoutonCRepJ1.BackColor = Color.Fuchsia;
            BoutonCRepJ1.ForeColor = Color.Black;
            BoutonCRepJ1.Location = new Point(6, 130);
            BoutonCRepJ1.Name = "BoutonCRepJ1";
            BoutonCRepJ1.Size = new Size(172, 107);
            BoutonCRepJ1.TabIndex = 2;
            BoutonCRepJ1.Text = "C";
            BoutonCRepJ1.UseVisualStyleBackColor = false;
            BoutonCRepJ1.Click += BoutonCRepJ1_Click;
            // 
            // BoutonBRepJ1
            // 
            BoutonBRepJ1.BackColor = Color.FromArgb(255, 128, 255);
            BoutonBRepJ1.ForeColor = Color.Black;
            BoutonBRepJ1.Location = new Point(181, 20);
            BoutonBRepJ1.Name = "BoutonBRepJ1";
            BoutonBRepJ1.Size = new Size(172, 107);
            BoutonBRepJ1.TabIndex = 1;
            BoutonBRepJ1.Text = "B";
            BoutonBRepJ1.UseVisualStyleBackColor = false;
            BoutonBRepJ1.Click += BoutonBRepJ1_Click;
            // 
            // BoutonARepJ1
            // 
            BoutonARepJ1.BackColor = Color.FromArgb(255, 192, 255);
            BoutonARepJ1.ForeColor = Color.Black;
            BoutonARepJ1.Location = new Point(6, 20);
            BoutonARepJ1.Name = "BoutonARepJ1";
            BoutonARepJ1.Size = new Size(172, 107);
            BoutonARepJ1.TabIndex = 0;
            BoutonARepJ1.Text = "A";
            BoutonARepJ1.UseVisualStyleBackColor = false;
            BoutonARepJ1.Click += BoutonARepJ1_Click;
            // 
            // groupBoxRepJ2
            // 
            groupBoxRepJ2.BackColor = Color.Transparent;
            groupBoxRepJ2.Controls.Add(BoutonDRepJ2);
            groupBoxRepJ2.Controls.Add(BoutonCRepJ2);
            groupBoxRepJ2.Controls.Add(BoutonBRepJ2);
            groupBoxRepJ2.Controls.Add(BoutonARepJ2);
            groupBoxRepJ2.ForeColor = Color.White;
            groupBoxRepJ2.Location = new Point(375, 432);
            groupBoxRepJ2.Name = "groupBoxRepJ2";
            groupBoxRepJ2.Size = new Size(359, 243);
            groupBoxRepJ2.TabIndex = 15;
            groupBoxRepJ2.TabStop = false;
            groupBoxRepJ2.Text = "Réponses Joueur 2";
            // 
            // BoutonDRepJ2
            // 
            BoutonDRepJ2.BackColor = Color.Purple;
            BoutonDRepJ2.ForeColor = Color.Black;
            BoutonDRepJ2.Location = new Point(180, 129);
            BoutonDRepJ2.Name = "BoutonDRepJ2";
            BoutonDRepJ2.Size = new Size(172, 107);
            BoutonDRepJ2.TabIndex = 7;
            BoutonDRepJ2.Text = "D";
            BoutonDRepJ2.UseVisualStyleBackColor = false;
            BoutonDRepJ2.Click += BoutonDRepJ2_Click;
            // 
            // BoutonCRepJ2
            // 
            BoutonCRepJ2.BackColor = Color.Fuchsia;
            BoutonCRepJ2.ForeColor = Color.Black;
            BoutonCRepJ2.Location = new Point(5, 129);
            BoutonCRepJ2.Name = "BoutonCRepJ2";
            BoutonCRepJ2.Size = new Size(172, 107);
            BoutonCRepJ2.TabIndex = 6;
            BoutonCRepJ2.Text = "C";
            BoutonCRepJ2.UseVisualStyleBackColor = false;
            BoutonCRepJ2.Click += BoutonCRepJ2_Click;
            // 
            // BoutonBRepJ2
            // 
            BoutonBRepJ2.BackColor = Color.FromArgb(255, 128, 255);
            BoutonBRepJ2.ForeColor = Color.Black;
            BoutonBRepJ2.Location = new Point(180, 19);
            BoutonBRepJ2.Name = "BoutonBRepJ2";
            BoutonBRepJ2.Size = new Size(172, 107);
            BoutonBRepJ2.TabIndex = 5;
            BoutonBRepJ2.Text = "B";
            BoutonBRepJ2.UseVisualStyleBackColor = false;
            BoutonBRepJ2.Click += BoutonBRepJ2_Click;
            // 
            // BoutonARepJ2
            // 
            BoutonARepJ2.BackColor = Color.FromArgb(255, 192, 255);
            BoutonARepJ2.ForeColor = Color.Black;
            BoutonARepJ2.Location = new Point(5, 19);
            BoutonARepJ2.Name = "BoutonARepJ2";
            BoutonARepJ2.Size = new Size(172, 107);
            BoutonARepJ2.TabIndex = 4;
            BoutonARepJ2.Text = "A";
            BoutonARepJ2.UseVisualStyleBackColor = false;
            BoutonARepJ2.Click += BoutonARepJ2_Click;
            // 
            // lbl_rep_j2
            // 
            lbl_rep_j2.BackColor = Color.Transparent;
            lbl_rep_j2.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Italic);
            lbl_rep_j2.ForeColor = Color.White;
            lbl_rep_j2.Location = new Point(490, 678);
            lbl_rep_j2.Name = "lbl_rep_j2";
            lbl_rep_j2.Size = new Size(126, 31);
            lbl_rep_j2.TabIndex = 18;
            lbl_rep_j2.Text = "0/5";
            lbl_rep_j2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbl_rep_j1
            // 
            lbl_rep_j1.BackColor = Color.Transparent;
            lbl_rep_j1.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Italic);
            lbl_rep_j1.ForeColor = Color.White;
            lbl_rep_j1.Location = new Point(119, 677);
            lbl_rep_j1.Name = "lbl_rep_j1";
            lbl_rep_j1.Size = new Size(126, 31);
            lbl_rep_j1.TabIndex = 19;
            lbl_rep_j1.Text = "0/5";
            lbl_rep_j1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImage = Properties.Resources.btnQuitter;
            button1.BackgroundImageLayout = ImageLayout.Stretch;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(660, -5);
            button1.Name = "button1";
            button1.Size = new Size(74, 77);
            button1.TabIndex = 1001;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Questions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.oil_spill_brick_wall_surface_texture;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(734, 711);
            Controls.Add(button1);
            Controls.Add(lbl_rep_j1);
            Controls.Add(lbl_rep_j2);
            Controls.Add(groupBoxRepJ2);
            Controls.Add(groupBoxRepJ1);
            Controls.Add(groupBoxQuestions);
            Controls.Add(label);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Questions";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            groupBoxQuestions.ResumeLayout(false);
            groupBoxRepJ1.ResumeLayout(false);
            groupBoxRepJ2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ErrorProvider errorProvider1;
        private GroupBox groupBoxQuestions;
        private Label ReponseA;
        private Label lblQuestion;
        private Label label;
        private Label ReponseD;
        private Label ReponseC;
        private Label ReponseB;
        private Label nbquestion;
        private GroupBox groupBoxRepJ1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private GroupBox groupBoxRepJ2;
        private Button BoutonDRepJ2;
        private Button BoutonCRepJ2;
        private Button BoutonBRepJ2;
        private Button BoutonARepJ2;
        private Button BoutonDRepJ1;
        private Button BoutonCRepJ1;
        private Button BoutonBRepJ1;
        private Button BoutonARepJ1;
        private Label lbl_rep_j1;
        private Label lbl_rep_j2;
        private Label lbl_resultat;
        private Button button1;
    }
}