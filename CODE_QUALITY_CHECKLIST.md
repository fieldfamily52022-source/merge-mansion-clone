# Code Quality Checklist

## Code Style Guidelines

### Naming Conventions
- **Methods and Variables**: Use `camelCase`
  - ✓ `getUserData()`, `isValidEmail`, `totalAmount`
  - ✗ `get_user_data()`, `IsValidEmail`, `total_amount`
- **Classes and Namespaces**: Use `PascalCase`
  - ✓ `UserManager`, `DataProcessor`, `ConfigHandler`
  - ✗ `userManager`, `dataProcessor`, `config_handler`
- **Constants**: Use `UPPER_SNAKE_CASE`
  - ✓ `MAX_RETRY_COUNT`, `DEFAULT_TIMEOUT`
  - ✗ `maxRetryCount`, `defaultTimeout`
- **Private Members**: Prefix with underscore or use language conventions
  - ✓ `_internalState`, `privateMethod()`
  - ✗ `internal_state`, `private_method`

### Comment Style
- Prefer brief one-liner comments above code blocks
- Use `//` for single-line comments, not `/* */`
- Avoid redundant comments that restate code
- Include *why*, not just *what*
- No multi-line block comments except file headers

### Method Organization
- Public methods before private methods
- Static/class methods after instance methods
- Getters/setters together
- Related methods grouped logically

### Consistent Indentation
- Use 4 spaces per indentation level (NOT tabs)
- Maintain consistency across entire codebase
- No mixed indentation within files

### Line Length
- Maximum 120 characters per line
- Break long lines after commas or operators
- Align continued lines for readability

## Performance Benchmarks

### Method Execution Time Targets
- Critical path operations: < 100ms
- UI-blocking operations: < 16ms (60 FPS)
- I/O operations: < 1s (with timeout handling)
- Database queries: < 500ms
- API calls: < 2s (with fallback)

### Memory Usage Limits
- Per-object overhead: < 1KB minimum
- Cache size: Not to exceed 50% of available memory
- Memory leak detection: Zero tolerance
- Garbage collection pauses: < 100ms

### Allocation-Free Targets
- Hot loops: Pre-allocate or use object pools
- Event handlers: Reuse where possible
- String building: Use StringBuilder or equivalent
- Collections: Pre-size when capacity known

### Cache Hit Rate Targets
- Query result caches: ≥ 85%
- Computed value caches: ≥ 90%
- Resource caches: ≥ 80%

### Load Time Requirements
- Application startup: < 3s
- Page navigation: < 500ms
- Data loading: < 1s for typical datasets
- Lazy-loaded resources: < 200ms per chunk

## Security Checklist

### No Hardcoded Secrets
- ✗ Passwords, API keys, tokens in code
- ✗ Database credentials in configuration files
- ✓ Use environment variables or secure vaults
- ✓ Externalize sensitive configuration

### Input Validation at Boundaries
- Validate all user input before processing
- Implement whitelist validation where possible
- Reject oversized inputs
- Sanitize file uploads

### SQL Injection Prevention
- Use parameterized queries/prepared statements
- Never concatenate user input into SQL
- Validate data types before queries
- Implement query logging for audit trails

### Error Handling Without Leaking Internals
- Don't expose stack traces to users
- Log full errors server-side
- Return generic error messages to clients
- Avoid revealing database schema or file paths

### Secure Random Number Generation
- Use cryptographically secure RNG for security tokens
- Use `SecureRandom` or equivalent
- Never use `Math.random()` for security purposes
- Proper entropy initialization

## Accessibility Standards

### UI Contrast Ratios
- Text contrast: WCAG AA minimum 4.5:1 (normal), 3:1 (large)
- UI components: 3:1 minimum contrast
- Test with colorblind simulation tools
- Avoid color as sole information method

### Keyboard Navigation Support
- All interactive elements accessible via Tab
- Logical tab order (left-to-right, top-to-bottom)
- Escape key closes modals/dropdowns
- Enter/Space activate buttons

### Screen Reader Compatibility
- Semantic HTML structure
- ARIA labels for unlabeled elements
- Form labels properly associated
- Icon buttons include text alternatives
- Images include alt text

### Text Size Requirements
- Minimum font size: 14px for body text
- Support up to 200% zoom
- Responsive text sizing
- Line height: 1.5x minimum

