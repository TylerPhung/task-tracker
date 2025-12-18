param(
    [switch] = True,
    [switch] = True
)

function Run-Backend {
    Push-Location .\TaskTracker.Api
    dotnet restore
    dotnet build -c Release
    dotnet test ..\TaskTracker.Api.Tests\TaskTracker.Api.Tests.csproj -c Release
    if () { dotnet run --project .\TaskTracker.Api.csproj --urls http://localhost:5000 }
    Pop-Location
}

function Run-Frontend {
    Push-Location .\frontend
    npm ci
    if () { npx ng serve --proxy-config proxy.conf.json }
    Pop-Location
}

if () { Start-Job -ScriptBlock { Run-Backend } | Out-Null; Start-Sleep -Seconds 2 }
if () { Run-Frontend }
