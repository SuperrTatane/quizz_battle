using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace lib_QuizzBattle
{
    public class ThemeCRUD
    {
        private ConnexionBattleQuizz laConnexion;
        private MySqlCommand laCommande;

        public ThemeCRUD(string infoConnexion)
        {
            laConnexion = new ConnexionBattleQuizz(infoConnexion);
        }

        #region Gestion de la Connexion
        private bool ThemeConnexion() => laConnexion.OuvrirConnexion();
        private bool ThemeDeconnexion() => laConnexion.FermerConnexion();
        #endregion

        #region Requêtes LMD

        public void AjouterTheme(theme unTheme, out bool resultat, out int codeErreur)
        {
            resultat = true;
            codeErreur = 0;
            try
            {
                ThemeConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "INSERT INTO theme VALUES (@id, @libelle);";
                laCommande.Parameters.AddWithValue("@id", unTheme.Id);
                laCommande.Parameters.AddWithValue("@libelle", unTheme.Libelle);
                laCommande.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
            finally { ThemeDeconnexion(); }
        }

        public bool SupprimerTheme(theme unTheme)
        {
            int nbLignes = 0;
            try
            {
                ThemeConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "DELETE FROM theme WHERE idTheme = @id;";
                laCommande.Parameters.AddWithValue("@id", unTheme.Id);
                nbLignes = laCommande.ExecuteNonQuery();
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { ThemeDeconnexion(); }
            return nbLignes > 0;
        }

        public bool ModifierTheme(theme unTheme)
        {
            int nbLignes = 0;
            try
            {
                ThemeConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "UPDATE theme SET libelle = @libelle WHERE idTheme = @id;";
                laCommande.Parameters.AddWithValue("@libelle", unTheme.Libelle);
                laCommande.Parameters.AddWithValue("@id", unTheme.Id);
                nbLignes = laCommande.ExecuteNonQuery();
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { ThemeDeconnexion(); }
            return nbLignes > 0;
        }

        #endregion

        #region Requêtes LID

        public theme GetTheme(int id)
        {
            try
            {
                ThemeConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM theme WHERE idTheme = @id;";
                laCommande.Parameters.AddWithValue("@id", id);
                MySqlDataReader reader = laCommande.ExecuteReader();
                if (reader.Read())
                {
                    theme t = new theme(reader.GetInt32(0), reader.GetString(1));
                    reader.Close();
                    return t;
                }
                reader.Close();
            }
            catch (MySqlException) { }
            finally { ThemeDeconnexion(); }
            return null;
        }

        public List<theme> GetAllThemes()
        {
            List<theme> liste = new List<theme>();
            try
            {
                ThemeConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM theme;";
                MySqlDataReader reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new theme(reader.GetInt32(0), reader.GetString(1)));
                reader.Close();
            }
            catch (MySqlException) { }
            finally { ThemeDeconnexion(); }
            return liste;
        }

        public List<theme> GetThemesByQuestion(int idQuestion)
        {
            List<theme> liste = new List<theme>();
            try
            {
                ThemeConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT t.idTheme, t.libelle FROM theme t " +
                    "INNER JOIN question_theme qt ON t.idTheme = qt.idTheme " +
                    "WHERE qt.idQuestion = @idQuestion;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                MySqlDataReader reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new theme(reader.GetInt32(0), reader.GetString(1)));
                reader.Close();
            }
            catch (MySqlException) { }
            finally { ThemeDeconnexion(); }
            return liste;
        }

        #endregion
    }
}