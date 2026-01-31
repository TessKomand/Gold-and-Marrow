using Terraria;
using Terraria.ID;
using Terraria.Audio;
using Microsoft.Xna.Framework;
using Terraria.ModLoader;


namespace Tesssmod.Content.Projectile {
    public class BlackArrowProjectile : ModProjectile {

        public override void SetDefaults() {
            Projectile.width = 10;
            Projectile.height = 32;

            Projectile.aiStyle = 1; // Arrow-like behavior
            Projectile.friendly = true; // Can damage enemies
            Projectile.hostile = false; // Cannot damage player

            Projectile.penetrate = 2; // Penetrates  enemy
            Projectile.timeLeft = 600; // Lasts for 10 seconds


            Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;

            Projectile.extraUpdates = 1; // Update extra time for smoother movement

            AIType = ProjectileID.WoodenArrowFriendly;

            Projectile.DamageType = DamageClass.Ranged; // Ranged damage

        }

        public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone) {

            target.AddBuff(BuffID.OnFire, 300);
        }

        public override void Kill(int timeLeft) {
            // Play sound
            SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
            // Create dust effect
            for (int i = 0; i < 10; i++) {
                Dust.NewDust(Projectile.Center, 0, 0, DustID.Smoke,
                    Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100, default(Color), 1.5f);
            }
        }
    }
}
