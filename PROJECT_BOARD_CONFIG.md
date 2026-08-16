# Project Board Configuration & Issue Labels

## GitHub Issue Labels

Complete label taxonomy for consistent issue categorization and workflow automation.

### Type Labels

| Label | Color | Description | Usage Guidelines |
|-------|-------|-------------|------------------|
| `type/feature` | `#0366d6` | New feature or enhancement request | Use for new functionality that adds value to the product |
| `type/bug` | `#d73a49` | Confirmed bug or defect | Use only after bug is reproduced and confirmed |
| `type/documentation` | `#6f42c1` | Documentation improvements or additions | Use for docs, README, or guide updates |
| `type/chore` | `#ffc107` | Maintenance tasks, dependency updates | Use for non-feature work (refactoring, build improvements) |
| `type/improvement` | `#28a745` | Enhancement to existing functionality | Use for optimizations and existing feature improvements |
| `type/question` | `#a2eeef` | Question about functionality or usage | Use for clarification requests, revert to type/bug if confirmed bug |

### Priority Labels

| Label | Color | Description | Usage Guidelines |
|-------|-------|-------------|------------------|
| `priority/critical` | `#990000` | Critical issue blocking releases/gameplay | Use sparingly; game-breaking bugs only |
| `priority/high` | `#ff4444` | High priority, should be in next sprint | Use for issues affecting core functionality |
| `priority/medium` | `#ff9900` | Medium priority, backlog item | Use for important but not urgent issues |
| `priority/low` | `#cccccc` | Low priority, nice-to-have | Use for polish and non-essential items |

### Status Labels

| Label | Color | Description | Usage Guidelines |
|-------|-------|-------------|------------------|
| `status/in-progress` | `#1f6feb` | Actively being worked on | Applied automatically when assigned to developer |
| `status/review` | `#4169e1` | In code review or testing | Applied when PR is created |
| `status/blocked` | `#e4405f` | Blocked by dependency or external issue | Remove when blocker is resolved |
| `status/wontfix` | `#dddddd` | Decided not to implement | Use with comment explaining decision |

### Category Labels

| Label | Color | Description | Usage Guidelines |
|-------|-------|-------------|------------------|
| `category/game-feature` | `#11b81f` | Core gameplay features | Use for features affecting game mechanics |
| `category/infrastructure` | `#c2e0c6` | Dev infrastructure, CI/CD, tooling | Use for non-game code (automation, build, deploy) |
| `category/testing` | `#7057ff` | Testing, QA, test coverage | Use for test-related work |
| `category/devops` | `#0e7490` | DevOps, deployment, monitoring | Use for production, monitoring, or deployment tasks |

### Effort & Complexity Labels

| Label | Color | Description | Usage Guidelines |
|-------|-------|-------------|------------------|
| `effort/small` | `#d4edda` | 1-2 day effort | Use for straightforward tasks |
| `effort/medium` | `#fff3cd` | 3-5 day effort | Use for moderate complexity |
| `effort/large` | `#f8d7da` | 1-2 week effort | Use for significant undertaking |

### Meta Labels

| Label | Color | Description | Usage Guidelines |
|-------|-------|-------------|------------------|
| `good-first-issue` | `#7cb342` | Good for newcomers or first-time contributors | Use for well-scoped, documented issues |
| `help-wanted` | `#33aa3f` | Need assistance or input from team | Use when seeking collaboration or advice |
| `epic` | `#9b59b6` | Parent issue grouping related work | Use for large feature bundles or milestones |

---

## GitHub Projects Board Setup

### Column Structure

Configure a GitHub Project with the following columns:

#### 1. **Backlog**
- Contains: New issues, untriated tasks
- Auto-add: All new issues enter here
- Purpose: Initial triage location

#### 2. **Ready to Start**
- Contains: Triaged, prioritized issues
- Promotion: Add when issue has labels, description, and acceptance criteria
- Purpose: Clear, ready-to-implement work

