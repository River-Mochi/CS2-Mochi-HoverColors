// <copyright file="Mod.cs" company="River-Mochi">
// Copyright (C) 2026 River-Mochi.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// Copyright and license notices MUST be preserved.
// ================= </copyright> ======================

// File: Mod.cs
// Purpose: Mod entrypoint; registers settings, localization, systems, keybindings, and the dedicated mod log.

namespace HoverColors
{
    using System.Reflection;
    using Colossal.IO.AssetDatabase;
    using Colossal.Localization;
    using Colossal.Logging;
    using CS2Shared.RiverMochi;
    using Game;
    using Game.Modding;
    using Game.Rendering;
    using Game.SceneFlow;
    using HoverColors.Systems;
    using HoverColors.UI;
    using Unity.Entities;

    public sealed class Mod : IMod
    {
        public const string ModName = "Hover Colors";
        public const string ModId = "HoverColors";
        public const string ModTag = "[HC]";

        internal const string kTogglePanelActionName = "TogglePanel";
        internal const string kTogglePresetActionName = "TogglePreset";
        internal const string kToggleHighlightsActionName = "ToggleHoverHighlights";
        internal const string kToggleInvisibleNetworksActionName = "ToggleInvisibleNetworks";

        public static readonly string ModVersion =
            Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version is string fileVersion
                && System.Version.TryParse(fileVersion, out System.Version? version)
                ? version.ToString(3)
                : "1.0.0";

#if DEBUG
        public const string BuildDisplayName = "Debug";
#else
        public const string BuildDisplayName = "Release";
#endif

        private static bool s_BannerLogged;

        public static readonly ILog s_Log =
            LogManager.GetLogger(ModId).SetShowsErrorsInUI(false);

        public static HoverColorsSettings? Settings { get; private set; }

