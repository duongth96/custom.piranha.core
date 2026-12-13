using Piranha.Extend;
using Piranha.Extend.Fields;
using Piranha.Extend.Blocks;
using EzCms.fields;

namespace EzCms.blocks;

[BlockType(Name = "HTML Raw", Category = "Content", Icon = "fas fa-code", Component = "htmlraw-block", IsGeneric = true)]
public class HtmlRawBlock : Block
{
    public CodeEditorField Html {get;set;}
    public CodeEditorField Css {get;set;}
    public CodeEditorField Js {get;set;}

    public string ViewName {get;set;}

    public void InitManager(IWebHostEnvironment webHostEnv, IApplicationService webApp, IHttpContextAccessor httpContext)
    {
        // if (string.IsNullOrEmpty(Value.TemplateName))
        //     Value.TemplateName = $"tmp-{Guid.NewGuid()}.cshtml";
        // var filePath = string.Concat(webHostEnv.ContentRootPath, "\\assets\\cshtml\\", Value.TemplateName);

        // Value.HasTemplate = File.Exists(filePath);
        // if(httpContext.HttpContext.Request.Method == "POST" && (httpContext.HttpContext.Request.Path.Value == "/manager/api/post/save" || httpContext.HttpContext.Request.Path.Value == "/manager/api/page/save"))
        // {
        //     File.WriteAllText(filePath, this.Html);
        // }
    }

}