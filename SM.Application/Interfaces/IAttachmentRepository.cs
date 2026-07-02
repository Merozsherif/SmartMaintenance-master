using SM.Application.Interfaces.General;
using SM.Core.Entities;

namespace SM.Application.Interfaces;

public interface IAttachmentRepository : IRepository<Attachment>
{
      Task<IEnumerable<Attachment>> GetByRequestId(int requestId);
      Task<IEnumerable<Attachment>> GetByUploaderId(int userId);
      Task<Attachment?> GetByStoredFileName(string storedFileName);
}
