using Data.Context;
using Data.IRepository.Base;
using Data.Repository.Base;
using Domain.Models;
using Domain.Models.Banner;
using Domain.Models.Category;
using Domain.Models.City;
using Domain.Models.Country;
using Domain.Models.Distributor;
using Domain.Models.Error;
using Domain.Models.Expenses;
using Domain.Models.Group;
using Domain.Models.Invoice;
using Domain.Models.InvoiceTransactions;
using Domain.Models.Language;
using Domain.Models.Lead;
using Domain.Models.Logins;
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


namespace Data.UnitOfWork
{
    public sealed class UnitOfWork : UnitOfWorkBase
    {
        private readonly ReadDBContext _readCtx;
        //private readonly ICacheInterface cache;
        private readonly WriteDbContext _writeCtx;

        public UnitOfWork(WriteDbContext writeCtx, ReadDBContext readCtx) : base(writeCtx)
        {
            _writeCtx = writeCtx;
            _readCtx = readCtx;
        }
        #region Block
        private IRepositoryBase<Block, int> _blockRepository;

        public IRepositoryBase<Block, int> BlockRepository
        {
            get
            {
                if (_blockRepository == null)
                    _blockRepository = new RepositoryBase<Block, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _blockRepository;
            }
        }
        #endregion

        #region Feedback
        private IRepositoryBase<Feedback, int> _feedbackRepository;

        public IRepositoryBase<Feedback, int> FeedbackRepository
        {

            get
            {
                if (_feedbackRepository == null)
                    _feedbackRepository = new RepositoryBase<Feedback, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _feedbackRepository;
            }
        }


        private IRepositoryBase<PartnerRegistration, int> _PartnerRegistrationRepository;

        public IRepositoryBase<PartnerRegistration, int> PartnerRegistrationRepository
        {

            get
            {
                if (_PartnerRegistrationRepository == null)
                    _PartnerRegistrationRepository = new RepositoryBase<PartnerRegistration, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _PartnerRegistrationRepository;
            }
        }

        #endregion

        #region Configuration
        private IRepositoryBase<Configuration, int> _configurationRepository;

        public IRepositoryBase<Configuration, int> ConfigurationRepository
        {

            get
            {
                if (_configurationRepository == null)
                    _configurationRepository = new RepositoryBase<Configuration, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _configurationRepository;
            }
        }
        #endregion

        #region ApiClient

        private IRepositoryBase<ApiClient, int> _apiClientRepository;

        public IRepositoryBase<ApiClient, int> ApiClientRepository
        {

            get
            {
                if (_apiClientRepository == null)
                    _apiClientRepository = new RepositoryBase<ApiClient, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _apiClientRepository;
            }
        }

        #endregion

        #region City

        private IRepositoryBase<City, int> _cityRepository;

        public IRepositoryBase<City, int> CityRepository
        {
            get
            {
                if (_cityRepository == null)
                    _cityRepository = new RepositoryBase<City, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _cityRepository;
            }
        }




        private IRepositoryBase<Banner, int> _bannerRepository;

        public IRepositoryBase<Banner, int> BannerRepository
        {
            get
            {
                if (_bannerRepository == null)
                    _bannerRepository = new RepositoryBase<Banner, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _bannerRepository;
            }
        }


        private IRepositoryBase<Step, int> _StepRepository;

        public IRepositoryBase<Step, int> StepRepository
        {
            get
            {
                if (_StepRepository == null)
                    _StepRepository = new RepositoryBase<Step, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _StepRepository;
            }
        }



        #endregion

        #region Language

        private IRepositoryBase<Language, int> _languageRepository;

        public IRepositoryBase<Language, int> LanguageRepository
        {
            get
            {
                if (_languageRepository == null)
                    _languageRepository = new RepositoryBase<Language, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _languageRepository;
            }
        }

        #endregion

        #region Log

        private IRepositoryBase<Log, int> _logRepository;

        public IRepositoryBase<Log, int> LogRepository
        {
            get
            {
                if (_logRepository == null)
                    _logRepository = new RepositoryBase<Log, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _logRepository;
            }
        }

        #endregion


        #region Country

        private IRepositoryBase<Country, int> _countryRepository;

        public IRepositoryBase<Country, int> CountryRepository
        {
            get
            {
                if (_countryRepository == null)
                    _countryRepository = new RepositoryBase<Country, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _countryRepository;
            }
        }


        private IRepositoryBase<AboutUs, int> _AboutUsRepository;

        public IRepositoryBase<AboutUs, int> AboutUsRepository
        {
            get
            {
                if (_AboutUsRepository == null)
                    _AboutUsRepository = new RepositoryBase<AboutUs, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _AboutUsRepository;
            }
        }


