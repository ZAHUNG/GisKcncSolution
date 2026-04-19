using System.ComponentModel.DataAnnotations.Schema;

namespace gis_kcnc_danang_api.Models
{
    [Table("buildings")] // Tên bảng chính xác trong DB pcsmart_city
    public class Building
    {
        [Column("id")] public int Id { get; set; }
        [Column("parcel_id")] public int? ParcelId { get; set; }
        [Column("building_type")] public string? BuildingType { get; set; }
        [Column("area")] public double? Area { get; set; }
        
        // Liên kết với bảng Parcel
        [ForeignKey("ParcelId")]
        public virtual Parcel? Parcel { get; set; }
    }
}