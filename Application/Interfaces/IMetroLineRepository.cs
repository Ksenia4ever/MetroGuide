using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Interfaces
{
    public interface IMetroLineRepository
    {
        Task<List<MetroLine>> GetAllWithStationsAsync(
            CancellationToken cancellationToken = default);

        Task<List<MetroStation>> SearchStationsAsync(
            string name,
            CancellationToken cancellationToken = default);
    }
}