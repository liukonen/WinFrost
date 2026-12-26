# WinFrost: Run Websites as PWA / Native Apps

*Inspired by Peppermint Linux and the now retired Prism from Mozilla.  
The goal is to run websites on your PC as if they are PWA or native apps.*

## What is WinFrost?

WinFrost is a Windows desktop application that lets you open any website as a standalone app.  
Instead of launching a full browser, you get a focused window for just that site – and you can launch it from the Start Menu like any other program.

## How to use it

1. Download the latest **portable ZIP** (`winfrost-portable-x64-<tag>.zip`) or the **MSI installer**.
2. Unzip the portable ZIP, or run the MSI to install the app (this adds a Start Menu shortcut).
3. Run the app.  
   To open a specific site directly, pass a URL:  
   `WinFrost.exe "https://example.com"`

## Disclaimer

WinFrost relies on WebView2 (the Chromium engine built into Windows) and therefore inherits browser‑related security risks.  
It is not intended for general, mission‑critical browsing.

---

Technical details and architecture decisions are documented in [architecture.md](architecture.md).
