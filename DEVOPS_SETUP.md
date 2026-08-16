# DevOps Setup Guide - Merge Mansion

Complete guide for setting up and using the DevOps infrastructure.

## Overview

This DevOps system provides:
- Automated issue creation from requests
- GitHub integration for tracking
- Live web dashboard for monitoring
- CI/CD pipeline management
- Real-time metrics and reporting

## Prerequisites

- Node.js 16+
- GitHub account
- GitHub Personal Access Token
- Local dev environment

## Installation

### Step 1: Create GitHub Token

1. Go to GitHub Settings → Developer settings → Personal access tokens
2. Click "Generate new token (classic)"
3. Select scopes:
   - `repo` (full control of private repositories)
   - `workflow` (workflow operations)
   - `project` (project management)
4. Copy and save the token safely

### Step 2: Install Dependencies

```bash
cd merge-mansion-devops
npm install @octokit/rest express
```

### Step 3: Set Environment Variables

Create `.env` file:
```
GITHUB_TOKEN=your_token_here
GITHUB_OWNER=your_username
GITHUB_REPO=merge-mansion-clone
PORT=3000
```

### Step 4: Start Services

**Terminal 1: DevOps MCP Server**
```bash
node mcp-server.js
```

Expected output:
```
✓ DevOps MCP Server running on http://localhost:3000
  - API: http://localhost:3000/api
  - Health: http://localhost:3000/health
```

**Terminal 2: Dashboard**
```bash
# Open dashboard.html in browser
open dashboard.html

# Or use Python server
python -m http.server 8080
# Visit http://localhost:8080/dashboard.html
```

## Usage

### Creating Issues Programmatically

```javascript
const DevOpsMCPServer = require('./mcp-server');
const server = new DevOpsMCPServer();

await server.createIssue({
    title: 'Add new feature',
    body: 'Detailed description',
    labels: ['feature', 'high-priority'],
    assignees: ['username']
});
```

### Dashboard Features

**Issues Tab**
- View all open/closed issues
- Filter by type or priority
- See issue metadata and labels
- Track issue history

**Pipelines Tab**
- Monitor CI/CD pipelines
- See job status in real-time
- Track build progress
- View failed jobs

**Create Issue Tab**
- Create new issues directly
- Specify type, priority, description
- Auto-tag and assign
- Immediate sync to GitHub

**Documentation Tab**
- Access repo documentation
- READMEs and guides
- Architecture docs
- Contributing guidelines

### API Endpoints

#### Get Issues
```bash
GET /api/issues?status=open
```

Response:
```json
{
  "issues": [
    {
      "number": 1,
      "title": "Feature request",
      "status": "open",
      "labels": ["feature"],
      "created_at": "2024-01-01T00:00:00Z",
      "url": "https://github.com/..."
    }
  ]
}
```

#### Create Issue
```bash
POST /api/issues
Content-Type: application/json

{
  "title": "New feature",
  "body": "Description",
  "labels": ["feature", "high"],
  "assignees": ["user"]
}
```

#### Get Metrics
```bash
GET /api/metrics
```

Response:
```json
{
  "openCount": 5,
  "closedCount": 12,
  "totalCount": 17,
  "openIssues": [...],
  "closedIssues": [...]
}
```

#### Update Issue
```bash
PATCH /api/issues/1
Content-Type: application/json

{
  "state": "closed",
  "labels": ["done"]
}
```

## GitHub Integration

### Automatic Workflows

Created workflows handle:
- **Build** - Compile and build on push
- **Test** - Run tests on PR/push
- **Deploy** - Deploy on main branch merge

Workflows located in `.github/workflows/`

### Issue Labels

Standard labels for organization:
- `feature` - New feature
- `bug` - Bug report
- `documentation` - Docs update
- `chore` - Maintenance
- `high` / `medium` / `low` - Priority
- `in-progress` - Currently working on
- `blocked` - Waiting on something
- `review` - Needs review

### Project Board

GitHub Project "Merge Mansion Development" with columns:
- To Do
- In Progress
- In Review
- Done

## Connecting to Merge Mansion

### Automatic Issue Creation

Whenever you make a request, an issue is automatically created:

```
User Request
    ↓
Claude creates issue on GitHub
    ↓
Dashboard displays issue
    ↓
Track in pipelines/workflows
    ↓
Close when complete
```

### Logging Work

Update issues as you work:
```bash
# Mark as in-progress
PATCH /api/issues/1
{
  "labels": ["in-progress"]
}

# Add comment
POST /repos/{owner}/{repo}/issues/1/comments
{
  "body": "Started working on this"
}

# Close when done
PATCH /api/issues/1
{
  "state": "closed"
}
```

## Dashboard Customization

### Add New Metrics

