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
            groupBoxStatsJ1 = new GroupBox();
            groupBox1 = new GroupBox();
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
            // groupBoxStatsJ1
            // 
            groupBoxStatsJ1.Location = new Point(0, 96);
            groupBoxStatsJ1.Name = "groupBoxStatsJ1";
            groupBoxStatsJ1.Size = new Size(352, 534);
            groupBoxStatsJ1.TabIndex = 4;
            groupBoxStatsJ1.TabStop = false;
            groupBoxStatsJ1.Text = "groupBox1";
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(370, 96);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(352, 534);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "groupBox1";
            // 
            // Accueil
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(734, 711);
            Controls.Add(groupBoxStatsJ1);
            Controls.Add(groupBox1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "Accueil";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Accueil";
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private GroupBox groupBoxStatsJ1;
        private GroupBox groupBox1;
    }
}