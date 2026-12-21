using MetroGuide.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MetroGuide.Infrastructure.Data.Seed
{
    public static class TourSeeder
    {
        public static async Task SeedAsync(MetroGuideDbContext context)
        {
            await SeedToursAsync(context);
            await SeedTourStopAttractionsAsync(context);
        }

        private static async Task SeedToursAsync(
            MetroGuideDbContext context)
        {
            if (await context.Tours.AnyAsync())
            {
                return;
            }

            var historyTheme = await context.TourThemes
                .SingleAsync(x => x.Name == "Історія");

            var architectureTheme = await context.TourThemes
                .SingleAsync(x => x.Name == "Архітектура");

            var natureTheme = await context.TourThemes
                .SingleAsync(x => x.Name == "Природа");

            var modernKyivTheme = await context.TourThemes
                .SingleAsync(x => x.Name == "Сучасний Київ");

            var goldenGateStation = await context.MetroStations
                .SingleAsync(x => x.Name == "Золоті ворота");

            var maidanStation = await context.MetroStations
                .SingleAsync(x => x.Name == "Майдан Незалежності");

            var arsenalnaStation = await context.MetroStations
                .SingleAsync(x => x.Name == "Арсенальна");

            var kontraktovaStation = await context.MetroStations
                .SingleAsync(x => x.Name == "Контрактова площа");

            var universityStation = await context.MetroStations
                .SingleAsync(x => x.Name == "Університет");

            var historicalKyiv = new Tour
            {
                Title = "Історичний Київ",
                Description =
                    "Екскурсія історичним центром Києва з відвідуванням відомих пам'яток столиці.",
                DurationMinutes = 150
            };

            var architecturalKyiv = new Tour
            {
                Title = "Архітектурні шедеври столиці",
                Description =
                    "Маршрут визначними архітектурними пам'ятками та історичними районами Києва.",
                DurationMinutes = 120
            };

            var kyivInDetails = new Tour
            {
                Title = "Київ у деталях",
                Description =
                    "Прогулянка центральними районами міста, що поєднує історичний та сучасний Київ.",
                DurationMinutes = 105
            };

            context.Tours.AddRange(
                historicalKyiv,
                architecturalKyiv,
                kyivInDetails);

            await context.SaveChangesAsync();

            context.TourThemeLinks.AddRange(
                new TourThemeLink
                {
                    TourId = historicalKyiv.Id,
                    TourThemeId = historyTheme.Id
                },
                new TourThemeLink
                {
                    TourId = historicalKyiv.Id,
                    TourThemeId = architectureTheme.Id
                },
                new TourThemeLink
                {
                    TourId = architecturalKyiv.Id,
                    TourThemeId = architectureTheme.Id
                },
                new TourThemeLink
                {
                    TourId = architecturalKyiv.Id,
                    TourThemeId = historyTheme.Id
                },
                new TourThemeLink
                {
                    TourId = kyivInDetails.Id,
                    TourThemeId = modernKyivTheme.Id
                },
                new TourThemeLink
                {
                    TourId = kyivInDetails.Id,
                    TourThemeId = natureTheme.Id
                });

            context.TourStops.AddRange(
                // Історичний Київ
                new TourStop
                {
                    TourId = historicalKyiv.Id,
                    MetroStationId = goldenGateStation.Id,
                    StopOrder = 1,
                    GuideComment =
                        "Початок екскурсії біля станції «Золоті ворота»."
                },
                new TourStop
                {
                    TourId = historicalKyiv.Id,
                    MetroStationId = maidanStation.Id,
                    StopOrder = 2,
                    GuideComment =
                        "Прогулянка центральною частиною Києва."
                },
                new TourStop
                {
                    TourId = historicalKyiv.Id,
                    MetroStationId = arsenalnaStation.Id,
                    StopOrder = 3,
                    GuideComment =
                        "Завершення маршруту в історичній частині Печерська."
                },

                // Архітектурні шедеври столиці
                new TourStop
                {
                    TourId = architecturalKyiv.Id,
                    MetroStationId = kontraktovaStation.Id,
                    StopOrder = 1,
                    GuideComment =
                        "Початок маршруту на Подолі."
                },
                new TourStop
                {
                    TourId = architecturalKyiv.Id,
                    MetroStationId = goldenGateStation.Id,
                    StopOrder = 2,
                    GuideComment =
                        "Огляд архітектури історичного центру."
                },
                new TourStop
                {
                    TourId = architecturalKyiv.Id,
                    MetroStationId = universityStation.Id,
                    StopOrder = 3,
                    GuideComment =
                        "Завершення маршруту в центральній частині міста."
                },

                // Київ у деталях
                new TourStop
                {
                    TourId = kyivInDetails.Id,
                    MetroStationId = universityStation.Id,
                    StopOrder = 1,
                    GuideComment =
                        "Початок прогулянки."
                },
                new TourStop
                {
                    TourId = kyivInDetails.Id,
                    MetroStationId = goldenGateStation.Id,
                    StopOrder = 2,
                    GuideComment =
                        "Історичний центр міста."
                },
                new TourStop
                {
                    TourId = kyivInDetails.Id,
                    MetroStationId = maidanStation.Id,
                    StopOrder = 3,
                    GuideComment =
                        "Фінальна частина маршруту."
                });

            await context.SaveChangesAsync();
        }

        private static async Task SeedTourStopAttractionsAsync(
            MetroGuideDbContext context)
        {
            if (await context.TourStopAttractions.AnyAsync())
            {
                return;
            }

            var historicalKyiv = await context.Tours
                .SingleAsync(x => x.Title == "Історичний Київ");

            var goldenGate = await context.Attractions
                .SingleAsync(x => x.Name == "Золоті ворота");

            var sophia = await context.Attractions
                .SingleAsync(x => x.Name == "Софійський собор");

            var maidan = await context.Attractions
                .SingleAsync(x => x.Name == "Майдан Незалежності");

            var lavra = await context.Attractions
                .SingleAsync(x => x.Name == "Києво-Печерська лавра");

            var stops = await context.TourStops
                .Where(x => x.TourId == historicalKyiv.Id)
                .OrderBy(x => x.StopOrder)
                .ToListAsync();

            if (stops.Count < 3)
            {
                return;
            }

            context.TourStopAttractions.AddRange(
                new TourStopAttraction
                {
                    TourStopId = stops[0].Id,
                    AttractionId = goldenGate.Id
                },
                new TourStopAttraction
                {
                    TourStopId = stops[0].Id,
                    AttractionId = sophia.Id
                },
                new TourStopAttraction
                {
                    TourStopId = stops[1].Id,
                    AttractionId = maidan.Id
                },
                new TourStopAttraction
                {
                    TourStopId = stops[2].Id,
                    AttractionId = lavra.Id
                });

            await context.SaveChangesAsync();
        }
    }
}