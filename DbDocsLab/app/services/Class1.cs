using DbDocsLab.App.Models;
using DbDocsLab.App.Repositories;
using DbDocsLab.App.Schemas;

namespace DbDocsLab.App.Services;

public class ProjectService
{
    private readonly ProjectRepository _repository;

    public ProjectService(ProjectRepository repository)
    {
        _repository = repository;
    }

    public List<ProjectResponse> GetAll()
    {
        List<Project> projects = _repository.GetAll();
        var result = new List<ProjectResponse>();

        foreach (Project project in projects)
        {
            result.Add(ToResponse(project));
        }

        return result;
    }

    public ProjectResponse? GetById(int id)
    {
        Project? project = _repository.GetById(id);

        if (project == null)
        {
            return null;
        }

        return ToResponse(project);
    }

    public ProjectResponse? Create(CreateProjectRequest request)
    {
        string name = request.Name.Trim();
        string url = request.RepositoryUrl.Trim();
        string branch = request.TrackedBranch.Trim();

        if (_repository.Exists(url, branch))
        {
            return null;
        }

        var project = new Project
        {
            Name = name,
            RepositoryUrl = url,
            TrackedBranch = branch
        };

        _repository.Add(project);
        _repository.Save();

        return ToResponse(project);
    }

    public bool Rename(int id, RenameProjectRequest request)
    {
        bool changed = _repository.UpdateName(id, request.Name.Trim());

        if (!changed)
        {
            return false;
        }

        _repository.Save();
        return true;
    }

    public bool Delete(int id)
    {
        bool deleted = _repository.Delete(id);

        if (!deleted)
        {
            return false;
        }

        _repository.Save();
        return true;
    }

    private ProjectResponse ToResponse(Project project)
    {
        return new ProjectResponse
        {
            Id = project.Id,
            Name = project.Name,
            RepositoryUrl = project.RepositoryUrl,
            TrackedBranch = project.TrackedBranch
        };
    }
}