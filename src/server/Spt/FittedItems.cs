using GrizzlyMk5.Model;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;

namespace GrizzlyMk5.Spt;

internal static class FittedItems
{
    public static Item Create(FittedPart part) => new()
    {
        Id = new MongoId(part.Id), Template = new MongoId(part.Tpl), ParentId = part.ParentId, SlotId = part.SlotId
    };
}
