# F*ck Windows Update

## Tired of Windows Update constantly overriding your custom drivers?

This small tool lets you **toggle driver exclusion** from Windows Quality Updates via a simple registry key.

Perfect for users who want to keep their tuned/custom GPU drivers without Windows Update messing them up every few weeks.

# F*ck Windows Update

A lightweight WinForms app to toggle the `ExcludeWUDriversInQualityUpdate` registry setting.

**What this tool does:**
- Toggles the registry key that excludes drivers from Windows Update
- Simple on/off toggle
- Graceful reboot button
- Shows current status on launch

### Usage
1. Run the tool **as Administrator**.
2. Toggle the switch **ON** to exclude drivers from Windows Updates.
3. Toggle **OFF** to allow driver updates again.
4. Click **Reboot** for changes to take effect.

**Recommended workflow:**
- Enable the exclusion
- Use DDU to clean old drivers if needed
- Install your preferred/custom drivers
- Reboot

**Note:** Reboot is required after changing the setting.  
**Warning:** Always create a System Restore Point before using registry tools. Use at your own risk.

### Info
This is especially useful for users without access to Group Policy Editor (gpedit.msc).

**Compatibility:**
- Windows 10 version 1607 (Anniversary Update) and newer
- Windows 11 (all versions)
- Works on both Home and Pro editions

## Screenshots / Icon
<img width="200" height="100" alt="image" src="https://github.com/user-attachments/assets/ad0e5394-b3ea-4ae1-898c-35c49b27d8a3" />

## Wiki Section
[How it works and About](https://github.com/RedDot-3ND7355/F-ck-WinUpdates/wiki/How-it-works-&-About)

## Donations
Feel free to donate! Any amount helps <3  
[PayPal Donation Link](https://www.paypal.com/donate/?hosted_button_id=ZURUG4V6F6LRN)

## Changelog

**v1.0 (Initial Release)**
- Simple toggle for `ExcludeWUDriversInQualityUpdate`
- Registry read/write
- Reboot button
- Info dialog

---

Made with frustration and ❤️ by [RedDot-3ND7355](https://github.com/RedDot-3ND7355)
