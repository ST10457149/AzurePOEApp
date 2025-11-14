# Azure POE Application - Deployment Guide

Complete step-by-step guide to deploy the application to Azure.

## 📋 Prerequisites

- Azure subscription (free trial available)
- Visual Studio 2022 with Azure tools
- Azure CLI installed
- Git installed

## 🚀 Deployment Steps

### Phase 1: Prepare Azure Resources

#### 1.1 Create Resource Group
```bash
az group create --name AzurePOEApp-RG --location eastus
```

#### 1.2 Create SQL Server
```bash
az sql server create \
  --resource-group AzurePOEApp-RG \
  --name azurepoesqlserver \
  --admin-user azureuser \
  --admin-password YourSecurePassword123!
```

#### 1.3 Create SQL Database
```bash
az sql db create \
  --resource-group AzurePOEApp-RG \
  --server azurepoesqlserver \
  --name AzurePOEAppDb \
  --service-objective S0
```

#### 1.4 Configure Firewall
```bash
az sql server firewall-rule create \
  --resource-group AzurePOEApp-RG \
  --server azurepoesqlserver \
  --name AllowAzureServices \
  --start-ip-address 0.0.0.0 \
  --end-ip-address 0.0.0.0
```

#### 1.5 Create Storage Account
```bash
az storage account create \
  --resource-group AzurePOEApp-RG \
  --name azurepoestorage \
  --location eastus \
  --sku Standard_LRS
```

#### 1.6 Create App Service Plan
```bash
az appservice plan create \
  --resource-group AzurePOEApp-RG \
  --name AzurePOEApp-Plan \
  --sku B1 \
  --is-linux
```

#### 1.7 Create Web App
```bash
az webapp create \
  --resource-group AzurePOEApp-RG \
  --plan AzurePOEApp-Plan \
  --name azurepoestoreapp \
  --runtime "DOTNET|6.0"
```

### Phase 2: Configure Application

#### 2.1 Update Connection Strings

1. Open Azure Portal
2. Navigate to App Service → azurepoestoreapp
3. Settings → Configuration
4. Add Application Settings:

```
Name: ConnectionStrings:DefaultConnection
Value: Server=tcp:azurepoesqlserver.database.windows.net,1433;Initial Catalog=AzurePOEAppDb;Persist Security Info=False;User ID=azureuser;Password=YourSecurePassword123!;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;
```

#### 2.2 Add Storage Connection String

```
Name: ConnectionStrings:AzureStorage
Value: DefaultEndpointsProtocol=https;AccountName=azurepoestorage;AccountKey=YOUR_STORAGE_KEY;EndpointSuffix=core.windows.net
```

#### 2.3 Add Application Settings

```
Name: ASPNETCORE_ENVIRONMENT
Value: Production

Name: WEBSITE_RUN_FROM_PACKAGE
Value: 1
```

### Phase 3: Deploy Application

#### 3.1 From Visual Studio

1. Right-click project → Publish
2. Select "Azure" as target
3. Select "Azure App Service (Windows)"
4. Select your subscription
5. Select resource group: AzurePOEApp-RG
6. Select app service: azurepoestoreapp
7. Click "Finish"
8. Click "Publish"

#### 3.2 From Command Line

```bash
# Build the application
dotnet build --configuration Release

# Publish to folder
dotnet publish --configuration Release --output ./publish

# Deploy to Azure
az webapp deployment source config-zip \
  --resource-group AzurePOEApp-RG \
  --name azurepoestoreapp \
  --src-path ./publish.zip
```

### Phase 4: Database Migration

#### 4.1 Update Database on Azure

1. Open Package Manager Console in Visual Studio
2. Run migration:
```powershell
Update-Database -Connection "Server=tcp:azurepoesqlserver.database.windows.net,1433;Initial Catalog=AzurePOEAppDb;Persist Security Info=False;User ID=azureuser;Password=YourSecurePassword123!;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
```

Or use Azure CLI:
```bash
az sql db update \
  --resource-group AzurePOEApp-RG \
  --server azurepoesqlserver \
  --name AzurePOEAppDb \
  --backup-storage-redundancy Geo
```

### Phase 5: Deploy Azure Functions

#### 5.1 Create Function App

```bash
az functionapp create \
  --resource-group AzurePOEApp-RG \
  --consumption-plan-location eastus \
  --runtime dotnet \
  --runtime-version 6 \
  --functions-version 4 \
  --name azurepoefunctions \
  --storage-account azurepoestorage
```

#### 5.2 Deploy Functions from Visual Studio

1. Right-click AzureFunctions project → Publish
2. Select "Azure Functions"
3. Select "Create new Azure Function App"
4. Configure:
   - Name: azurepoefunctions
   - Subscription: Your subscription
   - Resource Group: AzurePOEApp-RG
   - Plan Type: Consumption
   - Location: East US
   - Storage: azurepoestorage
5. Click "Create and Publish"

#### 5.3 Configure Function Settings

```bash
az functionapp config appsettings set \
  --name azurepoefunctions \
  --resource-group AzurePOEApp-RG \
  --settings \
    DefaultConnection="Server=tcp:azurepoesqlserver.database.windows.net,1433;..." \
    StorageAccount="azurepoestorage" \
    QueueName="order-processing-queue"
```

