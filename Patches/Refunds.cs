using HarmonyLib;
using UnityEngine;
using static Weaver_Crest.Weaver_CrestPlugin;

#pragma warning disable HARMONIZE004, Harmony003

namespace Weaver_Crest.Patches;

// Refund settings...
[HarmonyPatch]
internal static class BreakableRefund {
	private static bool swingOpen, hitObstacle, hitBreakable, hitEnemy, hitThorn, parried, costOnHold;
	private static float swingStart;

	internal static void StartSwing(bool deferredCost) {
		EndSwing();
		swingOpen = true;
		swingStart = Time.time;
		hitObstacle = hitBreakable = hitEnemy = hitThorn = parried = false;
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
		bool essential = RefundSetting.Value && (parried || hitObstacle);
		bool nonEssential = ObjectRefundSetting.Value && hitBreakable;
		if ((!essential && !nonEssential) || hitEnemy || hitThorn)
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

	// Bounce pods, wasp hives, black thread masses and lazy flyer pogo
	[HarmonyPatch(typeof(HealthManager), nameof(HealthManager.TakeDamage), [typeof(HitInstance)])]
	[HarmonyPrefix]
	private static void BeforePodHit(HealthManager __instance, HitInstance hitInstance) {
		bool fromAbove = DirectionUtils.GetCardinalDirection(hitInstance.Direction) == 3;
		bool notEnemy = __instance.GetComponent<BouncePod>()
			|| NameMatches(__instance.gameObject, ["Hive", "Black_Thread_Core"])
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

	//For the object's that contain one of the selected words
	internal static bool NameOrAncestorMatches(GameObject obj, string[] words) {
		for (Transform? t = obj.transform; t; t = t!.parent)
			if (System.Array.Exists(words, w => t!.name.IndexOf(w, System.StringComparison.OrdinalIgnoreCase) >= 0))
				return true;
		return false;
	}

	// Breakables, like wisp fire lanterns, coral stalactites, and others.
	private static readonly string[] BreakableNames = ["Stalactite", "Wispfire", "Wisp Flame Lantern", "Slab Chain cage",
		"plank_wall", "Hang Sack", "Breakable_cage", "Giant Flea Cage", "drop_planks", "pressure_plate", "lift_break_poles",
		"blocker struts", "Junk_Pile", "Confessional", "cog_mecanism", "Song Knight Tube", "Breakable Window", "weaver_gate_ring", "charm_break_wall", "Collapse_wall"];

	[HarmonyPatch(typeof(Breakable), nameof(Breakable.Hit))]
	[HarmonyPrefix]
	private static void ObstacleBreakableHit(Breakable __instance, HitInstance damageInstance, bool ___isBroken) {
		if (___isBroken || !Moveset.IsOurAttack(damageInstance.Source))
			return;
		if (NameOrAncestorMatches(__instance.gameObject, BreakableNames))
			HitObstacle();
		else
			HitBreakable();
	}

	// Object refunds: any other breakable object, like background pots, lamps and decorations
	internal static void HitBreakable() {
		if (swingOpen && YenCrest.IsEquipped)
			hitBreakable = true;
	}

	// Vine platforms
	[HarmonyPatch(typeof(SuspendedPlatformCut), nameof(SuspendedPlatformCut.Hit))]
	[HarmonyPrefix]
	private static void VinePlatformHit(HitInstance damageInstance) {
		if (Moveset.IsOurAttack(damageInstance.Source))
			HitObstacle();
	}

	// Coral nuts, Kratt, and a few others
	private static readonly string[] HitResponseNames = ["Coral Nut", "Coral Crust Tree", "Kratt", "jail_gate", "Snowflake", "Clover", "Scarecraw", "bay_bubble_plant", "attic_ladder"];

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

	internal static void FsmObstacleHit(HutongGames.PlayMaker.Actions.ReceivedDamageBase action) {
		GameObject owner = action.Fsm.GameObject;
		if (action.Fsm.GetState("Can Break?") != null || (owner && NameMatches(owner, ObstacleNames)))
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

[HarmonyPatch]
internal static class FsmHitRefund {
	private static readonly System.Reflection.MethodInfo? CanRespondToHit =
		AccessTools.Method(typeof(HutongGames.PlayMaker.Actions.ReceivedDamageBase), "CanRespondToHit");

	private static System.Reflection.MethodBase TargetMethod() =>
		AccessTools.Method(typeof(HutongGames.PlayMaker.Actions.ReceivedDamageBase), "Hit", [typeof(HitInstance)]);

	[HarmonyPrefix]
	private static void BeforeFsmHit(HutongGames.PlayMaker.Actions.ReceivedDamageBase __instance, HitInstance __0) {
		if (!Moveset.IsOurAttack(__0.Source))
			return;
		if (CanRespondToHit != null && !(bool)CanRespondToHit.Invoke(__instance, [__0]))
			return;
		BreakableRefund.FsmObstacleHit(__instance);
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
		// Bells, hazards, collectables, alarms, etc
		"Hornet_Core_bell", "kitchen_gong", "small_bell", "Bell Main", "Hanging Bell", "Docks Alarm", "caravan_signpost",  "spot_lamp_wheeled",
		"Spike Collider", "Spike Hit", "Rosary Cannon Object", "moss_berry", "purple_flower_set", "drop pillar", "Quest Board Pivot",
		"Harpoon Ring", "Hanging Dummy", "laundry_basket", "Mapper_Ring", "Mapper_Master_Ball", "Mapper Call Pole",  "Bellbeast Child",
		"Saltspore", "Catching Game Fish", "pirate_chime", "Pirate_Cannon_Cart", "airship_wheel", "Pustule", "Bay_break_engine",
		"Break Window", "paint_easel", "Clam Ground", "Clam Air", "Bay Jelly Giant", "Gramaphone", "Reelbug Enemy", "Snail_Shell",
		// Shell and rosary objects.
		"Shell Shard Fossil", "shell_shard_string", "Geo Rock", "rosary_string", "rosary_shrine", "ant_item_string",
		"Shard Barrel", "rosary_bucket", "rosary_cache", "Craw_home", "Flea Festival Pinata", "barnacle_shell_net_break", "rosary_pile",
		// Enemy projectiles and attacks the needle clanks off
		"DF Lava Rock", "AtkBell", "DropBell", "Bomb", "Giant Centipede Coil", "Throwing Bell", 
		"Grass Ball", "Pin Projectile", "Shield Projectile", "Coral Flyer Throw Projectile",
		"Conch Projectile", "Vampire Gnat Sickle", "Hunter_Queen_ground_spear_grind", "Cloverstag White Sickle", 
		"Ward Boss Spear", "Swamp Shaman Projectile", "Lightning Bola Ball", "DefeatedCentipede", "Gull Glob", 
		"Cannonball",
	];

	private static readonly string[] HitPartNames = ["Song_Gate", "sign", "Toll_machine", "Couriers Quest Giver", "telescope",
		"Pirate_Cannon_Mounted", "pearl_clam", "pirate_shell_bench"];

    // Refunds some exact object names, only the child names not the parent
    private static readonly string[] ExactNames = ["Sleep Sprite", "Projectile"];

	// Exclusion list
        private static readonly string[] ExcludedNames = ["Geo Rock Empty", "Surface Water Region", "Physics Pusher"];

	private void OnTriggerEnter2D(Collider2D other) {
		if (!YenCrest.IsEquipped)
			return;
		GameObject obj = other.gameObject;

		if (BreakableRefund.NameOrAncestorMatches(obj, ExcludedNames))
			return;

		if (IsGrave(obj) ? HasRosaryNecklace(obj)
			: BreakableRefund.NameOrAncestorMatches(obj, TouchNames)
				|| System.Array.IndexOf(ExactNames, obj.name) >= 0
				|| (IsHittablePart(obj) && BreakableRefund.NameOrAncestorMatches(obj, HitPartNames))
				|| IsFloatingObject(obj)
				|| (FollowedObject(obj) is GameObject followed && BreakableRefund.NameOrAncestorMatches(followed, TouchNames))
				|| IsNpcTink(obj)
				|| IsHittableGate(obj))
			BreakableRefund.HitObstacle();
	}

	// Bugfix for laundry baskets... since they are a bit weird
	private static GameObject? FollowedObject(GameObject obj) {
		Component follow = obj.GetComponent<Rb2dFollowWithVelocity>();
		if (!follow)
			return null;
		foreach (var field in AccessTools.GetDeclaredFields(follow.GetType())) {
			switch (field.GetValue(follow)) {
				case Component target when target && target.gameObject != obj:
					return target.gameObject;
				case GameObject target when target && target != obj:
					return target;
			}
		}
		return null;
	}

	// NPCs the needle clanks off, with a TinkEffect
	private static bool IsNpcTink(GameObject obj) =>
		obj.GetComponent<TinkEffect>() && obj.GetComponentInParent<PlayMakerNPC>();

	// Gates and doors that react to being hit
	private static bool IsHittableGate(GameObject obj) =>
		obj.GetComponentInParent<Gate>() && (IsHittablePart(obj) || obj.GetComponentInParent<HitResponse>());

	private static bool IsHittablePart(GameObject obj) =>
		obj.GetComponent<Breakable>() || obj.GetComponent<BreakableHolder>() || obj.GetComponent<HitRigidbody2D>()
		|| obj.GetComponent<TinkEffect>();

	// Grave markers with rosaries
	private static bool IsGrave(GameObject obj) =>
		obj.name.IndexOf("grave_marker", System.StringComparison.OrdinalIgnoreCase) >= 0;

	private static bool HasRosaryNecklace(GameObject obj) {
		Transform? rosary = obj.transform.Find("rosary");
		return rosary && rosary!.gameObject.activeInHierarchy;
	}

	// "Bop Collider" for objects floating in water.
	private static bool IsFloatingObject(GameObject obj) {
		for (Transform? t = obj.transform; t; t = t!.parent)
			if (t!.Find("Bop Collider"))
				return true;
		return false;
	}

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
