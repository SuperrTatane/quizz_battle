using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les accès à la base de données
    /// concernant les joueurs
    /// </summary>
    public class JoueurCRUD
    {
        private ConnexionBattleQuizz laConnexion;
        private MySqlCommand laCommande;

        public JoueurCRUD(string infoConnexion)
        {
            laConnexion = new ConnexionBattleQuizz(infoConnexion);
        }

        #region Gestion de la Connexion
        private bool JoueurConnexion() => laConnexion.OuvrirConnexion();
        private bool JoueurDeconnexion() => laConnexion.FermerConnexion();
        #endregion

        #region Requêtes LMD

        /// <summary>
        /// Ajouter un joueur dans la base
        /// </summary>
        public void AjouterJoueur(joueur unJoueur, out bool resultat, out int codeErreur)
        {
            resultat = true;
            codeErreur = 0;
            try
            {
                JoueurConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "INSERT INTO joueur VALUES (@id, @pseudo, @nbVictoires, @nbPartiesJouees);";
                laCommande.Parameters.AddWithValue("@id", unJoueur.Id);
                laCommande.Parameters.AddWithValue("@pseudo", unJoueur.Pseudo);
                laCommande.Parameters.AddWithValue("@nbVictoires", unJoueur.NbVictoires);
                laCommande.Parameters.AddWithValue("@nbPartiesJouees", unJoueur.NbPartiesJouees);
                laCommande.ExecuteNonQuery();
            }
            catch (MySqlException ex)
            {
                resultat = false;
                codeErreur = ex.Number;
            }
            finally { JoueurDeconnexion(); }
        }

        /// <summary>
        /// Supprimer un joueur dans la base
        /// </summary>
        public bool SupprimerJoueur(joueur unJoueur)
        {
            int nbLignes = 0;
            try
            {
                JoueurConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "DELETE FROM joueur WHERE idJoueur = @id;";
                laCommande.Parameters.AddWithValue("@id", unJoueur.Id);
                nbLignes = laCommande.ExecuteNonQuery();
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { JoueurDeconnexion(); }
            return nbLignes > 0;
        }

        /// <summary>
        /// Modifier un joueur existant
        /// </summary>
        public bool ModifierJoueur(joueur unJoueur)
        {
            int nbLignes = 0;
            try
            {
                JoueurConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "UPDATE joueur SET pseudo = @pseudo, nbVictoires = @nbVictoires, " +
                    "nbPartiesJouees = @nbPartiesJouees WHERE idJoueur = @id;";
                laCommande.Parameters.AddWithValue("@pseudo", unJoueur.Pseudo);
                laCommande.Parameters.AddWithValue("@nbVictoires", unJoueur.NbVictoires);
                laCommande.Parameters.AddWithValue("@nbPartiesJouees", unJoueur.NbPartiesJouees);
                laCommande.Parameters.AddWithValue("@id", unJoueur.Id);
                nbLignes = laCommande.ExecuteNonQuery();
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { JoueurDeconnexion(); }
            return nbLignes > 0;
        }

        /// <summary>
        /// Incrémenter le nombre de victoires et de parties jouées après une partie
        /// </summary>
        public bool EnregistrerVictoire(int idJoueur)
        {
            int nbLignes = 0;
            try
            {
                JoueurConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "UPDATE joueur SET nbVictoires = nbVictoires + 1, " +
                    "nbPartiesJouees = nbPartiesJouees + 1 WHERE idJoueur = @id;";
                laCommande.Parameters.AddWithValue("@id", idJoueur);
                nbLignes = laCommande.ExecuteNonQuery();
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { JoueurDeconnexion(); }
            return nbLignes > 0;
        }

        /// <summary>
        /// Incrémenter uniquement le nombre de parties jouées (défaite)
        /// </summary>
        public bool EnregistrerDefaite(int idJoueur)
        {
            int nbLignes = 0;
            try
            {
                JoueurConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText =
                    "UPDATE joueur SET nbPartiesJouees = nbPartiesJouees + 1 WHERE idJoueur = @id;";
                laCommande.Parameters.AddWithValue("@id", idJoueur);
                nbLignes = laCommande.ExecuteNonQuery();
            }
            catch (MySqlException)
            {
                return false;
            }
            finally { JoueurDeconnexion(); }
            return nbLignes > 0;
        }

        #endregion

        #region Requêtes LID

        /// <summary>
        /// Récupérer un joueur par son identifiant
        /// </summary>
        public joueur GetJoueur(int id)
        {
            try
            {
                JoueurConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM joueur WHERE idJoueur = @id;";
                laCommande.Parameters.AddWithValue("@id", id);
                MySqlDataReader reader = laCommande.ExecuteReader();
                if (reader.Read())
                    return new joueur(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetInt16(2),
                        reader.GetInt16(3)
                    );
            }
            catch (MySqlException) { }
            finally { JoueurDeconnexion(); }
            return null;
        }

        /// <summary>
        /// Récupérer un joueur par son pseudo
        /// </summary>
        public joueur GetJoueurByPseudo(string pseudo)
        {
            try
            {
                JoueurConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM joueur WHERE pseudo = @pseudo;";
                laCommande.Parameters.AddWithValue("@pseudo", pseudo);
                MySqlDataReader reader = laCommande.ExecuteReader();
                if (reader.Read())
                    return new joueur(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetInt16(2),
                        reader.GetInt16(3)
                    );
            }
            catch (MySqlException) { }
            finally { JoueurDeconnexion(); }
            return null;
        }

        /// <summary>
        /// Récupérer tous les joueurs
        /// </summary>
        public List<joueur> GetAllJoueurs()
        {
            List<joueur> liste = new List<joueur>();
            try
            {
                JoueurConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM joueur;";
                MySqlDataReader reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new joueur(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetInt16(2),
                        reader.GetInt16(3)
                    ));
            }
            catch (MySqlException) { }
            finally { JoueurDeconnexion(); }
            return liste;
        }

        /// <summary>
        /// Récupérer le classement des joueurs par nombre de victoires
        /// </summary>
        public List<joueur> GetClassement()
        {
            List<joueur> liste = new List<joueur>();
            try
            {
                JoueurConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "SELECT * FROM joueur ORDER BY nbVictoires DESC;";
                MySqlDataReader reader = laCommande.ExecuteReader();
                while (reader.Read())
                    liste.Add(new joueur(
                        reader.GetInt32(0),
                        reader.GetString(1),
                        reader.GetInt16(2),
                        reader.GetInt16(3)
                    ));
            }
            catch (MySqlException) { }
            finally { JoueurDeconnexion(); }
            return liste;
        }

        #endregion
    }
}