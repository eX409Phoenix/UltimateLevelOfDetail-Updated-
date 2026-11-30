using System;
using System.Reflection;
using ColossalFramework.UI;
using HarmonyLib;
using ICities;
using UnityEngine;

namespace TrueLodToggler
{
    public enum LodTogglerMode
    {
        Normal,
        Max,
        Lod,
        Vanilla
    }

    public class TrueLodTogglerMod : IUserMod
    {
        public string Name => "Ultimate Level Of Detail (Updated)";
        public string Description => "Maintained by eX_409Phoenix; original mod by boformer. Configure LOD distances for trees, props, buildings, networks and vehicles. Requires Harmony 2.";

        private const string HarmonyId = "com.ex409phoenix.ulod";
        private Harmony _harmony;

        public static TrueLodTogglerConfiguration ActiveConfig
        {
            get
            {
                if (Mode == LodTogglerMode.Max)
                {
                    return TrueLodTogglerConfiguration.MaxConfig;
                }
                else if (Mode == LodTogglerMode.Lod)
                {
                    return TrueLodTogglerConfiguration.LodConfig;
                }
                else if (Mode == LodTogglerMode.Vanilla)
                {
                    return TrueLodTogglerConfiguration.VanillaConfig;
                }
                else
                {
                    return Config;
                }
            }
        }

        public static TrueLodTogglerConfiguration Config;

        public static LodTogglerMode Mode = LodTogglerMode.Normal;

        public void OnEnabled()
        {
            if (_harmony != null) return;

            Config = Configuration<TrueLodTogglerConfiguration>.Load();
            _harmony = new Harmony(HarmonyId);
            _harmony.PatchAll(GetType().Assembly);
        }

        public void OnDisabled()
        {
            LodUpdater.ProcessQueuedRefresh(1f);
            if (_harmony != null)
            {
                _harmony.UnpatchAll(HarmonyId);
                _harmony = null;
            }

            Config = null;
        }

        public void OnSettingsUI(UIHelperBase helper) => TrueLodTogglerSettings.OnSettingsUI(helper);

        public static bool HasOtherLodTogglerLoaded()
        {
            var currentAssembly = typeof(TrueLodTogglerMod).Assembly;
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly == currentAssembly)
                {
                    continue;
                }

                var name = assembly.GetName().Name;
                if (name.IndexOf("lod", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    name.IndexOf("toggler", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return true;
                }
            }

            return false;
        }

        public static bool IsAdaptivePropVisibilityDistanceLoaded()
        {
            return Type.GetType("AdaptivePropVisibilityDistance.Detours.PropInfoDetour, AdaptivePropVisibilityDistance") != null;
        }

        public static void UpdateFreeCameraButton()
        {
            if (Config == null)
            {
                return;
            }

            var freeCamera = GameObject.Find("Freecamera");
            if (freeCamera == null)
            {
                return;
            }

            var freeCameraButton = freeCamera.GetComponent<UIButton>();
            if (freeCameraButton != null)
            {
                if (!Config.FreeCameraButtonDisplay)
                {
                    freeCameraButton.color = new Color32(255, 255, 255, 255);
                    if (freeCameraButton.tooltip != null && freeCameraButton.tooltip.Contains("ULOD"))
                    {
                        freeCameraButton.tooltip = null;
                    }
                }
                else if (Mode == LodTogglerMode.Max)
                {
                    freeCameraButton.color = new Color32(255, 128, 128, 255);
                    freeCameraButton.tooltip = "ULOD Screenshot \nCTRL + [.] to leave";
                }
                else if (Mode == LodTogglerMode.Lod)
                {
                    freeCameraButton.color = new Color32(128, 128, 255, 255);
                    freeCameraButton.tooltip = "ULOD LOD\nCTRL + [.] to leave";
                }
                else if (Mode == LodTogglerMode.Vanilla)
                {
                    freeCameraButton.color = new Color32(255, 255, 128, 255);
                    freeCameraButton.tooltip = "ULOD Vanilla\nCTRL + [.] to leave";
                }
                else
                {
                    freeCameraButton.color = new Color32(255, 255, 255, 255);
                    freeCameraButton.tooltip = "Default ULOD\n" +
                                               "CTRL + [.] for Screenshot Mode\n" +
                                               "CTRL + SHIFT + [.] for Vanilla Mode\n" +
                                               "CTRL + ALT + [.] for LOD Mode";
                }
            }
        }
    }

