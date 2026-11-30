using System;
using UnityEngine;

namespace TrueLodToggler
{
    [Flags]
    public enum LodRefreshFlags
    {
        None = 0,
        Trees = 1,
        Props = 2,
        Buildings = 4,
        Networks = 8,
        Vehicles = 16,
        Shadows = 32,
        All = Trees | Props | Buildings | Networks | Vehicles | Shadows
    }

    public static class LodUpdater
    {
        private static LodRefreshFlags _pendingRefresh;
        private static float _refreshDelay;
        public static void UpdateTrees()
        {
            RefreshLevelOfDetail<TreeInfo>();
            var treeManager = TreeManager.instance;
            if (treeManager != null)
            {
                UpdateRenderGroups(treeManager.m_treeLayer);
            }
        }

        public static void UpdateProps()
        {
            RefreshLevelOfDetail<PropInfo>();
            UpdateRenderGroups(LayerMask.NameToLayer("Props"));
        }

        public static void UpdateBuildings()
        {
            RefreshLevelOfDetail<BuildingInfo>();
            RefreshLevelOfDetail<BuildingInfoSub>();
            UpdateRenderGroups(LayerMask.NameToLayer("Buildings"));
        }

        public static void UpdateNetworks()
        {
            RefreshLevelOfDetail<NetInfo>();
            UpdateRenderGroups(LayerMask.NameToLayer("Road"));
        }

        public static void UpdateVehicles() {
            RefreshLevelOfDetail<VehicleInfo>();
        }

        public static void QueueRefresh(LodRefreshFlags refresh)
        {
            _pendingRefresh |= refresh;
            _refreshDelay = 0.35f;
        }

        public static void ProcessQueuedRefresh(float elapsedTime)
        {
            if (_pendingRefresh == LodRefreshFlags.None)
            {
                return;
            }

            _refreshDelay -= elapsedTime;
            if (_refreshDelay > 0f)
            {
                return;
            }

            var refresh = _pendingRefresh;
            _pendingRefresh = LodRefreshFlags.None;
            Configuration<TrueLodTogglerConfiguration>.Save();
            ApplyRefresh(refresh);
        }

        public static void UpdateAll()
        {
            if (_pendingRefresh != LodRefreshFlags.None)
            {
                Configuration<TrueLodTogglerConfiguration>.Save();
            }

            _pendingRefresh = LodRefreshFlags.None;
            ApplyRefresh(LodRefreshFlags.All);
        }

        private static void ApplyRefresh(LodRefreshFlags refresh)
        {
            if ((refresh & LodRefreshFlags.Trees) != 0) UpdateTrees();
            if ((refresh & LodRefreshFlags.Props) != 0) UpdateProps();
            if ((refresh & LodRefreshFlags.Buildings) != 0) UpdateBuildings();
            if ((refresh & LodRefreshFlags.Networks) != 0) UpdateNetworks();
            if ((refresh & LodRefreshFlags.Vehicles) != 0) UpdateVehicles();
            if ((refresh & LodRefreshFlags.Shadows) != 0) UpdateShadowDistance();
        }

        private static void RefreshLevelOfDetail<T>() where T : PrefabInfo
        {
            var prefabCount = (uint)PrefabCollection<T>.LoadedCount();
            for (var i = 0u; i < prefabCount; i++)
            {
                var prefab = PrefabCollection<T>.GetLoaded(i);
                prefab?.RefreshLevelOfDetail();
            }

            if (ToolsModifierControl.toolController != null && ToolsModifierControl.toolController.m_editPrefabInfo is T)
            {
                ToolsModifierControl.toolController.m_editPrefabInfo.RefreshLevelOfDetail();
            }
        }

        private static void UpdateRenderGroups(int layerIndex)
        {
            var renderManager = RenderManager.instance;
            if (layerIndex < 0 || renderManager == null)
            {
                return;
            }

            foreach (var renderGroup in renderManager.m_groups)
            {
                if (renderGroup == null)
                {
                    continue;
                }

                renderGroup.SetLayerDataDirty(layerIndex);
                renderGroup.UpdateMeshData();
            }
        }

        public static void UpdateShadowDistance() {
            var config = TrueLodTogglerMod.ActiveConfig;
            if (config == null)
            {
                return;
            }

            var cameraController = UnityEngine.Object.FindObjectOfType<CameraController>();
            if (cameraController != null) {
                cameraController.m_maxShadowDistance = config.EffectiveShadowDistance;
            }
        }
    }
}
