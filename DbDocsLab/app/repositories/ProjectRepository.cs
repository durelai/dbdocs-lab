using DbDocsLab.App.Data;
using DbDocsLab.App.Models;
using Microsoft.EntityFrameworkCore;

namespace DbDocsLab.App.Repositories;

public class ProjectRepository
{
    private readonly AppDbContext _context;

    public ProjectRepository(AppDbContext context)
    {
        _context = context;
    }

    public List<Project> GetAll()
    {
        var projects = new List<Project>();

        foreach (Project project in _context.Projects.AsNoTracking())
        {
            projects.Add(project);
        }

        projects.Sort((first, second) => first.Id.CompareTo(second.Id));

        return projects;
    }

    public Project? GetById(int id)
    {
        return _context.Projects.Find(id);
    }

    public bool Exists(string url, string branch)
    {
        var projects = _context.Projects.FromSql($"""
            SELECT *
            FROM projects
            WHERE "RepositoryUrl" = {url} AND "TrackedBranch" = {branch}
            LIMIT 1
            """).AsNoTracking();

        foreach (Project project in projects)
        {
            return true;
        }

        return false;
    }

    public void Add(Project project)
    {
        ArgumentNullException.ThrowIfNull(project);
        ArgumentException.ThrowIfNullOrWhiteSpace(project.Name);
        _context.Projects.Add(project);
    }

    public bool UpdateName(int id, string newName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newName);

        Project? project = GetById(id);

        if (project == null)
        {
            return false;
        }

        project.Name = newName;
        return true;
    }

    public bool Delete(int id)
    {
        Project? project = GetById(id);

        if (project == null)
        {
            return false;
        }

        _context.Projects.Remove(project);
        return true;
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}