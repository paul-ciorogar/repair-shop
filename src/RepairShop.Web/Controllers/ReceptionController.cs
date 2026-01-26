using Microsoft.AspNetCore.Mvc;
using RepairShop.Reception.Commands;
using RepairShop.Request.Queries;
using RepairShop.Shared.Common;

namespace RepairShop.Web.Controllers;

public class ReceptionController : Controller
{
    private readonly GetRequestQueryHandler _getRequestHandler;
    private readonly CompleteReceptionCommandHandler _completeReceptionHandler;

    public ReceptionController(
        GetRequestQueryHandler getRequestHandler,
        CompleteReceptionCommandHandler completeReceptionHandler)
    {
        _getRequestHandler = getRequestHandler;
        _completeReceptionHandler = completeReceptionHandler;
    }

    public async Task<IActionResult> Index(Guid id)
    {
        var request = await _getRequestHandler.HandleAsync(new GetRequestQuery(id));

        if (request == null)
        {
            return NotFound();
        }

        if (request.Status != RequestStatus.Reception)
        {
            return RedirectToAction("Details", "Request", new { id });
        }

        return View(request);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(Guid id)
    {
        var result = await _completeReceptionHandler.HandleAsync(new CompleteReceptionCommand(id));

        if (result.IsFailure)
        {
            TempData["Error"] = result.Error;
            return RedirectToAction(nameof(Index), new { id });
        }

        return RedirectToAction("Details", "Request", new { id });
    }
}
