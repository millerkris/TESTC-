using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage; 
using TestTask.Application.Interfaces;
using TestTask.Domain.Entities;

namespace TestTask.Infrastructure.Data;

public class AppDbContext : DbContext, IAppDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<ValueRecord> Values { get; set; }
    public DbSet<ResultRecord> Results { get; set; }

    private IDbContextTransaction? _currentTransaction;

    public async Task BeginTransactionAsync()
    {
        _currentTransaction = await Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        if (_currentTransaction != null)
        {
            await _currentTransaction.CommitAsync();
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public async Task RollbackTransactionAsync()
    {
        if (_currentTransaction != null)
        {
            await _currentTransaction.RollbackAsync();
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ValueRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.ExecutionTime).IsRequired();
            entity.Property(e => e.Value).IsRequired();
        });

        modelBuilder.Entity<ResultRecord>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.DeltaSeconds).IsRequired();
            entity.Property(e => e.MinDate).IsRequired();
            entity.Property(e => e.AvgExecutionTime).IsRequired();
            entity.Property(e => e.AvgValue).IsRequired();
            entity.Property(e => e.MedianValue).IsRequired();
            entity.Property(e => e.MaxValue).IsRequired();
            entity.Property(e => e.MinValue).IsRequired();
        });
    }
}