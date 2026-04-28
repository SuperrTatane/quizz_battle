using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les accès à la base de données
    /// concernant les réponses
    /// </summary>
    public class ReponseCRUD
    {
        private ConnexionBattleQuizz laConnexion;
        private MySqlCommand laCommande;

        public ReponseCRUD(string infoConnexion)
        {
            laConnexion = new ConnexionBattleQuizz(infoConnexion);
        }

        #region Gestion de la Connexion
        private bool ReponseConnexion() => laConnexion.OuvrirConnexion();
        private bool ReponseDeconnexion() => laConnexion.FermerConnexion();
        #endregion

        #region Requêtes LMD

        /// <summary>
        /// Ajouter une réponse dans la base
        /// </summary>
        public void AjouterReponse(reponse uneReponse, out bool resultat, out int codeErreur)
        {
            resultat = true;
            codeErreur = 0;
            try
            {
                ReponseConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "INSERT INTO reponse VALUES (@id, @libelle);";
                laCommande.Parameters.AddWithValue("@id", uneReponse.Id);
                laCommande.Parameters.AddWithValue("@libelle", uneReponse.Libelle);
                laCommande.ExecuteNonQuery();
                ReponseDeconnexion();
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
        }

        /// <summary>
        /// Supprimer une réponse dans la base
        /// </summary>
        public bool SupprimerReponse(reponse uneReponse)
        {
            int nbLignes = 0;
            try
            {
                ReponseConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "DELETE FROM reponse WHERE idReponse = @id;";
                laCommande.Parameters.AddWithValue("@id", uneReponse.Id);
                nbLignes = laCommande.ExecuteNonQuery();
                ReponseDeconnexion();
            }
            catch (MySqlException)
            {
                return false;
            }
            return nbLignes > 0;
        }

        /// <summary>
        /// Modifier une réponse existante
        /// </summary>
        public bool ModifierReponse(reponse uneReponse)
        {
            int nbLignes = 0;
            try
            {
                ReponseConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "UPDATE reponse SET libelle = @libelle WHERE idReponse = @id;";
                laCommande.Parameters.AddWithValue("@libelle", uneReponse.Libelle);
                laCommande.Parameters.AddWithValue("@id", uneReponse.Id);
                nbLignes = laCommande.ExecuteNonQuery();
                ReponseDeconnexion();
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
        /// Récupérer une réponse par son identifiant
        /// </summary>
        public reponse GetReponse(int id)
        {
            try
            {
                ReponseConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM reponse WHERE idReponse = @id;";
                laCommande.Parameters.AddWithValue("@id", id);
                using var reader = laCommande.ExecuteReader();
                if (reader.Read())
                    return new reponse(reader.GetInt32(0), reader.GetString(1));
            }
            catch (MySqlException) { }
            finally { ReponseDeconnexion(); }
            return null;
        }

        /// <summary>
        /// Récupérer toutes les réponses d'une question
        /// </summary>
        public List<reponse> GetReponsesByQuestion(int idQuestion)
        {
            var liste = new List<reponse>();
            try
            {
                ReponseConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT r.idReponse, r.libelle FROM reponse r " +
                    "INNER JOIN response_question rq ON r.idReponse = rq.idReponse " +
                    "WHERE rq.idQuestion = @idQuestion;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                using var reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new reponse(reader.GetInt32(0), reader.GetString(1)));
            }
            catch (MySqlException) { }
            finally { ReponseDeconnexion(); }
            return liste;
        }

        /// <summary>
        /// Récupérer toutes les réponses
        /// </summary>
        public List<reponse> GetAllReponses()
        {
            var liste = new List<reponse>();
            try
            {
                ReponseConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM reponse;";
                using var reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new reponse(reader.GetInt32(0), reader.GetString(1)));
            }
            catch (MySqlException) { }
            finally { ReponseDeconnexion(); }
            return liste;
        }

        #endregion
    }
}