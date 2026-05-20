namespace Nalan.Bbs.Application.Contracts.Dtos.Discuss
{
    /// <summary>帖子作者的简要信息（不依赖 RBAC 类型，运行时 join user 表填充）</summary>
    public class DiscussAuthorBriefDto
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? Name { get; set; }
        public string? Nick { get; set; }
        public string? Icon { get; set; }
    }
}
