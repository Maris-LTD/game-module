# Game Modules - DataManager API

Module cung cấp Internal API Gateway để giao tiếp giữa các module thông qua RESTful API calls. Module này wrap DataManager hiện tại và cung cấp interface chuẩn cho việc giao tiếp giữa các module.

## Tính năng chính

- **Internal API Gateway**: Central routing system cho tất cả API calls
- **RESTful Endpoints**: Chuẩn HTTP methods (GET, POST, PUT, DELETE)
- **JSON Serialization**: Sử dụng Newtonsoft.Json cho data exchange
- **Middleware Pipeline**: Hỗ trợ middleware cho logging, validation, etc.
- **VContainer Integration**: Tích hợp sẵn với VContainer DI framework
- **Type Safety**: Hỗ trợ DTOs cho type-safe API calls

## Cài đặt

1. Copy thư mục `GameModules/DataManagerAPI` vào project Unity của bạn
2. Đảm bảo đã cài đặt:
   - VContainer package
   - Newtonsoft.Json package
   - DataManager module
3. Đăng ký DataManagerAPIInstaller trong VContainer

## Cách sử dụng

### 1. Đăng ký trong VContainer

```csharp
public class ProjectInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        // Đăng ký DataManager trước
        builder.AddDataManager();
        
        // Đăng ký DataManagerAPI
        builder.AddDataManagerAPI();
    }
}
```

### 2. Sử dụng APIGateway

```csharp
public class GameController : MonoBehaviour
{
    [Inject] private APIGateway _apiGateway;
    
    private async void Start()
    {
        // GET: Lấy data từ provider
        var response = await _apiGateway.GetAsync("datamanager", "data/PlayerStatsProvider");
        if (response.IsSuccess)
        {
            var playerData = JsonConvert.DeserializeObject<PlayerStats>(response.Data);
        }
        
        // POST: Load data vào provider
        var newData = JsonConvert.SerializeObject(playerStats);
        var loadResponse = await _apiGateway.CallAsync("datamanager", "data/PlayerStatsProvider", newData);
        
        // PUT: Update data
        var updateResponse = await _apiGateway.PutAsync("datamanager", "data/PlayerStatsProvider", updatedData);
        
        // DELETE: Clear data
        var deleteResponse = await _apiGateway.DeleteAsync("datamanager", "data/PlayerStatsProvider");
    }
}
```

### 3. Sử dụng DTOs

```csharp
// Định nghĩa DTO
public class PlayerStatsDTO
{
    public int Level { get; set; }
    public int Experience { get; set; }
    public string PlayerName { get; set; }
}

// Sử dụng DTO
public async Task<PlayerStatsDTO> GetPlayerStats(string playerId)
{
    var response = await _apiGateway.GetAsync("datamanager", $"data/PlayerStatsProvider?playerId={playerId}");
    
    if (response.IsSuccess)
    {
        return JsonConvert.DeserializeObject<PlayerStatsDTO>(response.Data);
    }
    
    return null;
}
```

## API Endpoints

### DataManager Endpoints

#### GET /datamanager/providers
Lấy danh sách tất cả providers đã đăng ký

**Response:**
```json
[
  {
    "name": "PlayerStatsProvider",
    "hasData": true,
    "isRegistered": true
  }
]
```

#### GET /datamanager/data/{providerName}
Lấy data từ provider cụ thể

**Response:**
```json
{
  "playerName": "TestPlayer",
  "level": 10,
  "experience": 1500
}
```

#### POST /datamanager/data/{providerName}
Load data vào provider

**Request Body:**
```json
{
  "playerName": "TestPlayer",
  "level": 10,
  "experience": 1500
}
```

#### PUT /datamanager/data/{providerName}
Update data trong provider

**Request Body:**
```json
{
  "playerName": "TestPlayer",
  "level": 15,
  "experience": 2500
}
```

#### DELETE /datamanager/data/{providerName}
Xóa data trong provider

## Tạo Module API mới

### 1. Tạo Controller

```csharp
public class MyModuleAPIController : IAPIController
{
    public string ModuleName => "mymodule";
    
    public async Task<APIResponse> HandleRequestAsync(APIRequest request)
    {
        var path = request.Path?.ToLower() ?? "";
        var method = request.Method?.ToUpper() ?? "";
        
        switch (method)
        {
            case "GET":
                return await HandleGetRequest(path);
            case "POST":
                return await HandlePostRequest(path, request.Body);
            default:
                return APIResponse.BadRequest($"Method {method} not supported");
        }
    }
    
    private async Task<APIResponse> HandleGetRequest(string path)
    {
        // Handle GET requests
        return APIResponse.Success("Data", "Success");
    }
    
    private async Task<APIResponse> HandlePostRequest(string path, string body)
    {
        // Handle POST requests
        return APIResponse.Success("Result", "Success");
    }
}
```

### 2. Đăng ký Controller

```csharp
public class MyModuleInstaller : IInstaller
{
    public void Install(IContainerBuilder builder)
    {
        builder.Register<MyModuleAPIController>(Lifetime.Singleton);
    }
}
```

### 3. Sử dụng từ module khác

```csharp
var response = await _apiGateway.CallAsync("mymodule", "action", data);
```

## Middleware

### Tạo Custom Middleware

```csharp
public class LoggingMiddleware : IAPIMiddleware
{
    public async Task<APIResponse> ProcessAsync(APIRequest request, Func<APIRequest, Task<APIResponse>> next)
    {
        Debug.Log($"[API] {request.Method} {request.Path}");
        
        var response = await next(request);
        
        Debug.Log($"[API] Response: {response.StatusCode} - {response.Message}");
        
        return response;
    }
}
```

### Đăng ký Middleware

```csharp
public void Start()
{
    _apiGateway.AddMiddleware(new LoggingMiddleware());
}
```

## Workflow GET Data

1. **Định nghĩa DTO** ở module cần sử dụng
2. **Gọi API** để lấy JSON data
3. **Convert JSON** sang DTO

```csharp
// 1. Định nghĩa DTO
public class PlayerStatsDTO { ... }

// 2. Gọi API
var response = await _apiGateway.GetAsync("datamanager", "data/PlayerStatsProvider");

// 3. Convert sang DTO
var playerStats = JsonConvert.DeserializeObject<PlayerStatsDTO>(response.Data);
```

## Workflow UPDATE Data

1. **Định nghĩa DTO** cho request
2. **Convert DTO** sang JSON
3. **Gọi API** để update
4. **Xử lý response**

```csharp
// 1. Định nghĩa DTO
public class UpdatePlayerStatsRequest { ... }

// 2. Convert sang JSON
var requestJson = JsonConvert.SerializeObject(updateRequest);

// 3. Gọi API
var response = await _apiGateway.PutAsync("datamanager", "data/PlayerStatsProvider", requestJson);

// 4. Xử lý response
if (response.IsSuccess) { ... }
```

## Lưu ý quan trọng

1. **Module Independence**: Mỗi module có API controller riêng
2. **JSON Format**: Tất cả data exchange đều sử dụng JSON
3. **Error Handling**: Luôn kiểm tra `response.IsSuccess`
4. **Type Safety**: Sử dụng DTOs để đảm bảo type safety
5. **Performance**: API calls là async, không block main thread

## Ví dụ tích hợp

Xem file `DataManagerAPIExample.cs` để biết cách sử dụng chi tiết.

## License

MIT License - Xem file LICENSE để biết thêm chi tiết.
