using System.ComponentModel.DataAnnotations;

namespace ToDoList.Models
{
    public class Tarefa
    {
        public int Id { get; set; }

        [Required]
        public string Nome { get; set; } = "";

        public bool Feito { get; set; }
    }
}
