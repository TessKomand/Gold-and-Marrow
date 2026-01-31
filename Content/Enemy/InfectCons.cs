using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.ModLoader.Utilities;
using.Tesssmod.Content.Buffs;


namespace Tesssmod.Content.Enemy {
    public class InfectCons : ModNPC {

        public override void SetStaticDefaults() {
            Main.npcFrameCount[NPC.type] = 1;


        }



        public override void SetDefaults() {
            // hitbox
            NPC.width = 18;
            NPC.height = 40;

            // base stats
            NPC.damage = 40;
            NPC.defense = 15;
            NPC.lifeMax = 200;

            // Sound
            NPC.HitSound = SoundID.NPCHit37;
            NPC.DeathSound = SoundID.NPCDeath37;

            // value 
            NPC.value = 1000f;
            // knockback resistance
            NPC.knockBackResist = 0.4f;
            // AI style
            NPC.aiStyle = 3; // Fighter AI
            AIType = NPCID.Skeleton; // Copy AI from Skeleton

        }

        public override float SpawnChance(NPCSpawnInfo spawnInfo) {

            float spawn = 0.1f; // 10% spawn chance
            if (!Main.dayTime) {

                spawn += 0.2f; // Increase spawn chance by 20% at night

                if (spawnInfo.Player.ZoneJungle) {
                    spawn += 0.1f; // Increase spawn chance by 30% in Jungle biome
                }

            }
            return spawn;
        }

        public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo) {
            if (Main.netMode != NetmodeID.MultiplayerClient) {
                target.AddBuff(ModContent.BuffType<CorrosionDebuff>(), 180); // Apply Corrosion debuff for 3 seconds (180 ticks)
            }
            }

        public override void ModifyNPCLoot(NPCLoot npcLoot) {

            npcLoot.Add(ItemDropRule.Common(ItemID.IronBar, 1, 3, 8));
            npcLoot.Add(ItemDropRule.Common(ItemID.GoldBar, 5, 1, 2));

        }

    }
}