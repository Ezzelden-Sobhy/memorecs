using Domain.Models;
using Domain.Models.Banner;
using Domain.Models.Base.Extentions;
using Domain.Models.Category;
using Domain.Models.City;
using Domain.Models.Country;
using Domain.Models.Error;
using Domain.Models.Expenses;
using Domain.Models.Group;
using Domain.Models.Invoice;
using Domain.Models.InvoiceTransactions;
using Domain.Models.Language;
using Domain.Models.Lead;
using Domain.Models.Logins;
using Domain.Models.LoginsHistory;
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
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;
using Domain.Models.Distributor;
using Domain.Models.ManageUser;

namespace Data.Context;

public class DbContext : IdentityDbContext<
    ApplicationUser, ApplicationRole, string,
    IdentityUserClaim<string>, ApplicationUserRole, IdentityUserLogin<string>,
    IdentityRoleClaim<string>, IdentityUserToken<string>>
{
    public DbContext()
    {

    }
    public DbContext(DbContextOptions options) : base(options)
    {

    }

    public DbSet<ApiClient> ApiClient { get; set; }

    public DbSet<Configuration> Configuration { get; set; }

    public DbSet<ErrorMessage> ErrorMessages { get; set; }
    public DbSet<Banner> Banners { get; set; }

    public DbSet<Log> Log { get; set; }
    public DbSet<Step> Steps { get; set; }
    public DbSet<AboutUs> AboutUs { get; set; }
    public DbSet<PartnerRegistration> PartnerRegistrations { get; set; }

    public DbSet<SNSSubscription> SNSSubscription { get; set; }

    public DbSet<Block> Blocks { get; set; }

    public DbSet<HomeBanner> HomeBanners { get; set; }

    public DbSet<Feedback> Feedbacks { get; set; }

    public DbSet<UserDevice> UserDevice { get; set; }

    public DbSet<CustomNotification> CustomNotifications { get; set; }

    public DbSet<UserNotification> UserNotification { get; set; }

    public DbSet<UserOTP> UserOTPs { get; set; }
    public DbSet<City> City { get; set; }
    public DbSet<Country> Country { get; set; }
    public DbSet<Lead> Lead { get; set; }
    public DbSet<Partner> Partner { get; set; }
    public DbSet<Group> Group { get; set; }
    public DbSet<Record> Record { get; set; }
    public DbSet<Product> Product { get; set; }
    public DbSet<ProductPrice> ProductPrice { get; set; }
    public DbSet<Warehouse> Warehouse { get; set; }
    public DbSet<WarehouseItem> WarehouseItem { get; set; }
    public DbSet<Invoice> Invoice { get; set; }
    public DbSet<InvoiceItem> InvoiceItem { get; set; }
    public DbSet<WarehouseProductGenerateQRCodeRequest> WarehouseProductGenerateQRCodeRequest { get; set; }


    public DbSet<WarehouseTreasury> WarehouseTreasury { get; set; }
    public DbSet<WarehouseTreasuryTransaction> WarehouseTreasuryTransaction { get; set; }
    public DbSet<Treasury> Treasury { get; set; }
    public DbSet<TreasuryTransaction> TreasuryTransaction { get; set; }
    public DbSet<InvoiceItemWithRecord> InvoiceItemWithRecord { get; set; }
    public DbSet<Category> Category { get; set; }
    public DbSet<InvoiceTransaction> InvoiceTransactions { get; set; }
    public DbSet<MaterialCategory> MaterialCategory { get; set; }
    public DbSet<MaterialItem> MaterialCategoryItem { get; set; }
    public DbSet<MaterialItemSubject> MaterialItemSubject { get; set; }
    public DbSet<Language> Language { get; set; }
    public DbSet<Template> Template { get; set; }
    public DbSet<Error> Error { get; set; }
    public DbSet<Expense> Expense { get; set; }
    public DbSet<LoginHistory> LoginsHistory { get; set; }

    public DbSet<StakeHolderTransaction> StakeHolderTransactions { get; set; }
    public DbSet<LoginTrack> LoginTracks { get; set; }
    public DbSet<Distributor> Distributor { get; set; }
    public DbSet<DistributorClient> DistributorClient { get; set; }
    public DbSet<UserQrCode> UserQrCode { get; set; }
    public DbSet<RecordPicture> RecordPicture { get; set; }
    public DbSet<RecordVideo> RecordVideo { get; set; }
    public DbSet<ProductSetting> ProductSetting { get; set; }
    public DbSet<RecordSetting> RecordSetting { get; set; }



    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.UseIdentityColumns();


        foreach (var relationship in builder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            relationship.DeleteBehavior = DeleteBehavior.Restrict;

        #region Global Deleted Filter

        Expression<Func<IModifyable, bool>> predicate = e => !e.Deleted; //non deleted shall only be retrived
        foreach (var modelType in builder.Model.GetEntityTypes())
        {
            if (!typeof(IModifyable).IsAssignableFrom(modelType.ClrType)) // the entity doesn't interface from IModifyable thus shall not adhere to soft deleting
                continue;

            var parameter = Expression.Parameter(modelType.ClrType); //converts the model into a type parameter
            var replacedExpression = ReplacingExpressionVisitor.Replace(predicate.Parameters.First(), parameter, predicate.Body); // replaces the IModifyable with the model implementation
            var lambdaExpression = Expression.Lambda(replacedExpression, parameter); //used for constructing an expression tree when the delegate type isn't known at the runtime. 

            modelType.SetQueryFilter(lambdaExpression);
        }
        #endregion


        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>()
            .HasOne(u => u.CreatedBy)// ApplicationUser has one CreatedBy
            .WithMany()// ApplicationUser.CreatedBy has one ApplicationUser
            .HasForeignKey(u => u.CreatedById)// FK property in ApplicationUser
            .IsRequired(false);// This relationship is optional

        builder.Entity<ApplicationUser>()
            .HasOne(u => u.UpdatedBy)// ApplicationUser has one UpdatedBy
            .WithMany()// ApplicationUser.UpdatedBy has one ApplicationUser
            .HasForeignKey(u => u.UpdatedById)// FK property in ApplicationUser
            .IsRequired(false);// This relationship is optional

        builder.Entity<ApplicationUser>(b =>
        {
            // Each User can have many UserClaims
            b.HasMany(e => e.UserRoles)
                .WithOne(e => e.User)
                .HasForeignKey(uc => uc.UserId)
                .IsRequired();
        });

        builder.Entity<ApplicationUser>(b =>
        {
            // Each User can have many UserClaims
            b.HasOne(e => e.Distributor)
                .WithOne(e => e.User)
                .IsRequired();
        });

        builder.Entity<ApplicationUser>(b =>
        {
            // Each User can have many UserClaims
            b.HasMany(e => e.UserQrCode)
                .WithOne(e => e.User)
                .HasForeignKey(uc => uc.UserId)
                .IsRequired();
        });


        builder.Entity<ApplicationRole>(b =>
        {
            // Each Role can have many entries in the UserRole join table
            b.HasMany(e => e.UserRoles)
                .WithOne(e => e.Role)
                .HasForeignKey(ur => ur.RoleId)
                .IsRequired();
        });

        builder.Entity<ApplicationUser>()
            .Property(p => p.Id)
            .ValueGeneratedOnAdd();

        builder.Entity<ApplicationUser>()
            .OwnsOne(a => a.UserInfo);

        builder.Entity<ApplicationUser>()
            .OwnsOne(a => a.LoginInfo);


        builder.Entity<ApplicationUser>()
            .OwnsOne(a => a.BankInfo);

        builder.Entity<ApplicationUser>()
            .OwnsOne(a => a.MedicalInfo);

        builder.Entity<ApplicationUser>()
            .OwnsOne(a => a.MediaInfo);

        builder.Entity<ApplicationUser>()
            .OwnsOne(a => a.OtherInfo);

        builder.Entity<InvoiceItemWithRecord>()
        .HasIndex(i => i.RecordId)  // Define the index
        .IsUnique(false);


    }

}

public class WriteDbContext : DbContext
{
    public WriteDbContext(DbContextOptions<WriteDbContext> options) : base(options)
    {

    }
    public WriteDbContext()
    {

    }
}
public class ReadDBContext : DbContext
{
    public ReadDBContext()
    {

    }
    public ReadDBContext(DbContextOptions<ReadDBContext> options) : base(options)
    {

    }
    [Obsolete("This context is read-only", true)]
    public new int SaveChanges()
    {
        throw new InvalidOperationException("This context is read-only.");
    }

    [Obsolete("This context is read-only", true)]
    public new int SaveChanges(bool acceptAll)
    {
        throw new InvalidOperationException("This context is read-only.");
    }

    [Obsolete("This context is read-only", true)]
    public new Task<int> SaveChangesAsync(CancellationToken token = default)
    {
        throw new InvalidOperationException("This context is read-only.");
    }

    [Obsolete("This context is read-only", true)]
    public new Task<int> SaveChangesAsync(bool acceptAll, CancellationToken token = default)
    {
        throw new InvalidOperationException("This context is read-only.");
    }
}
