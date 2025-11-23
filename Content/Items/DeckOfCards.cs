using ArthursThrowing.Content.DamageClasses;
using ArthursThrowing.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace ArthursThrowing.Content.Items
{ 
	// This is a basic item template.
	// Please see tModLoader's ExampleMod for every other example:
	// https://github.com/tModLoader/tModLoader/tree/stable/ExampleMod
	public class DeckOfCards : ModItem
	{
		private int currentCard = 0;
		private int[] cards = new int[]
		{
			ModContent.ProjectileType<AceOfClubs>(),
			ModContent.ProjectileType<AceOfDiamonds>(),
			ModContent.ProjectileType<AceOfSpades>(),
			ModContent.ProjectileType<AceOfHearts>()
		};
		// The Display Name and Tooltip of this item can be edited in the 'Localization/en-US_Mods.ArthursThrowing.hjson' file.
		public override void SetDefaults()
		{
			// Common Properties
			Item.rare = ItemRarityID.Orange;
			Item.value = Item.sellPrice(gold: 5);
			Item.width = 16;
			Item.height = 16;
			Item.maxStack = 1;

			// Use Properties
			Item.useStyle = ItemUseStyleID.Swing;
			Item.useAnimation = 15;
			Item.useTime = 20;
			Item.UseSound = SoundID.Item1;
			Item.autoReuse = true;
			Item.consumable = false;

			// Weapon Properties			
			Item.damage = 21;
			Item.knockBack = 1f;
			Item.noUseGraphic = true; // The item should not be visible when used
			Item.noMelee = true; // The projectile will do the damage and not the item
			Item.DamageType = ModContent.GetInstance<ThrowingClass>();

			// Projectile Properties
			Item.shootSpeed = 12f;
			Item.shoot = cards[currentCard];
		}

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
			currentCard++;
			if (currentCard > cards.Length-1) currentCard = 0;
			Item.shoot = cards[currentCard];
            return base.Shoot(player, source, position, velocity, type, damage, knockback);
        }

		public override void AddRecipes()
		{
		}
	}
}
