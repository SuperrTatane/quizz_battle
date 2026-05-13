using lib_QuizzBattle;
using System;
using System.Collections.Generic;
using System.Drawing;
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
        private List<reponse> _reponsesActuelles;

        public Questions(string theme, string difficulte, joueur j1, joueur j2)
        {
            this._theme = int.Parse(theme);
            this._difficulte = difficulte;
            this._joueur1 = j1;
            this._joueur2 = j2;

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
            int questionActuelle;
            if (_tourJ1)
            {
                questionActuelle = _questionsJ1 + 1;
            }
            else
            {
                questionActuelle = _questionsJ2 + 1;
            }
            nbquestion.Text = "Questions : " + questionActuelle + "/5";

            if (_tourJ1)
            {
                BoutonARepJ1.Visible = true;
                BoutonBRepJ1.Visible = true;
                BoutonCRepJ1.Visible = true;
                BoutonDRepJ1.Visible = true;

                BoutonARepJ2.Visible = false;
                BoutonBRepJ2.Visible = false;
                BoutonCRepJ2.Visible = false;
                BoutonDRepJ2.Visible = false;
            }
            else
            {
                BoutonARepJ1.Visible = false;
                BoutonBRepJ1.Visible = false;
                BoutonCRepJ1.Visible = false;
                BoutonDRepJ1.Visible = false;

                BoutonARepJ2.Visible = true;
                BoutonBRepJ2.Visible = true;
                BoutonCRepJ2.Visible = true;
                BoutonDRepJ2.Visible = true;
            }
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

            ReponseA.Text = _reponsesActuelles[0].Libelle;
            ReponseB.Text = _reponsesActuelles[1].Libelle;
            ReponseC.Text = _reponsesActuelles[2].Libelle;
            ReponseD.Text = _reponsesActuelles[3].Libelle;

            ResponseQuestionCRUD rqCRUD = new ResponseQuestionCRUD("connexionBdd");
            _idBonneReponse = rqCRUD.GetIdBonneReponse(_questionActuelle.Id);
        }

        private void VerifierReponse(int indexReponse)
        {
            // Désactiver les boutons pendant l'affichage du résultat
            BoutonARepJ1.Enabled = BoutonBRepJ1.Enabled = BoutonCRepJ1.Enabled = BoutonDRepJ1.Enabled = false;
            BoutonARepJ2.Enabled = BoutonBRepJ2.Enabled = BoutonCRepJ2.Enabled = BoutonDRepJ2.Enabled = false;

            int idReponseChoisie = _reponsesActuelles[indexReponse].Id;

            if (idReponseChoisie == _idBonneReponse)
            {
                lbl_resultat.Text = "✅ Bonne réponse !";
                lbl_resultat.ForeColor = Color.Lime;

                if (_tourJ1)
                {
                    _scoreJ1++;
                    lbl_rep_j1.Text = $"{_scoreJ1}/5";
                }
                else
                {
                    _scoreJ2++;
                    lbl_rep_j2.Text = $"{_scoreJ2}/5";
                }
            }
            else
            {
                lbl_resultat.Text = "❌ Mauvaise réponse !";
                lbl_resultat.ForeColor = Color.Red;
            }

            if (_tourJ1) _questionsJ1++;
            else _questionsJ2++;

            // Timer 1.5s avant de passer à la suite
            lbl_resultat.Visible = true;
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 1500;
            timer.Tick += (s, ev) =>
            {
                timer.Stop();
                timer.Dispose();
                lbl_resultat.Visible = false;

                // Réactiver les boutons
                BoutonARepJ1.Enabled = BoutonBRepJ1.Enabled = BoutonCRepJ1.Enabled = BoutonDRepJ1.Enabled = true;
                BoutonARepJ2.Enabled = BoutonBRepJ2.Enabled = BoutonCRepJ2.Enabled = BoutonDRepJ2.Enabled = true;

                _tourJ1 = !_tourJ1;
                MettreAJourAffichage();
                ChargerQuestion();
            };
            timer.Start();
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

            PartieCRUD partieCRUD = new PartieCRUD("connexionBdd");
            partie laPartie = new partie(0, _joueur1.Id, _joueur2.Id, DateTime.Now, idVainqueur);
            bool resultat;
            int codeErreur;
            partieCRUD.AjouterPartie(laPartie, out resultat, out codeErreur);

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

            FinJeu finJeu = new FinJeu(idVainqueur, _joueur1, _joueur2);
            finJeu.Show();
            this.Hide();
        }

        #region Bouton rep 
        // Boutons J1
        private void BoutonARepJ1_Click(object sender, EventArgs e)
        {
            VerifierReponse(0);
        }

        private void BoutonBRepJ1_Click(object sender, EventArgs e)
        {
            VerifierReponse(1);
        }

        private void BoutonCRepJ1_Click(object sender, EventArgs e)
        {
            VerifierReponse(2);
        }

        private void BoutonDRepJ1_Click(object sender, EventArgs e)
        {
            VerifierReponse(3);
        }

        // Boutons J2
        private void BoutonARepJ2_Click(object sender, EventArgs e)
        {
            VerifierReponse(0);
        }

        private void BoutonBRepJ2_Click(object sender, EventArgs e)
        {
            VerifierReponse(1);
        }

        private void BoutonCRepJ2_Click(object sender, EventArgs e)
        {
            VerifierReponse(2);
        }

        private void BoutonDRepJ2_Click(object sender, EventArgs e)
        {
            VerifierReponse(3);

        }
        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
