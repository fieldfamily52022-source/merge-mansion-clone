# CI/CD Workflows with GitHub Actions

This document describes the complete GitHub Actions CI/CD pipeline for automated building, testing, and deployment of the Merge Mansion DevOps project.

## Build Workflow (.github/workflows/build.yml)

The build workflow compiles the project and validates code quality through linting and compilation steps.

```yaml
name: Build

on:
  push:
    branches: [main, develop]
  pull_request:
    branches: [main, develop]
  workflow_dispatch:

jobs:
  build:
    runs-on: ubuntu-latest
    
    strategy:
      matrix:
        node-version: [18.x, 20.x]
    
    steps:
      - name: Checkout code
        uses: actions/checkout@v4
      
      - name: Setup Node.js
        uses: actions/setup-node@v4
        with:
          node-version: ${{ matrix.node-version }}
          cache: 'npm'
      
      - name: Install dependencies
        run: npm install --production=false
      
      - name: Run ESLint
        run: npm run lint
        continue-on-error: false
      
      - name: Build project
        run: npm run build
      
      - name: Upload build artifacts
        uses: actions/upload-artifact@v4
        if: success()
        with:
          name: build-${{ matrix.node-version }}
          path: dist/
          retention-days: 7
```

### Build Optimization

- Cache npm dependencies using `actions/setup-node@v4` with npm caching
- Run linting and build in parallel using matrix strategy
- Store artifacts for 7 days for later deployment stages
- Exit on lint failures to catch issues early

## Test Workflow (.github/workflows/test.yml)

The test workflow runs Jest test suite with coverage reporting and Codecov integration.

```yaml
name: Tests

on:
  push:
    branches: [main, develop]
  pull_request:
    branches: [main, develop]
  workflow_dispatch:

jobs:
  test:
    runs-on: ubuntu-latest
    
    steps:
      - name: Checkout code
        uses: actions/checkout@v4
      
      - name: Setup Node.js (LTS)
        uses: actions/setup-node@v4
        with:
          node-version: '20.x'
          cache: 'npm'
      
      - name: Install dependencies
        run: npm install
      
      - name: Run tests with coverage
        run: npm test -- --coverage --watchAll=false
      
      - name: Check coverage threshold
        run: |
          COVERAGE=$(cat coverage/coverage-summary.json | jq '.total.lines.pct')
          if (( $(echo "$COVERAGE < 70" | bc -l) )); then
            echo "Coverage $COVERAGE% is below 70% threshold"
            exit 1
          fi
      
      - name: Upload coverage to Codecov
        uses: codecov/codecov-action@v4
        with:
          files: ./coverage/coverage-final.json
          flags: unittests
          name: codecov-umbrella
          token: ${{ secrets.CODECOV_TOKEN }}
          fail_ci_if_error: true
      
      - name: Archive test results
        uses: actions/upload-artifact@v4
        if: always()
        with:
          name: test-results
          path: coverage/
          retention-days: 30
      
      - name: Comment PR with coverage
        if: github.event_name == 'pull_request'
        uses: actions/github-script@v7
        with:
          script: |
            const fs = require('fs');
            const coverage = JSON.parse(fs.readFileSync('coverage/coverage-summary.json', 'utf8'));
            const lineCoverage = coverage.total.lines.pct;
            github.rest.issues.createComment({
              issue_number: context.issue.number,
              owner: context.repo.owner,
              repo: context.repo.repo,
              body: `📊 Code Coverage: ${lineCoverage}%`
            });
```

### Test Parallelization

- Run tests with coverage in single job (Jest handles parallelization)
- Enforce 70% minimum coverage threshold
- Fail CI if Codecov integration fails
- Archive results for 30 days

## Deploy Workflow (.github/workflows/deploy.yml)

The deploy workflow creates releases and manages deployment to production.

```yaml
name: Deploy

on:
  push:
    branches: [main]
    tags:
      - 'v*'
  workflow_dispatch:

jobs:
  deploy:
    runs-on: ubuntu-latest
    needs: []
    
    permissions:
      contents: write
      packages: write
    
    steps:
      - name: Checkout code
        uses: actions/checkout@v4
        with:
          fetch-depth: 0
      
      - name: Setup Node.js
        uses: actions/setup-node@v4
        with:
          node-version: '20.x'
          cache: 'npm'
      
      - name: Install dependencies
        run: npm install --production=false
      
      - name: Build artifacts
        run: npm run build
      
      - name: Generate release notes
        id: release_notes
        run: |
          echo "release_notes<<EOF" >> $GITHUB_OUTPUT
          git log --oneline -10 >> $GITHUB_OUTPUT
          echo "EOF" >> $GITHUB_OUTPUT
      
      - name: Create release
        uses: actions/create-release@v1
        if: startsWith(github.ref, 'refs/tags/')
        env:
          GITHUB_TOKEN: ${{ secrets.GITHUB_TOKEN }}
        with:
          tag_name: ${{ github.ref }}
          release_name: Release ${{ github.ref }}
          body: ${{ steps.release_notes.outputs.release_notes }}
          draft: false
          prerelease: false
      
      - name: Upload release assets
        uses: actions/upload-artifact@v4
        with:
          name: release-artifacts
          path: dist/
          retention-days: 90
      
      - name: Deploy notification
        uses: slackapi/slack-github-action@v1
        if: success()
        with:
          webhook-url: ${{ secrets.SLACK_WEBHOOK }}
          payload: |
            {
              "text": "✅ Deployment successful",
              "blocks": [
                {
                  "type": "section",
                  "text": {
                    "type": "mrkdwn",
                    "text": "*Deployment Successful*\nRepository: ${{ github.repository }}\nRef: ${{ github.ref }}"
                  }
                }
              ]
            }
```

