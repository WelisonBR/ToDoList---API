namespace ToDoList.DTOs
{
    public class TarefaResponseDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "";
        public bool Feito { get; set; }
    }
}
