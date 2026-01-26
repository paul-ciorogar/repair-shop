using Microsoft.AspNetCore.Mvc;
using RepairShop.Request.Commands;
using RepairShop.Request.Queries;
using RepairShop.Request.Services;
using RepairShop.Web.Models;

namespace RepairShop.Web.Controllers;

public class RequestController : Controller
{
    private readonly CreateRequestCommandHandler _createRequestHandler;
    private readonly GetRequestQueryHandler _getRequestHandler;
    private readonly GetAllRequestsQueryHandler _getAllRequestsHandler;
    private readonly GetRequestByEmailQueryHandler _getRequestByEmailHandler;
    private readonly NextStepService _nextStepService;

    public RequestController(
        CreateRequestCommandHandler createRequestHandler,
        GetRequestQueryHandler getRequestHandler,
        GetAllRequestsQueryHandler getAllRequestsHandler,
        GetRequestByEmailQueryHandler getRequestByEmailHandler,
        NextStepService nextStepService)
    {
        _createRequestHandler = createRequestHandler;
        _getRequestHandler = getRequestHandler;
        _getAllRequestsHandler = getAllRequestsHandler;
        _getRequestByEmailHandler = getRequestByEmailHandler;
        _nextStepService = nextStepService;
    }

    public async Task<IActionResult> Index()
    {
        var requests = await _getAllRequestsHandler.HandleAsync(new GetAllRequestsQuery());

        var viewModel = new RequestListPageViewModel
        {
            Requests = requests.Select(r => new RequestListViewModel
            {
                Id = r.Id,
                DeviceTypeName = r.DeviceTypeName,
                DeviceModel = r.DeviceModel,
                ClientName = r.ClientName,
                ClientEmail = r.ClientEmail,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                NextStepUrl = _nextStepService.GetNextStepUrl(r.Id, r.Status),
                NextStepLabel = _nextStepService.GetNextStepLabel(r.Status)
            }).ToList()
        };

        return View(viewModel);
    }

    public IActionResult Create()
    {
        return View(new CreateRequestViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var command = new CreateRequestCommand(
            model.DeviceTypeId,
            model.DeviceTypeName,
            model.DeviceModel,
            model.DeviceSerialNumber,
            model.ClientName,
            model.ClientEmail,
            model.ClientPhone,
            model.ClientAddress,
            model.ClientCountry,
            model.IssueDescription);

        var result = await _createRequestHandler.HandleAsync(command);

        if (result.IsFailure)
        {
            ModelState.AddModelError("", result.Error!);
            return View(model);
        }

        return RedirectToAction(nameof(Details), new { id = result.Value });
    }

    public async Task<IActionResult> Details(Guid id)
    {
        var request = await _getRequestHandler.HandleAsync(new GetRequestQuery(id));

        if (request == null)
        {
            return NotFound();
        }

        var viewModel = new RequestDetailsViewModel
        {
            Id = request.Id,
            DeviceTypeName = request.DeviceTypeName,
            DeviceModel = request.DeviceModel,
            DeviceSerialNumber = request.DeviceSerialNumber,
            ClientName = request.ClientName,
            ClientEmail = request.ClientEmail,
            ClientPhone = request.ClientPhone,
            ClientAddress = request.ClientAddress,
            ClientCountry = request.ClientCountry,
            IssueDescription = request.IssueDescription,
            Status = request.Status,
            CreatedAt = request.CreatedAt,
            ReceptionCompletedAt = request.ReceptionCompletedAt,
            InvestigationCompletedAt = request.InvestigationCompletedAt,
            BillingCompletedAt = request.BillingCompletedAt,
            RepairCompletedAt = request.RepairCompletedAt,
            ReturnCompletedAt = request.ReturnCompletedAt,
            NextStepUrl = _nextStepService.GetNextStepUrl(request.Id, request.Status),
            NextStepLabel = _nextStepService.GetNextStepLabel(request.Status)
        };

        return View(viewModel);
    }

    public IActionResult Lookup()
    {
        return View(new LookupViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Lookup(LookupViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var requests = await _getRequestByEmailHandler.HandleAsync(new GetRequestByEmailQuery(model.Email));

        model.Results = requests.Select(r => new RequestListViewModel
        {
            Id = r.Id,
            DeviceTypeName = r.DeviceTypeName,
            DeviceModel = r.DeviceModel,
            ClientName = r.ClientName,
            ClientEmail = r.ClientEmail,
            Status = r.Status,
            CreatedAt = r.CreatedAt,
            NextStepUrl = _nextStepService.GetNextStepUrl(r.Id, r.Status),
            NextStepLabel = _nextStepService.GetNextStepLabel(r.Status)
        }).ToList();

        return View(model);
    }
}
