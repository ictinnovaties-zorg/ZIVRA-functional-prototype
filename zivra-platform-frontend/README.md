# ZIVRA Platform Frontend

This is the frontend for the ZIVRA Platform, built with React, TypeScript, and Vite. It includes features like authentication, patient management, game reviews, and more. The project uses modern tools and libraries such as TailwindCSS, Jotai, and Radix UI.

The application provides therapists with insights into patient rehabilitation progress and session outcomes.

Patients can use the platform to perform camera-tracking sessions that integrate with ZIVRA-compatible rehabilitation games.

Administrators can manage users, therapists, patients, and games available on the platform.

## Features

- **Authentication**: Login and role-based access control.
- **Patient Management**: View and manage patient details and configure patient specific settings.
- **Visual insights in session performance**: View session performance insights, including compensation detection results, a 3D model and video of the patient performming the session.
- **Camera tracking session (with compensation detection)**: perform camera-tracking sessions where moments of shoulder compensation are detected.
- **Game Management**: Review and approve/reject games.
- **User Management**: View and manage user accounts and permissions.
- **Testing**: Includes Cypress for E2E tests and Vitest for unit tests.

## Prerequisites

Before getting started, ensure you have the following installed:

- [Node.js](https://nodejs.org/) (v22 or later recommended)
- [npm](https://www.npmjs.com/) (comes with Node.js)
- [Git](https://git-scm.com/)

## Setup Instructions

Requirements:

- Code editor
- Nodejs

1. Clone the repository
2. Install dependencies:

   ```bash
   npm install
   ```

3. Copy the `.env.example` file in the root of the project and rename it to `.env`.
4. Open `.env` and set `VITE_BACKEND_API_URL` to the URL where the backend is running.
   - If this variable is not set, the application will use the publicly available backend.
5. Run the frontend by typing the following command in the terminal:
   ```bash
   npm run dev
   ```

## Environment Variables

The frontend uses environment variables which can be configured in the `.env` file. Below is a list of the environment variables supported by the application:

| Variables                      | Purpose                                                                                                                             |
| ------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------- |
| VITE_BACKEND_API_URL           | Sets the backend API URL to be used. if not set, the application will use the publicly available backend.                           |
| SHOULD_UPLOAD_VIDEO_RECORDINGS | Determines whether video recordings, recoreded during camera tracking sessions, should be uploaded. If not set, it defaults to true |

## Credentials for the platform

> ⚠️ For development / testing only  
> These accounts contain sessions, games, and other test data.

---

### Therapist accounts

```
Email: therapeut@zivra.com
Password: Therapeut1!

Email: test2@test2.com
Password: Test123!
```

---

### Patient accounts

```
Email: Leon@ptient.com
Password: wornuujoveUNUJOVR573/

Email: ninalune@yes.com
Password: Password10!
```

### Administrator accounts

```
Email: admin@admin.com
Password: Admin123!

```

## Scripts

- `npm run dev`: Start the development server.
- `npm run build`: Build the app for production.
- `npm run preview`: Preview the production build.
- `npm run lint`: Run ESLint to check for code issues.
- `npm run test:vitest`: Run unit tests using Vitest.

## Testing

### Cypress (E2E Tests)

1. Start the development server:

   ```bash
   npm run dev
   ```

2. Run Cypress tests:

   ```bash
   npx cypress open
   ```

   Or run headless tests:

   ```bash
   npx cypress run
   ```

### Vitest (Unit Tests)

Run unit tests:

```bash
npm run test:vitest
```

## Project Structure

- **`src`**: Contains the main application code.
  - **`components`**: Reusable UI components.
  - **`pages`**: Page-level components for routing.
  - **`services`**: API service logic.
  - **`states`**: State management using Jotai.
  - **`hooks`**: Custom React hooks.
  - **`configs`**: Configuration files.
  - **`tests`**: Unit and integration tests.
- **`public`**: Static assets like the manifest file.
- **`cypress`**: End-to-end tests using Cypress.