        #endregion

        #region Lead

        private IRepositoryBase<Lead, int> _leadRepository;
        public IRepositoryBase<Lead, int> LeadRepository
        {
            get
            {
                if (_leadRepository == null)
                    _leadRepository = new RepositoryBase<Lead, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _leadRepository;
            }
        }

        #endregion


        #region Distributor

        private IRepositoryBase<Distributor, int> _distributorRepository;
        public IRepositoryBase<Distributor, int> DistributorRepository
        {
            get
            {
                if (_distributorRepository == null)
                    _distributorRepository = new RepositoryBase<Distributor, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _distributorRepository;
            }
        }

        #endregion


        #region DistributorClient

        private IRepositoryBase<DistributorClient, int> _distributorClientRepository;
        public IRepositoryBase<DistributorClient, int> DistributorClientRepository
        {
            get
            {
                if (_distributorClientRepository == null)
                    _distributorClientRepository = new RepositoryBase<DistributorClient, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _distributorClientRepository;
            }
        }

        #endregion

        #region DistributorClient

        private IRepositoryBase<UserQrCode, int> _userQrCodeRepository;
        public IRepositoryBase<UserQrCode, int> UserQrCodeRepository
        {
            get
            {
                if (_userQrCodeRepository == null)
                    _userQrCodeRepository = new RepositoryBase<UserQrCode, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _userQrCodeRepository;
            }
        }

        #endregion


        #region Partner

        private IRepositoryBase<Partner, int> _partnerRepository;
        public IRepositoryBase<Partner, int> PartnerRepository
        {
            get
            {
                if (_partnerRepository == null)
                    _partnerRepository = new RepositoryBase<Partner, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _partnerRepository;
            }
        }

        #endregion

        #region Group

        private IRepositoryBase<Group, int> _groupRepository;
        public IRepositoryBase<Group, int> GroupRepository
        {
            get
            {
                if (_groupRepository == null)
                    _groupRepository = new RepositoryBase<Group, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _groupRepository;
            }
        }

        #endregion

        #region Record

        private IRepositoryBase<Record, int> _recordRepository;
        public IRepositoryBase<Record, int> RecordRepository
        {
            get
            {
                if (_recordRepository == null)
                    _recordRepository = new RepositoryBase<Record, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _recordRepository;
            }
        }

        #endregion
        
        #region Record

        private IRepositoryBase<RecordSetting, int> _recordSettingRepository;
        public IRepositoryBase<RecordSetting, int> RecordSettingRepository
        {
            get
            {
                if (_recordSettingRepository == null)
                    _recordSettingRepository = new RepositoryBase<RecordSetting, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _recordSettingRepository;
            }
        }

        #endregion
        
        #region RecordPicture

        private IRepositoryBase<RecordPicture, int> _recordPicture;
        public IRepositoryBase<RecordPicture, int> RecordPictureRepository
        {
            get
            {
                if (_recordPicture == null)
                    _recordPicture = new RepositoryBase<RecordPicture, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _recordPicture;
            }
        }

        #endregion

        #region RecordVideo

        private IRepositoryBase<RecordVideo, int> _recordVideo;
        public IRepositoryBase<RecordVideo, int> RecordVideoRepository
        {
            get
            {
                if (_recordVideo == null)
                    _recordVideo = new RepositoryBase<RecordVideo, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _recordVideo;
            }
        }

        #endregion


        #region Product

        private IRepositoryBase<Product, int> _productRepository;
        public IRepositoryBase<Product, int> ProductRepository
        {
            get
            {
                if (_productRepository == null)
                    _productRepository = new RepositoryBase<Product, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _productRepository;
            }
        }
        
        
        private IRepositoryBase<ProductSetting, int> _productSettingRepository;
        public IRepositoryBase<ProductSetting, int> ProductSettingRepository
        {
            get
            {
                if (_productSettingRepository == null)
                    _productSettingRepository = new RepositoryBase<ProductSetting, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _productSettingRepository;
            }
        }

        #endregion


        #region ProductPrice

        private IRepositoryBase<ProductPrice, int> _productPriceRepository;
        public IRepositoryBase<ProductPrice, int> ProductPriceRepository
        {
            get
            {
                if (_productPriceRepository == null)
                    _productPriceRepository = new RepositoryBase<ProductPrice, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _productPriceRepository;
            }
        }

        #endregion



        #region Warehouse

        private IRepositoryBase<Warehouse, int> _WarehouseRepository;
        public IRepositoryBase<Warehouse, int> WarehouseRepository
        {
            get
            {
                if (_WarehouseRepository == null)
                    _WarehouseRepository = new RepositoryBase<Warehouse, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _WarehouseRepository;
            }
        }

