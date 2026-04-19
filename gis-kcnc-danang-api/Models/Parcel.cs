using System.ComponentModel.DataAnnotations.Schema;

namespace gis_kcnc_danang_api.Models
{
    [Table("parcels")] // Tên bảng thửa đất trong pcsmart_city
    public class Parcel
    {
        [Column("id")] public int Id { get; set; }
        [Column("muc_dich_su_dung")] public string? MucDichSuDung { get; set; }
        [Column("area_land")] public double? AreaLand { get; set; }
        
        // Danh sách các tòa nhà nằm trên thửa đất này
        public virtual ICollection<Building> Buildings { get; set; } = new List<Building>();
        
        // Liên kết 1-1 với bảng Legal (nếu có)
        public virtual Legal? Legal { get; set; }
    }
}