using HarmonyLib;
using UnityEngine;
using static Weaver_Crest.Weaver_CrestPlugin;

#pragma warning disable HARMONIZE004, Harmony003

namespace Weaver_Crest.Patches;

// Refund settings...
[HarmonyPatch]
internal static class BreakableRefund {
	private static bool swingOpen, hitObstacle, hitEnemy, hitThorn, parried, costOnHold;
	private static float swingStart;

	internal static void StartSwing(bool deferredCost) {
		EndSwing();
		swingOpen = true;
		swingStart = Time.time;
		hitObstacle = hitEnemy = hitThorn = parried = false;
		costOnHold = deferredCost;
	}

	internal static void HitObstacle() {
		if (swingOpen && YenCrest.IsEquipped)
			hitObstacle = true;
	}

	internal static void HitEnemy() {
		if (swingOpen && Time.frameCount != podHitFrame)
			hitEnemy = true;
	}

	// Parries!!!
	internal static void Parried() {
		if (swingOpen && YenCrest.IsEquipped)
			parried = true;
	}

	internal static void EndSwingIfOver() {
		if (swingOpen && (!MaskTrade.Swinging() || Time.time - swingStart >= MaskTrade.WeaveWindow))
			EndSwing();
	}

	private static void EndSwing() {
		if (!swingOpen)
			return;
		swingOpen = false;
		if (!YenCrest.IsEquipped)
			return;
		if (!RefundSetting.Value || (!parried && !hitObstacle) || hitEnemy || hitThorn)
			return;
		if (costOnHold)
			MaskTrade.CancelCost();
		else
			HalfSilk.AddHalfSilk(heroEffect: false);
	}

	[HarmonyPatch(typeof(DamageEnemies), nameof(DamageEnemies.SendParried), [typeof(bool)])]
	[HarmonyPostfix]
	private static void AfterParried(DamageEnemies __instance) => OnParried(__instance);

	[HarmonyPatch(typeof(DamageEnemies), nameof(DamageEnemies.SendParried), [])]
	[HarmonyPostfix]
	private static void AfterParry(DamageEnemies __instance) => OnParried(__instance);

	private static void OnParried(DamageEnemies damager) {
		bool ours = Moveset.IsOurAttack(damager.gameObject);
		if (ours)
			Parried();
	}

	[HarmonyPatch(typeof(HealthManager), nameof(HealthManager.TakeDamage), [typeof(HitInstance)])]
	[HarmonyPostfix]
	private static void AfterSilklessHit(HitInstance hitInstance, bool ___doNotGiveSilk) {
		if (___doNotGiveSilk && Moveset.IsOurAttack(hitInstance.Source))
			HitObstacle();
	}
	
	private static int podHitFrame = -1;

	// Bounce pods, wasp hives and lazy flyer pogo
	[HarmonyPatch(typeof(HealthManager), nameof(HealthManager.TakeDamage), [typeof(HitInstance)])]
	[HarmonyPrefix]
	private static void BeforePodHit(HealthManager __instance, HitInstance hitInstance) {
		bool fromAbove = DirectionUtils.GetCardinalDirection(hitInstance.Direction) == 3;
		bool notEnemy = __instance.GetComponent<BouncePod>()
			|| NameMatches(__instance.gameObject, ["Hive"])
			|| (fromAbove && NameMatches(__instance.gameObject, ["Lazy Flyer"]));
		if (notEnemy && Moveset.IsOurAttack(hitInstance.Source)) {
			podHitFrame = Time.frameCount;
			HitObstacle();
		}
	}

	private static bool NameMatches(GameObject obj, string[] words) {
		string name = obj.name + "/" + (obj.transform.parent ? obj.transform.parent.name : "");
		return System.Array.Exists(words, w => name.IndexOf(w, System.StringComparison.OrdinalIgnoreCase) >= 0);
	}

	//For lamps
	internal static bool NameOrAncestorMatches(GameObject obj, string[] words) {
		for (Transform? t = obj.transform; t; t = t!.parent)
			if (System.Array.Exists(words, w => t!.name.IndexOf(w, System.StringComparison.OrdinalIgnoreCase) >= 0))
				return true;
		return false;
	}

