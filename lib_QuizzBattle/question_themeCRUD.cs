using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace lib_QuizzBattle
{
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
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
            finally { Deconnexion(); }
        }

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
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { Deconnexion(); }
            return nbLignes > 0;
        }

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
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { Deconnexion(); }
            return nbLignes > 0;
        }

        #endregion

        #region Requêtes LID

        public List<int> GetIdThemesByQuestion(int idQuestion)
        {
            List<int> liste = new List<int>();
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT idTheme FROM question_theme WHERE idQuestion = @idQuestion;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                MySqlDataReader reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(reader.GetInt32(0));
                reader.Close();
            }
            catch (MySqlException) { }
            finally { Deconnexion(); }
            return liste;
        }

        public List<int> GetIdQuestionsByTheme(int idTheme)
        {
            List<int> liste = new List<int>();
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT idQuestion FROM question_theme WHERE idTheme = @idTheme;";
                laCommande.Parameters.AddWithValue("@idTheme", idTheme);
                MySqlDataReader reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(reader.GetInt32(0));
                reader.Close();
            }
            catch (MySqlException) { }
            finally { Deconnexion(); }
            return liste;
        }

        #endregion
    }
}