using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClubesDeportivos.Models;

[Table("miembros")]
public class Miembro
{
    [Key]
    [Column("miembro_id")]
    public int MiembroId { get; set; }

    [Column("nombre")]
    [Required(ErrorMessage = "Escribe el nombre del miembro.")]
    [StringLength(80, ErrorMessage = "El nombre admite hasta 80 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Column("apellido")]
    [Required(ErrorMessage = "Escribe el apellido.")]
    [StringLength(80, ErrorMessage = "El apellido admite hasta 80 caracteres.")]
    public string Apellido { get; set; } = string.Empty;

    [Column("email")]
    [Display(Name = "Correo electrónico")]
    [Required(ErrorMessage = "Escribe el correo electrónico.")]
    [EmailAddress(ErrorMessage = "Escribe un correo electrónico válido.")]
    [StringLength(254, ErrorMessage = "El correo admite hasta 254 caracteres.")]
    public string Email { get; set; } = string.Empty;

    [Column("telefono")]
    [Display(Name = "Teléfono")]
    [DataType(DataType.PhoneNumber)]
    [Required(ErrorMessage = "Escribe el teléfono.")]
    [StringLength(30, ErrorMessage = "El teléfono admite hasta 30 caracteres.")]
    public string Telefono { get; set; } = string.Empty;

    [Column("club_id")]
    [Display(Name = "Club")]
    [Required(ErrorMessage = "Selecciona un club.")]
    public int? ClubId { get; set; }

    public Club? Club { get; set; }
}