	// Breakables, like wisp fire lanterns, coral stalactites, and others.
	private static readonly string[] BreakableNames = ["Stalactite", "Wispfire", "Wisp Flame Lantern", "Slab Chain cage",
		"plank_wall", "Hang Sack", "Breakable_cage", "Giant Flea Cage", "drop_planks", "pressure_plate", "lift_break_poles",
		"blocker struts", "Junk_Pile", "Confessional", "cog_mecanism", "Song Knight Tube", "Breakable Window", "weaver_gate_ring", "charm_break_wall"];

	[HarmonyPatch(typeof(Breakable), nameof(Breakable.Hit))]
	[HarmonyPrefix]
	private static void ObstacleBreakableHit(Breakable __instance, HitInstance damageInstance, bool ___isBroken) {
		if (!___isBroken && NameOrAncestorMatches(__instance.gameObject, BreakableNames) && Moveset.IsOurAttack(damageInstance.Source))
			HitObstacle();
	}

	// Vine platforms
	[HarmonyPatch(typeof(SuspendedPlatformCut), nameof(SuspendedPlatformCut.Hit))]
	[HarmonyPrefix]
	private static void VinePlatformHit(HitInstance damageInstance) {
		if (Moveset.IsOurAttack(damageInstance.Source))
			HitObstacle();
	}

	// Coral nuts, Kratt, and a few others
	private static readonly string[] HitResponseNames = ["Coral Nut", "Coral Crust Tree", "Kratt", "jail_gate", "Snowflake", "Clover"];

	[HarmonyPatch(typeof(HitResponse), nameof(HitResponse.Hit))]
	[HarmonyPrefix]
	private static void HitResponseHit(HitResponse __instance, HitInstance damageInstance) {
		if (NameMatches(__instance.gameObject, HitResponseNames) && Moveset.IsOurAttack(damageInstance.Source))
			HitObstacle();
	}

	// Hazards which the needle clanks off and some enemies... Requires name being listed below)
	private static readonly string[] TinkNames = ["Blade", "Cog", "Spike Ball", "Mill Spike", "Trap", "Pendulum", "fan_hazard", "Pearl", "Mask Maker", "Bone Beast"];

	// So they always refund it... even if you dont move the platform (also the slab's spike jail traps)
	private static readonly string[] TinkAncestorNames = ["Sliding Plat", "BounceGame", "JuggleGame", "Bellflea", "spike_trap_slab_jail"];

	[HarmonyPatch(typeof(TinkEffect), nameof(TinkEffect.TryDoTinkReactionNoDamager))]
	[HarmonyPostfix]
	private static void HazardTink(TinkEffect __instance, GameObject obj, bool __result) {
		if (!__result || !Moveset.IsOurAttack(obj))
			return;
		if (NameMatches(__instance.gameObject, TinkNames) || NameOrAncestorMatches(__instance.gameObject, TinkAncestorNames))
			HitObstacle();
	}

	// Spikes and thorns, spikes refund silk thorns do not.
	[HarmonyPatch(typeof(DamageHero), "TryClashTinkCollider")]
	[HarmonyPrefix]
	private static void SpikeHit(DamageHero __instance, Collider2D collision) {
		if (__instance.hazardType != GlobalEnums.HazardType.SPIKES || !Moveset.IsOurAttack(collision.gameObject))
			return;
		SpikeSlashReaction reaction = __instance.GetComponent<SpikeSlashReaction>();
		if (reaction && reaction.enabled)
			hitThorn = true;
		else
			HitObstacle();
	}

	// Levers
	[HarmonyPatch(typeof(Lever), nameof(Lever.Hit))]
	[HarmonyPrefix]
	private static void LeverHit(HitInstance damageInstance, bool ___activated) {
		if (!___activated && Moveset.IsOurAttack(damageInstance.Source))
			HitObstacle();
	}