Edit `dashboard.html` metrics section:
```javascript
// Add to loadMetrics()
const customMetric = await calculateCustom();
document.getElementById('customMetric').textContent = customMetric;
```

### Customize Pipelines

Mock pipelines in `loadPipelines()`:
```javascript
const pipelines = [
    {
        name: 'Custom Pipeline',
        status: 'running',
        jobs: [
            { name: 'Job 1', status: 'success' },
            { name: 'Job 2', status: 'running' }
        ]
    }
];
```

### Change Refresh Rate

Default is 30 seconds, modify in dashboard.html:
```javascript
// Change to 60 seconds
setInterval(refreshDashboard, 60000);
```

## Troubleshooting

### "GitHub token invalid"
- Verify token in .env
- Check token has correct scopes
- Generate new token if expired

### "API not responding"
- Verify server running: `curl http://localhost:3000/health`
- Check port 3000 available
- View server console for errors

### "Issues not appearing"
- Check GitHub token permissions
- Verify repository name correct
- Check network connectivity
- Refresh dashboard manually

### "Dashboard blank"
- Check browser console for errors
- Verify API running
- Clear browser cache
- Check CORS settings

## Advanced Configuration

### Custom Server Port

```bash
PORT=8000 node mcp-server.js
```

### Different GitHub Organization

```bash
GITHUB_OWNER=my-org node mcp-server.js
```

### Webhook Integration

Forward GitHub webhooks to DevOps server:
```bash
# Receive webhooks
POST /webhooks/github
```

### Database Persistence

Currently uses in-memory storage. For persistence:
```javascript
const fs = require('fs');
const path = require('path');

// Load from file
const issues = JSON.parse(fs.readFileSync('issues.json'));

// Save to file
fs.writeFileSync('issues.json', JSON.stringify(issues, null, 2));
```

## Integration with Merge Mansion Game

### Automatic Issue Logging

When developing Merge Mansion, every request triggers:

1. Issue creation with type and priority
2. GitHub automatic assignment
3. Dashboard notification
4. Linked to relevant workflow

### Tracking Development

```mermaid
Request → Issue Created → Added to Pipeline → 
Workflow Runs → Builds/Tests → Deploy → Closed
```

### Metrics & Reports

Dashboard shows:
- Features completed
- Bugs fixed
- Lines of code changed
- Build status
- Test coverage
- Deployment frequency

## Best Practices

### Issue Naming

Use clear, descriptive titles:
- ✅ "Add merge animation to game board"
- ❌ "Fix stuff"

### Labels

Always tag issues:
- Type: `feature`, `bug`, `documentation`
- Priority: `high`, `medium`, `low`
- Status: `in-progress`, `blocked`, `review`

### Descriptions

Include context:
- What needs to be done
- Why it's needed
- Acceptance criteria
- Related issues

### Commits

Reference issues in commits:
```bash
git commit -m "Add merge animation - fixes #42"
```

GitHub will auto-link and close issues.

## Monitoring & Alerts

### Dashboard Auto-Refresh
Metrics update every 30 seconds automatically

### Manual Refresh
Click "🔄 Refresh" button for immediate update

### Email Notifications
GitHub sends notifications for:
- Assigned issues
- Mentions
- PR reviews
- Workflow failures

## Documentation Standards

### README.md
- Project overview
- Quick start
- Feature list
- Installation
- Usage examples

### ARCHITECTURE.md
- System design
- Component diagram
- Data flow
- Technology stack
- Design decisions

### DEVOPS.md (This file)
- Setup instructions
- API documentation
- Configuration options
- Troubleshooting

### CONTRIBUTING.md
- Development setup
- Code standards
- PR process
- Commit message format

### CHANGELOG.md
- Version history
- Feature additions
- Bug fixes
- Breaking changes

## Deployment

### Local Development
```bash
npm install
PORT=3000 node mcp-server.js
```

### Production Deployment

Via GitHub Actions (auto-configured):
1. Push to main branch
2. Build workflow runs
3. Tests executed
4. Deploy to production
5. Metrics updated

### CI/CD Pipeline

```
Commit → Tests → Build → Deploy → Monitor
```

All stages tracked in dashboard

## Next Steps

1. ✅ Install and start DevOps server
2. ✅ Open dashboard in browser
3. ✅ Create test issue
4. ✅ Verify GitHub sync
5. ✅ Configure custom workflows
6. ✅ Set up notifications
7. ✅ Integrate with Merge Mansion development

## Support & Documentation

- **API Docs**: See section above
- **Dashboard Guide**: Click "Help" in dashboard
- **GitHub Docs**: https://docs.github.com
- **Workflow Docs**: https://docs.github.com/en/actions

---

**Your DevOps infrastructure is ready!** Start tracking development with automatic issue creation and real-time dashboards.

