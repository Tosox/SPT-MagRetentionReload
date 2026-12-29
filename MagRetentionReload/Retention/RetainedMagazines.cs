using EFT;
using EFT.InventoryLogic;
using System.Collections.Generic;

namespace Tosox.MagRetentionReload.Retention
{
    internal static class RetainedMagazines
    {
        // Strong references, since a weak key can be collected while the game still uses its object
        internal static readonly Dictionary<Player.FirearmController.ReloadExternalMagResult, List<IOperationResult>> Operations = [];
    }
}
