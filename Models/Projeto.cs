using System.ComponentModel.DataAnnotations;

namespace HomePageMVC.Models
{
    public class Projeto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(80, ErrorMessage = "O título não pode ter mais de 80 caracteres.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [StringLength(250, ErrorMessage = "A descrição não pode ter mais de 250 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "A tecnologia é obrigatória.")]
        [StringLength(50, ErrorMessage = "A tecnologia não pode ter mais de 50 caracteres.")]
        public string Tecnologia { get; set; } = string.Empty;
    }
}