namespace Nalan.Bbs.Application.Contracts.Dtos.Plate
{
    public class PlateUpdateInput
    {
        public string Name { get; set; } = string.Empty;
        public string? Introduction { get; set; }
        public string? Icon { get; set; }
        public int OrderNum { get; set; }
        public bool IsDisableCreateDiscuss { get; set; }
    }
}
