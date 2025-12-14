using System.ComponentModel.DataAnnotations;
using TODOS.Enums;

namespace TODOS.Models
{
    public class Todo
    {

        

        public string Libelle { get; set; }
        public String Description { get; set; }

        public DateTime DateLimite { get; set; }
       
        public State Status { get; set; }

    }
}
