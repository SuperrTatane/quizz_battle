using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace lib_QuizzBattle
{
    public class PartieCRUD
    {
        private ConnexionBattleQuizz laConnexion;
        private MySqlCommand laCommande;

        public PartieCRUD(string infoConnexion)
        {
            laConnexion = new ConnexionBattleQuizz(infoConnexion);
        }

        #region Gestion de la Connexion
        private bool PartieConnexion() => laConnexion.OuvrirConnexion();
        private bool PartieDeconnexion() => laConnexion.FermerConnexion();
        #endregion

        #region Requêtes LMD

        public void AjouterPartie(partie unePartie, out bool resultat, out int codeErreur)
        {
            resultat = true;
            codeErreur = 0;
            try
            {
                PartieConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "INSERT INTO partie VALUES (@id, @idJoueur1, @idJoueur2, @date, @vainqueur);";
                laCommande.Parameters.AddWithValue("@id", unePartie.Id);
                laCommande.Parameters.AddWithValue("@idJoueur1", unePartie.IdJoueur1);
                laCommande.Parameters.AddWithValue("@idJoueur2", unePartie.IdJoueur2);
                laCommande.Parameters.AddWithValue("@date", unePartie.Date);
                laCommande.Parameters.AddWithValue("@vainqueur", unePartie.Vainqueur);
                laCommande.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
            finally { PartieDeconnexion(); }
        }

        public bool SupprimerPartie(partie unePartie)
        {
            int nbLignes = 0;
            try
            {
                PartieConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "DELETE FROM partie WHERE idPartie = @id;";
                laCommande.Parameters.AddWithValue("@id", unePartie.Id);
                nbLignes = laCommande.ExecuteNonQuery();
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { PartieDeconnexion(); }
            return nbLignes > 0;
        }

        #endregion

        #region Requêtes LID

        public partie GetPartie(int id)
        {
            try
            {
                PartieConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM partie WHERE idPartie = @id;";
                laCommande.Parameters.AddWithValue("@id", id);
                MySqlDataReader reader = laCommande.ExecuteReader();
                if (reader.Read())
                {
                    partie p = new partie(
                        reader.GetInt32(0),
                        reader.GetInt32(1),
                        reader.GetInt32(2),
                        reader.GetDateTime(3),
                        reader.GetInt32(4)
                    );
                    reader.Close();
                    return p;
                }
                reader.Close();
            }
            catch (MySqlException) { }
            finally { PartieDeconnexion(); }
            return null;
        }

        public List<partie> GetPartiesByJoueur(int idJoueur)
        {
            List<partie> liste = new List<partie>();
            try
            {
                PartieConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT * FROM partie WHERE idJoueur1 = @id OR idJoueur2 = @id ORDER BY date DESC;";
                laCommande.Parameters.AddWithValue("@id", idJoueur);
                MySqlDataReader reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new partie(
                        reader.GetInt32(0),
                        reader.GetInt32(1),
                        reader.GetInt32(2),
                        reader.GetDateTime(3),
                        reader.GetInt32(4)
                    ));
                reader.Close();
            }
            catch (MySqlException) { }
            finally { PartieDeconnexion(); }
            return liste;
        }

        public List<partie> GetAllParties()
        {
            List<partie> liste = new List<partie>();
            try
            {
                PartieConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM partie ORDER BY date DESC;";
                MySqlDataReader reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new partie(
                        reader.GetInt32(0),
                        reader.GetInt32(1),
                        reader.GetInt32(2),
                        reader.GetDateTime(3),
                        reader.GetInt32(4)
                    ));
                reader.Close();
            }
            catch (MySqlException) { }
            finally { PartieDeconnexion(); }
            return liste;
        }

        public List<partie> GetPartiesGagnees(int idJoueur)
        {
            List<partie> liste = new List<partie>();
            try
            {
                PartieConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT * FROM partie WHERE vainqueur = @id ORDER BY date DESC;";
                laCommande.Parameters.AddWithValue("@id", idJoueur);
                MySqlDataReader reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new partie(
                        reader.GetInt32(0),
                        reader.GetInt32(1),
                        reader.GetInt32(2),
                        reader.GetDateTime(3),
                        reader.GetInt32(4)
                    ));
                reader.Close();
            }
            catch (MySqlException) { }
            finally { PartieDeconnexion(); }
            return liste;
        }

        #endregion
    }
}