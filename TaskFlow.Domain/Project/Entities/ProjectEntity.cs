using TaskFlow.Domain.Users.Entities;

namespace TaskFlow.Domain.Project.Entities;

public class ProjectEntity
{
    public long Id { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public long OwnerId { get; set; }
    public UserEntity? Owner { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
