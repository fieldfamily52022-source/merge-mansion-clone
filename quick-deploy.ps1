# Merge Mansion DevOps - Quick Deploy Script
# This script pushes all files to your GitHub repository

# Repository info (update if needed)
$owner = "fieldfamily52022-source"
$repo = "merge-mansion-clone"
$gitUrl = "https://github.com/$owner/$repo.git"

Write-Host "🚀 Merge Mansion DevOps - Quick Deploy" -ForegroundColor Cyan
Write-Host "======================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "📍 Repository: https://github.com/$owner/$repo" -ForegroundColor Green
Write-Host ""

# Step 1: Create temporary directory
Write-Host "📁 Setting up deployment..." -ForegroundColor Yellow
$deployDir = "C:\Users\Owner\merge-mansion-deploy"
if (Test-Path $deployDir) {
    Remove-Item -Recurse -Force $deployDir
}
New-Item -ItemType Directory -Path $deployDir | Out-Null
Set-Location $deployDir

# Step 2: Copy all files from merge-mansion-devops
Write-Host "📋 Copying files..." -ForegroundColor Yellow
Copy-Item -Path "C:\Users\Owner\merge-mansion-devops\*" -Destination $deployDir -Recurse -Force

# Step 3: Initialize git
Write-Host "📝 Initializing Git..." -ForegroundColor Yellow
git init
git config user.email "devops@merge-mansion.local"
git config user.name "DevOps Automation"

# Step 4: Add and commit
Write-Host "✍️  Committing files..." -ForegroundColor Yellow
git add .
git commit -m "🚀 Initial DevOps Infrastructure Setup - Automated Deployment"

# Step 5: Add remote and push
Write-Host "🔗 Connecting to GitHub..." -ForegroundColor Yellow
git remote add origin $gitUrl
git branch -M main

Write-Host "⬆️  Pushing to GitHub..." -ForegroundColor Yellow
git push -u origin main

Write-Host ""
Write-Host "✅ Deployment Complete!" -ForegroundColor Green
Write-Host ""
Write-Host "📍 Your repository: https://github.com/$owner/$repo" -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Go back to your project directory:"
Write-Host "   cd C:\Users\Owner\merge-mansion-devops" -ForegroundColor Gray
Write-Host ""
Write-Host "2. Start the DevOps server:"
Write-Host "   npm start" -ForegroundColor Gray
Write-Host ""
Write-Host "3. Open dashboard in another terminal:"
Write-Host "   start dashboard.html" -ForegroundColor Gray
Write-Host ""
Write-Host "Your DevOps infrastructure is now live! 🎉" -ForegroundColor Green