	[HarmonyPatch(typeof(Lever_tk2d), nameof(Lever_tk2d.Hit))]
	[HarmonyPrefix]
	private static void LeverTk2dHit(HitInstance damageInstance, bool ___activated, TrackTriggerObjects ___canHitTrigger) {
		if (!___activated && damageInstance.IsNailDamage && (!___canHitTrigger || ___canHitTrigger.IsInside)
			&& Moveset.IsOurAttack(damageInstance.Source))
			HitObstacle();
	}

	// More bounce pods
	[HarmonyPatch(typeof(BouncePod), nameof(BouncePod.Hit))]
	[HarmonyPrefix]
	private static void BouncePodHit(BouncePod __instance, HitInstance damageInstance) {
		if (Moveset.IsOurAttack(damageInstance.Source) && __instance.WillRespond(damageInstance))
			HitObstacle();
	}

	// Craw balloons
	[HarmonyPatch(typeof(BounceBalloon), nameof(BounceBalloon.Hit))]
	[HarmonyPrefix]
	private static void BalloonHit(HitInstance damageInstance) {
		if (Moveset.IsOurAttack(damageInstance.Source))
			HitObstacle();
	}

	// FSM objects like vines, trap wires, flea rescue branches, Shellwood twig walls, breakable wals, explosion rocks, also Craft metal deposites, coral crusts, memory orb objects, etc.
	private static readonly string[] ObstacleNames = ["Vine", "Trap", "Wire", "Branch", "Twig", "explod", "deposit", "Crust", "Lever",
		"One Way", "break_tube", "Cage", "jail", "Float Crystal", "Wisp Pyre", "DropBomb", "Flea Rescue", "Bell Wall", "Memory Orb", "Chest"];

	[HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.ReceivedDamageBase),
		nameof(HutongGames.PlayMaker.Actions.ReceivedDamageBase.RespondToHit))]
	[HarmonyPostfix]
	private static void AfterFsmHit(HutongGames.PlayMaker.Actions.ReceivedDamageBase __instance,
		HitInstance damageInstance, bool __result) {
		if (!__result || !Moveset.IsOurAttack(damageInstance.Source))
			return;
		GameObject owner = __instance.Fsm.GameObject;
		string name = owner ? owner.name + "/" + (owner.transform.parent ? owner.transform.parent.name : "") : "";
		bool obstacle = __instance.Fsm.GetState("Can Break?") != null
			|| System.Array.Exists(ObstacleNames, n => name.IndexOf(n, System.StringComparison.OrdinalIgnoreCase) >= 0);
		if (obstacle)
			HitObstacle();
	}

	private static bool wasBouncing;

	[HarmonyPatch(typeof(HeroController), "Update")]
	[HarmonyPostfix]
	private static void WatchForPogo(HeroController __instance) {
		if (HeroController.instance != __instance)
			return;
		var state = __instance.cState;
		bool bouncing = state.shroomBouncing || state.bouncing || state.downSpikeBouncing;
		if (bouncing && !wasBouncing)
			HitObstacle();
		wasBouncing = bouncing;
	}
}

//Shellshard wall
[HarmonyPatch]
internal static class ShardWallRefund {
	[HarmonyPatch(typeof(ShardRegion), "OnNailSlashTerrainThunked")]
	[HarmonyPrefix]
	private static void OnShardWallStruck(Vector2 thunkPos, bool ___hasBox, BoxCollider2D ___box) {
		if (___hasBox && ___box.OverlapPoint(thunkPos))
			BreakableRefund.HitObstacle();
	}
}

