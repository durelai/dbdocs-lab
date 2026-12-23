using System.ComponentModel.DataAnnotations;

namespace DbDocsLab.App.Schemas;

public class CreateProjectRequest
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(2048)]
    public string RepositoryUrl { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    public string TrackedBranch { get; set; } = string.Empty;
}