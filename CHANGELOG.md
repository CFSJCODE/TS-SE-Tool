# Changelog

## 0.3.12.0 (maintained fork)

This fork continues TS SE Tool from the original author's `dev-branch` (0.3.11.0),
which is newer than the original `master` (0.3.1.0).

### Game support
- Save files up to ETS2 / ATS 1.62 (savefile version 105) are accepted.
- Unsupported or newer save versions show a translatable dialog instead of a hard stop.
- Save write keeps every attribute of the loaded save, so attributes added by newer
  game versions are no longer dropped (original PR #147).
- Updated `SII_Decrypt.dll` (1.5.3.56) and LF/CRLF-safe decoding (original PR #127).

### Save safety
- Saves are written atomically, and read-only files are handled with a clear message
  about OneDrive / Steam Cloud (#62).
- A recovery snapshot of `profile.sii`, `info.sii` and `game.sii` is taken before every
  write into `backups\<game>\<profile>\<save>\<timestamp>`; the newest 10 are kept (#72).
- Repairing a truck or trailer keeps the number of wheels in the wear arrays, and array
  sizes always match their elements, so trailers and cargo are no longer lost (#140).
- Hiring and firing drivers keep all the parallel staff arrays the game expects
  (`driver_readiness_timer`, `driver_flags`, `driver_undrivable_truck_timers`,
  `driver_quit_warned`) in step (#75, #96).
- Fixed a driver-pool reset that cleared the truck twice and never the trailer.

### Profiles and folders
- Profiles are found in Documents, OneDrive Documents and every Steam account under
  `userdata`, not only the first one (#74, #99, #101, #131, #135).
- Steam Cloud profiles can be loaded after a warning (#136).
- "No profiles found" is a status message instead of a blocking dialog (#110, #139).
- "Add custom folder" recognises profile and save folders in more layouts and never
  leaves every button disabled (#79, #98).

### Stability
- Save files are swapped in with `File.Replace`, so a failed write keeps the original.
- "Switch current" truck no longer crashes when a job is active.
- Accessory edits made in the vehicle editor are written to the save.
- Moving the player's driver after an HQ downgrade no longer crashes.
- Rehiring a driver dismissed during a job no longer duplicates them in the save.
- Fixed crashes on load errors, empty driver lists, missing garages, accessories
  and freight market selections (#104, #118, #121).
- The "unidentified blocks" popup is now a log entry and status message (#144, #145).
- "Select all / Unselect all" (Ctrl+A / Esc) for the garage and visited-city lists
  (original PR #103).

### Project
- The update check and download use this fork's GitHub Releases. A release must carry
  `TS.SE.Tool.<version>.zip` and `TS.SE.Tool.<version>.zip.sha512` (the zip's SHA-512 in hex,
  e.g. `(Get-FileHash -Algorithm SHA512 TS.SE.Tool.<version>.zip).Hash`). Without the
  checksum no update is offered.
- GitHub Actions build on every push and pull request (#66).
