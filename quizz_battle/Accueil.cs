using lib_QuizzBattle;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace quizz_battle
{
    public partial class Accueil : Form
    {
        private joueur joueur1;
        private joueur joueur2;

        public Accueil(joueur j1, joueur j2)
        {
            InitializeComponent();
            joueur1 = j1;
            joueur2 = j2;

            PseudoJ1.Text = joueur1.Pseudo;
            PseudoJ2.Text = joueur2.Pseudo;
            nbVictoireJ1.Text = joueur1.NbVictoires.ToString();
            nbVictoireJ2.Text = joueur2.NbVictoires.ToString();
            nbDefaiteJ1.Text = (joueur1.NbPartiesJouees - joueur1.NbVictoires).ToString();
            nbDefaiteJ2.Text = (joueur2.NbPartiesJouees - joueur2.NbVictoires).ToString();
            ThemeCRUD themeCRUD = new ThemeCRUD("connexionBdd");
            List<theme> themes = themeCRUD.GetAllThemes();

            comboBox1.DisplayMember = "Libelle";
            comboBox1.ValueMember = "Id";
            comboBox1.DataSource = themes;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BoutonFacile_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != -1)
            {

                String theme = comboBox1.SelectedIndex.ToString();
                String difficulte = "F";
                Questions question = new Questions(theme, difficulte, joueur1, joueur2);
                question.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Veuillez choisir un thème");
            }
            
        }

        private void BoutonMoyen_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != -1)
            {
                String theme = comboBox1.SelectedIndex.ToString();
                String difficulte = "M";
                Questions question = new Questions(theme, difficulte, joueur1, joueur2);
                question.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Veuillez choisir un thème");
            }
        }

        private void BoutonDifficile_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != -1)
            {
                String theme = comboBox1.SelectedIndex.ToString();
                String difficulte = "D";
                Questions question = new Questions(theme, difficulte, joueur1, joueur2);
                question.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Veuillez choisir un thème");
            }
        }
    }
}
