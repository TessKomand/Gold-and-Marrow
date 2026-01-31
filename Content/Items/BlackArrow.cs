using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Tesssmod.Content.Projectile;

namespace Tesssmod.Content.Items {

	public class BlackArrow : ModItem {

		public override void SetDefaults() {

			Item.width = 10;
			Item.height = 32;


			Item.damage = 12;
			Item.DamageType = DamageClass.Ranged;
			Item.knockBack = 1.25f;

			Item.maxStack = 999; 
			Item.consumable = true; 

            Item.ammo = AmmoID.Arrow; // This item is an arrow
			Item.shoot = ModContent.ProjectileType<BlackArrowProjectile>(); // The projectile this ammo shoots

        }


	}
}