## Documentation Requirements

### Class-Level XML Docs
```csharp
/// <summary>
/// Manages user authentication and session handling.
/// </summary>
/// <remarks>
/// This class is thread-safe for concurrent requests.
/// </remarks>
```

### Method Documentation
```csharp
/// <summary>Retrieves user profile by ID.</summary>
/// <param name="userId">The unique user identifier.</param>
/// <param name="includeDetails">Whether to fetch related details.</param>
/// <returns>User profile object or null if not found.</returns>
/// <exception cref="ArgumentNullException">Thrown when userId is null.</exception>
```

### Parameter Descriptions
- One sentence describing the parameter
- Include valid range/format requirements
- Note any required permissions or context
- Specify null-handling behavior

### Return Value Documentation
- Type and meaning
- Possible null conditions
- Collection size hints
- Enumeration of possible values

### Example Usage in Docs
```csharp
/// <example>
/// <code>
/// var user = manager.GetUser("user@example.com");
/// if (user != null) { ProcessUser(user); }
/// </code>
/// </example>
```

## Testing Requirements

### Unit Test Coverage
- Target: 80%+ code coverage
- All public methods tested
- Edge cases covered
- Error conditions tested
- Mock external dependencies

### Integration Test Scenarios
- Component interaction testing
- Database transaction handling
- API endpoint validation
- Service-to-service communication
- Cache invalidation scenarios

### Edge Case Handling
- Empty/null inputs
- Boundary values (min/max)
- Very large datasets
- Unicode and special characters
- Concurrent access scenarios

### Error Path Testing
- All exception types tested
- Recovery mechanisms validated
- Fallback behavior confirmed
- Timeout scenarios covered
- Resource cleanup verified

### Performance Test Coverage
- Load testing with realistic data
- Stress testing with extreme scenarios
- Memory leak detection
- Cache effectiveness measurement
- Regression testing baseline

## Refactoring Notes

### Code Duplication Removal
- Copy-paste code merged into shared functions
- Similar logic consolidated
- Helper methods extracted
- Template methods implemented where appropriate

### Method Extraction Opportunities
- Methods > 20 lines: candidates for extraction
- Single responsibility principle: 1 method = 1 responsibility
- Cohesion improvement: group related operations
- Testability enhancement: smaller, focused methods

### Simplification Suggestions
- Complex conditionals: break into named boolean variables
- Deep nesting: extract into separate methods
- Magic numbers: extract to named constants
- Redundant conditions: simplify boolean logic

### Design Pattern Opportunities
- Repeated creation logic: Factory pattern
- Complex initialization: Builder pattern
- State-dependent behavior: State pattern
- Cross-cutting concerns: Decorator pattern
- Object creation variations: Strategy pattern

### Dependency Injection Usage
- Inject dependencies rather than creating them
- Use interfaces, not concrete implementations
- Constructor injection for required dependencies
- Avoid service locator patterns

## Review Process Checklist

### PR Description Completeness
- [ ] Clear title (50 chars max)
- [ ] Problem/motivation explained
- [ ] Solution description
- [ ] Related issue linked
- [ ] Breaking changes noted

### Test Coverage Verification
- [ ] Unit tests included
- [ ] Coverage maintained or improved
- [ ] Edge cases covered
- [ ] Error scenarios tested
- [ ] Performance impact assessed

### Performance Impact Assessment
- [ ] Benchmark comparisons provided
- [ ] Memory allocation analyzed
- [ ] Database query efficiency reviewed
- [ ] API response times validated
- [ ] Large dataset handling tested

### Security Review
- [ ] No hardcoded secrets
- [ ] Input validation present
- [ ] Output encoding applied
- [ ] Authentication/authorization correct
- [ ] Error messages sanitized

### Documentation Review
- [ ] Code comments clear
- [ ] XML docs complete
- [ ] README updated if needed
- [ ] API docs accurate
- [ ] Examples provided

### Backwards Compatibility Check
- [ ] Existing APIs unchanged
- [ ] Deprecation warnings added if modified
- [ ] Migration path documented
- [ ] Database migrations included
- [ ] Configuration backwards compatible

## Scoring Rubric

