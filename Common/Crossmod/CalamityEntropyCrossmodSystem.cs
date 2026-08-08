using CalamityEntropy.Common;
using CalamityEntropy.Content.Projectiles;
using MonoMod.Cil;
using OverhealthMod.Utils;
using Terraria.ModLoader;

namespace OverhealthMod.Common.Crossmod;

[ExtendsFromMod("CalamityEntropy")]
public class CalamityEntropyCrossmodSystem : ModSystem
{
    public override void Load()
    {
        Mod calamityEntropy = ModLoader.GetMod("CalamityEntropy");

        switch (calamityEntropy.Version)
        {
            case { Major: 3, Minor: >= 20 } and { Major: 3, Minor: <= 23 }:
                Patch_v3_23();
                break;
            default:
                Patch();
                break;
        }
    }

    private void Patch()
    {
        // NPC On-Hit Lifesteal Cap Check
        QuickIL.EditMethod<EGlobalNPC>(nameof(EGlobalNPC.onHurt), CommonIL.RemoveHealthCapCheck_Bge);
        QuickIL.EditMethod<SacrificalDagger>(nameof(SacrificalDagger.OnHitNPC), IlModify_SacrificalDagger_OnHitNPC);

        // Do not patch this, because healing is too small
        // QuickIL.EditMethod<EModPlayer>(nameof(EModPlayer.PostUpdate), ...);
        // QuickIL.EditMethod<AzafureHealingTowerSentry>(nameof(AzafureHealingTowerSentry.AI), ...);
    }

    /// <summary>Backport compatibility for v3.20 - v3.23</summary>
    private void Patch_v3_23()
    {
        // NPC On-Hit Lifesteal Cap Check
        QuickIL.EditMethod<EGlobalNPC>(nameof(EGlobalNPC.onHurt), CommonIL.RemoveHealthCapCheck_Bge);
        QuickIL.EditMethod<SacrificalDagger>(nameof(SacrificalDagger.OnHitNPC), IlModify_SacrificalDagger_OnHitNPC_v3_23);
    }

    // Removed `nop` opcode in the beggining of the method
    private void IlModify_SacrificalDagger_OnHitNPC(ILContext il)
    {
        ILCursor c = new(il);
        c.RemoveRange(11);
    }

    private void IlModify_SacrificalDagger_OnHitNPC_v3_23(ILContext il)
    {
        ILCursor c = new(il);
        c.RemoveRange(12);
    }
}

