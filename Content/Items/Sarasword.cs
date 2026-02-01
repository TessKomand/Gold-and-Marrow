using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Tesssmod.Content.Buffs;

namespace Tesssmod.Content.Items {

    public class Sarasword : ModItem {


        public override void SetDefaults() {
            // Visual
            Item.width = 40;
            Item.height = 40;
            Item.scale = 2f;
            Item.rare = ItemRarityID.Green;
            Item.useStyle = ItemUseStyleID.Swing;

            // Combat
            Item.damage = 58;
            Item.DamageType = DamageClass.Melee;
            Item.crit = 6;
            Item.useTime = 25;
            Item.useAnimation = 25;
            Item.knockBack = 6.0f;
            Item.autoReuse = true;

            // Audio
            Item.UseSound = SoundID.Item1;

            // Other
            Item.value = 60000;
        }
        // crafting recipe
        public override void AddRecipes() {
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.GoldBar, 8);
            recipe.AddIngredient(ItemID.IceBlade, 1);
            recipe.AddIngredient(ItemID.Obsidian, 2);
            recipe.AddIngredient(ItemID.GoldDust, 5);
            recipe.AddTile(TileID.Anvils);
            recipe.Register();
        }

        // Apply  debuff on hit
        public override void OnHitNPC(Player player, NPC target, NPC.HitInfo hit, int damagedone) {

            target.AddBuff(ModContent.BuffType<CorrosionDebuffNPC>(), 300); // Apply Frostburn debuff for 5 seconds (300 ticks)

            if (hit.Crit) {
                target.AddBuff(BuffID.Midas, 120); // Apply Midas debuff for 2 seconds (120 ticks)
            }

        }

    }

}
