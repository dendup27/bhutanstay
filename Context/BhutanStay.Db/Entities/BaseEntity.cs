using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BhutanStay.Db.Entities;

public class BaseEntity
{
    [Column("id")]
    [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; }

    [Column("is_active")]
    public bool IsActive { get; set; }
    
    [Column("remark")]
    public string Remark { get; set; }

    [Column("last_changed")]
    public DateTime LastChanged { get; set; }
    
    [Column("transacted_date")]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
    public DateTime TransactedDate { get; set; }
    
    [Column("transacted_by")]
    [Required, MaxLength(50)]
    public string TransactedBy { get; set; }

    [Column("version")]
    public int Version { get; set; }
}

public class TypeConfiguration<T> : IEntityTypeConfiguration<T> where T : BaseEntity
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(x => x.TransactedDate).HasDefaultValueSql("CURRENT_TIMESTAMP");
        builder.Property(x => x.IsActive).HasDefaultValue(true);
    }
}