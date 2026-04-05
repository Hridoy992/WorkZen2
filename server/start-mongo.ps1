# PowerShell helper to start MongoDB locally or via Docker
# Usage: run in elevated PowerShell if needed: .\start-mongo.ps1

function Has-Command($cmd) {
    $which = Get-Command $cmd -ErrorAction SilentlyContinue
    return $which -ne $null
}

if (Has-Command "docker") {
    Write-Host "Docker detected — attempting to run MongoDB container..."
    docker ps -a --format "{{.Names}}" | Select-String "^mongodb$" > $null
    if ($LASTEXITCODE -eq 0) {
        Write-Host "Container 'mongodb' already exists. Starting..."
        docker start mongodb
    } else {
        Write-Host "Pulling and running mongo:6.0 container..."
        docker run -d --name mongodb -p 27017:27017 -v mongodbdata:/data/db mongo:6.0
    }
    Write-Host "Wait 3 seconds and check status..."
    Start-Sleep -Seconds 3
    docker ps --filter "name=mongodb"
    exit
}

if (Has-Command "mongod") {
    Write-Host "mongod found in PATH — starting mongod with default DB path C:\\data\\db"
    if (!(Test-Path -Path "C:\data\db")) {
        Write-Host "Creating C:\\data\\db directory..."
        New-Item -ItemType Directory -Force -Path "C:\data\db" | Out-Null
    }
    Write-Host "Starting mongod in background (leave this shell open to keep it running)..."
    Start-Process -NoNewWindow -FilePath "mongod" -ArgumentList "--dbpath C:\\data\\db"
    exit
}

Write-Host "Neither Docker nor mongod found in PATH. Options:"
Write-Host " - Install MongoDB Community Server: https://www.mongodb.com/try/download/community"
Write-Host " - Install Docker Desktop and run this script again"
Write-Host " - Or use MongoDB Atlas and set environment variable MongoDb__ConnectionString"

exit 1
