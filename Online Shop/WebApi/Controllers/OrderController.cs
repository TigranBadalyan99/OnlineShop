using Core.Dtos.CreateDtos;
using Core.Dtos.responseDtos;
using Core.Dtos.UpdateDtos;
using Core.Interfaces.IServices;
using Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET: api/order
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var orders = await _orderService.GetAllAsync();
            var result = orders.Select(o => new OrderResponseDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                UserId = o.UserId,
                OrderItems = o.OrderItems?.Select(oi => new OrderResponseDto
                {
                    Id = oi.Id,
                    TotalAmount = oi.Product?.Price ?? 0 // Adjust if needed
                })
            });

            return Ok(result);
        }

        // GET: api/order/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var order = await _orderService.GetByIdAsync(id);
            if (order == null)
                return NotFound();

            var result = new OrderResponseDto
            {
                Id = order.Id,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                UserId = order.UserId,
                OrderItems = order.OrderItems?.Select(oi => new OrderResponseDto
                {
                    Id = oi.Id,
                    TotalAmount = oi.Product?.Price ?? 0 // Adjust if needed
                })
            };

            return Ok(result);
        }

        // POST: api/order
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var order = new Order
            {
                OrderDate = dto.OrderDate,
                TotalAmount = dto.TotalAmount,
                UserId = dto.UserId,
                OrderItems = dto.OrderItems?.Select(oi => new OrderItem
                {
                    ProductId = oi.ProductId,
                    Quantity = oi.Quantity,
                    TotalAmount = oi.UnitPrice
                }).ToList()
            };

            await _orderService.AddAsync(order);

            return CreatedAtAction(nameof(GetById), new { id = order.Id }, order);
        }

        // PUT: api/order/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderDto dto)
        {
            var existing = await _orderService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            existing.OrderDate = dto.OrderDate;
            existing.TotalAmount = dto.TotalAmount;
            existing.UserId = dto.UserId;
            existing.OrderItems = dto.OrderItems?.Select(oi => new OrderItem
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                Quantity = oi.Quantity,
                TotalAmount = oi.UnitPrice
                
            }).ToList();

            await _orderService.UpdateAsync(existing);

            return NoContent();
        }

        // DELETE: api/order/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _orderService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _orderService.DeleteAsync(id);
            return NoContent();
        }
    }
