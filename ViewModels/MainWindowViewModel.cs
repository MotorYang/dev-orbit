using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using dev_orbit.Models;
using System.Reflection;

namespace dev_orbit.ViewModels;

public class MainWindowViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    
    public ObservableCollection<Project> Projects { get; } = new();
    public ObservableCollection<CommitInfo> RecentCommits { get; } = new();
    public ObservableCollection<DiskUsageInfo> DiskUsage { get; } = new();
    public ObservableCollection<DocumentInfo> Documents { get; } = new();

    private string _activeProjectName = "E-Commerce Backend";
    public string ActiveProjectName
    {
        get => _activeProjectName;
        set
        {
            if (_activeProjectName != value)
            {
                _activeProjectName = value;
                OnPropertyChanged(nameof(ActiveProjectName));
            }
        }
    }

    private string _activeProjectPath = "/Users/dev/work/ecommerce-api";
    public string ActiveProjectPath
    {
        get => _activeProjectPath;
        set
        {
            if (_activeProjectPath != value)
            {
                _activeProjectPath = value;
                OnPropertyChanged(nameof(ActiveProjectPath));
            }
        }
    }

    private bool _isProjectActive = true;
    public bool IsProjectActive
    {
        get => _isProjectActive;
        set
        {
            if (_isProjectActive != value)
            {
                _isProjectActive = value;
                OnPropertyChanged(nameof(IsProjectActive));
            }
        }
    }

    private double _totalDiskUsageMB;
    public double TotalDiskUsageMB
    {
        get => _totalDiskUsageMB;
        set
        {
            if (_totalDiskUsageMB != value)
            {
                _totalDiskUsageMB = value;
                OnPropertyChanged(nameof(TotalDiskUsageMB));
            }
        }
    }

    private bool _isEditing = false;
    public bool IsEditing
    {
        get => _isEditing;
        set
        {
            if (_isEditing != value)
            {
                _isEditing = value;
                OnPropertyChanged(nameof(IsEditing));
                OnPropertyChanged(nameof(IsNotEditing));
            }
        }
    }

    public bool IsNotEditing => !IsEditing;

    private bool _isSidebarCollapsed = false;
    public bool IsSidebarCollapsed
    {
        get => _isSidebarCollapsed;
        set
        {
            if (_isSidebarCollapsed != value)
            {
                _isSidebarCollapsed = value;
                OnPropertyChanged(nameof(IsSidebarCollapsed));
                OnPropertyChanged(nameof(IsSidebarExpanded));
                OnPropertyChanged(nameof(SidebarWidth));
            }
        }
    }

    public bool IsSidebarExpanded => !IsSidebarCollapsed;

    public double SidebarWidth => IsSidebarCollapsed ? 60 : 200;

    private bool _isLibraryFullscreen = false;
    public bool IsLibraryFullscreen
    {
        get => _isLibraryFullscreen;
        set
        {
            if (_isLibraryFullscreen != value)
            {
                _isLibraryFullscreen = value;
                OnPropertyChanged(nameof(IsLibraryFullscreen));
                OnPropertyChanged(nameof(IsLibraryNormal));
            }
        }
    }

    public bool IsLibraryNormal => !IsLibraryFullscreen;

    private bool _isSplitViewEnabled = false;
    public bool IsSplitViewEnabled
    {
        get => _isSplitViewEnabled;
        set
        {
            if (_isSplitViewEnabled != value)
            {
                _isSplitViewEnabled = value;
                OnPropertyChanged(nameof(IsSplitViewEnabled));
                OnPropertyChanged(nameof(IsSingleView));
            }
        }
    }

    public bool IsSingleView => !IsSplitViewEnabled;

    private bool _isGitFullscreen = false;
    public bool IsGitFullscreen
    {
        get => _isGitFullscreen;
        set
        {
            if (_isGitFullscreen != value)
            {
                _isGitFullscreen = value;
                OnPropertyChanged(nameof(IsGitFullscreen));
                OnPropertyChanged(nameof(IsGitNormal));
            }
        }
    }

    public bool IsGitNormal => !IsGitFullscreen;

    private bool _isResourcesUnlocked = false;
    public bool IsResourcesUnlocked
    {
        get => _isResourcesUnlocked;
        set
        {
            if (_isResourcesUnlocked != value)
            {
                _isResourcesUnlocked = value;
                OnPropertyChanged(nameof(IsResourcesUnlocked));
                OnPropertyChanged(nameof(IsResourcesLocked));
            }
        }
    }

    public bool IsResourcesLocked => !IsResourcesUnlocked;

    private bool _isResourcesFullscreen = false;
    public bool IsResourcesFullscreen
    {
        get => _isResourcesFullscreen;
        set
        {
            if (_isResourcesFullscreen != value)
            {
                _isResourcesFullscreen = value;
                OnPropertyChanged(nameof(IsResourcesFullscreen));
                OnPropertyChanged(nameof(IsResourcesNormal));
            }
        }
    }

    public bool IsResourcesNormal => !IsResourcesFullscreen;

    public ObservableCollection<Models.Resource> Resources { get; } = new();

    private DocumentInfo? _selectedDocument;
    public DocumentInfo? SelectedDocument
    {
        get => _selectedDocument;
        set
        {
            if (_selectedDocument != value)
            {
                // Deselect previous document
                if (_selectedDocument != null)
                {
                    _selectedDocument.IsSelected = false;
                }

                _selectedDocument = value;

                // Select new document and update content
                if (_selectedDocument != null)
                {
                    _selectedDocument.IsSelected = true;
                    MarkdownContent = _selectedDocument.Content;
                }

                OnPropertyChanged(nameof(SelectedDocument));
            }
        }
    }

    private string _markdownContent = @"# Architecture Overview

