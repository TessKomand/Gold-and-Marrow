
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;


namespace Tesssmod.Content.Buffs {
	public class CorrosionDebuff : ModBuff {


		public override void SetStaticDefaults() {



			Main.Debuff[Type] = true; // It's a debuff
			Main.pvpBuff[Type] = true; // Can be applied in PvP
			Main.buffNoSave[Type] = true; // It won't save when exiting the world
			Main.buffNoTimeDisplay[Type] = false; // Show the buff time remaining

		}

		public override void Update(Player player, ref int buffIndex) {

			if (player.buffTime[buffIndex] % 45 == 0) {
                int dmg = Math.Min(player.statDefense / 6, 20);
                player.Hurt(PlayerDeathReason.ByCustomReason($"{player.name} was corroded away."), dmg, 0, false)
			}

			if (player.buffTime[buffIndex] == 1) {

				player.AddBuff(BuffID.BrokenArmor, 300); // Apply Weak debuff for 5 seconds (300 ticks)
			}
		}

        public override bool RightClick(int buffIndex) {
			return false;	
        }
}
