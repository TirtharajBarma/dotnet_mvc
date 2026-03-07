namespace one_to_one.Models;

public class HostelRoom
{
    public int Id { get; set; }
    public string? RoomNo { get; set; }
    public int StudentId { get; set; }
    public Student? ResidentStudent { get; set; }
}