## 系统架构说明

本文档描述了项目的整体架构设计和关键技术决策。

### 核心技术栈

- **前端框架**: React 18.2 + TypeScript
- **状态管理**: Redux Toolkit
- **UI 组件库**: Ant Design 5.0
- **后端服务**: Spring Boot 3.0
- **数据库**: PostgreSQL 14

### 代码示例

#### API 端点定义

```csharp
[ApiController]
[Route(""api/[controller]"")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet(""{id}"")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        var user = await _userService.GetByIdAsync(id);
        return user != null ? Ok(user) : NotFound();
    }
}
```

#### 配置示例

```json
{
  ""ConnectionStrings"": {
    ""DefaultConnection"": ""Host=localhost;Database=myapp;Username=postgres;Password=****""
  },
  ""Logging"": {
    ""LogLevel"": {
      ""Default"": ""Information"",
      ""Microsoft.AspNetCore"": ""Warning""
    }
  }
}
```

### 架构决策

> **重要提示**: 我们选择使用微服务架构来提高系统的可扩展性和维护性。每个服务都是独立部署和扩展的。

#### 服务发现

我们使用 Eureka 作为服务注册中心：

1. 所有微服务启动时向 Eureka 注册
2. API 网关通过 Eureka 发现可用服务
3. 支持动态扩容和负载均衡

### 待办事项

- [ ] 重构支付网关集成
- [x] 升级 Spring Cloud 版本
- [ ] 实现分布式追踪
- [x] 添加 API 文档

### 性能指标

| 指标 | 目标值 | 当前值 | 状态 |
|------|--------|--------|------|
| API 响应时间 | < 200ms | 150ms | ✅ 达标 |
| 数据库查询 | < 100ms | 80ms | ✅ 达标 |
| 页面加载时间 | < 2s | 2.5s | ⚠️ 需优化 |

---

