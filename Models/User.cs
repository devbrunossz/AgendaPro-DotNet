using System.ComponentModel.DataAnnotations;

namespace AgendamentoServicos.Models;

public class User
{
    public int Id { get; set; }
    [Required, StringLength(100, MinimumLength = 3)]
    [Display(Name = "Nome completo")]
    public string Name { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;
    [Required, StringLength(20, MinimumLength = 10)]
    [Phone, Display(Name = "Telefone")]
    public string Phone { get; set; } = string.Empty;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