    internal static class TransparencyLodFix
    {
        private const string RotorsShaderName = "Custom/Vehicles/Vehicle/Rotors";
        private const float MaximumRenderDistance = 100000f;

        public static bool IsActive(Material material)
        {
            return TrueLodTogglerMod.Config != null &&
                   TrueLodTogglerMod.Config.TransparencyLodsFix &&
                   material != null &&
                   material.shader != null &&
                   material.shader.name == RotorsShaderName;
        }

        public static bool TryApply(PropInfo prefab)
        {
            var config = TrueLodTogglerMod.Config;
            if (!IsActive(prefab.m_material) || config == null)
            {
                return false;
            }

            var distance = CalculateVisibilityDistance(
                prefab.m_generatedInfo.m_triangleArea,
                config.PropTransparencyFallbackDistance,
                config.PropTransparencyMinimumDistance,
                config.PropTransparencyDistanceMultiplier);
            prefab.m_maxRenderDistance = distance;

            if (IsDecalOrMarker(prefab))
            {
                prefab.m_lodRenderDistance = 0f;
            }
            else if (prefab.m_lodMesh == null)
            {
                prefab.m_lodRenderDistance = distance;
            }
            else
            {
                prefab.m_lodRenderDistance = distance * config.PropTransparencyLodTransitionMultiplier / 100f;
            }

            if (prefab.m_effects != null)
            {
                for (var index = 0; index < prefab.m_effects.Length; index++)
                {
                    if (prefab.m_effects[index].m_effect != null)
                    {
                        prefab.m_maxRenderDistance = Mathf.Max(prefab.m_maxRenderDistance, prefab.m_effects[index].m_effect.RenderDistance());
                    }
                }

                prefab.m_maxRenderDistance = Mathf.Min(MaximumRenderDistance, prefab.m_maxRenderDistance);
            }

            return true;
        }

        public static bool TryApply(BuildingInfo prefab)
        {
            if (!IsActive(prefab.m_material))
            {
                return false;
            }

            var distance = GetBuildingVisibilityDistance(prefab);
            prefab.m_lodMissing = true;
            prefab.m_minLodDistance = distance;
            prefab.m_maxLodDistance = distance;
            return true;
        }

        public static bool TryApply(BuildingInfoSub prefab)
        {
            if (!IsActive(prefab.m_material))
            {
                return false;
            }

            var config = TrueLodTogglerMod.Config;
            var distance = CalculateVisibilityDistance(
                prefab.m_generatedInfo.m_triangleArea,
                config.BuildingTransparencyFallbackDistance,
                config.BuildingTransparencyMinimumDistance,
                config.BuildingTransparencyLodTransitionMultiplier);
            prefab.m_hasLodData = false;
            prefab.m_minLodDistance = distance;
            prefab.m_maxLodDistance = distance;
            return true;
        }

        public static float GetBuildingVisibilityDistance(BuildingInfo prefab)
        {
            var config = TrueLodTogglerMod.Config;
            return CalculateVisibilityDistance(
                prefab.m_generatedInfo.m_triangleArea,
                config.BuildingTransparencyFallbackDistance,
                config.BuildingTransparencyMinimumDistance,
                config.BuildingTransparencyLodTransitionMultiplier);
        }

        private static bool IsDecalOrMarker(PropInfo prefab)
        {
            return prefab.m_isDecal || prefab.m_isMarker;
        }

        private static float CalculateVisibilityDistance(float triangleArea, float fallbackDistance, float minimumDistance, float distanceMultiplier)
        {
            if (triangleArea <= 0f || float.IsNaN(triangleArea) || float.IsInfinity(triangleArea))
            {
                return Mathf.Clamp(fallbackDistance, 1f, MaximumRenderDistance);
            }

            var scaledSize = Mathf.Sqrt(triangleArea) * RenderManager.LevelOfDetailFactor * distanceMultiplier / 100f;
            var calculatedDistance = Mathf.Min(MaximumRenderDistance, scaledSize + minimumDistance);
            return Mathf.Max(fallbackDistance, calculatedDistance);
        }
    }

