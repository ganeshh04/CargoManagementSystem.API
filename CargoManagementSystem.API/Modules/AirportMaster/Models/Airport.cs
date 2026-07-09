using System.ComponentModel.DataAnnotations;

namespace CargoManagementSystem.API.Modules.AirportMaster.Models
{
    public class Airport
    {
        public int Id { get; set; }

        // IATA code e.g. KHI, DXB, LHR
        [Required]
        [StringLength(3)]
        public string IATACode { get; set; } = string.Empty;

        // ICAO code e.g. OPKC
        [StringLength(4)]
        public string ICAOCode { get; set; } = string.Empty;

        [Required]
        public string AirportName { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        public string Timezone { get; set; } = string.Empty;

        public bool HasCargoFacility { get; set; } = true;

        public bool IsActive { get; set; } = true;
    }
}
