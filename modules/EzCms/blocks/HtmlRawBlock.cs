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
}