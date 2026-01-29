using CleanArch10Min.Web.Domain.ProductAggregate;

namespace CleanArch10Min.Web.ProductFeatures;
public record ProductDto(ProductId Id, string Name, decimal UnitPrice);
