using System;
using System.Collections.Generic;
using System.Text;

using MySql.Data.MySqlClient;

namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les alconnexion à la base asterix 
    /// 
    /// </summary>
    public class ConnexionBattleQuizz
    {
        private MySqlConnection laConnection;

        #region Constructeur.s
        /// <summary>
        /// Mise en place de la connexion à la base de données Asterix
        /// </summary>
        /// <param name="infoConnexion"></param>
        public ConnexionBattleQuizz(string infoConnexion)
        {
            laConnection = new MySqlConnection(infoConnexion);
        }
        #endregion

        #region Getter.s

        /// <summary>
        /// Obtenir la connexion en cours
        /// </summary>
        /// <returns></returns>
        public MySqlConnection getLaConnexion()
        {
            return this.laConnection;
        }

        #endregion

        #region Méthode.s

        /// <summary>
        /// Ouverture de la connexion
        /// </summary>
        /// <returns>vrai si connexion possible, faux sinon</returns>
        public bool OuvrirConnexion()
        {
            try
            {
                laConnection.Open();
                return true;
            }
            catch (MySqlException ex)
            {
                return false;
            }
        }

        /// <summary>
        /// Fermeture de la connexion en cours
        /// </summary>
        /// <returns>vrai si fermeture possible, faux sinon</returns>
        public bool FermerConnexion()
        {
            try
            {
                laConnection.Close();
                return true;
            }
            catch (MySqlException ex)
            {
                return false;
            }
        }
        #endregion
    }
}