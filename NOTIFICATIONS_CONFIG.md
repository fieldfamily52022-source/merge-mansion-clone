# Notifications Configuration Guide

Issue #11: Slack/Email Notifications Integration

This guide covers setup and configuration for automated notifications across your development pipeline, including Slack webhook integration and email notification preferences.

## Table of Contents

- [Slack Webhook Integration](#slack-webhook-integration)
- [Event Types and Notifications](#event-types-and-notifications)
- [Email Notification Preferences](#email-notification-preferences)
- [Notification Frequency Options](#notification-frequency-options)
- [User Mention Patterns](#user-mention-patterns)
- [CI/CD Integration Points](#cicd-integration-points)
- [Webhook Payload Examples](#webhook-payload-examples)
- [Troubleshooting Guide](#troubleshooting-guide)

## Slack Webhook Integration

### Creating Incoming Webhooks

1. Navigate to your Slack workspace settings
2. Go to **Apps and integrations** → **Build** → **Create New App**
3. Select **From scratch** and name your app (e.g., "DevOps Notifications")
4. Under **Incoming Webhooks**, toggle to activate incoming webhooks
5. Click **Add New Webhook to Workspace**
6. Select the channel where notifications should post (e.g., #devops, #deployments)
7. Authorize the app
8. Copy your webhook URL (format: `https://hooks.slack.com/services/YOUR/WEBHOOK/URL`)
9. Store securely in your environment variables or secrets manager

### Channel Configuration

Define notification channels for different event types:

```
#devops           - Build failures, deployment issues
#releases         - Release notifications and version updates
#pull-requests    - PR reviews and merge notifications
#alerts           - Critical failures and system issues
#deployments      - Deployment pipeline updates
#testing          - Test failures and coverage reports
```

Configure webhook routing:

```yaml
webhooks:
  default: https://hooks.slack.com/services/YOUR/WEBHOOK/DEFAULT
  deployments: https://hooks.slack.com/services/YOUR/WEBHOOK/DEPLOYMENTS
  alerts: https://hooks.slack.com/services/YOUR/WEBHOOK/ALERTS
  releases: https://hooks.slack.com/services/YOUR/WEBHOOK/RELEASES
```

### Message Formatting

Format messages for clarity and quick scanning:

- **Use bold text** for action items: `*Issue Closed*`
- **Use code blocks** for error details: `` `error message` ``
- **Use emoji** to categorize: 🚨 alerts, ✅ success, ⚠️ warnings
- **Include links** to GitHub, CI/CD dashboards, and deployment logs
- **Add timestamps** for all notifications
- **Keep subject lines under 80 characters** for readability
- **Use numbered lists** for sequential steps (deployments, releases)

### Emoji and Mentions Setup

Standard emoji indicators:

```
🚨 - Critical failures, immediate attention required
✅ - Success, completion, merge, deployment finished
⚠️  - Warnings, test failures, merge conflicts
📝 - Information, notifications, updates
🔄 - In progress, processing, building
🚀 - Deployment, release, launch
🐛 - Bug reports, issue creation
📊 - Reports, metrics, statistics
🔐 - Security alerts, permission issues
```

Mention patterns for notification routing:

- `@here` - For immediate alerts in specific channels
- `@channel` - For high-priority notifications affecting the team
- `@user-name` - For individual notifications based on rules
- Custom mention groups based on roles

### Testing the Webhook

Test your webhook connection:

```bash
curl -X POST -H 'Content-type: application/json' \
  --data '{"text":"Test notification from DevOps"}' \
  YOUR_WEBHOOK_URL
```

Full test payload:

```bash
curl -X POST -H 'Content-type: application/json' \
  --data '{
    "text": "Test Notification",
    "attachments": [{
      "color": "#36a64f",
      "title": "Test Message",
      "text": "This is a test notification from your CI/CD pipeline",
      "ts": 123456789
    }]
  }' \
  YOUR_WEBHOOK_URL
```

Expected response: HTTP 200 with `ok` message.

## Event Types and Notifications

### Issue Management

**Issue Created**
- Trigger: New GitHub issue opened
- Message includes: Title, description, author, priority label
- Mentions: `@issue-author` (if subscribed)
- Example channel: #devops

```
🐛 New Issue: Database connection pooling
Author: @john-dev
Priority: High
Link: [#245](https://github.com/org/repo/issues/245)
```

**Issue Closed**
- Trigger: GitHub issue closed or resolved
- Message includes: Resolution summary, closing PR link, time to resolution
- Mentions: Original author for visibility
- Example channel: #devops

```
✅ Issue Resolved: Database connection pooling
Closed by: @jane-dev
Time to Resolution: 2 days 4 hours
Closing PR: [#1247](https://github.com/org/repo/pull/1247)
```

### Pull Request Events

**Pull Request Opened**
- Trigger: New PR submitted
- Message includes: PR title, author, description excerpt, files changed count
- Mentions: `@pr-reviewers` assigned to the PR
- Example channel: #pull-requests

```
📝 New Pull Request: Update API error handling
Author: @alex-dev
Changed Files: 12
Reviewers needed: @reviewer1, @reviewer2
Link: [#1247](https://github.com/org/repo/pull/1247)
```

**Pull Request Merged**
- Trigger: PR merged to main/master
- Message includes: PR title, merge commit, author
- Mentions: Subscribers and team leads
- Example channel: #pull-requests

```
✅ Pull Request Merged: Update API error handling
Merged by: @alex-dev
Commit: abc1234
Destination: main
```

### Build Events

**Build Started**
- Trigger: CI/CD pipeline initiated
- Message includes: Branch, commit, trigger source
- Example channel: #devops

```
🔄 Build Started: main branch
Commit: abc1234 - Update API error handling
Triggered by: @alex-dev (PR merge)
```

**Build Completed**
- Trigger: CI/CD pipeline finished successfully
- Message includes: Duration, branch, deployment status
- Example channel: #devops

```
✅ Build Successful
Branch: main | Duration: 4m 23s
Tests: 234 passed, 0 failed | Coverage: 82%
Ready for deployment
```

**Build Failed**
- Trigger: CI/CD pipeline encountered errors
- Message includes: Error summary, failed step, logs link
- Mentions: `@on-call` engineer, team lead
- Example channel: #alerts

```
🚨 Build Failed: develop branch
Failed Step: Unit Tests
Error: Connection timeout in database tests
Logs: [View Full Logs](https://ci.example.com/jobs/12345)
@on-call attention needed
```

### Test Events

**Test Failures**
- Trigger: Test suite fails or coverage drops below threshold
- Message includes: Failed test count, affected modules, coverage report
- Mentions: Test owners or QA team
- Example channel: #testing

```
⚠️ Test Failures Detected
Failed Tests: 3
Affected: database/queries, api/handlers
Coverage: 79% (was 82%)
Link: [Test Report](https://ci.example.com/reports/12345)
```

### Deployment Events

**Deployment Started**
- Trigger: Deployment pipeline begins
- Message includes: Environment, version, deployed by, estimated duration
- Example channel: #deployments

```
🚀 Deployment Started
Environment: Production
Version: v2.3.1
Deployed by: @ops-team
Estimated Duration: 15 minutes
```

**Deployment Completed**
- Trigger: Successful deployment to environment
- Message includes: Environment, version, duration, health status
- Example channel: #deployments

```
✅ Deployment Successful
Environment: Production
Version: v2.3.1
Duration: 12 minutes
Health: All checks passing
```

**Deployment Failed**
- Trigger: Deployment encountered errors or rollback initiated
- Message includes: Environment, error details, rollback status
- Mentions: `@on-call`, deployment team
- Example channel: #alerts

```
🚨 Deployment Failed
Environment: Production
Version: v2.3.1
Error: Database migration failed
Status: Rolled back to v2.3.0
@on-call team action required
```

### Release Events

**Release Created**
- Trigger: New release tag pushed to repository
- Message includes: Release version, release notes excerpt, download links
- Example channel: #releases

```
🚀 New Release: v2.3.1
Release Notes: Bug fixes and performance improvements
Assets: [Download](https://github.com/org/repo/releases/tag/v2.3.1)
Published: 2024-01-15
```

## Email Notification Preferences

### When to Send Emails

Configure email notifications based on event severity and user preference:

**Always Send:**
- Critical build failures
- Deployment failures requiring immediate action
- Security alerts and vulnerabilities
- Release notifications (by default)

**Send on Request:**
- Pull request reviews (if reviewer is mentioned)
- Issue comments or mentions
- Test failure summaries
- Build completion reports

**Never Send:**
- Build started notifications
- Test passed confirmations
- Informational updates (unless specified)

### Frequency Options

Users can configure their preferred notification frequency:

**Immediate**
- Critical events only
- Deployment failures
- Security issues
- Time-sensitive alerts

**Daily Digest**
- Email sent at 9:00 AM (configurable)
- Aggregates: build summaries, test results, closed issues, merged PRs
- Reduces notification fatigue during active development
- Includes 24-hour summary

**Weekly Summary**
- Email sent every Friday at 5:00 PM (configurable)
- High-level overview of: releases, major changes, metrics
- Statistics: deployments, PRs merged, issues closed
- Team productivity metrics

### Email Templates

**Daily Digest Template:**

```
Subject: Daily DevOps Summary - [DATE]

[Build Summary]
✅ Successful: 12 builds
⚠️  Failed: 1 build
🔄 In Progress: 2 builds

[Pull Request Activity]
Merged: 8 PRs
In Review: 4 PRs
Closed: 2 PRs

[Testing]
Tests Run: 2,341
Passed: 2,298
Failed: 43
Coverage: 82.3%

[Deployments]
Staging: v2.3.0 (2 hours ago)
Production: v2.2.8 (stable)

[Issues]
Opened: 3
Closed: 5
Critical: 0
```

**Alert Email Template:**

```
Subject: 🚨 Deployment Failed - Immediate Action Required

Environment: Production
Version: v2.3.1
Time: [TIMESTAMP]

Error Summary:
[Error message excerpt]

Affected Services:
- API Gateway
- Database Service

Action Required:
1. Review deployment logs
2. Initiate rollback to v2.3.0
3. Post update in #alerts channel

View Details: [Link to deployment dashboard]
```

**Release Notification Template:**

```
Subject: 🚀 Release v2.3.1 Published

Release Version: v2.3.1
Release Date: [DATE]

What's New:
- Bug fixes for database connection pooling
- Performance improvements in API handlers
- Security patch for XSS vulnerability

Download: [Link to release page]
Github: [Release URL]
```

### Recipient Configuration

Define who receives notifications:

```yaml
recipients:
  team-lead:
    - email: lead@company.com
    - frequency: immediate
    - events: [deployment, release, critical-failure]
  
  developers:
    - email: team@company.com
    - frequency: daily-digest
    - events: [pr-merged, issue-closed, build-complete]
  
  qa-team:
    - email: qa@company.com
    - frequency: daily-digest
    - events: [test-failure, release]
  
  ops-team:
    - email: ops@company.com
    - frequency: immediate
    - events: [deployment, build-failure, alert]
```

## Notification Frequency Options

### Immediate Notifications (Real-time)

Best for: Critical issues requiring instant response

Triggers:
- Production build failures
- Production deployment failures
- Security vulnerabilities detected
- System outages or critical alerts
- On-call escalations

Configuration:
```yaml
immediate:
  enabled: true
  channels: [#alerts, email]
  mentions: [@on-call]
  retry_count: 3
  retry_delay: 5m
```

### Daily Digest (Morning Summary)

Best for: Overview of day's activities and issues

Sent: 9:00 AM each morning
Includes:
- Build results summary
- Test execution summary
- PRs merged
- Issues created and closed
- Deployments completed
- Any failures from previous 24 hours

Configuration:
```yaml
daily_digest:
  enabled: true
  schedule: "0 9 * * *"  # 9 AM daily
  channels: [email]
  include: [builds, tests, prs, issues, deployments]
```

### Weekly Summary (Friday Report)

Best for: High-level team metrics and retrospective

Sent: Friday 5:00 PM
Includes:
- Week's releases and versions
- Key metrics (deployment count, success rate)
- Performance trends
- Team velocity (PRs merged, issues closed)
- Critical issues for follow-up
- Upcoming releases

Configuration:
```yaml
weekly_summary:
  enabled: true
  schedule: "0 17 * * 5"  # Friday 5 PM
  channels: [email, #releases]
  include: [releases, metrics, velocity, alerts]
```

### Custom Schedules

Create custom notification schedules for specific workflows:

```yaml
custom_schedules:
  performance_report:
    schedule: "0 8 * * 1"  # Monday 8 AM
    recipients: [engineering-lead@company.com]
    events: [performance-metrics, benchmark-results]
  
  security_audit:
    schedule: "0 10 * * 3"  # Wednesday 10 AM
    recipients: [security-team@company.com]
    events: [vulnerability-scan, dependency-audit]
  
  monthly_retrospective:
    schedule: "0 14 1 * *"  # 1st of month, 2 PM
    recipients: [all-team@company.com]
    events: [monthly-metrics, release-summary]
```

## User Mention Patterns

### Issue Author Mentions

```
@issue-author
- Applied when: Issue is created or requires author feedback
- Frequency: Per-event (not aggregated)
- Channel: #devops or assigned channel
- Use case: Developer awareness and engagement
```

Example:
```
New Issue: Memory leak in cache service
@issue-author: Please provide reproduction steps
```

### PR Reviewer Mentions

```
@pr-reviewers
- Applied when: New PR requires review or changes requested
- Frequency: Per-event
- Channel: #pull-requests
- Use case: Code review workflow
```

Example:
```
Pull Request Ready for Review: Update API error handling
@reviewer1 @reviewer2 please review when available
```

### On-Call Mentions

```
@on-call
- Applied when: Critical failure or immediate action required
- Frequency: Immediate, high-priority alerts only
- Channel: #alerts
- Use case: Emergency response, escalation
```

Example:
```
🚨 Production Deployment Failed
@on-call team immediate action required
Rollback to v2.3.0 recommended
```

### Team Announcements

```
@team
- Applied when: Major announcements, releases, all-hands info
- Frequency: As needed (major events)
- Channel: #releases or designated announcement channel
- Use case: Broad team awareness
```

Example:
```
🚀 Major Release v3.0.0 Available
@team deployment scheduled for Friday morning
Please review migration guide: [link]
```

## CI/CD Integration Points

### GitHub Actions Workflow Hooks

Configure notifications in your GitHub Actions workflows:

```yaml
name: CI/CD Pipeline

on: [push, pull_request]

jobs:
  notify_start:
    runs-on: ubuntu-latest
    steps:
      - name: Notify Build Start
        uses: slackapi/slack-github-action@v1
        with:
          webhook-url: ${{ secrets.SLACK_WEBHOOK }}
          payload: |
            {
              "text": "🔄 Build Started",
              "blocks": [
                {
                  "type": "section",
                  "text": {
                    "type": "mrkdwn",
                    "text": "Branch: ${{ github.ref }}\nCommit: ${{ github.sha }}"
                  }
                }
              ]
            }

  build:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - run: npm run build
  
  notify_result:
    runs-on: ubuntu-latest
    needs: build
    if: always()
    steps:
      - name: Notify Build Result
        uses: slackapi/slack-github-action@v1
        with:
          webhook-url: ${{ secrets.SLACK_WEBHOOK }}
          payload: |
            {
              "text": "${{ needs.build.result == 'success' && '✅ Build Successful' || '🚨 Build Failed' }}"
            }
```

### Build Status Notifications

Trigger notifications based on build status:

```yaml
build_status:
  on_success:
    notification: true
    frequency: digest  # Include in daily digest
    channels: [#devops]
  
  on_failure:
    notification: true
    frequency: immediate
    channels: [#alerts]
    mentions: [@on-call]
    retry: true
```

### Deployment Pipeline Notifications

Integrate notifications at each deployment stage:

```yaml
deployment_stages:
  pre_deployment:
    - Notify team of upcoming deployment
    - Channel: #deployments
    - Mentions: @ops-team
  
  deployment_start:
    - Send notification to #deployments
    - Include version, environment, duration estimate
  
  deployment_progress:
    - Update message every 5 minutes (no spam, edit message)
    - Show: current step, progress %, status
  
  deployment_complete:
    - Success: send completion notification
    - Failure: send alert with error and rollback info
    - Include: duration, health checks, next steps
```

## Webhook Payload Examples

### Issue Created Payload

```json
{
  "text": "New Issue: Database connection pooling",
  "attachments": [
    {
      "fallback": "Issue #245 created by john-dev",
      "color": "#e74c3c",
      "title": "Database connection pooling",
      "title_link": "https://github.com/org/repo/issues/245",
      "fields": [
        {
          "title": "Author",
          "value": "john-dev",
          "short": true
        },
        {
          "title": "Priority",
          "value": "High",
          "short": true
        },
        {
          "title": "Labels",
          "value": "bug, database",
          "short": false
        },
        {
          "title": "Description",
          "value": "Connection pooling not handling concurrent requests properly",
          "short": false
        }
      ],
      "ts": 1642164000
    }
  ]
}
```

### Build Failed Payload

```json
{
  "text": "🚨 Build Failed: develop branch",
  "attachments": [
    {
      "fallback": "Build failed in develop branch",
      "color": "#e74c3c",
      "title": "Build Failure Report",
      "title_link": "https://ci.example.com/jobs/12345",
      "fields": [
        {
          "title": "Branch",
          "value": "develop",
          "short": true
        },
        {
          "title": "Failed Step",
          "value": "Unit Tests",
          "short": true
        },
        {
          "title": "Error",
          "value": "Connection timeout in database tests",
          "short": false
        },
        {
          "title": "Failed Tests",
          "value": "3 tests failed",
          "short": true
        },
        {
          "title": "Logs",
          "value": "[View Full Logs](https://ci.example.com/logs/12345)",
          "short": true
        }
      ],
      "ts": 1642164000
    }
  ]
}
```

### Deployment Complete Payload

```json
{
  "text": "✅ Deployment Successful: Production",
  "attachments": [
    {
      "fallback": "Production deployment v2.3.1 successful",
      "color": "#27ae60",
      "title": "Deployment Complete",
      "title_link": "https://deploy.example.com/deployments/12345",
      "fields": [
        {
          "title": "Environment",
          "value": "Production",
          "short": true
        },
        {
          "title": "Version",
          "value": "v2.3.1",
          "short": true
        },
        {
          "title": "Duration",
          "value": "12 minutes",
          "short": true
        },
        {
          "title": "Health Status",
          "value": "✅ All checks passing",
          "short": true
        },
        {
          "title": "Changes",
          "value": "8 commits, 23 files modified",
          "short": false
        }
      ],
      "ts": 1642164000
    }
  ]
}
```

### Release Notification Payload

```json
{
  "text": "🚀 New Release: v2.3.1",
  "attachments": [
    {
      "fallback": "v2.3.1 released",
      "color": "#3498db",
      "title": "Release v2.3.1",
      "title_link": "https://github.com/org/repo/releases/tag/v2.3.1",
      "fields": [
        {
          "title": "Version",
          "value": "v2.3.1",
          "short": true
        },
        {
          "title": "Released",
          "value": "2024-01-15 14:30 UTC",
          "short": true
        },
        {
          "title": "Release Notes",
          "value": "• Bug fixes for database connection pooling\n• Performance improvements in API handlers\n• Security patch for XSS vulnerability",
          "short": false
        },
        {
          "title": "Assets",
          "value": "[Download Artifacts](https://github.com/org/repo/releases/download/v2.3.1/)",
          "short": false
        }
      ],
      "ts": 1642164000
    }
  ]
}
```

### Field Mapping Reference

Common field mappings for webhook customization:

```
GitHub → Slack Field Mapping:
- issue.title → "title" in attachment
- issue.number → Include as #NNN reference
- issue.user.login → "Author" field
- issue.labels → "Labels" field
- issue.body → "Description" field

Pull Request Mapping:
- pull_request.title → "title"
- pull_request.user.login → "Author"
- pull_request.draft → Prepend "[DRAFT]"
- pull_request.requested_reviewers → Mention list
- pull_request.changed_files → "Files Changed"

Deployment Mapping:
- deployment.ref → "Branch" field
- deployment.environment → "Environment"
- deployment_status.state → Color (green/red/yellow)
- deployment_status.description → Status message
- deployment.created_at → Timestamp
```

## Troubleshooting Guide

### Common Issues and Fixes

**Issue: Webhooks not receiving events**
- Verify webhook URL is correct and active
- Check Slack app has been authorized for the channel
- Ensure firewall isn't blocking outbound requests
- Test webhook manually with curl (see Testing section)
- Review GitHub Actions workflow for notification steps
- Check that event triggers are configured

**Issue: Messages not appearing in Slack channel**
- Verify bot has permission to post in channel
- Check channel name is spelled correctly in configuration
- Confirm webhook was created for correct channel
- Review Slack app settings for channel restrictions
- Check if channel is archived

**Issue: Mentions not working (@user)**
- Verify username format (no spaces, lowercase)
- Ensure user is member of Slack workspace
- Check if user has notifications disabled
- Use user ID instead of username if issues persist
- Test format: `<@USERID>` for guaranteed mention

**Issue: Custom fields not appearing**
- Verify JSON payload syntax is valid
- Check field names match Slack API expectations
- Ensure attachment structure is correct
- Test with simplified payload first
- Review Slack documentation for latest field names

### Testing Webhooks

**Basic connectivity test:**
```bash
curl -I -X POST YOUR_WEBHOOK_URL
# Should return: HTTP/1.1 200 OK
```

**Message payload test:**
```bash
curl -X POST -H 'Content-type: application/json' \
  --data '{"text":"Test message"}' \
  YOUR_WEBHOOK_URL
```

**Full formatted test:**
```bash
curl -X POST -H 'Content-type: application/json' \
  --data @payload.json \
  YOUR_WEBHOOK_URL
```

Save test payload to `payload.json`:
```json
{
  "text": "Test Notification",
  "attachments": [{
    "color": "good",
    "title": "Test Title",
    "text": "This is a test"
  }]
}
```

Expected response: `HTTP 200` with body containing `"ok":true`

### Debug Logging

Enable debug logging in notification service:

```yaml
logging:
  level: debug
  destination: /var/log/notifications/debug.log
  format: json
  
debug_flags:
  log_payloads: true
  log_requests: true
  log_responses: true
  log_errors: true
```

Monitor logs in real-time:
```bash
tail -f /var/log/notifications/debug.log | grep -E "ERROR|WARN"
```

### Rate Limiting

Slack webhook rate limits and handling:

```yaml
rate_limiting:
  webhook_limit: 30  # requests per minute
  backoff_strategy: exponential
  max_retries: 3
  retry_delay_ms: 1000
  
batch_notifications:
  enabled: true
  max_messages_per_batch: 10
  batch_timeout_ms: 5000
```

If rate limited, Slack returns: `HTTP 429 Too Many Requests`

Handle with exponential backoff:
- Retry 1: 1 second delay
- Retry 2: 2 second delay
- Retry 3: 4 second delay

### Performance Optimization

Optimize notification delivery:

- Use daily digests instead of immediate for non-critical events
- Batch similar notifications when possible
- Disable mentions for informational messages
- Archive old notification history monthly
- Monitor webhook response times
- Set up alerts if notification delivery delays exceed threshold

Recommended monitoring metrics:
- Webhook delivery latency (target: <1 second)
- Success rate (target: 99.9%)
- Failed delivery count (alert if >0 in 1 hour)
- Avg batch size and processing time
