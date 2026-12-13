using LibraryManagement.Api.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Controllers;

[ApiController]
public class AuthorsController : ControllerBase
{
    private static List<Author> _authors =
    [
        new Author { Id = 1, FirstName = "Jules", LastName = "Verne", YearOfBirth = 1828 },
        new Author { Id = 2, FirstName = "Jane", LastName = "Austen", YearOfBirth = 1775 },
        new Author { Id = 3, FirstName = "Geoffrey", LastName = "of Monmouth", YearOfBirth = null}
    ];
    
    [HttpGet]
    [Route("api/[controller]")]
    public async Task<ActionResult<List<Author>>> GetAll()
    {
        return Ok(_authors);
    } 
}