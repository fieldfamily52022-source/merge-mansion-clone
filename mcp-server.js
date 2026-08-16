/**
 * Merge Mansion DevOps MCP Server
 * Handles GitHub integration, issue creation, pipeline management
 */

const http = require('http');
const https = require('https');
const fs = require('fs');
const path = require('path');
const { Octokit } = require("@octokit/rest");

class DevOpsMCPServer {
    constructor(config = {}) {
        this.githubToken = config.githubToken || process.env.GITHUB_TOKEN;
        this.owner = config.owner || 'merge-mansion';
        this.repo = config.repo || 'merge-mansion-clone';
        this.port = config.port || 3000;

        this.octokit = new Octokit({
            auth: this.githubToken
        });

        this.issues = [];
        this.pipelines = [];
        this.metrics = {};
    }

    async initialize() {
        console.log('Initializing DevOps MCP Server...');
        await this.createRepository();
        await this.setupWorkflows();
        await this.setupProject();
        await this.startServer();
    }

    async createRepository() {
        try {
            console.log(`Creating/verifying repository: ${this.owner}/${this.repo}`);

            // Try to get repo, create if doesn't exist
            try {
                await this.octokit.repos.get({
                    owner: this.owner,
                    repo: this.repo
                });
                console.log('✓ Repository exists');
            } catch (err) {
                if (err.status === 404) {
                    console.log('Creating new repository...');
                    await this.octokit.repos.createForAuthenticatedUser({
                        name: this.repo,
                        description: 'Merge Mansion Indie Game - DevOps Tracking',
                        private: false,
                        has_issues: true,
                        has_projects: true,
                        has_wiki: true,
                        is_template: false
                    });
                    console.log('✓ Repository created');
                }
            }
        } catch (error) {
            console.error('Repository setup error:', error.message);
        }
    }

    async setupWorkflows() {
        try {
            console.log('Setting up GitHub Actions workflows...');

            const workflows = {
                'build.yml': this.getBuildWorkflow(),
                'test.yml': this.getTestWorkflow(),
                'deploy.yml': this.getDeployWorkflow()
            };

            for (const [name, content] of Object.entries(workflows)) {
                await this.createOrUpdateFile(
                    `.github/workflows/${name}`,
                    content,
                    `Add ${name} workflow`
                );
            }

            console.log('✓ Workflows configured');
        } catch (error) {
            console.error('Workflow setup error:', error.message);
        }
    }

    async setupProject() {
        try {
            console.log('Setting up GitHub Project...');

            // Create project board
            const project = await this.octokit.projects.createForRepo({
                owner: this.owner,
                repo: this.repo,
                name: 'Merge Mansion Development',
                body: 'Track development, features, and bugs'
            });

            console.log('✓ Project board created');
        } catch (error) {
            console.error('Project setup error:', error.message);
        }
    }

    async createIssue(data) {
        try {
            const {
                title,
                body,
                labels = [],
                milestone = null,
                assignees = []
            } = data;

            const issue = await this.octokit.issues.create({
                owner: this.owner,
                repo: this.repo,
                title,
                body,
                labels,
                milestone,
                assignees
            });

            this.issues.push({
                id: issue.data.id,
                number: issue.data.number,
                title: issue.data.title,
                status: 'open',
                created_at: new Date(),
                url: issue.data.html_url
            });

            console.log(`✓ Issue #${issue.data.number} created: ${title}`);
            return issue.data;
        } catch (error) {
            console.error('Issue creation error:', error.message);
            throw error;
        }
    }

    async updateIssue(issueNumber, data) {
        try {
            const updated = await this.octokit.issues.update({
                owner: this.owner,
                repo: this.repo,
                issue_number: issueNumber,
                ...data
            });

            console.log(`✓ Issue #${issueNumber} updated`);
            return updated.data;
        } catch (error) {
            console.error('Issue update error:', error.message);
            throw error;
        }
    }

    async getIssues(status = 'open') {
        try {
            const issues = await this.octokit.issues.listForRepo({
                owner: this.owner,
                repo: this.repo,
                state: status,
                per_page: 100
            });

            return issues.data.map(issue => ({
                number: issue.number,
                title: issue.title,
                status: issue.state,
                labels: issue.labels.map(l => l.name),
                created_at: issue.created_at,
                updated_at: issue.updated_at,
                url: issue.html_url
            }));
        } catch (error) {
            console.error('Fetch issues error:', error.message);
            return [];
        }
    }

    async createOrUpdateFile(path, content, message) {
        try {
            // Check if file exists
            let sha;
            try {
                const existing = await this.octokit.repos.getContent({
                    owner: this.owner,
                    repo: this.repo,
                    path
                });
                sha = existing.data.sha;
            } catch (err) {
                sha = null;
            }

            const params = {
                owner: this.owner,
                repo: this.repo,
                path,
                message,
                content: Buffer.from(content).toString('base64')
            };

            if (sha) {
                params.sha = sha;
            }

            await this.octokit.repos.createOrUpdateFileContents(params);
            console.log(`✓ File updated: ${path}`);
        } catch (error) {
            console.error(`File update error (${path}):`, error.message);
        }
    }

