using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application;
using Payment.Application.CartRepricing;
using Payment.Application.Carts;
using Payment.Application.DiscountManagement;
using Payment.Application.Discounts;
using Payment.Application.PromotionSuggesting;
using Payment.Application.SafePurchaseConclusion;
using Payment.Application.SafePurchaseManagement;
using Payment.Application.SafePurchases;
using Payment.Application.SafePurchasing;
using Payment.Application.SalesAnalytics;
using Payment.Application.Tokens;
using Payment.Application.TopUpRequesting;
using Payment.Application.TopUpRequests;
using Payment.Application.TopUpReviewing;
using Payment.Application.TourPurchasing;
using Payment.Contracts;
using Payment.Domain.Approval;
using Payment.Domain.Checkout;
using Payment.Domain.Discounts;
using Payment.Domain.Promotions;
using Payment.Domain.Sales;
using Payment.Infrastructure.Jobs;
using Payment.Infrastructure.Persistence.Carts;
using Payment.Infrastructure.Persistence.Discounts;
using Payment.Infrastructure.Persistence.SafePurchases;
using Payment.Infrastructure.Persistence.Tokens;
using Payment.Infrastructure.Persistence.TopUpRequests;
using Payment.Application.WalletAdministration;
using Payment.Application.WalletBrowsing;
using Payment.Application.WalletOpening;
using Payment.Application.Wallets;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Persistence.Wallets;
using Shared.Infrastructure;
using Shared.Infrastructure.Jobs;

namespace Payment.Infrastructure;

public static class PaymentModuleExtensions
{
    public static IServiceCollection AddPaymentModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddModuleDbContext<PaymentDbContext>(configuration, "payment");
        services.AddHostedService<PaymentModuleInitializer>();
        services.AddAutoMapper(mapper => mapper.AddProfile<PaymentMapperProfile>());

        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IWalletReadRepository, WalletReadRepository>();
        services.AddScoped<IShoppingCartRepository, ShoppingCartRepository>();
        services.AddScoped<IPurchaseTokenRepository, PurchaseTokenRepository>();
        services.AddScoped<IPurchaseTokenReadRepository, PurchaseTokenReadRepository>();
        services.AddScoped<ITopUpRequestRepository, TopUpRequestRepository>();
        services.AddScoped<ITopUpRequestReadRepository, TopUpRequestReadRepository>();
        services.AddScoped<IDiscountRepository, DiscountRepository>();
        services.AddScoped<IDiscountReadRepository, DiscountReadRepository>();
        services.AddScoped<ISafePurchaseOptionRepository, SafePurchaseOptionRepository>();
        services.AddScoped<ISafePurchaseOptionReadRepository, SafePurchaseOptionReadRepository>();
        services.AddScoped<ISafePurchaseRepository, SafePurchaseRepository>();
        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<PaymentDbContext>());

        services.AddScoped<CartCheckout>();
        services.AddScoped<TopUpApproval>();
        services.AddScoped<IPaymentApi, PaymentApi>();
        services.AddScoped<TourPurchasingService>();
        services.AddScoped<TourPurchasingQueries>();

        services.AddScoped<WalletOpeningService>();
        services.AddScoped<WalletBrowsingQueries>();
        services.AddScoped<WalletAdministrationService>();
        services.AddScoped<WalletAdministrationQueries>();

        services.AddScoped<TopUpRequestingService>();
        services.AddScoped<TopUpRequestingQueries>();
        services.AddScoped<TopUpReviewingService>();
        services.AddScoped<TopUpReviewingQueries>();

        services.AddScoped<DiscountPlanning>();
        services.AddScoped<DiscountManagementService>();
        services.AddScoped<DiscountManagementQueries>();

        services.AddScoped<DiscountPricing>();
        services.AddScoped<CartRepricingService>();
        services.AddScoped<IDiscountJobScheduler, DiscountJobScheduler>();
        services.AddScoped<IJobHandler, DiscountStartJobHandler>();
        services.AddScoped<IJobHandler, DiscountEndJobHandler>();

        services.AddScoped<SafePurchaseManagementService>();
        services.AddScoped<SafePurchaseManagementQueries>();

        services.AddScoped<SafePurchaseCheckout>();
        services.AddScoped<SafePurchasingService>();
        services.AddScoped<SafePurchasingQueries>();
        services.AddScoped<SafePurchaseConclusionService>();
        services.AddRecurringJob<SafePurchaseConclusionJob>(SafePurchaseConclusionJob.Kind, SafePurchaseConclusionJob.CronSchedule);

        services.AddScoped<SalesCalculator>();
        services.AddScoped<SalesAnalyticsQueries>();

        services.AddScoped<PromotionAdvisor>();
        services.AddScoped<PromotionSuggestingService>();
        services.AddScoped<PromotionSuggestingQueries>();

        return services;
    }
}
