using System;
using System.Collections.Generic;
using System.Text;

namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les parties
    /// </summary>
    public class partie
    {
        #region Propriétés
        private int id;
        private int idJoueur1;
        private int idJoueur2;
        private DateTime date;
        private int vainqueur;
        #endregion

        #region Constructeur
        /// <summary>
        /// Création d'une partie
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="idJoueur1">ID du joueur 1</param>
        /// <param name="idJoueur2">ID du joueur 2</param>
        /// <param name="date">Date & Horaire de la Partie</param>
        /// <param name="vainqueur">ID du vainqueur de la partie</param>
        public partie(int id, int idJoueur1, int idJoueur2, DateTime date, int vainqueur)
        {
            this.id = id;
            this.idJoueur1 = idJoueur1;
            this.idJoueur2 = idJoueur2;
            this.date = date;
            this.vainqueur = vainqueur;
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
        /// la valeur de la proprité idJoueur1
        /// </summary>
        public int IdJoueur1
        {
            get { return idJoueur1; }
            set { idJoueur1 = value; }
        }

        /// <summary>
        /// Obtient ou modifie
        /// la valeur de la proprité idJoueur1
        /// </summary>
        public int IdJoueur2
        {
            get { return idJoueur2; }
            set { idJoueur2 = value; }
        }

        /// <summary>
        /// Obtient ou modifie
        /// la valeur de la proprité date
        /// </summary>
        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        /// <summary>
        /// Obtient ou modifie
        /// la valeur de la proprité vainqueur
        /// </summary>
        public int Vainqueur
        {
            get { return vainqueur; }
            set { vainqueur = value; }
        }
        #endregion


    }
}

