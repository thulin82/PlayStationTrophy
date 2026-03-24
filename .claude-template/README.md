# PSN Trophy Viewer - Claude AI Project Template

This folder contains a reusable template for using Claude Code to help with full-stack web development projects. The template follows Claude Code best practices including CLAUDE.md configuration, reusable skills, and structured documentation.

## Template Contents

```
.claude-template/
├── skills/
│   ├── architect.md        # System architecture & design patterns
│   ├── psn-api.md          # PlayStation API integration (project-specific)
│   ├── dotnet-setup.md     # .NET scaffolding & conventions
│   └── azure-deploy.md     # Azure & CI/CD deployment
├── README.md               # This file
└── TEMPLATE.md             # Instructions for reusing this template
```

## How to Use This Template

### 1. Load the Configuration

The `CLAUDE.md` file in the project root loads automatically and contains:

- Project conventions and standards
- Technology stack definitions
- Folder structure rules
- AI collaboration patterns
- Security checklist

### 2. Use Skills with Claude

Skills are reusable knowledge pieces loaded on-demand:

```
/architect          - Ask about system design decisions
/psn-api           - Ask about PlayStation API integration
/dotnet-setup      - Ask about .NET project structure
/azure-deploy      - Ask about Azure deployment & CI/CD
```

Or mention them naturally:

> "Using the architect skill, how should I structure the data layer?"

### 3. Ask Phase-Specific Questions

Within the context of your project, Claude automatically knows:

- Your project structure (src/, docs/)
- Your configuration (CLAUDE.md)
- Available skills and pattern libraries
- Project conventions and standards

## Template Features

✅ **Reusable Across Projects**

- General patterns in skills (Service, Repository, DI, testing)
- Project-specific patterns in CLAUDE.md (PlayStation API, Azure)
- Copy to new projects and customize CLAUDE.md

✅ **Industry Standards**

- SOLID principles
- Clean architecture
- Modern .NET 10 patterns
- Azure best practices
- GitHub Actions CI/CD

✅ **AI-Friendly Structure**

- Clear separation of concerns
- Documented conventions
- Reusable patterns for Claude to reference
- Specific guidance for different task types

✅ **Security-First**

- No secrets in code
- Key Vault integration examples
- CORS and authentication patterns
- Logging without sensitive data

## Customizing for New Projects

### For a Different Backend

1. Duplicate `.claude-template/skills/`
2. Keep `architect.md` and `dotnet-setup.md` as-is (reusable)
3. Replace `psn-api.md` with your actual API integration skill
4. Update `CLAUDE.md` with your project details

### For a Different Frontend

1. Keep architecture and deployment skills
2. Create frontend-specific skill (e.g., `blazor-setup.md`, `vite-setup.md`)
3. Update CLAUDE.md with frontend specifics

### For Different Deployment Target

1. Keep core skills
2. Replace `azure-deploy.md` with deployment target (e.g., `aws-deploy.md`)
3. Update CI/CD patterns in CLAUDE.md

## Project Documentation

Create these markdown files in `docs/`:

- `ARCHITECTURE.md` - System design overview
- `API-INTEGRATION.md` - External API details
- `DEPLOYMENT.md` - Local setup & production deployment
- `CONTRIBUTING.md` - Developer guidelines

## Example: Starting a New Feature

1. Read relevant skill documentation
2. Ask Claude your question with context:
   > "I need to add a new endpoint to get trophy comparison between users. For context, see the architect skill. Here's what I've tried... What pattern should I use?"
3. Claude reads the skill, understands your conventions, and provides implementation

## Tips for Maximizing Claude's Help

### ✅ Do This

- Reference skills by name
- Include error messages and code when asking
- Describe your requirements clearly
- Ask for both architecture AND implementation
- Request code following your project's patterns

### ❌ Avoid This

- Generic questions without project context
- Asking for code before discussing design
- Ignoring skill recommendations
- Mixing multiple unrelated questions
- Using outdated patterns

## Measuring Template Success

A good template results in:

- 50% faster feature development
- Consistent code quality across features
- Fewer security issues
- Self-documenting codebase
- Seamless Claude collaboration

## Moving to Production

Before deploying the template to production:

1. ✅ All tests pass
2. ✅ Security checklist completed (CLAUDE.md)
3. ✅ Documentation updated
4. ✅ CI/CD pipeline working
5. ✅ Performance tested with real API
6. ✅ Monitoring configured

## Next Steps

1. Read `CLAUDE.md` for project conventions
2. Review `docs/ARCHITECTURE.md` (to be created)
3. Load a skill with `/architect` or similar
4. Start implementing features

---

**Template Version**: 1.0  
**Created**: March 2026  
**Target**: Full-stack web applications with Claude Code assistance
