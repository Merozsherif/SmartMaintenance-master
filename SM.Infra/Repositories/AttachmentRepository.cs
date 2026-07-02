using Microsoft.EntityFrameworkCore;
using SM.Application.Interfaces;
using SM.Core.Entities;
using SM.Infra.Data;
using SM.Infra.Repositories.General;

namespace SM.Infra.Repositories;

public class AttachmentRepository(DatabaseContext ctx) : Repository<Attachment>(ctx), IAttachmentRepository
{
      readonly DatabaseContext context = ctx;
      DbSet<Attachment> Set() => context.Set<Attachment>();

      public async Task<IEnumerable<Attachment>> GetByRequestId(int requestId)
      {
            return await Set().Where(x => x.MaintenanceRequestId == requestId).ToListAsync();
      }

      public async Task<Attachment?> GetByStoredFileName(string storedFileName)
      {
            return await Set().FirstOrDefaultAsync(x => x.StoredFileName == storedFileName);
      }

      public async Task<IEnumerable<Attachment>> GetByUploaderId(int userId)
      {
            return await Set().Where(x => x.UploadedById == userId).ToListAsync();
      }
}
