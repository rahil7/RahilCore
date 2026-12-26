using Microsoft.EntityFrameworkCore;
using RahilCore.Application.Features.Customers;
using RahilCore.Domain.Entities;
using RahilCore.Domain.Entities.Customers;
using RahilCore.Domain.Entities.Inspections;
using RahilCore.Domain.Entities.MasterData;
using RahilCore.Domain.Entities.Orders;
using RahilCore.Infrastructure.Persistence.Configurations.Inspections;
using RahilCore.Infrastructure.Persistence.Configurations.MasterData;

namespace RahilCore.Infrastructure.Persistence.DbContext
{
    public sealed class RahilCoreDbContext(DbContextOptions<RahilCoreDbContext> options) : Microsoft.EntityFrameworkCore.DbContext(options)
    {
        public DbSet<UserEn> Users => Set<UserEn>();
        public DbSet<CustomerEn> Customers => Set<CustomerEn>();
        public DbSet<CustomerEmailEn> CustomerEmails => Set<CustomerEmailEn>();
        public DbSet<CustomerPhoneEn> CustomerPhones => Set<CustomerPhoneEn>();

        public DbSet<VehicleEn> Vehicles => Set<VehicleEn>();

        public DbSet<InspectionOrderEn> InspectionOrders => Set<InspectionOrderEn>();
        public DbSet<InspectionOrderItemEn> InspectionOrderItems => Set<InspectionOrderItemEn>();
        public DbSet<InspectionOrderPaymentEn> InspectionOrderPayments => Set<InspectionOrderPaymentEn>();
        public DbSet<InspectionOrderAssignmentEn> InspectionOrderAssignments=> Set<InspectionOrderAssignmentEn>();
        public DbSet<InspectionEn> Inspections => Set<InspectionEn>();
        public DbSet<InspectionScoringEn> InspectionScorings => Set<InspectionScoringEn>();
        public DbSet<InspectionStatusHistoryEn> InspectionStatusHistories => Set<InspectionStatusHistoryEn>();
        public DbSet<InspectionSubmissionFileEn> inspectionSubmissionFiles => Set<InspectionSubmissionFileEn>();

        public DbSet<CityEn> Cities => Set<CityEn>();
        public DbSet<MasterParameterEn> MasterParameters => Set<MasterParameterEn>();
        public DbSet<MasterBrandEn> MasterBrands => Set<MasterBrandEn>();
        public DbSet<MasterModelEn> MasterModels => Set<MasterModelEn>();
        public DbSet<MasterVariantEn> MasterVariants => Set<MasterVariantEn>();
        public DbSet<MasterColorEn> MasterColors => Set<MasterColorEn>();
        public DbSet<MasterTireEn> MasterTires => Set<MasterTireEn>();
        public DbSet<MasterInspectionFormEn> MasterInspectionForms => Set<MasterInspectionFormEn>();
        public DbSet<MasterInspectionItemEn> MasterInspectionItems => Set<MasterInspectionItemEn>();
        public DbSet<MasterInspectionDamageNoteEn> MasterInspectionDamageNotes => Set<MasterInspectionDamageNoteEn>();
        public DbSet<MasterInspectionGroupEn> MasterInspectionGroups => Set<MasterInspectionGroupEn>();
        public DbSet<MasterInspectionSubsectionEn> MasterInspectionSections => Set<MasterInspectionSubsectionEn>();
        public DbSet<MasterInspectionSubsectionEn> MasterInspectionSubsections => Set<MasterInspectionSubsectionEn>();
        public DbSet<MasterInspectionFormItemEn> MasterInspectionFormItems=> Set<MasterInspectionFormItemEn>();

        public DbSet<InspectionResultEn> InspectionResults => Set<InspectionResultEn>();
        public DbSet<InspectionResultFileEn> InspectionResultFiles => Set<InspectionResultFileEn>();
        public DbSet<InspectionDamageResultEn> InspectionDamageResults => Set<InspectionDamageResultEn>();
        public DbSet<InspectionDamageResultFileEn> InspectionDamageResultFiles => Set<InspectionDamageResultFileEn>();

        public DbSet<InspectionRevisionHistoryEn> inspectionRevisionHistories => Set<InspectionRevisionHistoryEn>();

        public DbSet<InspectionEmailLogEn> InspectionEmailLogs => Set<InspectionEmailLogEn>();
        public DbSet<InspectionEmailAttemptEn> InspectionEmailAttempts => Set<InspectionEmailAttemptEn>();

        public DbSet<InspectionPublicAccessEn> InspectionPublicAccesses => Set<InspectionPublicAccessEn>();
        public DbSet<ActivityLogEn> ActivityLogs => Set<ActivityLogEn>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RahilCoreDbContext).Assembly);
        }
    }
}