#### 3. **In Progress**
- Contains: Actively being worked on
- Promotion: Issue assigned to developer
- Max WIP: Recommended 3-5 per developer

#### 4. **In Review**
- Contains: PR submitted, awaiting review
- Promotion: PR created and linked to issue
- Purpose: Code review and QA testing

#### 5. **Testing**
- Contains: Merged to main, in QA phase
- Promotion: Merging to main branch
- Purpose: Final testing before release

#### 6. **Done**
- Contains: Released and closed
- Promotion: PR merged and issue closed
- Purpose: Completed work tracking

### Automation Rules

#### Rule 1: Auto-move to "In Progress"
```
Trigger: Issue assigned
Action: Move to "In Progress" column
Condition: Has developer assignment
```

#### Rule 2: Auto-move to "In Review"
```
Trigger: Pull request linked to issue
Action: Move to "In Review" column
Condition: PR status is "Draft" or "Open"
```

#### Rule 3: Auto-move to "Testing"
```
Trigger: Pull request merged
Action: Move to "Testing" column
Condition: PR merged to main branch
```

#### Rule 4: Auto-move to "Done"
```
Trigger: Issue closed
Action: Move to "Done" column
Condition: Associated PR merged or issue directly closed
```

#### Rule 5: Auto-close Stale Issues
```
Trigger: No activity for 60 days
Action: Add comment requesting update
Action: Close issue if no response in 7 days
Labels: Add `status/stale` before closing
```

#### Rule 6: Auto-add Priority Defaults
```
Trigger: Issue created without priority label
Action: Add `priority/medium` as default
Override: Manual priority labeling takes precedence
```

---

## Epic & Parent Issue Grouping Strategy

### Issue Hierarchy Structure

Use GitHub's native issue relationships (not third-party tools):

#### Level 1: Epic Issues
- Title format: `[EPIC] Feature Name or Milestone`
- Description: High-level overview of feature scope
- Label: `epic`
- Example: `[EPIC] Marriage System Implementation`

#### Level 2: Feature/Story Issues
- Title format: `Feature Name - Specific Component`
- Link to epic via issue description or comment
- Label: Primary category (`category/game-feature`, etc.)
- Example: `Marriage System - NPC Dialogue UI`

#### Level 3: Task/Bug Issues
- Title format: Specific implementation task
- Link to parent story
- Label: Specific type (`type/feature`, `type/bug`, etc.)
- Example: `Fix dialogue lip-sync timing`

### Linking Strategy

#### In Issue Description
```markdown
## Related Issues
- Parent Epic: Closes #15
- Blocked by: #22
- Related: #18, #19

## Acceptance Criteria
- [ ] Criterion 1
- [ ] Criterion 2
```

#### Using Dependency Links
```markdown
- Depends on: #{parent_issue}
- Blocks: #{dependent_issue}
```

#### Cross-Epic References
```markdown
## Integration Points
- Coordinates with: [Epic Name](#issue_number)
- Shares components with: [Feature](#issue_number)
```

### Epic Tracking Checklist

Create epic issues with this template:

```markdown
# [EPIC] Feature Name

## Overview
{Description of epic scope and goals}

## Acceptance Criteria
- [ ] Criterion 1
- [ ] Criterion 2
- [ ] Integration complete

## Related Issues
- Sub-task 1: #1
- Sub-task 2: #2
- Sub-task 3: #3

## Progress
- [ ] Scoped (0%)
- [ ] In Development (0%)
- [ ] In Review (0%)
- [ ] Testing (0%)
- [ ] Released (0%)
```

---

## Sprint Planning Recommendations

### Sprint Structure

**Sprint Duration:** 2 weeks (10 business days)

#### Sprint Planning Meeting (Day 1, 2 hours)
1. Review completed work from last sprint
2. Prioritize backlog
3. Select issues for sprint
4. Set velocity target
5. Identify blockers and dependencies

