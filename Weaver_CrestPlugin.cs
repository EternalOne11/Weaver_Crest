using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using Silksong.ModMenu.Plugin;
using HarmonyLib;
using System.Linq;
using Needleforge;
using Needleforge.Attacks;
using Needleforge.Data;
using Weaver_Crest.Patches;
using TeamCherry.Localization;
using UnityEngine;
using static Weaver_Crest.Utils.ResourceUtils;
using SlotInfo = ToolCrest.SlotInfo;

namespace Weaver_Crest;

/*Patches contain
Custom Hud implementation
Custom Bind mechanics

Note that moveset and Evo optout are still from queencrest.
(evooptout will disable once I implement memory lockets)
*/

[BepInAutoPlugin(id: "io.github.eternalone11.Weaver_Crest")]
[BepInDependency("org.silksong-modding.i18n")]
[BepInDependency("io.github.needleforge", "0.10.0")]
[BepInDependency("org.silksong-modding.unityhelper", "1.1.1")]
[BepInDependency("org.silksong-modding.fsmutil", "0.3.17")]
[BepInDependency("org.silksong-modding.assethelper", "1.3.0")]
[BepInDependency("org.silksong-modding.modmenu", "1.0.0")]
[BepInDependency(ModCompat.DebugModGuid, BepInDependency.DependencyFlags.SoftDependency)]

public partial class Weaver_CrestPlugin : BaseUnityPlugin
{
	private Harmony Harmony { get; } = new(Id);
	internal static ManualLogSource Log { get; private set; }

	internal static CrestData YenCrest { get; private set; }

	// Config Settings
	internal static ConfigEntry<bool> HoldToBindSetting { get; private set; } = null!;
	internal static ConfigEntry<SkillSlotChoice> SkillSlotSetting { get; private set; } = null!;
	internal static ConfigEntry<bool> KnockbackSetting { get; private set; } = null!;
	internal static ConfigEntry<bool> RefundSetting { get; private set; } = null!;
	internal static ConfigEntry<bool> WispCostSetting { get; private set; } = null!;
	internal static ConfigEntry<bool> ChargedFloatSetting { get; private set; } = null!;
	internal static ConfigEntry<RedSlotChoice> RedSlotSetting { get; private set; } = null!;
	internal static ConfigEntry<bool> ObjectRefundSetting { get; private set; } = null!;
	
	internal const string
		YenId = "Weaver";
	internal static readonly LocalisedString
		YenName = new($"Mods.{Id}", "CREST_NAME"),
		YenDesc = new($"Mods.{Id}", "CREST_DESC");

	private void Awake()
	{
		Log = Logger;
		Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");

		RefundSetting = Config.Bind("Silk", "Essential Refunds", true, new ConfigDescription(
			"Attacks that on breakble walls, doors, spikes, and shellshard walls, along with parries refund silk, for balance purposes, lore wise this would be disabed.",
			null, new ConfigurationManagerAttributes { Order = 0 }));
		HoldToBindSetting = Config.Bind("Bind", "Hold bind", true, new ConfigDescription(
			"Bind now requires holding the button down, the entire time, letting go early cancels it.",
			null, new ConfigurationManagerAttributes { Order = 1 }));
		SkillSlotSetting = Config.Bind("Crest", "Silk skill bind slot", SkillSlotChoice.Top, new ConfigDescription(
			"When binding a silk skill, on weaver crest, it will autoequip it to the selected slot, none means middle, which in this case leaves it empty.",
			null, new ConfigurationManagerAttributes { Order = 2 }));
		RedSlotSetting = Config.Bind("Crest", "Red tool slot position", RedSlotChoice.Middle, new ConfigDescription(
			"The ability to move around the red slot, and swap it with the silk skill slots. Requires restart",
			null, new ConfigurationManagerAttributes { Order = 3 }));
		ChargedFloatSetting = Config.Bind("Balance", "Charged attack float", false, new ConfigDescription(
			"While falling during the charged attack, fall at 20% of normal gravity instead of 60%.",
			null, new ConfigurationManagerAttributes { Order = 4 }));
		KnockbackSetting = Config.Bind("Balance", "Half knockback", false, new ConfigDescription(
			"Reduces knockback in half, making it the same as witch crest.",
			null, new ConfigurationManagerAttributes { Order = 5 }));
		WispCostSetting = Config.Bind("Misc", "Halves the cost Wisp Lantern", false, new ConfigDescription(
			"The Wisp Lantern now costs half a silk instead when equiped on the Weaver crest.",
			null, new ConfigurationManagerAttributes { Order = 6 }));
		ObjectRefundSetting = Config.Bind("Silk", "Object Refunds", false, new ConfigDescription(
			"Attacks that break any breakable object, like background pots, lamps and decorations, refund silk.",
			null, new ConfigurationManagerAttributes { Order = 8 }));

		UnlockMenu.Register(Config);
		
		// Each class is patched on its own, so one patch the game update broke is logged instead of stopping the rest
		System.Type[] patchClasses = [
			typeof(Moveset), typeof(HalfSilk), typeof(EvaOptOut), typeof(SilkMechanics), typeof(HalfSilkHeart),
			typeof(ToolDamage), typeof(ClawmirrorSize), typeof(UpPatch), typeof(WallPatch), typeof(ChargedPatch),
			typeof(DashPatch), typeof(DownPatch), typeof(AttackGrunts), typeof(HalfKnockback), typeof(BreakableRefund),
			typeof(FsmHitRefund), typeof(ShardWallRefund), typeof(SkillAutoEquip), typeof(BindSoundBlock),
			typeof(SpaHalfSilk), typeof(EnemySilkDrain), typeof(WispHalfCost), typeof(CountHalfSilk), typeof(CrestText),
			typeof(SlashFlipCancel), typeof(Vyrmling), typeof(NoCompletion), typeof(LocketSpawn), typeof(ShrineRespawn),
		];
		foreach (System.Type type in patchClasses) {
			try {
				Harmony.PatchAll(type);
			}
			catch (System.Exception e) {
				Log.LogError($"Patch failed in {type.Name}: {e.GetBaseException().Message}");
			}
		}

		RegisterCrest();
		HalfSilk.Initialize();
		LocketSpawn.Initialize();
		Vyrmling.Initialize();
		Moveset.ImportAnimations();
		Moveset.SetupSlashes();
		Sounds.Load();
		
		Chapel.Initialize();

		YenCrest.Moveset.OnInitialized += () =>
		{
			Moveset.EditHeroConfig();

			// Hornet shaders
			Moveset.ApplyHeroShader();

			// Charge damage mulitpler
			Moveset.ChargedDamage();

			// Projectile refund logic
			TouchRefund.AddToAttacks();

			// Mod compatability stuff
			ModCompat.AddToCrestWheel();
			
			// Longclaw
			var m = YenCrest.Moveset;
			foreach (var attack in new GameObjectProxy?[] { m.Slash, m.AltSlash, m.UpSlash, m.WallSlash, m.DownSlash, m.DashSlash })
			{
				if (attack == null || attack.GameObject == null) continue;
				foreach (var nab in attack.GameObject.GetComponentsInChildren<NailAttackBase>(true))
				{
					nab.overrideLongNeedleScale = true;
					nab.longNeedleScale = Vector3.Scale(nab.scale, new Vector3(1.2f, 1.075f, 1f));
				}
			}
		};
	}

