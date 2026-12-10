using eTeren.Database.Conventions;
using eTeren.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace eTeren.Database;

public class ETerenDbContext(DbContextOptions<ETerenDbContext> options) : DbContext(options)
{
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Subcategory> Subcategories => Set<Subcategory>();
    public DbSet<Family> Families => Set<Family>();
    public DbSet<Genus> Genera => Set<Genus>();
    public DbSet<Habitat> Habitats => Set<Habitat>();
    public DbSet<Sex> Sexes => Set<Sex>();
    public DbSet<LifeStage> LifeStages => Set<LifeStage>();
    public DbSet<ObservationMethod> ObservationMethods => Set<ObservationMethod>();
    public DbSet<Occupation> Occupations => Set<Occupation>();
    public DbSet<TripDifficulty> TripDifficulties => Set<TripDifficulty>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<FieldTripSubcategory> FieldTripSubcategories => Set<FieldTripSubcategory>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<Species> Species => Set<Species>();
    public DbSet<SpeciesImage> SpeciesImages => Set<SpeciesImage>();
    public DbSet<Observation> Observations => Set<Observation>();
    public DbSet<ObservationPhoto> ObservationPhotos => Set<ObservationPhoto>();
    public DbSet<Identification> Identifications => Set<Identification>();
    public DbSet<FieldSession> FieldSessions => Set<FieldSession>();
    public DbSet<FieldTrip> FieldTrips => Set<FieldTrip>();
    public DbSet<FieldTripRegistration> FieldTripRegistrations => Set<FieldTripRegistration>();
    public DbSet<Post> Posts => Set<Post>();
    public DbSet<PostImage> PostImages => Set<PostImage>();
    public DbSet<Comment> Comments => Set<Comment>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<VerificationRequest> VerificationRequests => Set<VerificationRequest>();
    public DbSet<MlModel> MlModels => Set<MlModel>();
    public DbSet<MlModelClass> MlModelClasses => Set<MlModelClass>();
    public DbSet<SpeciesPrediction> SpeciesPredictions => Set<SpeciesPrediction>();
    public DbSet<SpeciesPredictionCandidate> SpeciesPredictionCandidates => Set<SpeciesPredictionCandidate>();
    public DbSet<ExportJob> ExportJobs => Set<ExportJob>();
    public DbSet<GeneratedReport> GeneratedReports => Set<GeneratedReport>();

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ETerenDbContext).Assembly);
    }
}
