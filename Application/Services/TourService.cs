using MetroGuide.Application.DTOs;
using MetroGuide.Application.Interfaces;
using MetroGuide.Domain.Entities;

namespace MetroGuide.Application.Services
{
    public class TourService : ITourService
    {
        private readonly ITourRepository _tourRepository;

        public TourService(ITourRepository tourRepository)
        {
            _tourRepository = tourRepository;
        }

        public async Task<List<TourDto>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            var tours =
                await _tourRepository.GetAllAsync(cancellationToken);

            return tours
                .Select(MapToDto)
                .ToList();
        }

        public async Task<TourDetailsDto?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            var tour =
                await _tourRepository.GetByIdAsync(
                    id,
                    cancellationToken);

            if (tour is null)
            {
                return null;
            }

            return new TourDetailsDto
            {
                Id = tour.Id,
                Title = tour.Title,
                Description = tour.Description,
                DurationMinutes = tour.DurationMinutes,
                StopsCount = tour.TourStops.Count,

                Themes = tour.TourThemeLinks
                    .Select(link => new TourThemeDto
                    {
                        Id = link.TourTheme.Id,
                        Name = link.TourTheme.Name
                    })
                    .ToList(),

                Stops = tour.TourStops
                    .OrderBy(stop => stop.StopOrder)
                    .Select(stop => new TourStopDto
                    {
                        Id = stop.Id,
                        StopOrder = stop.StopOrder,
                        GuideComment = stop.GuideComment,
                        MetroStationId = stop.MetroStationId,
                        MetroStationName = stop.MetroStation.Name,

                        Attractions = stop.TourStopAttractions
                            .Select(link => new TourStopAttractionDto
                            {
                                Id = link.Attraction.Id,
                                Name = link.Attraction.Name,
                                Description = link.Attraction.Description
                            })
                            .ToList()
                    })
                    .ToList()
            };
        }

        public async Task<List<TourDto>> SearchAsync(
            TourSearchRequest request,
            CancellationToken cancellationToken = default)
        {
            var tours = await _tourRepository.SearchAsync(
                request.Title,
                request.ThemeId,
                request.AttractionId,
                request.StationId,
                cancellationToken);

            return tours
                .Select(MapToDto)
                .ToList();
        }

        private static TourDto MapToDto(Tour tour)
        {
            return new TourDto
            {
                Id = tour.Id,
                Title = tour.Title,
                Description = tour.Description,
                DurationMinutes = tour.DurationMinutes,
                StopsCount = tour.TourStops.Count,

                Themes = tour.TourThemeLinks
                    .Select(link => new TourThemeDto
                    {
                        Id = link.TourTheme.Id,
                        Name = link.TourTheme.Name
                    })
                    .ToList()
            };
        }
    }
}