# Password Manager

A secure Windows Forms application for managing passwords with multi-user support and AES encryption.

## Features

- **Multi-User Support** - Separate encrypted storage per user
- **AES Encryption** - Password data encrypted with AES-256
- **Master Password** - SHA256 hashed authentication
- **Password Generation** - Built-in secure password generator
- **Security Questions** - Password recovery system
- **Copy to Clipboard** - Quick copy for usernames and passwords
- **Show/Hide Passwords** - Toggle password visibility

## Requirements

- .NET Framework 4.8
- Windows OS
- Newtonsoft.Json (included)

## Installation

1. Download the latest release
2. Extract ZIP file
3. Run `PasswordManager.exe`

## Usage

1. **First Run** - Create new user with master password and security question
2. **Add Passwords** - Enter website, username, password and click Add
3. **Generate Passwords** - Use Generate button for secure passwords
4. **Copy Data** - Click clipboard icons to copy username/password
5. **Switch Users** - Use Switch User button for multi-user access

## Security

- Master passwords are SHA256 hashed
- Password data is AES encrypted
- Each user has separate encrypted files
- No passwords stored in plain text

## File Structure

```
PasswordManager/
├── PasswordManager.exe
├── Newtonsoft.Json.dll
├── master_[username].txt     # Hashed master passwords
├── passwords_[username].json # Encrypted password data
└── security_[username].txt   # Security questions
```

## Development

Built with C# Windows Forms using Visual Studio.

### Key Components

- `MainForm` - Main password management interface
- `LoginForm` - User authentication
- `UserSelectionForm` - Multi-user selection
- `EncryptionHelper` - AES encryption utilities
- `PasswordEntry` - Data model for password entries

## License

MIT License