# Marketly - .NET MAUI + Firebase starter

This is a starter scaffold for an Android, iOS, and Windows marketplace application.

## Included now
- Modern XAML login and registration screens.
- Firebase Authentication REST API (email/password).
- Firebase Realtime Database REST helper.
- User profile creation after registration.
- Marketplace product list retrieval.
- Basic product listing creation (image URL field for now).
- Tab navigation for Home, Sell, Messages, and Profile.
- SecureStorage for the current Firebase ID token and user ID.

## Not implemented yet
- Firebase Storage binary image upload (the Sell page currently accepts an image URL).
- Product detail binding and seller contact.
- Real-time chat / SSE listener.
- Edit/delete listing and My Listings.
- Refresh-token renewal and robust session restoration.
- Production-grade error handling, pagination, moderation, and full security review.

## 1. Configure Firebase
1. Create a project in https://console.firebase.google.com/
2. In Project settings, create a Web App and copy its Web API key.
3. Create a Realtime Database and copy its database URL.
4. Enable Authentication > Sign-in method > Email/Password.
5. Open `Services/FirebaseConfig.cs` and replace:
   - `YOUR_FIREBASE_WEB_API_KEY`
   - `https://YOUR_DATABASE_NAME.REGION.firebasedatabase.app`

Use the exact database URL shown in Firebase. Some projects use `firebaseio.com` rather than `firebasedatabase.app`.

## 2. Initial Realtime Database rules
These are development rules, not a complete production ruleset. They let authenticated users read listings and write their own user record and product listings. They do not yet validate every field or implement chat access rules.

```json
{
  "rules": {
    ".read": "auth != null",
    "Users": {
      "$uid": {
        ".write": "auth != null && auth.uid === $uid"
      }
    },
    "Products": {
      "$productId": {
        ".write": "auth != null && ((!data.exists() && newData.child('sellerId').val() === auth.uid) || (data.exists() && data.child('sellerId').val() === auth.uid))"
      }
    }
  }
}
```

Do not use open rules such as `".read": true` or `".write": true` in a deployed application. Validate allowed fields, prices, ownership, and chat participants before production.

## 3. Build
Install the .NET MAUI workload for your installed .NET SDK:

```bash
dotnet workload install maui
dotnet restore
dotnet build
```

Open `MarketplaceApp.csproj` in Visual Studio. Select an Android emulator or Windows Machine to run. iOS builds require a Mac with Xcode; Windows can connect to a Mac build host.

## Important implementation notes
- Firebase Authentication uses the Identity Toolkit REST API.
- Realtime Database calls use the Firebase REST API with the user's ID token.
- Firebase ID tokens expire. This starter stores the refresh token but does not yet implement refresh-token renewal. Add that before relying on long-lived sessions.
- Firebase Storage upload and chat streaming are planned next steps.
- Never embed a Firebase Admin SDK service account key in a client app.
