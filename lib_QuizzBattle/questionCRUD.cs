using MySql.Data.MySqlClient;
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

        /// <summary>
        /// Création de la connexion avec la base
        /// </summary>
        public QuestionCRUD(string infoConnexion)
        {
            laConnexion = new ConnexionBattleQuizz(infoConnexion);
        }

        #region Gestion de la Connexion

        private bool QuestionConnexion() => laConnexion.OuvrirConnexion();

        private bool QuestionDeconnexion() => laConnexion.FermerConnexion();

        #endregion

        #region Requêtes LMD (Manipulation de Données)

        /// <summary>
        /// Ajouter une question dans la base
        /// </summary>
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
                laCommande.Parameters.AddWithValue("@duree", uneQuestion.Duree);
                laCommande.ExecuteNonQuery();
                QuestionDeconnexion();
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
        }

        /// <summary>
        /// Supprimer une question dans la base de données
        /// CORRECTIONS : nom de méthode (SupprimerAlbum → SupprimerQuestion)
        ///               et nom de colonne (QuestionID → idQuestion)
        /// </summary>
        public bool SupprimerQuestion(question uneQuestion)
        {
            int nbLignes = 0; // CORRECTION : déclaré avant le try pour être accessible après
            try
            {
                QuestionConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "DELETE FROM question WHERE idQuestion = @id;"; // CORRECTION : idQuestion
                laCommande.Parameters.AddWithValue("@id", uneQuestion.Id);
                nbLignes = laCommande.ExecuteNonQuery();
                QuestionDeconnexion();
            }
            catch (MySqlException)
            {
                return false;
            }
            return nbLignes > 0;
        }

        /// <summary>
        /// Modifier une question existante dans la base
        /// </summary>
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
                laCommande.Parameters.AddWithValue("@duree", uneQuestion.Duree);
                laCommande.Parameters.AddWithValue("@id", uneQuestion.Id);
                nbLignes = laCommande.ExecuteNonQuery();
                QuestionDeconnexion();
            }
            catch (MySqlException)
            {
                return false;
            }
            return nbLignes > 0;
        }

        #endregion

        #region Requêtes LID (Interrogation de Données)

        /// <summary>
        /// Récupérer une question par son identifiant
        /// </summary>
        public question GetQuestion(int id)
        {
            try
            {
                QuestionConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM question WHERE idQuestion = @id;";
                laCommande.Parameters.AddWithValue("@id", id);
                using var reader = laCommande.ExecuteReader();
                if (reader.Read())
                {
                    return new question(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        TimeOnly.FromTimeSpan(reader.GetTimeSpan(3))
                    );
                }
            }
            catch (MySqlException) { }
            finally { QuestionDeconnexion(); }
            return null;
        }

        /// <summary>
        /// Récupérer toutes les questions de la base
        /// </summary>
        public List<question> GetAllQuestions()
        {
            var liste = new List<question>();
            try
            {
                QuestionConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM question;";
                using var reader = laCommande.ExecuteReader();
                while (reader.Read())
                {
                    liste.Add(new question(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetString(2),
                        TimeOnly.FromTimeSpan(reader.GetTimeSpan(3))
                    ));
                }
            }
            catch (MySqlException) { }
            finally { QuestionDeconnexion(); }
            return liste;
        }

        #endregion
    }
}