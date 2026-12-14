# Marketly – .NET MAUI + Firebase Marketplace + Cloudinary

Marketly is a cross-platform marketplace application built using **.NET MAUI, C#, XAML, Firebase Authentication, Firebase Realtime Database, and Cloudinary**.

The application allows users to create accounts, browse marketplace listings, upload product images, manage their listings, and maintain their login sessions.

## Technologies Used

- **Framework:** .NET MAUI
- **Programming Language:** C#
- **UI:** XAML
- **Authentication:** Firebase Authentication (Email/Password REST API)
- **Database:** Firebase Realtime Database
- **Image Hosting:** Cloudinary
- **Local Secure Storage:** .NET MAUI SecureStorage
- **Development Environment:** Visual Studio
- **Target Platforms:** Android and Windows (iOS and Mac Catalyst require a Mac build environment)

## Implemented Features

### 1. User Authentication
- User registration using email and password.
- User login using Firebase Authentication.
- Firebase user ID generation.
- User profile creation after registration.
- Secure storage of Firebase authentication tokens.
- Persistent login session using Firebase refresh tokens.
- Automatic session restoration when reopening the application.
- Logout functionality that clears locally stored authentication tokens.

### 2. User Profile
- Display username and email.
- Display Firebase user ID.
- Display account creation date.
- Edit marketplace nickname.
- Logout functionality.

### 3. Marketplace Home
- Retrieve marketplace products from Firebase Realtime Database.
- Display available product listings.
- Retrieve product information and images.

### 4. Sell Item
- Create product listings.
- Enter product information and pricing.
- Upload product images through Cloudinary.
- Support for multiple product images.
- Maximum of 10 images per product.
- Store image URLs in Firebase Realtime Database.

### 5. My Listings
- View the user's own product listings.
- Manage existing listings.
- Edit listing information.
- Manage product availability.

### 6. Navigation
- Tab-based navigation.
- Home
- Sell
- Messages
- Profile

## Firebase Configuration

### 1. Create a Firebase Project

1. Visit https://console.firebase.google.com/
2. Create a Firebase project.
3. Open Project Settings.
4. Create a Web App.
5. Copy the Firebase Web API Key.

### 2. Enable Firebase Authentication

1. Open Authentication.
2. Select Sign-in Method.
3. Enable Email/Password authentication.

### 3. Create Firebase Realtime Database

1. Open Realtime Database.
2. Create a database.
3. Copy the database URL.

### 4. Configure the Application

Open:

`Services/FirebaseConfig.cs`

Configure the following:

- Firebase Web API Key.
- Firebase Realtime Database URL.

Use the exact database URL provided by Firebase.

## Firebase Realtime Database Structure

The application uses lowercase database paths.

Example structure:

```text
Marketly Database
│
├── users
│   └── {userId}
│       ├── userId
│       ├── username
│       ├── email
│       └── dateCreated
│
└── products
    └── {productId}
        ├── productId
        ├── sellerId
        ├── name
        ├── description
        ├── price
        └── images
            ├── 0
            ├── 1
            └── ...
```

The exact product fields depend on the application's product model.

## Firebase Realtime Database Security Rules

The following rules implement the current user and product access policy.

```json

{
  "rules": {
    "users": {
      "$uid": {
        ".read": "auth != null && auth.uid === $uid",
        ".write": "auth != null && auth.uid === $uid"
      }
    },

    "products": {
      ".read": true,
      "$productId": {
        ".write": "auth != null && ((!data.exists() && newData.child('sellerId').val() === auth.uid) || (data.exists() && data.child('sellerId').val() === auth.uid && (!newData.exists() || newData.child('sellerId').val() === auth.uid)))"
      }
    },

    "conversations": {
      "$conversationId": {
        ".read": "auth != null && (data.child('buyerId').val() === auth.uid || data.child('sellerId').val() === auth.uid)",

        ".write": "auth != null && !data.exists() && newData.child('buyerId').val() === auth.uid && newData.child('sellerId').val() !== auth.uid && root.child('products').child(newData.child('productId').val()).child('sellerId').val() === newData.child('sellerId').val() && root.child('products').child(newData.child('productId').val()).child('status').val() === 'Available'",

        ".validate": "newData.hasChildren(['buyerId', 'sellerId', 'productId', 'productName'])",

        "LastMessage": {
          ".write": "auth != null && (root.child('conversations').child($conversationId).child('buyerId').val() === auth.uid || root.child('conversations').child($conversationId).child('sellerId').val() === auth.uid)",
          ".validate": "newData.isString()"
        },

        "UpdatedAt": {
          ".write": "auth != null && (root.child('conversations').child($conversationId).child('buyerId').val() === auth.uid || root.child('conversations').child($conversationId).child('sellerId').val() === auth.uid)",
          ".validate": "newData.isNumber()"
        },

        "messages": {
          "$messageId": {
            ".write": "auth != null && !data.exists() && (root.child('conversations').child($conversationId).child('buyerId').val() === auth.uid || root.child('conversations').child($conversationId).child('sellerId').val() === auth.uid) && newData.child('senderId').val() === auth.uid",

            ".validate": "newData.hasChildren(['senderId', 'senderName', 'text', 'timestamp']) && newData.child('senderId').isString() && newData.child('senderName').isString() && newData.child('text').isString() && newData.child('timestamp').isNumber()"
          }
        }
      }
    },

    "userConversations": {
      "$uid": {
        ".read": "auth != null && auth.uid === $uid",

        "$conversationId": {
          ".write": "auth != null && root.child('conversations').child($conversationId).exists() && ($uid === root.child('conversations').child($conversationId).child('buyerId').val() || $uid === root.child('conversations').child($conversationId).child('sellerId').val()) && (auth.uid === root.child('conversations').child($conversationId).child('buyerId').val() || auth.uid === root.child('conversations').child($conversationId).child('sellerId').val())",

          ".validate": "newData.child('buyerId').val() === root.child('conversations').child($conversationId).child('buyerId').val() && newData.child('sellerId').val() === root.child('conversations').child($conversationId).child('sellerId').val()"
        }
      }
    }
  }
}

```