## Workflow Status Badges

Add these badges to your README.md to display workflow status:

```markdown
## CI/CD Status

[![Build Status](https://github.com/YOUR_ORG/merge-mansion-devops/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/YOUR_ORG/merge-mansion-devops/actions/workflows/build.yml)
[![Tests Status](https://github.com/YOUR_ORG/merge-mansion-devops/actions/workflows/test.yml/badge.svg?branch=main)](https://github.com/YOUR_ORG/merge-mansion-devops/actions/workflows/test.yml)
[![Deploy Status](https://github.com/YOUR_ORG/merge-mansion-devops/actions/workflows/deploy.yml/badge.svg?branch=main)](https://github.com/YOUR_ORG/merge-mansion-devops/actions/workflows/deploy.yml)
[![codecov](https://codecov.io/gh/YOUR_ORG/merge-mansion-devops/branch/main/graph/badge.svg)](https://codecov.io/gh/YOUR_ORG/merge-mansion-devops)
```

## Triggering Conditions

### Automatic Triggers

- **Push to Main/Develop**: Triggers build and test workflows automatically
- **Pull Requests**: Validates code changes against main and develop branches
- **Manual Dispatch**: `workflow_dispatch` allows manual triggering from GitHub UI
- **Tag Creation**: Deploy workflow triggers on version tags (v1.0.0, etc.)

### Optional Scheduled Runs

Add scheduled nightly builds to catch environmental issues:

```yaml
on:
  schedule:
    - cron: '0 2 * * *'  # 2 AM UTC daily
```

## Secrets Management

### GitHub Secrets Configuration

Configure these secrets in repository Settings → Secrets:

1. **CODECOV_TOKEN**: Token from codecov.io for coverage reporting
2. **SLACK_WEBHOOK**: Slack webhook URL for notifications
3. **GITHUB_TOKEN**: Automatically provided by GitHub Actions (read-only by default)

### Environment Variables Setup

Create `.github/workflows/secrets-example.yml` for reference:

```yaml
env:
  NODE_ENV: production
  CI: true
  COVERAGE_THRESHOLD: 70
```

### Secret Encryption Best Practices

- Never commit secrets to repository
- Use GitHub's encrypted secrets vault
- Rotate tokens regularly
- Use environment-specific secrets for staging/production
- Mask secrets in workflow logs (automatic)

## Artifact Handling

### Build Artifacts Collection

```yaml
- name: Upload build artifacts
  uses: actions/upload-artifact@v4
  with:
    name: build-artifacts-${{ github.run_id }}
    path: |
      dist/
      build/
    retention-days: 7
```

### Release Artifacts

- Stored for 90 days for release references
- Downloadable from GitHub Releases page
- Included in release documentation

### Cleanup Policies

- Development builds: 7-day retention
- Test results: 30-day retention
- Release artifacts: 90-day retention
- Manual cleanup: `actions/download-artifact@v4` for selective removal

## Failure Notifications

### Slack Integration

```yaml
- name: Notify Slack on failure
  uses: slackapi/slack-github-action@v1
  if: failure()
  with:
    webhook-url: ${{ secrets.SLACK_WEBHOOK }}
    payload: |
      {
        "text": "❌ Workflow failed",
        "blocks": [
          {
            "type": "section",
            "text": {
              "type": "mrkdwn",
              "text": "*Workflow Failed*\nRepository: ${{ github.repository }}\nBranch: ${{ github.ref }}\nRun: ${{ github.server_url }}/${{ github.repository }}/actions/runs/${{ github.run_id }}"
            }
          }
        ]
      }
```

### Email Notifications

GitHub provides default email notifications for workflow failures. Configure via:
- Settings → Notifications → Actions
- Enable "Notify me for failed runs"
- Optional: Set notification preferences by branch

### Action on Failure

- Workflows continue running other jobs unless `needs:` creates dependencies
- Failed jobs block dependent jobs automatically
- Developers notified via commit status checks on PR
- Repository administrators notified via email

## Setup Instructions

### 1. Create Workflow Directory

```bash
mkdir -p .github/workflows
```

### 2. Add Workflow Files

Place the YAML files in `.github/workflows/`:
- `build.yml`
- `test.yml`
- `deploy.yml`

### 3. Configure Secrets

1. Navigate to GitHub repository Settings
2. Go to Secrets and variables → Actions
3. Add required secrets:
   - `CODECOV_TOKEN`
   - `SLACK_WEBHOOK`

### 4. Update README

Add badge section with your repository details:

```bash
sed -i 's/YOUR_ORG/your-github-org/g' .github/workflows/*.yml
```

### 5. Commit and Push

```bash
git add .github/workflows/
git commit -m "feat: add GitHub Actions CI/CD workflows for issue #15"
git push origin main
```

### 6. Verify Configuration

- Check Actions tab in GitHub repository
- Verify workflows appear in list
- Manually trigger workflow_dispatch to test
- Review job logs for any configuration errors

## Monitoring and Maintenance

- Check workflow logs regularly for failures
- Update action versions quarterly (e.g., `actions/checkout@v4`)
- Monitor Codecov integration for coverage trends
- Review Slack notifications for deployment status
- Archive old artifacts to reduce storage costs
