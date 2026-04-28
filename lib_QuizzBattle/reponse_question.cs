namespace lib_QuizzBattle
{
    /// <summary>
    /// Classe représentant la table de liaison response_question
    /// (associe une réponse à une question en indiquant si elle est correcte)
    /// </summary>
    public class response_question
    {
        #region Propriétés
        private int idQuestion;
        private int idReponse;
        private bool bonneReponse;
        #endregion

        #region Property
        public int IdQuestion
        {
            get { return idQuestion; }
            set { idQuestion = value; }
        }

        public int IdReponse
        {
            get { return idReponse; }
            set { idReponse = value; }
        }

        public bool BonneReponse
        {
            get { return bonneReponse; }
            set { bonneReponse = value; }
        }
        #endregion

        #region Constructeurs

        /// <summary>
        /// Constructeur par défaut
        /// </summary>
        public response_question()
        {
            idQuestion = 0;
            idReponse = 0;
            bonneReponse = false;
        }

        /// <summary>
        /// Constructeur avec paramètres
        /// </summary>
        /// <param name="idQuestion">Identifiant de la question</param>
        /// <param name="idReponse">Identifiant de la réponse</param>
        /// <param name="bonneReponse">Vrai si c'est la bonne réponse</param>
        public response_question(int idQuestion, int idReponse, bool bonneReponse)
        {
            this.idQuestion = idQuestion;
            this.idReponse = idReponse;
            this.bonneReponse = bonneReponse;
        }

        #endregion

        #region Méthodes

        /// <summary>
        /// Retourne une représentation textuelle de l'objet
        /// </summary>
        public override string ToString()
        {
            return $"Question n°{idQuestion} | Réponse n°{idReponse} | " +
                   $"Bonne réponse : {(bonneReponse ? "Oui" : "Non")}";
        }

        /// <summary>
        /// Vérifie l'égalité entre deux response_question
        /// </summary>
        public override bool Equals(object obj)
        {
            if (obj is response_question autre)
                return idQuestion == autre.idQuestion && idReponse == autre.idReponse;
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(idQuestion, idReponse);

        #endregion
    }
}