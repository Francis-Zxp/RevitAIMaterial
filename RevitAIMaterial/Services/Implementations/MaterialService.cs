using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.ApplicationServices;
using RevitAIMaterial.Services.Interfaces;
using RevitAIMaterial.Models;
using System.Reflection;
using Autodesk.Revit.DB.Visual;
using RevitAIMaterial.Models.Enums;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace RevitAIMaterial.Services.Implementations
{
    public class MaterialService : IMaterialService
    {
        private readonly UIControlledApplication _uiControlledApplication;
        private readonly IErrorHandler _errorHandler;
        private readonly IAIService _aiService;
        private readonly IProgressNotifier _progressNotifier;

        public MaterialService(
            UIControlledApplication uiControlledApplication,
            IErrorHandler errorHandler,
            IAIService aiService,
            IProgressNotifier progressNotifier)
        {
            _uiControlledApplication = uiControlledApplication;
            _errorHandler = errorHandler;
            _aiService = aiService;
            _progressNotifier = progressNotifier;
        }

        private UIDocument GetActiveUIDocument()
        {
            // 使用反射获取内部的 Application 实例
            var appField = typeof(UIControlledApplication).GetField("m_uiapplication", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (appField == null)
            {
                throw new InvalidOperationException("Could not access internal UIApplication instance");
            }
            var uiApp = appField.GetValue(_uiControlledApplication) as UIApplication;
            if (uiApp == null)
            {
                throw new InvalidOperationException("Could not get UIApplication instance");
            }
            return uiApp.ActiveUIDocument;
        }

        private Document GetActiveDocument()
        {
            var uiDocument = GetActiveUIDocument();
            return uiDocument.Document;
        }

        public Task CreateMaterialAsync(MaterialGenerationResult result)
        {
            try
            {
                _progressNotifier?.UpdateProgress(0, "正在创建材质...");
                using (var transaction = new Transaction(GetActiveDocument(), "Create Material"))
                {
                    transaction.Start();

                    // 创建新材质
                    var materialId = Material.Create(GetActiveDocument(), result.MaterialName);
                    var material = GetActiveDocument().GetElement(materialId) as Material;
                    if (material == null)
                    {
                        throw new InvalidOperationException("Failed to create material.");
                    }
                    
                    // 设置基本属性
                    material.Transparency = (int)(result.Transparency * 100);
                    material.Shininess = (int)(result.Shininess * 100);
                    
                    // 设置材质的渲染属性
                    var appearance = material.AppearanceAssetId;
                    if (appearance != ElementId.InvalidElementId)
                    {
                        var asset = GetActiveDocument().GetElement(appearance) as AppearanceAssetElement;
                        if (asset != null)
                        {
                            using (var assetEdits = asset.GetRenderingAsset())
                            {
                                // 设置光泽度
                                var glossinessAsset = assetEdits.FindByName("generic_glossiness") as AssetPropertyDouble;
                                if (glossinessAsset != null)
                                {
                                    try
                                    {
                                        glossinessAsset.Value = result.Shininess;
                                    }
                                    catch (Exception ex)
                                    {
                                        _errorHandler.HandleError(new Exception("Failed to set glossiness value.", ex));
                                    }
                                }

                                // 设置光滑度
                                var smoothnessAsset = assetEdits.FindByName("generic_smoothness") as AssetPropertyDouble;
                                if (smoothnessAsset != null)
                                {
                                    try
                                    {
                                        smoothnessAsset.Value = result.Roughness;
                                    }
                                    catch (Exception ex)
                                    {
                                        _errorHandler.HandleError(new Exception("Failed to set roughness value.", ex));
                                    }
                                }

                                // 设置贴图
                                if (result.DiffuseMap != null)
                                {
                                    var diffuseAsset = assetEdits.FindByName("generic_diffuse") as AssetPropertyString;
                                    if (diffuseAsset != null)
                                    {
                                        // TODO: 实现贴图设置
                                        // 1. 保存贴图到临时文件
                                        // 2. 设置贴图路径
                                        // diffuseAsset.Value = imagePath;
                                    }
                                }

                                if (result.NormalMap != null)
                                {
                                    var normalAsset = assetEdits.FindByName("generic_normal") as AssetPropertyString;
                                    if (normalAsset != null)
                                    {
                                        // TODO: 实现法线贴图设置
                                    }
                                }

                                if (result.RoughnessMap != null)
                                {
                                    var roughnessAsset = assetEdits.FindByName("generic_roughness") as AssetPropertyDouble;
                                    if (roughnessAsset != null)
                                    {
                                        roughnessAsset.Value = result.Roughness;
                                    }
                                }

                                asset.SetRenderingAsset(assetEdits);
                            }
                        }
                    }

                    transaction.Commit();
                }
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        public Task ApplyMaterialToSelectionAsync(string materialName)
        {
            try
            {
                var material = GetMaterialByNameAsync(materialName).Result;
                if (material == null)
                {
                    throw new InvalidOperationException($"Material '{materialName}' not found.");
                }

                using (var transaction = new Transaction(GetActiveDocument(), "Apply Material"))
                {
                    transaction.Start();

                    // 获取当前选中的元素
                    var selection = GetActiveUIDocument().Selection;
                    var elementIds = selection.GetElementIds();

                    foreach (var elementId in elementIds)
                    {
                        var element = GetActiveDocument().GetElement(elementId);
                        if (element != null)
                        {
                            // 使用正确的材质参数
                            var materialParameter = element.get_Parameter(BuiltInParameter.MATERIAL_ID_PARAM);
                            if (materialParameter != null && materialParameter.StorageType == StorageType.ElementId)
                            {
                                materialParameter.Set(material.Id);
                            }
                        }
                    }

                    transaction.Commit();
                }
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        public Task DeleteMaterialAsync(string materialName)
        {
            try
            {
                var material = GetMaterialByNameAsync(materialName).Result;
                if (material != null)
                {
                    using (var transaction = new Transaction(GetActiveDocument(), "Delete Material"))
                    {
                        transaction.Start();
                        GetActiveDocument().Delete(material.Id);
                        transaction.Commit();
                    }
                }
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        public Task<MaterialGenerationResult> LoadMaterialFromProjectAsync(string materialName)
        {
            try
            {
                _progressNotifier?.UpdateProgress(0, "正在加载材质...");
                var material = GetMaterialByNameAsync(materialName).Result;
                if (material == null)
                {
                    throw new InvalidOperationException($"Material '{materialName}' not found.");
                }

                var result = new MaterialGenerationResult
                {
                    MaterialName = material.Name,
                    Category = material.MaterialCategory,
                    Transparency = material.Transparency / 100.0
                };

                // 获取渲染属性
                var appearance = material.AppearanceAssetId;
                if (appearance != ElementId.InvalidElementId)
                {
                    var asset = GetActiveDocument().GetElement(appearance) as AppearanceAssetElement;
                    if (asset != null)
                    {
                        using (var assetEdits = asset.GetRenderingAsset())
                        {
                            // 获取光泽度
                            var glossinessAsset = assetEdits.FindByName("generic_glossiness") as AssetPropertyDouble;
                            if (glossinessAsset != null)
                            {
                                try
                                {
                                    result.Shininess = glossinessAsset.Value;
                                }
                                catch
                                {
                                    try
                                    {
                                        result.Shininess = glossinessAsset.Value;
                                    }
                                    catch
                                    {
                                        _errorHandler.HandleError(new Exception("Failed to get glossiness value."));
                                        result.Shininess = 0.5; // 默认值
                                    }
                                }
                            }

                            // 获取光滑度
                            var smoothnessAsset = assetEdits.FindByName("generic_smoothness") as AssetPropertyDouble;
                            if (smoothnessAsset != null)
                            {
                                try
                                {
                                    result.Roughness = smoothnessAsset.Value;
                                }
                                catch
                                {
                                    try
                                    {
                                        result.Roughness = smoothnessAsset.Value;
                                    }
                                    catch
                                    {
                                        _errorHandler.HandleError(new Exception("Failed to get roughness value."));
                                        result.Roughness = 0.5; // 默认值
                                    }
                                }
                            }
                        }
                    }
                }

                return Task.FromResult(result);
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        private Task<Material> GetMaterialByNameAsync(string materialName)
        {
            var collector = new FilteredElementCollector(GetActiveDocument());
            var materials = collector.OfClass(typeof(Material));
            return Task.FromResult(materials.FirstOrDefault(m => m.Name.Equals(materialName, StringComparison.OrdinalIgnoreCase)) as Material);
        }

        public double GetMaterialProperty(Material material, string propertyName, double defaultValue = 0)
        {
            try
            {
                var appearance = material.AppearanceAssetId;
                if (appearance != ElementId.InvalidElementId)
                {
                    var asset = GetActiveDocument().GetElement(appearance) as AppearanceAssetElement;
                    if (asset != null)
                    {
                        using (var assetEdits = asset.GetRenderingAsset())
                        {
                            var propertyAsset = assetEdits.FindByName(propertyName) as AssetPropertyDouble;
                            if (propertyAsset != null)
                            {
                                return propertyAsset.Value;
                            }
                        }
                    }
                }
                return defaultValue;
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                return defaultValue;
            }
        }

        public Material FindMaterialByName(string materialName)
        {
            var collector = new FilteredElementCollector(GetActiveDocument());
            var materials = collector.OfClass(typeof(Material));
            return materials.FirstOrDefault(m => m.Name.Equals(materialName, StringComparison.OrdinalIgnoreCase)) as Material;
        }

        public Task<bool> MaterialExistsAsync(string materialName)
        {
            try
            {
                var material = GetMaterialByNameAsync(materialName).Result;
                return Task.FromResult(material != null);
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        public async Task SaveMaterialAsync(string materialName, MaterialType materialType)
        {
            try
            {
                _progressNotifier?.UpdateProgress(0, "正在保存材质...");
                
                await Task.Run(() =>
                {
                    using (var transaction = new Transaction(GetActiveDocument(), "Save Material"))
                    {
                        transaction.Start();

                        var material = FindMaterialByName(materialName);
                        if (material == null)
                        {
                            // 如果材质不存在，创建新材质
                            var materialId = Material.Create(GetActiveDocument(), materialName);
                            material = GetActiveDocument().GetElement(materialId) as Material;
                        }

                        // 设置质类型
                        material.MaterialCategory = materialType.ToString();

                        transaction.Commit();
                    }
                });

                _progressNotifier?.UpdateProgress(100, "材质保存完成");
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex, "保存材质失败");
                throw;
            }
        }

        public async Task<ImageSource> GeneratePreviewAsync(string materialName)
        {
            try
            {
                // 使用 Task.Run 包装耗时操作
                return await Task.Run(async () =>
                {
                    var material = FindMaterialByName(materialName);
                    if (material == null)
                    {
                        throw new InvalidOperationException($"Material '{materialName}' not found.");
                    }

                    // 实际的预览图生成逻辑
                    var previewImage = await GenerateMaterialPreviewImageAsync(material);
                    return previewImage;
                });
            }
            catch (Exception ex)
            {
                _errorHandler.HandleError(ex);
                throw;
            }
        }

        private async Task<ImageSource> GenerateMaterialPreviewImageAsync(Material material)
        {
            // 实现实际的预览图生成逻辑
            await Task.Delay(100); // 模拟耗时操作
            // TODO: 实现实际的预览图生成
            return new BitmapImage();
        }
    }
}
