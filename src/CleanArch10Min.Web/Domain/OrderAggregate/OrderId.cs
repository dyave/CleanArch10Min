using Vogen;

namespace CleanArch10Min.Web.Domain.OrderAggregate;

[ValueObject<Guid>]
public readonly partial struct OrderId
{
  private static Validation Validate(Guid value)
      => value != Guid.Empty ? Validation.Ok : Validation.Invalid("OrderId cannot be empty.");
}
