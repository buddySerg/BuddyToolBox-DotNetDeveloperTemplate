# Authentication

## 1. Overview

The application supports optional authentication based on user accounts stored in the database.

Authentication can be enabled or disabled through the EnableAuthentication project property in the .csproj file.

When enabled, authentication is automatically required if at least one active user has a password configured. Otherwise, the application starts without requiring a login.
This allows administrators to create and configure initial user accounts before enforcing authentication.


## 2. Configuration

Authentication is controlled through the EnableAuthentication property in the .csproj file.


```xml
<!-- Features -->
<EnableAuthentication>true</EnableAuthentication>
```
The setting determines whether the authentication functionality is available in the application.

When enabled, the application additionally checks the database to determine whether user authentication is required.

## 3. Login

User authentication is performed through `IUserService`.

```csharp
await IUserService.LoginAsync( userName, password);
```

A login succeeds only when all of the following conditions are met:

- The user account exists.
- The user account is active.
- The provided password matches the stored password.

After successful authentication:

- ApplicationState.CurrentUser is assigned.
- ApplicationState.IsLoggedIn is set to true.
- The CurrentUserChanged event is raised.

## 4. Password Management

Passwords are not editable directly.

When editing or creating a user account, the following rules apply:

- Existing passwords remain unchanged.
- A new password is only stored when a value is entered in the password field.
- Leaving the password field empty preserves the currently stored password.
- Passwords are encrypted using IEncryptionService before they are stored in the database.

## 5. Application State

Authentication-related state is managed centrally through ```ApplicationState```.

### Properties

| Property | Description |
|-----------|-------------|
| IsAuthenticationRequired | Indicates whether authentication is required. |
| CurrentUser | Currently authenticated user. |
| IsLoggedIn | Indicates whether a user is authenticated. |

### Methods

```csharp
SetCurrentUser(User user);
Logout();
```
- SetCurrentUser(User user) updates the currently authenticated user.
- Logout() terminates the current user session and resets the authentication state.
### Events

```csharp
CurrentUserChanged
```

### 6. Initial Setup
For a fresh installation, authentication is enabled at the project level 
but is not enforced until at least one active user has a password configured.

This allows administrators to:

- Start the application without authentication.
- Create initial user accounts.
- Configure user passwords.
- Automatically enforce authentication once a password has been assigned.

No additional configuration changes are required after creating the initial user account.