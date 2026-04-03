using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Models;
using OrderService.Services;
using Shared.Models;

namespace OrderService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<Order>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _orderService.GetAllAsync();
        return Ok(ApiResponse<IEnumerable<Order>>.Ok(orders));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiResponse<Order>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<Order>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var order = await _orderService.GetByIdAsync(id);
        if (order is null)
        {
            return NotFound(ApiResponse<Order>.Fail("Order not found"));
        }

        return Ok(ApiResponse<Order>.Ok(order));
    }

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(ApiResponse<Order>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<Order>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] Order order)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return BadRequest(ApiResponse<Order>.Fail("Validation failed", errors));
        }

        if (order.Items.Count == 0)
        {
            return BadRequest(ApiResponse<Order>.Fail("Order must contain at least one item"));
        }

        var created = await _orderService.CreateAsync(order);
        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            ApiResponse<Order>.Ok(created, "Order created successfully"));
    }
}
