using Microsoft.AspNetCore.Mvc;
using RepairShop.Investigation.Commands;
using RepairShop.Request.Queries;
using RepairShop.Shared.Common;
using RepairShop.Web.Models;

namespace RepairShop.Web.Controllers;

public class InvestigationController : Controller
{
    private readonly GetRequestQueryHandler _getRequestHandler;
    private readonly CompleteInvestigationCommandHandler _completeInvestigationHandler;

    public InvestigationController(
        GetRequestQueryHandler getRequestHandler,
        CompleteInvestigationCommandHandler completeInvestigationHandler)
    {
        _getRequestHandler = getRequestHandler;
        _completeInvestigationHandler = completeInvestigationHandler;
    }

    public async Task<IActionResult> Index(Guid id)
    {
        var request = await _getRequestHandler.HandleAsync(new GetRequestQuery(id));

        if (request == null)
        {
            return NotFound();
        }

        if (request.Status != RequestStatus.Investigation)
        {
            return RedirectToAction("Details", "Request", new { id });
        }

        var viewModel = new InvestigationViewModel
        {
            RequestId = request.Id,
            DeviceTypeName = request.DeviceTypeName,
            DeviceModel = request.DeviceModel,
            IssueDescription = request.IssueDescription
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(InvestigationViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        var result = await _completeInvestigationHandler.HandleAsync(
            new CompleteInvestigationCommand(model.RequestId, model.DiagnosticResults));

        if (result.IsFailure)
        {
            ModelState.AddModelError("", result.Error!);
            return View("Index", model);
        }

        return RedirectToAction("Details", "Request", new { id = model.RequestId });
    }
}
