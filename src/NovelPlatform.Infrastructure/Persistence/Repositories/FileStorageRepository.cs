using NovelPlatform.Domain.Common;
using NovelPlatform.Domain.Entities;
using NovelPlatform.Domain.Repositories;

namespace NovelPlatform.Infrastructure.Persistence.Repositories
{
    public class FileStorageRepository : BaseRepository<FileStorage>, IFileStorageRepo
    {
        public FileStorageRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
    }
}
