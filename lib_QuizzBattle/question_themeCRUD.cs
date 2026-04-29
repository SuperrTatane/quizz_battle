using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les accès à la base de données
    /// concernant la table de liaison question_theme
    /// </summary>
    public class QuestionThemeCRUD
    {
        private ConnexionBattleQuizz laConnexion;
        private MySqlCommand laCommande;

        public QuestionThemeCRUD(string infoConnexion)
        {
            laConnexion = new ConnexionBattleQuizz(infoConnexion);
        }

        #region Gestion de la Connexion
        private bool Connexion() => laConnexion.OuvrirConnexion();
        private bool Deconnexion() => laConnexion.FermerConnexion();
        #endregion

        #region Requêtes LMD

        /// <summary>
        /// Associer un thème à une question
        /// </summary>
        public void AjouterQuestionTheme(int idQuestion, int idTheme, out bool resultat, out int codeErreur)
        {
            resultat = true;
            codeErreur = 0;
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "INSERT INTO question_theme VALUES (@idQuestion, @idTheme);";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                laCommande.Parameters.AddWithValue("@idTheme", idTheme);
                laCommande.ExecuteNonQuery();
                Deconnexion();
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
        }

        /// <summary>
        /// Supprimer l'association entre une question et un thème
        /// </summary>
        public bool SupprimerQuestionTheme(int idQuestion, int idTheme)
        {
            int nbLignes = 0;
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "DELETE FROM question_theme WHERE idQuestion = @idQuestion AND idTheme = @idTheme;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                laCommande.Parameters.AddWithValue("@idTheme", idTheme);
                nbLignes = laCommande.ExecuteNonQuery();
                Deconnexion();
            }
            catch (MySqlException)
            {
                return false;
            }
            return nbLignes > 0;
        }

        /// <summary>
        /// Supprimer tous les thèmes associés à une question
        /// </summary>
        public bool SupprimerThemesDeLaQuestion(int idQuestion)
        {
            int nbLignes = 0;
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "DELETE FROM question_theme WHERE idQuestion = @idQuestion;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                nbLignes = laCommande.ExecuteNonQuery();
                Deconnexion();
            }
            catch (MySqlException)
            {
                return false;
            }
            return nbLignes > 0;
        }

        #endregion

        #region Requêtes LID

        /// <summary>
        /// Récupérer tous les idThème associés à une question
        /// </summary>
        public List<int> GetIdThemesByQuestion(int idQuestion)
        {
            var liste = new List<int>();
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT idTheme FROM question_theme WHERE idQuestion = @idQuestion;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                using var reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(reader.GetInt32(0));
            }
            catch (MySqlException) { }
            finally { Deconnexion(); }
            return liste;
        }

        /// <summary>
        /// Récupérer toutes les questions associées à un thème
        /// </summary>
        public List<int> GetIdQuestionsByTheme(int idTheme)
        {
            var liste = new List<int>();
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT idQuestion FROM question_theme WHERE idTheme = @idTheme;";
                laCommande.Parameters.AddWithValue("@idTheme", idTheme);
                using var reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(reader.GetInt32(0));
            }
            catch (MySqlException) { }
            finally { Deconnexion(); }
            return liste;
        }

        #endregion
    }
}