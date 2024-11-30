# RevitAIMaterial API 设计文档

## 1. 服务接口

### 1.1 IMaterialService
```csharp
public interface IMaterialService
{
    Task<MaterialModel> GenerateMaterialAsync(string description);
    Task SaveMaterialAsync(MaterialModel material);
    Task<MaterialModel?> LoadMaterialAsync(string id);
    Task DeleteMaterialAsync(string id);
    Task ApplyMaterialToRevitAsync(MaterialModel material);
    IReadOnlyList<MaterialModel> RecentMaterials { get; }
}
```

### 1.2 IAIService
```csharp
public interface IAIService
{
    Task<string> GenerateMaterialDescriptionAsync(string prompt);
    Task<MaterialModel> GenerateMaterialParametersAsync(string description);
    Task<string> GenerateMaterialPreviewAsync(string description);
    Task<MaterialModel> OptimizeMaterialAsync(MaterialModel material, string feedback);
}
```

### 1.3 IErrorHandler
```csharp
public interface IErrorHandler
{
    Task HandleErrorAsync(string error);
    Task HandleErrorAsync(Exception exception, string? message = null);
}
```

## 2. 模型定义

### 2.1 MaterialModel
```csharp
public class MaterialModel : ObservableObject
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public MaterialCategory Category { get; set; }
    public double Roughness { get; set; }
    public double Metallic { get; set; }
    public double Opacity { get; set; }
    public IDictionary<string, object> Parameters { get; }
    
    public void SetParameter(string key, object value);
    public T? GetParameter<T>(string key);
}
```

### 2.2 MaterialCategory
```csharp
public enum MaterialCategory
{
    Generic,
    Metal,
    Wood,
    Stone,
    Glass,
    Plastic,
    Fabric,
    Concrete,
    Paint,
    Custom
}
```

## 3. 视图模型

### 3.1 MainViewModel
```csharp
public class MainViewModel : ObservableObject
{
    public ObservableCollection<MaterialModel> Materials { get; }
    public MaterialModel? SelectedMaterial { get; set; }
    public IAsyncRelayCommand GenerateMaterialCommand { get; }
    public IAsyncRelayCommand SaveMaterialCommand { get; }
    public IAsyncRelayCommand ApplyMaterialCommand { get; }
    public IAsyncRelayCommand OptimizeMaterialCommand { get; }
}
```

### 3.2 MaterialEditorViewModel
```csharp
public class MaterialEditorViewModel : ObservableObject
{
    public MaterialModel Material { get; }
    public ObservableCollection<ParameterViewModel> Parameters { get; }
    public IAsyncRelayCommand UpdatePreviewCommand { get; }
    public IAsyncRelayCommand SaveChangesCommand { get; }
}
```

## 4. 命令

### 4.1 RevitCommand
```csharp
public class RevitCommand : IExternalCommand
{
    public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements);
}
```

### 4.2 AsyncCommand
```csharp
public class AsyncCommand<T> : IAsyncRelayCommand<T>
{
    public AsyncCommand(Func<T?, Task> execute, Predicate<T?>? canExecute = null);
    public bool CanExecute(T? parameter);
    public Task ExecuteAsync(T? parameter);
}
```

## 5. 工具类

### 5.1 ServiceProviderFactory
```csharp
public static class ServiceProviderFactory
{
    public static void SetServiceProvider(IServiceProvider serviceProvider);
    public static IServiceProvider GetServiceProvider();
    public static T GetService<T>() where T : class;
}
```

### 5.2 MaterialFactory
```csharp
public static class MaterialFactory
{
    public static MaterialModel CreateMaterial(string name, MaterialCategory category);
    public static MaterialModel CloneMaterial(MaterialModel source);
    public static MaterialModel CreateFromRevit(Material revitMaterial);
}
```

## 6. 配置

### 6.1 AppSettings
```json
{
    "AI": {
        "ApiKey": "",
        "BaseUrl": "https://api.openai.com",
        "GptModel": "gpt-4",
        "ImageModel": "dall-e-3",
        "TempPath": ""
    },
    "Logging": {
        "LogLevel": {
            "Default": "Information",
            "Microsoft": "Warning"
        }
    }
}
```

### 6.2 NLog配置
```xml
<?xml version="1.0" encoding="utf-8" ?>
<nlog xmlns="http://www.nlog-project.org/schemas/NLog.xsd"
      xmlns:xsi="http://www.w3.org/2001/XMLSchema-instance">
    <targets>
        <target name="logfile" xsi:type="File" fileName="${basedir}/logs/app.log" />
        <target name="console" xsi:type="Console" />
    </targets>
    <rules>
        <logger name="*" minlevel="Info" writeTo="logfile,console" />
    </rules>
</nlog>
```

## 7. 异常处理

### 7.1 自定义异常
```csharp
public class MaterialGenerationException : Exception
{
    public MaterialGenerationException(string message, Exception? innerException = null);
}

public class MaterialApplicationException : Exception
{
    public MaterialApplicationException(string message, Exception? innerException = null);
}
```

### 7.2 错误代码
```csharp
public enum ErrorCode
{
    Unknown = 0,
    InvalidParameter = 1000,
    AIServiceError = 2000,
    RevitApiError = 3000,
    MaterialNotFound = 4000,
    OperationCancelled = 5000
}
```

## 8. 事件

### 8.1 材质事件
```csharp
public class MaterialEventArgs : EventArgs
{
    public MaterialModel Material { get; }
    public MaterialEventType EventType { get; }
}

public enum MaterialEventType
{
    Created,
    Updated,
    Deleted,
    Applied
}
```

### 8.2 进度事件
```csharp
public class ProgressEventArgs : EventArgs
{
    public int Progress { get; }
    public string Message { get; }
    public bool IsCompleted { get; }
}
```
