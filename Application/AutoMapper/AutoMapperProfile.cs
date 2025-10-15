using Application.AutoMapper.Localization;
using Application.ViewModels;
using Application.ViewModels.AboutUs;
using Application.ViewModels.Block;
using Application.ViewModels.Category;
using Application.ViewModels.City;
using Application.ViewModels.Country;
using Application.ViewModels.Error;
using Application.ViewModels.Expense;
using Application.ViewModels.Feedbacks;
using Application.ViewModels.Group;
using Application.ViewModels.HomePage;
using Application.ViewModels.Invoices;
using Application.ViewModels.InvoiceTransactions;
using Application.ViewModels.Language;
using Application.ViewModels.Lead;
using Application.ViewModels.LoginsHistory;
using Application.ViewModels.Material;
using Application.ViewModels.Material.MaterialItem;
using Application.ViewModels.Material.MaterialItemSubject;
using Application.ViewModels.Partner;
using Application.ViewModels.Product;
using Application.ViewModels.Record;
using Application.ViewModels.StakeHolderTransaction;
using Application.ViewModels.Step;
using Application.ViewModels.Template;
using Application.ViewModels.Treasury;
using Application.ViewModels.Users;
using Application.ViewModels.Warehouse;
using Application.ViewModels.Warehouse.WarehouseItem;
using AutoMapper;
using Data.Service;
using Domain.Models;
using Domain.Models.Banner;
using Domain.Models.Category;
using Domain.Models.City;
using Domain.Models.Constants;
using Domain.Models.Country;
using Domain.Models.Distributor;
using Domain.Models.Error;
using Domain.Models.Expenses;
using Domain.Models.Group;
using Domain.Models.Invoice;
using Domain.Models.InvoiceTransactions;
using Domain.Models.Language;
using Domain.Models.Lead;
using Domain.Models.LoginsHistory;
using Domain.Models.ManageUser;
using Domain.Models.Material;
using Domain.Models.Material.MaterialItem;
using Domain.Models.Material.MaterialItemSubject;
using Domain.Models.Partner;
using Domain.Models.Product;
using Domain.Models.ProductPrice;
using Domain.Models.Record;
using Domain.Models.StakeHolder;
using Domain.Models.Template;
using Domain.Models.Treasury;
using Domain.Models.Warehouse;
using Domain.Models.Warehouse.Treasury;
using Domain.Models.Warehouse.WarehouseItem;
using Domain.Models.WarehouseProductGenerateQRCodeRequest;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Application.AutoMapper
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            string? language = "en";
            string? userId = null;
            bool? apiAssets = false;
            bool showTest = false;
            bool homeCollection = false;
            int parentFilterValueId = 0;
            List<int>? selectedInterests = new List<int>();
            int? eventId = null;
            int allLevelsCount = 0;

            CreateMap<Log, LogViewModel>()
                .ForMember(e => e.FullName,
                    s => s.MapFrom(s => s.User != null && s.User.UserInfo != null ? s.User.UserInfo.Gender : null))
                .ForMember(e => e.Email, s => s.MapFrom(s => s.User != null ? s.User.Email : null))
                .ReverseMap();
            CreateMap<ApplicationUser, UserEditInfoViewModel>();
            CreateMap<ApplicationUser, DistributorUserVM>();
            CreateMap<ApplicationUser, EditDistributorUserVM>();
            CreateMap<ApplicationUser, DistributorSettingVM>();
            CreateMap<DistributorClient, EditDistributorCustomerSettingVM>()
                .ForMember(e => e.MinRecordPerCustomer,
                    s => s.MapFrom(s => (s.Distributor != null ? s.Distributor.MinRecordPerCustomer : null)))
                .ForMember(e => e.MaxRecordPerCustomer,
                    s => s.MapFrom(s => (s.Distributor != null ? s.Distributor.MaxRecordPerCustomer : null)))
                .ForMember(e => e.DistributorPolicy,
                    s => s.MapFrom(s => s.Distributor!.Policy))
                .ForMember(e => e.DistributorClientId,
                    s => s.MapFrom(s => s.Id))
                .ForMember(e => e.Id,
                    s => s.MapFrom(s => s.Distributor!.UserId!))
                ;
            CreateMap<Distributor, DistributorSettingVM>();
            CreateMap<ApplicationUser, UserTableViewModel>()
                .ForMember(e => e.FullName, s => s.MapFrom(s => s.UserInfo != null ? s.UserInfo.FullName : null))
                .ForMember(e => e.Mobile, s => s.MapFrom(s => s.UserInfo != null ? s.UserInfo.Mobile : null))
                .ForMember(e => e.Email, s => s.MapFrom(s => s.Email))
                .ForMember(e => e.Gender,
                    s => s.MapFrom(s => s.UserInfo.Gender != null ? s.UserInfo.Gender.DisplayName() : null))
                .ForMember(e => e.Picture,
                    s => s.MapFrom(s => (s.UserInfo.Picture != null ? s.UserInfo.Picture : null)))
                .ForMember(e => e.BirthDay,
                    s => s.MapFrom(s => s.UserInfo.BirthDay != null ? s.UserInfo.BirthDay : null))
                .ForMember(e => e.Roles,
                    s => s.MapFrom(s => s.UserRoles != null ? s.UserRoles.Select(d => d.Role.Name) : null))
                ;


            CreateMap<ApplicationUser, DistributorViewModel>()
                .ForMember(e => e.FullName, s => s.MapFrom(s => s.UserInfo != null ? s.UserInfo.FullName : null))
                .ForMember(e => e.Mobile, s => s.MapFrom(s => s.UserInfo != null ? s.UserInfo.Mobile : null))
                .ForMember(e => e.Email, s => s.MapFrom(s => s.Email))
                .ForMember(e => e.Logo,
                    s => s.MapFrom(s => (s.Distributor != null ? Config.ImageflowS3Key + s.Distributor.Logo : null)))
                .ForMember(e => e.MinRecordPerCustomer,
                    s => s.MapFrom(s => (s.Distributor != null ? s.Distributor.MinRecordPerCustomer : null)))
                .ForMember(e => e.MaxRecordPerCustomer,
                    s => s.MapFrom(s => (s.Distributor != null ? s.Distributor.MaxRecordPerCustomer : null)))
                .ForMember(e => e.Policy,
                    s => s.MapFrom(s => (s.Distributor != null ? s.Distributor.Policy.ToString() : null)))
                .ForMember(d => d.Types, o => o.MapFrom(s =>
                    s.Distributor != null && s.Distributor.RecordTypes != null
                        ? GetTypes(s.Distributor.RecordTypes)
                        : null))
                ;


            CreateMap<DistributorClient, DistributorClientViewModel>()
                .ForMember(d => d.Types, o => o.MapFrom(s =>
                    s.Distributor != null && s.Distributor.RecordTypes != null
                        ? GetTypes(s.Distributor.RecordTypes)
                        : null))
                ;


            CreateMap<UserInfo, UserInfoVM>();

            CreateMap<UserInfoVM, UserInfo>()
                .ForMember(e => e.FullName,
                    s =>
                        s.MapFrom(s => s.GetFullName()))
                ;


            CreateMap<BankInfo, BankInfoVM>()
                .ReverseMap();

            CreateMap<MedicalInfo, MedicalInfoVM>()
                .ReverseMap();

            CreateMap<MediaInfo, MediaInfoVM>()
                .ReverseMap();

            CreateMap<OtherInfo, OtherInfoVM>()
                .ReverseMap();

            CreateMap<AboutUs, AboutUsVM>()
                .ReverseMap();


            CreateMap<AboutUs, AboutUsWebVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
                .ForMember(e => e.Description,
                    s => s.MapFrom(s => LocalizationMappers.MapLocalizedDescription(s, language)))
                .ForMember(e => e.Content, s => s.MapFrom(s => LocalizationMappers.MapLocalizedContent(s, language)))
                ;
            CreateMap<ApplicationUser, UpdateDashboardVM>();
            CreateMap<UpdateDashboardVM, ApplicationUser>();
            CreateMap<RegisterDashboardVM, ApplicationUser>();


            CreateMap<RoleViewModel, ApplicationRole>().ReverseMap();
            CreateMap<ApplicationUser, UserEditViewModel>()
                .ForMember(e => e.Gender, s => s.MapFrom(s => s.UserInfo.Gender))
                //.ForMember(e => e.Picture, s => s.MapFrom(s => (s.Picture != null ? Config.PictureBaseURL + s.Picture : null)))
                .ForMember(e => e.MobilePicture,
                    s => s.MapFrom(s =>
                        (s.UserInfo.Picture != null ? Config.PictureBaseURL + s.UserInfo.Picture : null)))
                .ReverseMap();


            CreateMap<ApplicationUser, DashboardEditViewModel>()
                .ReverseMap();

            CreateMap<UserEditInfoViewModel, UserEditApi>()
                .ReverseMap();

            CreateMap<UserEditInfoViewModel, UserEditViewModel>()
                .ReverseMap();
            CreateMap<PartnerRegistration, PartnerRegistrationDataTable>()
                .ReverseMap();


            CreateMap<IdentityResult, IdentityResultViewModel>().ReverseMap();
            CreateMap<IdentityError, ErrorRequestViewModel>().ReverseMap();


            CreateMap<Configuration, ConfigurationLightVM>()
                .ForMember(e => e.FooterBrief,
                    s => s.MapFrom(s => language == "ar" ? s.ArFooterBrief : s.EnFooterBrief))
                ;

            CreateMap<City, CityVM>()
                .ForMember(e => e.CountryName,
                    s => s.MapFrom(s => language == "ar" ? s.Country.ArName : s.Country.EnName))
                .ReverseMap()
                ;


            CreateMap<City, CityLightVM>()
                .ForMember(e => e.Id, s => s.MapFrom(s => s.Id))
                .ForMember(e => e.Name, s => s.MapFrom(s => s.EnName));

            CreateMap<Country, CountryVM>()
                .ReverseMap()
                ;

            CreateMap<Banner, BannerVM>()
                .ReverseMap()
                ;

            CreateMap<Banner, BannerLightVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
                .ForMember(e => e.Description,
                    s => s.MapFrom(s => LocalizationMappers.MapLocalizedDescription(s, language)))
                .ForMember(e => e.Content, s => s.MapFrom(s => LocalizationMappers.MapLocalizedContent(s, language)))
                .ForMember(e => e.Picture, s => s.MapFrom(s => LocalizationMappers.MapLocalizedImage(s, language)))
                ;

            CreateMap<Step, StepVM>()
                .ReverseMap()
                ;

            CreateMap<Step, StepLightVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
                .ForMember(e => e.Content, s => s.MapFrom(s => LocalizationMappers.MapLocalizedContent(s, language)))
                .ForMember(e => e.Picture, s => s.MapFrom(s => (s.Picture != null ? $"/{s.Picture}" : null)))
                ;

            CreateMap<Configuration, ConfigurationVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => language == "ar" ? s.ArName : s.EnName))
                .ForMember(e => e.MetaDescription,
                    s => s.MapFrom(s => language == "ar" ? s.ArMetaDescription : s.EnMetaDescription))
                .ForMember(e => e.Keywords, s => s.MapFrom(s => language == "ar" ? s.ArKeywords : s.EnKeywords))
                .ForMember(e => e.SocialPicture,
                    s => s.MapFrom(s => s.SocialPicture != null ? $"{Config.ImageflowS3Key}/{s.SocialPicture}" : null))
                ;

            CreateMap<Block, BlockVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => language == "ar" ? s.ArName : s.EnName))
                .ForMember(e => e.Content, s => s.MapFrom(s => language == "ar" ? s.ArContent : s.EnContent))
                .ForMember(e => e.Picture,
                    s => s.MapFrom(s =>
                        language == "ar"
                            ? (s.ArPicture != null ? $"{Config.ImageflowS3Key}{s.ArPicture}" : null)
                            : (s.EnPicture != null ? $"{Config.PictureBaseURL}{s.EnPicture}" : null)))
                ;

            CreateMap<Block, BlockLightVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
                .ForMember(e => e.Description,
                    s => s.MapFrom(s => LocalizationMappers.MapLocalizedDescription(s, language)))
                .ForMember(e => e.Content, s => s.MapFrom(s => LocalizationMappers.MapLocalizedContent(s, language)))
                .ForMember(e => e.Picture, s => s.MapFrom(s => LocalizationMappers.MapLocalizedImage(s, language)))
                ;


            CreateMap<ApplicationUser, UserEditInfoViewModel>()
                ;

            CreateMap<Country, CountryLightVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)));

            ;
            CreateMap<Country, CountryVM>();
            CreateMap<Lead, LeadLightVM>()
                .ForMember(e => e.CountryName,
                    s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s.Country, language)))
                .ForMember(e => e.CityName, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s.City, language)))
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ForMember(e => e.Picture,
                    s => s.MapFrom(s => s.Picture != null ? Config.ImageflowS3Key + s.Picture : null))
                .ForMember(e => e.IsPartner, s => s.MapFrom(s => s.Partner != null))
                ;
            CreateMap<Lead, LeadVM>().ReverseMap()
                ;


            CreateMap<PartnerLightVM, Partner>().ReverseMap()
                .ForMember(e => e.LeadName, s => s.MapFrom(s => s.Lead != null ? s.Lead.FullName : null))
                .ForMember(e => e.Mobile, s => s.MapFrom(s => s.Lead != null ? s.Lead.Mobile : null))
                .ForMember(e => e.Email, s => s.MapFrom(s => s.Lead != null ? s.Lead.Email : null))
                .ForMember(e => e.Location, s => s.MapFrom(s => s.Lead != null ? s.Lead.Location : null))
                .ForMember(e => e.Address, s => s.MapFrom(s => s.Lead != null ? s.Lead.Address : null))
                .ForMember(e => e.Picture,
                    s => s.MapFrom(s => s.Lead.Picture != null ? Config.ImageflowS3Key + s.Lead.Picture : null))
                .ForMember(e => e.CompanyName, s => s.MapFrom(s => s.Lead != null ? s.Lead.CompanyName : null))
                ;

            CreateMap<Partner, PartnerVM>().ReverseMap()
                ;

            CreateMap<Group, GroupVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ReverseMap();
            CreateMap<Group, GroupLightVM>().ReverseMap()
                ;


            CreateMap<Record, RecordVM>()
                .ForMember(e => e.InvoiceItemWithRecordId,
                    s => s.MapFrom(s => s.InvoiceItemWithRecord != null ? s.InvoiceItemWithRecord.Id : 0))
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ForMember(e => e.RecordExist,
                    s => s.MapFrom(s =>
                        (s.RelatedPicture != null && s.RelatedPicture.Count > 0) ||
                        (s.RecordVideo != null && s.RecordVideo.Count > 0) || !string.IsNullOrWhiteSpace(s.RecordSRC) ||
                        !string.IsNullOrWhiteSpace(s.RecordURLLink)))
                .ForMember(e => e.RecordLink, s => s.MapFrom(s => s.RecordLink))
                .ForMember(e => e.RecordSRC, s => s.MapFrom(s => s.RecordSRC))
                .ForMember(e => e.HasImages, s => s.MapFrom(s => s.RelatedPicture != null && s.RelatedPicture.Any()))
                .ForMember(e => e.ImagesCount,
                    s => s.MapFrom(s => s.RelatedPicture != null ? s.RelatedPicture.Count() : 0))
                // .ForMember(e => e.Master,
                //     s => s.MapFrom(s =>
                //         s.InvoiceItemWithRecord != null && s.InvoiceItemWithRecord.InvoiceItem != null &&
                //         s.InvoiceItemWithRecord.InvoiceItem.Invoice != null &&
                //         s.InvoiceItemWithRecord.InvoiceItem.Invoice.Master))
                //
                .ForMember(e => e.HasLink, s => s.MapFrom(s => s.RecordURLLink != null))
                .ForMember(e => e.HasVideos, s => s.MapFrom(s => s.RecordVideo != null && s.RecordVideo.Any()))
                .ForMember(e => e.VideosCount, s => s.MapFrom(s => s.RecordVideo != null ? s.RecordVideo.Count() : 0))
                
                .ForMember(e => e.AllowToEdit, s => s.MapFrom(s => s.ExpirationDate != null && s.ExpirationDate > DateTime.Now))
                .ReverseMap();

            CreateMap<Product, ProductVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ForMember(e => e.GroupPrices, s => s.MapFrom(s => s.ProductPrices != null ? s.ProductPrices.Count : 0))
                .ForMember(e => e.CategoryName,
                    s => s.MapFrom(s =>
                        s.Category != null ? LocalizationMappers.MapLocalizedName(s.Category, language) : null))
                .ForMember(e => e.TemplateName,
                    s => s.MapFrom(s =>
                        s.Template != null ? LocalizationMappers.MapLocalizedName(s.Template, language) : null))
                .ReverseMap();

            CreateMap<ProductPrice, ProductPriceVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ReverseMap();


            CreateMap<Warehouse, WarehouseVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ForMember(e => e.CityName, s => s.MapFrom(s => s.City != null ? s.City.EnName : null))
                .ReverseMap();


            CreateMap<WarehouseItem, WarehouseItemVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ForMember(e => e.ProductName,
                    s => s.MapFrom(s =>
                        s.Product != null ? s.Product.EnName : null))
                .ForMember(e => e.ProductPicture, s => s.MapFrom(s => s.Product != null ? s.Product.Picture : null))
                .ForMember(e => e.TimeLimit,
                    s => s.MapFrom(s =>
                        s.Product != null && s.Product.ProductSetting != null ? s.Product.ProductSetting.TimeLimit : 0))
                ;

            CreateMap<WarehouseItem, WarehouseItemDatatable>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy.Email))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy.Email))
                .ForMember(e => e.ProductName, s => s.MapFrom(s => s.Product.EnName))
                .ForMember(e => e.ProductPicture,
                    s => s.MapFrom(s =>
                        !string.IsNullOrWhiteSpace(s.Product.Picture)
                            ? Config.ImageflowS3Key + s.Product.Picture
                            : null))
                ;

            CreateMap<WarehouseItemVM, WarehouseItem>();


            CreateMap<Product, ProductListVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
                .ReverseMap();


            CreateMap<WarehouseProductGenerateQRCodeRequest, WarehouseProductGenerateQRCodeRequestVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ReverseMap();

            CreateMap<Invoice, InvoiceVM>()
                .ForMember(e => e.CreatedByName,
                    s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName,
                    s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ForMember(e => e.PartnerName,
                    s => s.MapFrom(s => s.Partner != null && s.Partner.Lead != null ? s.Partner.Lead.FullName : null))
                .ForMember(e => e.WarehouseName, s => s.MapFrom(s => s.Warehouse != null ? s.Warehouse.Name : null))
                .ForMember(e => e.ReferenceInvoiceNumber,
                    s => s.MapFrom(s => s.ReferenceInvoice != null ? s.ReferenceInvoice.InvoiceNumber : null))
                .ForMember(e => e.ItemsCount, s => s.MapFrom(s => s.Items != null ? s.Items.Count : 0))
                ;

            CreateMap<InvoiceVM, Invoice>();


            CreateMap<Invoice, InvoiceTransactionVM>()
                .ForMember(e => e.InvoiceId, s => s.MapFrom(s => s.Id))
                .ForMember(e => e.WarehouseId, s => s.MapFrom(s => s.WarehouseId))
                .ForMember(e => e.Status, s => s.MapFrom(s => s.InvoiceStatus))
                .ForMember(e => e.PayType, s => s.MapFrom(s => s.InvoicePayType))
                .ForMember(e => e.TotalPrice, s => s.MapFrom(s => s.Total))
                ;

            CreateMap<Invoice, KeyValueVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => s.InvoiceNumber + "-" + s.InvoiceStatus.DisplayName()))
                ;

            CreateMap<InvoiceItem, InvoiceItemVM>()
                .ForMember(e => e.CreatedByName,
                    s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName,
                    s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ForMember(e => e.ProductName,
                    s => s.MapFrom(s =>
                        s.WarehouseItem != null && s.WarehouseItem.Product != null
                            ? s.WarehouseItem.Product.EnName
                            : null))
                .ForMember(e => e.InvoiceStatus,
                    s => s.MapFrom(s => s.Invoice != null ? s.Invoice.InvoiceStatus : InvoiceStatus.RequestToSell))
                ;

            CreateMap<InvoiceItem, InvoiceItemDatatableVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy.Email))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy.Email))
                .ForMember(e => e.ProductName,
                    s => s.MapFrom(s => s.WarehouseItem.Product.EnName + " - " + s.ProductPrice.Name))
                .ForMember(e => e.InvoiceStatus, s => s.MapFrom(s => s.Invoice.InvoiceStatus))
                ;
            CreateMap<InvoiceItemVM, InvoiceItem>();


            CreateMap<Category, CategoryVM>()
                .ForMember(e => e.CreatedByName,
                    s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName,
                    s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                ;

            CreateMap<CategoryVM, Category>();
            CreateMap<Category, CategoryListVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
                ;


            CreateMap<IdentityResult, IdentityResultViewModel>()
                .ReverseMap();

            CreateMap<Feedback, FeedbackDataTable>()
                ;

            CreateMap<SMSProvider, Configuration>()
                .ReverseMap();

            CreateMap<InvoiceTransaction, CreateInvoiceTransactionVM>()
                .ReverseMap();

            CreateMap<InvoiceForPayVM, InvoiceTransaction>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.PaidAmount))
                .ForMember(dest => dest.CreatedById, opt => opt.MapFrom(src => src.CreatedById))
                .ForMember(dest => dest.InvoiceId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type))
                .ForMember(dest => dest.CreatedOnUtc, opt => opt.MapFrom(src => Extantion.AddUtcTime()))
                .ForMember(dest => dest.UpdatedOnUtc, opt => opt.MapFrom(src => Extantion.AddUtcTime()));

            CreateMap<InvoiceTransaction, InvoiceTransactionTableVM>()
                .ForMember(e => e.Type, s => s.MapFrom(s => s.Type.ToString()))
                .ForMember(e => e.CreatedBy, s => s.MapFrom(s => s.CreatedBy.UserInfo.FullName))
                .ReverseMap();


            CreateMap<MaterialCategory, MaterialCategoryVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ForMember(e => e.ParentMaterialCategoryName,
                    s => s.MapFrom(s => s.ParentMaterialCategory != null ? s.ParentMaterialCategory.EnName : null))
                .ReverseMap();


            CreateMap<MaterialCategory, MaterialCategoryLightVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
                .ReverseMap();


            CreateMap<MaterialItem, MaterialItemVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ForMember(e => e.MaterialCategoryName,
                    s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s.MaterialCategory, language)))
                .ReverseMap();

            CreateMap<MaterialItemSubject, MaterialItemSubjectVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ForMember(e => e.LanguageName, s => s.MapFrom(s => s.Language != null ? s.Language.EnName : null))
                .ReverseMap();


            CreateMap<Language, LanguageVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ReverseMap();

            CreateMap<Language, LanguageLightVM>()
                .ForMember(e => e.Name, s => s.MapFrom(s => LocalizationMappers.MapLocalizedName(s, language)))
                .ReverseMap();

            CreateMap<Template, TemplateVM>()
                .ForMember(e => e.CreatedByName, s => s.MapFrom(s => s.CreatedBy != null ? s.CreatedBy.Email : null))
                .ForMember(e => e.UpdatedByName, s => s.MapFrom(s => s.UpdatedBy != null ? s.UpdatedBy.Email : null))
                .ForMember(e => e.MaterialCategoryName,
                    s => s.MapFrom(s => s.MaterialCategory != null ? s.MaterialCategory.EnName : null))
                .ForMember(e => e.MaterialItemName,
                    s => s.MapFrom(s => s.MaterialItem != null ? s.MaterialItem.EnName : null))
                .ReverseMap();


            CreateMap<Error, ErrorVM>()
                .ReverseMap();

            CreateMap<InvoiceTransaction, InvoiceTransaction>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.InvoiceId, opt => opt.Ignore())
                ;

            CreateMap<Invoice, DeductTransactionVM>()
                .ForMember(dest => dest.InvoiceId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.WarehouseId, opt => opt.MapFrom(src => src.WarehouseId))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.InvoiceStatus))
                .ForMember(dest => dest.PayType, opt => opt.MapFrom(src => src.InvoicePayType))
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedById))
                ;

            CreateMap<DeductTransactionVM, InvoiceTransaction>()
                .ForMember(dest => dest.InvoiceId, opt => opt.MapFrom(src => src.InvoiceId))
                .ForMember(dest => dest.Note, opt => opt.MapFrom(src => src.Note))
                .ForMember(dest => dest.CreatedById, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.AmounToDeduct))
                .ForMember(dest => dest.CreatedBy, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedOnUtc, opt => opt.MapFrom(src => Extantion.AddUtcTime()))
                .ForMember(dest => dest.UpdatedOnUtc, opt => opt.MapFrom(src => Extantion.AddUtcTime()))
                ;


            CreateMap<Invoice, InvoiceDatatableVM>()
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.Email))
                .ForMember(dest => dest.UpdatedByName, opt => opt.MapFrom(src => src.UpdatedBy.Email))
                .ForMember(dest => dest.PartnerName, opt => opt.MapFrom(src => src.Partner.Lead.FullName))
                .ForMember(dest => dest.WarehouseName, opt => opt.MapFrom(src => src.Warehouse.Name))
                .ForMember(dest => dest.ReferenceInvoiceNumber,
                    opt => opt.MapFrom(src => src.ReferenceInvoice.InvoiceNumber))
                .ForMember(dest => dest.ItemsCount, opt => opt.MapFrom(src => src.Items.Select(c => c.Id).Count()))
                .ForMember(dest => dest.InvoiceStatusValue, opt => opt.MapFrom(src => (int)src.InvoiceStatus))
                .ForMember(dest => dest.InvoiceStatusName, opt => opt.MapFrom(src => src.InvoiceStatus.ToString()))
                .ForMember(dest => dest.InvoicePayTypeValue, opt => opt.MapFrom(src => (int)src.InvoicePayType))
                .ForMember(dest => dest.InvoicePayTypeName, opt => opt.MapFrom(src => src.InvoicePayType.ToString()))
                .ForMember(dest => dest.InvoiceStepValue, opt => opt.MapFrom(src => (int)src.InvoiceStep))
                .ForMember(dest => dest.InvoiceStepName, opt => opt.MapFrom(src => src.InvoiceStep.ToString()))
                .ForMember(dest => dest.DeliveryDate, opt => opt.MapFrom(src => src.DeliveryDate.ToShortDateString()))
                ;

            CreateMap<ApplicationRole, RoleVM>()
                .ReverseMap()
                ;
            CreateMap<WarehouseTreasuryTransaction, TreasuryTransactionVM>()
                .ForMember(dest => dest.InvoiceId, opt => opt.MapFrom(src => src.InvoiceId))
                .ForMember(dest => dest.WarehouseId, opt => opt.MapFrom(src => src.WarehouseId))
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
                .ForMember(dest => dest.LastBalance, opt => opt.MapFrom(src => src.LastBalance))
                .ForMember(dest => dest.TreasuryTransactionType, opt => opt.MapFrom(src => src.TreasuryTransactionType))
                .ForMember(dest => dest.CreatedById, opt => opt.MapFrom(src => src.CreatedBy.UserInfo.FullName))
                ;

            CreateMap<ApplicationUser, UserDetailsVM>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.UserInfo.FullName))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.UserInfo.FirstName))
                .ForMember(dest => dest.SecondName, opt => opt.MapFrom(src => src.UserInfo.SecondName))
                .ForMember(dest => dest.ThirdName, opt => opt.MapFrom(src => src.UserInfo.ThirdName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.UserInfo.LastName))
                .ForMember(dest => dest.Picture, opt => opt.MapFrom(src => src.UserInfo.Picture))
                .ForMember(dest => dest.Mobile, opt => opt.MapFrom(src => src.UserInfo.Mobile))
                .ForMember(dest => dest.Roles,
                    opt => opt.MapFrom(src => string.Join(" / ", src.UserRoles.Select(c => c.Role.Name))))
                .ForMember(dest => dest.IsSales,
                    opt => opt.MapFrom(src => src.UserRoles.Any(c => c.Role.Name == nameof(Roles.Sales))))
                ;


            CreateMap<ExpenseVM, Expense>()
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
                .ForMember(dest => dest.Reason, opt => opt.MapFrom(src => src.Reason))
                .ForMember(dest => dest.Transactiontype, opt => opt.MapFrom(src => src.Transactiontype))
                .ForMember(dest => dest.SaLesId, opt => opt.MapFrom(src => src.SaLesId))
                .ForMember(dest => dest.CreatedById, opt => opt.MapFrom(src => src.CreatedById))
                .ForMember(dest => dest.CreatedOnUtc, opt => opt.MapFrom(src => Extantion.AddUtcTime()))
                .ForMember(dest => dest.UpdatedOnUtc, opt => opt.MapFrom(src => Extantion.AddUtcTime()))
                ;
            CreateMap<Expense, ExpenseVM>()
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
                .ForMember(dest => dest.Reason, opt => opt.MapFrom(src => src.Reason))
                .ForMember(dest => dest.Transactiontype, opt => opt.MapFrom(src => src.Transactiontype))
                .ForMember(dest => dest.SaLesId, opt => opt.MapFrom(src => src.SaLesId))
                ;

            CreateMap<LoginHistoryVM, LoginHistory>()
                .ForMember(dest => dest.CreatedOnUtc, opt => opt.MapFrom(src => Extantion.AddUtcTime()))
                ;

            CreateMap<LoginHistory, LoginHistoryDatatable>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status.ToString()))
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.User.UserInfo.FullName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
                ;

            CreateMap<StakeHolderTransaction, StakeHolderTransactionVM>()
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
                .ForMember(dest => dest.Reason, opt => opt.MapFrom(src => src.Reason))
                .ForMember(dest => dest.Transactiontype, opt => opt.MapFrom(src => src.Transactiontype))
                .ForMember(dest => dest.StakeHolderId, opt => opt.MapFrom(src => src.StakeHolderId))
                ;
            CreateMap<StakeHolderTransactionVM, StakeHolderTransaction>()
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
                .ForMember(dest => dest.Reason, opt => opt.MapFrom(src => src.Reason))
                .ForMember(dest => dest.Transactiontype, opt => opt.MapFrom(src => src.Transactiontype))
                .ForMember(dest => dest.StakeHolderId, opt => opt.MapFrom(src => src.StakeHolderId))
                ;

            CreateMap<Domain.Models.Constants.TransactionType, EnumKeyValueVM>()
                .ForMember(dest => dest.Key, opt => opt.MapFrom(src => (int)src))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.ToString()))
                ;
            CreateMap<TreasuryTransactionFrom, EnumKeyValueVM>()
                .ForMember(dest => dest.Key, opt => opt.MapFrom(src => (int)src))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.ToString()))
                ;

            CreateMap<RequestStatus, EnumKeyValueVM>()
                .ForMember(dest => dest.Key, opt => opt.MapFrom(src => (int)src))
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.ToString()))
                ;

            CreateMap<TreasuryTransaction, TreasuryTransactionDatatableVM>()
                .ForMember(dest => dest.CreatedBy, opt => opt.MapFrom(src => src.CreatedBy.Email))
                .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy.Email))
                .ForMember(dest => dest.TreasuryTransactionType, opt => opt.MapFrom(src => src.TreasuryTransactionType))
                .ForMember(dest => dest.TreasuryTransactionFrom, opt => opt.MapFrom(src => src.TreasuryTransactionFrom))
                ;
            CreateMap<Treasury, TreasuryInfoVM>()
                ;


            CreateMap<StakeHolderTransaction, StakeholderTransactionDatatable>()
                .ForMember(dest => dest.Transactiontype, opt => opt.MapFrom(src => src.Transactiontype))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.UpdatedBy, opt => opt.MapFrom(src => src.UpdatedBy.Email))
                ;

            CreateMap<Category, CategoryDatatableVM>()
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.Email))
                .ForMember(dest => dest.UpdatedByName, opt => opt.MapFrom(src => src.UpdatedBy.Email))
                .ForMember(dest => dest.EnglishName, opt => opt.MapFrom(src => src.EnName))
                .ForMember(dest => dest.ArabicName, opt => opt.MapFrom(src => src.ArName))
                .ForMember(dest => dest.Hidden, opt => opt.MapFrom(src => src.Hidden))
                .ForMember(e => e.picture,
                    s => s.MapFrom(s =>
                        !string.IsNullOrWhiteSpace(s.Picture) ? Config.ImageflowS3Key + s.Picture : null))
                .ForMember(dest => dest.displayorder, opt => opt.MapFrom(src => src.DisplayOrder))
                .ForMember(dest => dest.CreatedOnUtc,
                    opt => opt.MapFrom(src => src.CreatedOnUtc.ToString("dd/MM/yyyy HH:mm:ss")))
                .ForMember(dest => dest.UpdatedOnUtc,
                    opt => opt.MapFrom(src => src.CreatedOnUtc.ToString("dd/MM/yyyy HH:mm:ss")))
                ;


            CreateMap<Warehouse, WareHouseDatatableVM>()
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.Email))
                .ForMember(dest => dest.UpdatedByName, opt => opt.MapFrom(src => src.UpdatedBy.Email))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City.EnName))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.Hidden, opt => opt.MapFrom(src => src.Hidden))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Address))
                .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.Available, opt => opt.MapFrom(src => src.Available))
                .ForMember(dest => dest.Reserved, opt => opt.MapFrom(src => src.Reserved))
                .ForMember(dest => dest.Sold, opt => opt.MapFrom(src => src.Sold))
                .ForMember(dest => dest.Damaged, opt => opt.MapFrom(src => src.Damaged))
                .ForMember(dest => dest.Orders, opt => opt.MapFrom(src => src.Orders))
                .ForMember(dest => dest.Requests, opt => opt.MapFrom(src => src.Requests))
                .ForMember(dest => dest.ApprovedRequests, opt => opt.MapFrom(src => src.ApprovedRequests))
                .ForMember(dest => dest.PendingRequests, opt => opt.MapFrom(src => src.PendingRequests))
                .ForMember(dest => dest.CanceledRequests, opt => opt.MapFrom(src => src.CanceledRequests))
                .ForMember(dest => dest.displayorder, opt => opt.MapFrom(src => src.DisplayOrder))
                .ForMember(dest => dest.CreatedOnUtc,
                    opt => opt.MapFrom(src => src.CreatedOnUtc.ToString("dd/MM/yyyy HH:mm:ss")))
                .ForMember(dest => dest.UpdatedOnUtc,
                    opt => opt.MapFrom(src => src.CreatedOnUtc.ToString("dd/MM/yyyy HH:mm:ss")))
                ;

            CreateMap<Expense, ExpenseDataTableVM>()
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.Email))
                .ForMember(dest => dest.UpdatedByName, opt => opt.MapFrom(src => src.UpdatedBy.Email))
                .ForMember(dest => dest.Reason, opt => opt.MapFrom(src => src.Reason))
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
                .ForMember(dest => dest.Sales, opt => opt.MapFrom(src => src.SaLes.Email))
                .ForMember(dest => dest.TransactionType, opt => opt.MapFrom(src => src.Transactiontype))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.displayorder, opt => opt.MapFrom(src => src.DisplayOrder))
                .ForMember(dest => dest.CreatedOnUtc,
                    opt => opt.MapFrom(src => src.CreatedOnUtc.ToString("dd/MM/yyyy HH:mm:ss")))
                .ForMember(dest => dest.UpdatedOnUtc,
                    opt => opt.MapFrom(src => src.CreatedOnUtc.ToString("dd/MM/yyyy HH:mm:ss")))
                ;

            CreateMap<WarehouseTreasuryTransaction, WareHouseTransDataTableVM>()
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy))
                .ForMember(dest => dest.LastBalance, opt => opt.MapFrom(src => src.LastBalance))
                .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount))
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.Email))
                .ForMember(dest => dest.TransactionType, opt => opt.MapFrom(src => src.TreasuryTransactionType))
                .ForMember(dest => dest.TransactionFrom, opt => opt.MapFrom(src => src.TreasuryTransactionFrom))
                ;

            CreateMap<Product, ProductDataTableVM>()
                .ForMember(dest => dest.CreatedByName, opt => opt.MapFrom(src => src.CreatedBy.Email))
                .ForMember(dest => dest.UpdatedByName, opt => opt.MapFrom(src => src.UpdatedBy.Email))
                .ForMember(dest => dest.EnglishName, opt => opt.MapFrom(src => src.EnName))
                .ForMember(dest => dest.ArabicName, opt => opt.MapFrom(src => src.ArName))
                .ForMember(dest => dest.Hidden, opt => opt.MapFrom(src => src.Hidden))
                .ForMember(e => e.Category,
                    s => s.MapFrom(s =>
                        s.Category != null ? LocalizationMappers.MapLocalizedName(s.Category, language) : null))
                .ForMember(e => e.picture,
                    s => s.MapFrom(s =>
                        !string.IsNullOrWhiteSpace(s.Picture) ? Config.ImageflowS3Key + s.Picture : null))
                .ForMember(e => e.DesignTemplatePDF,
                    s => s.MapFrom(s =>
                        !string.IsNullOrWhiteSpace(s.DesignTemplatePDF)
                            ? Config.PictureBaseURL + s.DesignTemplatePDF
                            : null))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.Template, opt => opt.MapFrom(src => src.UseTemplate))
                .ForMember(dest => dest.Reserved, opt => opt.MapFrom(src => src.Reserved))
                .ForMember(dest => dest.Sold, opt => opt.MapFrom(src => src.Sold))
                .ForMember(e => e.GroupPrices, s => s.MapFrom(s => s.ProductPrices != null ? s.ProductPrices.Count : 0))
                .ForMember(dest => dest.Damaged, opt => opt.MapFrom(src => src.Damaged))
                .ForMember(dest => dest.displayorder, opt => opt.MapFrom(src => src.DisplayOrder))
                .ForMember(dest => dest.CreatedOnUtc,
                    opt => opt.MapFrom(src => src.CreatedOnUtc.ToString("dd/MM/yyyy HH:mm:ss")))
                .ForMember(dest => dest.UpdatedOnUtc,
                    opt => opt.MapFrom(src => src.CreatedOnUtc.ToString("dd/MM/yyyy HH:mm:ss")))
                ;
            CreateMap<Domain.Models.City.City, SelectListItem>()
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.EnName));

            CreateMap<Domain.Models.Country.Country, SelectListItem>()
                .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Text, opt => opt.MapFrom(src => src.EnName));


            CreateMap<WarehouseTreasury, WarehouseTreasuryDetailsVM>()
                ;

            CreateMap<Invoice, InvoiceTransactionInfoVM>()
                .ForMember(dest => dest.Transactions,
                    opt => opt.MapFrom(src =>
                        src.InvoiceTransactions.Where(s => !s.Deleted).OrderByDescending(s => s.CreatedOnUtc)))
                ;

            CreateMap<Invoice, InvoiceForPayVM>()
                ;

            CreateMap<Invoice, InvoicePaymentSummaryVM>()
                ;

            CreateMap<ExpenseVM, ExpenseTransactionVM>()
                ;

            CreateMap<FeedbackDTO, Feedback>()
                ;
            CreateMap<DistributorSettingVM, Distributor>();
            CreateMap<RecordPicture, RecordPictureVM>()
                .ForMember(e => e.Image,
                    s => s.MapFrom(s => !string.IsNullOrWhiteSpace(s.Image) ? Config.ImageflowS3Key + s.Image : null))
                ;


            CreateMap<RecordVideo, RecordVideoVM>()
                .ForMember(e => e.Image,
                    s => s.MapFrom(s => !string.IsNullOrWhiteSpace(s.Image) ? Config.ImageflowS3Key + s.Image : null))
                .ForMember(e => e.Video,
                    s => s.MapFrom(s => !string.IsNullOrWhiteSpace(s.Image) ? Config.PictureBaseURL + s.Video : null))
                .ForMember(e => e.CompressedVideo,
                    s => s.MapFrom(s =>
                        !string.IsNullOrWhiteSpace(s.Image) ? Config.PictureBaseURL + s.CompressedVideo : null))
                ;


            CreateMap<ProductSetting, ProductSettingVM>()
                .ReverseMap()
                ;
            

            CreateMap<RecordSetting, RecordSettingVM>()
                .ReverseMap()
                ;
        }

        private static string GetTypes(List<RecordType> types)
        {
            var dayNames = types
                .Select(day => day.ToString());
            return string.Join(',', dayNames);
        }
    }
}