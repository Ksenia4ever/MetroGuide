using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Interfaces
{
    public interface IAttractionRepository
    {
        Task<List<Attraction>> GetAllAsync(
            CancellationToken cancellationToken = default);

        Task<Attraction?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<List<StationAttraction>> GetByStationIdAsync(
            int stationId,
            CancellationToken cancellationToken = default);

        Task<List<Attraction>> SearchAsync(
            string name,
            CancellationToken cancellationToken = default);
    }
}