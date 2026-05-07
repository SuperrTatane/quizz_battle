using lib_QuizzBattle;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace quizz_battle
{
    public partial class Questions : Form
    {
        private int _theme;
        private string _difficulte;
        private joueur _joueur1;
        private joueur _joueur2;
        private int _scoreJ1 = 0;
        private int _scoreJ2 = 0;
        private bool _tourJ1 = true;
        private question _questionActuelle;
        private int _idBonneReponse;
        private int _questionsJ1 = 0;
        private int _questionsJ2 = 0;
        private const int NB_QUESTIONS_PAR_JOUEUR = 5;
        private partie _partie;
        private PartieCRUD _partieCRUD;
        private List<reponse> _reponsesActuelles;

        public Questions(string theme, string difficulte, joueur j1, joueur j2)
        {
            this._theme = int.Parse(theme);
            this._difficulte = difficulte;
            this._joueur1 = j1;
            this._joueur2 = j2;

            _partieCRUD = new PartieCRUD("connexionBdd");
            _partie = new partie(0, j1.Id, j2.Id, DateTime.Now, 0);
            bool resultat;
            int codeErreur;
            _partieCRUD.AjouterPartie(_partie, out resultat, out codeErreur);

            InitializeComponent();
            this.Load += Questions_Load;
        }

        private void Questions_Load(object sender, EventArgs e)
        {
            MettreAJourAffichage();
            ChargerQuestion();
        }

        private void MettreAJourAffichage()
        {
            int questionActuelle = _tourJ1 ? _questionsJ1 + 1 : _questionsJ2 + 1;
            nbquestion.Text = $"{questionActuelle}/NB_QUESTIONS_PAR_JOUEUR";

            // Afficher uniquement les boutons du joueur dont c'est le tour
            BoutonARepJ1.Visible = _tourJ1;
            BoutonBRepJ1.Visible = _tourJ1;
            BoutonCRepJ1.Visible = _tourJ1;
            BoutonDRepJ1.Visible = _tourJ1;

            BoutonARepJ2.Visible = !_tourJ1;
            BoutonBRepJ2.Visible = !_tourJ1;
            BoutonCRepJ2.Visible = !_tourJ1;
            BoutonDRepJ2.Visible = !_tourJ1;
        }

        private void ChargerQuestion()
        {
            if (_questionsJ1 >= NB_QUESTIONS_PAR_JOUEUR && _questionsJ2 >= NB_QUESTIONS_PAR_JOUEUR)
            {
                TerminerPartie();
                return;
            }

            if (_tourJ1 && _questionsJ1 >= NB_QUESTIONS_PAR_JOUEUR)
            {
                _tourJ1 = false;
                MettreAJourAffichage();
            }
            else if (!_tourJ1 && _questionsJ2 >= NB_QUESTIONS_PAR_JOUEUR)
            {
                _tourJ1 = true;
                MettreAJourAffichage();
            }

            QuestionCRUD questionCRUD = new QuestionCRUD("connexionBdd");
            _questionActuelle = questionCRUD.GetQuestionAleatoire(_theme, _difficulte);

            if (_questionActuelle == null)
            {
                MessageBox.Show("Aucune question trouvée.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }

            lblQuestion.Text = _questionActuelle.Libelle;

            ReponseCRUD reponseCRUD = new ReponseCRUD("connexionBdd");
            _reponsesActuelles = reponseCRUD.GetReponsesByQuestion(_questionActuelle.Id);

            // Les réponses s'affichent sur les labels/boutons partagés
            ReponseA.Text = _reponsesActuelles[0].Libelle;
            ReponseB.Text = _reponsesActuelles[1].Libelle;
            ReponseC.Text = _reponsesActuelles[2].Libelle;
            ReponseD.Text = _reponsesActuelles[3].Libelle;

            ResponseQuestionCRUD rqCRUD = new ResponseQuestionCRUD("connexionBdd");
            _idBonneReponse = rqCRUD.GetIdBonneReponse(_questionActuelle.Id);
        }

        // Quand un joueur clique sur A, B, C ou D on récupère la réponse correspondante
        private void VerifierReponse(int indexReponse)
        {
            int idReponseChoisie = _reponsesActuelles[indexReponse].Id;

            if (idReponseChoisie == _idBonneReponse)
            {
                MessageBox.Show("Bonne réponse ! +1 point", "✅", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (_tourJ1) _scoreJ1++;
                else _scoreJ2++;
            }
            else
            {
                MessageBox.Show("Mauvaise réponse !", "❌", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (_tourJ1) _questionsJ1++;
            else _questionsJ2++;

            _tourJ1 = !_tourJ1;
            MettreAJourAffichage();
            ChargerQuestion();
        }

        private void TerminerPartie()
        {
            string message;
            int idVainqueur;

            if (_scoreJ1 > _scoreJ2)
            {
                message = $"{_joueur1.Pseudo} remporte la partie {_scoreJ1} - {_scoreJ2} !";
                idVainqueur = _joueur1.Id;
            }
            else if (_scoreJ2 > _scoreJ1)
            {
                message = $"{_joueur2.Pseudo} remporte la partie {_scoreJ2} - {_scoreJ1} !";
                idVainqueur = _joueur2.Id;
            }
            else
            {
                message = $"Égalité ! {_scoreJ1} - {_scoreJ2}";
                idVainqueur = 0;
            }

            _partieCRUD.EnregistrerVainqueur(_partie.Id, idVainqueur);

            JoueurCRUD joueurCRUD = new JoueurCRUD("connexionBdd");
            if (idVainqueur == _joueur1.Id)
            {
                joueurCRUD.EnregistrerVictoire(_joueur1.Id);
                joueurCRUD.EnregistrerDefaite(_joueur2.Id);
            }
            else if (idVainqueur == _joueur2.Id)
            {
                joueurCRUD.EnregistrerVictoire(_joueur2.Id);
                joueurCRUD.EnregistrerDefaite(_joueur1.Id);
            }
            else
            {
                joueurCRUD.EnregistrerDefaite(_joueur1.Id);
                joueurCRUD.EnregistrerDefaite(_joueur2.Id);
            }

            MessageBox.Show(message, "Fin de partie", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        // Boutons J1 — A=0, B=1, C=2, D=3
        private void BoutonARepJ1_Click(object sender, EventArgs e) => VerifierReponse(0);
        private void BoutonBRepJ1_Click(object sender, EventArgs e) => VerifierReponse(1);
        private void BoutonCRepJ1_Click(object sender, EventArgs e) => VerifierReponse(2);
        private void BoutonDRepJ1_Click(object sender, EventArgs e) => VerifierReponse(3);

        // Boutons J2 — A=0, B=1, C=2, D=3
        private void BoutonARepJ2_Click(object sender, EventArgs e) => VerifierReponse(0);
        private void BoutonBRepJ2_Click(object sender, EventArgs e) => VerifierReponse(1);
        private void BoutonCRepJ2_Click(object sender, EventArgs e) => VerifierReponse(2);
        private void BoutonDRepJ2_Click(object sender, EventArgs e) => VerifierReponse(3);


    }
}