    getBuildWorkflow() {
        return `name: Build

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  build:
    runs-on: ubuntu-latest

    steps:
    - uses: actions/checkout@v2

    - name: Setup Node.js
      uses: actions/setup-node@v2
      with:
        node-version: '16'

    - name: Install dependencies
      run: npm install

    - name: Build
      run: npm run build

    - name: Upload artifacts
      uses: actions/upload-artifact@v2
      with:
        name: build
        path: dist/
`;
    }

    getTestWorkflow() {
        return `name: Tests

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  test:
    runs-on: ubuntu-latest

    steps:
    - uses: actions/checkout@v2

    - name: Setup Node.js
      uses: actions/setup-node@v2
      with:
        node-version: '16'

    - name: Install dependencies
      run: npm install

    - name: Run tests
      run: npm test

    - name: Upload coverage
      uses: codecov/codecov-action@v2
`;
    }

    getDeployWorkflow() {
        return `name: Deploy

on:
  push:
    branches: [ main ]

jobs:
  deploy:
    runs-on: ubuntu-latest

    steps:
    - uses: actions/checkout@v2

    - name: Deploy to production
      run: echo 'Deploy steps would go here'
`;
    }

    startServer() {
        const server = http.createServer(async (req, res) => {
<<<<<<< HEAD
=======
            res.setHeader('Content-Type', 'application/json');
>>>>>>> 50289d88b6826935ff53d940b6903d44f4817a38
            res.setHeader('Access-Control-Allow-Origin', '*');

            if (req.method === 'OPTIONS') {
                res.writeHead(200);
                res.end();
                return;
            }

            try {
<<<<<<< HEAD
                // Serve static files
                if (req.url === '/' || req.url === '/dashboard.html') {
                    const dashboardPath = path.join(__dirname, 'dashboard.html');
                    const content = fs.readFileSync(dashboardPath, 'utf-8');
                    res.setHeader('Content-Type', 'text/html');
                    res.writeHead(200);
                    res.end(content);
                    return;
                }

                res.setHeader('Content-Type', 'application/json');

=======
>>>>>>> 50289d88b6826935ff53d940b6903d44f4817a38
                // API Routes
                if (req.url === '/api/issues' && req.method === 'GET') {
                    const status = new URL(`http://localhost${req.url}`).searchParams.get('status') || 'open';
                    const issues = await this.getIssues(status);
                    res.writeHead(200);
                    res.end(JSON.stringify({ issues }));
                }
                else if (req.url === '/api/issues' && req.method === 'POST') {
                    let body = '';
                    req.on('data', chunk => body += chunk);
                    req.on('end', async () => {
                        const data = JSON.parse(body);
                        const issue = await this.createIssue(data);
                        res.writeHead(201);
                        res.end(JSON.stringify({ success: true, issue }));
                    });
                }
                else if (req.url.match(/^\/api\/issues\/\d+$/) && req.method === 'PATCH') {
                    const number = parseInt(req.url.split('/').pop());
                    let body = '';
                    req.on('data', chunk => body += chunk);
                    req.on('end', async () => {
                        const data = JSON.parse(body);
                        const issue = await this.updateIssue(number, data);
                        res.writeHead(200);
                        res.end(JSON.stringify({ success: true, issue }));
                    });
                }
                else if (req.url === '/api/metrics' && req.method === 'GET') {
                    const openIssues = await this.getIssues('open');
                    const closedIssues = await this.getIssues('closed');

                    res.writeHead(200);
                    res.end(JSON.stringify({
                        openCount: openIssues.length,
                        closedCount: closedIssues.length,
                        totalCount: openIssues.length + closedIssues.length,
                        openIssues,
                        closedIssues
                    }));
                }
                else if (req.url === '/health' && req.method === 'GET') {
                    res.writeHead(200);
                    res.end(JSON.stringify({ status: 'healthy', timestamp: new Date() }));
                }
                else {
                    res.writeHead(404);
                    res.end(JSON.stringify({ error: 'Not found' }));
                }
            } catch (error) {
                res.writeHead(500);
                res.end(JSON.stringify({ error: error.message }));
            }
        });

        server.listen(this.port, () => {
            console.log(`\n✓ DevOps MCP Server running on http://localhost:${this.port}`);
<<<<<<< HEAD
            console.log(`  - Dashboard: http://localhost:${this.port}/`);
=======
>>>>>>> 50289d88b6826935ff53d940b6903d44f4817a38
            console.log(`  - API: http://localhost:${this.port}/api`);
            console.log(`  - Health: http://localhost:${this.port}/health`);
        });

        return server;
    }
}

module.exports = DevOpsMCPServer;

// Export main function for CLI
if (require.main === module) {
    const server = new DevOpsMCPServer({
        githubToken: process.env.GITHUB_TOKEN,
        owner: 'merge-mansion',
        repo: 'merge-mansion-clone',
        port: 3000
    });

    server.initialize().catch(console.error);
}
