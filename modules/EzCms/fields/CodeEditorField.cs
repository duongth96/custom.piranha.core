using System.Diagnostics.Contracts;
using System.Runtime.Serialization;
using Piranha.Extend;
using Piranha.Extend.Fields;

namespace EzCms.fields;


public class CodeEditorValue
{
    ///<summary>
    /// Content value
    ///</sumary>
    public string Value { get; set; }
    ///<summary>
    /// Program language
    ///</sumary>
    public string Prolang {get;set;}
}


[FieldType(Name = "Code editor", Component = "code-editor-field")]
public class CodeEditorField : IField
{

    public CodeEditorValue Value {get;set;}

    public string GetTitle() {
        return "Code editor";
    }
    public void Init()
    {

    }

    public void InitManager()
    {
        // Nothing special for this field
    }
}
