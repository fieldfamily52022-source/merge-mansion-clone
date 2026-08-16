#!/usr/bin/env node

/**
 * GitHub Automation Setup
 * Automates GitHub configuration using Playwright
 */

const { chromium } = require('playwright');
const fs = require('fs');

class GitHubAutomation {
    constructor(username, password, owner, repo) {
        this.username = username;
        this.password = password;
        this.owner = owner;
        this.repo = repo;
        this.browser = null;
        this.page = null;
    }

    async setup() {
        try {
            console.log('\n🔧 GitHub Automation Setup\n');
            console.log('Note: This requires your GitHub username and password');
            console.log('(or use a Personal Access Token)\n');

            await this.launchBrowser();
            await this.login();
            await this.createRepository();
            await this.configureRepository();
            await this.createLabels();
            await this.createProjectBoard();
            await this.setupNotifications();

            console.log('\n✅ GitHub automation complete!\n');
            await this.browser.close();

        } catch (error) {
            console.error('Error:', error.message);
            if (this.browser) await this.browser.close();
            throw error;
        }
    }

    async launchBrowser() {
        console.log('🌐 Launching browser...');
        this.browser = await chromium.launch({ headless: false });
        this.page = await this.browser.newPage();
    }

    async login() {
        console.log('🔐 Logging into GitHub...');

        await this.page.goto('https://github.com/login');
        await this.page.waitForSelector('[name="login"]');

        // Enter credentials
        await this.page.fill('[name="login"]', this.username);
        await this.page.fill('[name="password"]', this.password);
        await this.page.click('[type="submit"]');

        // Wait for 2FA or dashboard
        try {
            await this.page.waitForNavigation({ timeout: 5000 });
        } catch (e) {
            // Might be 2FA
            console.log('⚠️  Please complete 2FA if prompted...');
            await this.page.waitForNavigation({ timeout: 30000 });
        }

        console.log('✓ Logged in');
    }

    async createRepository() {
        console.log('📦 Creating repository...');

        await this.page.goto('https://github.com/new');

        // Fill in repository details
        await this.page.fill('[name="repository[name]"]', this.repo);
        await this.page.fill(
            '[name="repository[description]"]',
            'Merge Mansion Indie Game - DevOps Tracking'
        );

        // Public repository
        await this.page.click('[value="public"]');

        // Initialize with README
        await this.page.click('[name="repository[initialize_with_readme]"]');

        // Add .gitignore
        await this.page.click('text=Add .gitignore');
        await this.page.click('button:has-text("Node")');

        // Add license
        await this.page.click('text=Add a license');
        await this.page.click('button:has-text("MIT")');

        // Create
        await this.page.click('button:has-text("Create repository")');
        await this.page.waitForNavigation();

        console.log('✓ Repository created');
    }

    async configureRepository() {
        console.log('⚙️  Configuring repository...');

        // Go to settings
        await this.page.click('text=Settings');
        await this.page.waitForNavigation();

        // Enable Issues
        console.log('  - Enabling Issues...');
        await this.page.check('[name="repository[has_issues]"]');

        // Enable Projects
        console.log('  - Enabling Projects...');
        await this.page.check('[name="repository[has_projects]"]');

        // Enable Wiki
        console.log('  - Enabling Wiki...');
        await this.page.check('[name="repository[has_wiki]"]');

        // Enable Discussions
        try {
            console.log('  - Enabling Discussions...');
            await this.page.check('[name="repository[has_discussions]"]');
        } catch (e) {
            console.log('  - Discussions not available');
        }

        // Save
        try {
            await this.page.click('button:has-text("Save changes")');
            await this.page.waitForTimeout(1000);
        } catch (e) {
            console.log('  - Settings auto-saved');
        }

        console.log('✓ Repository configured');
    }

    async createLabels() {
        console.log('🏷️  Creating labels...');

        // Go to labels
        await this.page.goto(
            `https://github.com/${this.owner}/${this.repo}/labels`
        );

        const labels = [
            // Type labels
            { name: 'feature', color: '1f77b4', description: 'New feature' },
            { name: 'bug', color: 'd62728', description: 'Bug report' },
            { name: 'documentation', color: '2ca02c', description: 'Documentation' },
            { name: 'chore', color: '7f7f7f', description: 'Maintenance task' },

            // Priority labels
            { name: 'priority/critical', color: 'ff0000', description: 'Critical priority' },
            { name: 'priority/high', color: 'ff7f00', description: 'High priority' },
            { name: 'priority/medium', color: 'ffff00', description: 'Medium priority' },
            { name: 'priority/low', color: '00ff00', description: 'Low priority' },

            // Status labels
            { name: 'status/ready', color: '00ff7f', description: 'Ready to start' },
            { name: 'status/in-progress', color: '0000ff', description: 'In progress' },
            { name: 'status/blocked', color: 'ff0000', description: 'Blocked' },
            { name: 'status/review', color: '7f00ff', description: 'In review' },
            { name: 'status/done', color: 'cccccc', description: 'Completed' }
        ];

        for (const label of labels) {
            try {
                console.log(`  - Creating label: ${label.name}...`);
                await this.page.click('button:has-text("New label")');
                await this.page.waitForSelector('[name="label[name]"]');

                await this.page.fill('[name="label[name]"]', label.name);
                await this.page.fill('[name="label[color]"]', label.color);
                await this.page.fill('[name="label[description]"]', label.description);

                await this.page.click('button:has-text("Create label")');
                await this.page.waitForTimeout(500);
            } catch (e) {
                console.log(`  - Label ${label.name} may already exist`);
            }
        }

        console.log('✓ Labels created');
    }

    async createProjectBoard() {
        console.log('📊 Creating project board...');

        try {
            await this.page.click('text=Projects');
            await this.page.waitForSelector('button:has-text("New project")');
            await this.page.click('button:has-text("New project")');

            await this.page.waitForSelector('[name="project[name]"]');
            await this.page.fill('[name="project[name]"]', 'Merge Mansion Development');
            await this.page.fill(
                '[name="project[body]"]',
                'Track game development progress, features, and bugs'
            );

            // Choose template
            await this.page.click('text=Table');

            // Create
            await this.page.click('button:has-text("Create project")');
            await this.page.waitForNavigation();

            console.log('✓ Project board created');
        } catch (e) {
            console.log('⚠️  Project board creation skipped');
        }
    }

    async setupNotifications() {
        console.log('🔔 Setting up notifications...');

        try {
            // Go to settings
            await this.page.goto('https://github.com/settings/notifications');

            // Configure email notifications
            await this.page.check('[name="notificationsetting[email_on_mention]"]');
            await this.page.check('[name="notificationsetting[email_on_own_activity]"]');

            console.log('✓ Notifications configured');
        } catch (e) {
            console.log('⚠️  Notification setup skipped');
        }
    }
}

// Main
async function main() {
    const readline = require('readline');
    const rl = readline.createInterface({
        input: process.stdin,
        output: process.stdout
    });

    const prompt = (question) => new Promise(resolve => rl.question(question, resolve));

    try {
        console.log('\n🔧 GitHub Automation Setup\n');

        const username = await prompt('GitHub username: ');
        const password = await prompt('GitHub password (or token): ');
        const owner = await prompt('Repository owner (your username): ');
        const repo = await prompt('Repository name (default: merge-mansion-clone): ') || 'merge-mansion-clone';

        rl.close();

        const automation = new GitHubAutomation(username, password, owner, repo);
        await automation.setup();

    } catch (error) {
        console.error('Setup failed:', error.message);
        process.exit(1);
    }
}

main();
