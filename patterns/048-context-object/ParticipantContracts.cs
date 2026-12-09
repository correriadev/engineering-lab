namespace Pix.Lessons.Core.Contracts;

public sealed record CallContext(string CorrelationId, DateTimeOffset Deadline);
