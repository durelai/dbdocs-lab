using DbDocsLab.App.Schemas;
using DbDocsLab.App.Services;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace DbDocsLab.App.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly ProjectService _service;

    public ProjectsController(ProjectService service)
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        List<ProjectResponse> projects = _service.GetAll();
        return Ok(projects);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        ProjectResponse? project = _service.GetById(id);

        if (project == null)
        {
            return NotFound(new { message = "Проект не найден." });
        }

        return Ok(project);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateProjectRequest request)
    {
        bool validUrl = Uri.TryCreate(request.RepositoryUrl.Trim(), UriKind.Absolute, out Uri? url);

        if (!validUrl || url == null || string.IsNullOrEmpty(url.Host) ||
            (url.Scheme != Uri.UriSchemeHttp && url.Scheme != Uri.UriSchemeHttps))
        {
            ModelState.AddModelError("repositoryUrl", "Укажите абсолютный URL с http или https.");
            return ValidationProblem(ModelState);
        }

        ProjectResponse? project = _service.Create(request);

        if (project == null)
        {
            return Conflict(new { message = "Проект с таким URL и веткой уже существует." });
        }

        return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
    }

    [HttpPatch("{id:int}/name")]
    public IActionResult Rename(int id, [FromBody] RenameProjectRequest request)
    {
        bool changed = _service.Rename(id, request);

        if (!changed)
        {
            return NotFound(new { message = "Проект не найден." });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        bool deleted = _service.Delete(id);

        if (!deleted)
        {
            return NotFound(new { message = "Проект не найден." });
        }

        return NoContent();
    }
}