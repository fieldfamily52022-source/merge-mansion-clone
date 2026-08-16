# GitHub Setup Guide - Merge Mansion DevOps

Complete guide for connecting GitHub to your DevOps infrastructure.

## Step 1: Generate GitHub Token

### Via GitHub Web UI

1. Go to https://github.com/settings/tokens
2. Click "Generate new token" → "Generate new token (classic)"
3. **Token name**: `DevOps MCP Server`
4. **Expiration**: 90 days or longer
5. **Select scopes**:
   - ✅ `repo` (full control of private repositories)
   - ✅ `workflow` (workflow operations)
   - ✅ `project` (project management)
   - ✅ `read:org` (read organization info)

6. Click "Generate token"
7. **COPY THE TOKEN** (you won't see it again)

### Via GitHub CLI

```bash
# If you have GitHub CLI installed
gh auth token

# Or create a new token
gh auth login
```

## Step 2: Create Repository

### Option A: Automatic (via DevOps Server)

The server auto-creates repository on first run:
```bash
GITHUB_TOKEN=your_token npm start
```

### Option B: Manual Creation

1. Go to https://github.com/new
2. **Repository name**: `merge-mansion-clone`
3. **Description**: "Merge Mansion Indie Game - DevOps Tracking"
4. **Visibility**: Public or Private
5. **Initialize with**:
   - ✅ Add a README
   - ✅ Add .gitignore (Node.js)
   - ✅ Choose license (MIT recommended)
6. Click "Create repository"

## Step 3: Configure DevOps Server

### Create `.env` file

```bash
cd merge-mansion-devops
touch .env
```

Add contents:
```env
# GitHub Configuration
GITHUB_TOKEN=ghp_xxxxxxxxxxxxxxxxxxxxxx
GITHUB_OWNER=your-username
GITHUB_REPO=merge-mansion-clone

# Server Configuration
PORT=3000
NODE_ENV=production
LOG_LEVEL=info

# Dashboard Configuration
DASHBOARD_REFRESH_RATE=30000
```

### Test Connection

```bash
npm install
npm start
```

Should output:
```
✓ Repository verified
✓ Workflows configured
✓ Project board created
✓ DevOps MCP Server running on http://localhost:3000
```

## Step 4: Configure Repository Settings

### Branch Protection

1. Go to Settings → Branches
2. Click "Add rule"
3. **Branch name pattern**: `main`
4. **Require pull request reviews**: Yes (1)
5. **Require status checks to pass**: Yes
6. **Require branches to be up to date**: Yes

### Secrets Configuration

1. Go to Settings → Secrets → Actions
2. Add secrets:
   - `GITHUB_TOKEN` - Your personal token
   - `DEPLOY_KEY` - SSH key for deployment (optional)

### Enable Features

1. Settings → Features
   - ✅ Issues
   - ✅ Projects
   - ✅ Wiki
   - ✅ GitHub Pages (optional)
   - ✅ Actions (CI/CD)

### Configure GitHub Pages (Optional)

1. Settings → Pages
2. **Source**: Deploy from branch
3. **Branch**: `main` / `docs` folder
4. Click Save
5. View at: `https://username.github.io/merge-mansion-clone`

## Step 5: Set Up Workflows

### Verify Auto-Created Workflows

DevOps server automatically creates:
- `.github/workflows/build.yml`
- `.github/workflows/test.yml`
- `.github/workflows/deploy.yml`

Check they exist:
```bash
ls -la .github/workflows/
```

### Customize Workflows

Edit workflows to match your needs:

**build.yml** - Compile game
```yaml
- name: Build Unity Game
  run: |
    # Add Unity build commands here
```

**test.yml** - Run tests
```yaml
- name: Run Game Tests
  run: |
    # Add test commands here
```

**deploy.yml** - Deploy build
```yaml
- name: Deploy to Steam
  run: |
    # Add deployment commands here
```

## Step 6: Create Project Board

### Via Web UI

1. Go to Projects → New
2. **Project name**: "Merge Mansion Development"
3. **Description**: "Track game development progress"
4. **Template**: Table or Board view
5. Add columns:
   - Backlog
   - To Do
   - In Progress
   - In Review
   - Done

### Link to Issues

1. Project → Settings
2. **Link issues**: Enable
3. Issues auto-add when labeled

## Step 7: Set Up Labels

### Via Web UI

1. Go to Issues → Labels
2. Create labels:

**Type Labels**
- `feature` (blue) - New feature
- `bug` (red) - Bug report
- `documentation` (black) - Docs update
- `chore` (gray) - Maintenance task

**Priority Labels**
- `priority/critical` (red) - Drop everything
- `priority/high` (orange) - Important
- `priority/medium` (yellow) - Standard
- `priority/low` (green) - Nice to have

**Status Labels**
- `status/ready` (green) - Ready to start
- `status/in-progress` (blue) - Currently working
- `status/blocked` (red) - Waiting on something
- `status/review` (purple) - Needs review
- `status/done` (gray) - Completed

## Step 8: Configure Issue Templates

### Create Templates

1. Create `.github/ISSUE_TEMPLATE/` folder
2. Add `bug_report.md`:

```markdown
---
name: Bug Report
about: Report a bug
title: "[BUG] "
labels: 'bug'
---

## Description
Brief description of the bug.

## Steps to Reproduce
1. Step 1
2. Step 2
3. Step 3

## Expected Behavior
What should happen

## Actual Behavior
What actually happens

## Environment
- OS: Windows/Mac/Linux
- Unity Version: 2022.3
- Game Version: 1.0.0
```

3. Add `feature_request.md`:

```markdown
---
name: Feature Request
about: Suggest a feature
title: "[FEATURE] "
labels: 'feature'
---

## Description
Brief description of the feature.

## Motivation
Why is this feature needed?

## Implementation
How could it be implemented?

## Related Issues
Links to related issues
```

## Step 9: Set Up Notifications

### Personal Notifications

1. Go to Settings → Notifications
2. **Default notifications**: Email
3. **On push**: Off
4. **On pull request**: On
5. **On comments**: On

### Repository Notifications

1. Repo → Settings → Notifications
2. Enable notifications for:
   - Issues assigned to you
   - Pull request reviews
   - Workflow failures

## Step 10: Verify Everything Works

### Test Issue Creation

Via dashboard:
1. Open http://localhost:3000/dashboard.html
2. Go to "Create Issue" tab
3. Fill in details:
   - Title: "Test Issue"
   - Type: Feature
   - Priority: Medium
4. Click "Create Issue"

### Verify in GitHub

1. Go to your repository
2. Click "Issues"
3. Should see new issue created
4. Check labels and number

### Test Workflow

1. Push a test commit
2. Go to Actions tab
3. Should see workflow running
4. Wait for completion
5. Check results

## Integration with DevOps Dashboard

### Dashboard Auto-Sync

Dashboard updates every 30 seconds:
- Issue counts
- Pipeline status
- Metrics
- Activity timeline

### Manual Sync

Click "🔄 Refresh" button anytime

## Troubleshooting

### "Token invalid"
```bash
# Verify token
curl -H "Authorization: token YOUR_TOKEN" https://api.github.com/user
# Should return your user info
```

### "Repository not found"
- Verify GITHUB_OWNER and GITHUB_REPO
- Check token has `repo` scope
- Ensure repo exists

### "Workflows not running"
- Check Actions enabled in repo settings
- Verify workflow files exist
- Check .github/workflows/ folder
- Look at Actions tab for errors

### "Dashboard shows no issues"
- Verify API running (http://localhost:3000/health)
- Check browser console for errors
- Manually refresh dashboard
- Check GitHub connection

## Advanced Configuration

### Multiple Repositories

Support multiple repos in one DevOps:
```env
GITHUB_REPOS=repo1,repo2,repo3
```

### Custom Webhook

Receive GitHub events:
```bash
POST /webhooks/github
Content: GitHub webhook payload
```

### Slack Integration

Send notifications to Slack:
```javascript
const slack = require('slack-notify')(process.env.SLACK_WEBHOOK);
slack.send({
    text: `New issue: ${issue.title}`
});
```

### Email Reports

Generate weekly reports:
```javascript
const nodemailer = require('nodemailer');
// Send summary email
```

## GitHub CLI Commands

### Useful Commands

```bash
# View issues
gh issue list

# Create issue
gh issue create --title "Title" --body "Description" --label "bug"

# View workflows
gh run list

# Check workflow status
gh run view <run-id>

# View commits
gh api repos/{owner}/{repo}/commits

# Create release
gh release create v1.0.0 --generate-notes
```

## Best Practices

### Commit Messages

Use conventional commits:
```
feat: add new feature
fix: fix bug
docs: update documentation
style: formatting changes
refactor: code restructuring
test: add tests
chore: maintenance
```

### Branch Naming

Use descriptive names:
```
feature/add-merge-animation
fix/merge-calculation-bug
docs/update-readme
```

### Pull Requests

1. Create feature branch
2. Commit with conventional messages
3. Push branch
4. Create PR with description
5. Link related issues: `Fixes #42`
6. Wait for reviews and tests
7. Merge when approved

## Documentation

Create in repository:
- `README.md` - Project overview
- `ARCHITECTURE.md` - System design
- `DEVOPS.md` - DevOps setup
- `CONTRIBUTING.md` - Contribution guidelines
- `CHANGELOG.md` - Version history

## Next Steps

1. ✅ Generate GitHub token
2. ✅ Create repository
3. ✅ Configure .env file
4. ✅ Start DevOps server
5. ✅ Open dashboard
6. ✅ Create test issue
7. ✅ Verify sync with GitHub
8. ✅ Configure workflows
9. ✅ Set up notifications
10. ✅ Start development!

---

**GitHub integration complete!** Your DevOps infrastructure is now connected and ready to track development.
