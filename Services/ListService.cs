using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace PickLauncher.Services
{
    public class ListService
    {
        public List<ListGroupVm> BuildView(string search, List<LaunchItem> items)
        {
            search = search?.ToLower() ?? "";

            var filtered = items
                .Where(i =>
                    string.IsNullOrWhiteSpace(search) ||
                    i.Name.ToLower().Contains(search))
                .ToList();

            var groupOrder = filtered
                .Select(i => string.IsNullOrWhiteSpace(i.Group)
                    ? "Loose Files"
                    : Path.GetFileName(i.Group))
                .Distinct()
                .ToList();

            var result = new List<ListGroupVm>();

            foreach (var groupName in groupOrder)
            {
                var groupItems = filtered
                    .Where(i =>
                        (string.IsNullOrWhiteSpace(i.Group)
                            ? "Loose Files"
                            : Path.GetFileName(i.Group)) == groupName)
                    .OrderBy(i => i.Name)
                    .ToList();

                result.Add(new ListGroupVm
                {
                    GroupName = groupName,
                    Items = groupItems
                });
            }

            return result;
        }
    }
}