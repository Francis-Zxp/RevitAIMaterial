using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Newtonsoft.Json;
using RevitAIMaterial.Models.Enums;

namespace RevitAIMaterial.Models;

/// <summary>
/// 材质模型，包含AI生成和Revit材质所需的所有属性
/// </summary>
public partial class MaterialModel : ObservableObject
{
    [ObservableProperty]
    private string _id;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _description = string.Empty;

    [ObservableProperty]
    private MaterialType _materialType;

    #region 基础属性

    [ObservableProperty]
    private string _color = string.Empty;  // RGB格式：#RRGGBB

    [ObservableProperty]
    private double _hue;    // HSL/HSV色相 (0-360)

    [ObservableProperty]
    private double _saturation;  // HSL/HSV饱和度 (0-100)

    [ObservableProperty]
    private double _lightness;   // HSL亮度 (0-100)

    [ObservableProperty]
    private double _value;       // HSV明度 (0-100)

    [ObservableProperty]
    private double _roughness = 0.5;  // 粗糙度 (0.0-1.0)

    [ObservableProperty]
    private double _metallic;    // 金属度 (0.0-1.0)

    [ObservableProperty]
    private double _transparency;  // 透明度 (0.0-1.0)

    [ObservableProperty]
    private double _normalStrength = 1.0;  // 法线强度 (0.0-1.0)

    [ObservableProperty]
    private double _clearcoatStrength;  // 清漆强度 (0.0-1.0)

    [ObservableProperty]
    private double _emissionStrength;  // 发光强度 (0.0-5.0)

    [ObservableProperty]
    private double _shininess;  // 光泽度 (0.0-1.0)

    [ObservableProperty]
    private double _smoothness;  // 平滑度 (0.0-1.0)

    #endregion

    #region 纹理相关

    [ObservableProperty]
    private string _diffuseMapUrl = string.Empty;  // 漫反射贴图URL

    [ObservableProperty]
    private string _normalMapUrl;   // 法线贴图URL

    [ObservableProperty]
    private string _roughnessMapUrl;  // 粗糙度贴图URL

    [ObservableProperty]
    private string _metallicMapUrl;   // 金属度贴图URL

    [ObservableProperty]
    private string _emissionMapUrl;   // 发光贴图URL

    [ObservableProperty]
    private string _opacityMapUrl;    // 透明度贴图URL

    [ObservableProperty]
    private byte[] _diffuseMapData;   // 漫反射贴图数据

    [ObservableProperty]
    private byte[] _normalMapData;    // 法线贴图数据

    [ObservableProperty]
    private byte[] _roughnessMapData; // 粗糙度贴图数据

    [ObservableProperty]
    private byte[] _metallicMapData;  // 金属度贴图数据

    [ObservableProperty]
    private byte[] _emissionMapData;  // 发光贴图数据

    [ObservableProperty]
    private byte[] _opacityMapData;   // 透明度贴图数据

    [ObservableProperty]
    private int _textureRotation;     // 纹理旋转角度 (0, 90, 180, 270)

    #endregion

    #region 生成控制

    [ObservableProperty]
    private string _prompt;           // 生成提示词

    [ObservableProperty]
    private string _negativePrompt;   // 反向提示词

    [ObservableProperty]
    private int _seed;                // 生成种子值

    [ObservableProperty]
    private Dictionary<string, string> _generationParameters;  // 生成参数

    #endregion

    #region 状态标记

    [ObservableProperty]
    private bool _isGenerated;        // 是否已生成

    [ObservableProperty]
    private bool _isApplied;          // 是否已应用到Revit

    [ObservableProperty]
    private DateTime _createdAt;      // 创建时间

    [ObservableProperty]
    private DateTime _updatedAt;      // 更新时间

    [ObservableProperty]
    private string _revitMaterialId;  // Revit材质ID

    #endregion

    public MaterialModel()
    {
        Id = Guid.NewGuid().ToString();
        CreatedAt = DateTime.Now;
        UpdatedAt = DateTime.Now;
        GenerationParameters = new Dictionary<string, string>();
        MaterialType = MaterialType.Other;
        TextureRotation = 0;
        InitializeFields();
    }

    private void InitializeFields()
    {
        DiffuseMapData = Array.Empty<byte>();
        NormalMapData = Array.Empty<byte>();
        RoughnessMapData = Array.Empty<byte>();
        MetallicMapData = Array.Empty<byte>();
        EmissionMapData = Array.Empty<byte>();
        OpacityMapData = Array.Empty<byte>();
    }

    /// <summary>
    /// 更新材质的时间戳
    /// </summary>
    public void UpdateTimestamp()
    {
        UpdatedAt = DateTime.Now;
    }

    /// <summary>
    /// 旋转纹理90度
    /// </summary>
    public void RotateTexture()
    {
        TextureRotation = (TextureRotation + 90) % 360;
        UpdateTimestamp();
    }

    /// <summary>
    /// 克隆材质模型
    /// </summary>
    public MaterialModel Clone()
    {
        return JsonConvert.DeserializeObject<MaterialModel>(
            JsonConvert.SerializeObject(this));
    }
}