### Phase 6: Configure Monitoring

#### 6.1 Create Application Insights

```bash
az monitor app-insights component create \
  --app azurepoestoreapp \
  --location eastus \
  --resource-group AzurePOEApp-RG
```

#### 6.2 Link to App Service

1. Go to App Service → azurepoestoreapp
2. Settings → Application Insights
3. Select the created Application Insights instance
4. Click "Apply"

### Phase 7: Enable HTTPS & Custom Domain

#### 7.1 Add Custom Domain

```bash
az webapp config hostname add \
  --resource-group AzurePOEApp-RG \
  --webapp-name azurepoestoreapp \
  --hostname yourdomain.com
```

#### 7.2 Enable SSL Certificate

1. Go to App Service → azurepoestoreapp
2. Settings → TLS/SSL settings
3. Select "Private Key Certificates"
4. Upload or create certificate

#### 7.3 Enforce HTTPS

1. Settings → Configuration
2. Add: HTTPS_ONLY = On
3. Save

## 🔒 Security Best Practices

### 1. Secrets Management
- Use Azure Key Vault for sensitive data
- Never commit secrets to repository
- Rotate passwords regularly

### 2. Network Security
- Enable firewall rules
- Use Virtual Networks
- Restrict IP access

### 3. Database Security
- Enable encryption at rest
- Use SQL authentication
- Regular backups

### 4. Application Security
- Keep dependencies updated
- Enable HTTPS
- Implement rate limiting
- Use security headers

## 📊 Monitoring & Logging

### 1. Application Insights
- Track application performance
- Monitor exceptions
- Analyze user behavior
- Set up alerts

### 2. Log Analytics
```bash
az monitor log-analytics workspace create \
  --resource-group AzurePOEApp-RG \
  --workspace-name azurepoelogs
```

### 3. Set Up Alerts
1. Go to Application Insights
2. Alerts → New alert rule
3. Configure conditions
4. Set notification actions

## 🔄 Continuous Deployment

### 1. GitHub Integration

```bash
az webapp deployment github-actions add \
  --repo-url https://github.com/username/AzurePOEApp \
  --branch main \
  --resource-group AzurePOEApp-RG \
  --name azurepoestoreapp
```

### 2. Azure DevOps Pipeline

Create `azure-pipelines.yml`:
```yaml
trigger:
  - main

pool:
  vmImage: 'windows-latest'

variables:
  buildConfiguration: 'Release'

steps:
- task: DotNetCoreCLI@2
  inputs:
    command: 'build'
    arguments: '--configuration $(buildConfiguration)'

- task: DotNetCoreCLI@2
  inputs:
    command: 'publish'
    publishWebProjects: true
    arguments: '--configuration $(buildConfiguration) --output $(Build.ArtifactStagingDirectory)'

- task: AzureWebApp@1
  inputs:
    azureSubscription: 'Azure Subscription'
    appType: 'webAppLinux'
    appName: 'azurepoestoreapp'
    package: '$(Build.ArtifactStagingDirectory)/**/*.zip'
```

## 📈 Scaling Configuration

### 1. App Service Scale Up
```bash
az appservice plan update \
  --resource-group AzurePOEApp-RG \
  --name AzurePOEApp-Plan \
  --sku S1
```

### 2. Auto Scale
```bash
az monitor autoscale create \
  --resource-group AzurePOEApp-RG \
  --resource azurepoestoreapp \
  --resource-type "Microsoft.Web/sites" \
  --agg-method Average \
  --metric-name CpuPercentage \
  --min-count 1 \
  --max-count 3 \
  --threshold 70
```

## 🧪 Testing Deployment

### 1. Health Check
```bash
curl https://azurepoestoreapp.azurewebsites.net/
```

### 2. Database Connectivity
- Navigate to application
- Try to register and login
- Create an order

### 3. Function Testing
- Check Azure Functions in portal
- Monitor function execution
- Check logs

## 🔧 Troubleshooting

### Application Won't Start
1. Check Application Insights logs
2. Verify connection strings
3. Check .NET version compatibility
4. Review deployment logs

### Database Connection Fails
1. Check firewall rules
2. Verify connection string
3. Ensure database exists
4. Check SQL Server status

### Functions Not Triggering
1. Check function app logs
2. Verify queue name
3. Check storage connection
4. Monitor function execution

## 📝 Post-Deployment Checklist

- [ ] Application loads successfully
- [ ] User registration works
- [ ] Login/logout functional
- [ ] Products display correctly
- [ ] Cart operations work
- [ ] Orders can be created
- [ ] Database migrations applied
- [ ] Azure Functions running
- [ ] Monitoring enabled
- [ ] Backups configured
- [ ] SSL certificate installed
- [ ] Custom domain configured

## 🚀 Production Readiness

### Before Going Live
1. Load testing
2. Security audit
3. Performance optimization
4. Backup strategy
5. Disaster recovery plan
6. Monitoring setup
7. Documentation complete
8. Team training

### Maintenance Plan
- Weekly backups
- Monthly security updates
- Quarterly performance review
- Annual disaster recovery test

---

**Deployment Guide Version**: 1.0
**Last Updated**: 2024
**Status**: Production Ready
