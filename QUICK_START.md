# Quick Start - DevOps Infrastructure

Get your DevOps system up and running in 10 minutes.

## 1. Get GitHub Token (2 min)

1. Go to https://github.com/settings/tokens
2. Click "Generate new token" → "Classic"
3. Name: `DevOps MCP Server`
4. Select: `repo`, `workflow`, `project`
5. Copy token (save safely!)

## 2. Install & Configure (2 min)

```bash
cd merge-mansion-devops
npm install
cp .env.example .env
```

Edit `.env`:
```env
GITHUB_TOKEN=paste_your_token_here
GITHUB_OWNER=your-username
GITHUB_REPO=merge-mansion-clone
PORT=3000
```

## 3. Start Server (1 min)

```bash
npm start
```

Should show:
```
✓ Repository created/verified
✓ Workflows configured
✓ Project board created
✓ DevOps MCP Server running on http://localhost:3000
```

## 4. Open Dashboard (1 min)

**Option A**: Direct file
```bash
open dashboard.html
```

**Option B**: Python server
```bash
python -m http.server 8080
# Visit http://localhost:8080/dashboard.html
```

## 5. Create Your First Issue (2 min)

1. Click "Create Issue" tab
2. Title: "Test DevOps Setup"
3. Type: Feature
4. Priority: Medium
5. Click "Create Issue"

## 6. Verify (2 min)

1. Check dashboard shows new issue
2. Go to GitHub repository
3. Click Issues
4. See your issue there!

**Done!** Your DevOps infrastructure is working! 🎉

## Next Steps

### Set Up Notifications
- GitHub Settings → Notifications
- Enable email alerts

### Customize Dashboard
- Edit `dashboard.html`
- Change colors, add metrics
- Add your team info

### Create More Issues
- Use dashboard form
- Or create directly in GitHub
- Both auto-sync!

### Explore Workflows
- Go to GitHub → Actions tab
- See build/test/deploy workflows
- They auto-run on commits

## Common Commands

```bash
# Start server only
npm start

# Start dev mode (auto-reload)
npm run dev

# Open dashboard
npm run dashboard

# Run tests
npm test

# Check health
curl http://localhost:3000/health
```

## Troubleshooting

### "npm: command not found"
Install Node.js from nodejs.org

### "GitHub token error"
- Verify token copied correctly
- Check scopes: repo, workflow, project
- Regenerate if needed

### "Can't create repository"
- Verify GITHUB_OWNER is correct
- Check token permissions
- Repository may already exist

### "Dashboard shows no issues"
- Refresh manually
- Check API: curl http://localhost:3000/health
- Check browser console (F12)

## What's Running

**Server** (http://localhost:3000)
- REST API for issues
- GitHub integration
- Metric collection
- Health endpoint

**Dashboard** (dashboard.html)
- Issue viewer
- Pipeline monitor
- Issue creator
- Documentation

**GitHub**
- Repository (your-repo)
- Issues (tracked)
- Workflows (automated)
- Project board

## Key Files

- `mcp-server.js` - Main DevOps server
- `dashboard.html` - Web interface
- `.env` - Configuration
- `package.json` - Dependencies

## Documentation

For more details, see:
- `README.md` - Full overview
- `DEVOPS_SETUP.md` - Detailed setup
- `GITHUB_SETUP.md` - GitHub config
- `ARCHITECTURE.md` - System design

## Ready to Develop

Your DevOps infrastructure is ready! Now:

1. Start making requests
2. Issues auto-create
3. Track in dashboard
4. See in GitHub
5. Pipelines run automatically
6. Build → Test → Deploy → Track

## Tips

- Refresh dashboard frequently
- Check GitHub for details
- Use labels for organization
- Link related issues
- Mention team members

---

**You're all set!** Start creating issues and tracking your development!

For help: See README.md or DEVOPS_SETUP.md
