# RevitAIMaterial API 参考文档

## 1. 服务接口

### 1.1 IMaterialService

材质服务接口，负责材质的生命周期管理。

```csharp
public interface IMaterialService
{
    Task<MaterialModel> CreateMaterialAsync(string description);
    Task<MaterialModel> GetMaterialAsync(string id);
    Task<IEnumerable<MaterialModel>> GetRecentMaterialsAsync(int count = 10);
    Task<bool> UpdateMaterialAsync(MaterialModel material);
    Task<bool> DeleteMaterialAsync(string id);
    Task<IEnumerable<MaterialModel>> SearchMaterialsAsync(string query);
}
```

### 1.2 IAIService

AI 服务接口，处理与 AI 相关的操作。

```csharp
public interface IAIService
{
    Task<string> GenerateMaterialDescriptionAsync(string prompt);
    Task<Dictionary<string, object>> GenerateMaterialParametersAsync(string description);
    Task<byte[]> GenerateMaterialPreviewAsync(MaterialModel material);
    Task<List<string>> GetSimilarMaterialsAsync(string description);
}
```

### 1.3 IErrorHandler

错误处理接口，统一处理应用程序错误。

```csharp
public interface IErrorHandler
{
    void HandleError(Exception ex);
    void HandleError(string message, Exception ex = null);
    Task<T> HandleAsync<T>(Func<Task<T>> action);
    void ShowError(string message);
}
```

## 2. 模型定义

### 2.1 MaterialModel

材质模型类，表示一个 Revit 材质。

```csharp
public class MaterialModel : ObservableObject
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public MaterialCategory Category { get; set; }
    public Dictionary<string, object> Parameters { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
```

### 2.2 MaterialCategory

材质分类枚举。

```csharp
public enum MaterialCategory
{
    Generic,
    Metal,
    Glass,
    Plastic,
    Wood,
    Stone,
    Concrete,
    Paint,
    Fabric,
    Custom
}
```

## 3. 服务实现

### 3.1 MaterialService

```csharp
public class MaterialService : IMaterialService
{
    private readonly ILogger<MaterialService> _logger;
    private readonly IAIService _aiService;
    private readonly IErrorHandler _errorHandler;

    public MaterialService(
        ILogger<MaterialService> logger,
        IAIService aiService,
        IErrorHandler errorHandler)
    {
        _logger = logger;
        _aiService = aiService;
        _errorHandler = errorHandler;
    }

    // 实现方法...
}
```

### 3.2 AIService

```csharp
public class AIService : IAIService
{
    private readonly ILogger<AIService> _logger;
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public AIService(
        ILogger<AIService> logger,
        IConfiguration configuration,
        HttpClient httpClient)
    {
        _logger = logger;
        _configuration = configuration;
        _httpClient = httpClient;
    }

    // 实现方法...
}
```

## 4. 事件和通知

### 4.1 MaterialEvents

```csharp
public static class MaterialEvents
{
    public static event EventHandler<MaterialModel> MaterialCreated;
    public static event EventHandler<MaterialModel> MaterialUpdated;
    public static event EventHandler<string> MaterialDeleted;
    
    internal static void OnMaterialCreated(MaterialModel material)
    {
        MaterialCreated?.Invoke(null, material);
    }
}
```

## 5. 配置选项

### 5.1 AIServiceOptions

```csharp
public class AIServiceOptions
{
    public const string Section = "AIService";
    
    public string ApiKey { get; set; }
    public string ApiEndpoint { get; set; }
    public int MaxTokens { get; set; }
    public float Temperature { get; set; }
}
```

## 6. 扩展方法

### 6.1 ServiceCollectionExtensions

```csharp
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMaterialServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<IMaterialService, MaterialService>();
        services.AddSingleton<IAIService, AIService>();
        services.AddSingleton<IErrorHandler, ErrorHandler>();
        
        return services;
    }
}
```

## 7. 异常类型

### 7.1 MaterialException

```csharp
public class MaterialException : Exception
{
    public MaterialException(string message) : base(message) { }
    public MaterialException(string message, Exception inner) 
        : base(message, inner) { }
}
```

## 8. 常量定义

### 8.1 MaterialConstants

```csharp
public static class MaterialConstants
{
    public const int MaxNameLength = 255;
    public const int MaxDescriptionLength = 1000;
    public const int MaxParameterCount = 100;
    public const int MaxRecentMaterials = 50;
}
```

## 9. 工具类

### 9.1 MaterialUtils

```csharp
public static class MaterialUtils
{
    public static bool IsValidMaterialName(string name)
    {
        return !string.IsNullOrEmpty(name) && 
               name.Length <= MaterialConstants.MaxNameLength;
    }

    public static string SanitizeMaterialName(string name)
    {
        // 实现名称清理逻辑
        return name;
    }
}
```

## 10. 使用示例

### 10.1 创建材质

```csharp
public async Task<MaterialModel> CreateMaterialExample()
{
    var materialService = ServiceProvider.GetService<IMaterialService>();
    var description = "A polished metal surface with brushed finish";
    
    try
    {
        var material = await materialService.CreateMaterialAsync(description);
        return material;
    }
    catch (MaterialException ex)
    {
        ErrorHandler.HandleError(ex);
        return null;
    }
}
```

### 10.2 更新材质

```csharp
public async Task<bool> UpdateMaterialExample(MaterialModel material)
{
    var materialService = ServiceProvider.GetService<IMaterialService>();
    
    material.Parameters["Roughness"] = 0.5;
    material.Parameters["Metallic"] = 1.0;
    
    return await materialService.UpdateMaterialAsync(material);
}
```

## 11. 错误代码

### 11.1 错误定义

```csharp
public static class ErrorCodes
{
    public const string InvalidMaterial = "E1001";
    public const string AIServiceError = "E1002";
    public const string DatabaseError = "E1003";
    public const string NetworkError = "E1004";
}
```

## 12. 日志记录

### 12.1 日志示例

```csharp
public class LoggingExample
{
    private readonly ILogger<LoggingExample> _logger;

    public LoggingExample(ILogger<LoggingExample> logger)
    {
        _logger = logger;
    }

    public void LogOperationExample()
    {
        _logger.LogInformation("Starting material generation...");
        try
        {
            // 执行操作
            _logger.LogInformation("Material generation completed.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during material generation.");
            throw;
        }
    }
}
```