        #endregion


        #region WarehouseItem

        private IRepositoryBase<WarehouseItem, int> _WarehouseItemRepository;
        public IRepositoryBase<WarehouseItem, int> WarehouseItemRepository
        {
            get
            {
                if (_WarehouseItemRepository == null)
                    _WarehouseItemRepository = new RepositoryBase<WarehouseItem, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _WarehouseItemRepository;
            }
        }

        #endregion


        #region WarehouseProductGenerateQRCodeRequest

        private IRepositoryBase<WarehouseProductGenerateQRCodeRequest, int> _WarehouseProductGenerateQRCodeRequestRepository;
        public IRepositoryBase<WarehouseProductGenerateQRCodeRequest, int> WarehouseProductGenerateQRCodeRequestRepository
        {
            get
            {
                if (_WarehouseProductGenerateQRCodeRequestRepository == null)
                    _WarehouseProductGenerateQRCodeRequestRepository = new RepositoryBase<WarehouseProductGenerateQRCodeRequest, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _WarehouseProductGenerateQRCodeRequestRepository;
            }
        }

        #endregion


        #region Invoice

        private IRepositoryBase<Invoice, int> _invoiceRepository;
        public IRepositoryBase<Invoice, int> InvoiceRepository
        {
            get
            {
                if (_invoiceRepository == null)
                    _invoiceRepository = new RepositoryBase<Invoice, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _invoiceRepository;
            }
        }

        #endregion


        #region InvoiceItem

        private IRepositoryBase<InvoiceItem, int> _invoiceItemRepository;
        public IRepositoryBase<InvoiceItem, int> InvoiceItemRepository
        {
            get
            {
                if (_invoiceItemRepository == null)
                    _invoiceItemRepository = new RepositoryBase<InvoiceItem, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _invoiceItemRepository;
            }
        }

        #endregion

        #region InvocieTransaction

        private IRepositoryBase<InvoiceTransaction, int> _invoiceTransactionRepository;
        public IRepositoryBase<InvoiceTransaction, int> invoiceTransactionRepository
        {
            get
            {
                if (_invoiceTransactionRepository == null)
                    _invoiceTransactionRepository = new RepositoryBase<InvoiceTransaction, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _invoiceTransactionRepository;
            }
        }

        #endregion



        #region Treasury

        private IRepositoryBase<Treasury, int> _treasuryRepository;
        public IRepositoryBase<Treasury, int> TreasuryRepository
        {
            get
            {
                if (_treasuryRepository == null)
                    _treasuryRepository = new RepositoryBase<Treasury, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _treasuryRepository;
            }
        }

        #endregion

        #region TreasuryTransaction

        private IRepositoryBase<TreasuryTransaction, int> _treasuryTransactions;
        public IRepositoryBase<TreasuryTransaction, int> TreasuryTransactions
        {
            get
            {
                if (_treasuryTransactions == null)
                    _treasuryTransactions = new RepositoryBase<TreasuryTransaction, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _treasuryTransactions;
            }
        }

        #endregion



        #region WarehouseTreasury

        private IRepositoryBase<WarehouseTreasury, int> _WarehouseTreasuryRepository;
        public IRepositoryBase<WarehouseTreasury, int> WarehouseTreasuryRepository
        {
            get
            {
                if (_WarehouseTreasuryRepository == null)
                    _WarehouseTreasuryRepository = new RepositoryBase<WarehouseTreasury, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _WarehouseTreasuryRepository;
            }
        }

        #endregion


        #region WarehouseTreasuryTransaction

        private IRepositoryBase<WarehouseTreasuryTransaction, int> _WarehouseTreasuryTransactionRepository;
        public IRepositoryBase<WarehouseTreasuryTransaction, int> WarehouseTreasuryTransactionRepository
        {
            get
            {
                if (_WarehouseTreasuryTransactionRepository == null)
                    _WarehouseTreasuryTransactionRepository = new RepositoryBase<WarehouseTreasuryTransaction, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _WarehouseTreasuryTransactionRepository;
            }
        }

        #endregion

        #region InvoiceItemWithRecord

        private IRepositoryBase<InvoiceItemWithRecord, int> _invoiceItemWithRecordRepository;
        public IRepositoryBase<InvoiceItemWithRecord, int> InvoiceItemWithRecordRepository
        {
            get
            {
                if (_invoiceItemWithRecordRepository == null)
                    _invoiceItemWithRecordRepository = new RepositoryBase<InvoiceItemWithRecord, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _invoiceItemWithRecordRepository;
            }
        }

