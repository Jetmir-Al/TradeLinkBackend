using Microsoft.AspNetCore.Mvc;
using TradeLinkBackend.Application.Organization.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Organization;

namespace TradeLinkBackend.Controllers.Organization;

[ApiController]
[Route("api/v1/warehouses")]
public class WarehouseEndpoints(IWarehouseService warehouseService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Warehouse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWarehousesAsync(CancellationToken cancellationToken)
    {
        var result = await warehouseService.GetWarehousesAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateWarehouseAsync([FromBody] AddWarehouseRequest request, CancellationToken cancellationToken)
    {
        await warehouseService.CreateWarehouseAsync(request, cancellationToken);
        return Ok();
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UpdateWarehouseAsync([FromRoute] Guid id, [FromBody] AddWarehouseRequest request, CancellationToken cancellationToken)
    {
        await warehouseService.UpdateWarehouseAsync(id, request, cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:guid}/default")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> SetDefaultWarehouseAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        await warehouseService.SetDefaultWarehouseAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DeleteWarehouseAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        await warehouseService.DeleteWarehouseAsync(id, cancellationToken);
        return NoContent();
    }

}
