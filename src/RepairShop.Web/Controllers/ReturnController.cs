using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairShop.Request.Queries;
using RepairShop.Return.Commands;
using RepairShop.Return.Persistence;
using RepairShop.Shared.Common;
using RepairShop.Web.Models;

namespace RepairShop.Web.Controllers;

public class ReturnController : Controller
{
    private readonly GetRequestQueryHandler _getRequestHandler;
    private readonly ReturnDbContext _returnDbContext;
    private readonly InitiateReturnCommandHandler _initiateReturnHandler;
    private readonly CompleteReturnCommandHandler _completeReturnHandler;

    public ReturnController(
        GetRequestQueryHandler getRequestHandler,
        ReturnDbContext returnDbContext,
        InitiateReturnCommandHandler initiateReturnHandler,
        CompleteReturnCommandHandler completeReturnHandler)
    {
        _getRequestHandler = getRequestHandler;
        _returnDbContext = returnDbContext;
        _initiateReturnHandler = initiateReturnHandler;
        _completeReturnHandler = completeReturnHandler;
    }

    public async Task<IActionResult> Index(Guid id)
    {
        var request = await _getRequestHandler.HandleAsync(new GetRequestQuery(id));

        if (request == null)
        {
            return NotFound();
        }

        if (request.Status != RequestStatus.Return)
        {
            return RedirectToAction("Details", "Request", new { id });
        }

        var returnRecord = await _returnDbContext.ReturnRecords
            .FirstOrDefaultAsync(r => r.RequestId == id);

        var viewModel = new ReturnViewModel
        {
            RequestId = request.Id,
            ReturnId = returnRecord?.Id,
            DeviceTypeName = request.DeviceTypeName,
            DeviceModel = request.DeviceModel,
            ClientName = request.ClientName,
            ClientAddress = request.ClientAddress,
            Status = returnRecord?.Status,
            TrackingId = returnRecord?.TrackingId
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Initiate(Guid returnId, Guid requestId, string trackingId)
    {
        if (string.IsNullOrWhiteSpace(trackingId))
        {
            TempData["Error"] = "Tracking ID is required";
            return RedirectToAction(nameof(Index), new { id = requestId });
        }

        var result = await _initiateReturnHandler.HandleAsync(
            new InitiateReturnCommand(returnId, trackingId));

        if (result.IsFailure)
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index), new { id = requestId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(Guid returnId, Guid requestId)
    {
        var result = await _completeReturnHandler.HandleAsync(new CompleteReturnCommand(returnId));

        if (result.IsFailure)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index), new { id = requestId });
        }

        return RedirectToAction("Details", "Request", new { id = requestId });
    }
}
