using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.DataStructures;

namespace Tesssmod.Content.Buffs {
	public class CorrosionDebuff : ModBuff {


		public override void SetStaticDefaults() {



			Main.debuff[Type] = true; // It's a debuff
			Main.pvpBuff[Type] = true; // Can be applied in PvP
			Main.buffNoSave[Type] = true; // It won't save when exiting the world
			Main.buffNoTimeDisplay[Type] = false; // Show the buff time remaining

		}

		public override void Update(Player player, ref int buffIndex) {

			if (player.buffTime[buffIndex] % 45 == 0) {
				player.Hurt(PlayerDeathReason.ByCustomReason(player.name + " was corroded away."), 4, 0, false);
			}
            int dust = Dust.NewDust(npc.position, npc.width, npc.height, DustID.RedMoss, npc.velocity.X * 0.2f, npc.velocity.Y * 0.2f, 100, default, 1.5f);
            if (player.buffTime[buffIndex] == 1) {

				player.AddBuff(BuffID.BrokenArmor, 300); // Apply Weak debuff for 5 seconds (300 ticks)
			}
		}

		public override bool RightClick(int buffIndex) {
			return false;
		}
	}
}
