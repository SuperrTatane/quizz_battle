using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;

namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les accès à la base de données
    /// concernant les parties
    /// </summary>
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

        /// <summary>
        /// Ajouter une partie dans la base
        /// </summary>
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
                laCommande.Parameters.AddWithValue("@vainqueur", unePartie.Vainqueur); // CORRECTION : IdVainqueur → Vainqueur
                laCommande.ExecuteNonQuery();
                PartieDeconnexion();
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
        }

        /// <summary>
        /// Supprimer une partie dans la base
        /// </summary>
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
                PartieDeconnexion();
            }
            catch (MySqlException)
            {
                return false;
            }
            return nbLignes > 0;
        }

        /// <summary>
        /// Enregistrer le vainqueur d'une partie (mise à jour après la fin du jeu)
        /// </summary>
        public bool EnregistrerVainqueur(int idPartie, int vainqueur)
        {
            int nbLignes = 0;
            try
            {
                PartieConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "UPDATE partie SET vainqueur = @vainqueur WHERE idPartie = @idPartie;";
                laCommande.Parameters.AddWithValue("@vainqueur", vainqueur);
                laCommande.Parameters.AddWithValue("@idPartie", idPartie);
                nbLignes = laCommande.ExecuteNonQuery();
                PartieDeconnexion();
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
        /// Récupérer une partie par son identifiant
        /// </summary>
        public partie GetPartie(int id)
        {
            try
            {
                PartieConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM partie WHERE idPartie = @id;";
                laCommande.Parameters.AddWithValue("@id", id);
                using var reader = laCommande.ExecuteReader();
                if (reader.Read())
                    return new partie(
                        reader.GetInt32(0),
                        reader.GetInt32(1),
                        reader.GetInt32(2),
                        reader.GetDateTime(3),
                        reader.GetInt32(4)
                    );
            }
            catch (MySqlException) { }
            finally { PartieDeconnexion(); }
            return null;
        }

        /// <summary>
        /// Récupérer toutes les parties d'un joueur (en tant que joueur 1 ou joueur 2)
        /// </summary>
        public List<partie> GetPartiesByJoueur(int idJoueur)
        {
            var liste = new List<partie>();
            try
            {
                PartieConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT * FROM partie WHERE idJoueur1 = @id OR idJoueur2 = @id ORDER BY date DESC;";
                laCommande.Parameters.AddWithValue("@id", idJoueur);
                using var reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new partie(
                        reader.GetInt32(0),
                        reader.GetInt32(1),
                        reader.GetInt32(2),
                        reader.GetDateTime(3),
                        reader.GetInt32(4)
                    ));
            }
            catch (MySqlException) { }
            finally { PartieDeconnexion(); }
            return liste;
        }

        /// <summary>
        /// Récupérer toutes les parties
        /// </summary>
        public List<partie> GetAllParties()
        {
            var liste = new List<partie>();
            try
            {
                PartieConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM partie ORDER BY date DESC;";
                using var reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new partie(
                        reader.GetInt32(0),
                        reader.GetInt32(1),
                        reader.GetInt32(2),
                        reader.GetDateTime(3),
                        reader.GetInt32(4)
                    ));
            }
            catch (MySqlException) { }
            finally { PartieDeconnexion(); }
            return liste;
        }

        /// <summary>
        /// Récupérer les parties gagnées par un joueur
        /// </summary>
        public List<partie> GetPartiesGagnees(int idJoueur)
        {
            var liste = new List<partie>();
            try
            {
                PartieConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "SELECT * FROM partie WHERE vainqueur = @id ORDER BY date DESC;";
                laCommande.Parameters.AddWithValue("@id", idJoueur);
                using var reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new partie(
                        reader.GetInt32(0),
                        reader.GetInt32(1),
                        reader.GetInt32(2),
                        reader.GetDateTime(3),
                        reader.GetInt32(4)
                    ));
            }
            catch (MySqlException) { }
            finally { PartieDeconnexion(); }
            return liste;
        }

        #endregion
    }
}