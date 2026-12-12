using Piranha.Extend;
using Piranha.Extend.Fields;
using Piranha.Extend.Blocks;
using System.Runtime.InteropServices;
using System.Reflection;

namespace EzCms.blocks;

[BlockGroupType(Name = "Carousel", Category = "Media", Icon = "fas fa-images")]
[BlockItemType(Type = typeof(ImageBlock))]
[BlockItemType(Type = typeof(HtmlBlock))]
public class CarouselBlock : BlockGroup
{
    /// <summary>
    /// Number of items show at time
    /// </summary>
    [Field(Title = "Items show at time")]
    public NumberField Multiple {get;set;}
}