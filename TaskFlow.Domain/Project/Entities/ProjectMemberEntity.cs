namespace TaskFlow.Domain.Project.Entities;

public class ProjectMemberEntity
{
    public long ProjectId { get; set; }
    public long UserId { get; set; }
    public MemberRole Role { get; set; }
    public DateTimeOffset JoinedAt { get; init; }
}
