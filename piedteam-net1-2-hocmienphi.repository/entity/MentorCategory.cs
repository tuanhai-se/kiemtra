namespace piedteam_net1_2_hocmienphi.repository.entity;

public class MentorCategory
{
    public Guid Id { get; set; }
    
    //Đây chính là bước gắn 1 khóa ngoại vào
    public Mentor Mentor { get; set; }
    public Guid MentorId { get; set; }
    
    public Category Category { get; set; }
    public Guid CategoryId { get; set; }
}