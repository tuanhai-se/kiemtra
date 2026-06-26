namespace piedteam_net1_2_hocmienphi.repository.entity;

public class Mentor
{
    public Guid Id { get; set; }
    public string? JobTitle { get; set; }
    public string? Organize { get; set; }
    
    public User User { get; set; }
    public Guid UserId { get; set; }
}