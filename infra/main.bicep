param location string = 'eastus'
param appServiceName string
param frontendName string

resource appServicePlan 'Microsoft.Web/serverfarms@2022-09-01' = {
  name: 'task-plan'
  location: location
  sku: { name: 'B1' tier: 'Basic' capacity: 1 }
}

resource appService 'Microsoft.Web/sites@2022-09-01' = {
  name: appServiceName
  location: location
  properties: { serverFarmId: appServicePlan.id httpsOnly: true }
}

output appServiceUrl string = appService.properties.defaultHostName
