using System;
using System.Collections.Generic;
using System.Text;

namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les réponses
    /// </summary>
    public class reponse
    {
        #region Propriétés
        private int id;
        private string libelle;
        #endregion

        #region Constructeur
        /// <summary>
        /// Création de reponse
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="libelle">Libelle</param>
        public reponse(int id, String libelle)
        {
            this.id = id;
            this.libelle = libelle;
        }

        #endregion

        #region Property

        /// <summary>
        /// Obtient la valeur de la proprité id
        /// </summary>
        public int Id
        {
            get { return id; }
        }

        /// <summary>
        /// Obtient ou modifie
        /// la valeur de la proprité libelle
        /// </summary>
        public string Libelle
        {
            get { return libelle; }
            set { libelle = value; }
        }

        #endregion


    }
}
