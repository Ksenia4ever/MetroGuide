using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Interfaces
{
    public interface IMetroLineRepository
    {
        Task<List<MetroLine>> GetAllWithStationsAsync(
            CancellationToken cancellationToken = default);
    }
}