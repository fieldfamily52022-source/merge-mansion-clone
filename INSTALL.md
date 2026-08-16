# Complete Installation Guide

## Automated Setup (Recommended)

Everything is automated! Just run these commands:

### Step 1: Get GitHub Token (5 minutes)

Go to: https://github.com/settings/tokens

1. Click "Generate new token (classic)"
2. Name: `DevOps MCP Server`
3. Select scopes:
   - ✅ `repo`
   - ✅ `workflow`
   - ✅ `project`
4. Click "Generate token"
5. **COPY THE TOKEN** (you won't see it again!)

### Step 2: Run Automated Setup (10 minutes)

**On Windows:**
```powershell
cd C:\Users\Owner\merge-mansion-devops
npm install
node setup.js
```

**On Mac/Linux:**
```bash
cd ~/merge-mansion-devops
npm install
node setup.js
```

### Step 3: Follow Prompts

The script will ask for:
1. Your GitHub token (paste the one you copied)
2. Your GitHub username
3. Repository name (default: merge-mansion-clone)

That's it! The script will:
✅ Create `.env` file  
✅ Install all dependencies  
✅ Initialize GitHub repository  
✅ Create workflows  
✅ Create project board  

### Step 4: Start the System

**Terminal 1:**
```bash
npm start
```

Should show:
```
✓ DevOps MCP Server running on http://localhost:3000
```

**Terminal 2:**
```bash
# On Windows
start dashboard.html

# On Mac
open dashboard.html

# On Linux
xdg-open dashboard.html
```

### Step 5: You're Done! 🎉

Dashboard should be open with:
- Issue creation form
- Pipelines tab
- Metrics display
- GitHub sync working

---

## Manual Setup (If Automated Doesn't Work)

### 1. Manual Installation

```bash
cd merge-mansion-devops
npm install
```

### 2. Create .env File

Create file named `.env`:
```env
GITHUB_TOKEN=your_token_here
GITHUB_OWNER=your_username
GITHUB_REPO=merge-mansion-clone
PORT=3000
NODE_ENV=production
```

### 3. Start Server

```bash
npm start
```

### 4. Manual GitHub Setup

See `GITHUB_SETUP.md` for manual configuration

---

## Troubleshooting Installation

### "node: command not found"
Install Node.js from https://nodejs.org

### "npm install fails"
```bash
# Clear cache and retry
npm cache clean --force
npm install
```

### "Can't read .env"
Make sure file is named `.env` (not `.env.txt`)

### "API won't start"
```bash
# Check port 3000 is free
lsof -i :3000

# Use different port
PORT=8000 npm start
```

### "Dashboard won't load"
```bash
# Try Python server instead
python -m http.server 8080
# Visit http://localhost:8080/dashboard.html
```

---

## Full Setup Checklist

- [ ] Install Node.js 16+
- [ ] Get GitHub token
- [ ] cd to merge-mansion-devops folder
- [ ] Run: npm install
- [ ] Run: node setup.js
- [ ] Answer prompts with token/username/repo
- [ ] Wait for completion
- [ ] Run: npm start (Terminal 1)
- [ ] Open: dashboard.html (Terminal 2)
- [ ] See dashboard open
- [ ] Create test issue
- [ ] Verify GitHub sync
- [ ] Done! 🎉

---

## What Gets Installed

### npm Packages
- @octokit/rest - GitHub API
- dotenv - Environment config
- express - HTTP server (embedded)
- cors - Cross-origin support

### Files Created
- .env - Configuration
- .github/workflows/*.yml - CI/CD pipelines
- Project board on GitHub
- Labels on GitHub

### What's Ready
- ✅ MCP Server running
- ✅ Dashboard accessible
- ✅ GitHub synced
- ✅ Pipelines ready
- ✅ Issue tracking active

---

## Next Steps After Installation

1. **Create test issue** via dashboard
2. **Verify GitHub sync** in repository
3. **Customize colors** in dashboard.html (optional)
4. **Add team members** in GitHub settings (optional)
5. **Start development** and track everything!

---

## Support

- **Quick questions**: See README.md
- **Setup issues**: See this file
- **GitHub config**: See GITHUB_SETUP.md
- **Full guide**: See DEVOPS_SETUP.md
- **System design**: See ARCHITECTURE.md

---

**Installation complete!** Your DevOps infrastructure is ready.

See QUICK_START.md for next steps.