**最后更新**: 2024-05-19
**作者**: Development Team";

    public string MarkdownContent
    {
        get => _markdownContent;
        set
        {
            if (_markdownContent != value)
            {
                _markdownContent = value;
                OnPropertyChanged(nameof(MarkdownContent));
            }
        }
    }

    public MainWindowViewModel()
    {
        LoadSampleData();
        LoadSampleDocuments();
    }

    public void SelectDocument(DocumentInfo document)
    {
        SelectedDocument = document;
    }

    public void AddDocument(DocumentInfo document)
    {
        Documents.Add(document);
        SelectedDocument = document;
    }

    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public void ToggleEditMode()
    {
        IsEditing = !IsEditing;
    }

    public void ToggleSidebar()
    {
        IsSidebarCollapsed = !IsSidebarCollapsed;
    }

    public void ToggleLibraryFullscreen()
    {
        IsLibraryFullscreen = !IsLibraryFullscreen;
    }

    public void ToggleSplitView()
    {
        IsSplitViewEnabled = !IsSplitViewEnabled;
    }

    public void ToggleGitFullscreen()
    {
        IsGitFullscreen = !IsGitFullscreen;
    }

    public void ToggleResourcesFullscreen()
    {
        IsResourcesFullscreen = !IsResourcesFullscreen;
    }

    private void LoadSampleData()
    {
        // Create E-Commerce Backend project with its data
        var ecommerceProject = new Project
        {
            Name = "E-Commerce Backend",
            Path = "/Users/dev/work/ecommerce-api",
            IsActive = true
        };
        var commit1 = new CommitInfo
        {
            Message = "fix: payment callback handling",
            Author = "Me",
            ShortHash = "a1b3c3d",
            Timestamp = DateTime.Now.AddMinutes(-10),
            RelativeTime = "10 mins ago"
        };
        commit1.FilesChanged.Add("src/services/PaymentService.cs");
        commit1.FilesChanged.Add("src/controllers/PaymentController.cs");
        commit1.FilesChanged.Add("tests/PaymentService.test.cs");
        ecommerceProject.RecentCommits.Add(commit1);

        var commit2 = new CommitInfo
        {
            Message = "feat: add stripe webhook",
            Author = "Me",
            ShortHash = "e5f6g7h",
            Timestamp = DateTime.Now.AddHours(-5),
            RelativeTime = "2024-05-19 14:20"
        };
        commit2.FilesChanged.Add("src/webhooks/StripeWebhook.cs");
        commit2.FilesChanged.Add("src/models/WebhookEvent.cs");
        ecommerceProject.RecentCommits.Add(commit2);

        var commit3 = new CommitInfo
        {
            Message = "chore: update deps",
            Author = "Alex",
            ShortHash = "18j9kk1",
            Timestamp = DateTime.Now.AddDays(-1),
            RelativeTime = "2024-05-18 11:00"
        };
        commit3.FilesChanged.Add("package.json");
        commit3.FilesChanged.Add("package-lock.json");
        ecommerceProject.RecentCommits.Add(commit3);
        ecommerceProject.DiskUsage.Add(new DiskUsageInfo { Category = "CODE", SizeMB = 120, Color = "#4A9EFF" });
        ecommerceProject.DiskUsage.Add(new DiskUsageInfo { Category = "IMAGE", SizeMB = 50, Color = "#00D9B5" });
        ecommerceProject.DiskUsage.Add(new DiskUsageInfo { Category = "CONFIG", SizeMB = 5, Color = "#FFB84D" });
        ecommerceProject.DiskUsage.Add(new DiskUsageInfo { Category = "OTHER", SizeMB = 275, Color = "#6B7280" });
        Projects.Add(ecommerceProject);

        // Create Admin Dashboard UI project with its data
        var adminProject = new Project
        {
            Name = "Admin Dashboard UI",
            Path = "/Users/dev/work/admin-ui"
        };
        adminProject.RecentCommits.Add(new CommitInfo
        {
            Message = "feat: add dark mode toggle",
            Author = "Sarah",
            ShortHash = "f2a8b9c",
            Timestamp = DateTime.Now.AddHours(-2),
            RelativeTime = "2 hours ago"
        });
        adminProject.RecentCommits.Add(new CommitInfo
        {
            Message = "fix: sidebar navigation bug",
            Author = "Me",
            ShortHash = "d4e5f6g",
            Timestamp = DateTime.Now.AddHours(-8),
            RelativeTime = "2024-05-19 08:30"
        });
        adminProject.DiskUsage.Add(new DiskUsageInfo { Category = "CODE", SizeMB = 85, Color = "#4A9EFF" });
        adminProject.DiskUsage.Add(new DiskUsageInfo { Category = "IMAGE", SizeMB = 120, Color = "#00D9B5" });
        adminProject.DiskUsage.Add(new DiskUsageInfo { Category = "CONFIG", SizeMB = 3, Color = "#FFB84D" });
        adminProject.DiskUsage.Add(new DiskUsageInfo { Category = "OTHER", SizeMB = 92, Color = "#6B7280" });
        Projects.Add(adminProject);

        // Load active project data
        var activeProject = Projects.FirstOrDefault(p => p.IsActive);
        if (activeProject != null)
        {
            LoadProjectData(activeProject);
        }
    }

    public void LoadProjectData(Project project)
    {
        // Clear current data
        RecentCommits.Clear();
        DiskUsage.Clear();

        // Load project-specific data
        foreach (var commit in project.RecentCommits)
        {
            RecentCommits.Add(commit);
        }

        foreach (var usage in project.DiskUsage)
        {
            DiskUsage.Add(usage);
        }

        TotalDiskUsageMB = DiskUsage.Sum(d => d.SizeMB);

        // Load resources
        Resources.Add(new Models.Resource
        {
            Name = "Dev Database",
            Type = "DATABASE",
            Host = "192.168.1.10",
            Port = "5432",
            Username = "postgres",
            Password = "db_pass_2024",
            Remarks = "Main transactional DB"
        });
        Resources.Add(new Models.Resource
        {
            Name = "Redis Cache",
            Type = "REDIS",
            Host = "192.168.1.15",
            Port = "6379",
            Username = "default",
            Password = "redis_secret_key",
            Remarks = "Session storage"
        });
    }

    private void LoadSampleDocuments()
    {
        var archDoc = new DocumentInfo
        {
            Title = "Architecture Overview",
            Icon = "📘",
            CreatedDate = new DateTime(2024, 5, 19),
            Content = @"# Architecture Overview

## 系统架构说明

本文档描述了项目的整体架构设计和关键技术决策。

### 核心技术栈

- **前端框架**: React 18.2 + TypeScript
- **状态管理**: Redux Toolkit
- **UI 组件库**: Ant Design 5.0
- **后端服务**: Spring Boot 3.0
- **数据库**: PostgreSQL 14

### 代码示例

#### API 端点定义

```csharp
[ApiController]
[Route(""api/[controller]"")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet(""{id}"")]
    public async Task<ActionResult<UserDto>> GetUser(int id)
    {
        var user = await _userService.GetByIdAsync(id);
        return user != null ? Ok(user) : NotFound();
    }
}
```

#### 配置示例

```json
{
  ""ConnectionStrings"": {
    ""DefaultConnection"": ""Host=localhost;Database=myapp;Username=postgres;Password=****""
  },
  ""Logging"": {
    ""LogLevel"": {
      ""Default"": ""Information"",
      ""Microsoft.AspNetCore"": ""Warning""
    }
  }
}
```

### 架构决策

> **重要提示**: 我们选择使用微服务架构来提高系统的可扩展性和维护性。每个服务都是独立部署和扩展的。

#### 服务发现

我们使用 Eureka 作为服务注册中心：

1. 所有微服务启动时向 Eureka 注册
2. API 网关通过 Eureka 发现可用服务
3. 支持动态扩容和负载均衡

### 待办事项

- [ ] 重构支付网关集成
- [x] 升级 Spring Cloud 版本
- [ ] 实现分布式追踪
- [x] 添加 API 文档

### 性能指标

| 指标 | 目标值 | 当前值 | 状态 |
|------|--------|--------|------|
| API 响应时间 | < 200ms | 150ms | ✅ 达标 |
| 数据库查询 | < 100ms | 80ms | ✅ 达标 |
| 页面加载时间 | < 2s | 2.5s | ⚠️ 需优化 |

---

**最后更新**: 2024-05-19
**作者**: Development Team"
        };

        var apiDoc = new DocumentInfo
        {
            Title = "API Endpoints",
            Icon = "📝",
            CreatedDate = new DateTime(2024, 5, 18),
            Content = @"# API Endpoints

## RESTful API 接口文档

### 用户管理 API

#### 获取用户列表

```http
GET /api/users
```

**响应示例**:
```json
{
  ""data"": [
    {
      ""id"": 1,
      ""name"": ""张三"",
      ""email"": ""zhangsan@example.com""
    }
  ],
  ""total"": 100,
  ""page"": 1
}
```

#### 创建用户

```http
POST /api/users
Content-Type: application/json

{
  ""name"": ""李四"",
  ""email"": ""lisi@example.com"",
  ""password"": ""secure_password""
}
```

### 认证 API

#### 登录

```http
POST /api/auth/login
Content-Type: application/json

{
  ""email"": ""user@example.com"",
  ""password"": ""password123""
}
```

**响应**:
```json
{
  ""token"": ""eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."",
  ""expiresIn"": 3600
}
```

### 注意事项

- 所有 API 需要在 Header 中携带 `Authorization: Bearer <token>`
- 请求频率限制: 100次/分钟
- 数据格式统一使用 JSON"
        };

        var dbDoc = new DocumentInfo
        {
            Title = "Database Schema",
            Icon = "🗄️",
            CreatedDate = new DateTime(2024, 5, 17),
            Content = @"# Database Schema

## 数据库设计文档

### Users 表

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INTEGER | 主键，自增 |
| name | VARCHAR(100) | 用户名 |
| email | VARCHAR(255) | 邮箱，唯一索引 |
| password_hash | VARCHAR(255) | 密码哈希 |
| created_at | TIMESTAMP | 创建时间 |
| updated_at | TIMESTAMP | 更新时间 |

### Projects 表

| 字段 | 类型 | 说明 |
|------|------|------|
| id | INTEGER | 主键，自增 |
| name | VARCHAR(200) | 项目名称 |
| path | TEXT | 项目路径 |
| user_id | INTEGER | 所属用户，外键 |
| is_active | BOOLEAN | 是否活跃 |
| created_at | TIMESTAMP | 创建时间 |

### 索引策略

```sql
CREATE INDEX idx_users_email ON users(email);
CREATE INDEX idx_projects_user_id ON projects(user_id);
CREATE INDEX idx_projects_is_active ON projects(is_active);
```"
        };

        var deployDoc = new DocumentInfo
        {
            Title = "Deployment Guide",
            Icon = "🚀",
            CreatedDate = new DateTime(2024, 5, 16),
            Content = @"# Deployment Guide

## 部署指南

### 环境要求

- .NET 8.0 SDK
- PostgreSQL 14+
- Redis 7.0+
- Node.js 18+

### 部署步骤

1. **克隆代码**
```bash
git clone https://github.com/yourorg/project.git
cd project
```

2. **安装依赖**
```bash
dotnet restore
npm install
```

3. **配置环境变量**
```bash
cp .env.example .env
# 编辑 .env 文件，填入实际配置
```

4. **数据库迁移**
```bash
dotnet ef database update
```

5. **启动应用**
```bash
dotnet run --project src/Api
```

### Docker 部署

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app
COPY . .
RUN dotnet publish -c Release -o out

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/out .
ENTRYPOINT [""dotnet"", ""Api.dll""]
```"
        };

        var testDoc = new DocumentInfo
        {
            Title = "Testing Strategy",
            Icon = "🧪",
            CreatedDate = new DateTime(2024, 5, 15),
            Content = @"# Testing Strategy

## 测试策略文档

### 测试金字塔

```
        /\
       /  \      E2E Tests (10%)
      /____\
     /      \    Integration Tests (30%)
    /________\
   /          \  Unit Tests (60%)
  /____________\
```

### 单元测试

使用 xUnit 编写单元测试：

```csharp
public class UserServiceTests
{
    [Fact]
    public async Task GetUser_WithValidId_ReturnsUser()
    {
        // Arrange
        var service = new UserService();

        // Act
        var result = await service.GetUserAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
    }
}
```

### 测试覆盖率目标

- 整体覆盖率: > 80%
- 核心业务逻辑: > 90%
- UI 层: > 60%

### CI/CD 集成

每次提交都会自动运行测试套件：

```yaml
test:
  script:
    - dotnet test --collect:""XPlat Code Coverage""
    - dotnet reportgenerator
```"
        };

        Documents.Add(archDoc);
        Documents.Add(apiDoc);
        Documents.Add(dbDoc);
        Documents.Add(deployDoc);
        Documents.Add(testDoc);

        // Set first document as selected
        if (Documents.Count > 0)
        {
            SelectedDocument = Documents[0];
        }
    }
}