#### Sprint Capacity Planning
```
Total Developer Hours: (Team Size) × 40 hours
Estimated Velocity: Team capacity × historical efficiency (%)
Typical Range: 40-60 story points per sprint (2-person team)
Buffer: Reserve 20% for bugs and interruptions
```

### Issue Estimation

Use **t-shirt sizing** (converted to points):
- `effort/small` = 2-3 story points (1-2 days)
- `effort/medium` = 5-8 story points (3-5 days)
- `effort/large` = 13-21 story points (1-2 weeks)

### Velocity Tracking

#### Weekly Check-ins
- Monday: Sprint kickoff, assign issues
- Wednesday: Mid-sprint status, identify blockers
- Friday: Burndown review, adjust scope if needed

#### Sprint Retrospective
```markdown
## What Went Well
- Item 1
- Item 2

## What Could Improve
- Item 1
- Item 2

## Velocity: {points_completed} / {points_planned}
Burndown: On track / Behind / Ahead
```

### Release Planning

#### Release Cycle: Bi-weekly (every 2 sprints)
- Sprint 1-2: Development
- Days 9-10: Final testing and bug fixes
- Day 11: Release to production

#### Release Checklist
```markdown
## Pre-Release
- [ ] All issues in sprint are closed
- [ ] Code review complete
- [ ] Testing passed (100% critical, 95% other)
- [ ] Documentation updated
- [ ] Release notes prepared

## Release
- [ ] Tag version in git
- [ ] Update CHANGELOG
- [ ] Deploy to production
- [ ] Monitor for issues

## Post-Release
- [ ] Announce to stakeholders
- [ ] Monitor analytics/player feedback
- [ ] Create hotfix issues if needed
```

---

## Setup Instructions

### Step 1: Creating Labels in GitHub

#### Via GitHub Web UI

1. Navigate to repository → Settings → Labels
2. Click "New label"
3. Enter label name (use format: `category/name`)
4. Paste hex color code (without `#`)
5. Add description
6. Click "Create label"

#### Via GitHub CLI

```bash
# Create a single label
gh label create "type/feature" \
  --color "0366d6" \
  --description "New feature or enhancement request"

# Create multiple labels from list
gh label create "priority/critical" --color "990000"
gh label create "status/in-progress" --color "1f6feb"
gh label create "category/game-feature" --color "11b81f"
```

#### Label Import Script (Bash)

```bash
#!/bin/bash
# labels.json format: [{"name": "type/feature", "color": "0366d6", "description": "..."}]

cat labels.json | jq -r '.[] | 
  "gh label create \"\(.name)\" --color \"\(.color)\" --description \"\(.description)\""' | bash
```

### Step 2: Setting Up Project Board Automation

#### Create GitHub Project

1. Go to repository → Projects tab
2. Click "New project"
3. Select "Table" template
4. Name: "Development Board"
5. Create columns as listed above

#### Configure Automation Rules

1. Go to Project → Settings
2. For each automation rule:
   - Click "Add automation"
   - Select trigger (e.g., "Pull request merged")
   - Select action (e.g., "Move to column")
   - Choose target column
   - Save

#### Quick Setup via GitHub CLI

```bash
# List current automations (requires beta API)
gh project list --owner organization

# Enable issue auto-add
gh api repos/owner/repo/projects \
  -X POST \
  -f name="Development Board" \
  -f template="table"
```

### Step 3: Configuring Workflows

#### GitHub Actions Workflow: Auto-label Issues

Create `.github/workflows/auto-label.yml`:

```yaml
name: Auto-label Issues
on:
  issues:
    types: [opened]

jobs:
  label:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/github-script@v6
        with:
          script: |
            // Add default priority if missing
            const labels = context.payload.issue.labels.map(l => l.name);
            if (!labels.some(l => l.startsWith('priority/'))) {
              github.rest.issues.addLabels({
                issue_number: context.issue.number,
                owner: context.repo.owner,
                repo: context.repo.repo,
                labels: ['priority/medium']
              });
            }
```

#### Workflow: Auto-move Issues

Create `.github/workflows/auto-move.yml`:

