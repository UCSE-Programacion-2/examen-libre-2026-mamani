using AutoMapper;
using CurlAndMilanesa.Api.Contracts;
using CurlAndMilanesa.Domain.Orders;

namespace CurlAndMilanesa.Api.Mapping;

/// <summary>Configura el contrato público de pedidos.</summary>
public sealed class OrderProfile : Profile
{
  /// <summary>Define el mapeo explícito de pedidos.</summary>
  public OrderProfile()
  {
    CreateMap<Order, OrderResponse>().ConstructUsing(order => new OrderResponse(order.Id, order.CustomerName, order.Email,
        order.Items.Select(orderItem => new OrderItemResponse(orderItem.ProductId, orderItem.Name,
        orderItem.Quantity, orderItem.UnitPrice)).ToArray(),
        order.Subtotal, order.Discount, order.Total, order.HasCombo,
        OrderStatusCodes.Code(order.Status), order.CreatedAtUtc, order.TotalItems)).ForAllMembers(options => options.Ignore());
  }
}
