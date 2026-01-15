using FluentValidation.Results;

namespace AgroSolutions_Auth.Domain.Extensions;

public static class ValidationExtensions
{
	public static IDictionary<string, string[]> ToErrorsPropectyDictionary(this List<ValidationFailure> errors)
		=> errors
		.GroupBy(e => e.PropertyName)
		.ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
}