### Explanation of Security Rules

**Users**
- Users must be authenticated to access their own user records.
- Users can only read and modify their own user information.
- A user cannot directly modify another user's profile.

**Products**
- Product listings are publicly readable.
- Only authenticated users can create product listings.
- When creating a listing, the seller ID must match the authenticated Firebase user ID.
- When updating or deleting a listing, the existing seller ID must match the authenticated user ID.
- Users cannot modify or delete listings owned by other users.

**Important:** These are the current application rules, not a complete production security policy. Additional validation should be implemented for product fields, prices, image URLs, and other data. The Messages section also needs dedicated conversation and participant security rules before chat is deployed.

## Cloudinary Configuration

Marketly uses Cloudinary to host product images instead of Firebase Storage.

### Configuration

- Cloud Name: `(Based on your accounts cloud name)`
- Upload Preset: `(Based on created preset name)`
- Upload Mode: Unsigned Upload

Configure the Cloudinary settings in the application's image upload service.

### Image Upload Features

- Upload multiple images per product.
- Maximum of 10 images per product.
- Store Cloudinary image URLs in Firebase Realtime Database.
- Display uploaded images in product listings.

**Security Note:** Never place the Cloudinary API Secret inside the MAUI application. Unsigned upload presets should have appropriate restrictions because their configuration is exposed to client applications.

## Persistent Login Session

Marketly uses .NET MAUI `SecureStorage` to preserve authentication sessions.

The following values are stored securely on the device:

- `firebase_id_token`
- `firebase_user_id`
- `firebase_refresh_token`

### Session Workflow

1. User logs in through Firebase Authentication.
2. Firebase returns an ID token and refresh token.
3. Tokens are saved using SecureStorage.
4. When the application opens, it checks for a saved refresh token.
5. The application requests a new ID token from Firebase.
6. If the session is valid, the user is redirected to AppShell.
7. If the session is invalid, the application displays the Login page.
8. Logging out clears the saved authentication tokens.

The session restoration implementation should be tested on each target device. Uninstalling the application or clearing its data may remove the locally stored session.

## Building and Running

### Requirements

- Visual Studio with .NET MAUI support.
- .NET 10 SDK.
- Android SDK for Android development.
- Windows development tools for Windows builds.

### Install MAUI Workload

```bash
dotnet workload install maui
```

### Restore NuGet Packages

```bash
dotnet restore
```

### Build the Application

```bash
dotnet build
```

### Android Build

```bash
dotnet build -f net10.0-android
```

### Windows Build

```bash
dotnet build -f net10.0-windows10.0.19041.0
```

### Target Framework Configuration

The project currently uses:

```xml
<TargetFrameworks>net10.0-android</TargetFrameworks>

<TargetFrameworks Condition="$([MSBuild]::IsOSPlatform('windows'))">
    $(TargetFrameworks);net10.0-windows10.0.19041.0
</TargetFrameworks>
```

This configuration supports Android and Windows development on a Windows PC without duplicating the Windows target framework.

iOS and Mac Catalyst builds require macOS and Xcode.

## Publishing

### Android

Marketly can be published as a signed APK for direct installation and testing.

General process:

1. Select Release configuration.
2. Select the Android target framework.
3. Configure APK publishing.
4. Create or select an Android signing keystore.
5. Generate the signed APK.
6. Share the APK through Google Drive or another file-sharing service.

Keep the signing keystore and its password private. Back them up securely because future updates should use the same signing identity.

### Windows

Marketly can also be published for Windows.

Supported deployment options depend on the project configuration and distribution requirements, including unpackaged deployment and MSIX packaging.

### iOS

iOS publishing requires:

- A Mac computer or remote Mac build environment.
- Xcode.
- Apple signing credentials.
- An Apple Developer account for TestFlight and App Store distribution.

## Planned Features / Future Improvements

- Complete buyer-to-seller messaging.
- Real-time chat functionality.
- Conversation and message storage in Firebase.
- Product search and filtering.
- Product categories.
- Product ratings and reviews.
- Improved product validation.
- Pagination and performance optimization.
- Additional Firebase security validation.
- Production-grade error handling and testing.

## Important Development Notes

- Firebase Authentication uses the Identity Toolkit REST API.
- Firebase refresh-token renewal uses the Secure Token API.
- Firebase Realtime Database requests use the authenticated user's ID token.
- User and product database paths use lowercase names: `users` and `products`.
- Cloudinary stores product images; Firebase stores their URLs.
- Firebase Storage is not required for the current image upload implementation.
- Never include Firebase Admin SDK service account credentials or Cloudinary API secrets in the client application.
- Test security rules before deploying the application to production.

---

**Project:** Marketly  
**Framework:** .NET MAUI  
**Database:** Firebase Realtime Database  
**Authentication:** Firebase Authentication  
**Image Hosting:** Cloudinary
