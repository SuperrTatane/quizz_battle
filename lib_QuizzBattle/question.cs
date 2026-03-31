using System;
using System.Collections.Generic;
using System.Text;

namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les questions
    /// </summary>
    public class question
    {
        #region Propriétés
        private int id;
        private string libelle;
        private string niveauDifficulte;
        private TimeOnly duree;
        #endregion

        #region Constructeur
        /// <summary>
        /// Création d'une question
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="libelle">Libelle</param>
        /// <param name="niveauDifficulte">Niveau de Difficulte</param>
        /// <param name="duree">Duree pour résoudre la question</param>
        public question(int id, String libelle, String niveauDifficulte, TimeOnly duree)
        {
            this.id = id;
            this.libelle = libelle;
            this.niveauDifficulte = niveauDifficulte;
            this.duree = duree;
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

        /// <summary>
        /// Obtient ou modifie
        /// la valeur de la proprité niveauDifficulte
        /// </summary>
        public string NiveauDifficulte
        {
            get { return niveauDifficulte; }
            set { niveauDifficulte = value; }
        }

        /// <summary>
        /// Obtient ou modifie
        /// la valeur de la proprité duree
        /// </summary>
        public TimeOnly Duree
        {
            get { return duree; }
            set { duree = value; }
        }

        #endregion


    }
}
