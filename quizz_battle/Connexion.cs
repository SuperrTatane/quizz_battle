namespace quizz_battle
{
    public partial class Connexion : Form
    {
        public Connexion()
        {
            InitializeComponent();
        }

        private void ConnexionValider_Click(object sender, EventArgs e)
        {
            Accueil accueil = new Accueil();
            accueil.Show();
            this.Hide();
        }

        private void ConnexionJ1_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ConnexionJ1.Text) &&
                !string.IsNullOrWhiteSpace(ConnexionJ2.Text))
            {
                ConnexionValider.Enabled = true;
            }
            else
            {
                ConnexionValider.Enabled = false;
            }
        }

        private void ConnexionJ2_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(ConnexionJ1.Text) &&
                !string.IsNullOrWhiteSpace(ConnexionJ2.Text))
            {
                ConnexionValider.Enabled = true;
            }
            else
            {
                ConnexionValider.Enabled = false;
            }
        }
    }
}
