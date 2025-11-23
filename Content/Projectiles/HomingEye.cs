using Microsoft.Xna.Framework;
using ArthursThrowing.Content.DamageClasses;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Audio;
using Terraria.DataStructures;

namespace ArthursThrowing.Content.Projectiles;

public class HomingEye : ModProjectile
{
    public override void SetDefaults()
    {
        Projectile.width = 14;
        Projectile.height = 14;
        Projectile.friendly = true;
        Projectile.penetrate = 1;
        Projectile.tileCollide = true;
        Projectile.DamageType = ModContent.GetInstance<ThrowingClass>();
    }

    public override void OnSpawn(IEntitySource source)
    {
        Projectile.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
    }
    public override void AI()
    {
        // homing
        float speed = 10f;
        float strength = 0.1f;

        NPC target = null;
        float closest = 250f;

        if (target != null)
        {
            Projectile.rotation = Projectile.AngleTo(target.Center);
        } else
        {
            Projectile.rotation += 0.2f * Projectile.direction;
        }

        // designate target
        for (int i = 0; i < Main.maxNPCs; i++)
        {
            NPC npc = Main.npc[i];
            if (npc.CanBeChasedBy(this))
            {
                // get distance
                float distance = Vector2.Distance(Projectile.Center, npc.Center);
                if (distance < closest)
                {
                    closest = distance;
                    target = npc;
                }
            }
        }

        // home on them
        if (target != null)
        {
            Vector2 targetVelocity = Vector2.Normalize(target.Center - Projectile.Center) * speed;
            Projectile.velocity = Vector2.Lerp(Projectile.velocity, targetVelocity, strength);
        } else
        {
            Projectile.velocity.Y += 0.3f;
            if (Projectile.velocity.Y > 16f) {
				Projectile.velocity.Y = 16f;
			}
        }

    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        SoundEngine.PlaySound(SoundID.NPCHit2, Projectile.position);
        for (int i = 0; i < 15; i++)
        {
            Dust.NewDust(Projectile.position,Projectile.width, Projectile.height, DustID.Blood, Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f));
        }
        return base.OnTileCollide(oldVelocity);
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        SoundEngine.PlaySound(SoundID.NPCHit2, Projectile.position);
        for (int i = 0; i < 10; i++)
        {
            Dust.NewDust(Projectile.position,Projectile.width, Projectile.height, DustID.Blood, Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f));
        }
        base.OnHitNPC(target, hit, damageDone);
    }
}