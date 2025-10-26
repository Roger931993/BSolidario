using Core.Auth.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.Auth.Persistence.Repositories.EFCore.Config.Logs
{
    public class api_log_auth_headerConfig : IEntityTypeConfiguration<api_log_auth_header>
    {
        public void Configure(EntityTypeBuilder<api_log_auth_header> builder)
        {
            builder.ToTable("api_log_auth_header");
            builder.HasKey(p => p.api_log_auth_header_id);

            builder.Property(e => e.api_log_auth_header_id)
               .HasColumnName("api_log_auth_header_id")
               .UseIdentityAlwaysColumn();
        }
    }
}
