using Core.Dtos.CreateDtos;
using Core.Dtos.responseDtos;
using Core.Dtos.UpdateDtos;
using Core.Interfaces.IServices;
using Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;
[ApiController]
[Route("api/[controller]")]
public class OrderItemController : ControllerBase
{
        private readonly IOrderItemService _orderItemService;
        
        
        public OrderItemController(IOrderItemService orderItemService)
        {
            _orderItemService = orderItemService;
        }

        // GET: api/orderitem
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var items = await _orderItemService.GetAllAsync();
            var result = items.Select(oi => new OrderItemResponseDto
            {
                Id = oi.Id,
                ProductId = oi.ProductId,
                Quantity = oi.Quantity,
                UnitPrice = oi.UnitPrice
            });

            return Ok(result);
        }

        // GET: api/orderitem/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _orderItemService.GetByIdAsync(id);
            if (item == null)
                return NotFound();

            var result = new OrderItemResponseDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            };

            return Ok(result);
        }

        // POST: api/orderitem
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateOrderItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var orderItem = new OrderItem
            {
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                UnitPrice = dto.UnitPrice
            };

            await _orderItemService.AddAsync(orderItem);

            return CreatedAtAction(nameof(GetById), new { id = orderItem.Id }, orderItem);
        }

        // PUT: api/orderitem/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateOrderItemDto dto)
        {
            var existing = await _orderItemService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            existing.ProductId = dto.ProductId;
            existing.Quantity = dto.Quantity;
            existing.UnitPrice = dto.UnitPrice;

            await _orderItemService.UpdateAsync(existing);

            return NoContent();
        }

        // DELETE: api/orderitem/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _orderItemService.GetByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _orderItemService.DeleteAsync(id);

            return NoContent();
        }
    }

