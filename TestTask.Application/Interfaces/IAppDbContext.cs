using Microsoft.EntityFrameworkCore;
using TestTask.Domain.Entities;

namespace TestTask.Application.Interfaces;

public interface IAppDbContext
{
    DbSet<ValueRecord> Values { get; }
    DbSet<ResultRecord> Results { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}