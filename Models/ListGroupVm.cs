using System.Collections.Generic;

namespace PickLauncher.Services
{
    public class ListGroupVm
    {
        public string GroupName { get; set; } = "";
        public List<LaunchItem> Items { get; set; } = new();
    }
}