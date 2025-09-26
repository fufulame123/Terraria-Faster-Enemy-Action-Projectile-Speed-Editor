using FasterEnermies;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.DataStructures;
using Terraria.ModLoader;
using Terraria.ModLoader.Config;

namespace FasterEnemyActionBlacklist;
[ExtendsFromMod("FasterEnermies")]

/* code repurposed from FasterEnermies' FasterSettings and SpecificConfig */
public class ProjectileConfigSystem : ModSystem
{
    public static Dictionary<int, FasterSettings> ProjectileSettingsSaved = new();
}
public class ProjectileSpecificConfig : ModConfig
{

    [Header("SpecificProjectileTip")]
    [DefaultValue(true)]
    public bool Enabled1;

    public Dictionary<ProjectileDefinition, FasterSettings> SpecificSettings1 = new();

    [DefaultValue(true)]
    public bool Enabled2;

    public Dictionary<ProjectileDefinition, FasterSettings> SpecificSettings2 = new();

    [DefaultValue(true)]
    public bool Enabled3;

    public Dictionary<ProjectileDefinition, FasterSettings> SpecificSettings3 = new();

    [DefaultValue(true)]
    public bool Enabled4;

    public Dictionary<ProjectileDefinition, FasterSettings> SpecificSettings4 = new();

    [DefaultValue(true)]
    public bool Enabled5;

    public Dictionary<ProjectileDefinition, FasterSettings> SpecificSettings5 = new();

    public static ProjectileSpecificConfig Instance;

    public override ConfigScope Mode => ConfigScope.ServerSide;
    public override void OnChanged()
    {
        ProjectileConfigSystem.ProjectileSettingsSaved = new Dictionary<int, FasterSettings>();

        if (Enabled1)
        {
            foreach (var ss in SpecificSettings1)
                if (!ProjectileConfigSystem.ProjectileSettingsSaved.ContainsKey(ss.Key.Type))
                    ProjectileConfigSystem.ProjectileSettingsSaved.Add(ss.Key.Type, ss.Value);
        }

        if (Enabled2)
        {
            foreach (var ss in SpecificSettings2)
                if (!ProjectileConfigSystem.ProjectileSettingsSaved.ContainsKey(ss.Key.Type))
                    ProjectileConfigSystem.ProjectileSettingsSaved.Add(ss.Key.Type, ss.Value);
        }

        if (Enabled3)
        {
            foreach (var ss in SpecificSettings3)
                if (!ProjectileConfigSystem.ProjectileSettingsSaved.ContainsKey(ss.Key.Type))
                    ProjectileConfigSystem.ProjectileSettingsSaved.Add(ss.Key.Type, ss.Value);
        }

        if (Enabled4)
        {
            foreach (var ss in SpecificSettings4)
                if (!ProjectileConfigSystem.ProjectileSettingsSaved.ContainsKey(ss.Key.Type))
                    ProjectileConfigSystem.ProjectileSettingsSaved.Add(ss.Key.Type, ss.Value);
        }

        if (Enabled5)
        {
            foreach (var ss in SpecificSettings5)
                if (!ProjectileConfigSystem.ProjectileSettingsSaved.ContainsKey(ss.Key.Type))
                    ProjectileConfigSystem.ProjectileSettingsSaved.Add(ss.Key.Type, ss.Value);
        }
    }
}

/*---------------------------------------------------------------------------------------------*/

// overrides global projspeed setting with multiplier given via ProjectileConfig
public class ProjectileConfigGlobalProj : GlobalProjectile
{
    public override bool InstancePerEntity => true;
    public override void OnSpawn(Projectile projectile, IEntitySource source)
    {
        // lookup saved projectile speed settings
        if (ProjectileConfigSystem.ProjectileSettingsSaved.TryGetValue(projectile.type, out var settings) && settings.active)
        {
            // looks for internal private speedmult field and replaces it
            var fasterProj = projectile.GetGlobalProjectile<FasterProj>();
            var field = typeof(FasterProj).GetField("speedmult", BindingFlags.NonPublic | BindingFlags.Instance);
            if (field != null)
            {
                field.SetValue(fasterProj, settings.projspeed / 100f);
            }
        }
    }
}
