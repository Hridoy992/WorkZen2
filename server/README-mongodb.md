Quick MongoDB setup and run instructions (Windows)

1) Try Docker (recommended):

- If you have Docker Desktop installed:

```powershell
# run once to start a MongoDB container
docker run -d --name mongodb -p 27017:27017 -v mongodbdata:/data/db mongo:6.0
```

2) If you don't have Docker, run `mongod` directly:

- Install MongoDB Community Server from https://www.mongodb.com/try/download/community
- Create data folder and start:

```powershell
mkdir C:\data\db
mongod --dbpath C:\data\db
```

3) Use MongoDB Atlas (cloud):

- Create a free cluster on https://www.mongodb.com/cloud/atlas
- Get the connection string (URI) and set as environment variable before running the server:

```powershell
$env:MongoDb__ConnectionString = 'your-atlas-connection-string'
$env:MongoDb__DatabaseName = 'WorkZenDb'
cd server
dotnet run
```

4) Run the helper script (created at `server/start-mongo.ps1`):

```powershell
# run in PowerShell
cd server
.\start-mongo.ps1
```

5) After MongoDB is running, start the backend:

```powershell
cd server
dotnet run
```

6) Test the API (example):

```powershell
Invoke-RestMethod http://localhost:5000/api/department
```

If you get `{ "success": true, "departments": [...] }`, MongoDB is connected and the backend is storing/fetching data correctly.

If you want, tell me which option you prefer and I can give specific commands or adjust `server/appsettings.json` to use your Atlas URI.