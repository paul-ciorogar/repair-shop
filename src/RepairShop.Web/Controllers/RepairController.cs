using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairShop.Repair.Commands;
using RepairShop.Repair.Persistence;
using RepairShop.Request.Queries;
using RepairShop.Shared.Common;
using RepairShop.Web.Models;

namespace RepairShop.Web.Controllers;

public class RepairController : Controller
{
    private readonly GetRequestQueryHandler _getRequestHandler;
    private readonly RepairDbContext _repairDbContext;
    private readonly StartRepairCommandHandler _startRepairHandler;
    private readonly CompleteRepairCommandHandler _completeRepairHandler;

    public RepairController(
        GetRequestQueryHandler getRequestHandler,
        RepairDbContext repairDbContext,
        StartRepairCommandHandler startRepairHandler,
        CompleteRepairCommandHandler completeRepairHandler)
    {
        _getRequestHandler = getRequestHandler;
        _repairDbContext = repairDbContext;
        _startRepairHandler = startRepairHandler;
        _completeRepairHandler = completeRepairHandler;
    }

    public async Task<IActionResult> Index(Guid id)
    {
        var request = await _getRequestHandler.HandleAsync(new GetRequestQuery(id));

        if (request == null)
        {
            return NotFound();
        }

        if (request.Status != RequestStatus.Repair)
        {
            return RedirectToAction("Details", "Request", new { id });
        }

        var repairRecord = await _repairDbContext.RepairRecords
            .FirstOrDefaultAsync(r => r.RequestId == id);

        var viewModel = new RepairViewModel
        {
            RequestId = request.Id,
            RepairId = repairRecord?.Id,
            DeviceTypeName = request.DeviceTypeName,
            DeviceModel = request.DeviceModel,
            IssueDescription = request.IssueDescription,
            Status = repairRecord?.Status,
            StartedAt = repairRecord?.StartedAt,
            RepairNotes = repairRecord?.RepairNotes
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Start(Guid repairId, Guid requestId)
    {
        var result = await _startRepairHandler.HandleAsync(new StartRepairCommand(repairId));

        if (result.IsFailure)
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index), new { id = requestId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(Guid repairId, Guid requestId, string? repairNotes)
    {
        var result = await _completeRepairHandler.HandleAsync(
            new CompleteRepairCommand(repairId, repairNotes));

        if (result.IsFailure)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index), new { id = requestId });
        }

        return RedirectToAction("Details", "Request", new { id = requestId });
    }
}
