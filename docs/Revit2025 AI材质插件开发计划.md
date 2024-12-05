# 软件开发功能计划

## API接口

### 文本到材质生成
- **API**: https://api.openai99.top
- **Key**: sk-EOMSX5CY0sK4IfqY68006201D1D04b1d8844Ed6781410dC6
- **模型**: chatgpt-4o-latest 或 claude-3-5-sonnet-20241022

### Comfy UI 图像生成
- **API位置**: D:\Plugins\RevitAIMaterial\RevitAIMaterial\Resources\Workflows

- **文档**: WorkFlowAPI.json

## 参数调整界面

### 功能需求

#### 1. 材质主要类型：
- 木质 (Wood)
- 石材 (Stone)
- 金属 (Metals)
- 玻璃 (Glass)
- 混凝土 (Concrete)
- 布料 (Cloth)
- 塑料 (Plastic)
- 皮革 (Leather)
- 自发光材质 (Emission)
- 水 (Water)
- 草地 (Grass)
- 图案 (Patterns)

#### 1.1 材质详细分类：
- 木质 (Wood)
    - 橡木 (Oak)
    - 枫木 (Maple)
    - 胡桃木 (Walnut)
    - 松木 (Pine)
    - 杉木 (Cedar)
- 石材 (Stone)
    - 大理石 (Marble)
    - 花岗岩 (Granite)
    - 石灰石 (Limestone)
    - 砂岩 (Sandstone)
    - 板岩 (Slate)
- 金属 (Metals)
    - 钢 (Steel Texture)
    - 铝 (Aluminum)
    - 铜 (Copper)
    - 黄铜 (Brass)
    - 不锈钢 (Stainless Steel)
- 玻璃 (Glass)
    - 透明玻璃 (Clear Glass)
    - 磨砂玻璃 (Frosted Glass)
    - 彩色玻璃 (Colored Glass)
    - 镀膜玻璃 (Coated Glass)
- 混凝土 (Concrete)
    - 普通混凝土 (Normal Concrete)
    - 曝光混凝土 (Exposed Aggregate Concrete)
- 布料 (Cloth)
    - 棉布 (Cotton)
    - 麻布 (Linen)
    - 丝绸 (Silk)
    - 羊毛 (Wool)
- 塑料 (Plastic)
    - 光滑塑料 (Smooth Plastic)
    - 磨砂塑料 (Matte Plastic)
    - 透明塑料 (Transparent Plastic)
- 皮革 (Leather)
    - 光滑皮革 (Smooth Leather)
    - 磨砂皮革 (Matte Leather)
- 自发光材质 (Emission)
- 水 (Water)
- 草地 (Grass)
    - 天然草地 (Natural Grass)
    - 人造草地 (Artificial Grass)
- 图案 (Patterns)
    - 几何图案 (Geometric Patterns)
    - 花卉图案 (Floral Patterns)
    - 抽象图案 (Abstract Patterns)


#### 2. 材质属性调节功能

##### 2.1 颜色选择器 (Color Picker)
- **设置**: RGB模式
- **建议**: 添加HSL/HSV模式

##### 2.2 粗糙度滑块 (Roughness)
- **范围**: 0.0 - 1.0
- **建议**: 添加工具提示

##### 2.3 金属度滑块 (Metallic)
- **范围**: 0.0 - 1.0
- **建议**: 合并重复项，添加工具提示

##### 2.4 透明度滑块 (Transparency)
- **范围**: 0.0 - 1.0
- **建议**: 调整范围或滑块方向，添加工具提示

##### 2.5 法线强度滑块 (Normal Strength)
- **范围**: 0.0 - 1.0
- **建议**: 允许超过1.0的数值，添加工具提示

##### 2.6 清漆强度滑块 (Clearcoat Strength)
- **范围**: 0.0 - 1.0
- **默认值**: 0.0
- **工具提示**: 调节清漆层的强度

##### 2.7 发光强度滑块 (Emission Strength)
- **范围**: 0.0 - 5.0
- **建议**: 使用对数刻度，添加工具提示

### 示例滑块设置属性列表

| 属性名称 | 范围 | 默认值 | 备注 |
| --- | --- | --- | --- |
| 颜色 (Color) | 颜色选择器 | 白色 | 使用RGB颜色选择器 |
| 粗糙度 (Roughness) | 0.0 - 1.0 | 0.5 | 0.0为光滑，1.0为粗糙 |
| 金属度 (Metallic) | 0.0 - 1.0 | 0.0 | 非金属默认0.0，金属设为1.0 |
| 透明度 (Transparency) | 0.0 - 1.0 | 0.0 | 0.0为完全不透明，1.0为完全透明 |
| 法线强度 (Normal Strength) | 0.0 - 1.0 | 1.0 | 控制法线贴图的影响程度 |
| 清漆强度 (Clearcoat Strength) | 0.0 - 1.0 | 0.0 | 调节清漆层的强度 |
| 发光强度 (Emission Strength) | 0.0 - 5.0 | 0.0 | 0.0为不发光，可根据需求调整至更高值 |

### 3. 总体建议
- 统一使用0.0 - 1.0的滑块范围
- 提供数值输入框
- 添加工具提示
- 设定合理的默认值

### 4. 历史记录窗口
- 显示历史生成的材质贴图
- 支持删除或应用到当前选中的物体上

### 5. 旋转按钮
- 生成后的贴图可以旋转90°

### 6. 技术实现
- 对数刻度的实现
- 性能优化# 软件开发功能计划
