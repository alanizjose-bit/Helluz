using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Helluz.Dto;

namespace Helluz.Models
{
    public class Sucursal
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdSucursal { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(30, ErrorMessage = "El nombre no puede tener más de 30 caracteres.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s'-]+$", ErrorMessage = "El nombre solo puede contener letras y espacios.")]
        public string? Nombre { get; set; }
        [Required]
        public Departamentos Departamento { get; set; }
        [Required]
        public string Direccion { get; set; }
        [Required]
        public string IpRed { get; set; }
        [Required]
        public string Mascara { get; set; }

        public ICollection<Horario> Horarios { get; set; } = new List<Horario>();
        public ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();

    }
}
