namespace DbDocsLab.App.Schemas;

public class ProjectResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string RepositoryUrl { get; set; } = string.Empty;
    public string TrackedBranch { get; set; } = string.Empty;
}