### Code Quality Score (0-100)
- **90-100**: Excellent - Meets all standards, minimal improvements
- **80-89**: Good - Meets most standards, minor improvements needed
- **70-79**: Acceptable - Meets core standards, notable improvements needed
- **60-69**: Needs Work - Missing several standards, significant refactoring required
- **Below 60**: Poor - Multiple standard violations, major changes needed

### Quality Dimensions
1. **Style Compliance** (20 points): Naming, formatting, consistency
2. **Performance** (20 points): Execution speed, memory usage
3. **Security** (20 points): Input validation, data protection
4. **Documentation** (15 points): Comments, docs, examples
5. **Testing** (15 points): Coverage, edge cases
6. **Maintainability** (10 points): Simplicity, duplication

## Automated vs Manual Review Checklist

### Automated Checks (Tools & CI/CD)
- [ ] Linter passes (style, formatting)
- [ ] Unit tests pass (80%+ coverage)
- [ ] Static analysis passes (no critical issues)
- [ ] Security scanner passes (no vulnerabilities)
- [ ] Performance benchmarks within tolerance
- [ ] Build succeeds on all platforms

### Manual Review (Developer)
- [ ] Code readability and clarity
- [ ] Design appropriateness
- [ ] Test quality and comprehensiveness
- [ ] Documentation accuracy and completeness
- [ ] Backwards compatibility impact
- [ ] Security assumptions validated
- [ ] Performance assumptions validated

## Common Issues and Fixes

| Issue | Detection | Fix |
|-------|-----------|-----|
| Hardcoded strings | Manual review, regex | Extract to constants/resources |
| Long methods | Line count, cyclomatic complexity | Extract helper methods |
| Missing tests | Coverage reports | Write unit tests for uncovered paths |
| Unclear naming | Code review | Rename with descriptive identifiers |
| Memory leaks | Profiler, memory tests | Implement proper cleanup/disposal |
| SQL injection | Static analysis, security tools | Use parameterized queries |
| No error handling | Code review | Add try-catch and validation |
| Unused code | Analyzer, build warnings | Remove dead code |
| Deep nesting | Visual inspection | Extract methods, reduce conditions |
| Magic numbers | Code review | Extract to named constants |

## Tools for Quality Measurement

### Linting & Style
- **EditorConfig**: Enforce consistent formatting
- **Roslyn Analyzers** (C#): Static code analysis
- **ESLint** (JavaScript): Code quality and style
- **Prettier**: Code formatter
- **SonarQube**: Multi-language quality gate

### Performance Testing
- **BenchmarkDotNet** (C#): Micro-benchmarking
- **JetBrains Profiler**: Memory and CPU profiling
- **Chrome DevTools**: Web performance analysis
- **Apache JMeter**: Load testing
- **Locust**: Distributed load testing

### Security Scanning
- **OWASP ZAP**: Web application security testing
- **Snyk**: Dependency vulnerability scanning
- **Checkmarx/Veracode**: Static application security
- **Burp Suite**: Web security testing

### Test Coverage
- **OpenCover** (C#): Coverage reporting
- **Istanbul/nyc** (JavaScript): Coverage measurement
- **Codecov**: Coverage tracking and reporting
- **SonarQube**: Coverage visualization

### Documentation Generation
- **Sandcastle** (C#): XML doc generation
- **JSDoc** (JavaScript): Comment-based documentation
- **Sphinx**: Multi-language documentation
- **MkDocs**: Markdown documentation hosting

### Code Complexity Analysis
- **NDepend**: .NET dependency and complexity analysis
- **Cyclomatic Complexity Analyzer**: Branch complexity
- **Code Climate**: Code quality metrics
- **Plato**: JavaScript complexity analysis

## Review Workflow

1. **Pre-Submission**: Run local linter and tests
2. **Automated Checks**: CI/CD pipeline validation
3. **Peer Review**: Manual code review (1-2 reviewers)
4. **Approval**: Address feedback and re-review if needed
5. **Merge**: Merge to main branch with CI passing
6. **Post-Merge**: Monitor for regressions and issues

## Quality Gates

- All automated checks pass
- Minimum 80% test coverage
- Zero critical security issues
- Code review approval (1+ reviewer)
- Performance benchmarks within limits
- Documentation complete for public APIs
- No hardcoded secrets or credentials
