using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using Exploration.Api;
using Exploration.Infrastructure;
using Games.Api;
using Games.Infrastructure;
using Host.Api;
using Host.Api.Emails;
using Host.Api.Health;
using Host.Api.Jobs;
using Identity.Api;
using Identity.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Payment.Api;
using Payment.Infrastructure;
using Scalar.AspNetCore;
using Shared.Api.Images;
using Shared.Infrastructure.Emails;
using Shared.Infrastructure.Images;
using Shared.Infrastructure.Jobs;
using Social.Api;
using Social.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Kestrel's default of 30 MB would cut an image upload before the action's own 51 MB limit applies.
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = ImageUploadLimits.MaxRequestBytes);

builder.Services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());

var mvc = builder.Services.AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()))
    .AddIdentityControllers()
    .AddExplorationControllers()
    .AddGamesControllers()
    .AddSocialControllers()
    .AddPaymentControllers();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var jwt = builder.Configuration.GetSection("Jwt");
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!))
        };
    });
builder.Services.AddAuthorization();

builder.Services
    .AddIdentityModule(builder.Configuration)
    .AddExplorationModule(builder.Configuration)
    .AddGamesModule(builder.Configuration)
    .AddSocialModule(builder.Configuration)
    .AddPaymentModule(builder.Configuration)
    .AddImageStorage(builder.Configuration)
    .AddImageCleanup(builder.Configuration)
    .AddBackgroundJobs(builder.Configuration)
    .AddEmails(builder.Configuration);

builder.Services.AddScoped<HealthQueries>();

// The background jobs and e-mail demos (operations in Scalar, mail in Mailpit) exist only in development.
if (builder.Environment.IsDevelopment())
{
    mvc.AddDemoJobsController();
    mvc.AddDemoEmailsController();
    builder.Services.AddDemoJobs();
}

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Form values (the multipart image uploads) are parsed with the request culture;
// fixing it to the invariant culture makes "45.25" mean the same on every machine.
app.UseRequestLocalization(options =>
{
    options.DefaultRequestCulture = new RequestCulture(CultureInfo.InvariantCulture);
    options.SupportedCultures = [CultureInfo.InvariantCulture];
    options.SupportedUICultures = [CultureInfo.InvariantCulture];
});

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(app.Services.GetRequiredService<ImageStore>().Folder),
    RequestPath = "/images"
});

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => options.AddPreferredSecuritySchemes("Bearer"));
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program;
