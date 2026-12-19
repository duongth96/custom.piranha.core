using Piranha.Extend;
using Piranha.Extend.Fields;

namespace EzCms.fields;


[FieldType(Name = "Code editor", Component = "code-editor-field")]
public class CodeEditorField : SimpleField<string>
{
    
    public string FileExtension { get; set; }

}
