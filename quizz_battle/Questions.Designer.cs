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
            ReponseA = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            nbquestion = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            groupBoxQuestions.SuspendLayout();
            SuspendLayout();
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label
            // 
            label.Font = new Font("Gill Sans Ultra Bold", 22F, FontStyle.Italic);
            label.Location = new Point(0, 9);
            label.Name = "label";
            label.Size = new Size(734, 74);
            label.TabIndex = 8;
            label.Text = "Quizz";
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Visible = false;
            // 
            // lblQuestion
            // 
            lblQuestion.Font = new Font("Gill Sans Ultra Bold", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblQuestion.Location = new Point(6, 15);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(734, 56);
            lblQuestion.TabIndex = 12;
            lblQuestion.Text = "\"inserer question\"";
            lblQuestion.TextAlign = ContentAlignment.MiddleCenter;
            lblQuestion.Visible = false;
            // 
            // groupBoxQuestions
            // 
            groupBoxQuestions.Controls.Add(nbquestion);
            groupBoxQuestions.Controls.Add(label3);
            groupBoxQuestions.Controls.Add(label2);
            groupBoxQuestions.Controls.Add(label1);
            groupBoxQuestions.Controls.Add(ReponseA);
            groupBoxQuestions.Controls.Add(lblQuestion);
            groupBoxQuestions.Location = new Point(0, 64);
            groupBoxQuestions.Name = "groupBoxQuestions";
            groupBoxQuestions.Size = new Size(734, 410);
            groupBoxQuestions.TabIndex = 13;
            groupBoxQuestions.TabStop = false;
            // 
            // ReponseA
            // 
            ReponseA.Font = new Font("MS Reference Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ReponseA.Location = new Point(0, 71);
            ReponseA.Name = "ReponseA";
            ReponseA.Size = new Size(734, 56);
            ReponseA.TabIndex = 13;
            ReponseA.Text = "\"inserer reponse A\"";
            ReponseA.TextAlign = ContentAlignment.MiddleCenter;
            ReponseA.Visible = false;
            // 
            // label1
            // 
            label1.Font = new Font("MS Reference Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, 142);
            label1.Name = "label1";
            label1.Size = new Size(734, 56);
            label1.TabIndex = 14;
            label1.Text = "\"inserer reponse A\"";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Visible = false;
            // 
            // label2
            // 
            label2.Font = new Font("MS Reference Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(0, 209);
            label2.Name = "label2";
            label2.Size = new Size(734, 56);
            label2.TabIndex = 15;
            label2.Text = "\"inserer reponse A\"";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            label2.Visible = false;
            label2.Click += this.label2_Click;
            // 
            // label3
            // 
            label3.Font = new Font("MS Reference Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(0, 276);
            label3.Name = "label3";
            label3.Size = new Size(734, 56);
            label3.TabIndex = 16;
            label3.Text = "\"inserer reponse A\"";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Visible = false;
            // 
            // nbquestion
            // 
            nbquestion.Location = new Point(588, 369);
            nbquestion.Name = "nbquestion";
            nbquestion.Size = new Size(134, 41);
            nbquestion.TabIndex = 17;
            nbquestion.Text = "0/10";
            nbquestion.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Questions
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(734, 711);
            Controls.Add(groupBoxQuestions);
            Controls.Add(label);
            Name = "Questions";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            groupBoxQuestions.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ErrorProvider errorProvider1;
        private GroupBox groupBoxQuestions;
        private Label ReponseA;
        private Label lblQuestion;
        private Label label;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label nbquestion;
    }
}