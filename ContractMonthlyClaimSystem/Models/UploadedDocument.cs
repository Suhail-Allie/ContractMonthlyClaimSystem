namespace ContractMonthlyClaimSystem.Models
{
    public class UploadedDocument
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string StoredFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public int ClaimId { get; set; }
    }
}