```yaml
name: Auto-move Issue
on:
  issues:
    types: [assigned]

jobs:
  move:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/github-script@v6
        with:
          script: |
            // Move to "In Progress" when assigned
            const assignee = context.payload.issue.assignee;
            if (assignee) {
              // Update project (requires project API integration)
              console.log(`Issue assigned to ${assignee.login}`);
            }
```

### Step 4: Linking PR to Issues

In pull request description:

```markdown
## Linked Issues
- Closes #10
- Fixes #11
- Related to #12

## Changes
- [ ] Feature implementation
- [ ] Tests added
- [ ] Documentation updated
```

Keywords that auto-close issues when PR merges:
- `closes #123`
- `fixes #123`
- `resolves #123`

---

## Best Practices

### Issue Hygiene

- **Always use labels.** Minimum: 1 Type + 1 Priority + 1 Category
- **Close duplicates.** Reference the canonical issue in duplicate
- **Link related issues.** Use "Related to:", "Blocked by:", "Depends on:"
- **Update status regularly.** Move issues through columns as they progress
- **Archive old issues.** Close issues without activity after 90 days

### Label Discipline

- **One primary type per issue.** Additional types in comments only
- **Use status labels sparingly.** Let automation handle status transitions
- **Priority is author responsibility.** Set priority when creating issue
- **Review labels weekly.** Update labels as issues evolve

### Sprint Discipline

- **Commit to sprint capacity.** Don't add issues after sprint starts
- **Update issue status daily.** Move cards to reflect current state
- **Flag blockers immediately.** Add `status/blocked` and comment
- **Complete issues fully.** Don't merge PR until issue is done

### Project Board Maintenance

- **Review board weekly.** Check for stalled or forgotten issues
- **Groom backlog monthly.** Remove outdated issues, consolidate duplicates
- **Archive old sprints.** Move completed work to "Done" or close
- **Update automation rules** as team size or process changes

---

## Example Workflow

### Creating a New Issue

1. **Title:** `Implement NPC marriage proposal dialogue tree`
2. **Labels:** `type/feature`, `priority/high`, `category/game-feature`, `effort/large`
3. **Description:** Feature overview, acceptance criteria, links to related epics
4. **Project:** Auto-added to Backlog

### Grooming (During Backlog Refinement)

1. Add description details and acceptance criteria
2. Confirm priority with stakeholders
3. Link to parent epic
4. Move to "Ready to Start" when fully scoped

### Sprint Selection

1. Select estimated 8 story points worth of work
2. Assign to developer
3. Issue automatically moves to "In Progress"

### Development Phase

1. Developer works on issue
2. Comments with progress updates
3. Links PR when ready: `Closes #123`

### Code Review Phase

1. PR submitted for review
2. Issue automatically moves to "In Review"
3. Reviews complete, PR approved

### Testing & Release

1. PR merged to main
2. Issue automatically moves to "Testing"
3. QA validates functionality
4. Issue closed when all criteria met
5. Automatically moves to "Done"

---

## Tools & Integrations

### Recommended Integrations

- **GitHub CLI:** For bulk label operations and automation
- **Zenhub:** Advanced sprint planning (optional)
- **Slack:** Notify team of status changes
- **GitHub Projects API:** Custom automation scripts

### Browser Extensions

- **Refined GitHub:** Enhanced GitHub UI with label colors
- **Octolinker:** Jump between linked issues

---

## Troubleshooting

### Issues Not Auto-moving

- Verify automation rules are enabled in Project settings
- Check issue has required labels
- Ensure PR is linked with "Closes #" keyword

### Duplicate Labels

- Use `gh label list` to audit existing labels
- Delete and recreate with correct color/description
- Use CLI for bulk operations

### Sprint Overflow

- Reserve 20% capacity for interrupts
- Move lower-priority items to next sprint
- Break down large issues further

### Automation Not Triggering

- Verify issue has been labeled first
- Check Project automation is not disabled
- Confirm GitHub Actions workflows are enabled in repo settings
