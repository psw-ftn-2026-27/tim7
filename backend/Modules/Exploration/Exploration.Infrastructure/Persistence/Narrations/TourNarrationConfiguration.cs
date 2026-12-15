using Exploration.Domain.Narrations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Exploration.Infrastructure.Persistence.Narrations;

internal static class TourNarrationConfiguration
{
    public static void ConfigureTourNarrations(this ModelBuilder modelBuilder)
    {
        ConfigureTourNarration(modelBuilder.Entity<TourNarration>());
    }

    private static void ConfigureTourNarration(EntityTypeBuilder<TourNarration> builder)
    {
        // A tour has at most one narration; the index guards it against two simultaneous enables.
        builder.HasIndex(narration => narration.TourId).IsUnique();

        builder.OwnsOne(narration => narration.VoiceSettings, voiceSettings =>
        {
            voiceSettings.Property(settings => settings.Voice).HasMaxLength(100);
            voiceSettings.Property(settings => settings.Speed).HasConversion<string>().HasMaxLength(20);
        });
        builder.Navigation(narration => narration.VoiceSettings).IsRequired();

        builder.OwnsMany(narration => narration.Recordings, recordings =>
        {
            recordings.ToTable("AudioRecordings");
            recordings.WithOwner().HasForeignKey("TourNarrationId");
            recordings.HasKey(recording => recording.Id);
            // The ID is generated in the constructor; without this EF would take a new recording for an existing row.
            recordings.Property(recording => recording.Id).ValueGeneratedNever();
            recordings.Property(recording => recording.File).HasMaxLength(100);
            recordings.OwnsOne(recording => recording.VoiceSettings, voiceSettings =>
            {
                voiceSettings.Property(settings => settings.Voice).HasMaxLength(100);
                voiceSettings.Property(settings => settings.Speed).HasConversion<string>().HasMaxLength(20);
            });
            recordings.Navigation(recording => recording.VoiceSettings).IsRequired();
        });
    }
}
