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
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
            finally { Deconnexion(); }
        }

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
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { Deconnexion(); }
            return nbLignes > 0;
        }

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
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { Deconnexion(); }
            return nbLignes > 0;
        }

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

        public int GetIdBonneReponse(int idQuestion)
        {
            try
            {
                Connexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT idReponse FROM reponse_question WHERE idQuestion = @idQuestion AND bonneReponse = 1;";
                laCommande.Parameters.AddWithValue("@idQuestion", idQuestion);
                MySqlDataReader reader = laCommande.ExecuteReader();
                if (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    reader.Close();
                    return id;
                }
                reader.Close();
            }
            catch (MySqlException) { }
            finally { Deconnexion(); }
            return -1;
        }

        #endregion
    }
}