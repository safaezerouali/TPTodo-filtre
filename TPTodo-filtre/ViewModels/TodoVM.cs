using System.ComponentModel.DataAnnotations;
using TPTodo_filtre.Enums;

namespace TPTodo_filtre.ViewModels
{
    public class TodoVM
    {
        [Required(ErrorMessage = "libelle est obligatoire")]
        public string libelle { get; set; }
        [Required]
        public string description { get; set; }
        [DataType(DataType.Date)]
        public DateTime datelimite { get; set; }
        [Required]
        public Statut statut { get; set; }
    }
}
