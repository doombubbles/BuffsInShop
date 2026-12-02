using BTD_Mod_Helper.Api.Display;
using BTD_Mod_Helper.Extensions;
using Il2CppAssets.Scripts.Data;
using Il2CppAssets.Scripts.Models.Towers;
using Il2CppAssets.Scripts.Models.Towers.Behaviors;
using Il2CppAssets.Scripts.Simulation.Objects;
using Il2CppAssets.Scripts.Simulation.Towers;
using Il2CppNinjaKiwi.Common.ResourceUtils;
using UnityEngine;

namespace BuffsInShop.Buff;

public class AbyssDwelling : ModBuffInShop
{
    public override string OriginTower => TowerType.Mermonkey;
    public override int OriginTopPath => 3;

    public override string BaseDescription => "Gives a tower 10% increased pierce.";
    public override float BaseCost => 800;
    public override bool SubsequentDiscount => true;

    public override KeyCode KeyCode => KeyCode.LeftBracket;

    // v58 moved this buff off of 3xx Mermonkey and into the Coral Sharpening MK, so it's no longer on the tower model
    public override BehaviorMutator GetMutator(Tower? tower) => PiercePercentageSupportModel.Create(new()
    {
        percentIncrease = 1.1f,
        mutatorId = "Mermonkey:CoralSharpening",
        isUnique = true
    }).CreateMutator().ApplyBuffIcon<AbyssDwellingIcon>();

    public class AbyssDwellingIcon : ModBuffIcon
    {
        public override SpriteReference IconReference =>
            GameData.Instance.buffIconSprites.GetSpriteRef("BuffIconMermonkey3xx");
    }
}