        #endregion

        #region CategoryRepository

        private IRepositoryBase<Category, int> _categoryRepository;
        public IRepositoryBase<Category, int> CategoryRepository
        {
            get
            {
                if (_categoryRepository == null)
                    _categoryRepository = new RepositoryBase<Category, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _categoryRepository;
            }
        }

        #endregion


        #region MaterialCategory

        private IRepositoryBase<MaterialCategory, int> _materialCategoryRepository;
        public IRepositoryBase<MaterialCategory, int> MaterialCategoryRepository
        {
            get
            {
                if (_materialCategoryRepository == null)
                    _materialCategoryRepository = new RepositoryBase<MaterialCategory, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _materialCategoryRepository;
            }
        }

        #endregion

        #region MaterialItem

        private IRepositoryBase<MaterialItem, int> _materialItemRepository;
        public IRepositoryBase<MaterialItem, int> MaterialItemRepository
        {
            get
            {
                if (_materialItemRepository == null)
                    _materialItemRepository = new RepositoryBase<MaterialItem, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _materialItemRepository;
            }
        }

        #endregion


        #region MaterialItemSubject

        private IRepositoryBase<MaterialItemSubject, int> _materialItemSubjectRepository;
        public IRepositoryBase<MaterialItemSubject, int> MaterialItemSubjectRepository
        {
            get
            {
                if (_materialItemSubjectRepository == null)
                    _materialItemSubjectRepository = new RepositoryBase<MaterialItemSubject, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _materialItemSubjectRepository;
            }
        }

        #endregion
        
        #region Expense
        private IRepositoryBase<Expense, int> _expenses;
        public IRepositoryBase<Expense, int> Expenses
        {
            get
            {
                if (_expenses == null)
                    _expenses = new RepositoryBase<Expense, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _expenses;
            }
        }
        #endregion

        #region Template

        private IRepositoryBase<Template, int> _templateRepository;
        public IRepositoryBase<Template, int> TemplateRepository
        {
            get
            {
                if (_templateRepository == null)
                    _templateRepository = new RepositoryBase<Template, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _templateRepository;
            }
        }

        #endregion
        #region WarehouseTreasuryTransaction

        private IRepositoryBase<WarehouseTreasuryTransaction, int> _warehouseTreauryTransaction;
        public IRepositoryBase<WarehouseTreasuryTransaction, int> WarehouseTreauryTransaction
        {
            get
            {
                if (_warehouseTreauryTransaction == null)
                    _warehouseTreauryTransaction = new RepositoryBase<WarehouseTreasuryTransaction, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _warehouseTreauryTransaction;
            }
        }

        #endregion
        #region StakeHolderTransaction
        private IRepositoryBase<StakeHolderTransaction, int> _StakeHolderTransactions;
        public IRepositoryBase<StakeHolderTransaction, int> StakeHolderTransactions
        {
            get
            {
                if (_StakeHolderTransactions == null)
                    _StakeHolderTransactions = new RepositoryBase<StakeHolderTransaction, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _StakeHolderTransactions;
            }
        }
        #endregion
        #region Error

        private IRepositoryBase<Error, int> _errorRepository;
        public IRepositoryBase<Error, int> ErrorRepository
        {
            get
            {
                if (_errorRepository == null)
                    _errorRepository = new RepositoryBase<Error, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _errorRepository;
            }
        }

        #endregion
        #region LoginHistory

        private IRepositoryBase<LoginHistory, int> _loginHistory;
        public IRepositoryBase<LoginHistory, int> LoginHistory
        {
            get
            {
                if (_loginHistory == null)
                    _loginHistory = new RepositoryBase<LoginHistory, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _loginHistory;
            }
        }

        #endregion

        #region LoginTracks

        private IRepositoryBase<LoginTrack, int> _logintrack;
        public IRepositoryBase<LoginTrack, int> LoginTracks
        {
            get
            {
                if (_logintrack == null)
                    _logintrack = new RepositoryBase<LoginTrack, int>(writeCtx: _writeCtx, readCtx: _readCtx);
                return _logintrack;
            }
        }

        #endregion
        
        // private ICachedRepositoryBase<NewsLetter, int> _newsLetterRepository;
        //
        // public ICachedRepositoryBase<NewsLetter, int> NewsLetterRepository
        // {
        //
        //     get
        //     {
        //         if (_newsLetterRepository == null)
        //             _newsLetterRepository = new CachedRepositoryBase<NewsLetter, int>(writeCtx: _writeCtx, readCtx: _readCtx, cacheInterface: cache);
        //         return _newsLetterRepository;
        //     }
        // }
    }
}