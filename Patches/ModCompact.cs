using BepInEx;
using HarmonyLib;
using UnityEngine;
using static Weaver_Crest.Weaver_CrestPlugin;

namespace Weaver_Crest.Patches;

// Compatibility with other mods. Each part does nothing if that mod isn't installed
internal static class ModCompat {
	internal const string CrestWheelGuid = "moriko.silksong.crestwheel";
	internal const string DebugModGuid = "io.github.hk-speedrunning.debugmod";

	private static BaseUnityPlugin? FindPlugin(string guid) =>
		BepInEx.Bootstrap.Chainloader.PluginInfos.TryGetValue(guid, out var info) && info.Instance ? info.Instance : null;

	// CrestWheel: adds the Weaver crest to its wheel.
	internal static void AddToCrestWheel() {
		if (FindPlugin(CrestWheelGuid) is not BaseUnityPlugin plugin)
			return;
		var field = AccessTools.Field(plugin.GetType(), "FixedCrestSlotNames");
		if (field?.GetValue(null) is not string[] names || System.Array.IndexOf(names, YenId) >= 0)
			return;
		try {
			field.SetValue(null, (string[])[.. names, YenId]);
		}
		catch (System.Exception e) {
			Log.LogWarning($"CrestWheel compatibility failed: {e.GetBaseException().Message}");
			return;
		}

		// Crop Weaver's icon each time the wheel builds its icons
		var buildIcons = AccessTools.Method(plugin.GetType().Assembly.GetType("CrestWheel.CrestWheelView"), "BuildIcons");
		if (buildIcons != null)
			new Harmony(Id + ".compat").Patch(buildIcons, postfix: new HarmonyMethod(typeof(ModCompat), nameof(CropWheelIcon)));
	}

	private static Sprite? wheelIconSource, wheelIcon;

	private static void CropWheelIcon(System.Collections.Generic.List<GameObject> ___iconRoots) {
		foreach (var root in ___iconRoots) {
			if (!root || root.name != "Crest " + YenId)
				continue;
			var image = root.GetComponentInChildren<UnityEngine.UI.Image>(true);
			if (!image || !image.sprite)
				return;
			// Crop once and reuse, unless CrestWheel starts using a different sprite
			if (image.sprite != wheelIcon) {
				if (image.sprite != wheelIconSource) {
					wheelIconSource = image.sprite;
					wheelIcon = SquareIcon(image.sprite);
				}
				image.sprite = wheelIcon;
			}
			return;
		}
	}

	// DebugMod: adds a Weaver crest tile to its Crests section, so it can be unlocked and locked like the vanilla crests.
		internal static void AddToDebugMod(Sprite icon) {
		if (FindPlugin(DebugModGuid) is not BaseUnityPlugin plugin)
			return;
		var addCrest = AccessTools.Method(plugin.GetType(), "AddCrestToItemsPanel", [typeof(string), typeof(Sprite)]);
		if (addCrest == null)
			return;
		try {
			addCrest.Invoke(null, [YenId, SquareIcon(icon)]);
		}
		catch (System.Exception e) {
			Log.LogWarning($"DebugMod compatibility failed: {e.GetBaseException().Message}");
		}
	}

	// Crops an icon to its visible pixels, then pads it into a square and centers it.
	private static Sprite SquareIcon(Sprite source) {
		var texture = source.texture;
		if (!texture || !texture.isReadable)
			return source;
		var rect = source.rect;
		int width = (int)rect.width, height = (int)rect.height;
		Color[] pixels = texture.GetPixels((int)rect.x, (int)rect.y, width, height);

		int minX = width, maxX = -1, minY = height, maxY = -1;
		for (int y = 0; y < height; y++) {
			for (int x = 0; x < width; x++) {
				if (pixels[y * width + x].a <= 0f)
					continue;
				if (x < minX) minX = x;
				if (x > maxX) maxX = x;
				if (y < minY) minY = y;
				if (y > maxY) maxY = y;
			}
		}
		if (maxX < 0)
			return source;

		int contentWidth = maxX - minX + 1, contentHeight = maxY - minY + 1;
		int side = Mathf.Max(contentWidth, contentHeight);
		int offsetX = (side - contentWidth) / 2;
		var square = new Color[side * side];
		for (int y = 0; y < contentHeight; y++)
			for (int x = 0; x < contentWidth; x++)
				square[y * side + x + offsetX] = pixels[(minY + y) * width + minX + x];

		var result = new Texture2D(side, side, TextureFormat.RGBA32, false) { filterMode = texture.filterMode };
		result.SetPixels(square);
		result.Apply(false);
		return Sprite.Create(result, new Rect(0, 0, side, side), new Vector2(0.5f, 0.5f), source.pixelsPerUnit);
	}
}
