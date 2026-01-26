using Microsoft.EntityFrameworkCore;
using RepairShop.Billing.Commands;
using RepairShop.Billing.Persistence;
using RepairShop.Investigation.Commands;
using RepairShop.Investigation.Persistence;
using RepairShop.Reception.Commands;
using RepairShop.Reception.Persistence;
using RepairShop.Repair.Commands;
using RepairShop.Repair.Persistence;
using RepairShop.Request.Commands;
using RepairShop.Request.EventHandlers;
using RepairShop.Request.Persistence;
using RepairShop.Request.Queries;
using RepairShop.Request.Services;
using RepairShop.Return.Commands;
using RepairShop.Return.Persistence;
using RepairShop.Shared.EventBus;
using RepairShop.Shared.Events;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

// Add DbContexts for each module
builder.Services.AddDbContext<RequestDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<ReceptionDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<InvestigationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<BillingDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<RepairDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDbContext<ReturnDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add EventBus
builder.Services.AddScoped<IEventBus, InMemoryEventBus>();

// Add Request module services
builder.Services.AddScoped<CreateRequestCommandHandler>();
builder.Services.AddScoped<GetRequestQueryHandler>();
builder.Services.AddScoped<GetAllRequestsQueryHandler>();
builder.Services.AddScoped<GetRequestsByStatusQueryHandler>();
builder.Services.AddScoped<GetRequestByEmailQueryHandler>();
builder.Services.AddScoped<NextStepService>();

// Add Request module event handlers
builder.Services.AddScoped<IDomainEventHandler<DeviceReceivedEvent>, DeviceReceivedEventHandler>();
builder.Services.AddScoped<IDomainEventHandler<InvestigationCompletedEvent>, InvestigationCompletedEventHandler>();
builder.Services.AddScoped<IDomainEventHandler<BillingAcceptedEvent>, RepairShop.Request.EventHandlers.BillingAcceptedEventHandler>();
builder.Services.AddScoped<IDomainEventHandler<BillingCanceledEvent>, RepairShop.Request.EventHandlers.BillingCanceledEventHandler>();
builder.Services.AddScoped<IDomainEventHandler<RepairFinishedEvent>, RepairShop.Request.EventHandlers.RepairFinishedEventHandler>();
builder.Services.AddScoped<IDomainEventHandler<DeviceReturnedEvent>, DeviceReturnedEventHandler>();

// Add Reception module services
builder.Services.AddScoped<CompleteReceptionCommandHandler>();

// Add Investigation module services
builder.Services.AddScoped<CompleteInvestigationCommandHandler>();

// Add Billing module services
builder.Services.AddScoped<GenerateBillingCommandHandler>();
builder.Services.AddScoped<AcceptBillingCommandHandler>();
builder.Services.AddScoped<CancelBillingCommandHandler>();

// Add Repair module services
builder.Services.AddScoped<StartRepairCommandHandler>();
builder.Services.AddScoped<CompleteRepairCommandHandler>();
builder.Services.AddScoped<IDomainEventHandler<BillingAcceptedEvent>, RepairShop.Repair.EventHandlers.BillingAcceptedEventHandler>();

// Add Return module services
builder.Services.AddScoped<InitiateReturnCommandHandler>();
builder.Services.AddScoped<CompleteReturnCommandHandler>();
builder.Services.AddScoped<IDomainEventHandler<RepairFinishedEvent>, RepairShop.Return.EventHandlers.RepairFinishedEventHandler>();
builder.Services.AddScoped<IDomainEventHandler<BillingCanceledEvent>, RepairShop.Return.EventHandlers.BillingCanceledEventHandler>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
