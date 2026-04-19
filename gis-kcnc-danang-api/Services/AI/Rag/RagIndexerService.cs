using Microsoft.EntityFrameworkCore;
using gis_kcnc_danang_api.Models;
using gis_kcnc_danang_api.Models.AI;
using System.Text;

namespace gis_kcnc_danang_api.Services.AI.Rag
{
    public class RagIndexerService
    {
        private readonly KCNCDaNangDbContext _db;

        public RagIndexerService(KCNCDaNangDbContext db)
        {
            _db = db;
        }


        public async Task IndexAllBuildingsAsync()
        {
            // 1. Lấy dữ liệu JOIN từ 3 bảng (Lấy từng đợt 100 bản ghi để tránh treo máy)
            var buildings = await _db.Buildings
                .Include(b => b.Parcel)
                .ThenInclude(p => p.Legal)
                .AsNoTracking()
                .Take(100) // Thử nghiệm với 100 bản ghi trước
                .ToListAsync();

            foreach (var b in buildings)
            {
                // 2. Tạo nội dung văn bản tổng hợp (Flattening)
                var sb = new StringBuilder();
                sb.Append($"Tòa nhà ID {b.Id} là loại {b.BuildingType ?? "chưa xác định"}. ");
                
                if (b.Parcel != null)
                {
                    sb.Append($"Nằm trên thửa đất ID {b.Parcel.Id} với mục đích sử dụng là {b.Parcel.MucDichSuDung}. ");
                    
                    if (b.Parcel.Legal != null)
                    {
                        sb.Append($"Thông tin pháp lý: Số sổ đỏ {b.Parcel.Legal.SoSoDo}, cấp ngày {b.Parcel.Legal.NgayCap?.ToShortDateString()}.");
                    }
                }

                string finalContent = sb.ToString();

                // 3. Chuyển thành Vector (Hiện tại chúng ta sẽ lưu Content trước, 
                // bước sau tôi sẽ hướng dẫn bạn gọi API OpenAI để lấy Vector thực tế)
                var chunk = new AiKnowledgeChunk
                {
                    Content = finalContent,
                    SourceTable = "buildings",
                    Metadata = System.Text.Json.JsonSerializer.Serialize(new { 
                        building_id = b.Id, 
                        parcel_id = b.ParcelId 
                    })
                };

                _db.AiKnowledgeChunks.Add(chunk);
            }

            // 4. Lưu vào bảng ai_knowledge_chunks
            await _db.SaveChangesAsync();
        }
    }
}