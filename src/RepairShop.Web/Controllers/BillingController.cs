using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RepairShop.Billing.Commands;
using RepairShop.Billing.Persistence;
using RepairShop.Request.Queries;
using RepairShop.Shared.Common;
using RepairShop.Web.Models;

namespace RepairShop.Web.Controllers;

public class BillingController : Controller
{
    private readonly GetRequestQueryHandler _getRequestHandler;
    private readonly BillingDbContext _billingDbContext;
    private readonly GenerateBillingCommandHandler _generateBillingHandler;
    private readonly AcceptBillingCommandHandler _acceptBillingHandler;
    private readonly CancelBillingCommandHandler _cancelBillingHandler;

    public BillingController(
        GetRequestQueryHandler getRequestHandler,
        BillingDbContext billingDbContext,
        GenerateBillingCommandHandler generateBillingHandler,
        AcceptBillingCommandHandler acceptBillingHandler,
        CancelBillingCommandHandler cancelBillingHandler)
    {
        _getRequestHandler = getRequestHandler;
        _billingDbContext = billingDbContext;
        _generateBillingHandler = generateBillingHandler;
        _acceptBillingHandler = acceptBillingHandler;
        _cancelBillingHandler = cancelBillingHandler;
    }

    public async Task<IActionResult> Index(Guid id)
    {
        var request = await _getRequestHandler.HandleAsync(new GetRequestQuery(id));

        if (request == null)
        {
            return NotFound();
        }

        if (request.Status != RequestStatus.Billing)
        {
            return RedirectToAction("Details", "Request", new { id });
        }

        var billingRecord = await _billingDbContext.BillingRecords
            .FirstOrDefaultAsync(b => b.RequestId == id);

        var viewModel = new BillingViewModel
        {
            RequestId = request.Id,
            BillingId = billingRecord?.Id,
            DeviceTypeName = request.DeviceTypeName,
            DeviceModel = request.DeviceModel,
            IssueDescription = request.IssueDescription,
            TotalCost = billingRecord?.TotalCost ?? 0,
            Status = billingRecord?.Status
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Generate(BillingViewModel model)
    {
        if (model.TotalCost <= 0)
        {
            ModelState.AddModelError("TotalCost", "Total cost must be greater than 0");
            return View("Index", model);
        }

        var result = await _generateBillingHandler.HandleAsync(
            new GenerateBillingCommand(model.RequestId, model.TotalCost));

        if (result.IsFailure)
        {
            ModelState.AddModelError("", result.Error!);
            return View("Index", model);
        }

        return RedirectToAction(nameof(Index), new { id = model.RequestId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(Guid billingId, Guid requestId)
    {
        var result = await _acceptBillingHandler.HandleAsync(new AcceptBillingCommand(billingId));

        if (result.IsFailure)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index), new { id = requestId });
        }

        return RedirectToAction("Details", "Request", new { id = requestId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(Guid billingId, Guid requestId)
    {
        var result = await _cancelBillingHandler.HandleAsync(new CancelBillingCommand(billingId));

        if (result.IsFailure)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index), new { id = requestId });
        }

        return RedirectToAction("Details", "Request", new { id = requestId });
    }
}
