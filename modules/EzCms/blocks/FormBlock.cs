using Piranha.Extend;
using Piranha.Extend.Fields;

namespace EzCms.blocks;

[BlockGroupType(Name = "Form", Category = "Form", Icon = "fas fa-window-maximize", IsGeneric = true)]
[BlockItemType(Type = typeof(FormInputBlock))]
public class FormBlock : BlockGroup
{
    [Field(Title = "Form title")]
    public StringField Title {  get; set; }
}
