using System.Collections.Generic;
using BTD_Mod_Helper.Api.Display;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Models.Effects;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors.Abilities.Behaviors;
using Il2CppAssets.Scripts.Simulation.Objects;
using Il2CppAssets.Scripts.Simulation.Towers;
using Il2CppNinjaKiwi.Common.ResourceUtils;

namespace BuffsInShop.Buff;

public class ThundersDecree : ModBuffInShop
{
    public override string? OriginTower => TowerType.Skywarden;
    public override int OriginMidPath => 4;

    public override bool IsValidOrigin(TowerModel current) => current.HasDescendant<ActivateRicochetSupportZoneModel>();

    public override string BaseDescription =>
        "Electrically charge a Monkey, granting them faster, ricocheting projectiles that can pop Frozen Bloons.";

    public override AudioClipReference? PlacementSound =>
        OriginTowerModel.GetDescendant<CreateSoundOnAbilityModel>().sound.assetId;
    public override EffectModel? PlacementEffect => EffectModel.Create(new()
    {
        assetId = OriginTowerModel.GetDescendant<ActivateProjectileSpeedSupportZoneModel>().displayModel.display,
        lifespan = 1,
        scale = 1
    });

    public override bool AffectsSubTowers => false;

    public override IEnumerable<BehaviorMutator> GetMutators(Tower? tower)
    {
        yield return OriginTowerModel.GetDescendant<ActivateProjectileSpeedSupportZoneModel>().CreateMutator()
            .ApplyBuffIcon<ThundersDecreeIcon>();
        yield return OriginTowerModel.GetDescendant<ActivateRicochetSupportZoneModel>().CreateMutator()
            .ApplyBuffIcon<ThundersDecreeIcon>();
        yield return OriginTowerModel.GetDescendant<ActivateDamageBypassSupportZoneModel>().CreateMutator()
            .ApplyBuffIcon<ThundersDecreeIcon>();
    }

    public class ThundersDecreeIcon : ModBuffIcon;
}