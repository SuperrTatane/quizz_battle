namespace quizz_battle
{
    partial class admin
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
            dataGridView1 = new DataGridView();
            IDjoueurlbl = new Label();
            idquestionlbl = new Label();
            IDreponselbl = new Label();
            IDpartielbl = new Label();
            label = new Label();
            textBoxIDjoueur = new TextBox();
            textBoxIDquestion = new TextBox();
            textBoxIDreponse = new TextBox();
            textBoxIDpartie = new TextBox();
            themelbl = new Label();
            textBoxtheme = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 348);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(710, 351);
            dataGridView1.TabIndex = 0;
            // 
            // IDjoueurlbl
            // 
            IDjoueurlbl.Font = new Font("Gill Sans Ultra Bold", 10F, FontStyle.Italic);
            IDjoueurlbl.Location = new Point(77, 98);
            IDjoueurlbl.Name = "IDjoueurlbl";
            IDjoueurlbl.Size = new Size(114, 22);
            IDjoueurlbl.TabIndex = 1;
            IDjoueurlbl.Text = "ID joueur";
            // 
            // idquestionlbl
            // 
            idquestionlbl.Font = new Font("Gill Sans Ultra Bold", 10F, FontStyle.Italic);
            idquestionlbl.Location = new Point(77, 141);
            idquestionlbl.Name = "idquestionlbl";
            idquestionlbl.Size = new Size(114, 22);
            idquestionlbl.TabIndex = 2;
            idquestionlbl.Text = "ID question";
            // 
            // IDreponselbl
            // 
            IDreponselbl.Font = new Font("Gill Sans Ultra Bold", 10F, FontStyle.Italic);
            IDreponselbl.Location = new Point(77, 180);
            IDreponselbl.Name = "IDreponselbl";
            IDreponselbl.Size = new Size(114, 22);
            IDreponselbl.TabIndex = 3;
            IDreponselbl.Text = "ID reponses";
            // 
            // IDpartielbl
            // 
            IDpartielbl.Font = new Font("Gill Sans Ultra Bold", 10F, FontStyle.Italic);
            IDpartielbl.Location = new Point(77, 224);
            IDpartielbl.Name = "IDpartielbl";
            IDpartielbl.Size = new Size(114, 22);
            IDpartielbl.TabIndex = 4;
            IDpartielbl.Text = "ID partie";
            // 
            // label
            // 
            label.BackColor = Color.Transparent;
            label.Font = new Font("Gill Sans Ultra Bold", 18F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label.ForeColor = SystemColors.ActiveCaptionText;
            label.Location = new Point(-2, 9);
            label.Name = "label";
            label.Size = new Size(734, 74);
            label.TabIndex = 8;
            label.Text = "Panel ADMIN";
            label.TextAlign = ContentAlignment.MiddleCenter;
            label.Visible = false;
            // 
            // textBoxIDjoueur
            // 
            textBoxIDjoueur.Location = new Point(197, 97);
            textBoxIDjoueur.Name = "textBoxIDjoueur";
            textBoxIDjoueur.Size = new Size(114, 23);
            textBoxIDjoueur.TabIndex = 9;
            // 
            // textBoxIDquestion
            // 
            textBoxIDquestion.Location = new Point(197, 140);
            textBoxIDquestion.Name = "textBoxIDquestion";
            textBoxIDquestion.Size = new Size(114, 23);
            textBoxIDquestion.TabIndex = 10;
            // 
            // textBoxIDreponse
            // 
            textBoxIDreponse.Location = new Point(197, 179);
            textBoxIDreponse.Name = "textBoxIDreponse";
            textBoxIDreponse.Size = new Size(114, 23);
            textBoxIDreponse.TabIndex = 11;
            // 
            // textBoxIDpartie
            // 
            textBoxIDpartie.Location = new Point(197, 223);
            textBoxIDpartie.Name = "textBoxIDpartie";
            textBoxIDpartie.Size = new Size(114, 23);
            textBoxIDpartie.TabIndex = 12;
            // 
            // themelbl
            // 
            themelbl.Font = new Font("Gill Sans Ultra Bold", 10F, FontStyle.Italic);
            themelbl.Location = new Point(77, 266);
            themelbl.Name = "themelbl";
            themelbl.Size = new Size(114, 22);
            themelbl.TabIndex = 13;
            themelbl.Text = "Thème";
            // 
            // textBoxtheme
            // 
            textBoxtheme.Location = new Point(197, 266);
            textBoxtheme.Name = "textBoxtheme";
            textBoxtheme.Size = new Size(114, 23);
            textBoxtheme.TabIndex = 14;
            // 
            // admin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.oil_spill_brick_wall_surface_texture;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(734, 711);
            Controls.Add(textBoxtheme);
            Controls.Add(themelbl);
            Controls.Add(textBoxIDpartie);
            Controls.Add(textBoxIDreponse);
            Controls.Add(textBoxIDquestion);
            Controls.Add(textBoxIDjoueur);
            Controls.Add(label);
            Controls.Add(IDpartielbl);
            Controls.Add(IDreponselbl);
            Controls.Add(idquestionlbl);
            Controls.Add(IDjoueurlbl);
            Controls.Add(dataGridView1);
            Name = "admin";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label IDjoueurlbl;
        private Label idquestionlbl;
        private Label IDreponselbl;
        private Label IDpartielbl;
        private Label label;
        private TextBox textBoxIDjoueur;
        private TextBox textBoxIDquestion;
        private TextBox textBoxIDreponse;
        private TextBox textBoxIDpartie;
        private Label themelbl;
        private TextBox textBoxtheme;
    }
}