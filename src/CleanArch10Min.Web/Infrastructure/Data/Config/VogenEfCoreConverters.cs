using CleanArch10Min.Web.Domain.CartAggregate;
using CleanArch10Min.Web.Domain.GuestUserAggregate;
using CleanArch10Min.Web.Domain.OrderAggregate;
using CleanArch10Min.Web.Domain.ProductAggregate;
using Vogen;

namespace CleanArch10Min.Web.Infrastructure.Data.Config;

[EfCoreConverter<ProductId>]
[EfCoreConverter<CartId>]
[EfCoreConverter<CartItemId>]
[EfCoreConverter<GuestUserId>]
[EfCoreConverter<OrderId>]
[EfCoreConverter<OrderItemId>]
[EfCoreConverter<Quantity>]
[EfCoreConverter<Price>]
internal partial class VogenEfCoreConverters;
