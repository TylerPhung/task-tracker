param(
  [string] = 'task-tracker-rg',
  [string] = 'eastus',
  [string] = 'task-api-prod',
  [string] = 'task-app-prod'
)

az group create --name  --location 
az deployment group create --resource-group  --template-file infra/main.bicep --parameters location= appServiceName= frontendName=
