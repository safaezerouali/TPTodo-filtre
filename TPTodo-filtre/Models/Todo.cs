using TPTodo_filtre.Enums;

namespace TPTodo_filtre.Models
{
    public class Todo
    {
        public string libelle { get; set; }
        public string description { get; set; }
        public DateTime datelimite { get; set; }
        public Statut statut { get; set; }
    }
}
