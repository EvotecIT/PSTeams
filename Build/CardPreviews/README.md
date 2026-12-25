# Card previews

These scripts draw the images in [Ready-made cards](../../Docs/Ready-Made-Cards.md) from the JSON that MessageX sends. Run them again after a change to a card renderer. They need PowerShell 7 and Node.js, and nothing here is part of a package.

```powershell
dotnet build Sources/MessageX.PowerShell/MessageX.PowerShell.csproj -c Release
cd Build/CardPreviews
npm ci
npx playwright-core install chromium-headless-shell
./Export-Cards.ps1 -OutputPath ./output
node render.mjs ./output ../../Docs/Images/Cards
```

Set `CARD_PREVIEW_BROWSER` to the path of an installed Chromium browser to skip the browser download.

Microsoft's Adaptive Cards renderer draws the Teams cards. `preview.js` draws Slack and Discord, and stops when a message contains something it does not know. Fonts and emoji come from the computer that draws the images.
