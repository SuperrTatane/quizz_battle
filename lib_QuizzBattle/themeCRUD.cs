using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les accès à la base de données
    /// concernant les thèmes
    /// </summary>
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

        /// <summary>
        /// Ajouter un thème dans la base
        /// </summary>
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
                ThemeDeconnexion();
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
        }

        /// <summary>
        /// Supprimer un thème dans la base
        /// </summary>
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
                ThemeDeconnexion();
            }
            catch (MySqlException)
            {
                return false;
            }
            return nbLignes > 0;
        }

        /// <summary>
        /// Modifier un thème existant
        /// </summary>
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
                ThemeDeconnexion();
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
        /// Récupérer un thème par son identifiant
        /// </summary>
        public theme GetTheme(int id)
        {
            try
            {
                ThemeConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM theme WHERE idTheme = @id;";
                laCommande.Parameters.AddWithValue("@id", id);
                using var reader = laCommande.ExecuteReader();
                if (reader.Read())
                    return new theme(reader.GetInt32(0), reader.GetString(1));
            }
            catch (MySqlException) { }
            finally { ThemeDeconnexion(); }
            return null;
        }

        /// <summary>
        /// Récupérer tous les thèmes
        /// </summary>
        public List<theme> GetAllThemes()
        {
            var liste = new List<theme>();
            try
            {
                ThemeConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM theme;";
                using var reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new theme(reader.GetInt32(0), reader.GetString(1)));
            }
            catch (MySqlException) { }
            finally { ThemeDeconnexion(); }
            return liste;
        }

        /// <summary>
        /// Récupérer les thèmes associés à une question
        /// </summary>
        public List<theme> GetThemesByQuestion(int idQuestion)
        {
            var liste = new List<theme>();
            try
            {
                ThemeConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT t.idTheme, t.libelle FROM theme t " +
                    "INNER JOIN question_theme qt ON t.idTheme = qt.idTheme " +
                    "WHERE qt.idQuestion = @idQuestion;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                using var reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new theme(reader.GetInt32(0), reader.GetString(1)));
            }
            catch (MySqlException) { }
            finally { ThemeDeconnexion(); }
            return liste;
        }

        #endregion
    }
}