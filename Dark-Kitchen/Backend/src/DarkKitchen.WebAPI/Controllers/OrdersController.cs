using DarkKitchen.Application.DTOs.Order.Request;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Services.Sessions;
using DarkKitchen.WebAPI.Filters.Authentication;
using DarkKitchen.WebAPI.Filters.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DarkKitchen.WebAPI.Controllers;

[ApiController]
[Route("api/v1/orders")]
[AuthenticationFilter]
public class OrdersController(IOrderService orderService) : DarkKitchenControllerBase
{
    private readonly IOrderService _orderService = orderService;

    [HttpPost]
    [AuthorizationFilter(Permission.CreateOrder)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequest request)
    {
        var currentUser = GetUserLogged();
        var response = await _orderService.CreateOrder(request, currentUser.Id);
        return CreatedAtAction(nameof(CreateOrder), new { id = response.Id }, response);
    }

    [HttpPatch("{id}/state")]
    [AuthorizationFilter(Permission.UpdateOrderState)]
    public async Task<IActionResult> UpdateOrderState(Guid id, [FromBody] UpdateOrderStateRequest request)
    {
        var currentUser = GetUserLogged();
        var response = await _orderService.UpdateState(id, request.Action!, currentUser.Role);
        return Ok(response);
    }

    [HttpGet("{id}")]
    [AuthorizationFilter(Permission.GetOrders)]
    public async Task<IActionResult> GetOrderById(Guid id)
    {
        var response = await _orderService.GetOrderById(id);
        return Ok(response);
    }

    [HttpGet]
    [AuthorizationFilter(Permission.GetOrders)]
    public async Task<IActionResult> GetOrders([FromQuery] GetOrdersRequest request)
    {
        var response = await _orderService.GetOrders(request);
        return Ok(response);
    }

    [HttpGet("my-orders")]
    [AuthorizationFilter(Permission.GetMyOrders)]
    public async Task<IActionResult> GetMyOrders([FromQuery] GetMyOrdersRequest request)
    {
        var currentUser = GetUserLogged();
        var response = await _orderService.GetMyOrders(request, currentUser.Id);
        return Ok(response);
    }
}
