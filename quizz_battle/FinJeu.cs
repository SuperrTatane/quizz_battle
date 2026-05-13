using lib_QuizzBattle;
using System;
using System.Windows.Forms;

namespace quizz_battle
{
    public partial class FinJeu : Form
    {
        private int _idVainqueur;
        private joueur _joueur1;
        private joueur _joueur2;

        public FinJeu(int idVainqueur, joueur j1, joueur j2)
        {
            this._idVainqueur = idVainqueur;
            this._joueur1 = j1;
            this._joueur2 = j2;

            InitializeComponent();
            MettreAJourAffichage();
        }

        private void MettreAJourAffichage()
        {
            if (_idVainqueur == _joueur1.Id)
            {
                VICTOIREJOUEUR.Text = "Le vainqueur est " + _joueur1.Pseudo;
                lblPerdant.Text = _joueur2.Pseudo + " a perdu !";
            }
            else if (_idVainqueur == _joueur2.Id)
            {
                VICTOIREJOUEUR.Text = "Le vainqueur est " + _joueur2.Pseudo;
                lblPerdant.Text = _joueur1.Pseudo + " a perdu !";
            }
            else
            {
                VICTOIREJOUEUR.Text = "Égalité !";
                lblPerdant.Text = _joueur1.Pseudo + " vs " + _joueur2.Pseudo;
            }
        }

        private void btn_restart_Click(object sender, EventArgs e)
        {
            Accueil accueil = new Accueil(_joueur1, _joueur2);
            accueil.Show();
            this.Hide();
        }
    }
}