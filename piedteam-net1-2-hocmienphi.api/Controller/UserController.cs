using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;
using piedteam_net1_2_hocmienphi.repository.entity;
using piedteam_net1_2_hocmienphi.service.UserService;

namespace piedteam_net1_2_hocmienphi.api.Controller;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    public UserController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    [HttpPost("")]
    public IActionResult CreateUser(Request.CreateUserRequest  requestBody)
    {
        var newUser = new User()
        {
            Id = Guid.NewGuid(),
            FirstName = requestBody.FirstName,
            LastName = requestBody.LastName,
            Email = requestBody.Email,
            Role = "Student"
        };
        // _dbContext.User.Add(newUser);
        _dbContext.Users.Add(newUser);
        _dbContext.SaveChanges();
        return Ok("Tạo mới Mentor thành công");
    }
    
  
    // [HttpGet("{id}")]
    // public IActionResult GetUserById(string id)
    // {
    //     var query = _dbContext.Users.Where(x => x.IsDeleted == false);
    //     query = query.Where(x => x.Id.Equals(id));
    //     
    //    
    //     var selectedQuery = query.Select(x => new Response.GetUserResponse()
    //     {
    //         FirstName = x.FirstName,
    //         LastName = x.LastName,
    //         Email = x.Email
    //     });
    //
    //     var result = selectedQuery.FirstOrDefault();
    //     return Ok(result);
    // }
    
    [HttpGet("{id}")]
    public IActionResult GetUserById(string id)
    {
        if (!Guid.TryParse(id, out Guid userId))
        {
            return BadRequest("Id không hợp lệ");
        }

        var query = _dbContext.Users.Where(x => !x.IsDeleted);

        query = query.Where(x => x.Id == userId);

        var result = query.Select(x => new Response.GetUserResponse()
        {
            FirstName = x.FirstName,
            LastName = x.LastName,
            Email = x.Email
        }).FirstOrDefault();

        return Ok(result);
    }
    
    [HttpGet("")]
    public IActionResult GetAllUsers(string? searchTerm, int? pageIndex = 1, int? pageSize = 10)
    {
        var query = _dbContext.Users.Where(x => x.IsDeleted == false);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            var text = searchTerm.Trim().ToLower();
            query = query
                .Where(x =>
                    x.FirstName.Contains(text) ||
                    x.LastName.Contains(text) ||
                    x.Email.Contains(text)
                );
        }

        var selectedQuery = query.Select(x => new Response.GetUserResponse()
        {
            FirstName = x.FirstName,
            LastName = x.LastName,
            Email = x.Email,
        });
        
        selectedQuery = selectedQuery
            .Skip((pageIndex!.Value - 1) * pageSize!. Value)
            .Take(pageSize.Value);
        var result = selectedQuery.ToList();
        return Ok(result);
    }
    
    
}