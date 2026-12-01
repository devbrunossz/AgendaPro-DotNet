using System.ComponentModel.DataAnnotations;

namespace AgendamentoServicos.Models;

public class Appointment
{
    public int Id { get; set; }
    [Required, Display(Name = "Cliente")]
    public int UserId { get; set; }
    public User? User { get; set; }
    [Required, Display(Name = "Serviço")]
    public int ServiceId { get; set; }
    public Service? Service { get; set; }
    [Required, DataType(DataType.DateTime), Display(Name = "Data e horário")]
    public DateTime ScheduledAt { get; set; }
    [StringLength(500), Display(Name = "Observações")]
    public string? Notes { get; set; }
    [Required, StringLength(20)]
    public string Status { get; set; } = "Agendado";
}
