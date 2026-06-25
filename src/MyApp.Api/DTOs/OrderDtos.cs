using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MyApp.Domain.Entities;

namespace MyApp.Api.DTOs
{
    public class CreateOrderRequest
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        [MinLength(1)]
        public List<CreateOrderItemRequest> Items { get; set; } = new();
    }

    public class CreateOrderItemRequest
    {
        [Required]
        public Guid ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal UnitPrice { get; set; }
    }

    public class UpdateOrderStatusRequest
    {
        [Required]
        public OrderStatus Status { get; set; }
    }

    public class OrderDto
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<OrderItemDto> Items { get; set; } = new();

        public OrderDto() { }

        public OrderDto(Order order)
        {
            Id = order.Id;
            UserId = order.UserId;
            OrderDate = order.OrderDate;
            TotalAmount = order.TotalAmount;
            Status = order.Status.ToString();
            Items = order.Items?.Select(i => new OrderItemDto(i)).ToList() ?? new();
        }
    }

    public class OrderItemDto
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string? ProductName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public OrderItemDto() { }

        public OrderItemDto(OrderItem item)
        {
            Id = item.Id;
            ProductId = item.ProductId;
            ProductName = item.Product?.Name;
            Quantity = item.Quantity;
            UnitPrice = item.UnitPrice;
        }
    }
}