        public void OnLoad(UpdateSystem updateSystem)
        {
            LogUtils.Configure(ModId, s_Log);

            if (!s_BannerLogged)
            {
                s_BannerLogged = true;

#if DEBUG
                LogUtils.Info($"{ModName} v{ModVersion} DEBUG loaded");
#else
                LogUtils.Info($"{ModName} v{ModVersion} loaded");
#endif
            }

            HoverColorsSettings setting = new(this);
            Settings = setting;

            // Register localization before Options UI reads its labels.
            LocalizationManager? localizationManager = GameManager.instance?.localizationManager;
            if (localizationManager == null)
            {
                LogUtils.Warn($"{ModTag} LocalizationManager unavailable; skipping Options localization.");
            }
            else
            {
                TryRegisterLocale(localizationManager, "en-US", () => new LocaleEN(setting));
                TryRegisterLocale(localizationManager, "fr-FR", () => new LocaleFR(setting));
                TryRegisterLocale(localizationManager, "es-ES", () => new LocaleES(setting));
                TryRegisterLocale(localizationManager, "de-DE", () => new LocaleDE(setting));
                TryRegisterLocale(localizationManager, "it-IT", () => new LocaleIT(setting));
                TryRegisterLocale(localizationManager, "ja-JP", () => new LocaleJA(setting));
                TryRegisterLocale(localizationManager, "ko-KR", () => new LocaleKO(setting));
                TryRegisterLocale(localizationManager, "pl-PL", () => new LocalePL(setting));
                TryRegisterLocale(localizationManager, "pt-BR", () => new LocalePT_BR(setting));
                TryRegisterLocale(localizationManager, "pt-PT", () => new LocalePT_PT(setting));
                TryRegisterLocale(localizationManager, "zh-HANS", () => new LocaleZH_HANS(setting));
                TryRegisterLocale(localizationManager, "zh-HANT", () => new LocaleZH_HANT(setting));
                TryRegisterLocale(localizationManager, "th-TH", () => new LocaleTH(setting));
                TryRegisterLocale(localizationManager, "vi-VN", () => new LocaleVI(setting));
                TryRegisterLocale(localizationManager, "tr-TR", () => new LocaleTR(setting));
                TryRegisterLocale(localizationManager, "uk-UA", () => new LocaleUK(setting));
            }

            // Vanilla LoadSettings handles malformed setting fragments and missing files.
            // City colors are deserialized separately; settings only seed cities without HC data.
            AssetDatabase.global.LoadSettings(
                ModId,
                setting,
                new HoverColorsSettings(this));

            bool migrateDistrictAppearance = !setting.DistrictAppearanceInitialized;
            if (migrateDistrictAppearance)
            {
                setting.ParkDistrictBorderWidthScale = setting.DistrictBorderWidthScale;
                setting.ParkDistrictBorderOpacityOverride = setting.DistrictBorderOpacityOverride;
                setting.ParkDistrictFillOpacityOverride = setting.DistrictFillOpacityOverride;
                setting.DistrictScaleWithZoom = true;
                setting.ParkDistrictScaleWithZoom = true;
                setting.DistrictAppearanceInitialized = true;
            }

            setting.RegisterInOptionsUI();
            setting.RegisterKeyBindings();

            World world = World.DefaultGameObjectInjectionWorld;

            world.GetOrCreateSystemManaged<OutlineColorSystem>();
            updateSystem.UpdateAt<OutlineColorSystem>(
                SystemUpdatePhase.Rendering);

            world.GetOrCreateSystemManaged<GuidelineColorSystem>();
            updateSystem.UpdateAt<GuidelineColorSystem>(
                SystemUpdatePhase.Rendering);

            // Narrow post-processing spans cover only each vanilla producer's own curves.
            updateSystem.UpdateBefore<DistrictDrawingWidthSystem, AreaBorderRenderSystem>(
                SystemUpdatePhase.Rendering);
            updateSystem.UpdateAfter<DistrictDrawingWidthRestoreSystem, AreaBorderRenderSystem>(
                SystemUpdatePhase.Rendering);
            updateSystem.UpdateBefore<AreaBorderWidthCaptureSystem, AreaBorderRenderSystem>(
                SystemUpdatePhase.Rendering);
            updateSystem.UpdateAfter<AreaBorderWidthApplySystem, AreaBorderRenderSystem>(
                SystemUpdatePhase.Rendering);

            updateSystem.UpdateBefore<DashedGuidelineWidthCaptureSystem, GuideLinesSystem>(
                SystemUpdatePhase.Rendering);
            updateSystem.UpdateAfter<DashedGuidelineWidthApplySystem, GuideLinesSystem>(
                SystemUpdatePhase.Rendering);

            updateSystem.UpdateBefore<BuildingLotPreviewCaptureSystem, BuildingLotRenderSystem>(
                SystemUpdatePhase.Rendering);
            updateSystem.UpdateAfter<BuildingLotPreviewApplySystem, BuildingLotRenderSystem>(
                SystemUpdatePhase.Rendering);

            world.GetOrCreateSystemManaged<AreaToolOverlaySystem>();
            updateSystem.UpdateAt<AreaToolOverlaySystem>(
                SystemUpdatePhase.Rendering);

#if DEBUG
            if (NativeMarkerIntensityExperiment.Requested)
            {
                // Sample the current batch metadata only after vanilla commits its GPU upload.
                updateSystem.UpdateAfter<NativeMarkerIntensityExperiment, CompleteRenderingSystem>(SystemUpdatePhase.LateUpdate);
                CS2Shared.RiverMochi.LogUtils.Info("[NativeMarkerAB] Armed. Frame the dashes with markers hidden, then show them to start the fixed-camera comparison.");
            }
            else if (NativeMarkerDiagnosticSystem.Requested)
            {
                // Observe only vanilla marker rendering during the opt-in investigation.
                updateSystem.UpdateAfter<NativeMarkerDiagnosticSystem, BatchManagerSystem>(
                    SystemUpdatePhase.Rendering);
                CS2Shared.RiverMochi.LogUtils.Info("[NativeMarkers] Diagnostic armed. Three captures, ten seconds apart, begin after markers are visible in a city. The existing boost overlay is not registered for this diagnostic run.");
            }
            else
            {
                updateSystem.UpdateAfter<NativeMarkerIntensitySystem, CompleteRenderingSystem>(SystemUpdatePhase.LateUpdate);
            }

#else
            updateSystem.UpdateAfter<NativeMarkerIntensitySystem, CompleteRenderingSystem>(SystemUpdatePhase.LateUpdate);
#endif

            // Holds the city's saved "All" district colors. It must exist before the first load
            // so the game's serializer includes it.
            world.GetOrCreateSystemManaged<HCDistrictCityColors>();

            world.GetOrCreateSystemManaged<DistrictColorSystem>();
            // Publish the color and Updated signal just before vanilla consumes them.
            updateSystem.UpdateBefore<DistrictColorSystem, AreaBufferSystem>(
                SystemUpdatePhase.PreCulling);

            // Recolor the native label mesh before Rendering (and City Watchdog visibility).
            world.GetOrCreateSystemManaged<DistrictNameColorSystem>();
            updateSystem.UpdateAfter<DistrictNameColorSystem, AreaBufferSystem>(SystemUpdatePhase.PreCulling);
            world.GetOrCreateSystemManaged<DistrictNameVisibilitySystem>();
            updateSystem.UpdateAfter<DistrictNameVisibilitySystem, DistrictNameColorSystem>(SystemUpdatePhase.PreCulling);
            world.GetOrCreateSystemManaged<DistrictAreaColorSystem>();
            updateSystem.UpdateAfter<DistrictAreaColorSystem, DistrictNameColorSystem>(SystemUpdatePhase.PreCulling);
            world.GetOrCreateSystemManaged<DistrictOutlineWidthSystem>();
            updateSystem.UpdateAfter<DistrictOutlineWidthSystem, AreaBufferSystem>(SystemUpdatePhase.PreCulling);

#if DEBUG
            if (DistrictTriangleBufferProbeSystem.Requested)
            {
                world.GetOrCreateSystemManaged<DistrictTriangleBufferProbeSystem>();
                updateSystem.UpdateAfter<DistrictTriangleBufferProbeSystem, DistrictNameColorSystem>(SystemUpdatePhase.PreCulling);
                CS2Shared.RiverMochi.LogUtils.Info("[DistrictTriangles] Read-only native area buffer probe armed.");
            }

#endif

            // Apply changes immediately before the vanilla boundary mesh is generated.
            world.GetOrCreateSystemManaged<MapBoundaryColorSystem>();
            updateSystem.UpdateBefore<MapBoundaryColorSystem, CityBoundaryMeshSystem>(
                SystemUpdatePhase.PreCulling);

            // Keep this explicit: the UI bridge owns the J hotkey and bindings used by
            // Game/Editor/GTL/GTR/UMM, so create it during normal mod startup.
            world.GetOrCreateSystemManaged<HoverColorsUISystem>();
            updateSystem.UpdateAt<HoverColorsUISystem>(
                SystemUpdatePhase.UIUpdate);

            if (migrateDistrictAppearance) setting.ApplyAndSave();
        }

