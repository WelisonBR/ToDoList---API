using System.ComponentModel.DataAnnotations;

namespace ToDoList.DTOs
{
    public class TarefaRequestDto
    {
        [Required]
        public string Nome { get; set; } = "";
        public bool Feito { get; set; }
    }
}
