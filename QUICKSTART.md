# Quick Start Guide

## Run the Project in 3 Steps

### Step 1: Create Database
```powershell
cd "d:\Programming\Back End\LearnAPI\Projects\Postly"
dotnet ef migrations add InitialCreate --project src/Postly.Infrastructure/Postly.Infrastructure.csproj --startup-project src/Postly.API/Postly.API.csproj
dotnet ef database update --project src/Postly.Infrastructure/Postly.Infrastructure.csproj --startup-project src/Postly.API/Postly.API.csproj
```

### Step 2: Run the API
```powershell
cd src\Postly.API
dotnet run
```

### Step 3: Test with Swagger
Open your browser and navigate to:
- https://localhost:5001/swagger
- or http://localhost:5000/swagger

## Sample API Request

### Create a Post
```json
POST /api/posts
Content-Type: application/json

{
  "title": "My First Post",
  "content": "This is the content of my first post!",
  "author": "John Doe"
}
```

### Get All Posts
```
GET /api/posts
```

### Get Post by ID
```
GET /api/posts/{guid}
```

### Update Post
```json
PUT /api/posts/{guid}
Content-Type: application/json

{
  "title": "Updated Title",
  "content": "Updated content",
  "author": "John Doe"
}
```

### Delete Post
```
DELETE /api/posts/{guid}
```

## Using with cURL

### Create Post
```bash
curl -X POST "https://localhost:5001/api/posts" -H "Content-Type: application/json" -d "{\"title\":\"Test Post\",\"content\":\"Test Content\",\"author\":\"Test Author\"}"
```

### Get All Posts
```bash
curl -X GET "https://localhost:5001/api/posts"
```

## Project Commands

### Build Solution
```powershell
dotnet build
```

### Run Tests (when added)
```powershell
dotnet test
```

### Clean Solution
```powershell
dotnet clean
```

### Restore Packages
```powershell
dotnet restore
```

## That's It!
You're ready to start developing with Clean Architecture! 🎉