        // Isolate both source construction and registration for each Options language.
        private static void TryRegisterLocale(
            LocalizationManager localizationManager,
            string localeId,
            System.Func<Colossal.IDictionarySource> sourceFactory)
        {
            try
            {
                localizationManager.AddSource(localeId, sourceFactory());
            }
            catch (System.Exception ex)
            {
                LogUtils.Warn($"{ModTag} Options locale '{localeId}' registration failed: {ex.GetType().Name}: {ex.Message}", ex);
            }
        }

        public void OnDispose()
        {
            try { World.DefaultGameObjectInjectionWorld?.GetExistingSystemManaged<DistrictOutlineWidthSystem>()?.RestoreVanilla(); }
            catch (System.Exception ex) { CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictWidth] Teardown restoration failed: {ex.Message}"); }
            try { World.DefaultGameObjectInjectionWorld?.GetExistingSystemManaged<DistrictAreaColorSystem>()?.RestoreVanilla(); }
            catch (System.Exception ex) { CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictAreas] Teardown restoration failed: {ex.Message}"); }
            try { World.DefaultGameObjectInjectionWorld?.GetExistingSystemManaged<DistrictNameVisibilitySystem>()?.RestoreVanilla(); }
            catch (System.Exception ex) { CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictNames] Visibility restore failed: {ex.Message}"); }
            try { World.DefaultGameObjectInjectionWorld?.GetExistingSystemManaged<DistrictNameColorSystem>()?.RestoreVanilla(); }
            catch (System.Exception ex) { CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictNames] Teardown restoration failed: {ex}"); }
#if DEBUG
            try { World.DefaultGameObjectInjectionWorld?.GetExistingSystemManaged<NativeMarkerIntensityExperiment>()?.Restore(); }
            catch (System.Exception ex) { CS2Shared.RiverMochi.LogUtils.Warn($"[NativeMarkerAB] Teardown restoration failed: {ex}"); }
#endif
            try { World.DefaultGameObjectInjectionWorld?.GetExistingSystemManaged<NativeMarkerIntensitySystem>()?.Restore(); }
            catch (System.Exception ex) { CS2Shared.RiverMochi.LogUtils.Warn($"[NativeMarkers] Teardown restoration failed: {ex}"); }
            // Hand the original boundary prefab back when disabling in a live city.
            // The game world may already be disposed during application shutdown.
            try
            {
                World.DefaultGameObjectInjectionWorld?
                    .GetExistingSystemManaged<MapBoundaryColorSystem>()?.RestoreVanilla();
            }
            catch (System.Exception ex)
            {
                LogUtils.Warn(() => $"{ModTag} Could not restore map borders on shutdown: {ex.Message}");
            }

            try { World.DefaultGameObjectInjectionWorld?.GetExistingSystemManaged<HoverColorsUISystem>()?.FlushDistrictAreaSettings(); }
            catch (System.Exception ex) { CS2Shared.RiverMochi.LogUtils.Warn($"[DistrictArea] Settings flush failed: {ex.Message}"); }
            RoadEngineerBridge.Release();
            Settings?.UnregisterInOptionsUI();
            Settings = null;
        }
    }
}
