using Microsoft.AspNetCore.Components;

namespace PlantillaArquitectura.FrontEnd.UI.Intranet.Shared.Layout
{
    public partial class PortalShell
    {
        [Parameter] public RenderFragment? Header { get; set; }
        [Parameter] public RenderFragment? Sidebar { get; set; }
        [Parameter] public RenderFragment? Main { get; set; }
        [Parameter] public RenderFragment? Footer { get; set; }

        bool sidebarExpanded = true;
        bool HasSidebar => Sidebar is not null;

        void SidebarToggle() => sidebarExpanded = !sidebarExpanded;
    }
}
