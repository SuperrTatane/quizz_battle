namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe permettant de gérer les joueurs
    /// </summary>
    public class joueur
    {
        #region Propriétés
        private int id;
        private string pseudo;
        private int nbVictoires;
        private int nbPartiesJouees;
        #endregion

        #region Constructeur
        /// <summary>
        /// Création d'un joueur
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="pseudo">Pseudo (20 char max)</param>
        /// <param name="nbVictoires">Nombre de Victoire</param>
        /// <param name="nbPartiesJouees">Nombre de Partie Jouees</param>
        public joueur(int id, string pseudo, int nbVictoires, int nbPartiesJouees)
        {
            this.id = id;
            this.pseudo = pseudo;
            this.nbVictoires = nbVictoires;
            this.nbPartiesJouees = nbPartiesJouees;
        }

        public joueur(int id, string pseudo)
        {
            this.id = id;
            this.pseudo = pseudo;
            this.nbVictoires = 0;
            this.nbPartiesJouees = 0;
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
        /// la valeur de la proprité joueur
        /// </summary>
        public string Pseudo
        {
            get { return pseudo; }
            set { pseudo = value; }
        }

        /// <summary>
        /// Obtient ou modifie
        /// la valeur de la proprité nbVictoires
        /// </summary>
        public int NbVictoires
        {
            get { return nbVictoires; }
            set { nbVictoires = value; }
        }

        /// <summary>
        /// Obtient ou modifie
        /// la valeur de la proprité nbPartiesJouees
        /// </summary>
        public int NbPartiesJouees
        {
            get { return nbPartiesJouees; }
            set { nbPartiesJouees = value; }
        }

        #endregion

        #region Méthodes

        public double RatioVictoire
        {
            get
            {
                if (nbPartiesJouees == 0) return 0;
                return (double)nbVictoires / nbPartiesJouees * 100;
            }
        }
        #endregion

    }
}
