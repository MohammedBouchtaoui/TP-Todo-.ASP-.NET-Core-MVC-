using System.ComponentModel.DataAnnotations;
using TODOS.Enums;

namespace TODOS.ViewModel
{
    public class TodosAddVM
    {
        [Required(ErrorMessage = "le libelle est obligatoire")]
        public string Libelle { get; set; }
        [Required]
        public String Description { get; set; }
        [DataType(DataType.Date)]

        public DateTime DateLimite { get; set; }
        [Required]
        public State Status { get; set; }


    }
}
