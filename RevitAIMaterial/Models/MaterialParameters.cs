using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using RevitAIMaterial.Models.Enums;

namespace RevitAIMaterial.Models
{
    public partial class MaterialParameters : ObservableObject
    {
        [ObservableProperty]
        private System.Windows.Media.Color _color = Colors.White;

        [ObservableProperty]
        private double _roughness = 0.5;

        [ObservableProperty]
        private double _metallic = 0.0;

        [ObservableProperty]
        private double _transparency = 0.0;

        [ObservableProperty]
        private double _normalStrength = 1.0;

        [ObservableProperty]
        private double _clearcoatStrength = 0.0;

        [ObservableProperty]
        private double _emissionStrength = 0.0;

        public MaterialType Type { get; set; }
        public string DisplayName { get; set; }
        public string Description { get; set; }

        public static MaterialParameters CreateMetalPreset(double roughness = 0.2)
        {
            return new MaterialParameters
            {
                Metallic = 1.0,
                Roughness = roughness,
                Transparency = 0.0,
                NormalStrength = 0.8,
                ClearcoatStrength = 0.0
            };
        }

        public static MaterialParameters CreateSteelPreset()
        {
            return new MaterialParameters
            {
                Metallic = 1.0,
                Roughness = 0.3,
                Transparency = 0.0,
                NormalStrength = 0.4
            };
        }

        public static MaterialParameters CreateAluminumPreset()
        {
            return new MaterialParameters
            {
                Metallic = 1.0,
                Roughness = 0.15,
                Transparency = 0.0,
                NormalStrength = 0.3
            };
        }

        public static MaterialParameters CreateGlassPreset(double transparency = 0.95)
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.05,
                Transparency = transparency,
                NormalStrength = 0.3,
                ClearcoatStrength = 1.0
            };
        }

        public static MaterialParameters CreateWoodPreset(double roughness = 0.7)
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = roughness,
                Transparency = 0.0,
                NormalStrength = 0.8,
                ClearcoatStrength = 0.2
            };
        }

        public static MaterialParameters CreateOakPreset()
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.65,
                Transparency = 0.0,
                NormalStrength = 0.9,
                ClearcoatStrength = 0.3
            };
        }

        public static MaterialParameters CreateMaplePreset()
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.55,
                Transparency = 0.0,
                NormalStrength = 0.7,
                ClearcoatStrength = 0.4
            };
        }

        public static MaterialParameters CreateStonePreset(double roughness = 0.8)
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = roughness,
                Transparency = 0.0,
                NormalStrength = 1.0
            };
        }

        public static MaterialParameters CreatePlasticPreset(double roughness = 0.3)
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = roughness,
                Transparency = 0.0,
                NormalStrength = 0.5,
                ClearcoatStrength = 0.7
            };
        }

        public static MaterialParameters CreateConcretePreset(double roughness = 0.7)
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = roughness,
                Transparency = 0.0,
                NormalStrength = 0.9
            };
        }

        public static MaterialParameters CreateClothPreset(double roughness = 0.6)
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = roughness,
                Transparency = 0.0,
                NormalStrength = 0.7
            };
        }

        public static MaterialParameters CreateLeatherPreset(double roughness = 0.5)
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = roughness,
                Transparency = 0.0,
                NormalStrength = 0.6
            };
        }

        public static MaterialParameters CreateEmissionPreset(double strength = 1.0)
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.3,
                Transparency = 0.0,
                EmissionStrength = strength
            };
        }

        public static MaterialParameters CreateWaterPreset(double transparency = 0.8)
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.1,
                Transparency = transparency,
                NormalStrength = 0.8
            };
        }

        public static MaterialParameters CreateGrassPreset(double roughness = 0.8)
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = roughness,
                Transparency = 0.0,
                NormalStrength = 1.0
            };
        }

        public static MaterialParameters CreatePatternPreset(double roughness = 0.5)
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = roughness,
                Transparency = 0.0,
                NormalStrength = 0.5
            };
        }

        public static MaterialParameters CreateMarblePreset()
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.2,
                Transparency = 0.1,
                NormalStrength = 0.7,
                ClearcoatStrength = 0.8
            };
        }

        public static MaterialParameters CreateGranitePreset()
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.6,
                Transparency = 0.0,
                NormalStrength = 1.0,
                ClearcoatStrength = 0.4
            };
        }

        public static MaterialParameters CreateCopperPreset()
        {
            return new MaterialParameters
            {
                Metallic = 1.0,
                Roughness = 0.25,
                Transparency = 0.0,
                NormalStrength = 0.4,
                EmissionStrength = 0.0
            };
        }

        public static MaterialParameters CreateBrassPreset()
        {
            return new MaterialParameters
            {
                Metallic = 1.0,
                Roughness = 0.2,
                Transparency = 0.0,
                NormalStrength = 0.35
            };
        }

        public static MaterialParameters CreateFrostedGlassPreset()
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.4,
                Transparency = 0.7,
                NormalStrength = 0.5,
                ClearcoatStrength = 0.3
            };
        }

        public static MaterialParameters CreateColoredGlassPreset()
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.05,
                Transparency = 0.8,
                NormalStrength = 0.2,
                ClearcoatStrength = 1.0
            };
        }

        public static MaterialParameters CreateSilkPreset()
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.3,
                Transparency = 0.0,
                NormalStrength = 0.4,
                ClearcoatStrength = 0.2
            };
        }

        public static MaterialParameters CreateWoolPreset()
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.9,
                Transparency = 0.0,
                NormalStrength = 1.0,
                ClearcoatStrength = 0.0
            };
        }

        public static MaterialParameters CreateMirrorPreset()
        {
            return new MaterialParameters
            {
                Metallic = 1.0,
                Roughness = 0.0,
                Transparency = 0.0,
                NormalStrength = 0.0,
                ClearcoatStrength = 1.0
            };
        }

        public static MaterialParameters CreateIcePreset()
        {
            return new MaterialParameters
            {
                Metallic = 0.0,
                Roughness = 0.2,
                Transparency = 0.9,
                NormalStrength = 0.6,
                ClearcoatStrength = 0.8
            };
        }

        public MaterialParameters Clone() => new()
        {
            Color = this.Color,
            Roughness = this.Roughness,
            Metallic = this.Metallic,
            Transparency = this.Transparency,
            NormalStrength = this.NormalStrength,
            ClearcoatStrength = this.ClearcoatStrength,
            EmissionStrength = this.EmissionStrength
        };
    }
} 