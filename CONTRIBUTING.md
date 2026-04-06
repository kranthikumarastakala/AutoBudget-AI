# Contributing to AutoBudget AI

## Code of Conduct

We are committed to providing a welcoming and inspiring community for all. Please treat everyone with respect and kindness.

## Getting Started

1. Fork the repository
2. Clone your fork: `git clone https://github.com/YOUR_USERNAME/AutoBudgetAI.git`
3. Create upstream remote: `git remote add upstream https://github.com/official-repo/AutoBudgetAI.git`
4. Create feature branch: `git checkout -b feature/your-feature-name`

## Development Setup

Follow the instructions in [docs/SETUP.md](docs/SETUP.md)

## Code Standards

### Backend (C#)
- Follow [C# Coding Conventions](https://docs.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- Use async/await patterns
- Add XML documentation to public APIs
- Keep methods focused and testable
- Use meaningful variable names

### Frontend (TypeScript)
- Use TypeScript for type safety
- Follow ESLint rules
- Format code with Prettier
- Use React hooks, avoid class components
- Keep components small and reusable

### General
- Write clear, descriptive commit messages
- Add tests for new features
- Update documentation
- Follow DRY principles
- Keep functions small (< 20 lines ideally)

## Commit Messages

Format: `<type>(<scope>): <description>`

Types:
- `feat`: New feature
- `fix`: Bug fix
- `docs`: Documentation
- `style`: Code style (formatting)
- `refactor`: Code refactoring
- `test`: Test additions/changes
- `chore`: Build, dependencies

Examples:
```
feat(auth): add JWT token refresh
fix(transactions): correct category assignment
docs: update API documentation
```

## Pull Request Process

1. Update with upstream: `git pull upstream main`
2. Make your changes
3. Run tests: `npm test` (frontend) or `dotnet test` (backend)
4. Run linter: `npm run lint` (frontend)
5. Commit and push to your fork
6. Create PR with clear description
7. Address review comments
8. Squash commits if requested: `git rebase -i main`

### PR Title Format
Same as commit messages:
- ✅ `feat(budget): add spending alerts for budget limits`
- ❌ `add feature`

### PR Description Template
```markdown
## Description
Brief description of changes

## Motivation
Why are these changes needed?

## Testing
How to test these changes?

## Screenshots (if UI change)
Add relevant screenshots

## Checklist
- [ ] Tests added/updated
- [ ] Documentation updated
- [ ] No breaking changes
```

## Testing

### Backend
```bash
cd backend

# All tests
dotnet test

# Specific test class
dotnet test --filter "FullyQualifiedName~UserServiceTests"

# With coverage
dotnet test /p:CollectCoverage=true
```

### Frontend
```bash
cd frontend

# Run all tests
npm test

# Watch mode
npm run test:watch

# Coverage
npm test -- --coverage
```

## Performance Guidelines

- **Backend**: Keep response times < 500ms
- **Frontend**: Keep bundle size < 200KB
- **Database**: Use indexes for frequently queried columns
- **API**: Implement pagination for large datasets

## Documentation

Update docs for:
- New features
- API changes
- Architecture decisions
- Breaking changes
- New dependencies

## Security

- Never commit secrets or API keys
- Use environment variables for sensitive data
- Report security issues privately to maintainers
- Follow OWASP guidelines
- Validate all inputs
- Use parameterized queries

## Questions or Suggestions?

- Check documentation in [docs/](docs/)
- Review existing issues and discussions
- Create new GitHub issue
- Reach out to maintainers

## License

By contributing, you agree that your contributions will be licensed under the project's license.

---

**Thank you for contributing to AutoBudget AI!** 🙏
