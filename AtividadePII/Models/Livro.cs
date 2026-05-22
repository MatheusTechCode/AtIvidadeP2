using System.ComponentModel.DataAnnotations;

namespace AtividadePII.Models
{
    public class Livro : Base
    {
        [Display(Name = "Título")]
        public string? Titulo { get; set; }

        [Display(Name = "Autor")]
        public string? Autor { get; set; }

        [Display(Name = "Preço")]
        public decimal Preco { get; set; }

        [Display(Name = "Quantidade em estoque")]
        public int QuantidadeEstoque { get; set; }
    }
}
