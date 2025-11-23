using ArthursThrowing.Content.DamageClasses;
using ArthursThrowing.Content.Projectiles;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace ArthursThrowing.Content.Items
{ 
	// This is a basic item template.
	// Please see tModLoader's ExampleMod for every other example:
	// https://github.com/tModLoader/tModLoader/tree/stable/ExampleMod
	public class JarOfEyes : ModItem
	{
		// The Display Name and Tooltip of this item can be edited in the 'Localization/en-US_Mods.ArthursThrowing.hjson' file.
		public override void SetDefaults()
		{
			// Common Properties
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(copper: 13);
			Item.maxStack = 9999;

			// Use Properties
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 15;
			Item.useTime = 15;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.consumable = true;

			// Weapon Properties			
			Item.damage = 15;
			Item.knockBack = 5f;
			Item.noUseGraphic = true; // The item should not be visible when used
			Item.noMelee = true; // The projectile will do the damage and not the item
			Item.DamageType = ModContent.GetInstance<ThrowingClass>();

			// Projectile Properties
			Item.shootSpeed = 12f;
			Item.shoot = ModContent.ProjectileType<HomingEye>();
		}

		public override void AddRecipes()
		{
			Recipe crimsonRecipe = CreateRecipe(10);
			crimsonRecipe.AddIngredient(ItemID.CrimtaneOre, 2);
			crimsonRecipe.AddIngredient(ItemID.Lens, 10);
			crimsonRecipe.AddTile(TileID.WorkBenches);
			crimsonRecipe.Register();

			Recipe corruptionRecipe = CreateRecipe(10);
			corruptionRecipe.AddIngredient(ItemID.DemoniteOre, 2);
			corruptionRecipe.AddIngredient(ItemID.Lens, 10);
			corruptionRecipe.AddTile(TileID.WorkBenches);
			corruptionRecipe.Register();
		}
	}
}
