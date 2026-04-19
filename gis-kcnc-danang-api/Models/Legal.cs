using System.ComponentModel.DataAnnotations.Schema;

namespace gis_kcnc_danang_api.Models
{
    [Table("legal")] // Tên bảng pháp lý
    public class Legal
    {
        [Column("id")] public int Id { get; set; }
        [Column("parcel_id")] public int ParcelId { get; set; }
        [Column("so_so_do")] public string? SoSoDo { get; set; }
        [Column("ngay_cap")] public DateTime? NgayCap { get; set; }

        [ForeignKey("ParcelId")]
        public virtual Parcel? Parcel { get; set; }
    }
}