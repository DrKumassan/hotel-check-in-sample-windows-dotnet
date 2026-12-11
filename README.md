# Notes on Hotel and Rental Guest Check-In, built with Windows C# .NET

Verify guests against their ID document at hotel, hostel and short-term rental check-in.

Hotel and Rental Guest Check-In is a common need for teams building with Windows (C# .NET). This project gives you a working base that uses the FaceOnLive SDK.

## Highlights

- Guest ID document scanning and MRZ reading
- Selfie match against the document photo
- Digital check-in without front-desk queues
- Built on the [FaceOnLive SDK](https://github.com/FaceOnLive/Face-Recognition-SDK-Windows), written in C#
- Includes a browser capture page in `frontend/` and a backend in C#

## Quick start

1. Download the SDK files from [Face-Recognition-SDK-Windows releases](https://github.com/FaceOnLive/Face-Recognition-SDK-Windows/releases).
2. Request a license key from [FaceOnLive](https://solutions.faceonlive.si) and keep it out of source control.
3. Add the SDK following the integration guide in [Face-Recognition-SDK-Windows](https://github.com/FaceOnLive/Face-Recognition-SDK-Windows).
4. Start the on-premise SDK service on port 8092, activate it with your license, then start this backend and open `frontend/index.html` in a browser.

Tip: Keep the engine files next to the built executable so the app finds them at startup.

## Requirements

- .NET SDK
- Windows 10 or Windows 11
- The FaceOnLive Windows SDK package

## About this use case

Guest check-in combines document reading with a selfie match. Show the scanned document details before the match so a misread is caught before the guest reaches the desk.

## Security notes

- Never commit license keys, secrets or customer images.
- Test liveness and matching with consented test data only.

## Project layout

```
hotel-check-in-sample-windows-dotnet/
├── README.md
├── .gitignore
├── Program.cs
├── Controllers/VerifyController.cs
├── Services/FaceVerifier.cs
├── HotelRentalGuestCheckIn.csproj
├── frontend/index.html
├── frontend/styles.css
└── frontend/app.js
```

## Related FaceOnLive SDKs

- [Face Recognition SDK](https://solutions.faceonlive.si)
- [Face Liveness Detection SDK](https://solutions.faceonlive.si)
- [ID Card and Passport Recognition SDK](https://solutions.faceonlive.si)

Reference: [Face-Recognition-SDK-Windows on GitHub](https://github.com/FaceOnLive/Face-Recognition-SDK-Windows) for the engine, and the [FaceOnLive organization](https://github.com/FaceOnLive) for other SDKs.
