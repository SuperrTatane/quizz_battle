using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace lib_QuizzBattle
{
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
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
            finally { ReponseDeconnexion(); }
        }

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
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { ReponseDeconnexion(); }
            return nbLignes > 0;
        }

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
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { ReponseDeconnexion(); }
            return nbLignes > 0;
        }

        #endregion

        #region Requêtes LID

        public List<reponse> GetReponsesByQuestion(int idQuestion)
        {
            List<reponse> liste = new List<reponse>();
            try
            {
                ReponseConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT r.idReponse, r.libelle FROM reponse r " +
                    "INNER JOIN reponse_question rq ON r.idReponse = rq.idReponse " +
                    "WHERE rq.idQuestion = @idQuestion;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                MySqlDataReader reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new reponse(reader.GetInt32(0), reader.GetString(1)));
                reader.Close();
            }
            catch (MySqlException) { }
            finally { ReponseDeconnexion(); }
            return liste;
        }

        #endregion
    }
}