    public class Loading : LoadingExtensionBase
    {
        public override void OnCreated(ILoading loading)
        {
            if (TrueLodTogglerMod.Config == null)
            {
                TrueLodTogglerMod.Config = Configuration<TrueLodTogglerConfiguration>.Load();
            }

            if (TrueLodTogglerMod.Config.VanillaModeOnStartup)
            {
                TrueLodTogglerMod.Mode = LodTogglerMode.Vanilla;
            }

            if (TrueLodTogglerMod.HasOtherLodTogglerLoaded())
            {
                Debug.LogWarning("ULOD detected another LOD Toggler mod. Disable one mod to avoid competing LOD changes.");
            }

            if (TrueLodTogglerMod.IsAdaptivePropVisibilityDistanceLoaded())
            {
                Debug.LogWarning("ULOD detected Adaptive Prop Visibility Distance. Compatibility patches are active; avoid configuring overlapping prop distances in both mods.");
            }
        }

        public override void OnLevelLoaded(LoadMode mode)
        {
            base.OnLevelLoaded(mode);
            TrueLodTogglerMod.UpdateFreeCameraButton();
            LodUpdater.UpdateAll();
        }
    }

    public class KeyInputThreading : ThreadingExtensionBase
    {
        private bool _processed = false;

        public override void OnUpdate(float realTimeDelta, float simulationTimeDelta)
        {
            LodUpdater.ProcessQueuedRefresh(realTimeDelta);
            var control = (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl));
            if (control && Input.GetKey(KeyCode.Period))
            {
                if (_processed) return;

                if (TrueLodTogglerMod.Mode != LodTogglerMode.Normal)
                {
                    TrueLodTogglerMod.Mode = LodTogglerMode.Normal;
                }
                else if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
                {
                    TrueLodTogglerMod.Mode = LodTogglerMode.Lod;
                }
                else if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
                {
                    TrueLodTogglerMod.Mode = LodTogglerMode.Vanilla;
                }
                else
                {
                    TrueLodTogglerMod.Mode = LodTogglerMode.Max;
                }

                LodUpdater.UpdateAll();

                TrueLodTogglerMod.UpdateFreeCameraButton();

                _processed = true;
            }
            else
            {
                // not both keys pressed: Reset processed state
                _processed = false;
            }
        }
    }


    #region Trees
    [HarmonyPatch(typeof(TreeManager), "PopulateGroupData")]
    public static class TreeManagerPopulateGroupDataPatch
    {
        public static void Postfix(int layer, ref float maxInstanceDistance)
        {
            if (layer == TreeManager.instance.m_treeLayer)
            {
                maxInstanceDistance = Mathf.Max(maxInstanceDistance, TrueLodTogglerMod.ActiveConfig.EffectiveTreeLodDistance);
            }
        }
    }

    // Unlimited Trees
    [HarmonyPatch]
    public static class LimitTreeManagerPopulateGroupDataPatch {
        public static bool Prepare() {
            try {
                return TargetMethod() != null;
            } catch {
                return false;
            }
        }

        public static MethodBase TargetMethod() => Type.GetType("TreeUnlimiter.Detours.LimitTreeManager, TreeUnlimiter")
            ?.GetMethod("PopulateGroupData", BindingFlags.NonPublic | BindingFlags.Static);

        public static void Postfix(int layer, ref float maxInstanceDistance) {
            if (layer == TreeManager.instance.m_treeLayer) {
                maxInstanceDistance = Mathf.Max(maxInstanceDistance, TrueLodTogglerMod.ActiveConfig.EffectiveTreeLodDistance);
            }
        }
    }


    [HarmonyPatch(typeof(TreeInfo), "RefreshLevelOfDetail")]
    public static class TreeInfoRefreshLevelOfDetailPatch
    {
        public static void Postfix(TreeInfo __instance)
        {
            __instance.m_lodRenderDistance = TrueLodTogglerMod.ActiveConfig.EffectiveTreeLodDistance;
        }
    }

    [HarmonyPatch]
    public static class ApvTreeInfoDetourPatch
    {
        public static bool Prepare()
        {
            try
            {
                return TargetMethod() != null;
            }
            catch
            {
                return false;
            }
        }

        public static MethodBase TargetMethod() => Type.GetType("AdaptivePropVisibilityDistance.Detours.TreeInfoDetour, AdaptivePropVisibilityDistance")
            ?.GetMethod("RefreshLevelOfDetail");

        public static void Postfix(TreeInfo __instance)
        {
            var lodTogglerFactor = TrueLodTogglerMod.ActiveConfig.EffectiveTreeLodDistance / 425f;
            __instance.m_lodRenderDistance *= lodTogglerFactor;
        }
    }
    #endregion

    #region Props
    [HarmonyPatch(typeof(PropInfo), "RefreshLevelOfDetail")]
    public static class PropInfoRefreshLevelOfDetailPatch
    {
        public static bool Prefix(PropInfo __instance)
        {
            return !TransparencyLodFix.TryApply(__instance);
        }

        public static void Postfix(PropInfo __instance)
        {
            if (TransparencyLodFix.IsActive(__instance.m_material))
            {
                return;
            }

            if (__instance.m_material != null && __instance.m_material.shader.name == "Custom/Props/Decal/Blend")
            {
                // Decals
                var renderDistance = TrueLodTogglerMod.ActiveConfig.EffectiveDecalPropFadeDistance;

                __instance.m_lodRenderDistance = renderDistance;
                __instance.m_maxRenderDistance = renderDistance;

                var fadeDistance = Mathf.Max(renderDistance, 0.01f);
                var fadeDistanceFactor = 2.6f / (fadeDistance * fadeDistance);
                __instance.m_material.SetFloat("_FadeDistanceFactor", fadeDistanceFactor);
            }
            else
            {
                // Normal props
                var lodTogglerFactor = TrueLodTogglerMod.ActiveConfig.EffectivePropLodDistance / 1000f;
                __instance.m_lodRenderDistance *= lodTogglerFactor;
                __instance.m_maxRenderDistance *= lodTogglerFactor;
            }
        }
    }

    [HarmonyPatch]
    public static class ApvPropInfoDetourPatch
    {
        public static bool Prepare()
        {
            try
            {
                return TargetMethod() != null;
            }
            catch
            {
                return false;
            }
        }

        public static MethodBase TargetMethod() => Type.GetType("AdaptivePropVisibilityDistance.Detours.PropInfoDetour, AdaptivePropVisibilityDistance")
            ?.GetMethod("RefreshLevelOfDetail");

        public static bool Prefix(PropInfo __instance)
        {
            return !TransparencyLodFix.TryApply(__instance);
        }

        public static void Postfix(PropInfo __instance)
        {
            if (TransparencyLodFix.IsActive(__instance.m_material))
            {
                return;
            }

            if (__instance.m_material != null && __instance.m_material.shader.name == "Custom/Props/Decal/Blend")
            {
                // Decals
                var renderDistance = TrueLodTogglerMod.ActiveConfig.EffectiveDecalPropFadeDistance;

                __instance.m_lodRenderDistance = renderDistance;
                __instance.m_maxRenderDistance = renderDistance;

                var fadeDistance = Mathf.Max(renderDistance, 0.01f);
                var fadeDistanceFactor = 2.6f / (fadeDistance * fadeDistance);
                __instance.m_material.SetFloat("_FadeDistanceFactor", fadeDistanceFactor);
            }
            else
            {
                // Normal props
                var lodTogglerFactor = TrueLodTogglerMod.ActiveConfig.EffectivePropLodDistance / 1000f;
                __instance.m_lodRenderDistance *= lodTogglerFactor;
                __instance.m_maxRenderDistance *= lodTogglerFactor;
            }

        }
    }
    #endregion

    #region Buildings
    [HarmonyPatch(typeof(BuildingAI), "PopulateGroupData")]
    public static class BuildingAiPopulateGroupDataPatch
    {
        public static void Postfix(BuildingAI __instance, int layer, ref float maxInstanceDistance)
        {
            if (__instance.m_info.m_prefabDataLayer == layer)
            {
                maxInstanceDistance = Mathf.Max(maxInstanceDistance, TrueLodTogglerMod.ActiveConfig.EffectiveBuildingLodDistance);
                if (TransparencyLodFix.IsActive(__instance.m_info.m_material))
                {
                    maxInstanceDistance = Mathf.Max(maxInstanceDistance, TransparencyLodFix.GetBuildingVisibilityDistance(__instance.m_info));
                }
            }
        }
    }

    [HarmonyPatch(typeof(BuildingInfo), "RefreshLevelOfDetail", new Type[] {})]
    public static class BuildingInfoRefreshLevelOfDetailPatch
    {
        public static bool Prefix(BuildingInfo __instance)
        {
            return !TransparencyLodFix.TryApply(__instance);
        }

        public static void Postfix(BuildingInfo __instance)
        {
            if (TransparencyLodFix.IsActive(__instance.m_material))
            {
                return;
            }

            if (__instance.m_lodMesh != null)
            {
                var lodTogglerFactor = TrueLodTogglerMod.ActiveConfig.EffectiveBuildingLodDistance / 1000f;
                __instance.m_minLodDistance *= lodTogglerFactor;
                __instance.m_maxLodDistance *= lodTogglerFactor;
            }
        }
    }

    [HarmonyPatch(typeof(BuildingInfoSub), "RefreshLevelOfDetail", new Type[] { })]
    public static class BuildingInfoSubRefreshLevelOfDetailPatch
    {
        public static bool Prefix(BuildingInfoSub __instance)
        {
            return !TransparencyLodFix.TryApply(__instance);
        }

        public static void Postfix(BuildingInfoSub __instance)
        {
            if (TransparencyLodFix.IsActive(__instance.m_material))
            {
                return;
            }

            if (__instance.m_lodMesh != null)
            {
                var lodTogglerFactor = TrueLodTogglerMod.ActiveConfig.EffectiveBuildingLodDistance / 1000f;
                __instance.m_minLodDistance *= lodTogglerFactor;
                __instance.m_maxLodDistance *= lodTogglerFactor;
            }
        }
    }
    #endregion

    #region Networks
    [HarmonyPatch(typeof(NetManager), "PopulateGroupData")]
    public static class NetManagerPopulateGroupDataPatch
    {
        public static void Postfix(int layer, ref float maxInstanceDistance)
        {
            if (layer == LayerMask.NameToLayer("Road"))
            {
                maxInstanceDistance = Mathf.Max(maxInstanceDistance, TrueLodTogglerMod.ActiveConfig.EffectiveNetworkLodDistance);
            }
        }
    }

    [HarmonyPatch(typeof(NetInfo), "RefreshLevelOfDetail")]
    public static class NetInfoRefreshLevelOfDetailPatch
    {
        public static void Postfix(NetInfo __instance)
        {
            var lodTogglerFactor = TrueLodTogglerMod.ActiveConfig.EffectiveNetworkLodDistance / 1000f;
            if (__instance.m_segments != null)
            {
                for (int i = 0; i < __instance.m_segments.Length; i++)
                {
                    if (__instance.m_segments[i].m_lodMesh != null)
                    {
                        __instance.m_segments[i].m_lodRenderDistance *= lodTogglerFactor;
                    }
                }
            }
            if (__instance.m_nodes != null)
            {
                for (int j = 0; j < __instance.m_nodes.Length; j++)
                {
                    if (__instance.m_nodes[j].m_lodMesh != null)
                    {
                        __instance.m_nodes[j].m_lodRenderDistance *= lodTogglerFactor;
                    }
                }
            }
            __instance.m_maxPropDistance *= lodTogglerFactor;
        }
    }
    #endregion
    
    #region Vehicles
    [HarmonyPatch(typeof(VehicleInfo), "RefreshLevelOfDetail", new Type[0])]
    public static class VehicleInfoRefreshLevelOfDetailPatch {
        public static void Postfix(VehicleInfo __instance) {
            __instance.m_lodRenderDistance *= (TrueLodTogglerMod.ActiveConfig.EffectiveVehicleLodDistance / 400f);
            __instance.m_maxRenderDistance *= (TrueLodTogglerMod.ActiveConfig.EffectiveVehicleRenderDistance / 2000f);
        }
    }

    [HarmonyPatch(typeof(VehicleInfoSub), "RefreshLevelOfDetail", new Type[0])]
    public static class VehicleInfoSubRefreshLevelOfDetailPatch {
        public static void Postfix(VehicleInfoSub __instance) {
            __instance.m_lodRenderDistance *= (TrueLodTogglerMod.ActiveConfig.EffectiveVehicleLodDistance / 400f);
            __instance.m_maxRenderDistance *= (TrueLodTogglerMod.ActiveConfig.EffectiveVehicleRenderDistance / 2000f);
        }
    }
    #endregion
}
