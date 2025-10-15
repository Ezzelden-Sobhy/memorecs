using Application.NotificationHandler;
using Application.Service.Implementation;
using Application.Service.Interface;
using Application.Service.Stratege;
using Data.Service;
using Data.Services.Factory;
using Data.Services.Stratege;
using Data.UnitOfWork;
using Domain.Models.NotificationHandlerVM;
using IoC.Services.Filters;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace IoC.Services;

public class RegisterModelsServices
{

    public static void RegisterModelServices(IServiceCollection services)
    {
        services.AddScoped<IBlockService, BlockService>();
        services.AddScoped<IFeedbackService, FeedbackService>();
        services.AddScoped<IConfigurationService, ConfigurationService>();
        services.AddScoped<IApiClientService, ApiClientService>();
        services.AddScoped<IEmailSender, EmailSender>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICityService, CityService>();
        services.AddScoped<ILogService, LogService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<ICountryService, CountryService>();
        services.AddScoped<ILeadService, LeadService>();
        services.AddScoped<IPartnerService, PartnerService>();
        services.AddScoped<IGroupService, GroupService>();
        services.AddScoped<IRecordService, RecordService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IProductPriceService, ProductPriceService>();
        services.AddScoped<IWarehouseService, WarehouseService>();
        services.AddScoped<IWarehouseItemService, WarehouseItemService>();
        services.AddScoped<IInvoiceItemService, InvoiceItemService>();
        services.AddScoped<IWarehouseProductGenerateQRCodeRequestService, WarehouseProductGenerateQRCodeRequestService>();
        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddScoped<IManageStockService, ManageStockService>();
        services.AddScoped<ITreasuryService, TreasuryService>();
        services.AddScoped<ITreasuryTransactionService, TreasuryTransactionService>();

        services.AddScoped<IWarehouseTreasuryService, WarehouseTreasuryService>();
        services.AddScoped<IWarehouseTreasuryTransactionService, WarehouseTreasuryTransactionService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IInvoiceTransactionService, InvoiceTransactionService>();

        services.AddScoped<IMaterialCategoryService, MaterialCategoryService>();
        services.AddScoped<IMaterialItemService, MaterialItemService>();
        services.AddScoped<IHomeBannerService, HomeBannerService>();
        services.AddScoped<IStepService, StepService>();
        services.AddScoped<IPartnerRegistrationService, PartnerRgistrationService>();
        services.AddScoped<IAboutUsService, AboutUsService>();
        services.AddScoped<IMaterialItemSubjectService, MaterialItemSubjectService>();
        services.AddScoped<ILanguageService, LanguageService>();
        services.AddScoped<ITemplateService, TemplateService>();
        services.AddScoped<IInvoiceItemWithRecordService, InvoiceItemWithRecordService>();
        services.AddScoped<IErrorService, ErrorService>();
        services.AddScoped<IChartsService, ChartsService>();
        services.AddScoped<IAdminHomeService, AdminHomeService>();
        services.AddScoped<IInvoiceTransactionCalculations, InvoiceTransactionCalculations>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<ILoginHistoryService, LoginHistoryService>();
        services.AddScoped<IStakeHolderTransaction, StakeHolderTransactionsService>();
        services.AddScoped<ILoginTrackService, LoginTrackService>();
        services.AddScoped<IDistributorService, DistributorService>();
        services.AddScoped<IDistributorClientService, DistributorClientService>();
        services.AddScoped<IRecordPictureService, RecordPictureService>();
        services.AddScoped<IRecordVideoService, RecordVideoService>();
        services.AddScoped<IProductSettingService, ProductSettingService>();

        services.AddScoped<GetHeaders>();
        services.AddTransient<UnitOfWork>();
        services.AddScoped<TokenGuardFilter>();


        services.AddScoped<INotificationHandler<LogAddViewModel>, Log_N>();


        #region Return Items

        services.AddScoped<IStatusOfReturnedItemsFactory, StatusOfReturnedItemsFactory>();
        services.AddScoped<ReturnUnwanted>();
        services.AddScoped<ReturnDamaged>();
        services.AddScoped<ReturnPartiallyDamaged>();
        services.AddScoped<ReturnPartiallyAccepted>();
        services.AddScoped<ReturnPartiallyDamagedAndAccepted>();
        services.AddScoped<RequestToSell>();

        #endregion

    }

}

