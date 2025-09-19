using System.ComponentModel.DataAnnotations;

namespace F1Api.Data;

public class CarSetup
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Team { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string Driver { get; set; } = string.Empty;
    
    [Range(1, 20)]
    public int FrontWing { get; set; }
    
    [Range(1, 20)]
    public int RearWing { get; set; }
    
    [Range(1, 100)]
    public int Differential { get; set; }
    
    [StringLength(50)]
    public string Suspension { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}