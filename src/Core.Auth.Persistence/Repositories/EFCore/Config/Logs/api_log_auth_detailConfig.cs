using Core.Auth.Domain.Entities;
using Core.Auth.Shared.Constants;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.Auth.Persistence.Repositories.EFCore.Config.Logs
{
    public class api_log_auth_detailConfig : IEntityTypeConfiguration<api_log_auth_detail>
    {
        public void Configure(EntityTypeBuilder<api_log_auth_detail> builder)
        {
            builder.ToTable("api_log_auth_detail");
            builder.HasKey(p => p.api_log_auth_detail_id);
            builder.Property(x => x.data_message).HasColumnType("text");

            builder.Property(e => e.api_log_auth_header_id).HasColumnName("api_log_auth_header_id");

            builder.Property(e => e.api_log_auth_detail_id)
              .HasColumnName("api_log_auth_detail_id")
              .UseIdentityAlwaysColumn();

            builder.HasOne(x => x.api_log_auth_header)
               .WithMany(h => h.api_log_auth_detail)
               .HasForeignKey(x => x.api_log_auth_header_id)
               .HasConstraintName("fk_auth_header_detail");
        }
    }
}
