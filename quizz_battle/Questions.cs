using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;

namespace quizz_battle
{
    public partial class Questions : Form
    {
        private string theme;
        private string difficulte;
        public Questions(string theme, string difficulte)
        {
            this.theme = theme;
            this.difficulte = difficulte;
            
            InitializeComponent();

        }

        private void ReponseA_Click(object sender, EventArgs e)
        {
            
        }
    }
}
