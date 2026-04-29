using lib_QuizzBattle;
using System.Windows.Forms;

namespace quizz_battle
{
    public partial class Connexion : Form
    {
        private JoueurCRUD joueurCRUD;

        public Connexion()
        {
            InitializeComponent();
            joueurCRUD = new JoueurCRUD("connexionBdd");
        }

        private joueur GetOuCreerJoueur(string pseudo)
        {
            joueur j = joueurCRUD.GetJoueurByPseudo(pseudo);
            if (j == null)
            {
                bool resultat;
                int codeErreur;
                joueur nouveauJoueur = new joueur(0, pseudo, 0, 0);
                joueurCRUD.AjouterJoueur(nouveauJoueur, out resultat, out codeErreur);
                if (resultat)
                    j = joueurCRUD.GetJoueurByPseudo(pseudo);
                else
                    MessageBox.Show($"Erreur lors de la création du joueur '{pseudo}' (code : {codeErreur}).",
                        "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return j;
        }

        private void ConnexionValider_Click(object sender, EventArgs e)
        {
            if (ConnexionJ1.Text.Trim().ToLower() == ConnexionJ2.Text.Trim().ToLower())
            {
                MessageBox.Show("Les deux joueurs doivent être différents.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            joueur j1 = GetOuCreerJoueur(ConnexionJ1.Text);
            joueur j2 = GetOuCreerJoueur(ConnexionJ2.Text);

            if (j1 == null || j2 == null)
                return;

            if (j1.Equals(j2))
            {
                MessageBox.Show("Les deux joueurs doivent être différents.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Accueil accueil = new Accueil(j1, j2);
            accueil.Show();
            this.Hide();
        }

        private void ConnexionJ1_TextChanged(object sender, EventArgs e)
        {
            ConnexionValider.Enabled = !string.IsNullOrWhiteSpace(ConnexionJ1.Text) &&
                                       !string.IsNullOrWhiteSpace(ConnexionJ2.Text);
        }

        private void ConnexionJ2_TextChanged(object sender, EventArgs e)
        {
            ConnexionValider.Enabled = !string.IsNullOrWhiteSpace(ConnexionJ1.Text) &&
                                       !string.IsNullOrWhiteSpace(ConnexionJ2.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}