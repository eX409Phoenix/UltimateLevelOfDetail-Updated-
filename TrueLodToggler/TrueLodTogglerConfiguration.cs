namespace TrueLodToggler
{
    [ConfigurationPath("ULOD_Updated.xml")]
    public class TrueLodTogglerConfiguration
    {
        public float TreeLodDistance { get; set; } = 750f;
        public float PropLodDistance { get; set; } = 1000f;
        public float DecalPropFadeDistance { get; set; } = 1000f;
        public float BuildingLodDistance { get; set; } = 1000f;
        public float NetworkLodDistance { get; set; } = 1000f;
        public float VehicleLodDistance { get; set; } = 400f;
        public float VehicleRenderDistance { get; set; } = 2000f;
        public float ShadowDistance { get; set; } = 10000f;

        public float TreeLodMultiplier { get; set; } = 100f;
        public float PropLodMultiplier { get; set; } = 100f;
        public float DecalPropFadeMultiplier { get; set; } = 100f;
        public float BuildingLodMultiplier { get; set; } = 100f;
        public float NetworkLodMultiplier { get; set; } = 100f;
        public float VehicleLodMultiplier { get; set; } = 100f;
        public float VehicleRenderMultiplier { get; set; } = 100f;
        public float ShadowMultiplier { get; set; } = 100f;

        public bool VanillaModeOnStartup { get; set; } = false;
        public bool FreeCameraButtonDisplay { get; set; } = true;
        public bool TransparencyLodsFix { get; set; } = false;
        public float BuildingTransparencyFallbackDistance { get; set; } = 1000f;
        public float BuildingTransparencyMinimumDistance { get; set; } = 100f;
        public float BuildingTransparencyLodTransitionMultiplier { get; set; } = 25f;
        public float PropTransparencyFallbackDistance { get; set; } = 1000f;
        public float PropTransparencyMinimumDistance { get; set; } = 100f;
        public float PropTransparencyDistanceMultiplier { get; set; } = 100f;
        public float PropTransparencyLodTransitionMultiplier { get; set; } = 25f;
        public string Language { get; set; } = "English";

        public float EffectiveTreeLodDistance { get { return TreeLodDistance * TreeLodMultiplier / 100f; } }
        public float EffectivePropLodDistance { get { return PropLodDistance * PropLodMultiplier / 100f; } }
        public float EffectiveDecalPropFadeDistance { get { return DecalPropFadeDistance * DecalPropFadeMultiplier / 100f; } }
        public float EffectiveBuildingLodDistance { get { return BuildingLodDistance * BuildingLodMultiplier / 100f; } }
        public float EffectiveNetworkLodDistance { get { return NetworkLodDistance * NetworkLodMultiplier / 100f; } }
        public float EffectiveVehicleLodDistance { get { return VehicleLodDistance * VehicleLodMultiplier / 100f; } }
        public float EffectiveVehicleRenderDistance { get { return VehicleRenderDistance * VehicleRenderMultiplier / 100f; } }
        public float EffectiveShadowDistance { get { return ShadowDistance * ShadowMultiplier / 100f; } }

        public static TrueLodTogglerConfiguration MaxConfig = new TrueLodTogglerConfiguration
        {
            TreeLodDistance = 100000f,
            PropLodDistance = 100000f,
            DecalPropFadeDistance = 100000f,
            BuildingLodDistance = 100000f,
            NetworkLodDistance = 100000f,
            VehicleLodDistance = 100000f,
            VehicleRenderDistance = 100000f,
            ShadowDistance = 100000f
        };

        public static TrueLodTogglerConfiguration LodConfig = new TrueLodTogglerConfiguration
        {
            TreeLodDistance = 0f,
            PropLodDistance = 0f,
            DecalPropFadeDistance = 0f,
            BuildingLodDistance = 0f,
            NetworkLodDistance = 0f,
            VehicleLodDistance = 0f,
            VehicleRenderDistance = 2000f,
            ShadowDistance = 0f
        };

        public static TrueLodTogglerConfiguration VanillaConfig = new TrueLodTogglerConfiguration
        {
            TreeLodDistance = 425f,
            PropLodDistance = 1000f,
            DecalPropFadeDistance = 1000f,
            BuildingLodDistance = 1000f,
            NetworkLodDistance = 1000f,
            VehicleLodDistance = 400f,
            VehicleRenderDistance = 2000f,
            ShadowDistance = 4000f
        };
    }
}