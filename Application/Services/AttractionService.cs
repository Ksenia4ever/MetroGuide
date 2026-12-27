using MetroGuide.Application.DTOs;
using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Services
{
    public class AttractionService : IAttractionService
    {
        private readonly IAttractionRepository _attractionRepository;

        public AttractionService(
            IAttractionRepository attractionRepository)
        {
            _attractionRepository = attractionRepository;
        }

        public async Task<List<AttractionDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var attractions =
                await _attractionRepository.GetAllAsync(
                    cancellationToken);

            return attractions
                .Select(MapAttraction)
                .ToList();
        }

        public async Task<AttractionDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var attraction =
                await _attractionRepository.GetByIdAsync(
                    id,
                    cancellationToken);

            return attraction is null
                ? null
                : MapAttraction(attraction);
        }

        public async Task<List<StationAttractionDto>> GetByStationIdAsync(
            int stationId,
            CancellationToken cancellationToken = default)
        {
            var items =
                await _attractionRepository.GetByStationIdAsync(
                    stationId,
                    cancellationToken);

            return items
                .Select(item => new StationAttractionDto
                {
                    AttractionId = item.AttractionId,
                    Name = item.Attraction.Name,
                    Description = item.Attraction.Description,
                    DistanceMeters = item.DistanceMeters,
                    WalkingMinutes = item.WalkingMinutes,

                    PreviewUrl = item.Attraction.Media
                        .FirstOrDefault(media => media.MediaType == "image")
                        ?.Url
                })
                .ToList();
        }

        public async Task<List<AttractionDto>> SearchAsync(
            string name,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return new List<AttractionDto>();
            }

            var attractions =
                await _attractionRepository.SearchAsync(
                    name.Trim(),
                    cancellationToken);

            return attractions
                .Select(MapAttraction)
                .ToList();
        }

        private static AttractionDto MapAttraction(
            Attraction attraction)
        {
            return new AttractionDto
            {
                Id = attraction.Id,
                Name = attraction.Name,
                Description = attraction.Description,
                TextGuide = attraction.TextGuide,
                Latitude = attraction.Latitude,
                Longitude = attraction.Longitude,

                Media = attraction.Media
                    .Select(media => new AttractionMediaDto
                    {
                        Id = media.Id,
                        Url = media.Url,
                        MediaType = media.MediaType
                    })
                    .ToList()
            };
        }
    }
}