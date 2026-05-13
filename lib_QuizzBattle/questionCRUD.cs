using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les accès à la base de données
    /// concernant les questions
    /// </summary>
    public class QuestionCRUD
    {
        private ConnexionBattleQuizz laConnexion;
        private MySqlCommand laCommande;

        public QuestionCRUD(string infoConnexion)
        {
            laConnexion = new ConnexionBattleQuizz(infoConnexion);
        }

        #region Gestion de la Connexion
        private bool QuestionConnexion() => laConnexion.OuvrirConnexion();
        private bool QuestionDeconnexion() => laConnexion.FermerConnexion();
        #endregion

        #region Requêtes LMD

        public void AjouterQuestion(question uneQuestion, out bool resultat, out int codeErreur)
        {
            resultat = true;
            codeErreur = 0;
            try
            {
                QuestionConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "INSERT INTO question VALUES (@id, @libelle, @niveauDifficulte, @duree);";
                laCommande.Parameters.AddWithValue("@id", uneQuestion.Id);
                laCommande.Parameters.AddWithValue("@libelle", uneQuestion.Libelle);
                laCommande.Parameters.AddWithValue("@niveauDifficulte", uneQuestion.NiveauDifficulte);
                laCommande.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
            finally { QuestionDeconnexion(); }
        }

        public bool SupprimerQuestion(question uneQuestion)
        {
            int nbLignes = 0;
            try
            {
                QuestionConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "DELETE FROM question WHERE idQuestion = @id;";
                laCommande.Parameters.AddWithValue("@id", uneQuestion.Id);
                nbLignes = laCommande.ExecuteNonQuery();
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { QuestionDeconnexion(); }
            return nbLignes > 0;
        }

        public bool ModifierQuestion(question uneQuestion)
        {
            int nbLignes = 0;
            try
            {
                QuestionConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "UPDATE question SET libelle = @libelle, " +
                                         "niveauDifficulte = @niveau, duree = @duree " +
                                         "WHERE idQuestion = @id;";
                laCommande.Parameters.AddWithValue("@libelle", uneQuestion.Libelle);
                laCommande.Parameters.AddWithValue("@niveau", uneQuestion.NiveauDifficulte);
                laCommande.Parameters.AddWithValue("@id", uneQuestion.Id);
                nbLignes = laCommande.ExecuteNonQuery();
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { QuestionDeconnexion(); }
            return nbLignes > 0;
        }

        #endregion

        #region Requêtes LID

        public question GetQuestionAleatoire(int idTheme, string difficulte)
        {
            try
            {
                QuestionConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT q.* FROM question q " +
                    "INNER JOIN question_theme qt ON q.idQuestion = qt.idQuestion " +
                    "WHERE qt.idTheme = @idTheme AND q.niveauDifficulte = @difficulte " +
                    "ORDER BY RAND() LIMIT 1;";
                laCommande.Parameters.AddWithValue("@idTheme", idTheme);
                laCommande.Parameters.AddWithValue("@difficulte", difficulte);
                MySqlDataReader reader = laCommande.ExecuteReader();
                if (reader.Read())
                {
                    question q = new question(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2)
                    );
                    reader.Close();
                    return q;
                }
                reader.Close();
            }
            catch (MySqlException ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally { QuestionDeconnexion(); }
            return null;
        }

        #endregion
    }
}