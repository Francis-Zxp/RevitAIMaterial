using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using RevitAIMaterial.Models;
using RevitAIMaterial.Services.Interfaces;

namespace RevitAIMaterial.Services
{
    public class MaterialCategoryService : IMaterialCategoryService
    {
        private readonly List<MaterialCategory> _categories;

        public MaterialCategoryService()
        {
            _categories = new List<MaterialCategory>();
            InitializeCategories();
        }

        private void InitializeCategories()
        {
            // 混凝土类别
            var concrete = new MaterialCategory("Concrete", "콘크리트", MaterialParameters.CreateConcretePreset());
            concrete.SubCategories.Add(new MaterialCategory("Normal Concrete", "일반 콘크리트", 
                new MaterialParameters 
                {
                    Metallic = 0.0,
                    Roughness = 0.7,
                    Transparency = 0.0,
                    NormalStrength = 0.9,
                    ClearcoatStrength = 0.1
                }));
            concrete.SubCategories.Add(new MaterialCategory("Exposed Aggregate", "노출 콘크리트", 
                new MaterialParameters 
                {
                    Metallic = 0.0,
                    Roughness = 0.85,
                    Transparency = 0.0,
                    NormalStrength = 1.0,
                    ClearcoatStrength = 0.0
                }));
            _categories.Add(concrete);

            // 布料类别
            var cloth = new MaterialCategory("Cloth", "천", MaterialParameters.CreateClothPreset());
            cloth.SubCategories.Add(new MaterialCategory("Cotton", "면", 
                new MaterialParameters 
                {
                    Metallic = 0.0,
                    Roughness = 0.8,
                    Transparency = 0.0,
                    NormalStrength = 0.7,
                    ClearcoatStrength = 0.0
                }));
            cloth.SubCategories.Add(new MaterialCategory("Silk", "소", MaterialParameters.CreateSilkPreset()));
            cloth.SubCategories.Add(new MaterialCategory("Wool", "양털", MaterialParameters.CreateWoolPreset()));
            _categories.Add(cloth);

            // ... 其他类别的初始化代码 ...
        }

        public IEnumerable<MaterialCategory> GetAllCategories()
        {
            return _categories;
        }

        public MaterialCategory GetCategoryByName(string name)
        {
            return _categories.Find(c => c.Name == name || c.KoreanName == name);
        }

        public ObservableCollection<MaterialCategory> GetMaterialCategories()
        {
            var categories = new ObservableCollection<MaterialCategory>();

            // 木质材料
            var wood = new MaterialCategory("木质", "Wood", MaterialParameters.CreateWoodPreset());
            wood.SubCategories.Add(new MaterialCategory("橡木", "Oak", MaterialParameters.CreateWoodPreset(0.7)));
            wood.SubCategories.Add(new MaterialCategory("枫木", "Maple", MaterialParameters.CreateWoodPreset(0.6)));
            wood.SubCategories.Add(new MaterialCategory("胡桃木", "Walnut", MaterialParameters.CreateWoodPreset(0.65)));
            wood.SubCategories.Add(new MaterialCategory("松木", "Pine", MaterialParameters.CreateWoodPreset(0.55)));
            wood.SubCategories.Add(new MaterialCategory("杉木", "Cedar", MaterialParameters.CreateWoodPreset(0.5)));
            categories.Add(wood);

            // 石材
            var stone = new MaterialCategory("石材", "Stone", MaterialParameters.CreateStonePreset());
            stone.SubCategories.Add(new MaterialCategory("大理石", "Marble", MaterialParameters.CreateStonePreset(0.3)));
            stone.SubCategories.Add(new MaterialCategory("花岗岩", "Granite", MaterialParameters.CreateStonePreset(0.6)));
            stone.SubCategories.Add(new MaterialCategory("石灰石", "Limestone", MaterialParameters.CreateStonePreset(0.7)));
            stone.SubCategories.Add(new MaterialCategory("砂岩", "Sandstone", MaterialParameters.CreateStonePreset(0.8)));
            stone.SubCategories.Add(new MaterialCategory("板岩", "Slate", MaterialParameters.CreateStonePreset(0.5)));
            categories.Add(stone);

            // 金属
            var metal = new MaterialCategory("金属", "Metals", MaterialParameters.CreateMetalPreset());
            metal.SubCategories.Add(new MaterialCategory("钢", "Steel", MaterialParameters.CreateMetalPreset(0.3)));
            metal.SubCategories.Add(new MaterialCategory("铝", "Aluminum", MaterialParameters.CreateMetalPreset(0.2)));
            metal.SubCategories.Add(new MaterialCategory("铜", "Copper", MaterialParameters.CreateMetalPreset(0.4)));
            metal.SubCategories.Add(new MaterialCategory("黄铜", "Brass", MaterialParameters.CreateMetalPreset(0.3)));
            metal.SubCategories.Add(new MaterialCategory("不锈钢", "Stainless Steel", MaterialParameters.CreateMetalPreset(0.1)));
            categories.Add(metal);

            // 玻璃
            var glass = new MaterialCategory("玻璃", "Glass", MaterialParameters.CreateGlassPreset());
            glass.SubCategories.Add(new MaterialCategory("透明玻璃", "Clear Glass", MaterialParameters.CreateGlassPreset(0.1)));
            glass.SubCategories.Add(new MaterialCategory("磨砂玻璃", "Frosted Glass", MaterialParameters.CreateGlassPreset(0.5)));
            glass.SubCategories.Add(new MaterialCategory("彩色玻璃", "Colored Glass", MaterialParameters.CreateGlassPreset(0.2)));
            glass.SubCategories.Add(new MaterialCategory("镀膜玻璃", "Coated Glass", MaterialParameters.CreateGlassPreset(0.3)));
            categories.Add(glass);

            // 继续添加其他类别...
            AddOtherCategories(categories);

            return categories;
        }

