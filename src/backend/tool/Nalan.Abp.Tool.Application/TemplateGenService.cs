using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mapster;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.Application.Services;
using Volo.Abp.DependencyInjection;
using Nalan.Abp.Tool.Application.Contracts;
using Nalan.Abp.Tool.Application.Contracts.Dtos;
using Nalan.Abp.Tool.Domain;
using Nalan.Abp.Tool.Domain.Shared.Dtos;
using Nalan.Framework.Core.Helper;

namespace Nalan.Abp.Tool.Application
{
    public class TemplateGenService : ApplicationService, ITemplateGenService
    {
        private readonly TemplateGenManager _templateGenManager;

        public TemplateGenService(TemplateGenManager templateGenManager)
        {
            _templateGenManager = templateGenManager;
        }

        /// <summary>
        /// 下载模块文件
        /// </summary>
        /// <returns></returns>
        public async Task<byte[]> CreateModuleAsync(TemplateGenCreateInputDto moduleCreateInputDto)
        {
            moduleCreateInputDto.SetNameReplace();

            //模块类型，就是分支小写
            var input = moduleCreateInputDto.Adapt<TemplateGenCreateDto>();
            input.SetTemplateGiteeRef(moduleCreateInputDto.ModuleSoure);

            var filePath = await _templateGenManager.CreateTemplateAsync(input);

            ////考虑从路径中获取
            //var fileContentType = MimeHelper.GetMimeMapping(Path.GetFileName(filePath));
            //设置附件下载，下载名称
            return await File.ReadAllBytesAsync(filePath);
        }


        /// <summary>
        /// 获取全部模板列表
        /// </summary>
        /// <returns></returns>
        [HttpGet("template-gen/template")]
        public async Task<List<string>> GetAllTemplatesAsync()
        {
            return await _templateGenManager.GetAllTemplatesAsync();
        }
    }
}