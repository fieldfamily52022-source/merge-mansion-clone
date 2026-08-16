# GitHub Repository Configuration

**Issue #9**: GitHub Repository Configuration - branch protection, status checks

## Overview

This document provides comprehensive guidance on configuring GitHub repository branch protection rules and status checks to enforce code quality, security, and stability standards. These configurations protect the `main` branch from premature or unreviewed merges and ensure all code meets defined quality criteria before integration.

## Table of Contents

1. [Branch Protection Rules](#branch-protection-rules)
2. [Required Status Checks](#required-status-checks)
3. [Auto-Merge Configuration](#auto-merge-configuration)
4. [Tag Protection](#tag-protection)
5. [Web UI Setup Guide](#web-ui-setup-guide)
6. [GitHub CLI (gh) Setup](#github-cli-gh-setup)
7. [Verification Checklist](#verification-checklist)
8. [Best Practices](#best-practices)
9. [Security Implications](#security-implications)
10. [Troubleshooting](#troubleshooting)

---

## Branch Protection Rules

### Overview

Branch protection rules prevent direct pushes to `main` and enforce review and testing requirements before merging. These rules are critical for maintaining code quality and preventing accidental or unauthorized changes to production code.

### Rule Requirements

#### 1. Require Pull Request Reviews Before Merging

- **Minimum reviewers required**: 1 reviewer
- **Security impact**: Ensures at least one other developer reviews changes
- **Best practice**: Consider increasing to 2 reviewers for production code with high risk exposure
- **Benefit**: Catches bugs, security issues, and design problems before merge

#### 2. Require Status Checks to Pass Before Merging

- **Purpose**: Ensures automated tests, builds, and linting pass
- **Blocking**: Pull requests cannot be merged if any required status check fails
- **Benefit**: Prevents broken code from reaching main branch
- **Configuration**: See [Required Status Checks](#required-status-checks) section

#### 3. Require Branches to Be Up to Date Before Merging

- **Purpose**: Ensures the PR branch contains latest changes from main
- **Mechanism**: Requires rebasing or merging main into the feature branch
- **Benefit**: Prevents introducing conflicts and ensures code works with latest main
- **Note**: Automatically updates stale branches if enabled

#### 4. Include Administrators in Restrictions

- **Purpose**: Prevents administrators from bypassing branch protection
- **Security impact**: Ensures accountability and consistent code quality standards
- **Best practice**: Enable this to prevent accidental or emergency bypasses
- **Exception**: Only disable in extreme situations with documented justification

#### 5. Dismiss Stale Review Approvals

- **Purpose**: Invalidates reviews when new commits are pushed
- **Mechanism**: Requires new review after code changes
- **Benefit**: Ensures reviewers approve the actual code being merged
- **Best practice**: Always enable to maintain review quality

#### 6. Require Code Owner Review

- **Purpose**: Requires approval from designated CODEOWNERS file
- **File**: Create `.github/CODEOWNERS` in repository root
- **Format**: Path-based ownership rules
- **Benefit**: Ensures domain experts review critical changes
- **Example CODEOWNERS**:
  ```
  # Frontend changes
  /src/components/ @frontend-team
  
  # Backend changes
  /src/api/ @backend-team
  
  # DevOps changes
  /infra/ @devops-team
  
  # All changes
  * @project-maintainers
  ```

---

## Required Status Checks

Status checks are automated workflows that must pass before merging to `main`. Configure these checks through GitHub Actions or third-party CI/CD integrations.

### Essential Status Checks

#### 1. Build Workflow Success

- **Check name**: `build` (or your workflow name)
- **Purpose**: Compiles code and generates artifacts
- **Failure indicates**: Code has syntax errors or compilation issues
- **Configuration**: GitHub Actions workflow file in `.github/workflows/`
- **Typical workflow**:
  ```yaml
  name: Build
  on: [push, pull_request]
  jobs:
    build:
      runs-on: ubuntu-latest
      steps:
        - uses: actions/checkout@v3
        - uses: actions/setup-node@v3
        - run: npm ci
        - run: npm run build
  ```

#### 2. Tests Pass (Jest)

- **Check name**: `test` or `tests`
- **Purpose**: Verifies all unit and integration tests pass
- **Failure indicates**: Code breaks existing functionality
- **Coverage tracking**: Integrates with code coverage checks
- **Typical command**: `npm test -- --coverage`
- **Timeout**: Configure appropriate timeout (15-30 minutes)

#### 3. Code Coverage Minimum (70%)

- **Check name**: `coverage` or `codecov`
- **Threshold**: Minimum 70% code coverage
- **Purpose**: Ensures new code is tested
- **Tool options**: Jest, Codecov, Coveralls, Code Climate
- **Configuration example** (Jest in package.json):
  ```json
  {
    "jest": {
      "collectCoverageFrom": ["src/**/*.{js,jsx}"],
      "coverageThreshold": {
        "global": {
          "branches": 70,
          "functions": 70,
          "lines": 70,
          "statements": 70
        }
      }
    }
  }
  ```

#### 4. Linting Passes

- **Check name**: `lint` or `eslint`
- **Purpose**: Enforces code style and catches common errors
- **Tools**: ESLint, Prettier, StyleLint
- **Failure indicates**: Code doesn't meet style standards
- **Configuration**: `.eslintrc.json` or similar config file
- **Typical command**: `npm run lint -- --fix-warnings`

#### 5. No Merge Conflicts

- **Purpose**: Automatically checked by GitHub
- **Failure indicates**: Branch has conflicts with main
- **Resolution**: Requires developer to resolve and re-push
- **Note**: Often combined with "require branches up to date"

---

## Auto-Merge Configuration

### When to Enable Auto-Merge

Auto-merge automatically merges pull requests when all status checks pass and reviews are approved.

### Prerequisites for Auto-Merge

1. All required status checks must pass
2. Minimum required reviews must be approved
3. Branch must be up to date with main
4. No conflicts detected
5. Authorized user must enable auto-merge on the PR

### Enabling Auto-Merge

**Via GitHub Web UI:**
- Open pull request
- Look for "Auto-merge" button (if enabled in repo settings)
- Select merge strategy (Squash, Rebase, or Merge)
- PR merges automatically when conditions are met

**Via GitHub CLI:**
```bash
gh pr merge <PR_NUMBER> --auto --squash
```

### Merge Strategies

- **Squash**: Combines all commits into one (recommended for feature branches)
- **Rebase**: Replays commits on top of main (maintains history)
- **Merge**: Creates merge commit (preserves full history)

---

## Tag Protection

### Protecting Release Tags

Protect version tags to prevent accidental deletion or modification of releases.

### Configuration

1. Navigate to: Settings → Code security and analysis → Branch protection
2. Click "Add rule"
3. Pattern: `v*` (or `release/*`)
4. Apply same review requirements as main branch

### Why Tag Protection Matters

- Prevents accidental deletion of releases
- Maintains release history integrity
- Ensures audit trail for production versions
- Protects against unauthorized version changes

---

## Web UI Setup Guide

### Step 1: Navigate to Branch Protection Settings

1. Go to your GitHub repository
2. Click **Settings** (top right)
3. Click **Branches** (left sidebar)
4. Under "Branch protection rules", click **Add rule**

### Step 2: Select Branch Pattern

1. Pattern name field: Enter `main`
2. Confirm pattern applies to your main branch

### Step 3: Configure Protections

**Enable these options:**

1. ☑ Require a pull request before merging
   - Minimum reviews required: **1**

2. ☑ Require status checks to pass before merging
   - Require branches to be up to date before merging: **checked**
   - Select status checks (see next section)

3. ☑ Require code owner review before merging

4. ☑ Dismiss stale pull request approvals when new commits are pushed

5. ☑ Require status checks to pass before merging

6. ☑ Include administrators

7. ☑ Restrict who can push to matching branches (optional)

8. ☑ Allow force pushes (optional) - **recommended: disabled**

9. ☑ Allow deletions - **recommended: disabled**

### Step 4: Select Required Status Checks

After enabling "Require status checks to pass":

1. Status checks appear as you run workflows
2. Search and select:
   - ✓ build
   - ✓ test
   - ✓ coverage
   - ✓ lint

3. Click **Create** to save rule

---

## GitHub CLI (gh) Setup

### Prerequisites

- GitHub CLI installed (`gh version`)
- Authenticated with GitHub (`gh auth status`)
- Repository cloned locally

### Create Branch Protection Rule via CLI

```bash
# Basic branch protection with reviews
gh api repos/:owner/:repo/branches/main/protection \
  -X PUT \
  -f required_status_checks='{"strict": true, "contexts": ["build", "test", "coverage", "lint"]}' \
  -f required_pull_request_reviews='{"required_approving_review_count": 1, "dismiss_stale_reviews": true, "require_code_owner_reviews": true}' \
  -f enforce_admins=true \
  -f allow_force_pushes=false \
  -f allow_deletions=false
```

### Alternative: Using Script

Create `setup-branch-protection.sh`:

```bash
#!/bin/bash

REPO=$1  # owner/repo format
BRANCH="main"

if [ -z "$REPO" ]; then
  echo "Usage: $0 <owner/repo>"
  exit 1
fi

echo "Setting up branch protection for $REPO/$BRANCH..."

gh api repos/$REPO/branches/$BRANCH/protection \
  -X PUT \
  -f required_status_checks='{"strict":true,"contexts":["build","test","coverage","lint"]}' \
  -f required_pull_request_reviews='{"required_approving_review_count":1,"dismiss_stale_reviews":true,"require_code_owner_reviews":true}' \
  -f enforce_admins=true \
  -f allow_force_pushes=false \
  -f allow_deletions=false

echo "Branch protection configured successfully!"
```

### Usage

```bash
chmod +x setup-branch-protection.sh
./setup-branch-protection.sh owner/repo-name
```

### Verify Configuration via CLI

```bash
# View current branch protection settings
gh api repos/:owner/:repo/branches/main/protection

# Check if status check is required
gh api repos/:owner/:repo/branches/main/protection/required_status_checks
```

---

## Verification Checklist

### After Configuration, Verify:

- [ ] Branch protection rule exists for `main` branch
- [ ] Pull request reviews required (minimum 1)
- [ ] Status checks enabled and properly configured
- [ ] Build workflow passes in test PR
- [ ] Tests workflow passes and reports coverage
- [ ] Linting workflow passes
- [ ] Code owner review required
- [ ] Stale review dismissal enabled
- [ ] Administrators included in restrictions
- [ ] Branches required up to date
- [ ] Direct pushes to `main` are blocked
- [ ] Force pushes are disabled
- [ ] Branch deletion is disabled
- [ ] CODEOWNERS file created (if using code owner reviews)
- [ ] All required status checks appear in PR UI
- [ ] Auto-merge button available (optional verification)

### Test Protection

1. Create a test branch from `main`
2. Make a small change
3. Attempt to push directly to `main`: `git push origin main` (should fail)
4. Create a PR instead
5. Verify all status checks run
6. Verify approval is required
7. After approval and status checks pass, verify merge is allowed

---

## Best Practices

### Review Strategy

- **Single reviewer minimum**: Adequate for most projects
- **Two reviewers**: Recommended for mission-critical code
- **Timeouts**: Set review deadlines to prevent stale PRs
- **Reviewer rotation**: Vary reviewers to spread knowledge

### Status Check Configuration

- Keep checks fast (target < 10 minutes total)
- Fail fast: run quick checks before long ones
- Cache dependencies to speed up builds
- Parallelize tests where possible
- Use matrix builds for multiple Node versions

### Merge Strategy

- **Squash commits**: Keep main history clean
- **Rebase**: Maintain individual commit history
- **Merge commits**: Preserve branch structure
- Recommendation: Use squash for feature branches, rebase for release branches

### Automation

- Enable auto-merge for dependabot updates
- Configure branch auto-deletion after merge
- Set up codeowners for domain-specific reviews
- Implement PR templates for consistency

### Naming Conventions

- Use clear branch names: `feature/feature-name`, `fix/bug-description`
- Tag releases with semver: `v1.2.3`, `v2.0.0-beta`
- Use descriptive PR titles for release notes

---

## Security Implications

### Why Branch Protection Matters

1. **Prevents unauthorized changes**: Requires approval before code reaches production
2. **Enforces code review**: Catches security issues before deployment
3. **Ensures testing**: Blocks untested code from merging
4. **Maintains audit trail**: Git history shows who approved what
5. **Protects against accidents**: Prevents single typo from breaking production

### Protection Against Common Issues

| Threat | Protection |
|--------|-----------|
| Unauthorized pushes | Require PR and approval |
| Untested code | Require status checks |
| Stale reviews | Dismiss old approvals on new commits |
| Admin bypass | Include administrators in restrictions |
| Accidental deletion | Disable force pushes and deletions |
| Malicious code merge | Code owner review requirement |

### Compliance Considerations

- **SOC 2**: Requires change approval and testing
- **ISO 27001**: Mandates code review for security changes
- **HIPAA**: Requires audit trail of all production changes
- **PCI DSS**: Requires separation of duties in deployment

---

## Troubleshooting

### Common Issues and Solutions

#### Status Check Never Completes

**Problem**: Status check shows as "pending" indefinitely

**Solutions**:
- Check GitHub Actions workflow is properly configured
- Verify workflow has correct branch trigger: `on: [push, pull_request]`
- Check workflow logs for errors
- Ensure runners are available
- Increase timeout limits in workflow file

#### "Required status check missing"

**Problem**: Error says required check doesn't exist

**Solutions**:
- Run workflow at least once to register it
- Verify exact status check name matches what appears in PR
- Remove and re-add status check requirement
- Example: Status check shows as "build (ubuntu-latest)" not just "build"

#### Cannot Merge Even After Approval

**Problem**: PR shows approved but merge button is disabled

**Solutions**:
- Verify all status checks are passing (green checkmarks)
- Ensure branch is up to date with main
- Check that minimum review count is met
- Verify code owner reviews if applicable
- Look for any administrator enforcements

#### Administrators Can Still Bypass Protection

**Problem**: Admin was able to merge without reviews

**Solutions**:
- Verify "Include administrators" checkbox is checked
- Re-save the rule to apply to administrators
- Check if there are multiple rules (last one might override)
- View branch protection settings to confirm enforcement

#### CODEOWNERS Not Recognized

**Problem**: Code owner review requirement doesn't work

**Solutions**:
- Verify `.github/CODEOWNERS` file exists
- Check file syntax is correct
- Use wildcard `*` for required reviewers
- Verify paths in CODEOWNERS match actual file structure
- Allow time for GitHub to sync CODEOWNERS (usually immediate)

#### Auto-Merge Button Not Appearing

**Problem**: Cannot enable auto-merge on pull request

**Solutions**:
- Enable auto-merge in Settings → General → Pull Requests
- Verify all required checks pass
- Ensure pull request is approved
- Check that user has write access to repository
- Refresh the page to see updated UI

---

## Additional Resources

- [GitHub Docs: Branch Protection Rules](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-protected-branches)
- [GitHub Docs: Status Checks](https://docs.github.com/en/repositories/configuring-branches-and-merges-in-your-repository/managing-protected-branches/about-status-checks)
- [GitHub Docs: Code Owners](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/customizing-your-repository/about-code-owners)
- [GitHub CLI Reference](https://cli.github.com/manual/)

## Document Version

- **Version**: 1.0
- **Last Updated**: 2026-08-16
- **Issue**: #9
- **Status**: Ready for Implementation
