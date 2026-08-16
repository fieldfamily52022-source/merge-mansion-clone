# Deploy to GitHub Now! 

## One Command to Do Everything

This script will automatically:
1. ✅ Create your GitHub repository
2. ✅ Push all code and documentation
3. ✅ Set up workflows (build, test, deploy)
4. ✅ Create issue labels
5. ✅ Create project board
6. ✅ Configure everything

## Step 1: Get GitHub Token

Go to: https://github.com/settings/tokens

1. Click "Generate new token (classic)"
2. Name: `DevOps Deployer`
3. Select scopes:
   - ✅ `repo` (full control)
   - ✅ `workflow` (workflows)
   - ✅ `project` (projects)
4. Click "Generate token"
5. **COPY THE TOKEN** (you'll need it in 30 seconds!)

## Step 2: Run Deployment

Open terminal/PowerShell and run:

```bash
cd merge-mansion-devops
npm install
node deploy-to-github.js
```

## Step 3: Answer Prompts

When prompted, paste:
1. Your GitHub token (from Step 1)
2. Your GitHub username (e.g., "john-doe")
3. Repository name (or press Enter for default)

## Step 4: Wait for Completion

The script will:
- Initialize git locally
- Commit all files
- Create repository on GitHub
- Push all code
- Set up labels and board

Takes about 1-2 minutes.

## Step 5: Done! ✅

Your repository is now on GitHub with everything set up!

Go to: `https://github.com/YOUR_USERNAME/merge-mansion-clone`

---

## What's on GitHub Now

✅ **All Code Files**
- mcp-server.js (DevOps server)
- dashboard.html (Web interface)
- setup.js (Setup automation)
- deploy-to-github.js (Deployment script)

✅ **All Documentation**
- README.md (Overview)
- QUICK_START.md (Fast reference)
- DEVOPS_SETUP.md (Detailed guide)
- GITHUB_SETUP.md (Configuration)
- ARCHITECTURE.md (System design)
- And 8 more guides!

✅ **Workflows**
- build.yml (Build pipeline)
- test.yml (Test pipeline)
- deploy.yml (Deploy pipeline)

✅ **Labels** (8 predefined)
- feature, bug, documentation, chore
- priority/high, priority/medium
- status/in-progress, status/review

✅ **Project Board**
- Automated project tracking
- Ready to link issues

---

## Next Steps After Deployment

1. **Start the DevOps server:**
   ```bash
   npm start
   ```

2. **Open the dashboard** (in another terminal):
   ```bash
   # Windows
   start dashboard.html
   
   # Mac
   open dashboard.html
   
   # Linux
   xdg-open dashboard.html
   ```

3. **Create your first issue:**
   - Click "Create Issue" in dashboard
   - Fill in details
   - Click submit
   - See it appear in GitHub instantly!

---

## Troubleshooting

**"Token invalid"**
- Verify you copied it correctly
- Check it has all 3 scopes (repo, workflow, project)
- Generate a new one if needed

**"Username wrong"**
- Use your GitHub username (not email)
- Case-sensitive!

**"Repository already exists"**
- That's fine! The script will update it
- All files will be pushed

**"Git not found"**
- Install git from https://git-scm.com

---

## Copy & Paste Command

Just run this one command:

```bash
cd merge-mansion-devops && npm install && node deploy-to-github.js
```

Then paste your token and answer 2 questions.

**Done in 2 minutes!** 🚀

---

## You're All Set!

Your complete DevOps infrastructure is now on GitHub, fully configured, and ready to use!

Check it out: `https://github.com/YOUR_USERNAME/merge-mansion-clone`

Start the server and dashboard, then create issues and track your development! 🎮✨