// Objects that react to the needle without a hit component the patches above hook
// This includes some things like bouncing bells, and enemy projectiles.
internal sealed class TouchRefund : MonoBehaviour {
	private static readonly string[] TouchNames = [
		// Bells, gongs and alarms
		"Hornet_Core_bell", "kitchen_gong", "small_bell", "Bell Main", "spot_lamp_wheeled", "Docks Alarm", "caravan_signpost",
		"Spike Collider", "Spike Hit", "Rosary Cannon Object", "Bellbeast Child", "Hanging Bell", "moss_berry", "drop pillar", "Quest Board Pivot",
		"Mapper_Ring", "Harpoon Ring", "purple_flower_set", "Hanging Dummy", "laundry_basket", "Mapper_Master_Ball", "Mapper Call Pole",
		// Shell and rosary objects.
		"Shell Shard Fossil", "shell_shard_string", "Geo Rock", "rosary_string", "rosary_shrine", "ant_item_string",
		"Song Shard Barrel", "rosary_bucket", "rosary_cache", "Craw_home", "Flea Festival Pinata",
		// Enemy projectiles and attacks the needle clanks off
		"DF Lava Rock", "DF Bomb Rock", "BoneBeast DropBell", "BoneBeast AtkBell", "DropBell", "Spinner AtkBell",
		"Giant Centipede Bomb", "Giant Centipede Coil", "DefeatedCentipede", "Pin Projectile", "Shield Projectile", "Coral Flyer Throw Projectile",
		"Conch Projectile", "Trobbio Bomb", "Trobbio Cross Bomb", "Vampire Gnat Sickle", "Hunter_Queen_ground_spear_grind", "Cloverstag White Sickle", 
		"Ward Boss Spear", "Swamp Shaman Projectile", "Throwing Bell", "Lightning Bola Ball", "Rock Roller Bomb", "Grass Ball",
	];

	// Exclusion list
	private static readonly string[] ExcludedNames = ["Geo Rock Empty", "Surface Water Region"];

	// Stuff like the weavenest doors
	private static readonly string[] TinkTouchNames = ["Song_Gate", "Toll_machine", "Couriers Quest Giver"];

        // Pinstress sleeping state before the fight... (may have issues)
        private static readonly string[] ExactNames = ["Sleep Sprite"];

	private void OnTriggerEnter2D(Collider2D other) {
		if (!YenCrest.IsEquipped)
			return;
		GameObject obj = other.gameObject;

		// Grave markers refund only when they have a rosary necklace
		if (obj.name.IndexOf("grave_marker", System.StringComparison.OrdinalIgnoreCase) >= 0) {
			Transform? rosary = obj.transform.Find("rosary");
			if (rosary && rosary!.gameObject.activeInHierarchy)
				BreakableRefund.HitObstacle();
			return;
		}

		if (BreakableRefund.NameOrAncestorMatches(obj, ExcludedNames))
			return;

		if (BreakableRefund.NameOrAncestorMatches(obj, TouchNames) || IsPlainProjectile(obj) || IsFloatingObject(obj)
                        || System.Array.IndexOf(ExactNames, obj.name) >= 0 || IsHittableSign(obj)
			|| (obj.GetComponent<TinkEffect>() && BreakableRefund.NameOrAncestorMatches(obj, TinkTouchNames)))
			BreakableRefund.HitObstacle();
	}

        // Signs that can be hit or broken... (may have issues) 
        private static readonly string[] SignNames = ["sign"];
        private static bool IsHittableSign(GameObject obj) =>
                (obj.GetComponent<Breakable>() || obj.GetComponent<HitRigidbody2D>() || obj.GetComponent<TinkEffect>())
                && BreakableRefund.NameOrAncestorMatches(obj, SignNames);

	// "Bop Collider" for objects floating in water.
	private static bool IsFloatingObject(GameObject obj) {
		for (Transform? t = obj.transform; t; t = t!.parent)
			if (t!.Find("Bop Collider"))
				return true;
		return false;
	}

	//  For projectiles like the forgebrother boomarang.
	private static bool IsPlainProjectile(GameObject obj) =>
		obj.name == "Projectile" && obj.GetComponent<TinkEffect>();

	internal static void AddToAttacks() {
		var m = YenCrest.Moveset;
		GameObject?[] attacks = [m.Slash?.GameObject, m.AltSlash?.GameObject, m.UpSlash?.GameObject,
			m.WallSlash?.GameObject, m.DownSlash?.GameObject, m.DashSlash?.GameObject, m.ChargedSlash?.GameObject];
		foreach (GameObject? attack in attacks)
			if (attack)
				foreach (Collider2D col in attack!.GetComponentsInChildren<Collider2D>(true))
					if (!col.GetComponent<TouchRefund>())
						col.gameObject.AddComponent<TouchRefund>();
	}
}
