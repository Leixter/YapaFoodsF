using System.ComponentModel.DataAnnotations;

namespace YapaFoodsF.Models
{
    public class Usuario
    {
        [Key]
        public int UsuarioID { get; set; }

        [Required]
        public string Nombre { get; set; } = null!;

        [Required, EmailAddress]
        public string Email { get; set; } = null!;

        // Cambiamos 'Password' por 'PasswordHash' para que coincida con SQL
        [Required]
        public string PasswordHash { get; set; } = null!;

        // Cambiamos 'Rol' (string) por 'RolID' (int) para que coincida con SQL
        public int RolID { get; set; }
    }
}