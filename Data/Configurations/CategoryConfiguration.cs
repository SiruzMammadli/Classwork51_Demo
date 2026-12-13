
namespace Demo.Data.Configurations;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Name).HasMaxLength(50).IsRequired();
        builder.Property(c => c.Type).HasConversion<string>().HasMaxLength(10);

        builder.HasData(
            new Category { Id = 1, Name = "Maaş", Type = TransactionType.Income },
            new Category { Id = 2, Name = "Freelance", Type = TransactionType.Income },
            new Category { Id = 3, Name = "Yemək", Type = TransactionType.Expense },
            new Category { Id = 4, Name = "Nəqliyyat", Type = TransactionType.Expense },
            new Category { Id = 5, Name = "Kommunal", Type = TransactionType.Expense },
            new Category { Id = 6, Name = "Əyləncə", Type = TransactionType.Expense });
    }
}
