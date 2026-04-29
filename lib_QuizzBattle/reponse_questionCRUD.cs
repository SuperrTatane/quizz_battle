using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace lib_QuizzBattle
{
    public class ResponseQuestionCRUD
    {
        private ConnexionBattleQuizz laConnexion;
        private MySqlCommand laCommande;

        public ResponseQuestionCRUD(string infoConnexion)
        {
            laConnexion = new ConnexionBattleQuizz(infoConnexion);
        }

        #region Gestion de la Connexion
        private bool Connexion() => laConnexion.OuvrirConnexion();
        private bool Deconnexion() => laConnexion.FermerConnexion();
        #endregion

        #region Requêtes LMD

        /// <summary>
        /// Associer une réponse à une question
        /// </summary>
        public void AjouterResponseQuestion(int idQuestion, int idReponse, bool bonneReponse, out bool resultat, out int codeErreur)
        {
            resultat = true;
            codeErreur = 0;
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "INSERT INTO reponse_question VALUES (@idQuestion, @idReponse, @bonneReponse);";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                laCommande.Parameters.AddWithValue("@idReponse", idReponse);
                laCommande.Parameters.AddWithValue("@bonneReponse", bonneReponse ? 1 : 0);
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
        /// Supprimer l'association entre une question et une réponse
        /// </summary>
        public bool SupprimerResponseQuestion(int idQuestion, int idReponse)
        {
            int nbLignes = 0;
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "DELETE FROM reponse_question WHERE idQuestion = @idQuestion AND idReponse = @idReponse;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                laCommande.Parameters.AddWithValue("@idReponse", idReponse);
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
        /// Supprimer toutes les réponses associées à une question
        /// </summary>
        public bool SupprimerReponsesDeLaQuestion(int idQuestion)
        {
            int nbLignes = 0;
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "DELETE FROM reponse_question WHERE idQuestion = @idQuestion;";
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

        /// <summary>
        /// Modifier le statut bonneReponse d'une association
        /// </summary>
        public bool ModifierBonneReponse(int idQuestion, int idReponse, bool bonneReponse)
        {
            int nbLignes = 0;
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "UPDATE reponse_question SET bonneReponse = @bonneReponse " +
                    "WHERE idQuestion = @idQuestion AND idReponse = @idReponse;";
                laCommande.Parameters.AddWithValue("@bonneReponse", bonneReponse ? 1 : 0);
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                laCommande.Parameters.AddWithValue("@idReponse", idReponse);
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
        /// Récupérer toutes les associations réponse/question d'une question
        /// Retourne une liste de tuples (idQuestion, idReponse, bonneReponse)
        /// </summary>
        public List<(int idQuestion, int idReponse, bool bonneReponse)> GetResponsesByQuestion(int idQuestion)
        {
            var liste = new List<(int, int, bool)>();
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT * FROM reponse_question WHERE idQuestion = @idQuestion;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                using var reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add((reader.GetInt32(0), reader.GetInt32(1), reader.GetBoolean(2)));
            }
            catch (MySqlException) { }
            finally { Deconnexion(); }
            return liste;
        }

        /// <summary>
        /// Récupérer l'id de la bonne réponse d'une question (-1 si non trouvée)
        /// </summary>
        public int GetIdBonneReponse(int idQuestion)
        {
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT idReponse FROM reponse_question WHERE idQuestion = @idQuestion AND bonneReponse = 1;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                using var reader = laCommande.ExecuteReader();
                if (reader.Read())
                    return reader.GetInt32(0);
            }
            catch (MySqlException) { }
            finally { Deconnexion(); }
            return -1;
        }

        #endregion
    }
}