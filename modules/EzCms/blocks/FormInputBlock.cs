using EzCms.fields;
using Piranha.Extend;

namespace EzCms.blocks;


public class FormInputValue
{
    /// <summary>
    /// Form input type, text, email, select, date, time
    /// </summary>
    public string Type { get; set; }
    /// <summary>
    /// Input babel
    /// </summary>
    public string Label { get; set; }
    /// <summary>
    /// Option is json for setting input attributes full html support.
    /// <b>options</b> support, radio, checkbox and select.
    /// <code>
    /// {
    ///    "required":true,
    ///    "max":1,
    ///    "min"10,
    ///    "...":"..."
    ///    "options":["Option 1", "Option 2"]
    /// }
    /// </code>
    /// </summary>
    public string Option { get; set; }

    public override string ToString()
    {
        return $"{Label} ({Type})";
    }
}


[BlockType(Name = "Form input", Category = "Form", Component ="form-input-block", IsGeneric =false, IsUnlisted =true)]
public class FormInputBlock : Block
{
    public NoneComponentField<FormInputBlock> Body { get; set; }

    public override string GetTitle()
    {
        return Body.GetTitle();
    }
}
