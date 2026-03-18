using CustomerCareProject.Data;
using CustomerCareProject.Services;
using CustomerCareProject.Services.AdjustmentsComplaints;
using CustomerCareProject.Services.Analytics;
using CustomerCareProject.Services.Billing;
using CustomerCareProject.Services.CustomerAccountPremise;
using CustomerCareProject.Services.IdentityCustomerAccess;
using CustomerCareProject.Services.Notifications;
using CustomerCareProject.Services.ServiceOrdersRequests;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


// ---------------- DATABASE ----------------

builder.Services.AddDbContext<CustomerCareContext>(options =>

	options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// ---------------- JWT AUTHENTICATION ----------------

builder.Services.AddAuthentication(options =>

{

	options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;

	options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

})

.AddJwtBearer(options =>

{

	options.RequireHttpsMetadata = false;

	options.SaveToken = true;

	options.TokenValidationParameters = new TokenValidationParameters

	{

		ValidateIssuer = true,

		ValidateAudience = true,

		ValidateLifetime = true,

		ValidateIssuerSigningKey = true,

		ValidIssuer = builder.Configuration["Jwt:Issuer"],

		ValidAudience = builder.Configuration["Jwt:Audience"],

		IssuerSigningKey = new SymmetricSecurityKey(

			Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))

	};
	options.Events = new JwtBearerEvents
	{
		// When user is not authenticated
		OnAuthenticationFailed = context =>
		{
			context.Response.StatusCode = 401;
			context.Response.ContentType = "application/json";
			return context.Response.WriteAsync(
				"{\"message\":\"Invalid or expired token\"}");
		},
		// When role does not have access
		OnForbidden = context =>
		{
			var role = context.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
			context.Response.StatusCode = 403;
			context.Response.ContentType = "application/json";
			return context.Response.WriteAsync(
				$"{{\"message\":\"{role} does not have access to this resource\"}}");
		}
	};

});


builder.Services.AddAuthorization();


// ---------------- CONTROLLERS ----------------

builder.Services.AddControllers();


// ---------------- SERVICES ----------------

// IdentityCustomerAccess

builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IUserService, UserService>();

// CustomerAccountPremise

builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddScoped<IServiceAccountService, ServiceAccountService>();

builder.Services.AddScoped<IPremiseService, PremiseService>();

// ServiceOrdersRequests

builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();

builder.Services.AddScoped<IServiceOrderService, ServiceOrderService>();

// Billing

builder.Services.AddScoped<IBillingCycleService, BillingCycleService>();

builder.Services.AddScoped<IBillService, BillService>();

// AdjustmentsComplaints

builder.Services.AddScoped<IAdjustmentService, AdjustmentService>();

builder.Services.AddScoped<IComplaintService, ComplaintService>();

// Analytics

builder.Services.AddScoped<ICustomerReportService, CustomerReportService>();

// Notifications

builder.Services.AddScoped<INotificationService, NotificationService>();


var app = builder.Build();


// ---------------- MIDDLEWARE ----------------

app.UseHttpsRedirection();

app.UseAuthentication();   // MUST come first

app.UseAuthorization();

app.MapControllers();

app.Run();
