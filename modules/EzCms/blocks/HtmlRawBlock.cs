using EzCms.fields;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Piranha.Extend;
using Piranha.Extend.Fields;

namespace EzCms.blocks;

[BlockType(Name = "HTML Raw", Category = "Content", Icon = "fas fa-code", Component = "htmlraw-block", IsGeneric = true)]
public class HtmlRawBlock : Block
{

    public const string _CSHTML_PATH = "\\assets\\cshtml\\";
    public CodeEditorField Html {get;set;}
    public CodeEditorField Css {get;set;}
    public CodeEditorField Js {get;set;}

    #region setting fields
    /// <summary>
    /// Partial file cshtml, save to directory as ~/assets/cshtml
    /// </summary>
    public NoneComponentField<string> TemplateName { get; set; }
    /// <summary>
    /// Check partial file existed.
    /// </summary>
    public NoneComponentField<bool> TemplateExists { get; set; }
    #endregion

    public void Init(IWebHostEnvironment webHostEnv)
    {
        TemplateExists.Value = File.Exists($"{webHostEnv.ContentRootPath}{_CSHTML_PATH}{TemplateName.Value}");
    }

    public void InitManager(IHttpContextAccessor httpContext, IWebHostEnvironment webHostEnv)
    {
        if (httpContext.HttpContext.Request.Method == "POST" && (httpContext.HttpContext.Request.Path.Value == "/manager/api/post/save" || httpContext.HttpContext.Request.Path.Value == "/manager/api/page/save"))
        {
            if (!Directory.Exists($"{webHostEnv.ContentRootPath}{_CSHTML_PATH}"))
                Directory.CreateDirectory($"{webHostEnv.ContentRootPath}{_CSHTML_PATH}");

            string filePath = $"{webHostEnv.ContentRootPath}{_CSHTML_PATH}{TemplateName.Value}";
            File.WriteAllText(filePath, Html.Value);
        }
    }
}