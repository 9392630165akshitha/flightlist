#nullable enable
using System;
using System.ComponentModel.DataAnnotations;

namespace FlightList.Models
{
    public class FutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        // 1. Check if the value is a DateTime (since you changed the model type)
        if (value is DateTime dateTime)
        {
            // 2. Compare only the Date part to Today
            if (dateTime.Date < DateTime.Today)
            {
                return new ValidationResult(ErrorMessage ?? "Date cannot be in the past.");
            }
        }
        
        return ValidationResult.Success;
    }
}
public class DifferentCityAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var flight = (FlightList.Models.Flight)validationContext.ObjectInstance;

        if (flight.SourceCityId == flight.DestinationCityId && !string.IsNullOrEmpty(flight.SourceCityId))
        {
            return new ValidationResult(ErrorMessage ?? "Source and Destination cities cannot be the same.");
        }

        return ValidationResult.Success;
    }
}
[DifferentCity(ErrorMessage = "A flight cannot depart from and arrive at the same city.")]

    public class Flight
    {
        // EF will instruct the database to automatically generate this value
        public int FlightId { get; set; }

        [Required(ErrorMessage = "Please enter a Flight Number.")]
        public string? FlightNumber { get; set; }

        [Required(ErrorMessage = "Please enter Source City.")]
        public string? SourceCityId { get; set; }
        public SourceCity? SourceCity { get; set; }

        [Required(ErrorMessage = "Please enter Destination City.")]
        public string? DestinationCityId { get; set; }
        public DestinationCity? DestinationCity { get; set; }


        [Required(ErrorMessage = "Please enter Flight Departure Date.")]
        [DataType(DataType.Date)]
        // [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyInEditMode = true)]
        [FutureDate]
        public DateTime? Date { get; set; }

        [Required(ErrorMessage = "Please enter a price.")]
        [Range(1, 10000, ErrorMessage = "Price must be between 1 and 10000.")]
        public int? Price { get; set; }

        
        public string Slug => 
            FlightNumber?.Replace(' ', '-').ToLower() + '-' + Date?.ToString("M/d/yyyy").Replace('/', '-').Replace(' ', '-').ToLower();
    }
}