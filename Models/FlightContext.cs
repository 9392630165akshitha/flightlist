using Microsoft.EntityFrameworkCore;
using System;

namespace FlightList.Models
{
    public class FlightContext : DbContext
    {
        public FlightContext(DbContextOptions<FlightContext> options)
            : base(options)
        { }

        public DbSet<Flight> Flights { get; set; }
        public DbSet<SourceCity> SourceCities { get; set; }
        public DbSet<DestinationCity> DestinationCities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Flight>().HasData(
                new Flight {
                    FlightId = 1,
                    FlightNumber = "UA3321",
                    SourceCityId = "C",
                    DestinationCityId = "N",
                    Date = new DateTime(2026, 2, 15),
                    Price = 235
                },
                new Flight {
                    FlightId = 2,
                    FlightNumber = "QA1078",
                    SourceCityId = "D",
                    DestinationCityId = "L",
                    Date = new DateTime(2026, 3, 1),
                    Price = 590
                },
                new Flight {
                    FlightId = 3,
                    FlightNumber = "CA9087",
                    SourceCityId = "H",
                    DestinationCityId = "S",
                     Date = new DateTime(2026, 6, 15),
                    Price = 900
                }             
            );
            modelBuilder.Entity<SourceCity>().HasData(
                new SourceCity { SourceCityId = "N", FromCity = "New York" },
                new SourceCity { SourceCityId = "L", FromCity = "London" },
                new SourceCity { SourceCityId = "S", FromCity = "San Franciscoo" },
                new SourceCity { SourceCityId = "C", FromCity = "Chicago" },
                new SourceCity { SourceCityId = "D", FromCity = "Dubai" },
                new SourceCity { SourceCityId = "H", FromCity = "Hong Kong" },
                new SourceCity { SourceCityId = "P", FromCity = "Paris" },
                new SourceCity { SourceCityId = "T", FromCity = "Tokyo" }
            );
             modelBuilder.Entity<DestinationCity>().HasData(
                new DestinationCity { DestinationCityId = "N", ToCity = "New York" },
                new DestinationCity { DestinationCityId = "L", ToCity = "London" },
                new DestinationCity { DestinationCityId = "S", ToCity = "San Franciscoo" },
                new DestinationCity { DestinationCityId = "C", ToCity = "Chicago" },
                new DestinationCity { DestinationCityId = "D", ToCity = "Dubai" },
                new DestinationCity { DestinationCityId = "H", ToCity = "Hong Kong" },
                new DestinationCity { DestinationCityId = "P", ToCity = "Paris" },
                new DestinationCity { DestinationCityId = "T", ToCity = "Tokyo" }
            );
        }
    }
}