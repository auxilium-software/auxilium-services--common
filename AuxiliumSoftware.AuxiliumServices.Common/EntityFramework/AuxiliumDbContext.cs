using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Abstractions;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Converters;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.EntityModels;
using AuxiliumSoftware.AuxiliumServices.Common.EntityFramework.Enumerators;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AuxiliumSoftware.AuxiliumServices.Common.EntityFramework;

public class AuxiliumDbContext : DbContext
{
    public AuxiliumDbContext(DbContextOptions<AuxiliumDbContext> options)
        : base(options)
    {
    }





    public DbSet<CalendarEventEntityModel> CalendarEvents { get; set; }
    public DbSet<CalendarEventInviteEntityModel> CalendarEventInvites { get; set; }
    public DbSet<CaseEntityModel> Cases { get; set; }
    public DbSet<CaseAdditionalPropertyEntityModel> CaseAdditionalProperties { get; set; }
    public DbSet<CaseAdditionalPropertyGroupEntityModel> CaseAdditionalProperty_Groups { get; set; }
    public DbSet<CaseAdditionalPropertyGroupTranslationEntityModel> CaseAdditionalProperty_Group_Translations { get; set; }
    public DbSet<CaseAdditionalPropertyDefinitionEntityModel> CaseAdditionalProperty_Definitions { get; set; }
    public DbSet<CaseAdditionalPropertyDefinitionTranslationEntityModel> CaseAdditionalProperty_Definition_Translations { get; set; }
    public DbSet<CaseAdditionalPropertyDefinitionAliasEntityModel> CaseAdditionalProperty_Definition_Aliases { get; set; }
    public DbSet<CaseClientEntityModel> CaseClients { get; set; }
    public DbSet<CaseFileEntityModel> CaseFiles { get; set; }
    public DbSet<CaseMessageEntityModel> CaseMessages { get; set; }
    public DbSet<CaseTimelineEntryEntityModel> CaseTimelineEntries { get; set; }
    public DbSet<CaseTodoEntityModel> CaseTodos { get; set; }
    public DbSet<CaseWorkerEntityModel> CaseWorkers { get; set; }
    public DbSet<DataEnumeratorEntityModel> DataEnumerator_Enumerators { get; set; }
    public DbSet<DataEnumeratorTranslationEntityModel> DataEnumerator_EnumeratorTranslations { get; set; }
    public DbSet<DataEnumeratorValueEntityModel> DataEnumerator_EnumeratorValues { get; set; }
    public DbSet<DataEnumeratorValueTranslationEntityModel> DataEnumerator_EnumeratorValueTranslations { get; set; }
    public DbSet<LogCaseMessageReadByEventEntityModel> Log_CaseMessageReadBys { get; set; }
    public DbSet<LogCaseModificationEventEntityModel> Log_CaseModificationEvents { get; set; }
    public DbSet<LogCaseMergeEventEntityModel> Log_CaseMergeEvents { get; set; }
    public DbSet<LogCaseDeletionEventEntityModel> Log_CaseDeletionEvents { get; set; }
    public DbSet<LogCaseMergeEventRowChangeEntityModel> Log_CaseMergeEventRowChanges { get; set; }
    public DbSet<LogUserMergeEventEntityModel> Log_UserMergeEvents { get; set; }
    public DbSet<LogUserMergeEventRowChangeEntityModel> Log_UserMergeEventRowChanges { get; set; }
    public DbSet<LogLoginAttemptEventEntityModel> Log_LoginAttempts { get; set; }
    public DbSet<LogSystemBulletinEntryDismissalEventEntityModel> Log_SystemBulletinEntryDismissals { get; set; }
    public DbSet<LogSystemBulletinEntryViewEventEntityModel> Log_SystemBulletinEntryViews { get; set; }
    public DbSet<LogSystemMessageQueueSentEmailEntityModel> Log_SystemMessageQueueSentEmail { get; set; }
    public DbSet<LogSystemMessageQueueFailedActionEntityModel> Log_SystemMessageQueueFailedActions { get; set; }
    public DbSet<LogUserModificationEventEntityModel> Log_UserModificationEvents { get; set; }
    public DbSet<SystemBulletinEntryEntityModel> System_Bulletins { get; set; }
    public DbSet<SystemSettingEntityModel> System_Settings { get; set; }
    public DbSet<SystemWafIpBlacklistEntryEntityModel> System_Waf_IpBlacklist { get; set; }
    public DbSet<SystemWafIpWhitelistEntryEntityModel> System_Waf_IpWhitelist { get; set; }
    public DbSet<SystemWafUserBlacklistEntryEntityModel> System_Waf_UserBlacklist { get; set; }
    public DbSet<SystemWafUserWhitelistEntryEntityModel> System_Waf_UserWhitelist { get; set; }
    public DbSet<UserEntityModel> Users { get; set; }
    public DbSet<UserAdditionalPropertyEntityModel> UserAdditionalProperties { get; set; }
    public DbSet<UserAdditionalPropertyGroupEntityModel> UserAdditionalProperty_Groups { get; set; }
    public DbSet<UserAdditionalPropertyGroupTranslationEntityModel> UserAdditionalProperty_Group_Translations { get; set; }
    public DbSet<UserAdditionalPropertyDefinitionEntityModel> UserAdditionalProperty_Definitions { get; set; }
    public DbSet<UserAdditionalPropertyDefinitionTranslationEntityModel> UserAdditionalProperty_Definition_Translations { get; set; }
    public DbSet<UserAdditionalPropertyDefinitionAliasEntityModel> UserAdditionalProperty_Definition_Aliases { get; set; }
    public DbSet<UserFileEntityModel> UserFiles { get; set; }
    public DbSet<PasswordSetTokenEntityModel> UserPasswordSetTokens { get; set; }
    public DbSet<RefreshTokenEntityModel> UserRefreshTokens { get; set; }
    public DbSet<TotpRecoveryCodeEntityModel> UserTotpRecoveryCodes { get; set; }
    public DbSet<WemwbsAssessmentEntityModel> UserWemwbsAssessments { get; set; }





    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<DateTime>()
            .HaveConversion<UtcDateTimeConverter>();
    }





    private void RefreshConcurrencyStamps()
    {
        foreach (var entry in this.ChangeTracker.Entries<IConcurrencyStamped>())
        {
            switch (entry.State)
            {
                case EntityState.Added when entry.Entity.ConcurrencyStamp == Guid.Empty:
                case EntityState.Modified:
                    entry.Entity.ConcurrencyStamp = Guid.NewGuid();
                    break;
            }
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        this.RefreshConcurrencyStamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default)
    {
        this.RefreshConcurrencyStamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }





    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);



        // calendar__events
        modelBuilder.Entity<CalendarEventEntityModel>(entity =>
        {
            entity.ToTable("calendar__events");
            entity.HasKey(e => e.Id);


            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();

            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");
            
            entity.Property(e => e.CategoryValueId)                 .HasColumnName("category_id")                               .HasColumnType("char(36)");
            entity.Property(e => e.Title)                           .HasColumnName("title")                                     .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Description)                     .HasColumnName("description")                               .HasColumnType("text");
            entity.Property(e => e.Location)                        .HasColumnName("location")                                  .HasColumnType("text");
            
            entity.Property(e => e.StartUtc)                        .HasColumnName("start_utc")                                 .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.EndUtc)                          .HasColumnName("end_utc")                                   .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.IsAllDay)                        .HasColumnName("is_all_day")                                .HasColumnType("tinyint(1)")                                                                                                        .IsRequired();
            
            entity.Property(e => e.CaseId)                          .HasColumnName("case_id")                                   .HasColumnType("char(36)");



            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Category)                          .WithMany()                                                 .HasForeignKey(e => e.CategoryValueId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Case)                              .WithMany()                                                 .HasForeignKey(e => e.CaseId)                   .OnDelete(DeleteBehavior.SetNull);

            entity.HasQueryFilter(e => e.CaseId == null || e.Case!.DeletionRequestedAtUtc == null);
        });



        // calendar__event_invites
        modelBuilder.Entity<CalendarEventInviteEntityModel>(entity =>
        {
            entity.ToTable("calendar__event_invites");
            entity.HasKey(e => e.Id);


            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");
            
            entity.Property(e => e.CalendarEventId)                 .HasColumnName("calendar_event_id")                         .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.InvitedUserId)                   .HasColumnName("invited_user_id")                           .HasColumnType("char(36)");
            entity.Property(e => e.Status)                          .HasColumnName("status")                                    .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.InvitedByUserId)                 .HasColumnName("invited_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.InvitedAtUtc)                    .HasColumnName("invited_at_utc")                            .HasColumnType("datetime")                                                                                                          .IsRequired();
            entity.Property(e => e.RespondedAtUtc)                  .HasColumnName("responded_at_utc")                          .HasColumnType("datetime");


            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.CalendarEvent)                     .WithMany(ev => ev.Invites)                                 .HasForeignKey(e => e.CalendarEventId)          .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.InvitedUser)                       .WithMany()                                                 .HasForeignKey(e => e.InvitedUserId)            .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.InvitedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.InvitedByUserId)          .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => new { e.CalendarEventId, e.InvitedUserId }).IsUnique();

            entity.HasQueryFilter(e => e.CalendarEvent!.CaseId == null || e.CalendarEvent.Case!.DeletionRequestedAtUtc == null);
        });



        // case__cases
        modelBuilder.Entity<CaseEntityModel>(entity =>
        {
            entity.ToTable("case__cases");
            entity.HasKey(e => e.Id);


            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CustomReference)                 .HasColumnName("custom_reference")                          .HasColumnType("text");
            entity.Property(e => e.Title)                           .HasColumnName("title")                                     .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Description)                     .HasColumnName("description")                               .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Status)                          .HasColumnName("status")                                    .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<CaseStatusEnum>()).HasDefaultValue(CaseStatusEnum.Open).IsRequired();
            entity.Property(e => e.Sensitivity)                     .HasColumnName("sensitivity")                               .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<CaseSensitivityEnum>()).HasDefaultValue(CaseSensitivityEnum.Confidential).IsRequired();

            entity.Property(e => e.MergedIntoCaseId)                .HasColumnName("merged_into_case_id")                       .HasColumnType("char(36)");
            entity.Property(e => e.MergedAtUtc)                     .HasColumnName("merged_at_utc")                             .HasColumnType("datetime");
            entity.Property(e => e.MergedByUserId)                  .HasColumnName("merged_by_user_id")                         .HasColumnType("char(36)");

            entity.Property(e => e.DeletionRequestedAtUtc)          .HasColumnName("deletion_requested_at_utc")                 .HasColumnType("datetime");
            entity.Property(e => e.DeletionRequestedByUserId)       .HasColumnName("deletion_requested_by_user_id")             .HasColumnType("char(36)");
            entity.Property(e => e.DeletionScheduledForUtc)         .HasColumnName("deletion_scheduled_for_utc")                .HasColumnType("datetime");

            entity.Property(e => e.ConcurrencyStamp)                .HasColumnName("concurrency_stamp")                         .HasColumnType("char(36)")              .IsConcurrencyToken()                                                                       .IsRequired();


            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.MergedIntoCase)                    .WithMany()                                                 .HasForeignKey(e => e.MergedIntoCaseId)         .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.MergedByUser)                      .WithMany()                                                 .HasForeignKey(e => e.MergedByUserId)           .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.DeletionRequestedByUser)           .WithMany()                                                 .HasForeignKey(e => e.DeletionRequestedByUserId).OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.MergedIntoCaseId);
            entity.HasIndex(e => e.DeletionScheduledForUtc);

            entity.HasQueryFilter(e => e.DeletionRequestedAtUtc == null);
        });

        // case__additional_properties
        modelBuilder.Entity<CaseAdditionalPropertyEntityModel>(entity =>
        {
            entity.ToTable("case__additional_properties");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CaseId)                          .HasColumnName("case_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.GroupId)                         .HasColumnName("group_id")                                  .HasColumnType("char(36)");
            entity.Property(e => e.DefinitionId)                    .HasColumnName("definition_id")                             .HasColumnType("char(36)");
            entity.Property(e => e.DisplayName)                     .HasColumnName("display_name")                              .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Content)                         .HasColumnName("content")                                   .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.ContentType)                     .HasColumnName("content_type")                              .HasColumnType("text")                                                                                                              .IsRequired();
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Case)                              .WithMany(c => c.AdditionalProperties)                      .HasForeignKey(e => e.CaseId)                   .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Group)                             .WithMany(g => g.Properties)                                .HasForeignKey(e => e.GroupId)                  .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Definition)                        .WithMany(d => d.Properties)                                .HasForeignKey(e => e.DefinitionId)             .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.DefinitionId);

            entity.HasQueryFilter(e => e.Case!.DeletionRequestedAtUtc == null);
        });

        // case__additional_property_groups
        modelBuilder.Entity<CaseAdditionalPropertyGroupEntityModel>(entity =>
        {
            entity.ToTable("case__additional_property_groups");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CanonicalName)                   .HasColumnName("canonical_name")                            .HasColumnType("varchar(191)")                                                                                                      .IsRequired();
            entity.Property(e => e.SortOrder)                       .HasColumnName("sort_order")                                .HasColumnType("int")                                                                                                               .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.CanonicalName).IsUnique();
        });

        // case__additional_property_group_translations
        modelBuilder.Entity<CaseAdditionalPropertyGroupTranslationEntityModel>(entity =>
        {
            entity.ToTable("case__additional_property_group_translations");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CaseAdditionalPropertyGroupId)  .HasColumnName("group_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.LanguageCode)                    .HasColumnName("language_code")                             .HasColumnType("varchar(35)")                                                                                                       .IsRequired();
            entity.Property(e => e.Translation)                     .HasColumnName("translation")                               .HasColumnType("text")                                                                                                              .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.CaseAdditionalPropertyGroup)       .WithMany(g => g.Translations)                              .HasForeignKey(e => e.CaseAdditionalPropertyGroupId).OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.CaseAdditionalPropertyGroupId, e.LanguageCode }).IsUnique();
        });

        // case__additional_property_definitions
        modelBuilder.Entity<CaseAdditionalPropertyDefinitionEntityModel>(entity =>
        {
            entity.ToTable("case__additional_property_definitions");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CanonicalName)                   .HasColumnName("canonical_name")                            .HasColumnType("varchar(191)")                                                                                                      .IsRequired();
            entity.Property(e => e.Description)                     .HasColumnName("description")                               .HasColumnType("text");
            entity.Property(e => e.DataType)                        .HasColumnName("data_type")                                 .HasColumnType("text")                          .HasConversion(new JsonPropertyNameEnumConverter<AdditionalPropertyDataTypeEnum>()) .IsRequired();
            entity.Property(e => e.DataEnumeratorId)                .HasColumnName("data_enumerator_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.DefaultGroupId)                  .HasColumnName("default_group_id")                          .HasColumnType("char(36)");
            entity.Property(e => e.IsBuiltIn)                       .HasColumnName("is_built_in")                               .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            entity.Property(e => e.IsActive)                        .HasColumnName("is_active")                                 .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(true)                              .IsRequired();
            entity.Property(e => e.SortOrder)                       .HasColumnName("sort_order")                                .HasColumnType("int")                                                           .HasDefaultValue(0)                                 .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.DataEnumerator)                    .WithMany()                                                 .HasForeignKey(e => e.DataEnumeratorId)         .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.DefaultGroup)                      .WithMany()                                                 .HasForeignKey(e => e.DefaultGroupId)           .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.CanonicalName).IsUnique();
        });

        // case__additional_property_definition_translations
        modelBuilder.Entity<CaseAdditionalPropertyDefinitionTranslationEntityModel>(entity =>
        {
            entity.ToTable("case__additional_property_definition_translations");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CaseAdditionalPropertyDefinitionId) .HasColumnName("definition_id")                          .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.LanguageCode)                    .HasColumnName("language_code")                             .HasColumnType("varchar(35)")                                                                                                       .IsRequired();
            entity.Property(e => e.Translation)                     .HasColumnName("translation")                               .HasColumnType("text")                                                                                                              .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.CaseAdditionalPropertyDefinition)  .WithMany(d => d.Translations)                              .HasForeignKey(e => e.CaseAdditionalPropertyDefinitionId) .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.CaseAdditionalPropertyDefinitionId, e.LanguageCode }).IsUnique();
        });

        // case__additional_property_definition_aliases
        modelBuilder.Entity<CaseAdditionalPropertyDefinitionAliasEntityModel>(entity =>
        {
            entity.ToTable("case__additional_property_definition_aliases");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CaseAdditionalPropertyDefinitionId) .HasColumnName("definition_id")                          .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.Alias)                           .HasColumnName("alias")                                     .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.NormalisedAlias)                 .HasColumnName("normalised_alias")                          .HasColumnType("varchar(191)")                                                                                                      .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.CaseAdditionalPropertyDefinition)  .WithMany(d => d.Aliases)                                   .HasForeignKey(e => e.CaseAdditionalPropertyDefinitionId) .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.NormalisedAlias).IsUnique();
            entity.HasIndex(e => e.CaseAdditionalPropertyDefinitionId);
        });

        // case__clients
        modelBuilder.Entity<CaseClientEntityModel>(entity =>
        {
            entity.ToTable("case__clients");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");

            entity.Property(e => e.CaseId)                          .HasColumnName("case_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.UserId)                          .HasColumnName("user_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Case)                              .WithMany(c => c.Clients)                                   .HasForeignKey(e => e.CaseId)                   .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.User)                              .WithMany(u => u.ClientOnCases)                             .HasForeignKey(e => e.UserId)                   .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.CaseId, e.UserId })        .IsUnique();

            entity.HasQueryFilter(e => e.Case!.DeletionRequestedAtUtc == null);
        });

        // case__files
        modelBuilder.Entity<CaseFileEntityModel>(entity =>
        {
            entity.ToTable("case__files");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CaseId)                          .HasColumnName("case_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.Filename)                        .HasColumnName("filename")                                  .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.ContentType)                     .HasColumnName("content_type")                              .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Size)                            .HasColumnName("size")                                      .HasColumnType("bigint")                                                                                                            .IsRequired();
            entity.Property(e => e.Hash)                            .HasColumnName("hash")                                      .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.LfsPath)                         .HasColumnName("lfs_path")                                  .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Description)                     .HasColumnName("description")                               .HasColumnType("text")                                                                                                              .IsRequired();
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Case)                              .WithMany(c => c.Files)                                     .HasForeignKey(e => e.CaseId)                   .OnDelete(DeleteBehavior.Cascade);

            entity.HasQueryFilter(e => e.Case!.DeletionRequestedAtUtc == null);
        });

        // case__messages
        modelBuilder.Entity<CaseMessageEntityModel>(entity =>
        {
            entity.ToTable("case__messages");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CaseId)                          .HasColumnName("case_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.SenderUserId)                    .HasColumnName("sender_user_id")                            .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.Subject)                         .HasColumnName("subject")                                   .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Content)                         .HasColumnName("content")                                   .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.IsUrgent)                        .HasColumnName("is_urgent")                                 .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Case)                              .WithMany(c => c.Messages)                                  .HasForeignKey(e => e.CaseId)                   .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Sender)                            .WithMany(u => u.SentMessages)                              .HasForeignKey(e => e.SenderUserId)             .OnDelete(DeleteBehavior.Restrict);

            entity.HasQueryFilter(e => e.Case!.DeletionRequestedAtUtc == null);
        });

        // case__timeline
        modelBuilder.Entity<CaseTimelineEntryEntityModel>(entity =>
        {
            entity.ToTable("case__timeline");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");
            
            entity.Property(e => e.CaseId)                          .HasColumnName("case_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.EntryType)                       .HasColumnName("entry_type")                                .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<CaseTimelineEntryTypeEnum>())              .IsRequired();
            entity.Property(e => e.OccurredAtUtc)                   .HasColumnName("occurred_at_utc")                           .HasColumnType("datetime")                                                                                                          .IsRequired();
            entity.Property(e => e.Title)                           .HasColumnName("title")                                     .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Description)                     .HasColumnName("description")                               .HasColumnType("text");
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Case)                              .WithMany(c => c.TimelineEntries)                           .HasForeignKey(e => e.CaseId)                   .OnDelete(DeleteBehavior.Cascade);

            entity.HasQueryFilter(e => e.Case!.DeletionRequestedAtUtc == null);
        });

        // case__todos
        modelBuilder.Entity<CaseTodoEntityModel>(entity =>
        {
            entity.ToTable("case__todos");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CaseId)                          .HasColumnName("case_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.Summary)                         .HasColumnName("summary")                                   .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Description)                     .HasColumnName("description")                               .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Status)                          .HasColumnName("status")                                    .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<TodoStatusEnum>())                         .IsRequired();
            entity.Property(e => e.Priority)                        .HasColumnName("priority")                                  .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<TodoPriorityEnum>())                       .IsRequired();
            entity.Property(e => e.DueDate)                         .HasColumnName("due_date_utc")                              .HasColumnType("datetime");
            entity.Property(e => e.AssignedToUserId)                .HasColumnName("assigned_to_user_id")                       .HasColumnType("char(36)");
            entity.Property(e => e.ReminderUtc)                     .HasColumnName("reminder_utc")                              .HasColumnType("datetime");
            entity.Property(e => e.CompletedAtUtc)                  .HasColumnName("completed_at_utc")                          .HasColumnType("datetime");
            entity.Property(e => e.CompletedByUserId)               .HasColumnName("completed_by_user_id")                      .HasColumnType("char(36)");
            entity.Property(e => e.CompletionNote)                  .HasColumnName("completion_note")                           .HasColumnType("text");
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Case)                              .WithMany(c => c.Todos)                                     .HasForeignKey(e => e.CaseId)                   .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.AssignedToUser)                    .WithMany(u => u.AssignedTodos)                             .HasForeignKey(e => e.AssignedToUserId)         .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.CompletedByUser)                   .WithMany(u => u.CompletedTodos)                            .HasForeignKey(e => e.CompletedByUserId)        .OnDelete(DeleteBehavior.SetNull);

            entity.HasQueryFilter(e => e.Case!.DeletionRequestedAtUtc == null);
        });

        // case__workers
        modelBuilder.Entity<CaseWorkerEntityModel>(entity =>
        {
            entity.ToTable("case__workers");
            entity.HasKey(e => e.Id);


            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");

            entity.Property(e => e.CaseId)                          .HasColumnName("case_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.UserId)                          .HasColumnName("user_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();


            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Case)                              .WithMany(c => c.Workers)                                   .HasForeignKey(e => e.CaseId)                   .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.User)                              .WithMany(u => u.WorkerOnCases)                             .HasForeignKey(e => e.UserId)                   .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(e => new { e.CaseId, e.UserId })        .IsUnique();

            entity.HasQueryFilter(e => e.Case!.DeletionRequestedAtUtc == null);
        });

        // enumerator__enumerators
        modelBuilder.Entity<DataEnumeratorEntityModel>(entity =>
        {
            entity.ToTable("enumerator__enumerators");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.Scope)                           .HasColumnName("scope")                                     .HasColumnType("text")                          .HasConversion(new JsonPropertyNameEnumConverter<DataEnumeratorScopeEnum>())        .IsRequired();
            entity.Property(e => e.CanonicalName)                   .HasColumnName("canonical_name")                            .HasColumnType("varchar(191)")                                                                                                      .IsRequired();
            entity.Property(e => e.Description)                     .HasColumnName("description")                               .HasColumnType("text");
            entity.Property(e => e.IsActive)                        .HasColumnName("is_active")                                 .HasColumnType("tinyint(1)")                                                                                                        .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.CanonicalName).IsUnique();
        });

        // enumerator__enumerator_translations
        modelBuilder.Entity<DataEnumeratorTranslationEntityModel>(entity =>
        {
            entity.ToTable("enumerator__enumerator_translations");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.DataEnumeratorId)                .HasColumnName("data_enumerator_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.LanguageCode)                    .HasColumnName("language_code")                             .HasColumnType("varchar(35)")                                                                                                       .IsRequired();
            entity.Property(e => e.Translation)                     .HasColumnName("translation")                               .HasColumnType("text")                                                                                                              .IsRequired();


            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Enum)                              .WithMany(v => v.Translations)                              .HasForeignKey(e => e.DataEnumeratorId)         .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.DataEnumeratorId, e.LanguageCode }).IsUnique();
        });

        // enumerator__enumerator_values
        modelBuilder.Entity<DataEnumeratorValueEntityModel>(entity =>
        {
            entity.ToTable("enumerator__enumerator_values");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.EnumTypeId)                      .HasColumnName("enum_type_id")                              .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CanonicalName )                  .HasColumnName("canonical_name")                            .HasColumnType("varchar(191)")                                                                                                      .IsRequired();
            entity.Property(e => e.IsActive)                        .HasColumnName("is_active")                                 .HasColumnType("tinyint(1)")                                                                                                        .IsRequired();
            entity.Property(e => e.SortOrder)                       .HasColumnName("sort_order")                                .HasColumnType("int")                                                                                                               .IsRequired();

            entity.Property(e => e.ColourHex)                       .HasColumnName("colour_hex")                                .HasColumnType("text")                                                                                                              .IsRequired();


            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.EnumType)                          .WithMany(t => t.EnumeratorValues)                          .HasForeignKey(e => e.EnumTypeId)               .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.EnumTypeId, e.CanonicalName }).IsUnique();
        });

        // enumerator__enumerator_value_translations
        modelBuilder.Entity<DataEnumeratorValueTranslationEntityModel>(entity =>
        {
            entity.ToTable("enumerator__enumerator_value_translations");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.DataEnumeratorValueId)           .HasColumnName("data_enumerator_value_id")                  .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.LanguageCode)                    .HasColumnName("language_code")                             .HasColumnType("varchar(35)")                                                                                                       .IsRequired();
            entity.Property(e => e.Translation)                     .HasColumnName("translation")                               .HasColumnType("text")                                                                                                              .IsRequired();


            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.EnumValue)                         .WithMany(v => v.Translations)                              .HasForeignKey(e => e.DataEnumeratorValueId)    .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.DataEnumeratorValueId, e.LanguageCode }).IsUnique();
        });

        // log__case_messages_read_bys
        modelBuilder.Entity<LogCaseMessageReadByEventEntityModel>(entity =>
        {
            entity.ToTable("log__case_messages_read_bys");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();

            entity.Property(e => e.MessageId)                       .HasColumnName("message_id")                                .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany(u => u.MessageReadReceipts)                       .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Message)                           .WithMany(m => m.ReadBy)                                    .HasForeignKey(e => e.MessageId)                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.MessageId, e.CreatedByUserId }).IsUnique();

            entity.HasQueryFilter(e => e.Message!.Case!.DeletionRequestedAtUtc == null);
        });

        // log__case_modification_events
        modelBuilder.Entity<LogCaseModificationEventEntityModel>(entity =>
        {
            entity.ToTable("log__case_modification_events");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.CaseId)                          .HasColumnName("case_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.EntityType)                      .HasColumnName("entity_type")                               .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<CaseEntityTypeEnum>())                     .IsRequired();
            entity.Property(e => e.EntityId)                        .HasColumnName("entity_id")                                 .HasColumnType("char(36)");
            entity.Property(e => e.Action)                          .HasColumnName("action")                                    .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<AuditLogActionTypeEnum>())                 .IsRequired();
            entity.Property(e => e.PropertyName)                    .HasColumnName("property_name")                             .HasColumnType("text");
            entity.Property(e => e.PreviousValue)                   .HasColumnName("previous_value")                            .HasColumnType("text");
            entity.Property(e => e.NewValue)                        .HasColumnName("new_value")                                 .HasColumnType("text");
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Case)                              .WithMany(c => c.EventLog)                                  .HasForeignKey(e => e.CaseId)                   .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.CaseId, e.CreatedAtUtc });

            entity.HasQueryFilter(e => e.Case!.DeletionRequestedAtUtc == null);
        });

        // log__case_merge_events
        modelBuilder.Entity<LogCaseMergeEventEntityModel>(entity =>
        {
            entity.ToTable("log__case_merge_events");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.SurvivorCaseId)                  .HasColumnName("survivor_case_id")                          .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.TombstoneCaseId)                 .HasColumnName("tombstone_case_id")                         .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.Justification)                   .HasColumnName("justification")                             .HasColumnType("text")                                                                                                              .IsRequired();
            
            entity.Property(e => e.FieldResolutionsJson)            .HasColumnName("field_resolutions_json")                    .HasColumnType("longtext")                                                                                                          .IsRequired();
            entity.Property(e => e.SurvivorPreviousValuesJson)      .HasColumnName("survivor_previous_values_json")             .HasColumnType("longtext")                                                                                                          .IsRequired();
            entity.Property(e => e.TombstoneSnapshotJson)           .HasColumnName("tombstone_snapshot_json")                   .HasColumnType("longtext")                                                                                                          .IsRequired();
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.SurvivorCase)                      .WithMany(c => c.MergeEventsAsSurvivor)                     .HasForeignKey(e => e.SurvivorCaseId)           .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.TombstoneCase)                     .WithMany(c => c.MergeEventsAsMerged)                       .HasForeignKey(e => e.TombstoneCaseId)          .OnDelete(DeleteBehavior.Restrict);

            entity.HasQueryFilter(e => e.SurvivorCase!.DeletionRequestedAtUtc == null);
        });

        // log__case_merge_event_row_changes
        modelBuilder.Entity<LogCaseMergeEventRowChangeEntityModel>(entity =>
        {
            entity.ToTable("log__case_merge_event_row_changes");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CaseMergeEventId)                .HasColumnName("case_merge_event_id")                       .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.EntityName)                      .HasColumnName("entity_name")                               .HasColumnType("varchar(191)")                                                                                                      .IsRequired();
            entity.Property(e => e.PropertyName)                    .HasColumnName("property_name")                             .HasColumnType("varchar(191)")                                                                                                      .IsRequired();
            entity.Property(e => e.RowId)                           .HasColumnName("row_id")                                    .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.Action)                          .HasColumnName("action")                                    .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<DataMergeRowActionEnum>())                     .IsRequired();
            entity.Property(e => e.SnapshotJson)                    .HasColumnName("snapshot_json")                             .HasColumnType("longtext");
            
            entity.HasOne(e => e.CaseMergeEvent)                    .WithMany(m => m.RowChanges)                                .HasForeignKey(e => e.CaseMergeEventId)         .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.EntityName, e.RowId });

            entity.HasQueryFilter(e => e.CaseMergeEvent!.SurvivorCase!.DeletionRequestedAtUtc == null);
        });

        // log__case_deletion_events
        modelBuilder.Entity<LogCaseDeletionEventEntityModel>(entity =>
        {
            entity.ToTable("log__case_deletion_events");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            
            entity.Property(e => e.CaseId)                          .HasColumnName("case_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.EventType)                       .HasColumnName("event_type")                                .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<CaseDeletionEventTypeEnum>()).IsRequired();
            
            entity.Property(e => e.Justification)                   .HasColumnName("justification")                             .HasColumnType("text");
            entity.Property(e => e.ScheduledForUtc)                 .HasColumnName("scheduled_for_utc")                         .HasColumnType("datetime");
            
            entity.Property(e => e.MergedCasesDeleted)              .HasColumnName("merged_cases_deleted")                      .HasColumnType("int");
            entity.Property(e => e.FilesDeleted)                    .HasColumnName("files_deleted")                             .HasColumnType("int");
            entity.Property(e => e.MessagesDeleted)                 .HasColumnName("messages_deleted")                          .HasColumnType("int");
            entity.Property(e => e.TodosDeleted)                    .HasColumnName("todos_deleted")                             .HasColumnType("int");
            entity.Property(e => e.TimelineEntriesDeleted)          .HasColumnName("timeline_entries_deleted")                  .HasColumnType("int");
            entity.Property(e => e.AdditionalPropertiesDeleted)     .HasColumnName("additional_properties_deleted")             .HasColumnType("int");
            entity.Property(e => e.ClientsUnassigned)               .HasColumnName("clients_unassigned")                        .HasColumnType("int");
            entity.Property(e => e.WorkersUnassigned)               .HasColumnName("workers_unassigned")                        .HasColumnType("int");
            entity.Property(e => e.CalendarEventsDeleted)           .HasColumnName("calendar_events_deleted")                   .HasColumnType("int");
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.Restrict);
            
            entity.HasIndex(e => e.CaseId);
        });

        // log__user_merge_events
        modelBuilder.Entity<LogUserMergeEventEntityModel>(entity =>
        {
            entity.ToTable("log__user_merge_events");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.SurvivorUserId)                  .HasColumnName("survivor_user_id")                          .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.TombstoneUserId)                 .HasColumnName("tombstone_user_id")                         .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.Justification)                   .HasColumnName("justification")                             .HasColumnType("text")                                                                                                              .IsRequired();
            
            entity.Property(e => e.FieldResolutionsJson)            .HasColumnName("field_resolutions_json")                    .HasColumnType("longtext")                                                                                                          .IsRequired();
            entity.Property(e => e.SurvivorPreviousValuesJson)      .HasColumnName("survivor_previous_values_json")             .HasColumnType("longtext")                                                                                                          .IsRequired();
            entity.Property(e => e.TombstoneSnapshotJson)           .HasColumnName("tombstone_snapshot_json")                   .HasColumnType("longtext")                                                                                                          .IsRequired();
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.SurvivorUser)                      .WithMany(u => u.MergeEventsAsSurvivor)                     .HasForeignKey(e => e.SurvivorUserId)           .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.TombstoneUser)                     .WithMany(u => u.MergeEventsAsMerged)                       .HasForeignKey(e => e.TombstoneUserId)          .OnDelete(DeleteBehavior.Restrict);
        });

        // log__user_merge_event_row_changes
        modelBuilder.Entity<LogUserMergeEventRowChangeEntityModel>(entity =>
        {
            entity.ToTable("log__user_merge_event_row_changes");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.UserMergeEventId)                .HasColumnName("user_merge_event_id")                       .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.EntityName)                      .HasColumnName("entity_name")                               .HasColumnType("varchar(191)")                                                                                                      .IsRequired();
            entity.Property(e => e.PropertyName)                    .HasColumnName("property_name")                             .HasColumnType("varchar(191)")                                                                                                      .IsRequired();
            entity.Property(e => e.RowId)                           .HasColumnName("row_id")                                    .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.Action)                          .HasColumnName("action")                                    .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<DataMergeRowActionEnum>())                     .IsRequired();
            entity.Property(e => e.SnapshotJson)                    .HasColumnName("snapshot_json")                             .HasColumnType("longtext");
            
            entity.HasOne(e => e.UserMergeEvent)                    .WithMany(m => m.RowChanges)                                .HasForeignKey(e => e.UserMergeEventId)         .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.EntityName, e.RowId });
        });

        // log__login_attempts
        modelBuilder.Entity<LogLoginAttemptEventEntityModel>(entity =>
        {
            entity.ToTable("log__login_attempts");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();

            entity.Property(e => e.AttemptedEmailAddress)           .HasColumnName("attempted_email_address")                   .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.TargetUserId)                    .HasColumnName("target_user_id")                            .HasColumnType("char(36)");
            entity.Property(e => e.ClientIpAddress)                 .HasColumnName("client_ip_address")                         .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.WasLoginSuccessful)              .HasColumnName("was_login_successful")                      .HasColumnType("tinyint(1)")                                                                                                        .IsRequired();
            entity.Property(e => e.WasBlockedByWaf)                 .HasColumnName("was_blocked_by_waf")                        .HasColumnType("tinyint(1)")                                                                                                        .IsRequired();
            entity.Property(e => e.FailureReason)                   .HasColumnName("failure_reason")                            .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<LoginAttemptFailureReasonEnum>());
            
            entity.HasOne(e => e.TargetUser)                        .WithMany()                                                 .HasForeignKey(e => e.TargetUserId)             .OnDelete(DeleteBehavior.SetNull);
        });

        // log__system_bulletin_dismissals
        modelBuilder.Entity<LogSystemBulletinEntryDismissalEventEntityModel>(entity =>
        {
            entity.ToTable("log__system_bulletin_dismissals");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();

            entity.Property(e => e.SystemBulletinId)                .HasColumnName("system_bulletin_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany(u => u.BulletinDismissals)                        .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.SystemBulletin)                    .WithMany(b => b.Dismissals)                                .HasForeignKey(e => e.SystemBulletinId)         .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.SystemBulletinId, e.CreatedByUserId }).IsUnique();
        });

        // log__system_bulletin_views
        modelBuilder.Entity<LogSystemBulletinEntryViewEventEntityModel>(entity =>
        {
            entity.ToTable("log__system_bulletin_views");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();

            entity.Property(e => e.SystemBulletinId)                .HasColumnName("system_bulletin_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany(u => u.BulletinViews)                             .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.SystemBulletin)                    .WithMany(b => b.Views)                                     .HasForeignKey(e => e.SystemBulletinId)         .OnDelete(DeleteBehavior.Cascade);
        });

        // log__system_message_queue_sent_emails
        modelBuilder.Entity<LogSystemMessageQueueSentEmailEntityModel>(entity =>
        {
            entity.ToTable("log__system_message_queue_sent_emails");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.MessageId)                       .HasColumnName("message_id")                                .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.MessageCreatedAt)                .HasColumnName("message_created_at_utc")                    .HasColumnType("datetime")                                                                                                          .IsRequired();
            entity.Property(e => e.MessageCorrelationId)            .HasColumnName("message_correlation_id")                    .HasColumnType("text");
            entity.Property(e => e.MessageRoutingKey)               .HasColumnName("message_routing_key")                       .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.MessageJson)                     .HasColumnName("message_json")                              .HasColumnType("longtext")                                                                                                          .IsRequired();

            entity.Property(e => e.EmailRecipientAddress)           .HasColumnName("email_recipient_address")                   .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.EmailRecipientName)              .HasColumnName("email_recipient_name")                      .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.EmailLanguage)                   .HasColumnName("email_language")                            .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.EmailTemplate)                   .HasColumnName("email_template")                            .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.EmailSubject)                    .HasColumnName("email_subject")                             .HasColumnType("longtext")                                                                                                          .IsRequired();
            entity.Property(e => e.EmailBodyHtml)                   .HasColumnName("email_body_html")                           .HasColumnType("longtext")                                                                                                          .IsRequired();
            entity.Property(e => e.EmailBodyTxt)                    .HasColumnName("email_body_txt")                            .HasColumnType("longtext")                                                                                                          .IsRequired();
        });

        // log__system_message_queue_failed_actions
        modelBuilder.Entity<LogSystemMessageQueueFailedActionEntityModel>(entity =>
        {
            entity.ToTable("log__system_message_queue_failed_actions");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.MessageId)                       .HasColumnName("message_id")                                .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.MessageCreatedAtUtc)             .HasColumnName("message_created_at_utc")                    .HasColumnType("datetime")                                                                                                          .IsRequired();
            entity.Property(e => e.MessageCorrelationId)            .HasColumnName("message_correlation_id")                    .HasColumnType("text");
            entity.Property(e => e.MessageRoutingKey)               .HasColumnName("message_routing_key")                       .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.MessageJson)                     .HasColumnName("message_json")                              .HasColumnType("longtext")                                                                                                          .IsRequired();

            entity.Property(e => e.ExceptionType)                   .HasColumnName("exception_type")                            .HasColumnType("longtext")                                                                                                          .IsRequired();
            entity.Property(e => e.ExceptionMessage)                .HasColumnName("exception_message")                         .HasColumnType("longtext")                                                                                                          .IsRequired();
            entity.Property(e => e.ExceptionStackTrace)             .HasColumnName("exception_stack_trace")                     .HasColumnType("longtext")                                                                                                          .IsRequired();
        });

        // log__user_modification_events
        modelBuilder.Entity<LogUserModificationEventEntityModel>(entity =>
        {
            entity.ToTable("log__user_modification_events");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.UserId)                          .HasColumnName("user_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.EntityType)                      .HasColumnName("entity_type")                               .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<UserEntityTypeEnum>())                     .IsRequired();
            entity.Property(e => e.EntityId)                        .HasColumnName("entity_id")                                 .HasColumnType("char(36)");
            entity.Property(e => e.Action)                          .HasColumnName("action")                                    .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<AuditLogActionTypeEnum>())                 .IsRequired();
            entity.Property(e => e.PropertyName)                    .HasColumnName("property_name")                             .HasColumnType("text");
            entity.Property(e => e.PreviousValue)                   .HasColumnName("previous_value")                            .HasColumnType("text");
            entity.Property(e => e.NewValue)                        .HasColumnName("new_value")                                 .HasColumnType("text");
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.User)                              .WithMany(u => u.EventLog)                                  .HasForeignKey(e => e.UserId)                   .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.UserId, e.CreatedAtUtc });
        });

        // system__bulletin
        modelBuilder.Entity<SystemBulletinEntryEntityModel>(entity =>
        {
            entity.ToTable("system__bulletin");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            
            entity.Property(e => e.Severity)                        .HasColumnName("severity")                                  .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<SystemBulletinMessageSeverityEnum>())      .IsRequired();
            entity.Property(e => e.Title)                           .HasColumnName("title")                                     .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Content)                         .HasColumnName("content")                                   .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.IsActive)                        .HasColumnName("is_active")                                 .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            entity.Property(e => e.IsDismissible)                   .HasColumnName("is_dismissible")                            .HasColumnType("tinyint(1)")                                                                                                        .IsRequired();
            entity.Property(e => e.StartsAtUtc)                     .HasColumnName("starts_at_utc")                             .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            entity.Property(e => e.EndsAtUtc)                       .HasColumnName("ends_at_utc")                               .HasColumnType("datetime");
            entity.Property(e => e.TargetAudience)                  .HasColumnName("target_audience")                           .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<SystemBulletinMessageTargetAudienceEnum>()).IsRequired();
            entity.Property(e => e.SpecificUserId)                  .HasColumnName("specific_user_id")                          .HasColumnType("char(36)");


            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.SpecificUser)                      .WithMany(u => u.TargetedBulletins)                         .HasForeignKey(e => e.SpecificUserId)           .OnDelete(DeleteBehavior.SetNull);
        });

        // system__settings
        modelBuilder.Entity<SystemSettingEntityModel>(entity =>
        {
            entity.ToTable("system__settings");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            
            entity.Property(e => e.ConfigKey)                       .HasColumnName("config_key")                                .HasColumnType("varchar(191)")          .HasConversion(new JsonPropertyNameEnumConverter<SystemSettingKeyEnum>())                   .IsRequired();
            entity.Property(e => e.ValueType)                       .HasColumnName("value_type")                                .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<SystemSettingValueTypeEnum>())             .IsRequired();
            entity.Property(e => e.ConfigValue)                     .HasColumnName("config_value")                              .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.ReasonForModification)           .HasColumnName("reason_for_modification")                   .HasColumnType("text")                                                                                                              .IsRequired();


            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => new { e.ConfigKey, e.CreatedAtUtc });
        });

        // system__waf__ip_blacklist
        modelBuilder.Entity<SystemWafIpBlacklistEntryEntityModel>(entity =>
        {
            entity.ToTable("system__waf__ip_blacklist");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            
            entity.Property(e => e.IpAddress)                       .HasColumnName("ip_address")                                .HasColumnType("varchar(45)")           .HasConversion(new IpAddressConverter())                                                    .IsRequired();
            entity.Property(e => e.JustificationForBlacklist)       .HasColumnName("justification_for_blacklist")               .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.IsPermanent)                     .HasColumnName("is_permanent")                              .HasColumnType("tinyint(1)")                                                                                                        .IsRequired();
            
            entity.Property(e => e.ExpiresAtUtc)                    .HasColumnName("expires_at_utc")                            .HasColumnType("datetime");
            entity.Property(e => e.UnblacklistedAtUtc)              .HasColumnName("unblacklisted_at_utc")                      .HasColumnType("datetime");
            entity.Property(e => e.UnblacklistedBy)                 .HasColumnName("unblacklisted_by")                          .HasColumnType("char(36)");
            entity.Property(e => e.JustificationForUnblacklist)     .HasColumnName("justification_for_unblacklist")             .HasColumnType("text");


            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.UnblockedByUser)                   .WithMany()                                                 .HasForeignKey(e => e.UnblacklistedBy)          .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.IpAddress);
        });

        // system__waf__ip_whitelist
        modelBuilder.Entity<SystemWafIpWhitelistEntryEntityModel>(entity =>
        {
            entity.ToTable("system__waf__ip_whitelist");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            
            entity.Property(e => e.IpAddress)                       .HasColumnName("ip_address")                                .HasColumnType("varchar(45)")           .HasConversion(new IpAddressConverter())                                                    .IsRequired();
            entity.Property(e => e.JustificationForWhitelist)       .HasColumnName("justification_for_whitelist")               .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.IsPermanent)                     .HasColumnName("is_permanent")                              .HasColumnType("tinyint(1)")                                                                                                        .IsRequired();
            
            entity.Property(e => e.ExpiresAtUtc)                    .HasColumnName("expires_at_utc")                            .HasColumnType("datetime");
            entity.Property(e => e.UnwhitelistedAtUtc)              .HasColumnName("unwhitelisted_at_utc")                      .HasColumnType("datetime");
            entity.Property(e => e.UnwhitelistedBy)                 .HasColumnName("unwhitelisted_by")                          .HasColumnType("char(36)");
            entity.Property(e => e.JustificationForUnwhitelist)     .HasColumnName("justification_for_unwhitelist")             .HasColumnType("text");


            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.IpAddress);
        });

        // system__waf__user_blacklist
        modelBuilder.Entity<SystemWafUserBlacklistEntryEntityModel>(entity =>
        {
            entity.ToTable("system__waf__user_blacklist");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            
            entity.Property(e => e.UserId)                          .HasColumnName("user_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.JustificationForBlacklist)       .HasColumnName("justification_for_blacklist")               .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.IsPermanent)                     .HasColumnName("is_permanent")                              .HasColumnType("tinyint(1)")                                                                                                        .IsRequired();
            
            entity.Property(e => e.ExpiresAtUtc)                    .HasColumnName("expires_at_utc")                            .HasColumnType("datetime");
            entity.Property(e => e.UnblacklistedAtUtc)              .HasColumnName("unblacklisted_at_utc")                      .HasColumnType("datetime");
            entity.Property(e => e.UnblacklistedBy)                 .HasColumnName("unblacklisted_by")                          .HasColumnType("char(36)");
            entity.Property(e => e.JustificationForUnblacklist)     .HasColumnName("justification_for_unblacklist")             .HasColumnType("text");


            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.BlockedUser)                       .WithMany()                                                 .HasForeignKey(e => e.UserId)                   .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.UnblockedByUser)                   .WithMany()                                                 .HasForeignKey(e => e.UnblacklistedBy)          .OnDelete(DeleteBehavior.SetNull);
        });

        // system__waf__user_whitelist
        modelBuilder.Entity<SystemWafUserWhitelistEntryEntityModel>(entity =>
        {
            entity.ToTable("system__waf__user_whitelist");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            
            entity.Property(e => e.UserId)                          .HasColumnName("user_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.JustificationForWhitelist)       .HasColumnName("justification_for_whitelist")               .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.IsPermanent)                     .HasColumnName("is_permanent")                              .HasColumnType("tinyint(1)")                                                                                                        .IsRequired();
            
            entity.Property(e => e.ExpiresAtUtc)                    .HasColumnName("expires_at_utc")                            .HasColumnType("datetime");
            entity.Property(e => e.UnwhitelistedAtUtc)              .HasColumnName("unwhitelisted_at_utc")                      .HasColumnType("datetime");
            entity.Property(e => e.UnwhitelistedBy)                 .HasColumnName("unwhitelisted_by")                          .HasColumnType("char(36)");
            entity.Property(e => e.JustificationForUnwhitelist)     .HasColumnName("justification_for_unwhitelist")             .HasColumnType("text");


            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
        });

        // user__users
        modelBuilder.Entity<UserEntityModel>(entity =>
        {
            entity.ToTable("user__users");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.EmailAddress)                    .HasColumnName("email_address")                             .HasColumnType("varchar(320)");
            entity.Property(e => e.PasswordHash)                    .HasColumnName("password_hash")                             .HasColumnType("text");
            entity.Property(e => e.FullName)                        .HasColumnName("full_name")                                 .HasColumnType("text")                                                                                                              .IsRequired();

            entity.Property(e => e.LanguagePreference)              .HasColumnName("language_preference")                       .HasColumnType("text")                                                          .HasDefaultValue("en-GB")                           .IsRequired();
            
            entity.Property(e => e.TelephoneNumber)                 .HasColumnName("telephone_number")                          .HasColumnType("text");
            entity.Property(e => e.DateOfBirth)                     .HasColumnName("date_of_birth")                             .HasColumnType("date");
            
            entity.Property(e => e.AddressLine1)                    .HasColumnName("address_line_1")                            .HasColumnType("text");
            entity.Property(e => e.AddressLine2)                    .HasColumnName("address_line_2")                            .HasColumnType("text");
            entity.Property(e => e.Town)                            .HasColumnName("town")                                      .HasColumnType("text");
            entity.Property(e => e.County)                          .HasColumnName("county")                                    .HasColumnType("text");
            entity.Property(e => e.Postcode)                        .HasColumnName("postcode")                                  .HasColumnType("text");
            entity.Property(e => e.Country)                         .HasColumnName("country")                                   .HasColumnType("text");

            entity.Property(e => e.TotpSecret)                      .HasColumnName("totp_secret")                               .HasColumnType("text");
            entity.Property(e => e.TotpEnabled)                     .HasColumnName("totp_enabled")                              .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            entity.Property(e => e.TotpEnabledAtUtc)                .HasColumnName("totp_enabled_at_utc")                       .HasColumnType("datetime");
            
            entity.Property(e => e.HasEmailAddressBeenVerified)     .HasColumnName("has_email_address_been_verified")           .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            entity.Property(e => e.AllowLogin)                      .HasColumnName("allow_login")                               .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            entity.Property(e => e.MustChangePassword)              .HasColumnName("must_change_password")                      .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();

            entity.Property(e => e.IsAdministrator)                 .HasColumnName("is_administrator")                          .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            entity.Property(e => e.IsCaseWorker)                    .HasColumnName("is_case_worker")                            .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            entity.Property(e => e.IsCaseWorkerManager)             .HasColumnName("is_case_worker_manager")                    .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            
            entity.Property(e => e.DeletionRequested)               .HasColumnName("deletion_requested")                        .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            entity.Property(e => e.DeletionRequestReason)           .HasColumnName("deletion_request_reason")                   .HasColumnType("text");

            entity.Property(e => e.OnboardingCompletedAtUtc)        .HasColumnName("onboarding_completed_at_utc")               .HasColumnType("datetime");

            entity.Property(e => e.MergedIntoUserId)                .HasColumnName("merged_into_user_id")                       .HasColumnType("char(36)");
            entity.Property(e => e.MergedAtUtc)                     .HasColumnName("merged_at_utc")                             .HasColumnType("datetime");
            entity.Property(e => e.MergedByUserId)                  .HasColumnName("merged_by_user_id")                         .HasColumnType("char(36)");
            entity.Property(e => e.ConcurrencyStamp)                .HasColumnName("concurrency_stamp")                         .HasColumnType("char(36)")              .IsConcurrencyToken()                                                                       .IsRequired();



            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.MergedIntoUser)                    .WithMany()                                                 .HasForeignKey(e => e.MergedIntoUserId)         .OnDelete(DeleteBehavior.Restrict).HasConstraintName("FK_user__users_merged_into_user_id");
            entity.HasOne(e => e.MergedByUser)                      .WithMany()                                                 .HasForeignKey(e => e.MergedByUserId)           .OnDelete(DeleteBehavior.SetNull).HasConstraintName("FK_user__users_merged_by_user_id");

            entity.HasIndex(e => e.EmailAddress).IsUnique();
            entity.HasIndex(e => e.MergedIntoUserId);
        });

        // user__additional_properties
        modelBuilder.Entity<UserAdditionalPropertyEntityModel>(entity =>
        {
            entity.ToTable("user__additional_properties");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.UserId)                          .HasColumnName("user_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.GroupId)                         .HasColumnName("group_id")                                  .HasColumnType("char(36)");
            entity.Property(e => e.DefinitionId)                    .HasColumnName("definition_id")                             .HasColumnType("char(36)");
            entity.Property(e => e.DisplayName)                     .HasColumnName("display_name")                              .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Content)                         .HasColumnName("content")                                   .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.ContentType)                     .HasColumnName("content_type")                              .HasColumnType("text")                                                                                                              .IsRequired();
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.User)                              .WithMany(u => u.AdditionalProperties)                      .HasForeignKey(e => e.UserId)                   .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Group)                             .WithMany(g => g.Properties)                                .HasForeignKey(e => e.GroupId)                  .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.Definition)                        .WithMany(d => d.Properties)                                .HasForeignKey(e => e.DefinitionId)             .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.DefinitionId);
        });

        // user__additional_property_groups
        modelBuilder.Entity<UserAdditionalPropertyGroupEntityModel>(entity =>
        {
            entity.ToTable("user__additional_property_groups");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CanonicalName)                   .HasColumnName("canonical_name")                            .HasColumnType("varchar(191)")                                                                                                      .IsRequired();
            entity.Property(e => e.SortOrder)                       .HasColumnName("sort_order")                                .HasColumnType("int")                                                                                                               .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.CanonicalName).IsUnique();
        });

        // user__additional_property_group_translations
        modelBuilder.Entity<UserAdditionalPropertyGroupTranslationEntityModel>(entity =>
        {
            entity.ToTable("user__additional_property_group_translations");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.UserAdditionalPropertyGroupId)   .HasColumnName("group_id")                                  .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.LanguageCode)                    .HasColumnName("language_code")                             .HasColumnType("varchar(35)")                                                                                                       .IsRequired();
            entity.Property(e => e.Translation)                     .HasColumnName("translation")                               .HasColumnType("text")                                                                                                              .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.UserAdditionalPropertyGroup)       .WithMany(g => g.Translations)                              .HasForeignKey(e => e.UserAdditionalPropertyGroupId).OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.UserAdditionalPropertyGroupId, e.LanguageCode }).IsUnique();
        });

        // user__additional_property_definitions
        modelBuilder.Entity<UserAdditionalPropertyDefinitionEntityModel>(entity =>
        {
            entity.ToTable("user__additional_property_definitions");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.CanonicalName)                   .HasColumnName("canonical_name")                            .HasColumnType("varchar(191)")                                                                                                      .IsRequired();
            entity.Property(e => e.Description)                     .HasColumnName("description")                               .HasColumnType("text");
            entity.Property(e => e.DataType)                        .HasColumnName("data_type")                                 .HasColumnType("text")                          .HasConversion(new JsonPropertyNameEnumConverter<AdditionalPropertyDataTypeEnum>()) .IsRequired();
            entity.Property(e => e.DataEnumeratorId)                .HasColumnName("data_enumerator_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.DefaultGroupId)                  .HasColumnName("default_group_id")                          .HasColumnType("char(36)");
            entity.Property(e => e.IsBuiltIn)                       .HasColumnName("is_built_in")                               .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            entity.Property(e => e.IsActive)                        .HasColumnName("is_active")                                 .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(true)                              .IsRequired();
            entity.Property(e => e.SortOrder)                       .HasColumnName("sort_order")                                .HasColumnType("int")                                                           .HasDefaultValue(0)                                 .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.DataEnumerator)                    .WithMany()                                                 .HasForeignKey(e => e.DataEnumeratorId)         .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.DefaultGroup)                      .WithMany()                                                 .HasForeignKey(e => e.DefaultGroupId)           .OnDelete(DeleteBehavior.SetNull);

            entity.HasIndex(e => e.CanonicalName).IsUnique();
        });

        // user__additional_property_definition_translations
        modelBuilder.Entity<UserAdditionalPropertyDefinitionTranslationEntityModel>(entity =>
        {
            entity.ToTable("user__additional_property_definition_translations");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.UserAdditionalPropertyDefinitionId) .HasColumnName("definition_id")                          .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.LanguageCode)                    .HasColumnName("language_code")                             .HasColumnType("varchar(35)")                                                                                                       .IsRequired();
            entity.Property(e => e.Translation)                     .HasColumnName("translation")                               .HasColumnType("text")                                                                                                              .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.UserAdditionalPropertyDefinition)  .WithMany(d => d.Translations)                              .HasForeignKey(e => e.UserAdditionalPropertyDefinitionId) .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.UserAdditionalPropertyDefinitionId, e.LanguageCode }).IsUnique();
        });

        // user__additional_property_definition_aliases
        modelBuilder.Entity<UserAdditionalPropertyDefinitionAliasEntityModel>(entity =>
        {
            entity.ToTable("user__additional_property_definition_aliases");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.UserAdditionalPropertyDefinitionId) .HasColumnName("definition_id")                          .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.Alias)                           .HasColumnName("alias")                                     .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.NormalisedAlias)                 .HasColumnName("normalised_alias")                          .HasColumnType("varchar(191)")                                                                                                      .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.UserAdditionalPropertyDefinition)  .WithMany(d => d.Aliases)                                   .HasForeignKey(e => e.UserAdditionalPropertyDefinitionId) .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.NormalisedAlias).IsUnique();
            entity.HasIndex(e => e.UserAdditionalPropertyDefinitionId);
        });

        // user__files
        modelBuilder.Entity<UserFileEntityModel>(entity =>
        {
            entity.ToTable("user__files");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            entity.Property(e => e.LastUpdatedAtUtc)                .HasColumnName("last_updated_at_utc")                       .HasColumnType("datetime");
            entity.Property(e => e.LastUpdatedByUserId)             .HasColumnName("last_updated_by_user_id")                   .HasColumnType("char(36)");

            entity.Property(e => e.UserId)                          .HasColumnName("user_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.Filename)                        .HasColumnName("filename")                                  .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.ContentType)                     .HasColumnName("content_type")                              .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Size)                            .HasColumnName("size")                                      .HasColumnType("bigint")                                                                                                            .IsRequired();
            entity.Property(e => e.Hash)                            .HasColumnName("hash")                                      .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.LfsPath)                         .HasColumnName("lfs_path")                                  .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.Description)                     .HasColumnName("description")                               .HasColumnType("text")                                                                                                              .IsRequired();
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany()                                                 .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.LastUpdatedByUser)                 .WithMany()                                                 .HasForeignKey(e => e.LastUpdatedByUserId)      .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.User)                              .WithMany(u => u.Files)                                     .HasForeignKey(e => e.UserId)                   .OnDelete(DeleteBehavior.Cascade);
        });

        // user__password_set_tokens
        modelBuilder.Entity<PasswordSetTokenEntityModel>(entity =>
        {
            entity.ToTable("user__password_set_tokens");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");
            
            entity.Property(e => e.UserId)                          .HasColumnName("user_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.TokenHash)                       .HasColumnName("token_hash")                                .HasColumnType("varchar(128)")                                                                                                      .IsRequired();
            entity.Property(e => e.ExpiresAtUtc)                    .HasColumnName("expires_at_utc")                            .HasColumnType("datetime")                                                                                                          .IsRequired();
            entity.Property(e => e.UsedAtUtc)                       .HasColumnName("used_at_utc")                               .HasColumnType("datetime");
            entity.Property(e => e.Reason)                          .HasColumnName("reason")                                    .HasColumnType("text")                  .HasConversion(new JsonPropertyNameEnumConverter<PasswordSetTokenReasonEnum>())             .IsRequired();
            
            entity.HasOne(e => e.CreatedByUser)                     .WithMany(u => u.CreatedPasswordSetTokens)                  .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(e => e.User)                              .WithMany(u => u.PasswordSetTokens)                         .HasForeignKey(e => e.UserId)                   .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.TokenHash);
        });

        // user__refresh_tokens
        modelBuilder.Entity<RefreshTokenEntityModel>(entity =>
        {
            entity.ToTable("user__refresh_tokens");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)");

            entity.Property(e => e.TokenHash)                       .HasColumnName("token_hash")                                .HasColumnType("varchar(128)")                                                                                                      .IsRequired();
            entity.Property(e => e.ExpiresAtUtc)                    .HasColumnName("expires_at_utc")                            .HasColumnType("datetime")                                                                                                          .IsRequired();

            entity.HasOne(e => e.CreatedByUser)                     .WithMany(u => u.RefreshTokens)                             .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.TokenHash);
        });

        // user__totp_recovery_codes
        modelBuilder.Entity<TotpRecoveryCodeEntityModel>(entity =>
        {
            entity.ToTable("user__totp_recovery_codes");
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.CodeHash)                        .HasColumnName("code_hash")                                 .HasColumnType("text")                                                                                                              .IsRequired();
            entity.Property(e => e.IsUsed)                          .HasColumnName("is_used")                                   .HasColumnType("tinyint(1)")                                                    .HasDefaultValue(false)                             .IsRequired();
            entity.Property(e => e.UsedAtUtc)                       .HasColumnName("used_at_utc")                               .HasColumnType("datetime");

            entity.HasOne(e => e.CreatedByUser)                     .WithMany(u => u.TotpRecoveryCodes)                         .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.Cascade);
        });

        // user__wemwbs_assessments
        modelBuilder.Entity<WemwbsAssessmentEntityModel>(entity =>
        {
            entity.ToTable("user__wemwbs_assessments");
            entity.HasKey(e => e.Id);



            entity.Property(e => e.Id)                              .HasColumnName("id")                                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            entity.Property(e => e.CreatedAtUtc)                    .HasColumnName("created_at_utc")                            .HasColumnType("datetime")                                                      .HasDefaultValueSql("UTC_TIMESTAMP()")              .IsRequired();
            
            entity.Property(e => e.CreatedByUserId)                 .HasColumnName("created_by_user_id")                        .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.UserId)                          .HasColumnName("user_id")                                   .HasColumnType("char(36)")                                                                                                          .IsRequired();
            
            entity.Property(e => e.OptimismScore)                   .HasColumnName("optimism_score")                            .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.UsefulnessScore)                 .HasColumnName("usefulness_score")                          .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.RelaxedScore)                    .HasColumnName("relaxed_score")                             .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.InterestedInPeopleScore)         .HasColumnName("interested_in_people_score")                .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.SpareEnergyScore)                .HasColumnName("spare_energy_score")                        .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.ProblemHandlingScore)            .HasColumnName("problem_handling_score")                    .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.ClearThoughtScore)               .HasColumnName("clear_thought_score")                       .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.FeelingGoodSelfScore)            .HasColumnName("feeling_good_self_score")                   .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.FeelingCloseToPeopleScore)       .HasColumnName("feeling_close_to_people_score")             .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.ConfidenceScore)                 .HasColumnName("confidence_score")                          .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.MakingUpOwnMindScore)            .HasColumnName("making_up_own_mind_score")                  .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.FeelingLovedScore)               .HasColumnName("feeling_loved_score")                       .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.InterestedInNewThingsScore)      .HasColumnName("interested_in_new_things_score")            .HasColumnType("int")                                                                                                               .IsRequired();
            entity.Property(e => e.FeelingCheerfulScore)            .HasColumnName("feeling_cheerful_score")                    .HasColumnType("int")                                                                                                               .IsRequired();



            entity.HasOne(e => e.CreatedByUser)                     .WithMany(u => u.CreatedWEMWBSAssessments)                  .HasForeignKey(e => e.CreatedByUserId)          .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.User)                              .WithMany(u => u.WEMWBSAssessments)                         .HasForeignKey(e => e.UserId)                   .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => new { e.UserId, e.CreatedAtUtc });
        });
    }
}
