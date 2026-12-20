namespace RahilCore.Application.Features.Mastrers
{
    public sealed class DamageNoteDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string SizeCode { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
