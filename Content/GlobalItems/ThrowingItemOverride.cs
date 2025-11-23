using System.Collections.Generic;
using System.Data;
using System.Linq;
using ArthursThrowing.Content.DamageClasses;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ArthursThrowing.Content.GlobalItems;

public class ThrowingItemOverride : GlobalItem
{

    public static readonly HashSet<int> ThrowingItemIDs = new HashSet<int>()
    {
        ItemID.PaperAirplaneA,
        ItemID.PaperAirplaneB,
        ItemID.Snowball,
        ItemID.Shuriken,
        ItemID.RottenEgg,
        ItemID.ThrowingKnife,
        ItemID.PoisonedKnife,
        ItemID.Beenade,
        ItemID.BoneDagger,
        ItemID.StarAnise,
        ItemID.SpikyBall,
        ItemID.Javelin,
        ItemID.FrostDaggerfish,
        ItemID.Bone,
        ItemID.MolotovCocktail,
        ItemID.BoneJavelin,
        ItemID.PartyGirlGrenade,
        ItemID.Grenade,
        ItemID.BouncyGrenade
    };
    public override void SetDefaults(Item entity)
    {
        // set the defaults of the weapon
        base.SetDefaults(entity);

        // if the weapon is in that hashset, set it to be throwing damage
        if (ThrowingItemIDs.Contains(entity.type))
        {
            entity.DamageType = ModContent.GetInstance<ThrowingClass>();
        }
    }
}