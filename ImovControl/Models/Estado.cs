using System.ComponentModel.DataAnnotations;

namespace ImovControl.Models
{
    public class Estado
    {
        [Key]
        [Required]
        [StringLength(2, MinimumLength = 2, ErrorMessage = "deve conter 2 caracteres")]
        public string Sigla { get; set; }

        [Required(ErrorMessage = "é obrigatório")]
        public string Nome { get; set; }
    }
}