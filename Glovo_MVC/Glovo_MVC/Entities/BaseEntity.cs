using System.ComponentModel.DataAnnotations;

namespace Glovo_MVC.Entities;

public abstract class BaseEntity
{
    [Key]
    public Guid Id { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    
    
    public bool IsDeleted { get; set; } = false;
}