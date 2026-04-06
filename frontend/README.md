# Frontend README

## Overview

AutoBudget AI Frontend is a modern Next.js 14 application with TypeScript, Tailwind CSS, and Zustand state management.

## Project Structure

```
src/
├── app/                    # App Router (Next.js 14)
│   ├── layout.tsx         # Root layout
│   ├── page.tsx           # Home page
│   ├── globals.css        # Global styles
│   └── (auth)/            # Auth pages group
│
├── components/            # React components
│   ├── common/           # Reusable components
│   ├── features/         # Feature components
│   └── layout/           # Layout components
│
├── lib/                   # Utilities
│   ├── apiClient.ts      # Axios API client with interceptors
│   ├── store.ts          # Zustand state management
│   └── types.ts          # TypeScript types
│
├── hooks/                 # Custom React hooks
│   └── useFetch.ts       # Data fetching hook
│
├── styles/               # CSS modules
│   └── globals.css       # Global styles
│
└── public/               # Static assets
```

## Setup

### Prerequisites
- Node.js 18+ LTS
- npm or yarn

### Installation

```bash
cd frontend

# Install dependencies
npm install

# Set environment variables
cp .env.example .env.local
```

### Environment Variables

```env
NEXT_PUBLIC_API_URL=http://localhost:5000/api
NODE_ENV=development
```

## Development

### Start Development Server
```bash
npm run dev
# Open http://localhost:3000
```

### Build for Production
```bash
npm run build
npm start
```

### Type Checking
```bash
npm run type-check
```

### Linting
```bash
npm run lint
```

### Code Formatting
```bash
npm run format
```

### Testing
```bash
npm test
npm run test:watch
```

## Architecture

### State Management (Zustand)
```typescript
import { useAuthStore } from '@/lib/store';

// In component
const { token, isAuthenticated, login, logout } = useAuthStore();
```

### API Client
```typescript
import { apiClient } from '@/lib/apiClient';

// GET request
const response = await apiClient.get('/transactions/user/123');

// POST request
await apiClient.post('/budgets', { category: 'Food', limitAmount: 200 });
```

### Custom Hooks
```typescript
import { useFetch } from '@/hooks/useFetch';

// In component
const { data, loading, error } = useFetch('/transactions/user/123');
```

## Key Features

### Authentication
- Register & login pages
- JWT token storage
- Automatic token refresh
- Protected routes

### Dashboard
- Account overview
- Recent transactions
- Budget status
- AI insights

### Transaction Management
- View all transactions
- Filter by date range and category
- Categorize transactions
- Search functionality

### Budget Tracking
- Create budgets by category
- Monitor spending progress
- Set spending alerts
- View budget history

### AI Insights
- View generated insights
- Receive spending alerts
- Get recommendations
- Track trends

## Styling

Uses **Tailwind CSS** with custom configuration:
```typescript
// tailwind.config.ts
theme: {
  extend: {
    colors: {
      primary: '#2563eb',
      secondary: '#1e40af',
      success: '#10b981',
      warning: '#f59e0b',
      danger: '#ef4444',
    },
  },
}
```

## Performance Optimization

- Code splitting with Next.js
- Image optimization
- CSS minification
- Bundle analysis: `npm run analyze`

## Browser Support

- Chrome (latest)
- Firefox (latest)
- Safari (latest)
- Edge (latest)

## Deployment

### Vercel (Recommended)
```bash
npm install -g vercel
vercel
```

### Docker
```bash
docker build -f docker/Dockerfile.frontend -t autobudget-frontend .
docker run -p 3000:3000 autobudget-frontend
```

### Manual Deployment
```bash
npm run build
npm start
```

## Troubleshooting

### Port 3000 already in use
```bash
lsof -i :3000
kill -9 <PID>
```

### Module not found errors
```bash
rm -rf node_modules package-lock.json
npm install
```

### API connection issues
- Check backend is running
- Verify NEXT_PUBLIC_API_URL in .env.local
- Check CORS settings in backend

## Contributing

1. Create feature branch: `git checkout -b feature/name`
2. Make changes and test
3. Format code: `npm run format`
4. Lint: `npm run lint`
5. Commit: `git commit -m "feat: description"`
6. Push and create PR

## Resources

- [Next.js Documentation](https://nextjs.org/docs)
- [Tailwind CSS](https://tailwindcss.com)
- [Zustand](https://github.com/pmndrs/zustand)
- [Axios](https://axios-http.com)
