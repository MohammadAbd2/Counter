using System.ComponentModel.DataAnnotations;
namespace Api.Models;

public class Counter
{
    [Key] public string Id { get; set; } = "main";
    public long Value { get; set; } = 0;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}