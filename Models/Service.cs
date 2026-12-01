using System.ComponentModel.DataAnnotations;

namespace AgendamentoServicos.Models;

public class Service
{
    public int Id { get; set; }
    [Required, StringLength(100, MinimumLength = 3)]
    [Display(Name = "Nome do serviço")]
    public string Name { get; set; } = string.Empty;
    [StringLength(500)]
    [Display(Name = "Descrição")]
    public string? Description { get; set; }
    [Range(0.01, 100000)]
    [DataType(DataType.Currency)]
    [Display(Name = "Preço (R$)")]
    public decimal Price { get; set; }
    [Range(5, 600)]
    [Display(Name = "Duração (minutos)")]
    public int DurationMinutes { get; set; } = 60;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
