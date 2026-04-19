using System.ComponentModel.DataAnnotations.Schema;
using Pgvector; // Đảm bảo đã chạy lệnh cài dotnet add package Pgvector.EntityFrameworkCore

namespace gis_kcnc_danang_api.Models.AI
{
    [Table("ai_knowledge_chunks")]
    public class AiKnowledgeChunk
    {
        [Column("id")]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Column("content")]
        public string Content { get; set; } = string.Empty;

        [Column("embedding")]
        public Vector? Embedding { get; set; }

        [Column("metadata", TypeName = "jsonb")]
        public string? Metadata { get; set; }

        [Column("source_table")]
        public string SourceTable { get; set; } = "buildings";

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}