        private void AddOtherCategories(ObservableCollection<MaterialCategory> categories)
        {
            // 混凝土
            var concrete = new MaterialCategory("混凝土", "Concrete", MaterialParameters.CreateConcretePreset());
            concrete.SubCategories.Add(new MaterialCategory("普通混凝土", "Normal Concrete", MaterialParameters.CreateConcretePreset(0.7)));
            concrete.SubCategories.Add(new MaterialCategory("曝光混凝土", "Exposed Aggregate Concrete", MaterialParameters.CreateConcretePreset(0.8)));
            categories.Add(concrete);

            // 布料
            var cloth = new MaterialCategory("布料", "Cloth", MaterialParameters.CreateClothPreset());
            cloth.SubCategories.Add(new MaterialCategory("棉布", "Cotton", MaterialParameters.CreateClothPreset(0.6)));
            cloth.SubCategories.Add(new MaterialCategory("麻布", "Linen", MaterialParameters.CreateClothPreset(0.7)));
            cloth.SubCategories.Add(new MaterialCategory("丝绸", "Silk", MaterialParameters.CreateClothPreset(0.3)));
            cloth.SubCategories.Add(new MaterialCategory("羊毛", "Wool", MaterialParameters.CreateClothPreset(0.8)));
            categories.Add(cloth);

            // 塑料
            var plastic = new MaterialCategory("塑料", "Plastic", MaterialParameters.CreatePlasticPreset());
            plastic.SubCategories.Add(new MaterialCategory("光滑塑料", "Smooth Plastic", MaterialParameters.CreatePlasticPreset(0.2)));
            plastic.SubCategories.Add(new MaterialCategory("磨砂塑料", "Matte Plastic", MaterialParameters.CreatePlasticPreset(0.5)));
            plastic.SubCategories.Add(new MaterialCategory("透明塑料", "Transparent Plastic", 
                new MaterialParameters { Metallic = 0.0, Roughness = 0.2, Transparency = 0.8 }));
            categories.Add(plastic);

            // 皮革
            var leather = new MaterialCategory("皮革", "Leather", MaterialParameters.CreateLeatherPreset());
            leather.SubCategories.Add(new MaterialCategory("光滑皮革", "Smooth Leather", MaterialParameters.CreateLeatherPreset(0.3)));
            leather.SubCategories.Add(new MaterialCategory("磨砂皮革", "Matte Leather", MaterialParameters.CreateLeatherPreset(0.7)));
            categories.Add(leather);

            // 自发光材质
            categories.Add(new MaterialCategory("自发光材质", "Emission", MaterialParameters.CreateEmissionPreset()));

            // 水
            categories.Add(new MaterialCategory("水", "Water", MaterialParameters.CreateWaterPreset()));

            // 草地
            var grass = new MaterialCategory("草地", "Grass", MaterialParameters.CreateGrassPreset());
            grass.SubCategories.Add(new MaterialCategory("天然草地", "Natural Grass", MaterialParameters.CreateGrassPreset(0.8)));
            grass.SubCategories.Add(new MaterialCategory("人造草地", "Artificial Grass", MaterialParameters.CreateGrassPreset(0.6)));
            categories.Add(grass);

            // 图案
            var pattern = new MaterialCategory("图案", "Patterns", MaterialParameters.CreatePatternPreset());
            pattern.SubCategories.Add(new MaterialCategory("几何图案", "Geometric Patterns", MaterialParameters.CreatePatternPreset(0.4)));
            pattern.SubCategories.Add(new MaterialCategory("花卉图案", "Floral Patterns", MaterialParameters.CreatePatternPreset(0.5)));
            pattern.SubCategories.Add(new MaterialCategory("抽象图案", "Abstract Patterns", MaterialParameters.CreatePatternPreset(0.6)));
            categories.Add(pattern);
        }
    }
}