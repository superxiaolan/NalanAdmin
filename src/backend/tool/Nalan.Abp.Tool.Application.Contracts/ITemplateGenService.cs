using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Services;
using Nalan.Abp.Tool.Application.Contracts.Dtos;

namespace Nalan.Abp.Tool.Application.Contracts
{
    public interface ITemplateGenService: IApplicationService
    {
        Task<byte[]> CreateModuleAsync(TemplateGenCreateInputDto moduleCreateInputDto);
        Task<List<string>> GetAllTemplatesAsync();
    }
}
