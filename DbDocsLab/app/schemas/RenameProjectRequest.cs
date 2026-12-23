using System.ComponentModel.DataAnnotations;

namespace DbDocsLab.App.Schemas;

public class RenameProjectRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;
}