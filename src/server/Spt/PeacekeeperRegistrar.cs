using GrizzlyMk5.Model;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace GrizzlyMk5.Spt;

/// <summary>Adds offers to Peacekeeper. It must run before SPT sets up its traders, or a restock loses them.</summary>
[Injectable(InjectionType.Singleton)]
public sealed class PeacekeeperRegistrar(TradersTable traders)
{
    private static readonly MongoId Peacekeeper = new("5935c25fb3acc3127c3d8cd9");
    private static readonly MongoId Dollars = new("5696686a4bdc2da3298b456a");

    public void Add(Offer offer)
    {
        var assort = traders.GetTrader(Peacekeeper)?.Assort ?? throw new InvalidOperationException("Peacekeeper has no offers to add to");
        var id = new MongoId(offer.OfferId);
        assort.BarterScheme.Add(id, [[new BarterScheme { Type = "ItemRequirement", Count = offer.Dollars, Template = Dollars }]]);
        assort.LoyalLevelItems.Add(id, offer.LoyaltyLevel);
        assort.Items.Add(new Item
        {
            Id = id,
            Template = new MongoId(offer.Item),
            ParentId = "hideout",
            SlotId = "hideout",
            Upd = new Upd { StackObjectsCount = offer.Stock, UnlimitedCount = false }
        });
        assort.Items.AddRange((offer.Parts ?? []).Select(FittedItems.Create));
    }
}
