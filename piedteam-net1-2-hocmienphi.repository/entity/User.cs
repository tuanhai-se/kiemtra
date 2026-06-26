namespace piedteam_net1_2_hocmienphi.repository.entity;

public class User
{
    public Guid Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Role { get; set; }
    public Boolean IsDeleted { get; set; } = false;

    public Mentor? Mentor { get; set; }
}