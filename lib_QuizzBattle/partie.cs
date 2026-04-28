using System;

namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe représentant une partie de QuizzBattle
    /// </summary>
    public class partie
    {
        #region Attributs
        private int id;
        private int idJoueur1;
        private int idJoueur2;
        private DateTime date;
        private int vainqueur;
        #endregion

        #region Constructeurs

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public partie()
        {
            id = 0;
            idJoueur1 = 0;
            idJoueur2 = 0;
            date = DateTime.Now;
            vainqueur = 0;
        }

        /// <summary>
        /// Constructeur avec paramètres
        /// </summary>
        /// <param name="id">Identifiant de la partie</param>
        /// <param name="idJoueur1">Identifiant du joueur 1</param>
        /// <param name="idJoueur2">Identifiant du joueur 2</param>
        /// <param name="date">Date et heure de la partie</param>
        /// <param name="vainqueur">Identifiant du vainqueur</param>
        public partie(int id, int idJoueur1, int idJoueur2, DateTime date, int vainqueur)
        {
            this.id = id;
            this.idJoueur1 = idJoueur1;
            this.idJoueur2 = idJoueur2;
            this.date = date;
            this.vainqueur = vainqueur;
        }

        #endregion

        #region Propriétés

        /// <summary>
        /// Obtient l'identifiant de la partie
        /// </summary>
        public int Id
        {
            get { return id; }
        }

        /// <summary>
        /// Obtient ou modifie l'identifiant du joueur 1
        /// </summary>
        public int IdJoueur1
        {
            get { return idJoueur1; }
            set { idJoueur1 = value; }
        }

        /// <summary>
        /// Obtient ou modifie l'identifiant du joueur 2
        /// </summary>
        public int IdJoueur2
        {
            get { return idJoueur2; }
            set { idJoueur2 = value; }
        }

        /// <summary>
        /// Obtient ou modifie la date de la partie
        /// </summary>
        public DateTime Date
        {
            get { return date; }
            set { date = value; }
        }

        /// <summary>
        /// Obtient ou modifie l'identifiant du vainqueur
        /// </summary>
        public int Vainqueur
        {
            get { return vainqueur; }
            set { vainqueur = value; }
        }

        #endregion

        #region Méthodes

        /// <summary>
        /// Retourne une représentation textuelle de la partie
        /// </summary>
        public override string ToString()
        {
            return $"Partie n°{id} | Joueur1 : {idJoueur1} vs Joueur2 : {idJoueur2} " +
                   $"| Date : {date:dd/MM/yyyy HH:mm} | Vainqueur : {vainqueur}";
        }

        /// <summary>
        /// Vérifie l'égalité entre deux parties
        /// </summary>
        public override bool Equals(object obj)
        {
            if (obj is partie autre)
                return id == autre.id;
            return false;
        }

        public override int GetHashCode() => id.GetHashCode();

        #endregion
    }
}