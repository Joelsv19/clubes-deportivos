using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClubesDeportivos.Models;

[Table("clubes")]
public class Club
{
    [Key]
    [Column("club_id")]
    public int ClubId { get; set; }

    [Column("nombre")]
    [Required(ErrorMessage = "Escribe el nombre del club.")]
    [StringLength(100, ErrorMessage = "El nombre admite hasta 100 caracteres.")]
    public string Nombre { get; set; } = string.Empty;

    [Column("deporte")]
    [Required(ErrorMessage = "Escribe el deporte.")]
    [StringLength(80, ErrorMessage = "El deporte admite hasta 80 caracteres.")]
    public string Deporte { get; set; } = string.Empty;

    [Column("ubicacion")]
    [Display(Name = "Ubicación")]
    [Required(ErrorMessage = "Escribe la ubicación.")]
    [StringLength(150, ErrorMessage = "La ubicación admite hasta 150 caracteres.")]
    public string Ubicacion { get; set; } = string.Empty;

    [Column("fecha_fundacion", TypeName = "date")]
    [Display(Name = "Fecha de fundación")]
    [DataType(DataType.Date)]
    [Required(ErrorMessage = "Indica la fecha de fundación.")]
    [Range(typeof(DateOnly), "1000-01-01", "9999-12-31",
        ParseLimitsInInvariantCulture = true, ErrorMessage = "Indica un año entre 1000 y 9999.")]
    public DateOnly? FechaFundacion { get; set; }
}
