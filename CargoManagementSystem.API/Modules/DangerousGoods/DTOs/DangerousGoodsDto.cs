using CargoManagementSystem.API.Modules.DangerousGoods.Models;

namespace CargoManagementSystem.API.Modules.DangerousGoods.DTOs
{
    public class DangerousGoodsDto
    {
        public int BookingId { get; set; }

        public DGClassification
            Classification
        { get; set; }

        public string UNNumber { get; set; }

        public string PackagingInstruction
        { get; set; }

        public string Restrictions
        { get; set; }
    }
}