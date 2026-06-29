using Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Api.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Usuario> Usuarios { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
