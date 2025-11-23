using Microsoft.Xna.Framework;
using ArthursThrowing.Content.DamageClasses;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Audio;
using Terraria.DataStructures;
using System;

namespace ArthursThrowing.Content.Projectiles;

public class AceOfDiamonds : ModProjectile
{
    public override void SetDefaults()
    {
        Projectile.width = 28;
        Projectile.height = 18;
        Projectile.friendly = true;
        Projectile.penetrate = 1;
        Projectile.tileCollide = true;
        Projectile.DamageType = ModContent.GetInstance<ThrowingClass>();
    }

    public override void OnSpawn(IEntitySource source)
    {
        base.OnSpawn(source);
        Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2 * 2;
    }

    public override bool OnTileCollide(Vector2 oldVelocity)
    {
        SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
        for (int i = 0; i < 15; i++)
        {
            Dust.NewDust(Projectile.position,Projectile.width, Projectile.height, DustID.Dirt, Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f));
        }
        return base.OnTileCollide(oldVelocity);
    }

    public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
    {
        modifiers.SourceDamage *= 1.5f;
    }

    public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
    {
        SoundEngine.PlaySound(SoundID.Dig, Projectile.position);
        for (int i = 0; i < 10; i++)
        {
            Dust.NewDust(Projectile.position,Projectile.width, Projectile.height, DustID.Dirt, Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-2f, 2f));
        }

        
        base.OnHitNPC(target, hit, damageDone);
    }
}