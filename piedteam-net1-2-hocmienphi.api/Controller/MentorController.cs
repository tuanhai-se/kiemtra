using Microsoft.AspNetCore.Mvc;
using piedteam_net1_2_hocmienphi.repository;

namespace piedteam_net1_2_hocmienphi.api.Controller;
[ApiController]
[Route("[controller]")]
public class MentorController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    public MentorController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    
    
}