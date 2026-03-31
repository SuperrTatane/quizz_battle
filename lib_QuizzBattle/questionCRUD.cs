using MySql.Data.MySqlClient;


namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les accès à le base de données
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

        /// <summary>
        /// Connexion avec la base
        /// </summary>
        /// <returns>vrai si connexion ok faux sinon</returns>
        private bool QuestionConnexion()
        {
            return (laConnexion.OuvrirConnexion());
        }

        /// <summary>
        /// Déconnexion avec la base
        /// </summary>
        /// <returns>vrai si déconnexion ok faux sinon</returns>
        private bool QuestionDeconnexion()
        {
            return (laConnexion.FermerConnexion());
        }
        #endregion

        #region Requêtes LMD (Manipulation de Données)

        /// <summary>
        /// Ajouter une question dans la base
        /// </summary>
        /// <param name="unAlbum">question à ajouter</param>
        /// <param name="resultat"> vrai si ajout effectué, faux sinon</param>
        /// <param name="codeErreur">code erreur Mysql</param>
        public void AjouterQuestion(question uneQuestion, out bool resultat, out int codeErreur)
        {
            resultat = true;
            codeErreur = 0;
            int nbLigneAffecter = 0;
            try
            {
                QuestionConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "INSERT INTO question VALUES (@id," +
                                         "@libelle, @niveauDifficulte, @duree);";
                laCommande.Parameters.AddWithValue("@id", uneQuestion.Id);
                laCommande.Parameters.AddWithValue("@libelle", uneQuestion.Libelle);
                laCommande.Parameters.AddWithValue("@niveauDifficulte", uneQuestion.NiveauDifficulte);
                laCommande.Parameters.AddWithValue("@duree", uneQuestion.Duree);

                nbLigneAffecter = laCommande.ExecuteNonQuery();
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
        /// </summary>
        /// <param name="uneQuestion">album à supprimer</param>
        /// <returns>true si suppression ok false sinon</returns>
        public bool SupprimerAlbum(question uneQuestion)
        {
            bool rep = true;
            int nbLigneAffecter = 0;
            try
            {
                QuestionConnexion();
                laCommande = laConnexion.getLaConnexion().CreateCommand();
                laCommande.CommandText = "DELETE FROM question WHERE QuestionID =  @id ;";
                laCommande.Parameters.AddWithValue("@id", uneQuestion.Id);
                nbLigneAffecter = laCommande.ExecuteNonQuery();
                QuestionDeconnexion();
            }
            catch (MySqlException)
            {
                rep = false;
            }
            if (nbLigneAffecter == 0)
            {
                rep = false;
            }
            return rep;
        }
        #endregion
    }
}