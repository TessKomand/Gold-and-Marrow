using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;

namespace Tesssmod.Content.Buffs {
    public class CorrosionDebuffNPC : ModBuff {


        public override void SetStaticDefaults() {
            Main.debuff[Type] = true; // It's a debuff
            Main.pvpBuff[Type] = true; // Can be applied in PvP
        }

        public override void Update(NPC npc, ref int buffIndex) {
            npc.lifeRegen -= 18;
            if (buffIndex == 1) {
                npc.AddBuff(BuffID.BrokenArmor, 300);
            }
            int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.RedMoss, npc.velocity.X * 0.2f, npc.velocity.Y * 0.2f, 100, default, 1.5f);
        }





    }
}
