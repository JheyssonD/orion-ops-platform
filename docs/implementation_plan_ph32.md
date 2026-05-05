# Implementation Plan - Phase 32: Industrial Error Handling & RFC 7807

## Goal
Implement a robust, standardized error handling system following the RFC 7807 (Problem Details) standard. This includes backend capture, frontend interception, and user notification via a premium Toast system, all certified by Playwright E2E tests.

## User Review Required
> [!IMPORTANT]
> - Playwright will be initialized in the `ui/orion-ui` directory.
> - A new Global Exception Middleware will be added to the backend pipeline.
> - Visual notifications (Toasts) will follow the Industrial-First aesthetic (Slate-950/Cyan).

## Proposed Changes

### [Component] Infrastructure: Playwright Setup
- Initialize Playwright in `ui/orion-ui`.
- Configure `playwright.config.ts` to point to `http://localhost:4243`.
- Create base E2E utilities for intercepting network errors.

### [Component] Backend: RFC 7807 Implementation
- **[NEW] `ExceptionHandlingMiddleware.cs`**: Capture all unhandled exceptions and return `ProblemDetails`.
- **[MODIFY] `Program.cs`**: Register the middleware and configure `builder.Services.AddProblemDetails()`.
- **[MODIFY] `CreateUserHandler.cs`**: Refactor to throw domain-specific exceptions that map to 400/409 codes.

### [Component] Frontend: Error Orchestration
- **[NEW] `NotificationService.ts`**: Signal-based service to manage a queue of toasts.
- **[NEW] `ErrorInterceptor.ts`**: Intercept HTTP errors and push them to the `NotificationService`.
- **[NEW] `ToastComponent.ts/html/scss`**: Visual representation of notifications. Strict separation of files (No inline templates).
- **[MODIFY] `AppConfig.ts`**: Register the `ErrorInterceptor`.

## Verification Plan

### Automated Tests
#### 1. Unit Tests (Vitest)
- Test `NotificationService` state transitions.
- Test `ErrorInterceptor` mapping logic.

#### 2. Integration Tests (.NET)
- Verify `ProblemDetails` JSON structure for 400, 404, and 500 errors.

#### 3. E2E Tests (Playwright)
- **Error Display**: Trigger a duplicate email error and verify the Toast appears with the correct message.
- **Resilience**: Mock a 500 server error and verify the "Industrial Error" UI state.
- **Network Failure**: Simulate `OFFLINE` mode and verify the connection warning.

### Manual Verification
- Visual audit of Toast animations and contrast (Slate/Cyan).
- Verify mobile responsiveness of the notification area.
