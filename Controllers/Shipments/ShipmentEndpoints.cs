using Microsoft.AspNetCore.Mvc;
using TradeLinkBackend.Application.Shipments.Interfaces;
using TradeLinkBackend.Domain.Dtos;
using TradeLinkBackend.Domain.Models.Shipments;

namespace TradeLinkBackend.Controllers.Shipments;

[ApiController]
[Route("/api/v1/shipments")]
public class ShipmentEndpoints(IShipmentService shipmentService) : ControllerBase
{
    [HttpGet("shipments_pagination")]
    [ProducesResponseType(typeof(PagedResult<Shipment>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetShipmentDetailsAsync([FromQuery] ShipmentFilterParams filterParams, CancellationToken cancellationToken)
    {
        var shipmentDetails = await shipmentService.GetShipmentsAsync(filterParams, cancellationToken);
        return Ok(shipmentDetails);
    }

    [HttpGet("{shipmentId:guid}/manifest")]
    [ProducesResponseType(typeof(Shipment), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetShipmentManifestAsync([FromRoute] Guid shipmentId, CancellationToken cancellationToken)
    {
        var shipmentManifest = await shipmentService.GetShipmentManifestAsync(shipmentId, cancellationToken);
        return Ok(shipmentManifest);
    }

    [HttpGet("logistics_stats")]
    [ProducesResponseType(typeof(ShipmentDashboardStats), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetLogisticsStatsAsync(CancellationToken cancellationToken)
    {
        var logisticsStats = await shipmentService.GetLogisticsStatsAsync(cancellationToken);
        return Ok(logisticsStats);
    }

    [HttpPost("dispatch")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DispatchShipmentAsync([FromBody] CreateShipmentRequest request, CancellationToken cancellationToken)
    {
        await shipmentService.DispatchShipmentAsync(request, cancellationToken);
        return NoContent();
    }

    [HttpPost("{shipmentId:guid}/confirm_delivery_pod")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ConfirmDeliveryPodAsync([FromRoute] Guid shipmentId, [FromBody] ConfirmDeliveryPodRequest request, CancellationToken cancellationToken)
    {
        await shipmentService.ConfirmDeliveryPodAsync(shipmentId, request, cancellationToken);
        return NoContent();
    }

}
