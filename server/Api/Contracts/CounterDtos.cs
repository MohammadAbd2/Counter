using System.ComponentModel.DataAnnotations;

namespace Api.Contracts;

public record IncrementDto([Range(1, int.MaxValue)] int Step = 1);
public record SetDto([Range(0, long.MaxValue)] long Value);
public record CreateCounterDto([Required, MinLength(2)] string Id);
public record CounterReadDto(string Id, long Value, DateTimeOffset CreatedAt);