	private void OnDestroy() => Harmony.UnpatchSelf();

	private static void RegisterCrest()
	{
		Vector2 pivot = new(0.5f, 0.44f);

		Sprite
			linework = LoadEmbeddedPngAsSprite("Crest.png", pivot),
			silhouette = LoadEmbeddedPngAsSprite("CrestSilhouette.png", pivot),
			glow = LoadEmbeddedPngAsSprite("CrestEquipGlow.png", pivot, 101f);

		float slotOffset = (0.5f - pivot.y) * (linework.rect.height / linework.pixelsPerUnit);

		YenCrest = NeedleforgePlugin.AddCrest(YenId, YenName, YenDesc, linework, silhouette, glow);
		ModCompat.AddToDebugMod(silhouette);// Debug mod unlock option
		YenCrest.UnlockedAtStart = false; // unlocked by Chapel instead (automatically, or at the shrine)
		YenCrest.HudFrame.ProfileIcon = LoadEmbeddedPngAsSprite("CrestIcon.png");// Save profile for normal save
		YenCrest.HudFrame.SteelProfileIcon = LoadEmbeddedPngAsSprite("CrestIcon_S.png"); // Save profile for Steel soul

		//Tool slot locations (x,y) (red slot can be swapped with the a silk skill)
		// X is the horizontal axis, Negative values move the image left, Positive move them right.
		// Y is the Vertical axis, Negative values move it Down, Postive move it Up
		(AttackToolBinding Binding, Vector2 Position) top = (AttackToolBinding.Up, new(0f, 1.47f + slotOffset));
		(AttackToolBinding Binding, Vector2 Position) middle = (AttackToolBinding.Neutral, new(0f, -0.36f + slotOffset));
		(AttackToolBinding Binding, Vector2 Position) bottom = (AttackToolBinding.Down, new(0f, -2.19f + slotOffset));

		var (skillA, skillB, red) = RedSlotSetting.Value switch {
			RedSlotChoice.Top => (middle, bottom, top),
			RedSlotChoice.Bottom => (top, middle, bottom),
			_ => (top, bottom, middle),
		};
		YenCrest.AddSkillSlot(skillA.Binding, skillA.Position, false);
		YenCrest.AddSkillSlot(skillB.Binding, skillB.Position, false);
		YenCrest.AddRedSlot(red.Binding, red.Position, false);

		// Yellow and blue slots: locked behind memory lockets
		// 4 are placed in the world, exact locations in LocketSpawn.cs
		// But they are in Mount fay, Putrified Ducts, Wispthicket/underworks coennction, and Citidel Spa.
		YenCrest.AddYellowSlot(new(-1.57f, 0.4f + slotOffset), true);
		YenCrest.AddYellowSlot(new(-1.57f, -1.1f + slotOffset), true);
		YenCrest.AddBlueSlot(new( 1.57f, 0.4f + slotOffset), true);
		YenCrest.AddBlueSlot(new( 1.57f, -1.1f + slotOffset), true);

		YenCrest.ApplyAutoSlotNavigation(slotDimensions: new(1.25f, 0.75f));

		// Hud and Bind
		Hud.Setup(YenCrest);
		YenCrest.BindEvent = Bind.TripleBind;
	}
}
public enum RedSlotChoice {
	Middle,
	Top,
	Bottom,
}
