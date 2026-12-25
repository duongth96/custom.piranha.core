using Piranha;
using Piranha.Extend;
using Piranha.Manager;
using Piranha.Security;
using EzCms.blocks;
using EzCms.fields;

namespace EzCms;

public class Module : IModule
{
    private readonly List<PermissionItem> _permissions = new List<PermissionItem>
    {
        new PermissionItem { Name = Permissions.EzCms, Title = "List EzCms content", Category = "EzCms", IsInternal = true },
        new PermissionItem { Name = Permissions.EzCmsAdd, Title = "Add EzCms content", Category = "EzCms", IsInternal = true },
        new PermissionItem { Name = Permissions.EzCmsEdit, Title = "Edit EzCms content", Category = "EzCms", IsInternal = true },
        new PermissionItem { Name = Permissions.EzCmsDelete, Title = "Delete EzCms content", Category = "EzCms", IsInternal = true }
    };

    /// <summary>
    /// Gets the module author
    /// </summary>
    public string Author => "";

    /// <summary>
    /// Gets the module name
    /// </summary>
    public string Name => "";

    /// <summary>
    /// Gets the module version
    /// </summary>
    public string Version => Utils.GetAssemblyVersion(GetType().Assembly);

    /// <summary>
    /// Gets the module description
    /// </summary>
    public string Description => "";

    /// <summary>
    /// Gets the module package url
    /// </summary>
    public string PackageUrl => "";

    /// <summary>
    /// Gets the module icon url
    /// </summary>
    public string IconUrl => "/manager/PiranhaModule/piranha-logo.png";

    public void Init()
    {
        App.Fields.Register<CodeEditorField>();

        App.Blocks.Register<CarouselBlock>();
        App.Blocks.Register<HtmlRawBlock>();
        App.Blocks.Register<FormBlock>();
        App.Blocks.Register<FormInputBlock>();

        App.Modules.Manager().Scripts.Add("~/manager/ezcms/js/all-libs.min.js");
        App.Modules.Manager().Scripts.Add("~/manager/ezcms/js/code-editor-field.js");
        App.Modules.Manager().Scripts.Add("~/manager/ezcms/js/htmlraw-block.js");
        App.Modules.Manager().Scripts.Add("~/manager/ezcms/js/form-input-block.js");

        // Register permissions
        foreach (var permission in _permissions)
        {
            App.Permissions["EzCms"].Add(permission);
        }

        // Add manager menu items
        Menu.Items.Add(new MenuItem
        {
            InternalId = "EzCms",
            Name = "EzCms",
            Css = "fas fa-box"
        });
        Menu.Items["EzCms"].Items.Add(new MenuItem
        {
            InternalId = "EzCmsStart",
            Name = "Module Start",
            Route = "~/manager/EzCms",
            Policy = Permissions.EzCms,
            Css = "fas fa-box"
        });

    }
}
