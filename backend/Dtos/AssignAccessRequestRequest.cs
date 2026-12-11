using System.ComponentModel.DataAnnotations;

namespace Backend.Dtos;

public sealed class AssignAccessRequestRequest
{
    [Range(typeof(long), "1", "9223372036854775807")]
    public long AssigneeUserId { get; set; }
}
